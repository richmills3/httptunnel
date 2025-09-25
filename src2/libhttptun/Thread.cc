/* (C) 2003 Kevin Manning.
 * (C) 2005 Richard Mills / The Linux Academy Ltd.
 *
 * Implement the functions of a thread.
 *
 * $Id: Thread.cc,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $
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

#include <iostream>
#include "Thread.hh"
#include "ThreadManager.hh"
#include "MutexVar.hh"

namespace HTTPTunnel {

// Construction/destruction
Thread::Thread(ThreadManager* manager, Callback& cbf) throw(ThreadError)
: m_manager(manager), m_callback(cbf.clone()), m_thread(0), m_sleepCond()
{
	#ifdef DEBUG_THREADS
	std::cerr << "Thread::Thread()" << std::endl;
	#endif

	// Create thread
	if(pthread_create(&m_thread, 0, Thread::threadMain, this) != 0)
		throw ThreadError("pthread_create() failed");
}

Thread::~Thread()
{
	#ifdef DEBUG_THREADS
	std::cerr << "Thread::~Thread()" << std::endl;
	#endif

	// We own the cloned callback
	delete m_callback;

	// Let the manager know we're done
	m_manager->finished(this);

	// We don't bother with things like return values...
	pthread_detach(pthread_self());
}


// Start the thread running
void Thread::start(void)
{
	#ifdef DEBUG_THREADS
	std::cerr << "Thread::start()" << std::endl;
	#endif

	m_callback->operator()();
}


// Sleep a while
void Thread::sleep(MutexVar& mv, const struct timeval& tm)
{
	try {
		// Sleep
		m_sleepCond.timedwait(mv, tm);
	}
	catch(ConditionVarError& e) {
		#ifdef DEBUG_THREADS
		std::cerr << "ConditionVarError caught in sleep(): " << e.what() << std::endl;
		#endif
	}
}

// Wake thread up if it's sleeping
void Thread::wake(void)
{
	try {
		// Signal
		m_sleepCond.signal();
	}
	catch(ConditionVarError& e) {
		#ifdef DEBUG_THREADS
		std::cerr << "ConditionVarError caught in wake(): " << e.what() << std::endl;
		#endif
	}
}


/*************/
/* Accessors */
/*************/


// Get condition var used for sleeping
ConditionVar& Thread::getSleepCond(void)
{
	return m_sleepCond;
}


/*********************/
/* Private interface */
/*********************/


// Start off point for all threads
void* Thread::threadMain(void* args)
{
	// Get thread
	Thread* thread = static_cast<Thread*>(args);

	#ifdef DEBUG_THREADS
	std::cerr << "Entering Thread::threadMain() of thread " << thread << std::endl;
	#endif

	// Dont throw any exceptions ourselves
	try {
		// Let the manager know
		thread->m_manager->started(thread);

		// Let the thread call it's proper work function
		thread->start();
	}
	catch(ThreadError& e) {
		#ifdef DEBUG_THREADS
		std::cerr << "ThreadError caught: " << e.what() << std::endl;
		#endif
	}

	// Tidy up
	delete thread;

	#ifdef DEBUG_THREADS
	std::cerr << "Leaving Thread::threadMain() of thread " << thread << std::endl;
	#endif

	return 0;
}


}	// namespace

