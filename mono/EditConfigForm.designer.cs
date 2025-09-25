namespace FireDrill
{
	partial class EditConfigForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditConfigForm));
			this.saveCancelPanel = new System.Windows.Forms.Panel();
			this.cancelButton = new System.Windows.Forms.Button();
			this.saveButton = new System.Windows.Forms.Button();
			this.configPanel = new System.Windows.Forms.Panel();
			this.logCheckBox = new System.Windows.Forms.CheckBox();
			this.testCheckBox = new System.Windows.Forms.CheckBox();
			this.editConfigToolTip = new System.Windows.Forms.ToolTip(this.components);
			this.saveCancelPanel.SuspendLayout();
			this.configPanel.SuspendLayout();
			this.SuspendLayout();
			// 
			// saveCancelPanel
			// 
			this.saveCancelPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.saveCancelPanel.Controls.Add(this.cancelButton);
			this.saveCancelPanel.Controls.Add(this.saveButton);
			this.saveCancelPanel.Location = new System.Drawing.Point(12, 66);
			this.saveCancelPanel.Name = "saveCancelPanel";
			this.saveCancelPanel.Size = new System.Drawing.Size(279, 29);
			this.saveCancelPanel.TabIndex = 0;
			// 
			// cancelButton
			// 
			this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
			this.cancelButton.Location = new System.Drawing.Point(142, 3);
			this.cancelButton.Name = "cancelButton";
			this.cancelButton.Size = new System.Drawing.Size(75, 23);
			this.cancelButton.TabIndex = 1;
			this.cancelButton.Text = "Cancel";
			this.cancelButton.UseVisualStyleBackColor = true;
			this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
			// 
			// saveButton
			// 
			this.saveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
			this.saveButton.Location = new System.Drawing.Point(61, 3);
			this.saveButton.Name = "saveButton";
			this.saveButton.Size = new System.Drawing.Size(75, 23);
			this.saveButton.TabIndex = 0;
			this.saveButton.Text = "Save";
			this.saveButton.UseVisualStyleBackColor = true;
			this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
			// 
			// configPanel
			// 
			this.configPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
							| System.Windows.Forms.AnchorStyles.Right)));
			this.configPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.configPanel.Controls.Add(this.logCheckBox);
			this.configPanel.Controls.Add(this.testCheckBox);
			this.configPanel.Location = new System.Drawing.Point(12, 12);
			this.configPanel.Name = "configPanel";
			this.configPanel.Size = new System.Drawing.Size(279, 49);
			this.configPanel.TabIndex = 1;
			// 
			// logCheckBox
			// 
			this.logCheckBox.AutoSize = true;
			this.logCheckBox.Location = new System.Drawing.Point(3, 26);
			this.logCheckBox.Name = "logCheckBox";
			this.logCheckBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.logCheckBox.Size = new System.Drawing.Size(137, 17);
			this.logCheckBox.TabIndex = 1;
			this.logCheckBox.Text = "Enable Logger Window";
			this.editConfigToolTip.SetToolTip(this.logCheckBox, "Show/hide the logging console.");
			this.logCheckBox.UseVisualStyleBackColor = true;
			this.logCheckBox.CheckedChanged += new System.EventHandler(this.logCheckBox_CheckedChanged);
			// 
			// testCheckBox
			// 
			this.testCheckBox.AutoSize = true;
			this.testCheckBox.Location = new System.Drawing.Point(3, 3);
			this.testCheckBox.Name = "testCheckBox";
			this.testCheckBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.testCheckBox.Size = new System.Drawing.Size(158, 17);
			this.testCheckBox.TabIndex = 0;
			this.testCheckBox.Text = "Enable Tunnel Auto-Testing";
			this.editConfigToolTip.SetToolTip(this.testCheckBox, resources.GetString("testCheckBox.ToolTip"));
			this.testCheckBox.UseVisualStyleBackColor = true;
			this.testCheckBox.CheckedChanged += new System.EventHandler(this.testCheckBox_CheckedChanged);
			// 
			// editConfigToolTip
			// 
			this.editConfigToolTip.AutomaticDelay = 1000;
			// 
			// EditConfigForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(303, 107);
			this.Controls.Add(this.configPanel);
			this.Controls.Add(this.saveCancelPanel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Name = "EditConfigForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "FireDrill Global Settings";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.EditConfigForm_FormClosed);
			this.saveCancelPanel.ResumeLayout(false);
			this.configPanel.ResumeLayout(false);
			this.configPanel.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel saveCancelPanel;
		private System.Windows.Forms.Button cancelButton;
		private System.Windows.Forms.Button saveButton;
		private System.Windows.Forms.Panel configPanel;
		private System.Windows.Forms.CheckBox testCheckBox;
		private System.Windows.Forms.CheckBox logCheckBox;
		private System.Windows.Forms.ToolTip editConfigToolTip;
	}
}
