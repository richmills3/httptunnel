/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * Encapsulate details for a user from the database.
 *
 * $Id: DBUserDetails.cc,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#include "DBUserDetails.hh"


namespace HTTPTunnel {


// Construction/destruction
DBUserDetails::DBUserDetails()
: m_name(), m_passwd(), m_acctType(), m_activated(false), m_expired(false),
  m_quotas()
{
}

DBUserDetails::DBUserDetails(std::string name, std::string passwd, std::string acctType,
	bool activated, bool expired, const Quotas& quotas)
: m_name(name), m_passwd(passwd), m_acctType(acctType), m_activated(activated),
  m_expired(expired), m_quotas(quotas)
{
}

DBUserDetails::DBUserDetails(const DBUserDetails& that)
: m_name(that.m_name), m_passwd(that.m_passwd), m_acctType(that.m_acctType),
  m_activated(that.m_activated), m_expired(that.m_expired), m_quotas(that.m_quotas)
{
}

DBUserDetails::~DBUserDetails()
{
}


// Assignment
DBUserDetails& DBUserDetails::operator=(const DBUserDetails& that)
{
	// Self assignment?
	if(this != &that) {
		m_name = that.m_name;
		m_passwd = that.m_passwd;
		m_acctType = that.m_acctType;
		m_activated = that.m_activated;
		m_expired = that.m_expired;
		m_quotas = that.m_quotas;
	}

	return *this;
}


/*************/
/* Accessors */
/*************/


// Get user name
std::string DBUserDetails::getName(void) const
{
	return m_name;
}

// Get password
std::string DBUserDetails::getPasswd(void) const
{
	return m_passwd;
}

// Get account type
std::string DBUserDetails::getAcctType(void) const
{
	return m_acctType;
}

// Get whether activated
bool DBUserDetails::getActivated(void) const
{
	return m_activated;
}

// Get whether expired
bool DBUserDetails::getExpired(void) const
{
	return m_expired;
}

// Get quotas
const Quotas& DBUserDetails::getQuotas(void) const
{
	return m_quotas;
}


}	// namespace

