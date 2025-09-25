/* (C) 2005 Richard Mills / The Linux Academy Ltd.
 *
 * Wrap a socket connection in HTTP and tunnel it to some destination.
 *
 * $Id: main.cs,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
 *
 * HTTPTunnel is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2 of the License, or
 * (at your option) any later version.
 *
 * HTTPTunnel is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with HTTPTunnel; if not, write to the Free Software
 * Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA 02111-1307 USA
 *
 */

namespace FireDrill
{
	using System;
	using System.IO;
	using System.Text;
	using System.Threading;
	using System.Windows.Forms;
	using HTTPTunnel;

	public class FireDrill {

		// Parse the command line arguments, and setup the global configuration appropriately.
		private static void parseArgs(string[] args, bool regenerateDefaults,
		ref bool argerr, ref bool cfgerr, ref bool usedDefault)
		{
			argerr = cfgerr = usedDefault = false;

			try {
				// Have we been passed a cfg file name to use?
				if(args.Length == 0) {
					// Parse config from default config file
					usedDefault = true;

					// Should we regenerate default config first?
					if(regenerateDefaults)
						HTTPTunneler.Get().RegenerateDefaultCfgFile();

					// Configure
					HTTPTunneler.Get().ConfigureFromDefaultFile();
				}
				else if(args.Length == 1) {
					// Parse config from specified file
					string cfgFile = args[0];

					// Should we regenerate default config first?
					if(regenerateDefaults)
						HTTPTunneler.Get().RegenerateCfgFile(cfgFile);

					// Configure
					HTTPTunneler.Get().ConfigureFromFile(cfgFile);
				}
				else {
					// Wrong number of args
					argerr = true;
				}
			}
			catch(ConfigError e) {
				Console.WriteLine("Configuration error: {0}", e.Message);
				cfgerr = true;
			}
			catch(TunnelError e) {
				Console.WriteLine("General error: {0}", e.Message);
				cfgerr = true;
			}
		}


		// Display usage instructions
		private static void usage()
		{
			Console.WriteLine("FireDrill version {0} (using {1})", VERSION,
				HTTPTunneler.GetLibBuildName());
			Console.WriteLine("Usage: FireDrill.exe [config_file]");
		}


		// Initialise general process functions
		private static bool initProcess(string[] args)
		{
			bool ok = true;

			// Set logging name to use
			HTTPTunneler.SetName("FireDrill");

			// Parse args and setup config appropriately
			bool argerr = false, cfgerr = false, usedDefault = false;
			parseArgs(args, false, ref argerr, ref cfgerr, ref usedDefault);
			if(argerr) {
				// Display usage
				usage();
				ok = false;
			}
			else if(cfgerr && usedDefault) {
				// Error in default config, try regenerating it
				parseArgs(args, true, ref argerr, ref cfgerr, ref usedDefault);
				if(cfgerr)
					ok = false;
			}

			return ok;
		}


		// Main() entry point
		[STAThread]
		public static void Main(string[] args)
		{
			// Initialise
			if(initProcess(args)) {
				try {
					// Run GUI until shutdown
					MainWindowNew window = new MainWindowNew();
					Application.Run(window);
				}
				catch(TunnelError e) {
					Console.WriteLine("Error running tunneler: {0}", e.Message);
				}
			}
			else {
				Console.WriteLine("Process initialisation failed");
			}

			// Tidy up and exit
			try {
				HTTPTunneler.Release();
			}
			catch(TunnelError e) {
				Console.WriteLine("Error releasing tunneler: {0}", e.Message);
			}
		}


		/********/
		/* Data */
		/********/

		// Version
		private static string		VERSION = "1.3.3";

	}

}	// namespace

