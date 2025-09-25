/* (C) 2005 Richard Mills / The Linux Academy Ltd.
 *
 * An object capable of receiving and executing events.
 *
 * $Id: EventReceiver.cc,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#include <algorithm>
#include <iostream>
#include <sstream>
#include "EventReceiver.hh"
#include "Event.hh"
#include "TimedEvent.hh"
#include "MutexVar.hh"
#include "Debug.hh"
#include "Callback.hh"
#include "Logger.hh"


namespace HTTPTunnel {


// Referenec to global logger
extern Logger* g_pLogger;


// Construction/destruction
EventReceiver::EventReceiver()
: m_threadMgr(), m_eventThread(0), m_events(), m_eventsCond(), m_eventsMtx(),
  m_eventsRunning(true), m_shutdownMtx(), m_shutdownCond()
{
	// Launch main event scheduler loop
	ZeroArgClassCallback<EventReceiver> cb(&EventReceiver::processEvents, this);
	m_eventThread = m_threadMgr.newThread(cb);
}

EventReceiver::~EventReceiver()
{
	#ifdef DEBUG_TUN
	// Take event queue mutex
	MutexVar emv(m_eventsMtx);

	// Check shutdown has been performed by derived class
	if(m_eventsRunning) {
		DPRINTE("EventReceiver not shutdown by derived class");
	}

	// Check we don't have any events left unprocessed
	if(m_events.size() != 0) {
		DPRINTE("EventReceiver has unprocessed events in destructor");
	}
	#endif
}


/*************/
/* Accessors */
/*************/


// Are we shutting down?
bool EventReceiver::shuttingDown(void) const
{
	return (!m_eventsRunning);
}


/********************/
/* Public Interface */
/********************/


// Schedule a new event
void EventReceiver::scheduleEvent(Event* event)
{
	// Take event queue mutex
	MutexVar emv(m_eventsMtx);

	#ifdef DEBUG_EVENTS_SCHEDULING
	unsigned int queuedPos = 0;
	#endif

	// Are we allowed to schedule new events?
	if(m_eventsRunning && m_eventThread) {
		// Insert event at right place in queue
		std::vector<Event*>::iterator eit = std::upper_bound(m_events.begin(),
			m_events.end(), event, Event::PredRunTime());
		m_events.insert(eit, event);

		// Signal timed event scheduling thread it has some work
		m_eventsCond.signal();

		#ifdef DEBUG_EVENTS_SCHEDULING
		for(eit = m_events.begin(); eit != m_events.end(); ++eit, ++queuedPos) {
			if(*eit == event)
				break;
		}
		#endif
	}
	else {
		// Can't schedule new event
		if(!m_eventsRunning)
			g_pLogger->warn("Can't schedule event because we are shutting down");
		else if(m_eventThread == 0)
			g_pLogger->error("Can't schedule event because we have no thread");

		// Free up unscheduled event
		delete event;
		event = 0;
	}

	#ifdef DEBUG_EVENTS_SCHEDULING
	if(m_events.size() > 1) {
		std::stringstream dbg;
		dbg << "### ";
		dbg << "Scheduled new event at queue pos " << queuedPos;
		dbg << ", event queue size " << m_events.size();

		if(m_events.size() > queuedPos + 1) {
			dbg << std::endl;
			dbg << "This event time = " << event->getRunTime() << ", ";
			dbg << "Next event time = " << m_events[queuedPos + 1]->getRunTime();
		}

		if(event) {
			dbg << std::endl;
			dbg << "Event details: ";
			event->details(dbg);
		}
		//std::vector<Event*>::iterator deit;
		//for(deit = m_events.begin(); deit != m_events.end(); ++deit) {
		//	(*deit)->details(dbg);
		//}
		DPRINTV(dbg.str());
	}
	#endif
}


/***********************/
/* Protected Interface */
/***********************/


// Instruct the event scheuling thread to terminate
void EventReceiver::shutdownSchedulers(void)
{
	// Main scheduler
	shutdownMainScheduler();
}


/*********************/
/* Private Interface */
/*********************/


// Process events on the event queue - Thread entry point
void EventReceiver::processEvents(void)
{
	try {
		// Take event queue mutex
		MutexVar emv(m_eventsMtx);

		// Run until told to stop
		while(m_eventsRunning) {

			// Process next event on the queue
			if(m_events.size() > 0) {
				// Get first event
				Event* event = m_events.front();

				// Is it time to run this event?
				Time runTime = event->getRunTime();
				if(runTime.elapsed()) {
					// Run & delete event
					m_events.erase(m_events.begin());
					emv.unlock();
					event->execute();
					delete event;
					emv.lock();
				}
				else {
					// Wait until event scheduled time or until new event scheduled
					m_eventsCond.timedwait(emv, runTime.getTimeVal());
				}
			}
			else {
				// Should we accept any more events?
				if(m_eventsRunning) {
					// Wait for more events
					m_eventsCond.wait(emv);
				}
			}
		}

		// Clear up any still pending events
		while(m_events.size() > 0) {
			Event* event = m_events.front();
			m_events.erase(m_events.begin());
			delete event;
		}

		// Unlock timed events
		emv.unlock();

		// Signal we have finished
		MutexVar smv(m_shutdownMtx);
		m_shutdownCond.signal();
		smv.unlock();
	}
	catch(TunnelError& e) {
		g_pLogger->error("TunnelError while processing events: " + e.what());
	}
	catch(std::exception& e) {
		g_pLogger->error("Unknown exception while processing events");
	}
}


// Shutdown the main event scheduler thread
void EventReceiver::shutdownMainScheduler(void)
{
	// Take event queue mutex
	MutexVar emv(m_eventsMtx);

	// Take shutdown mutex
	MutexVar smv(m_shutdownMtx);

	// Indicate to the scheduler we are shutting down
	m_eventsRunning = false;

	// Do we have a scheduler thread?
	if(m_eventThread) {
		// Signal the scheduler to empty its event queue
		m_eventsCond.signal();
		emv.unlock();

		// Wait until the scheduler returns
		m_shutdownCond.wait(smv);
	}
}


}	// namespace

