namespace HTTPTunnel
{
	partial class LoggerForm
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
			this.loggerFormPanel = new System.Windows.Forms.Panel();
			this.loggerFormTextBox = new System.Windows.Forms.TextBox();
			this.loggerControlPanel = new System.Windows.Forms.Panel();
			this.logSaveButton = new System.Windows.Forms.Button();
			this.logClearButton = new System.Windows.Forms.Button();
			this.logPauseButton = new System.Windows.Forms.Button();
			this.logLevelCombo = new System.Windows.Forms.ComboBox();
			this.logLevelLabel = new System.Windows.Forms.Label();
			this.saveLogFileDialog = new System.Windows.Forms.SaveFileDialog();
			this.loggerFormPanel.SuspendLayout();
			this.loggerControlPanel.SuspendLayout();
			this.SuspendLayout();
			// 
			// loggerFormPanel
			// 
			this.loggerFormPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
							| System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.loggerFormPanel.Controls.Add(this.loggerFormTextBox);
			this.loggerFormPanel.Location = new System.Drawing.Point(12, 12);
			this.loggerFormPanel.Name = "loggerFormPanel";
			this.loggerFormPanel.Size = new System.Drawing.Size(745, 645);
			this.loggerFormPanel.TabIndex = 0;
			// 
			// loggerFormTextBox
			// 
			this.loggerFormTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
							| System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.loggerFormTextBox.Location = new System.Drawing.Point(0, 0);
			this.loggerFormTextBox.Multiline = true;
			this.loggerFormTextBox.Name = "loggerFormTextBox";
			this.loggerFormTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.loggerFormTextBox.Size = new System.Drawing.Size(745, 645);
			this.loggerFormTextBox.TabIndex = 0;
			this.loggerFormTextBox.WordWrap = false;
			// 
			// loggerControlPanel
			// 
			this.loggerControlPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.loggerControlPanel.Controls.Add(this.logSaveButton);
			this.loggerControlPanel.Controls.Add(this.logClearButton);
			this.loggerControlPanel.Controls.Add(this.logPauseButton);
			this.loggerControlPanel.Controls.Add(this.logLevelCombo);
			this.loggerControlPanel.Controls.Add(this.logLevelLabel);
			this.loggerControlPanel.Location = new System.Drawing.Point(12, 663);
			this.loggerControlPanel.Name = "loggerControlPanel";
			this.loggerControlPanel.Size = new System.Drawing.Size(745, 32);
			this.loggerControlPanel.TabIndex = 1;
			// 
			// logSaveButton
			// 
			this.logSaveButton.Location = new System.Drawing.Point(355, 4);
			this.logSaveButton.Name = "logSaveButton";
			this.logSaveButton.Size = new System.Drawing.Size(75, 23);
			this.logSaveButton.TabIndex = 4;
			this.logSaveButton.Text = "Save";
			this.logSaveButton.UseVisualStyleBackColor = true;
			this.logSaveButton.Click += new System.EventHandler(this.logSaveButton_Click);
			// 
			// logClearButton
			// 
			this.logClearButton.Location = new System.Drawing.Point(274, 4);
			this.logClearButton.Name = "logClearButton";
			this.logClearButton.Size = new System.Drawing.Size(75, 23);
			this.logClearButton.TabIndex = 3;
			this.logClearButton.Text = "Clear";
			this.logClearButton.UseVisualStyleBackColor = true;
			this.logClearButton.Click += new System.EventHandler(this.logClearButton_Click);
			// 
			// logPauseButton
			// 
			this.logPauseButton.Location = new System.Drawing.Point(193, 4);
			this.logPauseButton.Name = "logPauseButton";
			this.logPauseButton.Size = new System.Drawing.Size(75, 23);
			this.logPauseButton.TabIndex = 2;
			this.logPauseButton.Text = "Pause";
			this.logPauseButton.UseVisualStyleBackColor = true;
			this.logPauseButton.Click += new System.EventHandler(this.logPauseButton_Click);
			// 
			// logLevelCombo
			// 
			this.logLevelCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.logLevelCombo.FormattingEnabled = true;
			this.logLevelCombo.Items.AddRange(new object[] {
            "Quiet",
            "Critical",
            "Error",
            "Warning",
            "Information",
            "Verbose"});
			this.logLevelCombo.Location = new System.Drawing.Point(66, 6);
			this.logLevelCombo.Name = "logLevelCombo";
			this.logLevelCombo.Size = new System.Drawing.Size(121, 21);
			this.logLevelCombo.TabIndex = 1;
			this.logLevelCombo.SelectedIndexChanged += new System.EventHandler(this.logLevelCombo_SelectedIndexChanged);
			// 
			// logLevelLabel
			// 
			this.logLevelLabel.AutoSize = true;
			this.logLevelLabel.Location = new System.Drawing.Point(3, 9);
			this.logLevelLabel.Name = "logLevelLabel";
			this.logLevelLabel.Size = new System.Drawing.Size(57, 13);
			this.logLevelLabel.TabIndex = 0;
			this.logLevelLabel.Text = "Log Level:";
			// 
			// LoggerForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(769, 708);
			this.Controls.Add(this.loggerControlPanel);
			this.Controls.Add(this.loggerFormPanel);
			this.Name = "LoggerForm";
			this.Text = "Log Output";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoggerForm_FormClosing);
			this.loggerFormPanel.ResumeLayout(false);
			this.loggerFormPanel.PerformLayout();
			this.loggerControlPanel.ResumeLayout(false);
			this.loggerControlPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel loggerFormPanel;
		private System.Windows.Forms.TextBox loggerFormTextBox;
		private System.Windows.Forms.Panel loggerControlPanel;
		private System.Windows.Forms.Button logPauseButton;
		private System.Windows.Forms.ComboBox logLevelCombo;
		private System.Windows.Forms.Label logLevelLabel;
		private System.Windows.Forms.Button logClearButton;
		private System.Windows.Forms.Button logSaveButton;
		private System.Windows.Forms.SaveFileDialog saveLogFileDialog;
	}
}