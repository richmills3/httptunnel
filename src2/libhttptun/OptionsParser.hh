/* (C) 2006 Richard Mills / The Linux Academy Ltd.
 *
 * Parse options from either the command line or a config file.
 *
 * $Id: OptionsParser.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
 *
 * This file is part of HTTPTunnel.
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

#ifndef _OPTIONS_PARSER_HH_
#define _OPTIONS_PARSER_HH_

#include <string>
#ifdef AUTH_FILE
#include <map>
#endif
#include "Exceptions.hh"
#include "Enums.hh"
#include "AddrInfo.hh"

namespace HTTPTunnel {

class ConfigBlob;

class OptionsParser {
public:
	// Construction/destruction
	OptionsParser();
	~OptionsParser();

	// Parse the contents of a config file
	void parseCfgFile(const char* name) throw(ConfigError);

	// Parse some config blob
	void parseBlob(const ConfigBlob& blob) throw(ConfigError);

	// Create default config file
	void createDefaultConfigFile(const char* name) throw(ConfigError);


private:

	/***********/
	/* Methods */
	/***********/

	// Check and get numeric value
	unsigned int getNumeric(const std::string& from, std::string err) const
		throw(ConfigError);

	// Check string formatting
	bool isNumeric(const std::string& str) const;

	// Parse section lines
	void parseGlobal(std::string line) throw(ConfigError);
	void parseClient(std::string line) throw(ConfigError);
	void parseServer(std::string line) throw(ConfigError);

	// Use parsed options for a section to create runtime config
	void sectionFinished(bool global, bool client, bool server)
		throw(ConfigError);

	// Check we have valid addresses
	bool gotValidLocal(void) const;
	bool gotValidDest(void) const;


	/********/
	/* Data */
	/********/

	// Parsed general config
	std::string					m_localIP;
	unsigned int				m_localPort;
	AddrInfo::Family			m_localFamily;
	std::string					m_sslCert;
	std::string					m_sslCertKey;

	// Parsed client config
	bool							m_cliFixed;
	bool							m_cliSOCKS;
	bool							m_cliProxy;
	bool							m_cliSocketTun;
	Enums::Protocol			m_cliProtocol;
	std::string					m_cliServerIP;
	unsigned int				m_cliServerPort;
	bool							m_cliSSL;
	std::string					m_cliProxyIP;
	unsigned int				m_cliProxyPort;
	std::string					m_cliProxyUser;
	std::string					m_cliProxyPasswd;
	std::string					m_cliDestIP;
	unsigned int				m_cliDestPort;
	std::string					m_cliAuthUser;
	std::string					m_cliAuthPasswd;
	std::string					m_cliTune;

	// Parsed server config
	std::string					m_svrFirewallIPs;
	std::string					m_svrFirewallPorts;
	bool							m_svrAuth;
	bool							m_svrSSL;
	bool							m_svrSocketTun;

	#ifdef AUTH_FILE
	std::map<std::string, std::string>		m_passwds;
	std::map<std::string, unsigned int>		m_tunnelnos;
	std::map<std::string, unsigned int>		m_bandwidths;
	#endif

};


}	// namespace

#endif

