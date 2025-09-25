/* (C) 2005 Richard Mills / The Linux Academy Ltd.
 *
 * A raw data reader.
 *
 * $Id: RawReader.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _RAW_READER_HH_
#define _RAW_READER_HH_

#include "Reader.hh"
#include "Exceptions.hh"
#include "TunnelID.hh"

namespace HTTPTunnel {

class Connection;

class RawReader : public Reader {
public:
	// Construction/destruction
	RawReader(Connection* conn, const TunnelID& tid);
	RawReader(Connection* conn);
	virtual ~RawReader();


	/***********/
	/* Methods */
	/***********/

	// Mutators
	void setTunnelID(const TunnelID& tid);


protected:

	/***********/
	/* Methods */
	/***********/

	// Process some newly read raw data
	virtual void processData(const unsigned char* data, unsigned int length)
		throw(ReadError);


	/********/
	/* Data */
	/********/

	// ID of tunnel we work for
	TunnelID								m_tid;

};


}	// namespace

#endif

