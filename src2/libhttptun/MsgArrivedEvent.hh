/* (C) 2005 Richard Mills / The Linux Academy Ltd.
 *
 * An event indicating a new HTTP msg has arrived.
 *
 * $Id: MsgArrivedEvent.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _MSG_ARRIVED_EVENT_HH_
#define _MSG_ARRIVED_EVENT_HH_

#include "Event.hh"

namespace HTTPTunnel {

class Tunneler;
class HTTPMsg;

class MsgArrivedEvent : public Event {
public:
	// Construction/destruction
	MsgArrivedEvent(unsigned int connID, Tunneler* tunneler, HTTPMsg* msg);
	virtual ~MsgArrivedEvent();

	// Display event details for debugging
	virtual void details(std::stringstream& dbg);

	// Run this event
	virtual void execute(void);

protected:

	// ID of connection message came in on
	unsigned int						m_connID;

	// Controlling tunneler
	Tunneler*							m_tunneler;

	// The message itself
	HTTPMsg*								m_msg;

};


}	// namespace

#endif
