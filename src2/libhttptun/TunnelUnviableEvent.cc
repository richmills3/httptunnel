/* (C) 2005 Richard Mills / The Linux Academy Ltd.
 *
 * An event indicating a tunnel has insufficient connections remaining
 * to make it viable.
 *
 * $Id: TunnelUnviableEvent.cc,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#include "TunnelUnviableEvent.hh"
#include "Tunneler.hh"
#include "Debug.hh"


namespace HTTPTunnel {


// Construction/destruction
TunnelUnviableEvent::TunnelUnviableEvent(Tunneler* tunneler, const TunnelID& tid)
: Event(), IdentifyEvent<TunnelID>(tid), m_tunneler(tunneler), m_tid(tid)
{
}

TunnelUnviableEvent::~TunnelUnviableEvent()
{
}


// Display event details for debugging
void TunnelUnviableEvent::details(std::stringstream& dbg)
{
	dbg << "TunnelUnviableEvent: ";
	Event::details(dbg);
}


// Report the shutdown
void TunnelUnviableEvent::execute(void)
{
	DPRINTV("TunnelUnviableEvent::execute()");

	// Let tunnels controlling tunneler know
	m_tunneler->unviableTunnel(m_tid);
}


}	// namespace

