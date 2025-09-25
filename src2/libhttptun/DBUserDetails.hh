/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * Encapsulate details for a user from the database.
 *
 * $Id: DBUserDetails.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
 *
 * This file is part of HTTPTunnel.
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

#ifndef _DB_USER_DETAILS_HH_
#define _DB_USER_DETAILS_HH_

#include <string>
#include "Quotas.hh"

namespace HTTPTunnel {

class DBUserDetails {
public:
	// Construction/destruction
	DBUserDetails();
	DBUserDetails(std::string name, std::string passwd, std::string acctType,
		bool activated, bool expired, const Quotas& quotas);
	DBUserDetails(const DBUserDetails& that);
	~DBUserDetails();

	// Assignment
	DBUserDetails& operator=(const DBUserDetails& that);

	// Accessors
	std::string getName(void) const;
	std::string getPasswd(void) const;
	std::string getAcctType(void) const;
	bool getActivated(void) const;
	bool getExpired(void) const;
	const Quotas& getQuotas(void) const;


private:

	/********/
	/* Data */
	/********/

	// Username
	std::string					m_name;

	// Password
	std::string					m_passwd;

	// Account type
	std::string					m_acctType;

	// Activated
	bool							m_activated;

	// Expired
	bool							m_expired;

	// Quotas
	Quotas						m_quotas;

};


}	// namespace

#endif

