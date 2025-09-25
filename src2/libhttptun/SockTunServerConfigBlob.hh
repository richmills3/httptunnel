/* (C) 2008 Richard Mills / The Linux Academy Ltd.
 *
 * Encapsulate server socket tunnel configuration settings in a handy
 * blob.
 *
 * $Id: SockTunServerConfigBlob.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _SOCK_TUN_SERVER_CONFIG_BLOB_HH_
#define _SOCK_TUN_SERVER_CONFIG_BLOB_HH_

#include <string>
#include "ServerConfigBlob.hh"

namespace HTTPTunnel {

class SockTunCallback;

class SockTunServerConfigBlob : public ServerConfigBlob {
public:
	// Construction/destruction
	SockTunServerConfigBlob(std::string lhost, unsigned int lport, AddrInfo::Family lfam,
		bool auth, SockTunCallback* userCallback);
	SockTunServerConfigBlob(std::string lhost, unsigned int lport, AddrInfo::Family lfam,
		bool auth, std::string cert, std::string certKey, SockTunCallback* userCallback);
	SockTunServerConfigBlob(const SockTunServerConfigBlob& that);
	virtual ~SockTunServerConfigBlob();

	// Assignment
	SockTunServerConfigBlob& operator=(const SockTunServerConfigBlob& that);

	// Accessors
	virtual std::string getConfig(void) const;
	const SockTunCallback* getUserCallback(void) const;


protected:

	/********/
	/* Data */
	/********/

	// Callback to user
	SockTunCallback*					m_userCallback;

};


}	// namespace HTTPTunnel

#endif

