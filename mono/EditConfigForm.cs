using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HTTPTunnel;

namespace FireDrill
{
	public partial class EditConfigForm : Form
	{
		public EditConfigForm(Globals glob)
		{
			m_glob = glob;
			m_closed = false;
			m_enableTest = false;
			m_enableLogger = false;

			// Get initial config settings
			m_gettingInitialConfig = true;
			getConfigFromConfig();

			// Initialise full GUI
			InitializeComponent();
			setupGUI();
			m_gettingInitialConfig = false;
		}


		/*********************/
		/* Private Interface */
		/*********************/


		/***********/
		/* Methods */
		/***********/

		// Setup GUI controls from current config
		private void setupGUI()
		{
			// Setup testing
			if(m_enableTest) {
				testCheckBox.Checked = true;
			}
			else {
				testCheckBox.Checked = false;
			}

			// Setup logger
			if(m_enableLogger) {
				logCheckBox.Checked = true;
			}
			else {
				logCheckBox.Checked = false;
			}
		}

		
		// Get current config settings
		private void getConfigFromConfig()
		{
			m_enableTest = m_glob.cfg().getTesting();
			m_enableLogger = m_glob.cfg().getShowLog();
		}


		// Set new config settings
		private void setConfigFromGUI()
		{
			// Update & save global config
			m_glob.cfg().setTesting(m_enableTest, true);
			m_glob.cfg().setShowLog(m_enableLogger);
			m_glob.cfg().dumpToFile();
		}


		// Tidy up and close
		private void closeEdit(bool discardChanges)
		{
			if(!m_closed) {
				m_closed = true;

				// Keep changes?
				if(!discardChanges) {
					setConfigFromGUI();
				}

				// Close this dialog
				Close();
			}
		}


		/********/
		/* Data */
		/********/

		// Globals
		private Globals					m_glob;

		// Are we initialising?
		private bool						m_gettingInitialConfig;

		// Have we closed?
		private bool						m_closed;

		// Edited settings
		private bool						m_enableTest;
		private bool						m_enableLogger;


		/***************/
		/* Form Events */
		/***************/


		private void saveButton_Click(object sender, EventArgs e)
		{
			// Save and close
			closeEdit(false);
		}

		private void cancelButton_Click(object sender, EventArgs e)
		{
			// Just close
			closeEdit(true);
		}

		private void EditConfigForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			// Just close
			closeEdit(true);
		}

		private void testCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				m_enableTest = testCheckBox.Checked;
			}
		}

		private void logCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			if(!m_gettingInitialConfig) {
				m_enableLogger = logCheckBox.Checked;
			}
		}

	}
}
