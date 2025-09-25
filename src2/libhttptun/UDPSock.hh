/* (C) 2007 Richard Mills / The Linux Academy Ltd.
 *
 * Encapsulate a UDP socket.
 *
 * $Id: UDPSock.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _UDP_SOCK_HH_
#define _UDP_SOCK_HH_

#include "Sock.hh"

namespace HTTPTunnel {

class UDPSock : public Sock {
public:
	// Construction/destruction
	UDPSock(bool blocking = false) throw(SockError);
	UDPSock(int fd, socklen_t sockAddrLen, std::string cliAddr) throw(SockError);
	virtual ~UDPSock();

	// Utilities
	virtual void newConnection(Tunneler* tunneler) throw(SockError);
	virtual void listen(void) throw(SockError);
	virtual Sock* accept(void) throw(SockError);
	virtual void connect(IPAddr& ipaddr) throw(SockError, CommsError);
	virtual int read(unsigned char* buff, size_t buffSize) throw(SockError, CommsError);
	virtual int write(const unsigned char* buff, size_t buffSize) throw(SockError, CommsError);
	virtual void getConnectResult(bool& resultAvailable, bool& connected) throw(SockError);
	virtual void bind(IPAddr& ipaddr) throw(SockError);


protected:

private:

	// Forbid copying
	UDPSock(const UDPSock& that);
	UDPSock& operator=(const UDPSock& that);


	/********/
	/* Data */
	/********/

	// Socket address structure
	struct sockaddr_storage			m_sockAddr;
	socklen_t							m_sockAddrLen;

	// Do we own the socket descriptor?
	bool									m_ownSocket;

};


}	// namespace

#endif

