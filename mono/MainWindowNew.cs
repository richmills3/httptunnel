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
	public partial class MainWindowNew : Form
	{
		public MainWindowNew()
		{
			// Get global config values
			m_glob = HTTPTunneler.Get().GetGlobals();
			m_viewCliForms = new ArrayList();
			m_viewSvrForms = new ArrayList();

			// Kick off tunneling
			HTTPTunneler.Get().Start();

			// Get values to display from config
			getConfigFromConfig();

			// Initialise full GUI
			InitializeComponent();
			setupGUI();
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
			try {
				lock(this) {
					// Close any open view client tunnel detail forms
					while(m_viewCliForms.Count > 0) {
						// Remove form
						ViewClientTunnelForm form = (ViewClientTunnelForm)m_viewCliForms[0];
						m_viewCliForms.RemoveAt(0);

						// Close form
						if(form.IsDisposed)
							form.Close();
						else
							form.shutdown();
					}

					// Close any open view server tunnel detail forms
					while(m_viewSvrForms.Count > 0) {
						// Remove form
						ViewServerTunnelForm form = (ViewServerTunnelForm)m_viewSvrForms[0];
						m_viewSvrForms.RemoveAt(0);

						// Close form
						if(form.IsDisposed)
							form.Close();
						else
							form.shutdown();
					}
				}

				// Stop tunnelling
				HTTPTunneler.Get().Stop();
			}
			catch(TunnelError) {}
		}


		// Notifiction that a child client view tunnel details form has closed
		public void viewClientTunnelDetailsClosed(ViewClientTunnelForm vtdf)
		{
			// Find and remove reference to this form
			lock(this) {
				int idx = m_viewCliForms.IndexOf(vtdf);
				if(idx >= 0) {
					m_viewCliForms.RemoveAt(idx);
				}
			}
		}

		// Notifiction that a child server view tunnel details form has closed
		public void viewServerTunnelDetailsClosed(ViewServerTunnelForm vtdf)
		{
			// Find and remove reference to this form
			lock(this) {
				int idx = m_viewSvrForms.IndexOf(vtdf);
				if(idx >= 0) {
					m_viewSvrForms.RemoveAt(idx);
				}
			}
		}


		/*********************/
		/* Private Interface */
		/*********************/


		/***********/
		/* Methods */
		/***********/

		// Read current config values
		private void getConfigFromConfig()
		{
			m_tunnelStatusStrings = m_glob.cfg().getServerStatusStrings();
		}

		// Setup GUI controls from current config
		private void setupGUI()
		{
			m_tunnelSelected = -1;
			editTunnelButton.Enabled = false;
			deleteTunnelButton.Enabled = false;
			viewTunnelButton.Enabled = false;

			tunnelsListBox.Items.Clear();
			tunnelsListBox.Items.AddRange(m_tunnelStatusStrings);
		}


		/********/
		/* Data */
		/********/

		// Globals
		private Globals				m_glob;

		// The config to show
		private string[]				m_tunnelStatusStrings = null;
		private int						m_tunnelSelected = -1;

		// Any open view tunnel detail windows
		private ArrayList				m_viewCliForms;
		private ArrayList				m_viewSvrForms;


		private void menuItemAbout_Click(object sender, EventArgs e)
		{
			StringBuilder about = new StringBuilder();
			about.AppendFormat("FireDrill HTTP Tunneling Software, Version {0}\n\n", Globals.LIBVERSION);
			about.AppendFormat("Built against {0}\n\n", HTTPTunneler.GetLibBuildName());
			about.Append("(C) 2007,2008,2009,2013 The Linux Academy Ltd");
			MessageBox.Show(about.ToString());
		}

		private void menuItemExit_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void TunnelsListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			for(int i = 0; i < tunnelsListBox.Items.Count; ++i) {
				if(tunnelsListBox.GetSelected(i)) {
					m_tunnelSelected = i;
					break;
				}
			}

			if(m_tunnelSelected >= 0) {
				editTunnelButton.Enabled = true;
				deleteTunnelButton.Enabled = true;
				viewTunnelButton.Enabled = true;
			}
			else {
				editTunnelButton.Enabled = false;
				deleteTunnelButton.Enabled = false;
				viewTunnelButton.Enabled = false;
			}
		}

		private void editTunnelButton_Click(object sender, EventArgs e)
		{
			// Show tunnel config editor
			EditTunnelForm editTun = new EditTunnelForm(m_glob, m_tunnelSelected, false);
			editTun.ShowDialog(this);

			// Update display
			getConfigFromConfig();
			setupGUI();
		}

		private void addTunnelButton_Click(object sender, EventArgs e)
		{
			// Show tunnel config editor
			EditTunnelForm editTun = new EditTunnelForm(m_glob, 0, true);
			editTun.ShowDialog(this);

			// Update display
			getConfigFromConfig();
			setupGUI();
		}

		private void deleteTunnelButton_Click(object sender, EventArgs e)
		{
			// Get confirmation
			bool del = (MessageBox.Show("Are you sure you want to delete this tunnel?",
				"Confirm whether to delete tunnel", MessageBoxButtons.OKCancel)
				== DialogResult.OK);
			if(del) {
				// Delete tunnel
				m_glob.cfg().destroyNamedLocalServer(m_tunnelSelected);

				// Save new config
				try {
					m_glob.cfg().dumpToFile();
				}
				catch(ConfigError ex) {
					MessageBox.Show("An error occurred while trying to save the new config: " +
						ex.Message);
				}
			}

			// Update display
			getConfigFromConfig();
			setupGUI();
		}

#if false
		private void tunnelsListBox_DrawItem(object sender, DrawItemEventArgs e)
		{
			// Draw background
			e.DrawBackground();

			// Select brush color for item
			Brush myBrush = Brushes.Black;

			// Draw current item
			int index = e.Index;
			if(index >= 0) {
				e.Graphics.DrawString(((ListBox)sender).Items[e.Index].ToString(),
					e.Font, myBrush, e.Bounds, StringFormat.GenericDefault);
			}

			// Draw focus rectangle
			e.DrawFocusRectangle();
		}
#endif

		private void viewTunnelButton_Click(object sender, EventArgs e)
		{
			// Show tunnel status view
			SideConfig sideConfig = m_glob.cfg().getServerConfig(m_tunnelSelected);
			if(sideConfig.isClient()) {
				ViewClientTunnelForm viewTun = new ViewClientTunnelForm(m_glob, this, m_tunnelSelected);
				viewTun.Show();
				m_viewCliForms.Add(viewTun);
			}
			else {
				ViewServerTunnelForm viewTun = new ViewServerTunnelForm(m_glob, this, m_tunnelSelected);
				viewTun.Show();
				m_viewSvrForms.Add(viewTun);
			}
		}

		private void MainWindowNew_FormClosed(object sender, FormClosedEventArgs e)
		{
			// Shut everything down cleanly
			shutdown();
		}

		private void menuItemConfigure_Click(object sender, EventArgs e)
		{
			// Global configuration dialog
			EditConfigForm editConfig = new EditConfigForm(m_glob);
			editConfig.ShowDialog();
		}

	}
}
