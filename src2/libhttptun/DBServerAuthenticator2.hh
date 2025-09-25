/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * Authenticate a user at the server against a MySQL database.
 *
 * $Id: DBServerAuthenticator2.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _DB_SERVER_AUTHENTICATOR_HH_
#define _DB_SERVER_AUTHENTICATOR_HH_

#include <sys/time.h>
#include <string>
#include <time.h>
#include "ServerAuthenticator.hh"
#include "Exceptions.hh"
#include "ThreadManager.hh"
#include "Thread.hh"
#include "Mutex.hh"
#include "ConditionVar.hh"
#include "DBUserDetails.hh"


namespace HTTPTunnel {

class Tunnel;
class ServerTunnel;

class DBServerAuthenticator : public ServerAuthenticator {
public:
	// Construction/destruction
	DBServerAuthenticator() throw(AuthError);
	virtual ~DBServerAuthenticator();


	/*************/
	/* Accessors */
	/*************/

	// Get copy of current user details
	virtual User getUserDetails(std::string name);


	/*************/
	/* Utilities */
	/*************/

	// Authenticate a new user
	virtual void authenticate(std::string userName, Tunnel* tun,
		const std::vector<std::string>& authArgs);

	// Log tunnel details
	virtual unsigned int logNewConnection(ServerTunnel* tun);
	virtual void logCloseTunnel(ServerTunnel* tun);


protected:


private:

	/*************/
	/* Constants */
	/*************/

	// Run DB accounting every X minutes
	static const unsigned int			DB_ACCOUNTING_MINS 		= 10;

	// Time (seconds) before renewing connection to DB
	static const time_t					DB_CONNECTION_RENEW		= 60 * 2;


	/***********/
	/* Methods */
	/***********/

	// Manage connection to database
	void dbConnect(void) throw(DBServerAuthError);
	void dbCheckConnection(bool connect) throw(DBServerAuthError);
	void dbClose(void);

	// Get a query object for the database
	mysqlpp::Query getQuery(void) throw(DBServerAuthError);

	// Get user details from database
	DBUserDetails getDBUserDetails(std::string name) throw(DBServerAuthError);

	// Periodic database update thread
	void dbThread(void);


	/********/
	/* Data */
	/********/

	// Connection to MySQL database
	mysqlpp::Connection*				m_dbConnection;

	// Last time databases connection was used
	time_t								m_dbConnLastUsed;

	// Database thread
	ThreadManager						m_threadMgr;
	Thread*								m_dbThread;
	bool									m_shutDown;

};


}	// namespace

#endif

