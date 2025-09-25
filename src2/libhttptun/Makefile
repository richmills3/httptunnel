# (C) 2008 Richard Mills / The Linux Academy Ltd.
#
# Makefile for libhttptun
#
# $Id: Makefile,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $

#############
# Global bits
#############

SHELL=			/bin/sh
OS=				$(shell uname -s)
CC=				g++
AR=				ar
SVRAUTH=			FILE
SSL=				NO

LIBOBJS=			HTTPTunneler.o Logger.o Server.o ClientServer.o ServerServer.o \
					Sock.o TCPSock.o UDPSock.o SSLSock.o Tunnel.o TestTunnel.o \
					ClientTunnel.o TestClientTunnel.o ServerTunnel.o TestServerTunnel.o \
					Tunneler.o ClientTunneler.o SOCKSClientTunneler.o ServerTunneler.o \
					TunnelParms.o ClientTunnelParms.o ServerTunnelParms.o TuneSettings.o \
					Reader.o RawReader.o SOCKSReader.o HTTPReader.o Writer.o \
					RawWriter.o HTTPWriter.o Connection.o RawConnection.o \
					DummyRawConnection.o SOCKSConnection.o HTTPConnection.o \
					HTTPMsg.o HTTPRequestMsg.o HTTPResponseMsg.o HTTPGetMsg.o \
					MsgParms.o HTTPMsgParms.o ErrorMsgParms.o AutoPtr.o TunnelStats.o \
					Payload.o RawBuff.o Utils.o Time.o URLCode.o SeqNo.o Firewall.o \
					MD5.o MD4.o DES.o OptionsParser.o GlobalConfig.o SideConfig.o \
					ClientSideConfig.o ServerSideConfig.o ProxySettings.o \
					TunnelConfig.o TunnelID.o TunnelerID.o Authenticator.o \
					ClientAuthenticator.o ServerAuthenticator.o \
					DefaultServerAuthenticator.o AuthDigest.o AuthSettings.o \
					ServerAuthSettings.o User.o Quotas.o ConnectionManager.o \
					ConnectProxy.o EventReceiver.o IdentifyEvent.o \
					Event.o ConnectResultEvent.o ShutdownTunnelEvent.o \
					TunnelDestroyedEvent.o Exceptions.o IPAddr.o \
					ShutdownConnectionEvent.o ReadEvent.o ConnectionErrorEvent.o \
					TunnelUnviableEvent.o MsgArrivedEvent.o TimedEvent.o ConnectEvent.o \
					RawDataArrivedEvent.o PollTimeoutEvent.o CheckAckEvent.o \
					SendMsgEvent.o LeakTunnelErrorEvent.o TunnelStateEvent.o \
					ConnectionStateEvent.o ConnectionManagementEvent.o AuditEvent.o \
					TunnelManagementEvent.o UDPSilentEvent.o FlushConnectionEvent.o \
					LaunchServerTestEvent.o NewTunnelParmsEvent.o AuthSuccessEvent.o \
					NTLM.o SecurityBuff.o ConfigBlob.o GlobalConfigBlob.o \
					ClientConfigBlob.o ServerConfigBlob.o SockTunClientConfigBlob.o \
					SockTunServerConfigBlob.o SockTunClient.o SockTunServer.o \
					TCPSockTunServer.o UDPSockTunServer.o TCPSockTunClient.o \
					UDPSockTunClient.o SockTunCallback.o SockTunHandle.o \
					ClientSockTunHandle.o ServerSockTunHandle.o AddrInfo.o \
					ThreadManager.o Thread.o Callback.o Mutex.o MutexVar.o ConditionVar.o

CLIOBJS=			testcli.o
SVROBJS=			testsvr.o


# Default auth settings
AUTHOBJS=
AUTHLIBS=
AUTHINCLUDES=
AUTHFLAGS=

# Default SSL settings
SSLLIBS=
SSLINCLUDES=
SSLFLAGS=


# Server authentication settings
ifeq ($(SVRAUTH),DB)
AUTHOBJS=		DBServerAuthenticator.o DBUserDetails.o
AUTHLIBS=		-lmysqlpp
AUTHINCLUDES=	-I/usr/include/mysql -I/usr/include/mysql++
AUTHFLAGS=		-DAUTH_DB
endif

ifeq ($(SVRAUTH),FILE)
AUTHOBJS=		FileServerAuthenticator.o
AUTHFLAGS=		-DAUTH_FILE
endif

# SSL settings
ifeq ($(SSL),YES)
SSLFLAGS=		-DUSE_SSL
endif


# Application name
TUNLIBNAME=		libhttptun.a
APPCLINAME=		testcli
APPSVRNAME=		testsvr


# Build objects
TUNLIBOBJS=		$(LIBOBJS) $(AUTHOBJS)
APPCLIOBJS=		$(CLIOBJS)
APPSVROBJS=		$(SVROBJS)
GLOBALLIBS=		-lpthread


# Linux specific
ifeq ($(findstring Linux,$(OS)),Linux)
PLATFORMNAME=	LINUX
ifeq ($(SSL),YES)
SSLINCLUDES=	-I/usr/include/openssl
SSLLIBS=			-lssl -lcrypto
endif
PLATFORMLIBS=	$(SSLLIBS)
endif

# Solaris specific
ifeq ($(findstring SunOS,$(OS)),SunOS)
PLATFORMNAME=	SOLARIS
ifeq ($(SSL),YES)
SSLINCLUDES=	-I/usr/local/ssl/include/openssl -I/usr/local/ssl/include
SSLLIBS=			-L/usr/local/ssl/lib -lssl -lcrypto -ldl
endif
PLATFORMLIBS=	$(SSLLIBS) -lsocket -lnsl -lrt
endif

# Mac OS X specific
ifeq ($(findstring Darwin,$(OS)),Darwin)
PLATFORMNAME=	OSX
ifeq ($(SSL),YES)
SSLINCLUDES=	-I/usr/include/openssl
SSLLIBS=			-lssl -lcrypto
endif
PLATFORMLIBS=	$(SSLLIBS)
endif

# Cygwin specific
ifeq ($(findstring CYGWIN,$(OS)),CYGWIN)
PLATFORMNAME=	CYGWIN
ifeq ($(SSL),YES)
SSLINCLUDES=	-I/usr/include/openssl
SSLLIBS=			-lssl -lcrypto
endif
PLATFORMLIBS=	$(SSLLIBS)
endif


# Includes & compile flags
VERSION=			1.4.1
PLATFORM=		-DPLATFORM_$(PLATFORMNAME) -DPLATNAME=\"$(PLATFORMNAME)\"
INCLUDES=		-I. $(SSLINCLUDES) $(AUTHINCLUDES)
#DEBUGCFLAGS=	-g -DDEBUG_TUN -DDEBUG_LOG_DATA -DDEBUG_THREADS -DDEBUG_EVENTS
#DEBUGCFLAGS=	-g -DDEBUG_TUN -DDEBUG_HTTP_MSG_LOSS
DEBUGCFLAGS=	-g -DDEBUG_TUN
#DEBUGCFLAGS=	-g
GLOBALCFLAGS=	-Wall -DLIBVERSION=\"$(VERSION)\" $(PLATFORM) $(DEBUGCFLAGS) \
					$(AUTHFLAGS) $(SSLFLAGS) $(EXCFLAGS)
CCFLAGS=			$(GLOBALCFLAGS) $(INCLUDES)
LIBS=				$(GLOBALLIBS) $(AUTHLIBS) $(PLATFORMLIBS)

# Dependencies
GLOBALDEPS=		Makefile
TUNLIBDEPENDS=	$(patsubst %.o,%.d,$(TUNLIBOBJS))
APPCLIDEPENDS=	$(patsubst %.o,%.d,$(APPCLIOBJS))
APPSVRDEPENDS=	$(patsubst %.o,%.d,$(APPSVROBJS))
DEPENDS=			$(TUNLIBDEPENDS) $(APPCLIDEPENDS) $(APPSVRDEPENDS)


#############
# Build rules
#############

# Top level
.PHONY:	all
all:	depend $(TUNLIBNAME)

# Dependencies
include $(DEPENDS)

%.d:	%.cc
	@echo -- makedepend $@
	@bash -c '$(CC) $(CCFLAGS) -M $(<F) >$(*F).d; \
		[ -s $(*F).d ] || rm -f $(*F).d '; \
		exit_status=$$? ; \
	if [ $${exit_status} -ne 0 ]; then exit $${exit_status}; fi

.PHONY:	depend
depend:	$(DEPENDS)

# Library
$(TUNLIBNAME):	$(TUNLIBOBJS)
	$(AR) -r $(TUNLIBNAME) $(TUNLIBOBJS)

# Test applications
.PHONY:	test
test:	$(APPCLINAME) $(APPSVRNAME) $(TUNLIBNAME)

$(APPCLINAME):	$(CLIOBJS) $(TUNLIBNAME)
	$(CC) -o $(APPCLINAME) $(CLIOBJS) $(TUNLIBNAME) $(LIBS)

$(APPSVRNAME):	$(APPSVROBJS) $(TUNLIBNAME)
	$(CC) -o $(APPSVRNAME) $(APPSVROBJS) $(TUNLIBNAME) $(LIBS)

%.o:	%.cc $(GLOBALDEPS)
	$(CC) -c $(CCFLAGS) $*.cc


####################
# Other useful rules
####################

.PHONY:	clean
clean:
	rm -f $(TUNLIBNAME) $(APPCLINAME) $(APPSVRNAME) *.o *.d

