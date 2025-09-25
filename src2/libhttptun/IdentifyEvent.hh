/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * A mixin interface for any class which needs to identify or
 * otherwise associate itself with a particular event instance.
 *
 * $Id: IdentifyEvent.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _IDENTIFY_EVENT_HH_
#define _IDENTIFY_EVENT_HH_

namespace HTTPTunnel {

template<class T>
class IdentifyEvent {
public:
	// Construction/destruction
	IdentifyEvent(const T& identity);
	virtual ~IdentifyEvent();

	// Identity check
	virtual bool identify(const T& that) const;

private:

	// The ID we match on
	T								m_identity;

};


}	// namespace


// Include template methods
#include "IdentifyEventT.cc"


#endif

