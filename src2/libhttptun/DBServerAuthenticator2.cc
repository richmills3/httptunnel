/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * Authenticate a user at the server against a MySQL database.
 *
 * $Id: DBServerAuthenticator2.cc,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
 *
 * HTTPTunnel is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2 of the License, or
 * (at your option) any later version.
 *
 * HTTPTunnel is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with HTTPTunnel; if not, write to the Free Software
 * Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA 02111-1307 USA
 *
 */

#include <sstream>
#include <vector>
#include "DBServerAuthenticator.hh"
#include "Logger.hh"
#include "GlobalConfig.hh"
#include "Debug.hh"
#include "MutexVar.hh"
#include "Quotas.hh"
#include "Callback.hh"
#include "Tunnel.hh"
#include "ServerTunnel.hh"
#include "ServerAuthSettings.hh"
#include "Time.hh"
#include "Tunneler.hh"
#include "SideConfig.hh"
#include "Server.hh"


namespace HTTPTunnel {


// Global references
extern Logger* g_pLogger;
extern GlobalConfig* g_pConfig;


// Construction/destruction
DBServerAuthenticator::DBServerAuthenticator() throw(AuthError)
: ServerAuthenticator(), m_dbConnection(0), m_dbConnLastUsed(0), m_threadMgr(),
  m_dbThread(0), m_shutDown(false)
{
	DPRINTV("DBServerAuthenticator::DBServerAuthenticator()");

	// Configure to use digest authentication
	getDefaultAuthSettings()->setServerSideAuth(AuthSettings::AUTH_DIGEST, g_pConfig->getRealm());

	// Create initial user
	std::string initialUser = m_defaultAuthSettings->getUser();
	m_users[initialUser] = createUser(initialUser, true);

	// Connect to database
	dbCheckConnection(true);

	// Launch database update thread
	MutexVar mv(m_mtx);
	ZeroArgClassCallback<DBServerAuthenticator> cb(&DBServerAuthenticator::dbThread, this);
	m_dbThread = m_threadMgr.newThread(cb);
}

DBServerAuthenticator::~DBServerAuthenticator()
{
	DPRINTV("DBServerAuthenticator::~DBServerAuthenticator()");

	// Take mutexes
	MutexVar mv(m_mtx);

	// Signal we are shutting down
	m_shutDown = true;

	// Shutdown threads
	mv.unlock();
	m_threadMgr.shutdown();
	mv.lock();
	m_dbThread = 0;

	// Clear up database connection
	dbClose();
}


/********************/
/* Public Interface */
/********************/


/*************/
/* Accessors */
/*************/


// Get copy of current user details
User DBServerAuthenticator::getUserDetails(std::string name)
{
	MutexVar mv(m_mtx);

	// Lookup user in cached details
	User* user = getUser(name);
	if(user) {
		return *user;
	}

	// Return blank unauthenticated user details
	User blankUser;
	blankUser.setAuthenticated(false, 0);
	return blankUser;
}


/*************/
/* Utilities */
/*************/


// Authenticate a new user
void DBServerAuthenticator::authenticate(std::string userName, Tunnel* tun,
	const std::vector<std::string>& authArgs)
{
	DPRINTV("DBServerAuthenticator::authenticate()");

	MutexVar mv(m_mtx);

	// Don't bother for default user name
	if(userName != m_defaultUserName) {
		// Let base class cache this user name
		ServerAuthenticator::authenticate(userName, tun, authArgs);

		try {
			// Lookup user in database
			DBUserDetails dbUserDetails = getDBUserDetails(userName);

			// Check user authentication
			std::string passwd = dbUserDetails.getPasswd();
			std::string acctType = dbUserDetails.getAcctType();
			ServerAuthSettings* settings = tun->getServerAuthSettings();
			if(checkDigestAuthResponse(userName, passwd, settings, authArgs)) {
				#ifdef DEBUG_TUN
				std::stringstream nfo;
				nfo << "User '" << userName << "' authenticated against the DB";
				DPRINTV(nfo.str());
				#endif

				// Is users account activated & not expired?
				if(dbUserDetails.getActivated() && !dbUserDetails.getExpired()) {
					// Update authenticated user details
					User* userDetails = getUser(userName);
					userDetails->setAll(userName, passwd, true, dbUserDetails.getQuotas(), tun);
				}
				else {
					std::stringstream nfo;
					nfo << "User '" << userName << "' is not activated/expired in the DB";
					g_pLogger->info(nfo.str());
				}
			}
			else {
				#ifdef DEBUG_TUN
				std::stringstream nfo;
				nfo << "User '" << userName << "' failed authentication against the DB";
				DPRINTV(nfo.str());
				#endif
			}
		}
		catch(DBServerAuthError& e) {
			std::stringstream wrn;
			wrn << "Failed to retreive user '" << userName << "' from database: " << e.what();
			g_pLogger->warn(wrn.str());
		}
		catch(mysqlpp::Exception& e) {
			std::stringstream err;
			err << "MySQL exception looking up user '" << userName << "' in database: ";
			err << e.what();
			g_pLogger->error(err.str());
		}
	}
}


// Log details about a new tunnel connection
unsigned int DBServerAuthenticator::logNewConnection(ServerTunnel* tun)
{
	std::string tid = tun->getTidStr();
	DPRINTV("DBServerAuthenticator::logNewConnection() - " + tid);

	// Get logging key
	unsigned int logKey = tun->getLogKey();

	try {
		// Ignore the default user
		std::string username = tun->getUserName();
		if(username != m_defaultUserName) {
			// Get other details for logging
			std::string srcaddr = tun->getSrcConnectionAddresses();
			std::string dstaddr = tun->getDstConnectionAddresses();
			std::string cliver = tun->getClientVersionStr();
			bool ok = false;

			MutexVar mv(m_mtx);
			mysqlpp::Query query = getQuery();

			try {
				// Begin transaction
				query << "START TRANSACTION";
				mysqlpp::SimpleResult tranRes = query.execute();
				if(tranRes) {
					query.reset();

					// Do we already have a log entry we should update?
					if(logKey > 0) {
						// Update existing log entry
						query << "UPDATE TunnelLog SET ";
						query << "ClientIP='" << srcaddr << "',";
						query << "DestIP='" << dstaddr << "' ";
						query << "WHERE ID=" << logKey;
						mysqlpp::SimpleResult logRes = query.execute();
						if(logRes) {
							// Update log ok
							ok = true;
						}
						else {
							std::stringstream wrn;
							wrn << "Failed to update new connection log: " << query.error();
							DPRINTW(wrn.str());
						}
					}
					else {
						// Get details for tunnel server this is for
						const SideConfig* svrCfg = tun->getTunneler()->getServer()->getConfig();
						std::string connsvr = svrCfg->getListenAddr();

						// Create new log entry
						query << "INSERT INTO TunnelLog VALUES(NULL,NOW(),";
						query << "'" << connsvr << "',";
						query << "NULL,";
						query << "NULL,";
						query << "NULL,";
						query << "'" << username << "',";
						query << "'" << cliver << "',";
						query << "'" << srcaddr << "',";
						query << "'" << dstaddr << "')";
						mysqlpp::SimpleResult logRes = query.execute();
						if(logRes) {
							// Created log ok
							ok = true;

							// Get ID of the log entry
							query.reset();
							query << "SELECT LAST_INSERT_ID() AS ID";
							mysqlpp::StoreQueryResult idRes = query.store();
							if(idRes) {
								mysqlpp::Row logDetails = idRes.at(0);
								logKey = logDetails["ID"];

								#ifdef DEBUG_TUN
								std::stringstream nfo;
								nfo << "Created new log for tunnel " << tid << ", ID=" << logKey;
								DPRINTV(nfo.str());
								#endif
							}
							else {
								std::stringstream wrn;
								wrn << "Failed to get new connection log ID: " << query.error();
								DPRINTW(wrn.str());
							}
						}
						else {
							std::stringstream wrn;
							wrn << "Failed to log new connection: " << query.error();
							DPRINTW(wrn.str());
						}
					}
				}
			}
			catch(mysqlpp::Exception& e) {
				std::stringstream err;
				err << "MySQL exception logging new connection: " << e.what();
				DPRINTE(err.str());
			}

			try {
				// Commit transaction?
				query.reset();
				query << (ok? "COMMIT" : "ROLLBACK");
				query.execute();
			}
			catch(mysqlpp::Exception& e) {
				std::stringstream err;
				err << "MySQL exception during new connection commit: " << e.what();
				DPRINTE(err.str());
			}
		}
	}
	catch(TunnelError& e) {
		std::stringstream err;
		err << "Error logging new connection: " << e.what();
		DPRINTE(err.str());
	}

	// Return possibly updated logging key
	return logKey;
}


// Log details about a closing tunnel
void DBServerAuthenticator::logCloseTunnel(ServerTunnel* tun)
{
	std::string tid = tun->getTidStr();
	DPRINTV("DBServerAuthenticator::logCloseTunnel() - " + tid);

	try {
		// Ignore the default user
		std::string username = tun->getUserName();
		unsigned int rawBytesSent = tun->getRawBytesOut();
		unsigned int rawBytesRecv = tun->getRawBytesIn();
		if(username != m_defaultUserName) {
			// Get other details for logging
			bool ok = false;

			MutexVar mv(m_mtx);
			mysqlpp::Query query = getQuery();

			try {
				// Begin transaction
				query << "START TRANSACTION";
				mysqlpp::SimpleResult tranRes = query.execute();
				if(tranRes) {
					query.reset();

					// Check we already have a log entry to update
					unsigned int logKey = tun->getLogKey();
					if(logKey > 0) {
						// Update log entry
						query << "UPDATE TunnelLog SET CloseTime=NOW(),";
						query << "RawBytesSent=" << rawBytesSent << ",";
						query << "RawBytesRecv=" << rawBytesRecv << " ";
						query << "WHERE ID=" << logKey;
						mysqlpp::SimpleResult logRes = query.execute();
						if(logRes) {
							// Update log ok
							ok = true;
						}
						else {
							std::stringstream wrn;
							wrn << "Failed to update closing tunnel log: " << query.error();
							DPRINTW(wrn.str());
						}
					}
					else {
						std::stringstream wrn;
						wrn << "Failed to get closing tunnel log ID: " << query.error();
						DPRINTW(wrn.str());
					}
				}
			}
			catch(mysqlpp::Exception& e) {
				std::stringstream err;
				err << "MySQL exception logging closing tunnel: " << e.what();
				DPRINTE(err.str());
			}

			try {
				// Commit transaction?
				query.reset();
				query << (ok? "COMMIT" : "ROLLBACK");
				query.execute();
			}
			catch(mysqlpp::Exception& e) {
				std::stringstream err;
				err << "MySQL exception during closing tunnel commit: " << e.what();
				DPRINTE(err.str());
			}
		}
	}
	catch(TunnelError& e) {
		std::stringstream err;
		err << "Error logging closing tunnel: " << e.what();
		DPRINTE(err.str());
	}
}


/*********************/
/* Private Interface */
/*********************/


// Create connection to database
void DBServerAuthenticator::dbConnect(void) throw(DBServerAuthError)
{
	MutexVar mv(m_mtx);

	// Clear up any existing connection
	dbClose();

	// Connect to database
	std::string dbName = "HTTPTunnel";
	std::string dbIP = "localhost";
	std::string dbUser = "htptadmin";
	std::string dbPasswd = "htptadmin";
	m_dbConnection = new mysqlpp::Connection(false);
	if(!m_dbConnection->connect(dbName.c_str(), dbIP.c_str(), dbUser.c_str(), dbPasswd.c_str(), 0)) {
		// Failed to connect
		std::stringstream err;
		err << "Connect failed to MySQL: " << m_dbConnection->error();
		delete m_dbConnection;
		m_dbConnection = 0;
		throw DBServerAuthError(err.str());
	}
	else {
		// Update connection last use time
		m_dbConnLastUsed = time(0);
	}
}

// Check whether to reconnect to database
void DBServerAuthenticator::dbCheckConnection(bool connect) throw(DBServerAuthError)
{
	MutexVar mv(m_mtx);

	// Do we have a current connection?
	if(m_dbConnection) {
		// Check whether connection thinks it is connected
		if(m_dbConnection->connected()) {
			// How old is this connection?
			if((time(0) - m_dbConnLastUsed) > DB_CONNECTION_RENEW) {
				// Do want to remain connected?
				if(connect) {
					// Try to force a reconnect
					DPRINTV("Refreshing connection to database");
					dbConnect();
				}
				else {
					// Take down old connection
					dbClose();
				}
			}
		}
		else {
			// Do we want to connect?
			if(connect) {
				// Try to connect
				DPRINTV("Reconnecting to database");
				dbConnect();
			}
			else {
				// Close un-needed broken connection
				dbClose();
			}
		}
	}
	else {
		// Do we want to connect?
		if(connect) {
			// Try to connect
			dbConnect();
		}
	}
}

// Close connection to database
void DBServerAuthenticator::dbClose(void)
{
	MutexVar mv(m_mtx);

	// Clear up any existing connection
	if(m_dbConnection) {
		m_dbConnection->disconnect();
		delete m_dbConnection;
		m_dbConnection = 0;
	}
}


// Get a query object for the database - Caller holds mutex
mysqlpp::Query DBServerAuthenticator::getQuery(void) throw(DBServerAuthError)
{
	// Check connection to database is up
	dbCheckConnection(true);

	// Get & return query object
	mysqlpp::Query query = m_dbConnection->query();
	return query;
}


// Get user details from database - Caller holds mutex
DBUserDetails DBServerAuthenticator::getDBUserDetails(std::string name)
	throw(DBServerAuthError)
{
	DBUserDetails details;

	// Lookup user in database
	mysqlpp::Query query = getQuery();
	query << "SELECT * FROM Users WHERE Name = '" << name << "'";
	mysqlpp::StoreQueryResult res = query.store();
	if(res) {
		// Check we have exactly 1 matching user
		unsigned int noUsers = res.num_rows();
		if(noUsers == 1) {
			// Retrieve user details from database
			mysqlpp::Row userDBDetails = res.at(0);
			std::string passwd = (const char*)userDBDetails["Password"];
			std::string acctType = (const char*)userDBDetails["AccountType"];
			bool activated = !userDBDetails["Activated"].is_null();
			bool expired = !userDBDetails["Expired"].is_null();

			// Get details for account type
			query.reset();
			query << "SELECT * FROM AccountTypes WHERE ID = '" << acctType << "'";
			res = query.store();
			if(res) {
				// Get quotas for users account type
				mysqlpp::Row accountDBDetails = res.at(0);
				unsigned int bandwidth = accountDBDetails["Bandwidth"];
				unsigned int noTunnels = accountDBDetails["NoTunnels"];
				Quotas quotas(bandwidth, noTunnels);

				// Create user details from database
				details = DBUserDetails(name, passwd, acctType, activated, expired, quotas);
			}
			else {
				std::stringstream err;
				err << "Account type '" << acctType << "' not found in database";
				throw DBServerAuthError(err.str());
			}
		}
		else {
			if(noUsers == 0) {
				std::stringstream err;
				err << "User '" << name << "' not found in database";
				throw DBServerAuthError(err.str());
			}
			else {
				std::stringstream err;
				err << "Got " << noUsers << " users for '" << name << "' in database";
				throw DBServerAuthError(err.str());
			}
		}
	}
	else {
		std::stringstream err;
		err << "Failed to lookup user '" << name << "' in database: ";
		err << query.error();
		throw DBServerAuthError(err.str());
	}

	return details;
}


// Periodic database update thread
void DBServerAuthenticator::dbThread(void)
{
	MutexVar mv(m_mtx);

	while(!m_shutDown) {
		// Wait 10 minutes
		Time runTime(DB_ACCOUNTING_MINS * 60, 0);
		m_dbThread->sleep(mv, runTime.getTimeVal());
		if(!m_shutDown) {
			// Check connection to database
			g_pLogger->info("DBServerAuthenticator::dbThread() - Checking db connection");
			dbCheckConnection(false);

			// Update user cache
			g_pLogger->info("DBServerAuthenticator::dbThread() - Updating user cache");

			// Iterate over all cached user details
			std::map<std::string, User>::iterator uit;
			for(uit = m_users.begin(); uit != m_users.end(); ++uit) {
				// Get cached user
				User& user = uit->second;
				std::string name = user.getName();

				// Ignore default username
				if(name != m_defaultUserName) {
					try {
						// Re-fetch user details from database
						DBUserDetails dbUserDetails = getDBUserDetails(name);

						// Have users details changed?
						if(dbUserDetails.getExpired()) {
							// User has expired
							#ifdef DEBUG_TUN
							std::stringstream dbg;
							dbg << "DBServerAuthenticator::dbThread() - User '" << name << "' has expired";
							DPRINTV(dbg.str());
							#endif

							// Tell this users tunnels they must shutdown
							user.closeTunnels();
						}
						else if(!(dbUserDetails.getQuotas() == user.getQuotas())) {
							// Users quotas have changed
							#ifdef DEBUG_TUN
							std::stringstream dbg;
							dbg << "DBServerAuthenticator::dbThread() - User '" << name << "' quotas changed";
							DPRINTV(dbg.str());
							#endif

							// Update cached user details
							user.setQuotas(dbUserDetails.getQuotas());
						}
					}
					catch(DBServerAuthError& e) {
						std::stringstream wrn;
						wrn << "DBServerAuthenticator::dbThread() - Failed to fetch user '";
						wrn << name << "' from database: " << e.what();
						g_pLogger->warn(wrn.str());
					}
				}
			}
		}
	}

	DPRINTV("DBServerAuthenticator::dbThread() - Returning");
}


}	// namespace

