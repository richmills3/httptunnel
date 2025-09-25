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
	public partial class ViewServerTunnelForm : Form
	{
		public ViewServerTunnelForm(Globals glob, MainWindowNew mainWindow, int tunNo)
		{
			m_glob = glob;
			m_tunNo = tunNo;
			m_tunConnStatus = "Unknown";
			m_tunConnStatusColor = Color.Gray;
			m_inConnCount = 0;
			m_outConnCount = 0;
			m_tunCount = 0;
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
			m_mainWindow.viewServerTunnelDetailsClosed(this);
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
			//ServerSideConfig cfg = (ServerSideConfig)sideConfig;

			// Get connection counts
			if(server != null) {
				Tunneler tunneler = server.getTunneler();
				if(tunneler != null) {
					// Get active tunnel IDs
					ArrayList tids = new ArrayList();
					tunneler.getActiveTunnelIDs(tids);

					// Get count of active tunnels
					m_tunCount = tids.Count;

					// Get stats for each active tunnel
					m_inConnCount = 0;
					m_outConnCount = 0;
					for(int tit = 0; tit < tids.Count; ++tit) {
						TunnelID tid = (TunnelID)tids[tit];

						// Only count connected incoming connections
						ArrayList filt = new ArrayList();
						filt.Add(new Tunnel.SelLeftConn());
						filt.Add(new Tunnel.SelConnectedConn());
						m_inConnCount += tunneler.getTunnelConnectionCount(tid, filt);

						// Only count connected outgoing connections
						filt = new ArrayList();
						filt.Add(new Tunnel.SelRightConn());
						filt.Add(new Tunnel.SelConnectedConn());
						m_outConnCount += tunneler.getTunnelConnectionCount(tid, filt);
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
					m_tunConnStatus = "Closing (No connected clients)";
					m_tunConnStatusColor = Color.LightYellow;
				}
			}
			else {
				// Got some connected clients
				if(m_outConnCount == 0) {
					m_tunConnStatus = "Launching (Connecting to tunnel endpoint)";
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

			// Set tunnel count text
			setLabelText(m_tunCount.ToString(), tunnelCountDisplay.BackColor, tunnelCountDisplay);

			// Set tunneled connection count text
			setLabelText(m_inConnCount.ToString(), inConnectionCountDisplay.BackColor, inConnectionCountDisplay);
			setLabelText(m_outConnCount.ToString(), outConnectionCountDisplay.BackColor, outConnectionCountDisplay);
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
		private int						m_tunCount;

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


		private void ViewServerTunnelForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			// Shutdown
			shutdown();
		}

	}
}
