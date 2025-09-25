namespace FireDrill
{
	partial class ViewClientTunnelForm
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
			this.panel1 = new System.Windows.Forms.Panel();
			this.tunPanel = new System.Windows.Forms.Panel();
			this.tunDetailsTextBox = new System.Windows.Forms.TextBox();
			this.tunDetailsLabel = new System.Windows.Forms.Label();
			this.connPanel = new System.Windows.Forms.Panel();
			this.maxBandwidthDisplay = new System.Windows.Forms.Label();
			this.maxBandwidthLabel = new System.Windows.Forms.Label();
			this.maxTunnelsDisplay = new System.Windows.Forms.Label();
			this.maxTunnelsLabel = new System.Windows.Forms.Label();
			this.quotasLabel = new System.Windows.Forms.Label();
			this.authUserDisplay = new System.Windows.Forms.Label();
			this.authUserLabel = new System.Windows.Forms.Label();
			this.bandwidthDownDisplay = new System.Windows.Forms.Label();
			this.bandwidthDownLabel = new System.Windows.Forms.Label();
			this.bandwidthUpDisplay = new System.Windows.Forms.Label();
			this.bandwidthUpLabel = new System.Windows.Forms.Label();
			this.bandwidthLabel = new System.Windows.Forms.Label();
			this.tunnelConnectionStatusLabel = new System.Windows.Forms.Label();
			this.inConnectionCountLabel = new System.Windows.Forms.Label();
			this.inConnectionCountDisplay = new System.Windows.Forms.Label();
			this.tunnelConnectionStatusDisplay = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.tunPanel.SuspendLayout();
			this.connPanel.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
							| System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.panel1.Controls.Add(this.tunPanel);
			this.panel1.Controls.Add(this.connPanel);
			this.panel1.Location = new System.Drawing.Point(12, 12);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(760, 382);
			this.panel1.TabIndex = 0;
			// 
			// tunPanel
			// 
			this.tunPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
							| System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.tunPanel.Controls.Add(this.tunDetailsTextBox);
			this.tunPanel.Controls.Add(this.tunDetailsLabel);
			this.tunPanel.Location = new System.Drawing.Point(6, 134);
			this.tunPanel.Name = "tunPanel";
			this.tunPanel.Size = new System.Drawing.Size(751, 245);
			this.tunPanel.TabIndex = 9;
			// 
			// tunDetailsTextBox
			// 
			this.tunDetailsTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
							| System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.tunDetailsTextBox.Cursor = System.Windows.Forms.Cursors.Default;
			this.tunDetailsTextBox.Font = new System.Drawing.Font("Courier New", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tunDetailsTextBox.Location = new System.Drawing.Point(6, 25);
			this.tunDetailsTextBox.Multiline = true;
			this.tunDetailsTextBox.Name = "tunDetailsTextBox";
			this.tunDetailsTextBox.ReadOnly = true;
			this.tunDetailsTextBox.Size = new System.Drawing.Size(742, 217);
			this.tunDetailsTextBox.TabIndex = 1;
			this.tunDetailsTextBox.WordWrap = false;
			// 
			// tunDetailsLabel
			// 
			this.tunDetailsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
			this.tunDetailsLabel.AutoSize = true;
			this.tunDetailsLabel.Location = new System.Drawing.Point(329, 9);
			this.tunDetailsLabel.Name = "tunDetailsLabel";
			this.tunDetailsLabel.Size = new System.Drawing.Size(78, 13);
			this.tunDetailsLabel.TabIndex = 0;
			this.tunDetailsLabel.Text = "Tunnel Details:";
			// 
			// connPanel
			// 
			this.connPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.connPanel.Controls.Add(this.maxBandwidthDisplay);
			this.connPanel.Controls.Add(this.maxBandwidthLabel);
			this.connPanel.Controls.Add(this.maxTunnelsDisplay);
			this.connPanel.Controls.Add(this.maxTunnelsLabel);
			this.connPanel.Controls.Add(this.quotasLabel);
			this.connPanel.Controls.Add(this.authUserDisplay);
			this.connPanel.Controls.Add(this.authUserLabel);
			this.connPanel.Controls.Add(this.bandwidthDownDisplay);
			this.connPanel.Controls.Add(this.bandwidthDownLabel);
			this.connPanel.Controls.Add(this.bandwidthUpDisplay);
			this.connPanel.Controls.Add(this.bandwidthUpLabel);
			this.connPanel.Controls.Add(this.bandwidthLabel);
			this.connPanel.Controls.Add(this.tunnelConnectionStatusLabel);
			this.connPanel.Controls.Add(this.inConnectionCountLabel);
			this.connPanel.Controls.Add(this.inConnectionCountDisplay);
			this.connPanel.Controls.Add(this.tunnelConnectionStatusDisplay);
			this.connPanel.Location = new System.Drawing.Point(6, 3);
			this.connPanel.Name = "connPanel";
			this.connPanel.Size = new System.Drawing.Size(751, 125);
			this.connPanel.TabIndex = 8;
			// 
			// maxBandwidthDisplay
			// 
			this.maxBandwidthDisplay.AutoSize = true;
			this.maxBandwidthDisplay.Location = new System.Drawing.Point(479, 53);
			this.maxBandwidthDisplay.Name = "maxBandwidthDisplay";
			this.maxBandwidthDisplay.Size = new System.Drawing.Size(39, 13);
			this.maxBandwidthDisplay.TabIndex = 18;
			this.maxBandwidthDisplay.Text = "0 Kb/s";
			// 
			// maxBandwidthLabel
			// 
			this.maxBandwidthLabel.AutoSize = true;
			this.maxBandwidthLabel.Location = new System.Drawing.Point(391, 53);
			this.maxBandwidthLabel.Name = "maxBandwidthLabel";
			this.maxBandwidthLabel.Size = new System.Drawing.Size(82, 13);
			this.maxBandwidthLabel.TabIndex = 17;
			this.maxBandwidthLabel.Text = "Max bandwidth:";
			// 
			// maxTunnelsDisplay
			// 
			this.maxTunnelsDisplay.AutoSize = true;
			this.maxTunnelsDisplay.Location = new System.Drawing.Point(347, 53);
			this.maxTunnelsDisplay.Name = "maxTunnelsDisplay";
			this.maxTunnelsDisplay.Size = new System.Drawing.Size(13, 13);
			this.maxTunnelsDisplay.TabIndex = 16;
			this.maxTunnelsDisplay.Text = "0";
			// 
			// maxTunnelsLabel
			// 
			this.maxTunnelsLabel.AutoSize = true;
			this.maxTunnelsLabel.Location = new System.Drawing.Point(274, 53);
			this.maxTunnelsLabel.Name = "maxTunnelsLabel";
			this.maxTunnelsLabel.Size = new System.Drawing.Size(67, 13);
			this.maxTunnelsLabel.TabIndex = 15;
			this.maxTunnelsLabel.Text = "Max tunnels:";
			// 
			// quotasLabel
			// 
			this.quotasLabel.AutoSize = true;
			this.quotasLabel.Location = new System.Drawing.Point(3, 53);
			this.quotasLabel.Name = "quotasLabel";
			this.quotasLabel.Size = new System.Drawing.Size(67, 13);
			this.quotasLabel.TabIndex = 14;
			this.quotasLabel.Text = "User quotas:";
			// 
			// authUserDisplay
			// 
			this.authUserDisplay.AutoSize = true;
			this.authUserDisplay.Location = new System.Drawing.Point(274, 31);
			this.authUserDisplay.Name = "authUserDisplay";
			this.authUserDisplay.Size = new System.Drawing.Size(93, 13);
			this.authUserDisplay.TabIndex = 13;
			this.authUserDisplay.Text = "Not Authenticated";
			// 
			// authUserLabel
			// 
			this.authUserLabel.AutoSize = true;
			this.authUserLabel.Location = new System.Drawing.Point(3, 31);
			this.authUserLabel.Name = "authUserLabel";
			this.authUserLabel.Size = new System.Drawing.Size(189, 13);
			this.authUserLabel.TabIndex = 12;
			this.authUserLabel.Text = "Authenticated at tunnel server as user:";
			// 
			// bandwidthDownDisplay
			// 
			this.bandwidthDownDisplay.AutoSize = true;
			this.bandwidthDownDisplay.Location = new System.Drawing.Point(455, 97);
			this.bandwidthDownDisplay.Name = "bandwidthDownDisplay";
			this.bandwidthDownDisplay.Size = new System.Drawing.Size(39, 13);
			this.bandwidthDownDisplay.TabIndex = 11;
			this.bandwidthDownDisplay.Text = "0 Kb/s";
			// 
			// bandwidthDownLabel
			// 
			this.bandwidthDownLabel.AutoSize = true;
			this.bandwidthDownLabel.Location = new System.Drawing.Point(391, 97);
			this.bandwidthDownLabel.Name = "bandwidthDownLabel";
			this.bandwidthDownLabel.Size = new System.Drawing.Size(58, 13);
			this.bandwidthDownLabel.TabIndex = 10;
			this.bandwidthDownLabel.Text = "Download:";
			// 
			// bandwidthUpDisplay
			// 
			this.bandwidthUpDisplay.AutoSize = true;
			this.bandwidthUpDisplay.Location = new System.Drawing.Point(324, 97);
			this.bandwidthUpDisplay.Name = "bandwidthUpDisplay";
			this.bandwidthUpDisplay.Size = new System.Drawing.Size(39, 13);
			this.bandwidthUpDisplay.TabIndex = 9;
			this.bandwidthUpDisplay.Text = "0 Kb/s";
			// 
			// bandwidthUpLabel
			// 
			this.bandwidthUpLabel.AutoSize = true;
			this.bandwidthUpLabel.Location = new System.Drawing.Point(274, 97);
			this.bandwidthUpLabel.Name = "bandwidthUpLabel";
			this.bandwidthUpLabel.Size = new System.Drawing.Size(44, 13);
			this.bandwidthUpLabel.TabIndex = 8;
			this.bandwidthUpLabel.Text = "Upload:";
			// 
			// bandwidthLabel
			// 
			this.bandwidthLabel.AutoSize = true;
			this.bandwidthLabel.Location = new System.Drawing.Point(3, 97);
			this.bandwidthLabel.Name = "bandwidthLabel";
			this.bandwidthLabel.Size = new System.Drawing.Size(170, 13);
			this.bandwidthLabel.TabIndex = 7;
			this.bandwidthLabel.Text = "Current average bandwidth usage:";
			// 
			// tunnelConnectionStatusLabel
			// 
			this.tunnelConnectionStatusLabel.AutoSize = true;
			this.tunnelConnectionStatusLabel.Location = new System.Drawing.Point(3, 9);
			this.tunnelConnectionStatusLabel.Name = "tunnelConnectionStatusLabel";
			this.tunnelConnectionStatusLabel.Size = new System.Drawing.Size(184, 13);
			this.tunnelConnectionStatusLabel.TabIndex = 2;
			this.tunnelConnectionStatusLabel.Text = "Status of connection to tunnel server:";
			// 
			// inConnectionCountLabel
			// 
			this.inConnectionCountLabel.AutoSize = true;
			this.inConnectionCountLabel.Location = new System.Drawing.Point(3, 75);
			this.inConnectionCountLabel.Name = "inConnectionCountLabel";
			this.inConnectionCountLabel.Size = new System.Drawing.Size(255, 13);
			this.inConnectionCountLabel.TabIndex = 4;
			this.inConnectionCountLabel.Text = "Number of active client connections being tunnelled:";
			// 
			// inConnectionCountDisplay
			// 
			this.inConnectionCountDisplay.AutoSize = true;
			this.inConnectionCountDisplay.Location = new System.Drawing.Point(274, 75);
			this.inConnectionCountDisplay.Name = "inConnectionCountDisplay";
			this.inConnectionCountDisplay.Size = new System.Drawing.Size(13, 13);
			this.inConnectionCountDisplay.TabIndex = 6;
			this.inConnectionCountDisplay.Text = "0";
			// 
			// tunnelConnectionStatusDisplay
			// 
			this.tunnelConnectionStatusDisplay.AutoSize = true;
			this.tunnelConnectionStatusDisplay.Location = new System.Drawing.Point(274, 9);
			this.tunnelConnectionStatusDisplay.Name = "tunnelConnectionStatusDisplay";
			this.tunnelConnectionStatusDisplay.Size = new System.Drawing.Size(53, 13);
			this.tunnelConnectionStatusDisplay.TabIndex = 3;
			this.tunnelConnectionStatusDisplay.Text = "Unknown";
			// 
			// ViewClientTunnelForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(784, 406);
			this.Controls.Add(this.panel1);
			this.Name = "ViewClientTunnelForm";
			this.Text = "Client Tunnel Details";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ViewClientTunnelForm_FormClosing);
			this.panel1.ResumeLayout(false);
			this.tunPanel.ResumeLayout(false);
			this.tunPanel.PerformLayout();
			this.connPanel.ResumeLayout(false);
			this.connPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label tunnelConnectionStatusLabel;
		private System.Windows.Forms.Label tunnelConnectionStatusDisplay;
		private System.Windows.Forms.Label inConnectionCountLabel;
		private System.Windows.Forms.Label inConnectionCountDisplay;
		private System.Windows.Forms.Panel connPanel;
		private System.Windows.Forms.Panel tunPanel;
		private System.Windows.Forms.Label tunDetailsLabel;
		private System.Windows.Forms.TextBox tunDetailsTextBox;
		private System.Windows.Forms.Label bandwidthUpLabel;
		private System.Windows.Forms.Label bandwidthLabel;
		private System.Windows.Forms.Label bandwidthDownDisplay;
		private System.Windows.Forms.Label bandwidthDownLabel;
		private System.Windows.Forms.Label bandwidthUpDisplay;
		private System.Windows.Forms.Label quotasLabel;
		private System.Windows.Forms.Label authUserDisplay;
		private System.Windows.Forms.Label authUserLabel;
		private System.Windows.Forms.Label maxTunnelsLabel;
		private System.Windows.Forms.Label maxBandwidthDisplay;
		private System.Windows.Forms.Label maxBandwidthLabel;
		private System.Windows.Forms.Label maxTunnelsDisplay;
	}
}
