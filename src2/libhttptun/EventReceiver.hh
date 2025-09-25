/* (C) 2005 Richard Mills / The Linux Academy Ltd.
 *
 * An object capable of receiving and executing events.
 *
 * $Id: EventReceiver.hh,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#ifndef _EVENT_RECEIVER_HH_
#define _EVENT_RECEIVER_HH_

#include <vector>
#include "ThreadManager.hh"
#include "ConditionVar.hh"
#include "Mutex.hh"
#include "Thread.hh"
#include "Exceptions.hh"


namespace HTTPTunnel {

class Event;
class TimedEvent;
class Time;

class EventReceiver {
public:
	// Construction/destruction
	EventReceiver();
	virtual ~EventReceiver();

	// Accessors
	bool shuttingDown(void) const;


	/***********/
	/* Methods */
	/***********/

	// Schedule a new event
	void scheduleEvent(Event* event);

	// Reschedule an event
	template<class T, class I> void rescheduleEvent(I identity,
		const Time& time);

	// Cancel events of some type
	template<class T, class I> void cancelEvents(I identity);
	template<class T> void cancelAllEvents(void);
	template<class T, class I> T* cancelAndGetEvent(I identity);

	// Return whether some event is currently scheduled
	template<class T> bool isScheduled(void);
	template<class T, class I> bool isScheduled(I identity);


protected:

	/***********/
	/* Methods */
	/***********/

	// Instruct the event scheuling threads to terminate
	void shutdownSchedulers(void);


	/********/
	/* Data */
	/********/

	// A thread manager
	ThreadManager						m_threadMgr;


private:

	/***********/
	/* Methods */
	/***********/

	// Process events on the event queue - Thread entry point
	void processEvents(void);

	// Shutdown the schedulers
	void shutdownMainScheduler(void);

	// Find events of a particular type matching some identity - Caller holds mutex
	template<class T, class I> std::vector<Event*>::iterator findEvent(I identity);
	template<class T> std::vector<Event*>::iterator findEvent(void);
	

	/********/
	/* Data */
	/********/

	// Event processing thread pointers
	Thread*								m_eventThread;

	// An event queue + condition var & mutex
	std::vector<Event*>				m_events;
	ConditionVar						m_eventsCond;
	Mutex									m_eventsMtx;
	bool									m_eventsRunning;

	// Mutex + CondVar to signal when scheduler shutdown is complete
	Mutex									m_shutdownMtx;
	ConditionVar						m_shutdownCond;

};


}	// namespace


// Include template methods
#include "EventReceiverT.cc"


#endif

