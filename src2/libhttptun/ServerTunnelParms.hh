/* (C) 2007 Richard Mills / The Linux Academy Ltd.
 *
 * Various parameters to be used by a ServerTunnel when tunneling.
 *
 * $Id: ServerTunnelParms.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _SERVER_TUNNEL_PARMS_HH_
#define _SERVER_TUNNEL_PARMS_HH_

#include "TunnelParms.hh"

namespace HTTPTunnel {

class ServerTunnelParms : public TunnelParms {
public:
	// Construction/destruction
	ServerTunnelParms(Tunnel::TunnelTestState testState, unsigned int payloadSize);
	ServerTunnelParms(const ServerTunnelParms& that);
	virtual ~ServerTunnelParms();

	// Assignment
	ServerTunnelParms& operator=(const ServerTunnelParms& that);

	// Accessors
	virtual unsigned int getMaxPayloadSize(bool useHeader) const;

protected:

	/********/
	/* Data */
	/********/

	// Tunnel payload size
	unsigned int					m_payloadSize;

};


}	// namespace

#endif

