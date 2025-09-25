namespace FireDrill
{
	partial class ViewServerTunnelForm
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
			this.outConnectionCountDisplay = new System.Windows.Forms.Label();
			this.inConnectionCountDisplay = new System.Windows.Forms.Label();
			this.outConnectionCountLabel = new System.Windows.Forms.Label();
			this.inConnectionCountLabel = new System.Windows.Forms.Label();
			this.tunnelCountDisplay = new System.Windows.Forms.Label();
			this.tunnelCountLabel = new System.Windows.Forms.Label();
			this.tunnelConnectionStatusDisplay = new System.Windows.Forms.Label();
			this.tunnelConnectionStatusLabel = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
							| System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.panel1.Controls.Add(this.outConnectionCountDisplay);
			this.panel1.Controls.Add(this.inConnectionCountDisplay);
			this.panel1.Controls.Add(this.outConnectionCountLabel);
			this.panel1.Controls.Add(this.inConnectionCountLabel);
			this.panel1.Controls.Add(this.tunnelCountDisplay);
			this.panel1.Controls.Add(this.tunnelCountLabel);
			this.panel1.Controls.Add(this.tunnelConnectionStatusDisplay);
			this.panel1.Controls.Add(this.tunnelConnectionStatusLabel);
			this.panel1.Location = new System.Drawing.Point(12, 12);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(503, 103);
			this.panel1.TabIndex = 0;
			// 
			// outConnectionCountDisplay
			// 
			this.outConnectionCountDisplay.AutoSize = true;
			this.outConnectionCountDisplay.Location = new System.Drawing.Point(296, 76);
			this.outConnectionCountDisplay.Name = "outConnectionCountDisplay";
			this.outConnectionCountDisplay.Size = new System.Drawing.Size(13, 13);
			this.outConnectionCountDisplay.TabIndex = 13;
			this.outConnectionCountDisplay.Text = "0";
			// 
			// inConnectionCountDisplay
			// 
			this.inConnectionCountDisplay.AutoSize = true;
			this.inConnectionCountDisplay.Location = new System.Drawing.Point(296, 53);
			this.inConnectionCountDisplay.Name = "inConnectionCountDisplay";
			this.inConnectionCountDisplay.Size = new System.Drawing.Size(13, 13);
			this.inConnectionCountDisplay.TabIndex = 12;
			this.inConnectionCountDisplay.Text = "0";
			// 
			// outConnectionCountLabel
			// 
			this.outConnectionCountLabel.AutoSize = true;
			this.outConnectionCountLabel.Location = new System.Drawing.Point(4, 76);
			this.outConnectionCountLabel.Name = "outConnectionCountLabel";
			this.outConnectionCountLabel.Size = new System.Drawing.Size(258, 13);
			this.outConnectionCountLabel.TabIndex = 11;
			this.outConnectionCountLabel.Text = "Number of outgoing (to tunnel endpoint) connections:";
			// 
			// inConnectionCountLabel
			// 
			this.inConnectionCountLabel.AutoSize = true;
			this.inConnectionCountLabel.Location = new System.Drawing.Point(4, 53);
			this.inConnectionCountLabel.Name = "inConnectionCountLabel";
			this.inConnectionCountLabel.Size = new System.Drawing.Size(259, 13);
			this.inConnectionCountLabel.TabIndex = 10;
			this.inConnectionCountLabel.Text = "Number of incoming (from FireDrill client) connections:";
			// 
			// tunnelCountDisplay
			// 
			this.tunnelCountDisplay.AutoSize = true;
			this.tunnelCountDisplay.Location = new System.Drawing.Point(296, 31);
			this.tunnelCountDisplay.Name = "tunnelCountDisplay";
			this.tunnelCountDisplay.Size = new System.Drawing.Size(13, 13);
			this.tunnelCountDisplay.TabIndex = 9;
			this.tunnelCountDisplay.Text = "0";
			// 
			// tunnelCountLabel
			// 
			this.tunnelCountLabel.AutoSize = true;
			this.tunnelCountLabel.Location = new System.Drawing.Point(4, 31);
			this.tunnelCountLabel.Name = "tunnelCountLabel";
			this.tunnelCountLabel.Size = new System.Drawing.Size(171, 13);
			this.tunnelCountLabel.TabIndex = 8;
			this.tunnelCountLabel.Text = "Number of currently active tunnels:";
			// 
			// tunnelConnectionStatusDisplay
			// 
			this.tunnelConnectionStatusDisplay.AutoSize = true;
			this.tunnelConnectionStatusDisplay.Location = new System.Drawing.Point(296, 9);
			this.tunnelConnectionStatusDisplay.Name = "tunnelConnectionStatusDisplay";
			this.tunnelConnectionStatusDisplay.Size = new System.Drawing.Size(53, 13);
			this.tunnelConnectionStatusDisplay.TabIndex = 3;
			this.tunnelConnectionStatusDisplay.Text = "Unknown";
			// 
			// tunnelConnectionStatusLabel
			// 
			this.tunnelConnectionStatusLabel.AutoSize = true;
			this.tunnelConnectionStatusLabel.Location = new System.Drawing.Point(3, 9);
			this.tunnelConnectionStatusLabel.Name = "tunnelConnectionStatusLabel";
			this.tunnelConnectionStatusLabel.Size = new System.Drawing.Size(160, 13);
			this.tunnelConnectionStatusLabel.TabIndex = 2;
			this.tunnelConnectionStatusLabel.Text = "Server tunnel connection status:";
			// 
			// ViewServerTunnelForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(527, 127);
			this.Controls.Add(this.panel1);
			this.Name = "ViewServerTunnelForm";
			this.Text = "Server Tunnel Details";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ViewServerTunnelForm_FormClosing);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label tunnelConnectionStatusLabel;
		private System.Windows.Forms.Label tunnelConnectionStatusDisplay;
		private System.Windows.Forms.Label tunnelCountLabel;
		private System.Windows.Forms.Label tunnelCountDisplay;
		private System.Windows.Forms.Label outConnectionCountDisplay;
		private System.Windows.Forms.Label inConnectionCountDisplay;
		private System.Windows.Forms.Label outConnectionCountLabel;
		private System.Windows.Forms.Label inConnectionCountLabel;
	}
}
