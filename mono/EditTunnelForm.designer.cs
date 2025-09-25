namespace FireDrill
{
    public partial class EditTunnelForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			  this.components = new System.ComponentModel.Container();
			  System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditTunnelForm));
			  this.clientRadioButton = new System.Windows.Forms.RadioButton();
			  this.serverRadioButton = new System.Windows.Forms.RadioButton();
			  this.serverPortLabel = new System.Windows.Forms.Label();
			  this.panel1 = new System.Windows.Forms.Panel();
			  this.sslCheckBox = new System.Windows.Forms.CheckBox();
			  this.operationModeLabel = new System.Windows.Forms.Label();
			  this.serverLocalCommsPanel = new System.Windows.Forms.Panel();
			  this.serverPortText = new System.Windows.Forms.TextBox();
			  this.clientTypePanel = new System.Windows.Forms.Panel();
			  this.clientDirectPanel = new System.Windows.Forms.Panel();
			  this.udpCheckBox = new System.Windows.Forms.CheckBox();
			  this.clientDirectDestinationPortText = new System.Windows.Forms.TextBox();
			  this.clientDirectDestinationPortLabel = new System.Windows.Forms.Label();
			  this.clientDirectDestinationAddressLabel = new System.Windows.Forms.Label();
			  this.clientDirectDestinationAddressText = new System.Windows.Forms.TextBox();
			  this.clientTunnelTypeLabel = new System.Windows.Forms.Label();
			  this.clientSOCKSRadioButton = new System.Windows.Forms.RadioButton();
			  this.clientDirectRadioButton = new System.Windows.Forms.RadioButton();
			  this.clientTunnelServerPortText = new System.Windows.Forms.TextBox();
			  this.clientLocalPortText = new System.Windows.Forms.TextBox();
			  this.clientTunnelServerPortLabel = new System.Windows.Forms.Label();
			  this.clientTunnelServerAddressText = new System.Windows.Forms.TextBox();
			  this.clientTunnelServerAddressLabel = new System.Windows.Forms.Label();
			  this.clientLocalPortLabel = new System.Windows.Forms.Label();
			  this.clientLocalCommsPanel = new System.Windows.Forms.Panel();
			  this.clientProxyPanel = new System.Windows.Forms.Panel();
			  this.clientProxyAddressPanel = new System.Windows.Forms.Panel();
			  this.clientProxyAuthPanel = new System.Windows.Forms.Panel();
			  this.clientProxyAuthPasswordText = new System.Windows.Forms.TextBox();
			  this.clientProxyAuthPasswordLabel = new System.Windows.Forms.Label();
			  this.clientProxyAuthLoginText = new System.Windows.Forms.TextBox();
			  this.clientProxyAuthLoginLabel = new System.Windows.Forms.Label();
			  this.clientProxyPortLabel = new System.Windows.Forms.Label();
			  this.clientProxyPortText = new System.Windows.Forms.TextBox();
			  this.clientProxyAddressText = new System.Windows.Forms.TextBox();
			  this.clientUseProxyAuthCheckBox = new System.Windows.Forms.CheckBox();
			  this.clientProxyAddressLabel = new System.Windows.Forms.Label();
			  this.clientTunnelViaProxyCheckBox = new System.Windows.Forms.CheckBox();
			  this.clientProxySettingsLabel = new System.Windows.Forms.Label();
			  this.clientServerAuthPanel = new System.Windows.Forms.Panel();
			  this.clientServerAuthLoginPanel = new System.Windows.Forms.Panel();
			  this.clientServerAuthPasswordText = new System.Windows.Forms.TextBox();
			  this.clientServerAuthLoginLabel = new System.Windows.Forms.Label();
			  this.clientServerAuthLoginText = new System.Windows.Forms.TextBox();
			  this.clientServerAuthPasswordLabel = new System.Windows.Forms.Label();
			  this.clientServerAuthCheckBox = new System.Windows.Forms.CheckBox();
			  this.clientServerAuthLabel = new System.Windows.Forms.Label();
			  this.panel7 = new System.Windows.Forms.Panel();
			  this.cancelButton = new System.Windows.Forms.Button();
			  this.saveAndApplyButton = new System.Windows.Forms.Button();
			  this.serverPanel = new System.Windows.Forms.Panel();
			  this.clientPanel = new System.Windows.Forms.Panel();
			  this.clientModeToolTip = new System.Windows.Forms.ToolTip(this.components);
			  this.panel1.SuspendLayout();
			  this.serverLocalCommsPanel.SuspendLayout();
			  this.clientTypePanel.SuspendLayout();
			  this.clientDirectPanel.SuspendLayout();
			  this.clientLocalCommsPanel.SuspendLayout();
			  this.clientProxyPanel.SuspendLayout();
			  this.clientProxyAddressPanel.SuspendLayout();
			  this.clientProxyAuthPanel.SuspendLayout();
			  this.clientServerAuthPanel.SuspendLayout();
			  this.clientServerAuthLoginPanel.SuspendLayout();
			  this.panel7.SuspendLayout();
			  this.serverPanel.SuspendLayout();
			  this.clientPanel.SuspendLayout();
			  this.SuspendLayout();
			  // 
			  // clientRadioButton
			  // 
			  this.clientRadioButton.AutoSize = true;
			  this.clientRadioButton.Location = new System.Drawing.Point(119, 7);
			  this.clientRadioButton.Name = "clientRadioButton";
			  this.clientRadioButton.Size = new System.Drawing.Size(81, 17);
			  this.clientRadioButton.TabIndex = 0;
			  this.clientRadioButton.TabStop = true;
			  this.clientRadioButton.Text = "Client Mode";
			  this.clientModeToolTip.SetToolTip(this.clientRadioButton, resources.GetString("clientRadioButton.ToolTip"));
			  this.clientRadioButton.UseVisualStyleBackColor = true;
			  this.clientRadioButton.CheckedChanged += new System.EventHandler(this.clientRadioButton_CheckedChanged);
			  // 
			  // serverRadioButton
			  // 
			  this.serverRadioButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			  this.serverRadioButton.AutoSize = true;
			  this.serverRadioButton.Enabled = false;
			  this.serverRadioButton.Location = new System.Drawing.Point(204, 7);
			  this.serverRadioButton.Name = "serverRadioButton";
			  this.serverRadioButton.Size = new System.Drawing.Size(86, 17);
			  this.serverRadioButton.TabIndex = 1;
			  this.serverRadioButton.TabStop = true;
			  this.serverRadioButton.Text = "Server Mode";
			  this.clientModeToolTip.SetToolTip(this.serverRadioButton, "Setup the server end of a tunnel.\r\n\r\nA server tunnel is one that allows\r\nincoming" +
						 " client tunnels to connect\r\nto it and tunnel via it.");
			  this.serverRadioButton.UseVisualStyleBackColor = true;
			  this.serverRadioButton.Click += new System.EventHandler(this.serverRadioButton_CheckedChanged);
			  // 
			  // serverPortLabel
			  // 
			  this.serverPortLabel.AutoSize = true;
			  this.serverPortLabel.Location = new System.Drawing.Point(12, 10);
			  this.serverPortLabel.Name = "serverPortLabel";
			  this.serverPortLabel.Size = new System.Drawing.Size(108, 13);
			  this.serverPortLabel.TabIndex = 3;
			  this.serverPortLabel.Text = "Server Listening Port:";
			  this.clientModeToolTip.SetToolTip(this.serverPortLabel, "Port for tunnel server to listen on.\r\n\r\nThis specifies the local TCP port on\r\nwhi" +
						 "ch the tunnel server will listen for\r\nconnections from client tunnels.");
			  // 
			  // panel1
			  // 
			  this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			  this.panel1.Controls.Add(this.sslCheckBox);
			  this.panel1.Controls.Add(this.operationModeLabel);
			  this.panel1.Controls.Add(this.clientRadioButton);
			  this.panel1.Controls.Add(this.serverRadioButton);
			  this.panel1.Location = new System.Drawing.Point(12, 12);
			  this.panel1.Name = "panel1";
			  this.panel1.Size = new System.Drawing.Size(616, 33);
			  this.panel1.TabIndex = 4;
			  // 
			  // sslCheckBox
			  // 
			  this.sslCheckBox.AutoSize = true;
			  this.sslCheckBox.Location = new System.Drawing.Point(298, 8);
			  this.sslCheckBox.Name = "sslCheckBox";
			  this.sslCheckBox.Size = new System.Drawing.Size(155, 17);
			  this.sslCheckBox.TabIndex = 3;
			  this.sslCheckBox.Text = "Secure (HTTPS) Tunneling";
			  this.clientModeToolTip.SetToolTip(this.sslCheckBox, "Use encrypted (HTTPS) tunneling.\r\n\r\nWith this mode enabled, all traffic\r\nbetween " +
						 "the client and server ends\r\nof the tunnel will be encrypted.");
			  this.sslCheckBox.UseVisualStyleBackColor = true;
			  this.sslCheckBox.CheckedChanged += new System.EventHandler(this.sslCheckBox_CheckedChanged);
			  // 
			  // operationModeLabel
			  // 
			  this.operationModeLabel.AutoSize = true;
			  this.operationModeLabel.Location = new System.Drawing.Point(13, 9);
			  this.operationModeLabel.Name = "operationModeLabel";
			  this.operationModeLabel.Size = new System.Drawing.Size(100, 13);
			  this.operationModeLabel.TabIndex = 2;
			  this.operationModeLabel.Text = "Mode Of Operation:";
			  // 
			  // serverLocalCommsPanel
			  // 
			  this.serverLocalCommsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			  this.serverLocalCommsPanel.AutoSize = true;
			  this.serverLocalCommsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			  this.serverLocalCommsPanel.Controls.Add(this.serverPortText);
			  this.serverLocalCommsPanel.Controls.Add(this.serverPortLabel);
			  this.serverLocalCommsPanel.Location = new System.Drawing.Point(3, 3);
			  this.serverLocalCommsPanel.Name = "serverLocalCommsPanel";
			  this.serverLocalCommsPanel.Size = new System.Drawing.Size(194, 37);
			  this.serverLocalCommsPanel.TabIndex = 5;
			  // 
			  // serverPortText
			  // 
			  this.serverPortText.Location = new System.Drawing.Point(139, 7);
			  this.serverPortText.MaxLength = 5;
			  this.serverPortText.Name = "serverPortText";
			  this.serverPortText.Size = new System.Drawing.Size(50, 20);
			  this.serverPortText.TabIndex = 4;
			  // 
			  // clientTypePanel
			  // 
			  this.clientTypePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			  this.clientTypePanel.Controls.Add(this.clientDirectPanel);
			  this.clientTypePanel.Controls.Add(this.clientTunnelTypeLabel);
			  this.clientTypePanel.Controls.Add(this.clientSOCKSRadioButton);
			  this.clientTypePanel.Controls.Add(this.clientDirectRadioButton);
			  this.clientTypePanel.Location = new System.Drawing.Point(3, 73);
			  this.clientTypePanel.Name = "clientTypePanel";
			  this.clientTypePanel.Size = new System.Drawing.Size(404, 84);
			  this.clientTypePanel.TabIndex = 6;
			  // 
			  // clientDirectPanel
			  // 
			  this.clientDirectPanel.Controls.Add(this.udpCheckBox);
			  this.clientDirectPanel.Controls.Add(this.clientDirectDestinationPortText);
			  this.clientDirectPanel.Controls.Add(this.clientDirectDestinationPortLabel);
			  this.clientDirectPanel.Controls.Add(this.clientDirectDestinationAddressLabel);
			  this.clientDirectPanel.Controls.Add(this.clientDirectDestinationAddressText);
			  this.clientDirectPanel.Location = new System.Drawing.Point(3, 30);
			  this.clientDirectPanel.Name = "clientDirectPanel";
			  this.clientDirectPanel.Size = new System.Drawing.Size(396, 49);
			  this.clientDirectPanel.TabIndex = 13;
			  // 
			  // udpCheckBox
			  // 
			  this.udpCheckBox.AutoSize = true;
			  this.udpCheckBox.Location = new System.Drawing.Point(9, 29);
			  this.udpCheckBox.Name = "udpCheckBox";
			  this.udpCheckBox.Size = new System.Drawing.Size(85, 17);
			  this.udpCheckBox.TabIndex = 15;
			  this.udpCheckBox.Text = "Tunnel UDP";
			  this.clientModeToolTip.SetToolTip(this.udpCheckBox, resources.GetString("udpCheckBox.ToolTip"));
			  this.udpCheckBox.UseVisualStyleBackColor = true;
			  // 
			  // clientDirectDestinationPortText
			  // 
			  this.clientDirectDestinationPortText.Location = new System.Drawing.Point(343, 3);
			  this.clientDirectDestinationPortText.Name = "clientDirectDestinationPortText";
			  this.clientDirectDestinationPortText.Size = new System.Drawing.Size(50, 20);
			  this.clientDirectDestinationPortText.TabIndex = 14;
			  // 
			  // clientDirectDestinationPortLabel
			  // 
			  this.clientDirectDestinationPortLabel.AutoSize = true;
			  this.clientDirectDestinationPortLabel.Location = new System.Drawing.Point(308, 7);
			  this.clientDirectDestinationPortLabel.Name = "clientDirectDestinationPortLabel";
			  this.clientDirectDestinationPortLabel.Size = new System.Drawing.Size(29, 13);
			  this.clientDirectDestinationPortLabel.TabIndex = 13;
			  this.clientDirectDestinationPortLabel.Text = "Port:";
			  this.clientModeToolTip.SetToolTip(this.clientDirectDestinationPortLabel, "The destination port for direct tunnels.\r\n\r\nThis is the port for the ultimate des" +
						 "tination\r\nof tunneled connections over a direct client\r\ntunnel.\r\n");
			  // 
			  // clientDirectDestinationAddressLabel
			  // 
			  this.clientDirectDestinationAddressLabel.AutoSize = true;
			  this.clientDirectDestinationAddressLabel.Location = new System.Drawing.Point(6, 6);
			  this.clientDirectDestinationAddressLabel.Name = "clientDirectDestinationAddressLabel";
			  this.clientDirectDestinationAddressLabel.Size = new System.Drawing.Size(104, 13);
			  this.clientDirectDestinationAddressLabel.TabIndex = 10;
			  this.clientDirectDestinationAddressLabel.Text = "Destination Address:";
			  this.clientModeToolTip.SetToolTip(this.clientDirectDestinationAddressLabel, "The destination address for direct tunnels.\r\n\r\nThis is the IP address (or hostnam" +
						 "e) for the\r\nultimate destination of tunneled connections\r\nover a direct client t" +
						 "unnel.");
			  // 
			  // clientDirectDestinationAddressText
			  // 
			  this.clientDirectDestinationAddressText.Location = new System.Drawing.Point(159, 3);
			  this.clientDirectDestinationAddressText.Name = "clientDirectDestinationAddressText";
			  this.clientDirectDestinationAddressText.Size = new System.Drawing.Size(136, 20);
			  this.clientDirectDestinationAddressText.TabIndex = 11;
			  // 
			  // clientTunnelTypeLabel
			  // 
			  this.clientTunnelTypeLabel.AutoSize = true;
			  this.clientTunnelTypeLabel.Location = new System.Drawing.Point(9, 9);
			  this.clientTunnelTypeLabel.Name = "clientTunnelTypeLabel";
			  this.clientTunnelTypeLabel.Size = new System.Drawing.Size(63, 13);
			  this.clientTunnelTypeLabel.TabIndex = 12;
			  this.clientTunnelTypeLabel.Text = "Client Type:";
			  // 
			  // clientSOCKSRadioButton
			  // 
			  this.clientSOCKSRadioButton.AutoSize = true;
			  this.clientSOCKSRadioButton.Location = new System.Drawing.Point(78, 7);
			  this.clientSOCKSRadioButton.Name = "clientSOCKSRadioButton";
			  this.clientSOCKSRadioButton.Size = new System.Drawing.Size(61, 17);
			  this.clientSOCKSRadioButton.TabIndex = 1;
			  this.clientSOCKSRadioButton.TabStop = true;
			  this.clientSOCKSRadioButton.Text = "SOCKS";
			  this.clientModeToolTip.SetToolTip(this.clientSOCKSRadioButton, resources.GetString("clientSOCKSRadioButton.ToolTip"));
			  this.clientSOCKSRadioButton.UseVisualStyleBackColor = true;
			  this.clientSOCKSRadioButton.CheckedChanged += new System.EventHandler(this.clientSOCKSRadioButton_CheckedChanged);
			  // 
			  // clientDirectRadioButton
			  // 
			  this.clientDirectRadioButton.AutoSize = true;
			  this.clientDirectRadioButton.Location = new System.Drawing.Point(145, 7);
			  this.clientDirectRadioButton.Name = "clientDirectRadioButton";
			  this.clientDirectRadioButton.Size = new System.Drawing.Size(53, 17);
			  this.clientDirectRadioButton.TabIndex = 0;
			  this.clientDirectRadioButton.TabStop = true;
			  this.clientDirectRadioButton.Text = "Direct";
			  this.clientModeToolTip.SetToolTip(this.clientDirectRadioButton, resources.GetString("clientDirectRadioButton.ToolTip"));
			  this.clientDirectRadioButton.UseVisualStyleBackColor = true;
			  this.clientDirectRadioButton.CheckedChanged += new System.EventHandler(this.clientDirectRadioButton_CheckedChanged);
			  // 
			  // clientTunnelServerPortText
			  // 
			  this.clientTunnelServerPortText.Location = new System.Drawing.Point(346, 35);
			  this.clientTunnelServerPortText.MaxLength = 5;
			  this.clientTunnelServerPortText.Name = "clientTunnelServerPortText";
			  this.clientTunnelServerPortText.Size = new System.Drawing.Size(50, 20);
			  this.clientTunnelServerPortText.TabIndex = 9;
			  // 
			  // clientLocalPortText
			  // 
			  this.clientLocalPortText.Location = new System.Drawing.Point(162, 7);
			  this.clientLocalPortText.MaxLength = 5;
			  this.clientLocalPortText.Name = "clientLocalPortText";
			  this.clientLocalPortText.Size = new System.Drawing.Size(50, 20);
			  this.clientLocalPortText.TabIndex = 8;
			  // 
			  // clientTunnelServerPortLabel
			  // 
			  this.clientTunnelServerPortLabel.AutoSize = true;
			  this.clientTunnelServerPortLabel.Location = new System.Drawing.Point(311, 38);
			  this.clientTunnelServerPortLabel.Name = "clientTunnelServerPortLabel";
			  this.clientTunnelServerPortLabel.Size = new System.Drawing.Size(29, 13);
			  this.clientTunnelServerPortLabel.TabIndex = 6;
			  this.clientTunnelServerPortLabel.Text = "Port:";
			  this.clientModeToolTip.SetToolTip(this.clientTunnelServerPortLabel, resources.GetString("clientTunnelServerPortLabel.ToolTip"));
			  // 
			  // clientTunnelServerAddressText
			  // 
			  this.clientTunnelServerAddressText.Location = new System.Drawing.Point(162, 35);
			  this.clientTunnelServerAddressText.Name = "clientTunnelServerAddressText";
			  this.clientTunnelServerAddressText.Size = new System.Drawing.Size(136, 20);
			  this.clientTunnelServerAddressText.TabIndex = 5;
			  // 
			  // clientTunnelServerAddressLabel
			  // 
			  this.clientTunnelServerAddressLabel.AutoSize = true;
			  this.clientTunnelServerAddressLabel.Location = new System.Drawing.Point(9, 38);
			  this.clientTunnelServerAddressLabel.Name = "clientTunnelServerAddressLabel";
			  this.clientTunnelServerAddressLabel.Size = new System.Drawing.Size(118, 13);
			  this.clientTunnelServerAddressLabel.TabIndex = 4;
			  this.clientTunnelServerAddressLabel.Text = "Tunnel Server Address:";
			  this.clientModeToolTip.SetToolTip(this.clientTunnelServerAddressLabel, "The address of the FireDrill tunnel server.\r\n\r\nThis specifies the address (IP add" +
						 "ress or\r\nhost name) of the other end of the FireDrill\r\ntunnel.");
			  // 
			  // clientLocalPortLabel
			  // 
			  this.clientLocalPortLabel.AutoSize = true;
			  this.clientLocalPortLabel.Location = new System.Drawing.Point(9, 10);
			  this.clientLocalPortLabel.Name = "clientLocalPortLabel";
			  this.clientLocalPortLabel.Size = new System.Drawing.Size(92, 13);
			  this.clientLocalPortLabel.TabIndex = 2;
			  this.clientLocalPortLabel.Text = "Local Server Port:";
			  this.clientModeToolTip.SetToolTip(this.clientLocalPortLabel, resources.GetString("clientLocalPortLabel.ToolTip"));
			  // 
			  // clientLocalCommsPanel
			  // 
			  this.clientLocalCommsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			  this.clientLocalCommsPanel.Controls.Add(this.clientLocalPortLabel);
			  this.clientLocalCommsPanel.Controls.Add(this.clientLocalPortText);
			  this.clientLocalCommsPanel.Controls.Add(this.clientTunnelServerPortText);
			  this.clientLocalCommsPanel.Controls.Add(this.clientTunnelServerAddressLabel);
			  this.clientLocalCommsPanel.Controls.Add(this.clientTunnelServerPortLabel);
			  this.clientLocalCommsPanel.Controls.Add(this.clientTunnelServerAddressText);
			  this.clientLocalCommsPanel.Location = new System.Drawing.Point(3, 3);
			  this.clientLocalCommsPanel.Name = "clientLocalCommsPanel";
			  this.clientLocalCommsPanel.Size = new System.Drawing.Size(404, 64);
			  this.clientLocalCommsPanel.TabIndex = 7;
			  // 
			  // clientProxyPanel
			  // 
			  this.clientProxyPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			  this.clientProxyPanel.Controls.Add(this.clientProxyAddressPanel);
			  this.clientProxyPanel.Controls.Add(this.clientTunnelViaProxyCheckBox);
			  this.clientProxyPanel.Controls.Add(this.clientProxySettingsLabel);
			  this.clientProxyPanel.Location = new System.Drawing.Point(3, 163);
			  this.clientProxyPanel.Name = "clientProxyPanel";
			  this.clientProxyPanel.Size = new System.Drawing.Size(404, 138);
			  this.clientProxyPanel.TabIndex = 8;
			  // 
			  // clientProxyAddressPanel
			  // 
			  this.clientProxyAddressPanel.Controls.Add(this.clientProxyAuthPanel);
			  this.clientProxyAddressPanel.Controls.Add(this.clientProxyPortLabel);
			  this.clientProxyAddressPanel.Controls.Add(this.clientProxyPortText);
			  this.clientProxyAddressPanel.Controls.Add(this.clientProxyAddressText);
			  this.clientProxyAddressPanel.Controls.Add(this.clientUseProxyAuthCheckBox);
			  this.clientProxyAddressPanel.Controls.Add(this.clientProxyAddressLabel);
			  this.clientProxyAddressPanel.Location = new System.Drawing.Point(3, 48);
			  this.clientProxyAddressPanel.Name = "clientProxyAddressPanel";
			  this.clientProxyAddressPanel.Size = new System.Drawing.Size(396, 87);
			  this.clientProxyAddressPanel.TabIndex = 2;
			  // 
			  // clientProxyAuthPanel
			  // 
			  this.clientProxyAuthPanel.Controls.Add(this.clientProxyAuthPasswordText);
			  this.clientProxyAuthPanel.Controls.Add(this.clientProxyAuthPasswordLabel);
			  this.clientProxyAuthPanel.Controls.Add(this.clientProxyAuthLoginText);
			  this.clientProxyAuthPanel.Controls.Add(this.clientProxyAuthLoginLabel);
			  this.clientProxyAuthPanel.Location = new System.Drawing.Point(3, 52);
			  this.clientProxyAuthPanel.Name = "clientProxyAuthPanel";
			  this.clientProxyAuthPanel.Size = new System.Drawing.Size(390, 33);
			  this.clientProxyAuthPanel.TabIndex = 6;
			  // 
			  // clientProxyAuthPasswordText
			  // 
			  this.clientProxyAuthPasswordText.Location = new System.Drawing.Point(193, 6);
			  this.clientProxyAuthPasswordText.Name = "clientProxyAuthPasswordText";
			  this.clientProxyAuthPasswordText.Size = new System.Drawing.Size(80, 20);
			  this.clientProxyAuthPasswordText.TabIndex = 10;
			  // 
			  // clientProxyAuthPasswordLabel
			  // 
			  this.clientProxyAuthPasswordLabel.AutoSize = true;
			  this.clientProxyAuthPasswordLabel.Location = new System.Drawing.Point(131, 9);
			  this.clientProxyAuthPasswordLabel.Name = "clientProxyAuthPasswordLabel";
			  this.clientProxyAuthPasswordLabel.Size = new System.Drawing.Size(56, 13);
			  this.clientProxyAuthPasswordLabel.TabIndex = 9;
			  this.clientProxyAuthPasswordLabel.Text = "Password:";
			  this.clientModeToolTip.SetToolTip(this.clientProxyAuthPasswordLabel, "Password to use for authentication at the\r\nweb proxy.");
			  // 
			  // clientProxyAuthLoginText
			  // 
			  this.clientProxyAuthLoginText.Location = new System.Drawing.Point(45, 6);
			  this.clientProxyAuthLoginText.Name = "clientProxyAuthLoginText";
			  this.clientProxyAuthLoginText.Size = new System.Drawing.Size(80, 20);
			  this.clientProxyAuthLoginText.TabIndex = 8;
			  // 
			  // clientProxyAuthLoginLabel
			  // 
			  this.clientProxyAuthLoginLabel.AutoSize = true;
			  this.clientProxyAuthLoginLabel.Location = new System.Drawing.Point(3, 9);
			  this.clientProxyAuthLoginLabel.Name = "clientProxyAuthLoginLabel";
			  this.clientProxyAuthLoginLabel.Size = new System.Drawing.Size(36, 13);
			  this.clientProxyAuthLoginLabel.TabIndex = 7;
			  this.clientProxyAuthLoginLabel.Text = "Login:";
			  this.clientModeToolTip.SetToolTip(this.clientProxyAuthLoginLabel, "Username to use for authentication at the\r\nweb proxy.");
			  // 
			  // clientProxyPortLabel
			  // 
			  this.clientProxyPortLabel.AutoSize = true;
			  this.clientProxyPortLabel.Location = new System.Drawing.Point(308, 6);
			  this.clientProxyPortLabel.Name = "clientProxyPortLabel";
			  this.clientProxyPortLabel.Size = new System.Drawing.Size(29, 13);
			  this.clientProxyPortLabel.TabIndex = 4;
			  this.clientProxyPortLabel.Text = "Port:";
			  this.clientModeToolTip.SetToolTip(this.clientProxyPortLabel, "TCP port on web proxy to connect to.");
			  // 
			  // clientProxyPortText
			  // 
			  this.clientProxyPortText.Location = new System.Drawing.Point(343, 3);
			  this.clientProxyPortText.Name = "clientProxyPortText";
			  this.clientProxyPortText.Size = new System.Drawing.Size(50, 20);
			  this.clientProxyPortText.TabIndex = 5;
			  // 
			  // clientProxyAddressText
			  // 
			  this.clientProxyAddressText.Location = new System.Drawing.Point(159, 3);
			  this.clientProxyAddressText.Name = "clientProxyAddressText";
			  this.clientProxyAddressText.Size = new System.Drawing.Size(136, 20);
			  this.clientProxyAddressText.TabIndex = 3;
			  // 
			  // clientUseProxyAuthCheckBox
			  // 
			  this.clientUseProxyAuthCheckBox.AutoSize = true;
			  this.clientUseProxyAuthCheckBox.Location = new System.Drawing.Point(9, 29);
			  this.clientUseProxyAuthCheckBox.Name = "clientUseProxyAuthCheckBox";
			  this.clientUseProxyAuthCheckBox.Size = new System.Drawing.Size(145, 17);
			  this.clientUseProxyAuthCheckBox.TabIndex = 6;
			  this.clientUseProxyAuthCheckBox.Text = "Use Proxy Authentication";
			  this.clientModeToolTip.SetToolTip(this.clientUseProxyAuthCheckBox, "Indicate whether we must authenticate\r\nourselves at the web proxy.");
			  this.clientUseProxyAuthCheckBox.UseVisualStyleBackColor = true;
			  this.clientUseProxyAuthCheckBox.CheckedChanged += new System.EventHandler(this.clientUseProxyAuthCheckBox_CheckedChanged);
			  // 
			  // clientProxyAddressLabel
			  // 
			  this.clientProxyAddressLabel.AutoSize = true;
			  this.clientProxyAddressLabel.Location = new System.Drawing.Point(6, 6);
			  this.clientProxyAddressLabel.Name = "clientProxyAddressLabel";
			  this.clientProxyAddressLabel.Size = new System.Drawing.Size(77, 13);
			  this.clientProxyAddressLabel.TabIndex = 2;
			  this.clientProxyAddressLabel.Text = "Proxy Address:";
			  this.clientModeToolTip.SetToolTip(this.clientProxyAddressLabel, "Address (IP address of hostname) of web proxy\r\nto use.");
			  // 
			  // clientTunnelViaProxyCheckBox
			  // 
			  this.clientTunnelViaProxyCheckBox.AutoSize = true;
			  this.clientTunnelViaProxyCheckBox.Location = new System.Drawing.Point(12, 25);
			  this.clientTunnelViaProxyCheckBox.Name = "clientTunnelViaProxyCheckBox";
			  this.clientTunnelViaProxyCheckBox.Size = new System.Drawing.Size(106, 17);
			  this.clientTunnelViaProxyCheckBox.TabIndex = 1;
			  this.clientTunnelViaProxyCheckBox.Text = "Tunnel Via Proxy";
			  this.clientModeToolTip.SetToolTip(this.clientTunnelViaProxyCheckBox, "Specify whether we must go via a web proxy.");
			  this.clientTunnelViaProxyCheckBox.UseVisualStyleBackColor = true;
			  this.clientTunnelViaProxyCheckBox.CheckedChanged += new System.EventHandler(this.clientTunnelViaProxyCheckBox_CheckedChanged);
			  // 
			  // clientProxySettingsLabel
			  // 
			  this.clientProxySettingsLabel.AutoSize = true;
			  this.clientProxySettingsLabel.Location = new System.Drawing.Point(9, 9);
			  this.clientProxySettingsLabel.Name = "clientProxySettingsLabel";
			  this.clientProxySettingsLabel.Size = new System.Drawing.Size(77, 13);
			  this.clientProxySettingsLabel.TabIndex = 0;
			  this.clientProxySettingsLabel.Text = "Proxy Settings:";
			  // 
			  // clientServerAuthPanel
			  // 
			  this.clientServerAuthPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			  this.clientServerAuthPanel.Controls.Add(this.clientServerAuthLoginPanel);
			  this.clientServerAuthPanel.Controls.Add(this.clientServerAuthCheckBox);
			  this.clientServerAuthPanel.Controls.Add(this.clientServerAuthLabel);
			  this.clientServerAuthPanel.Location = new System.Drawing.Point(3, 307);
			  this.clientServerAuthPanel.Name = "clientServerAuthPanel";
			  this.clientServerAuthPanel.Size = new System.Drawing.Size(404, 87);
			  this.clientServerAuthPanel.TabIndex = 9;
			  // 
			  // clientServerAuthLoginPanel
			  // 
			  this.clientServerAuthLoginPanel.Controls.Add(this.clientServerAuthPasswordText);
			  this.clientServerAuthLoginPanel.Controls.Add(this.clientServerAuthLoginLabel);
			  this.clientServerAuthLoginPanel.Controls.Add(this.clientServerAuthLoginText);
			  this.clientServerAuthLoginPanel.Controls.Add(this.clientServerAuthPasswordLabel);
			  this.clientServerAuthLoginPanel.Location = new System.Drawing.Point(3, 48);
			  this.clientServerAuthLoginPanel.Name = "clientServerAuthLoginPanel";
			  this.clientServerAuthLoginPanel.Size = new System.Drawing.Size(396, 33);
			  this.clientServerAuthLoginPanel.TabIndex = 2;
			  // 
			  // clientServerAuthPasswordText
			  // 
			  this.clientServerAuthPasswordText.Location = new System.Drawing.Point(196, 5);
			  this.clientServerAuthPasswordText.Name = "clientServerAuthPasswordText";
			  this.clientServerAuthPasswordText.Size = new System.Drawing.Size(80, 20);
			  this.clientServerAuthPasswordText.TabIndex = 5;
			  // 
			  // clientServerAuthLoginLabel
			  // 
			  this.clientServerAuthLoginLabel.AutoSize = true;
			  this.clientServerAuthLoginLabel.Location = new System.Drawing.Point(6, 8);
			  this.clientServerAuthLoginLabel.Name = "clientServerAuthLoginLabel";
			  this.clientServerAuthLoginLabel.Size = new System.Drawing.Size(36, 13);
			  this.clientServerAuthLoginLabel.TabIndex = 2;
			  this.clientServerAuthLoginLabel.Text = "Login:";
			  this.clientModeToolTip.SetToolTip(this.clientServerAuthLoginLabel, "Username to use for authentication at the\r\nFireDrill tunnel server.\r\n\r\nThe userna" +
						 "me to use here should be the\r\none in the email you received when you\r\nsigned up " +
						 "for your FireDrill account.");
			  // 
			  // clientServerAuthLoginText
			  // 
			  this.clientServerAuthLoginText.Location = new System.Drawing.Point(48, 5);
			  this.clientServerAuthLoginText.Name = "clientServerAuthLoginText";
			  this.clientServerAuthLoginText.Size = new System.Drawing.Size(80, 20);
			  this.clientServerAuthLoginText.TabIndex = 3;
			  // 
			  // clientServerAuthPasswordLabel
			  // 
			  this.clientServerAuthPasswordLabel.AutoSize = true;
			  this.clientServerAuthPasswordLabel.Location = new System.Drawing.Point(134, 8);
			  this.clientServerAuthPasswordLabel.Name = "clientServerAuthPasswordLabel";
			  this.clientServerAuthPasswordLabel.Size = new System.Drawing.Size(56, 13);
			  this.clientServerAuthPasswordLabel.TabIndex = 4;
			  this.clientServerAuthPasswordLabel.Text = "Password:";
			  this.clientModeToolTip.SetToolTip(this.clientServerAuthPasswordLabel, "Password to use for authentication at the\r\nFireDrill tunnel server.\r\n\r\nThe passwo" +
						 "rd to use here should be the\r\none in the email you received when you\r\nsigned up " +
						 "for your FireDrill account.\r\n");
			  // 
			  // clientServerAuthCheckBox
			  // 
			  this.clientServerAuthCheckBox.AutoSize = true;
			  this.clientServerAuthCheckBox.Location = new System.Drawing.Point(12, 25);
			  this.clientServerAuthCheckBox.Name = "clientServerAuthCheckBox";
			  this.clientServerAuthCheckBox.Size = new System.Drawing.Size(150, 17);
			  this.clientServerAuthCheckBox.TabIndex = 1;
			  this.clientServerAuthCheckBox.Text = "Use Server Authentication";
			  this.clientModeToolTip.SetToolTip(this.clientServerAuthCheckBox, "Indicate whether we must authenticate\r\nourselves at the FireDrill tunnel server.");
			  this.clientServerAuthCheckBox.UseVisualStyleBackColor = true;
			  this.clientServerAuthCheckBox.CheckedChanged += new System.EventHandler(this.clientServerAuthCheckBox_CheckedChanged);
			  // 
			  // clientServerAuthLabel
			  // 
			  this.clientServerAuthLabel.AutoSize = true;
			  this.clientServerAuthLabel.Location = new System.Drawing.Point(9, 9);
			  this.clientServerAuthLabel.Name = "clientServerAuthLabel";
			  this.clientServerAuthLabel.Size = new System.Drawing.Size(112, 13);
			  this.clientServerAuthLabel.TabIndex = 0;
			  this.clientServerAuthLabel.Text = "Server Authentication:";
			  // 
			  // panel7
			  // 
			  this.panel7.Controls.Add(this.cancelButton);
			  this.panel7.Controls.Add(this.saveAndApplyButton);
			  this.panel7.Location = new System.Drawing.Point(12, 455);
			  this.panel7.Name = "panel7";
			  this.panel7.Size = new System.Drawing.Size(616, 31);
			  this.panel7.TabIndex = 10;
			  // 
			  // cancelButton
			  // 
			  this.cancelButton.Anchor = System.Windows.Forms.AnchorStyles.None;
			  this.cancelButton.Location = new System.Drawing.Point(303, 3);
			  this.cancelButton.Name = "cancelButton";
			  this.cancelButton.Size = new System.Drawing.Size(75, 25);
			  this.cancelButton.TabIndex = 1;
			  this.cancelButton.Text = "Cancel";
			  this.cancelButton.UseVisualStyleBackColor = true;
			  this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
			  // 
			  // saveAndApplyButton
			  // 
			  this.saveAndApplyButton.Anchor = System.Windows.Forms.AnchorStyles.None;
			  this.saveAndApplyButton.Location = new System.Drawing.Point(222, 3);
			  this.saveAndApplyButton.Name = "saveAndApplyButton";
			  this.saveAndApplyButton.Size = new System.Drawing.Size(75, 25);
			  this.saveAndApplyButton.TabIndex = 0;
			  this.saveAndApplyButton.Text = "Save";
			  this.saveAndApplyButton.UseVisualStyleBackColor = true;
			  this.saveAndApplyButton.Click += new System.EventHandler(this.saveAndApplyButton_Click);
			  // 
			  // serverPanel
			  // 
			  this.serverPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			  this.serverPanel.Controls.Add(this.serverLocalCommsPanel);
			  this.serverPanel.Location = new System.Drawing.Point(428, 51);
			  this.serverPanel.Name = "serverPanel";
			  this.serverPanel.Size = new System.Drawing.Size(200, 398);
			  this.serverPanel.TabIndex = 11;
			  // 
			  // clientPanel
			  // 
			  this.clientPanel.Controls.Add(this.clientLocalCommsPanel);
			  this.clientPanel.Controls.Add(this.clientTypePanel);
			  this.clientPanel.Controls.Add(this.clientProxyPanel);
			  this.clientPanel.Controls.Add(this.clientServerAuthPanel);
			  this.clientPanel.Location = new System.Drawing.Point(12, 51);
			  this.clientPanel.Name = "clientPanel";
			  this.clientPanel.Size = new System.Drawing.Size(410, 398);
			  this.clientPanel.TabIndex = 12;
			  // 
			  // clientModeToolTip
			  // 
			  this.clientModeToolTip.AutomaticDelay = 1000;
			  this.clientModeToolTip.ToolTipTitle = "Setup Tunnel Parameters";
			  // 
			  // EditTunnelForm
			  // 
			  this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			  this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			  this.ClientSize = new System.Drawing.Size(640, 494);
			  this.Controls.Add(this.clientPanel);
			  this.Controls.Add(this.serverPanel);
			  this.Controls.Add(this.panel7);
			  this.Controls.Add(this.panel1);
			  this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			  this.Name = "EditTunnelForm";
			  this.Text = "Tunnel Configuration Editor";
			  this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.EditTunnelForm_FormClosed);
			  this.panel1.ResumeLayout(false);
			  this.panel1.PerformLayout();
			  this.serverLocalCommsPanel.ResumeLayout(false);
			  this.serverLocalCommsPanel.PerformLayout();
			  this.clientTypePanel.ResumeLayout(false);
			  this.clientTypePanel.PerformLayout();
			  this.clientDirectPanel.ResumeLayout(false);
			  this.clientDirectPanel.PerformLayout();
			  this.clientLocalCommsPanel.ResumeLayout(false);
			  this.clientLocalCommsPanel.PerformLayout();
			  this.clientProxyPanel.ResumeLayout(false);
			  this.clientProxyPanel.PerformLayout();
			  this.clientProxyAddressPanel.ResumeLayout(false);
			  this.clientProxyAddressPanel.PerformLayout();
			  this.clientProxyAuthPanel.ResumeLayout(false);
			  this.clientProxyAuthPanel.PerformLayout();
			  this.clientServerAuthPanel.ResumeLayout(false);
			  this.clientServerAuthPanel.PerformLayout();
			  this.clientServerAuthLoginPanel.ResumeLayout(false);
			  this.clientServerAuthLoginPanel.PerformLayout();
			  this.panel7.ResumeLayout(false);
			  this.serverPanel.ResumeLayout(false);
			  this.serverPanel.PerformLayout();
			  this.clientPanel.ResumeLayout(false);
			  this.ResumeLayout(false);

        }

        #endregion

		  private System.Windows.Forms.RadioButton clientRadioButton;
		 private System.Windows.Forms.RadioButton serverRadioButton;
		 private System.Windows.Forms.Label serverPortLabel;
		 private System.Windows.Forms.Panel panel1;
		 private System.Windows.Forms.Panel serverLocalCommsPanel;
		 private System.Windows.Forms.Panel clientTypePanel;
		 private System.Windows.Forms.RadioButton clientSOCKSRadioButton;
		 private System.Windows.Forms.RadioButton clientDirectRadioButton;
		 private System.Windows.Forms.Label clientTunnelServerAddressLabel;
		 private System.Windows.Forms.Label clientLocalPortLabel;
		 private System.Windows.Forms.Label clientTunnelServerPortLabel;
		 private System.Windows.Forms.TextBox clientTunnelServerAddressText;
		 private System.Windows.Forms.TextBox serverPortText;
		 private System.Windows.Forms.TextBox clientLocalPortText;
		 private System.Windows.Forms.TextBox clientTunnelServerPortText;
		 private System.Windows.Forms.TextBox clientDirectDestinationAddressText;
		 private System.Windows.Forms.Label clientDirectDestinationAddressLabel;
		 private System.Windows.Forms.Panel clientLocalCommsPanel;
		 private System.Windows.Forms.Label clientTunnelTypeLabel;
		 private System.Windows.Forms.TextBox clientDirectDestinationPortText;
		 private System.Windows.Forms.Label clientDirectDestinationPortLabel;
		 private System.Windows.Forms.Panel clientProxyPanel;
		 private System.Windows.Forms.Label clientProxyPortLabel;
		 private System.Windows.Forms.TextBox clientProxyAddressText;
		 private System.Windows.Forms.Label clientProxyAddressLabel;
		 private System.Windows.Forms.CheckBox clientTunnelViaProxyCheckBox;
		 private System.Windows.Forms.Label clientProxySettingsLabel;
		 private System.Windows.Forms.CheckBox clientUseProxyAuthCheckBox;
		 private System.Windows.Forms.TextBox clientProxyPortText;
		 private System.Windows.Forms.TextBox clientProxyAuthPasswordText;
		 private System.Windows.Forms.Label clientProxyAuthPasswordLabel;
		 private System.Windows.Forms.TextBox clientProxyAuthLoginText;
		 private System.Windows.Forms.Label clientProxyAuthLoginLabel;
		 private System.Windows.Forms.Panel clientServerAuthPanel;
		 private System.Windows.Forms.TextBox clientServerAuthPasswordText;
		 private System.Windows.Forms.Label clientServerAuthPasswordLabel;
		 private System.Windows.Forms.TextBox clientServerAuthLoginText;
		 private System.Windows.Forms.Label clientServerAuthLoginLabel;
		 private System.Windows.Forms.CheckBox clientServerAuthCheckBox;
		 private System.Windows.Forms.Label clientServerAuthLabel;
		 private System.Windows.Forms.Panel panel7;
		 private System.Windows.Forms.Button saveAndApplyButton;
		 private System.Windows.Forms.Panel clientProxyAddressPanel;
		 private System.Windows.Forms.Panel clientProxyAuthPanel;
		 private System.Windows.Forms.Panel clientServerAuthLoginPanel;
		 private System.Windows.Forms.Panel clientDirectPanel;
		 private System.Windows.Forms.Button cancelButton;
		 private System.Windows.Forms.Panel serverPanel;
		 private System.Windows.Forms.Panel clientPanel;
		 private System.Windows.Forms.CheckBox udpCheckBox;
		 private System.Windows.Forms.Label operationModeLabel;
		 private System.Windows.Forms.CheckBox sslCheckBox;
		 private System.Windows.Forms.ToolTip clientModeToolTip;
    }
}
