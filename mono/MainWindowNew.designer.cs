
namespace FireDrill
{
    public partial class MainWindowNew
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
			  this.panel1 = new System.Windows.Forms.Panel();
			  this.viewTunnelButton = new System.Windows.Forms.Button();
			  this.deleteTunnelButton = new System.Windows.Forms.Button();
			  this.editTunnelButton = new System.Windows.Forms.Button();
			  this.addTunnelButton = new System.Windows.Forms.Button();
			  this.tunnelsListBox = new System.Windows.Forms.ListBox();
			  this.tunnelsLabel = new System.Windows.Forms.Label();
			  this.menuItemExit = new System.Windows.Forms.MenuItem();
			  this.menuItem1 = new System.Windows.Forms.MenuItem();
			  this.menuItemConfigure = new System.Windows.Forms.MenuItem();
			  this.menuItemAbout = new System.Windows.Forms.MenuItem();
			  this.menuItem3 = new System.Windows.Forms.MenuItem();
			  this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
			  this.mainToolTip = new System.Windows.Forms.ToolTip(this.components);
			  this.panel1.SuspendLayout();
			  this.SuspendLayout();
			  // 
			  // panel1
			  // 
			  this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
							  | System.Windows.Forms.AnchorStyles.Left)
							  | System.Windows.Forms.AnchorStyles.Right)));
			  this.panel1.Controls.Add(this.viewTunnelButton);
			  this.panel1.Controls.Add(this.deleteTunnelButton);
			  this.panel1.Controls.Add(this.editTunnelButton);
			  this.panel1.Controls.Add(this.addTunnelButton);
			  this.panel1.Controls.Add(this.tunnelsListBox);
			  this.panel1.Controls.Add(this.tunnelsLabel);
			  this.panel1.Location = new System.Drawing.Point(0, 0);
			  this.panel1.Name = "panel1";
			  this.panel1.Size = new System.Drawing.Size(592, 171);
			  this.panel1.TabIndex = 4;
			  // 
			  // viewTunnelButton
			  // 
			  this.viewTunnelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			  this.viewTunnelButton.Location = new System.Drawing.Point(174, 138);
			  this.viewTunnelButton.Name = "viewTunnelButton";
			  this.viewTunnelButton.Size = new System.Drawing.Size(75, 23);
			  this.viewTunnelButton.TabIndex = 5;
			  this.viewTunnelButton.Text = "View";
			  this.mainToolTip.SetToolTip(this.viewTunnelButton, "View the status of a configured tunnel.");
			  this.viewTunnelButton.UseVisualStyleBackColor = true;
			  this.viewTunnelButton.Click += new System.EventHandler(this.viewTunnelButton_Click);
			  // 
			  // deleteTunnelButton
			  // 
			  this.deleteTunnelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			  this.deleteTunnelButton.Enabled = false;
			  this.deleteTunnelButton.Location = new System.Drawing.Point(93, 138);
			  this.deleteTunnelButton.Name = "deleteTunnelButton";
			  this.deleteTunnelButton.Size = new System.Drawing.Size(75, 23);
			  this.deleteTunnelButton.TabIndex = 4;
			  this.deleteTunnelButton.Text = "Delete";
			  this.mainToolTip.SetToolTip(this.deleteTunnelButton, "Delete and stop a configured tunnel.");
			  this.deleteTunnelButton.UseVisualStyleBackColor = true;
			  this.deleteTunnelButton.Click += new System.EventHandler(this.deleteTunnelButton_Click);
			  // 
			  // editTunnelButton
			  // 
			  this.editTunnelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			  this.editTunnelButton.Enabled = false;
			  this.editTunnelButton.Location = new System.Drawing.Point(12, 138);
			  this.editTunnelButton.Name = "editTunnelButton";
			  this.editTunnelButton.Size = new System.Drawing.Size(75, 23);
			  this.editTunnelButton.TabIndex = 3;
			  this.editTunnelButton.Text = "Edit";
			  this.mainToolTip.SetToolTip(this.editTunnelButton, "Edit configuration for an existing tunnel.");
			  this.editTunnelButton.UseVisualStyleBackColor = true;
			  this.editTunnelButton.Click += new System.EventHandler(this.editTunnelButton_Click);
			  // 
			  // addTunnelButton
			  // 
			  this.addTunnelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			  this.addTunnelButton.Location = new System.Drawing.Point(255, 138);
			  this.addTunnelButton.Name = "addTunnelButton";
			  this.addTunnelButton.Size = new System.Drawing.Size(75, 23);
			  this.addTunnelButton.TabIndex = 2;
			  this.addTunnelButton.Text = "New";
			  this.mainToolTip.SetToolTip(this.addTunnelButton, "Configure and create a new tunnel.");
			  this.addTunnelButton.UseVisualStyleBackColor = true;
			  this.addTunnelButton.Click += new System.EventHandler(this.addTunnelButton_Click);
			  // 
			  // tunnelsListBox
			  // 
			  this.tunnelsListBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
							  | System.Windows.Forms.AnchorStyles.Left)
							  | System.Windows.Forms.AnchorStyles.Right)));
			  this.tunnelsListBox.FormattingEnabled = true;
			  this.tunnelsListBox.HorizontalScrollbar = true;
			  this.tunnelsListBox.Location = new System.Drawing.Point(12, 25);
			  this.tunnelsListBox.Name = "tunnelsListBox";
			  this.tunnelsListBox.Size = new System.Drawing.Size(568, 95);
			  this.tunnelsListBox.TabIndex = 1;
			  this.tunnelsListBox.SelectedIndexChanged += new System.EventHandler(this.TunnelsListBox_SelectedIndexChanged);
			  // 
			  // tunnelsLabel
			  // 
			  this.tunnelsLabel.AutoSize = true;
			  this.tunnelsLabel.Location = new System.Drawing.Point(12, 9);
			  this.tunnelsLabel.Name = "tunnelsLabel";
			  this.tunnelsLabel.Size = new System.Drawing.Size(102, 13);
			  this.tunnelsLabel.TabIndex = 0;
			  this.tunnelsLabel.Text = "Configured Tunnels:";
			  // 
			  // menuItemExit
			  // 
			  this.menuItemExit.Index = 1;
			  this.menuItemExit.Text = "Exit";
			  this.menuItemExit.Click += new System.EventHandler(this.menuItemExit_Click);
			  // 
			  // menuItem1
			  // 
			  this.menuItem1.Index = 0;
			  this.menuItem1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItemConfigure,
            this.menuItemExit});
			  this.menuItem1.Text = "File";
			  // 
			  // menuItemConfigure
			  // 
			  this.menuItemConfigure.Index = 0;
			  this.menuItemConfigure.Text = "Global Settings";
			  this.menuItemConfigure.Click += new System.EventHandler(this.menuItemConfigure_Click);
			  // 
			  // menuItemAbout
			  // 
			  this.menuItemAbout.Index = 0;
			  this.menuItemAbout.Text = "About";
			  this.menuItemAbout.Click += new System.EventHandler(this.menuItemAbout_Click);
			  // 
			  // menuItem3
			  // 
			  this.menuItem3.Index = 1;
			  this.menuItem3.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItemAbout});
			  this.menuItem3.Text = "Help";
			  // 
			  // mainMenu1
			  // 
			  this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem1,
            this.menuItem3});
			  // 
			  // mainToolTip
			  // 
			  this.mainToolTip.AutomaticDelay = 1000;
			  // 
			  // MainWindowNew
			  // 
			  this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			  this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			  this.ClientSize = new System.Drawing.Size(592, 178);
			  this.Controls.Add(this.panel1);
			  this.Menu = this.mainMenu1;
			  this.Name = "MainWindowNew";
			  this.Text = "FireDrill";
			  this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainWindowNew_FormClosed);
			  this.panel1.ResumeLayout(false);
			  this.panel1.PerformLayout();
			  this.ResumeLayout(false);

        }

        #endregion

		  private System.Windows.Forms.Panel panel1;
		 private System.Windows.Forms.MenuItem menuItemExit;
		 private System.Windows.Forms.MenuItem menuItem1;
		 private System.Windows.Forms.MenuItem menuItemAbout;
		 private System.Windows.Forms.MenuItem menuItem3;
		 private System.Windows.Forms.MainMenu mainMenu1;
		 private System.Windows.Forms.ListBox tunnelsListBox;
		 private System.Windows.Forms.Label tunnelsLabel;
		 private System.Windows.Forms.Button addTunnelButton;
		 private System.Windows.Forms.Button editTunnelButton;
		 private System.Windows.Forms.Button deleteTunnelButton;
		 private System.Windows.Forms.Button viewTunnelButton;
		 private System.Windows.Forms.MenuItem menuItemConfigure;
		 private System.Windows.Forms.ToolTip mainToolTip;
    }
}
