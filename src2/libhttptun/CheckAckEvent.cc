/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * Check an acknowledgement for some message has been received.
 *
 * $Id: CheckAckEvent.cc,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#include "CheckAckEvent.hh"
#include "Tunneler.hh"
#include "Debug.hh"

namespace HTTPTunnel {


// Construction/destruction
CheckAckEvent::CheckAckEvent(const Time& time, Tunneler* tunneler)
: TimedEvent(time), m_tunneler(tunneler)
{
}

CheckAckEvent::~CheckAckEvent()
{
}


// Display event details for debugging
void CheckAckEvent::details(std::stringstream& dbg)
{
	dbg << "CheckAckEvent: ";
	TimedEvent::details(dbg);
}


// Check we have received the ack
void CheckAckEvent::execute(void)
{
	// Let tunneler know
	m_tunneler->checkAckReceived();
}


}	// namespace

