/* (C) 2008 Richard Mills / The Linux Academy Ltd.
 *
 * Encapsulate global configuration settings in a handy blob.
 *
 * $Id: GlobalConfigBlob.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _GLOBAL_CONFIG_BLOB_HH_
#define _GLOBAL_CONFIG_BLOB_HH_

#include <string>
#include "ConfigBlob.hh"
#include "Debug.hh"

namespace HTTPTunnel {

class GlobalConfigBlob : public ConfigBlob {
public:
	// Construction/destruction
	GlobalConfigBlob();
	GlobalConfigBlob(unsigned int debug);
	GlobalConfigBlob(const GlobalConfigBlob& that);
	virtual ~GlobalConfigBlob();

	// Assignment
	GlobalConfigBlob& operator=(const GlobalConfigBlob& that);

	// Accessors
	virtual std::string getType(void) const;
	virtual std::string getConfig(void) const;

	// Mutators
	void setDebug(unsigned int debug);


protected:

	/********/
	/* Data */
	/********/

	// Debug level
	unsigned int				m_debug;

};


}	// namespace HTTPTunnel

#endif

