/* (C) 2009 Richard Mills / The Linux Academy Ltd.
 *
 * Handle for a client socket tunnel instance.
 *
 * $Id: ClientSockTunHandle.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _CLIENT_SOCK_TUN_HANDLE_HH_
#define _CLIENT_SOCK_TUN_HANDLE_HH_

#include "SockTunHandle.hh"
#include "Exceptions.hh"
#include "Sock.hh"

namespace HTTPTunnel {

class ClientSockTunHandle : public SockTunHandle {
public:
	// Construction/destruction
	ClientSockTunHandle(const TunnelerID& tid);
	ClientSockTunHandle(const ClientSockTunHandle& that);
	virtual ~ClientSockTunHandle();

	// Assignment
	ClientSockTunHandle& operator=(const ClientSockTunHandle& that);

	// Accessors
	Sock* getSock(void) const throw(TunnelError);

protected:

};


}	// namespace

#endif


