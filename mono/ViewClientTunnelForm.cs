using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HTTPTunnel;

namespace FireDrill
{
	public partial class ViewClientTunnelForm : Form
	{
		public ViewClientTunnelForm(Globals glob, MainWindowNew mainWindow, int tunNo)
		{
			m_glob = glob;
			m_tunNo = tunNo;
			m_tunConnStatus = "Unknown";
			m_tunConnStatusColor = Color.Gray;
			m_inConnCount = 0;
			m_outConnCount = 0;
			m_upBandwidth = 0.0;
			m_downBandwidth = 0.0;
			m_tunDetailsStr = null;
			m_userName = "";
			m_maxConnCount = 0;
			m_maxBandwidth = 0;
			m_userAuthenticated = false;
			m_updateThread = null;
			m_updateMtx = new Mutex();
			m_shutDownMtx = new Mutex();
			m_shutDown = false;
			m_mainWindow = mainWindow;

			// Initialise GUI
			InitializeComponent();
			setupGUI();

			// Launch update thread
			m_updateThread = new Thread(new ThreadStart(updateDisplay));
			m_updateThread.Start();
		}


		/********************/
		/* Public Interface */
		/********************/


		/***********/
		/* Methods */
		/***********/

		// Perform cleanup & shutdown
		public void shutdown()
		{
			// Take locks
			Monitor.Enter(m_updateMtx);
			Monitor.Enter(m_shutDownMtx);

			// Signal we are no longer running
			m_shutDown = true;

			// Wakeup server thread & wait for it to finish
			if(m_updateThread != null) {
				Monitor.Pulse(m_updateMtx);
				Monitor.Exit(m_updateMtx);
				Monitor.Wait(m_shutDownMtx);
				Monitor.Exit(m_shutDownMtx);
				m_updateThread.Join();
				m_updateThread = null;
			}
			else {
				Monitor.Exit(m_updateMtx);
				Monitor.Exit(m_shutDownMtx);
			}

			// Notify main window we're done
			m_mainWindow.viewClientTunnelDetailsClosed(this);
		}


		/*********************/
		/* Private Interface */
		/*********************/


		/***********/
		/* Methods */
		/***********/

		// Read tunnel status values
		private void getTunnelStatus()
		{
			Server server = m_glob.cfg().getServer(m_tunNo);
			//SideConfig sideConfig = m_glob.cfg().getServerConfig(m_tunNo);
			//ClientSideConfig cfg = (ClientSideConfig)sideConfig;

			// Get connection counts
			if(server != null) {
				Tunneler tunneler = server.getTunneler();
				if(tunneler != null) {
					// Get active tunnel IDs
					ArrayList tids = new ArrayList();
					tunneler.getActiveTunnelIDs(tids);

					// Get stats common across all active tunnels
					m_userAuthenticated = false;
					m_userName = "";
					m_maxConnCount = 0;
					m_maxBandwidth = 0;
					m_upBandwidth = 0.0;
					m_downBandwidth = 0.0;
					if(tids.Count > 0) {
						TunnelID tid = (TunnelID)tids[0];
						TunnelStats stats = tunneler.getTunnelStats(tid);
						if(stats != null) {
							// User details
							User user = stats.getUser();
							m_userAuthenticated = user.getAuthenticated(null);
							m_userName = user.getName();
							m_maxConnCount = (int)user.getQuotas().getNoTunnels();
							m_maxBandwidth = (int)user.getQuotas().getBandwidth();

							// Bandidth usage
							m_upBandwidth = (double)user.getAvgUpBandwidth() / 1024;
							m_downBandwidth = (double)user.getAvgDownBandwidth() / 1024;
						}
					}

					// Get stats for each active tunnel
					m_inConnCount = tunneler.getNoActiveTunnels();
					m_outConnCount = 0;
					m_tunDetailsStr = new StringBuilder();
					for(int tit = 0; tit < tids.Count; ++tit) {
						TunnelID tid = (TunnelID)tids[tit];

						// Only count connected connections
						ArrayList filt = new ArrayList();
						filt.Add(new Tunnel.SelRightConn());
						filt.Add(new Tunnel.SelConnectedConn());
						m_outConnCount += tunneler.getTunnelConnectionCount(tid, filt);

						// Get tunnel details for display
						TunnelStats stats = tunneler.getTunnelStats(tid);
						if(stats != null) {
							// ID
							StringBuilder idStr = new StringBuilder();
							idStr.AppendFormat("{0}:", tid.getID());

							// Connection state
							StringBuilder cstateStr = new StringBuilder();
							cstateStr.AppendFormat("{0}", stats.getConnState());
							if(stats.isTest()) {
								cstateStr.AppendFormat(" (Testing: {0})", stats.getTestState());
							}

							// Tunnel destination
							StringBuilder destStr = new StringBuilder();
							destStr.AppendFormat("Dest: {0}", stats.getDestAddr());

							// Byte counts
							StringBuilder rawByteStr = new StringBuilder();
							rawByteStr.AppendFormat("Raw Data In: {0}, Out: {1}", stats.getRawBytesIn(), stats.getRawBytesOut());
							StringBuilder httpByteStr = new StringBuilder();
							httpByteStr.AppendFormat("HTTP Data In: {0}, Out: {1}", stats.getHTTPBytesIn(), stats.getHTTPBytesOut());

							// Format details
							if(stats.isTest()) {
								String str1 = idStr.ToString().PadRight(5);
								String str2 = cstateStr.ToString();
								m_tunDetailsStr.AppendFormat("{0} {1}", str1, str2);
							}
							else {
								String str1 = idStr.ToString().PadRight(5);
								String str2 = cstateStr.ToString().PadRight(11);
								String str3 = destStr.ToString().PadRight(28);
								String str4 = rawByteStr.ToString().PadRight(33);
								String str5 = httpByteStr.ToString().PadRight(33);
								m_tunDetailsStr.AppendFormat("{0} {1} {2} {3} {4}", str1, str2, str3, str4, str5);
							}

							// Newline
							m_tunDetailsStr.AppendLine();
						}
					}
				}
			}

			// Work out general tunnel status from connection counts
			m_tunConnStatus = "Unknown";
			m_tunConnStatusColor = Color.Gray;
			if(m_inConnCount == 0) {
				// Got no clients currently connected
				if(m_outConnCount == 0) {
					m_tunConnStatus = "Inactive (No connected clients)";
					m_tunConnStatusColor = Color.SlateBlue;
				}
				else {
					m_tunConnStatus = "Closing (No remaining connected clients)";
					m_tunConnStatusColor = Color.LightYellow;
				}
			}
			else {
				// Got some connected clients
				if(m_outConnCount == 0) {
					m_tunConnStatus = "Launching (Trying to connect to tunnel server)";
					m_tunConnStatusColor = Color.Orange;
				}
				else {
					m_tunConnStatus = "Active";
					m_tunConnStatusColor = Color.LimeGreen;
				}
			}
		}


		// Setup GUI from tunnel state
		private void setupGUI()
		{
			// Get values to show
			getTunnelStatus();

			// Set tunnel status text
			setLabelText(m_tunConnStatus, m_tunConnStatusColor, tunnelConnectionStatusDisplay);

			// Set authenticated user name
			if(m_userAuthenticated)
				setLabelText(m_userName, authUserDisplay.BackColor, authUserDisplay);
			else
				setLabelText("Not Authenticated", authUserDisplay.BackColor, authUserDisplay);

			// Set quotas
			if(m_maxConnCount != 0)
				setLabelText(m_maxConnCount.ToString(), maxTunnelsDisplay.BackColor, maxTunnelsDisplay);
			else
				setLabelText("--", maxTunnelsDisplay.BackColor, maxTunnelsDisplay);

			if(m_maxBandwidth != 0)
				setLabelText(m_maxBandwidth.ToString() + " Kb/s", maxBandwidthDisplay.BackColor, maxBandwidthDisplay);
			else
				setLabelText("--", maxBandwidthDisplay.BackColor, maxBandwidthDisplay);

			// Set tunneled connection count text
			setLabelText(m_inConnCount.ToString(), inConnectionCountDisplay.BackColor, inConnectionCountDisplay);

			// Set current upload/download bandwidth text
			StringBuilder ubwStr = new StringBuilder();
			ubwStr.AppendFormat("{0:F2} Kb/s", m_upBandwidth);
			setLabelText(ubwStr.ToString(), bandwidthUpDisplay.BackColor, bandwidthUpDisplay);
			StringBuilder dbwStr = new StringBuilder();
			dbwStr.AppendFormat("{0:F2} Kb/s", m_downBandwidth);
			setLabelText(dbwStr.ToString(), bandwidthDownDisplay.BackColor, bandwidthDownDisplay);

			// Set tunnel details list
			setTextBoxText(m_tunDetailsStr.ToString(), tunDetailsTextBox);
		}


		// Set some label text
		delegate void SetLabelTextDelegate(string text, Color col, Label label);
		private void setLabelText(string text, Color col, Label label)
		{
			if(label.InvokeRequired) {
				SetLabelTextDelegate dlg = new SetLabelTextDelegate(setLabelText);
				this.BeginInvoke(dlg, new object[] {text, col, label});
			}
			else {
				label.Text = text;
				label.BackColor = col;
			}
		}


		// Set text box text
		delegate void SetTextBoxTextDelegate(string text, TextBox box);
		private void setTextBoxText(string text, TextBox box)
		{
			if(box.InvokeRequired) {
				SetTextBoxTextDelegate dlg = new SetTextBoxTextDelegate(setTextBoxText);
				this.BeginInvoke(dlg, new object[] {text, box});
			}
			else {
				box.Text = text;
			}
		}


		// Run periodic updates for the display - Thread entry point
		private void updateDisplay()
		{
			// Take mutex
			Monitor.Enter(m_updateMtx);

			while(!m_shutDown) {
				// Sleep a while
				TimeSpan pollTime = new TimeSpan(0,0,0,0,UPDATE_TIME);
				Monitor.Wait(m_updateMtx, pollTime);

				// Update display
				if(!m_shutDown) {
					setupGUI();
				}
			}

			// Signal we have finished
			Monitor.Exit(m_updateMtx);
			Monitor.Enter(m_shutDownMtx);
			Monitor.Pulse(m_shutDownMtx);
			Monitor.Exit(m_shutDownMtx);
		}


		/*************/
		/* Constants */
		/*************/

		// Time between display updates in milliseconds
		private const int				UPDATE_TIME			= 1000;


		/********/
		/* Data */
		/********/

		// Globals
		private Globals				m_glob;

		// Tunnel index we are viewing
		private int						m_tunNo;

		// Tunnel status values
		private string					m_tunConnStatus;
		private Color					m_tunConnStatusColor;
		private int						m_inConnCount;
		private int						m_outConnCount;
		private double					m_upBandwidth;
		private double					m_downBandwidth;
		private StringBuilder		m_tunDetailsStr;
		private string					m_userName;
		private int						m_maxConnCount;
		private int						m_maxBandwidth;
		private bool					m_userAuthenticated;

		// Update thread
		private Thread					m_updateThread;
		private Mutex					m_updateMtx;
		private Mutex					m_shutDownMtx;
		private bool					m_shutDown;

		// Reference to main window
		private MainWindowNew		m_mainWindow;


		/***************/
		/* Form Events */
		/***************/


		private void ViewClientTunnelForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			// Shutdown
			shutdown();
		}

	}
}
