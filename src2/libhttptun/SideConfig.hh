/* (C) 2007 Richard Mills / The Linux Academy Ltd.
 *
 * A convenient place to store all global configuration for
 * one side of a tunneler.
 *
 * $Id: SideConfig.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _SIDE_CONFIG_HH_
#define _SIDE_CONFIG_HH_

#include <string>
#include <fstream>
#include "Enums.hh"
#include "Exceptions.hh"
#include "TunnelerID.hh"
#include "IPAddr.hh"

namespace HTTPTunnel {

class Authenticator;

class SideConfig {
public:
	// Construction/destruction
	SideConfig(Enums::Protocol prot, bool ssl, bool sockTun, IPAddr listenIP);
	virtual ~SideConfig();


	/*************/
	/* Accessors */
	/*************/

	// Get protocol to use for server
	Enums::Protocol getProtocol(void) const;
	bool getSSL(void) const;

	// Get whether we are for a socket tunneler
	bool isSockTun(void) const;

	// Get listen address
	IPAddr getListenIP(void) const;
	std::string getListenAddr(void) const;

	// Get tunneler ID
	TunnelerID getTunnelerID(void) const;

	// Client or server config?
	virtual bool isClient(void) const;
	virtual bool isServer(void) const;

	// Get authenticator
	virtual Authenticator* getAuthenticator(void);


	/************/
	/* Mutators */
	/************/

	// Set listen address
	void setListenIP(const IPAddr& lip);


	/*************/
	/* Utilities */
	/*************/

	// Serialize to a file
	virtual void serialize(std::ofstream& file) = 0;


protected:

	/********/
	/* Data */
	/********/

	// Protocol to use for server comms
	Enums::Protocol				m_protocol;
	bool								m_ssl;

	// Are we for a socket tunneler?
	bool 								m_sockTun;

	// The local listening address details
	IPAddr							m_listenIP;

	// TunnelerID for this config
	TunnelerID						m_tunnelerID;

	// Authenticator
	Authenticator*					m_authenticator;

};


}	// namespace

#endif

