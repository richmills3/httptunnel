using System;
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
	public partial class EditTunnelForm : Form
	{
		public EditTunnelForm(Globals glob, int tunNo, bool newTun)
		{
			m_glob = glob;
			m_newTun = newTun;
			m_gettingInitialConfig = true;
			m_closed = false;

			if(!newTun) {
				// Get values to display from config
				m_tunNo = tunNo;
				getConfigFromConfig();
			}
			else {
				// Create default tunnel config
				m_tunNo = m_glob.cfg().configureDefaultClient();
				getConfigFromConfig();
			}

			// Initialise full GUI
			InitializeComponent();
			setupGUI();

			m_gettingInitialConfig = false;
		}

		/********************/
		/* Public Interface */
		/********************/


		/*********************/
		/* Private Interface */
		/*********************/


		/***********/
		/* Methods */
		/***********/

		// Read current config values
		private void getConfigFromConfig()
		{
			SideConfig sideConfig = m_glob.cfg().getServerConfig(m_tunNo);

			// Client or server mode?
			if(sideConfig.isClient()) {
				// Set local comms parms from config
				ClientSideConfig cfg = (ClientSideConfig)sideConfig;
				m_cfgIsClient = true;
				m_cfgIsServer = false;
				m_cfgLocalIP = cfg.getListenIP();
				m_cfgServerIP = cfg.getServerIP();
				m_cfgSSL = cfg.getSSL();

				// Set tunnel type from config
				if(cfg.fixedTun()) {
					// Fixed tunnel
					m_cfgFixedTun = true;
					m_cfgSOCKSTun = false;
					m_cfgDestIP = cfg.getFixedDestIP().getHost();
					m_cfgDestPort = cfg.getFixedDestIP().getPort();
					m_cfgProtocol = cfg.getProtocol();
				}
				else {
					m_cfgFixedTun = false;
					m_cfgSOCKSTun = true;
					m_cfgProtocol = Enums.Protocol.TCP;
				}

				// Set proxy settings from config
				if(cfg.viaProxy()) {
					// Use proxy
					ProxySettings proxyCfg = cfg.getProxySettings();
					m_cfgViaProxy = true;
					m_cfgProxyIP = proxyCfg.getIP();

					// Proxy auth settings
					string proxyUser = proxyCfg.getUser();
					string proxyPasswd = proxyCfg.getPasswd();
					if(proxyUser.Length > 0 || proxyPasswd.Length > 0) {
						// Use proxy auth
						m_cfgProxyAuth = true;
						m_cfgProxyUser = proxyUser;
						m_cfgProxyPasswd = proxyPasswd;
					}
					else {
						m_cfgProxyAuth = false;
					}
				}
				else {
					m_cfgViaProxy = false;
				}

				// Set server auth settings from config
				ServerAuthSettings saCfg = cfg.getAuthenticator().getDefaultAuthSettings();
				string cliUser = saCfg.getUser();
				string cliPasswd = saCfg.getPasswd();
				if(cliUser.Length > 0 && cliPasswd.Length > 0) {
					// Use client/server auth
					m_cfgServerAuth = true;
					m_cfgServerAuthUser = cliUser;
					m_cfgServerAuthPasswd = cliPasswd;
				}
				else {
					m_cfgServerAuth = false;
				}
			}
			else {
				ServerSideConfig cfg = (ServerSideConfig)sideConfig;
				// Set local comms parms from config
				m_cfgIsServer = true;
				m_cfgIsClient = false;
				m_cfgLocalIP = cfg.getListenIP();
				m_cfgSSL = cfg.getSSL();
				if(m_cfgSSL) {
					// Get certificate and key files
					m_cfgSSLCert = cfg.getCertificate();
					m_cfgSSLCertKey = cfg.getCertificateKey();
				}
			}
		}

		// Rebuild configuration settings
		private void rebuildConfig()
		{
			if(m_cfgIsClient) {
				buildClientConfig();
			}
			else if(m_cfgIsServer) {
				buildServerConfig();
			}
			else {
				throw new ConfigError("Not configured as either a client or server");
			}
		}

		// Reconfigure as a client using current config
		private void buildClientConfig()
		{
			// Check common client config
			if(m_cfgLocalIP.getPort() <= 0 || m_cfgLocalIP.getPort() >= 65536)
				throw new ConfigError("The client local port must be between 1 & 65535");
			if(m_cfgServerIP.getHost().Length == 0)
				throw new ConfigError("You must specify the address of the tunnel server");
			if(m_cfgServerIP.getPort() <= 0 || m_cfgServerIP.getPort() >= 65536)
				throw new ConfigError("The tunnel server port must be between 1 & 65535");
			if(m_cfgServerAuth) {
				if(m_cfgServerAuthUser.Length == 0) {
					throw new ConfigError("When using server authentication, you must " +
						"specify the user name to login with");
				}
				if(m_cfgServerAuthPasswd.Length == 0) {
					throw new ConfigError("When using server authentication, you must " +
						"specify the password to login with");
				}
			}

			// Check proxy config
			if(m_cfgViaProxy) {
				if(m_cfgProxyIP.getHost().Length == 0) {
					throw new ConfigError("When using an explicit proxy, you must " +
						"specify the address of the proxy");
				}
				if(m_cfgProxyIP.getPort() <= 0 || m_cfgProxyIP.getPort() >= 65536) {
					throw new ConfigError("When using an explicit proxy, the proxy " +
						"port must be between 1 & 65535");
				}
				if(m_cfgProxyAuth) {
					if(m_cfgProxyUser.Length == 0) {
						throw new ConfigError("When using proxy authentication, you " +
							"must specify the user name to login with");
					}
					if(m_cfgProxyPasswd.Length == 0) {
						throw new ConfigError("When using proxy authentication, you " +
							"must specify the password to login with");
					}
				}
			}

			// Check fixed tunnel config
			if(!m_cfgSOCKSTun) {
				if(m_cfgDestIP.Length == 0) {
					throw new ConfigError("When using a direct tunnel, you must " +
						"specify the destination server address");
				}
				if(m_cfgDestPort <= 0 || m_cfgDestPort >= 65536) {
					throw new ConfigError("When using a direct tunnel, the destination " +
						"server port must be between 1 & 65535");
				}
			}

			// Get auth config values
			string svrAuthUser = "";
			string svrAuthPasswd = "";
			string pxyAuthUser = "";
			string pxyAuthPasswd = "";
			if(m_cfgServerAuth) {
				svrAuthUser = m_cfgServerAuthUser;
				svrAuthPasswd = m_cfgServerAuthPasswd;
			}
			if(m_cfgProxyAuth) {
				pxyAuthUser = m_cfgProxyUser;
				pxyAuthPasswd = m_cfgProxyPasswd;
			}

			// Configure as client
			if(m_cfgSOCKSTun) {
				// SOCKS tunnel
				if(m_cfgViaProxy) {
					// Via explicit proxy
					m_glob.cfg().reconfigureClient(m_tunNo, m_cfgProtocol, m_cfgSSL,
						m_cfgLocalIP, m_cfgServerIP,
						svrAuthUser, svrAuthPasswd, m_cfgTune, m_cfgProxyIP,
						pxyAuthUser, pxyAuthPasswd);
				}
				else {
					// No (or transparent) proxy
					m_glob.cfg().reconfigureClient(m_tunNo, m_cfgProtocol, m_cfgSSL,
						m_cfgLocalIP, m_cfgServerIP,
						svrAuthUser, svrAuthPasswd, m_cfgTune);
				}
			}
			else {
				// Direct tunnel
				if(m_cfgViaProxy) {
					// Via explicit proxy
					m_glob.cfg().reconfigureClient(m_tunNo, m_cfgProtocol, m_cfgSSL, false,
						m_cfgLocalIP, m_cfgServerIP,
						svrAuthUser, svrAuthPasswd, m_cfgDestIP, m_cfgDestPort, m_cfgTune,
						m_cfgProxyIP, pxyAuthUser, pxyAuthPasswd);
				}
				else {
					// No (or transparent) proxy
					m_glob.cfg().reconfigureClient(m_tunNo, m_cfgProtocol, m_cfgSSL, false,
						m_cfgLocalIP, m_cfgServerIP,
						svrAuthUser, svrAuthPasswd, m_cfgDestIP, m_cfgDestPort, m_cfgTune);
				}
			}
		}

		// Build server config
		private void buildServerConfig()
		{
			// Check server config
			if(m_cfgLocalIP.getPort() >= 1 && m_cfgLocalIP.getPort() <= 65535) {
				// Configure as a server
				m_glob.cfg().reconfigureServer(m_tunNo, m_cfgSSL, false, m_cfgSSLCert,
					m_cfgSSLCertKey, m_cfgLocalIP, "", "", false);
			}
			else {
				throw new ConfigError("The server local port must be between 1 & 65535");
			}
		}


		// Setup GUI controls from current config
		private void setupGUI()
		{
			// Client or server mode?
			if(m_cfgIsClient) {
				// Disable server widgets
				serverLocalCommsPanel.Enabled = false;
				serverRadioButton.Checked = false;
					
				// Enable constant client items
				clientRadioButton.Checked = true;
				clientLocalCommsPanel.Enabled = true;
				clientTypePanel.Enabled = true;
				clientProxyPanel.Enabled = true;
				clientServerAuthPanel.Enabled = true;

				// Set SSL from config
				sslCheckBox.Enabled = true;
				sslCheckBox.Checked = m_cfgSSL;

				// Set local comms parms from config
				clientLocalPortText.Text = m_cfgLocalIP.getPort().ToString();
				clientTunnelServerAddressText.Text = m_cfgServerIP.getHost();
				if(m_cfgServerIP.getPort() > 0)
					clientTunnelServerPortText.Text = m_cfgServerIP.getPort().ToString();

				// Set tunnel type from config
				if(m_cfgFixedTun) {
					// Fixed tunnel
					clientDirectRadioButton.Checked = true;
					clientDirectPanel.Enabled = true;
					clientDirectDestinationAddressText.Text = m_cfgDestIP;
					if(m_cfgDestPort > 0)
						clientDirectDestinationPortText.Text = m_cfgDestPort.ToString();
					udpCheckBox.Checked = (m_cfgProtocol == Enums.Protocol.UDP);
				}
				else {
					// SOCKS tunnel
					clientSOCKSRadioButton.Checked = true;
					clientDirectPanel.Enabled = false;
				}

				// Set proxy settings from config
				if(m_cfgViaProxy) {
					// Use proxy
					clientTunnelViaProxyCheckBox.Checked = true;
					clientProxyAddressPanel.Enabled = true;
					clientProxyAddressText.Text = m_cfgProxyIP.getHost();
					if(m_cfgProxyIP.getPort() > 0)
						clientProxyPortText.Text = m_cfgProxyIP.getPort().ToString();

					// Proxy auth settings
					if(m_cfgProxyAuth) {
						// Use proxy auth
						clientUseProxyAuthCheckBox.Checked = true;
						clientProxyAuthPanel.Enabled = true;
						clientProxyAuthLoginText.Text = m_cfgProxyUser;
						clientProxyAuthPasswordText.Text = m_cfgProxyPasswd;
					}
					else {
						// No proxy auth
						clientUseProxyAuthCheckBox.Checked = false;
						clientProxyAuthPanel.Enabled = false;
					}
				}
				else {
					// No proxy
					clientTunnelViaProxyCheckBox.Checked = false;
					clientProxyAddressPanel.Enabled = false;
				}

				// Set server auth settings from config
				if(m_cfgServerAuth) {
					// Use client/server auth
					clientServerAuthCheckBox.Checked = true;
					clientServerAuthLoginPanel.Enabled = true;
					clientServerAuthLoginText.Text = m_cfgServerAuthUser;
					clientServerAuthPasswordText.Text = m_cfgServerAuthPasswd;
				}
				else {
					// No client/server auth
					clientServerAuthCheckBox.Checked = false;
					clientServerAuthLoginPanel.Enabled = false;
				}
			}

			else if(m_cfgIsServer) {
				// Disable client widgets
				clientRadioButton.Checked = false;
				clientLocalCommsPanel.Enabled = false;
				clientTypePanel.Enabled = false;
				clientProxyPanel.Enabled = false;
				clientServerAuthPanel.Enabled = false;
				sslCheckBox.Checked = false;
				sslCheckBox.Enabled = false;

				// Enable server widgets
				serverRadioButton.Checked = true;
				serverLocalCommsPanel.Enabled = true;

				// Set local comms parms from config
				if(m_cfgLocalIP.getPort() > 0)
					serverPortText.Text = m_cfgLocalIP.getPort().ToString();
			}
		}

		
		// Get config from GUI
		private void getConfigFromGUI()
		{
			// Client or server mode?
			if(clientRadioButton.Checked) {
				m_cfgIsClient = true;
				m_cfgIsServer = false;

				// Client settings
				m_cfgSSL = sslCheckBox.Checked;

				if(clientTunnelServerAddressText.Text.Length > 0)
					m_cfgServerIP.setHost(clientTunnelServerAddressText.Text);
				try {
					m_cfgServerIP.setPort(UInt32.Parse(clientTunnelServerPortText.Text));
					m_cfgLocalIP.setPort(UInt32.Parse(clientLocalPortText.Text));
				} catch(Exception) {}

				if(clientSOCKSRadioButton.Checked) {
					// SOCKS tunnel
					m_cfgSOCKSTun = true;
					m_cfgFixedTun = false;
					m_cfgProtocol = Enums.Protocol.TCP;
					if(clientTunnelViaProxyCheckBox.Checked) {
						// Via explicit proxy
						m_cfgViaProxy = true;
						if(clientProxyAddressText.Text.Length > 0)
							m_cfgProxyIP.setHost(clientProxyAddressText.Text);
						try {
							m_cfgProxyIP.setPort(UInt32.Parse(clientProxyPortText.Text));
						} catch(Exception) {}

						if(clientUseProxyAuthCheckBox.Checked) {
							// Using proxy auth
							m_cfgProxyAuth = true;
							if(clientProxyAuthLoginText.Text.Length > 0)
								m_cfgProxyUser = clientProxyAuthLoginText.Text;
							if(clientProxyAuthPasswordText.Text.Length > 0)
								m_cfgProxyPasswd = clientProxyAuthPasswordText.Text;
						}
						else {
							m_cfgProxyAuth = false;
						}
					}
					else {
						// No (or transparent) proxy
						m_cfgViaProxy = false;
					}
				}
				else {
					// Direct tunnel
					m_cfgFixedTun = true;
					m_cfgSOCKSTun = false;
					if(udpCheckBox.Checked)
						m_cfgProtocol = Enums.Protocol.UDP;
					else
						m_cfgProtocol = Enums.Protocol.TCP;

					if(clientDirectDestinationAddressText.Text.Length > 0)
						m_cfgDestIP = clientDirectDestinationAddressText.Text;
					try {
						m_cfgDestPort = UInt32.Parse(clientDirectDestinationPortText.Text);
					} catch(Exception) {}

					if(clientTunnelViaProxyCheckBox.Checked) {
						// Via explicit proxy
						m_cfgViaProxy = true;
						if(clientProxyAddressText.Text.Length > 0)
							m_cfgProxyIP.setHost(clientProxyAddressText.Text);
						try {
							m_cfgProxyIP.setPort(UInt32.Parse(clientProxyPortText.Text));
						} catch(Exception) {}

						if(clientUseProxyAuthCheckBox.Checked) {
							// Using proxy auth
							m_cfgProxyAuth = true;
							if(clientProxyAuthLoginText.Text.Length > 0)
								m_cfgProxyUser = clientProxyAuthLoginText.Text;
							if(clientProxyAuthPasswordText.Text.Length > 0)
								m_cfgProxyPasswd = clientProxyAuthPasswordText.Text;
						}
						else {
							m_cfgProxyAuth = false;
						}
					}
					else {
						// No (or transparent) proxy
						m_cfgViaProxy = false;
					}
				}

				// Configure client/server auth
				if(clientServerAuthCheckBox.Checked) {
					m_cfgServerAuth = true;
					if(clientServerAuthLoginText.Text.Length > 0)
						m_cfgServerAuthUser = clientServerAuthLoginText.Text;
					if(clientServerAuthPasswordText.Text.Length > 0)
						m_cfgServerAuthPasswd = clientServerAuthPasswordText.Text;
				}
				else {
					m_cfgServerAuth = false;
				}
			}

			else if(serverRadioButton.Checked) {
				m_cfgIsClient = false;
				m_cfgIsServer = true;

				// Server settings
				try {
					m_cfgSSL = false;
					m_cfgLocalIP.setPort(80);
					m_cfgLocalIP.setPort(UInt32.Parse(serverPortText.Text));
				} catch(Exception) {}
			}
		}


		// Tidy up and close
		private void closeEdit(bool discardChanges)
		{
			if(!m_closed) {
				m_closed = true;

				// Discard changes?
				if(discardChanges) {
					// Was this a new tunnel?
					if(m_newTun) {
						// Don't need to keep the tunnel config
						m_glob.cfg().destroyNamedLocalServer(m_tunNo);
					}
				}

				// Close this dialog
				Close();
			}
		}


		/********/
		/* Data */
		/********/

		// Globals
		private Globals			m_glob;

		// Tunnel index we are editing
		private int					m_tunNo;

		// Are we editing a new tunnel or an exisiting tunnel?
		private bool				m_newTun;

		// Are we setting up initial config?
		private bool				m_gettingInitialConfig;

		// Have we closed?
		private bool				m_closed;

		// Config values to display
		private bool				m_cfgIsClient = false;
		private bool				m_cfgIsServer = false;
		private bool				m_cfgFixedTun = false;
		private bool				m_cfgSOCKSTun = false;
		private IPAddr				m_cfgServerIP = new IPAddr("127.0.0.1", 80);
		private IPAddr				m_cfgLocalIP = new IPAddr("", 1080);
		private Enums.Protocol	m_cfgProtocol = Enums.Protocol.TCP;
		private bool				m_cfgViaProxy = false;
		private IPAddr				m_cfgProxyIP = new IPAddr("", 0);
		private bool				m_cfgProxyAuth = false;
		private string				m_cfgProxyUser = "";
		private string				m_cfgProxyPasswd = "";
		private string				m_cfgDestIP = "";
		private uint				m_cfgDestPort = 0;
		private bool				m_cfgServerAuth = false;
		private string				m_cfgServerAuthUser = "";
		private string				m_cfgServerAuthPasswd = "";
		private string				m_cfgTune = "";
		private bool				m_cfgSSL = false;
		private string				m_cfgSSLCert = "";
		private string				m_cfgSSLCertKey = "";


		/***************/
		/* Form Events */
		/***************/


		private void clientRadioButton_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				if(clientRadioButton.Checked) {
					// Configure as a client & update GUI
					getConfigFromGUI();
					setupGUI();
				}
			}
		}

		private void serverRadioButton_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				if(serverRadioButton.Checked) {
					// Configure as a server and update GUI
					getConfigFromGUI();
					setupGUI();
				}
			}
		}

		private void clientSOCKSRadioButton_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				if(clientSOCKSRadioButton.Checked) {
					// Configure as SOCKS client & update GUI
					getConfigFromGUI();
					setupGUI();
				}
			}
		}

		private void clientDirectRadioButton_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				if(clientDirectRadioButton.Checked) {
					// Configure as direct client & update GUI
					getConfigFromGUI();
					setupGUI();
				}
			}
		}

		private void clientTunnelViaProxyCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				// Configure as going via a proxy & update GUI
				getConfigFromGUI();
				setupGUI();
			}
		}

		private void clientUseProxyAuthCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				// Configure with client proxy auth & update GUI
				getConfigFromGUI();
				setupGUI();
			}
		}

		private void clientServerAuthCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				// Configure with client/server auth & update GUI
				getConfigFromGUI();
				setupGUI();
			}
		}

		private void saveAndApplyButton_Click(object sender, EventArgs e)
		{
			bool doSave = true;
			if(!m_newTun) {
				doSave = (MessageBox.Show("Applying new config settings will cause this " +
					"tunnel to be dropped and restarted. Are you sure you " +
					"want to proceed?", "Confirm whether to replace config",
					MessageBoxButtons.OKCancel) == DialogResult.OK);
			}

			if(doSave) {
				bool close = true;

				// Fetch current config from GUI
				getConfigFromGUI();

				// Try constructing new config based on current values
				try {
					// Construct new config based on current values
					rebuildConfig();

					try {
						// Save new config
						m_glob.cfg().dumpToFile();
					}
					catch(ConfigError ex) {
						MessageBox.Show("An error occurred while trying to save the new config: " +
							ex.Message);
					}
				}
				catch(ConfigError ex) {
					MessageBox.Show("An error occurred while trying to apply the new config: " +
						ex.Message);
					close = false;
				}
				catch(TunnelError ex) {
					MessageBox.Show("An error occurred while restarting the tunnel: " +
						ex.Message);
					close = false;
				}

				if(close) {
					// Close this dialog
					closeEdit(false);
				}
			}
		}

		private void cancelButton_Click(object sender, EventArgs e)
		{
			// Just close
			closeEdit(true);
		}

		private void EditTunnelForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			// Just close
			closeEdit(true);
		}

		private void sslCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				// Configure with SSL & update GUI
				if(clientTunnelServerAddressText.Text.Contains("my.host.com")) {
					if(sslCheckBox.Checked) {
						clientTunnelServerPortText.Text = "443";
					}
					else {
						clientTunnelServerPortText.Text = "80";
					}
				}

				getConfigFromGUI();
				setupGUI();
			}
		}

	}
}
