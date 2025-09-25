/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * Encapsulate details for a user from the database.
 *
 * $Id: DBUserDetails.cs,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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
	using System;
	using System.Text;

	public class DBUserDetails {

		// Construction
		public DBUserDetails()
		{
			m_name = "";
			m_passwd = "";
			m_acctType = "";
			m_activated = false;
			m_expired = false;
			m_quotas = new Quotas();
		}

		public DBUserDetails(string name, string passwd, string acctType,
		bool activated, bool expired, Quotas quotas)
		{
			m_name = name;
			m_passwd = passwd;
			m_acctType = acctType;
			m_activated = activated;
			m_expired = expired;
			m_quotas = quotas;
		}


		/*************/
		/* Accessors */
		/*************/

		// Get use name
		public string getName()
		{
			return m_name;
		}

		// Get passwd
		public string getPasswd()
		{
			return m_passwd;
		}

		// Get account type
		public string getAcctType()
		{
			return m_acctType;
		}

		// Get whether activated
		public bool getActivated()
		{
			return m_activated;
		}

		// Get whether expired
		public bool getExpired()
		{
			return m_expired;
		}

		// Get quotas
		public Quotas getQuotas()
		{
			return m_quotas;
		}


		/*********************/
		/* Private Interface */
		/*********************/

		/********/
		/* Data */
		/********/

		// Username
		private string					m_name;

		// Password
		private string					m_passwd;

		// Account type
		private string					m_acctType;

		// Activated
		private bool					m_activated;

		// Expired
		private bool					m_expired;

		// Quotas
		private Quotas					m_quotas;

	}

}	// namespace

