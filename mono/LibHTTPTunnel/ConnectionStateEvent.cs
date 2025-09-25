/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * An event indicating a connection has changed state.
 *
 * $Id: ConnectionStateEvent.cs,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

namespace HTTPTunnel
{

	public class ConnectionStateEvent : Event {

		// Construction
		public ConnectionStateEvent(Globals glob, Tunneler tunneler, uint connID,
		Connection.ConnectionState state) : base(glob)
		{
			m_tunneler = tunneler;
			m_connID = connID;
			m_state = state;
		}

		// Run this event
		public override void execute()
		{
			// Let connections controlling tunneler do the send
			m_tunneler.connectionStateChange(m_connID, m_state);
		}


		/***********************/
		/* Protected Interface */
		/***********************/


		/********/
		/* Data */
		/********/

		// Controlling tunneler
		protected Tunneler							m_tunneler;

		// ID of connection to send msg down
		protected uint									m_connID;

		// State change
		protected Connection.ConnectionState	m_state;

	}

}  // namespace


