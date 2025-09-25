# (C) 2005 Richard Mills / The Linux Academy Ltd.
#
# Makefile for HTTPTunnel
#
# $Id: Makefile,v 1.1.1.1 2013/06/15 10:20:55 rich Exp $

#############
# Global bits
#############

SHELL=			/bin/sh
OS=				$(shell uname -s)
CC=				gmcs

LIBNAME=			HTTPTunnel

LIBFILES=		HTTPTunneler.cs Exceptions.cs Config.cs Logger.cs \
					Globals.cs Sock.cs TCPSock.cs UDPSock.cs SSLSock.cs \
					Server.cs ClientServer.cs ServerServer.cs Tunneler.cs \
					ClientTunneler.cs ServerTunneler.cs TunnelID.cs TunnelerID.cs \
					Connection.cs HTTPMsg.cs ConnectResultEvent.cs RawBuff.cs \
					EventReceiver.cs Event.cs TimedEvent.cs Tunnel.cs \
					ClientTunnel.cs TestClientTunnel.cs ServerTunnel.cs \
					TestTunnel.cs TestServerTunnel.cs TunnelParms.cs \
					ClientTunnelParms.cs ServerTunnelParms.cs TuneSettings.cs \
					ConnectionErrorEvent.cs MsgParms.cs HTTPMsgParms.cs \
					ConnectEvent.cs Utils.cs Payload.cs HTTPRequestMsg.cs \
					ProxySettings.cs HTTPGetMsg.cs SeqNo.cs \
					HTTPResponseMsg.cs SideConfig.cs ClientSideConfig.cs ServerSideConfig.cs \
					TunnelConfig.cs IdentifyEvent.cs CheckAckEvent.cs \
					LeakTunnelErrorEvent.cs MsgArrivedEvent.cs \
					PollTimeoutEvent.cs RawDataArrivedEvent.cs ReadEvent.cs \
					Reader.cs Writer.cs SendMsgEvent.cs ShutdownConnectionEvent.cs \
					ShutdownTunnelEvent.cs TunnelUnviableEvent.cs \
					RawReader.cs HTTPReader.cs RawWriter.cs HTTPWriter.cs \
					RawConnection.cs DummyRawConnection.cs HTTPConnection.cs OptionsParser.cs \
					Predicate.cs ConnectionStateEvent.cs TunnelStateEvent.cs \
					SOCKSReader.cs SOCKSConnection.cs SOCKSClientTunneler.cs \
					ConnectionManagementEvent.cs LoggerForm.cs LoggerForm.Designer.cs \
					Time.cs TunnelManagementEvent.cs AuditEvent.cs AuthDigest.cs \
					URLCode.cs Authenticator.cs ClientAuthenticator.cs \
					ServerAuthenticator.cs DefaultServerAuthenticator.cs AuthSettings.cs \
					ServerAuthSettings.cs User.cs Firewall.cs Quotas.cs \
					ErrorMsgParms.cs ConnectionManager.cs \
					ConnectProxy.cs Enums.cs UDPSilentEvent.cs FlushConnectionEvent.cs \
					LaunchServerTestEvent.cs NewTunnelParmsEvent.cs TunnelStats.cs \
					AuthSuccessEvent.cs NTLM.cs SecurityBuff.cs ConfigBlob.cs \
					GlobalConfigBlob.cs ClientConfigBlob.cs ServerConfigBlob.cs \
					SockTunClientConfigBlob.cs SockTunServerConfigBlob.cs SockTunClient.cs \
					SockTunServer.cs TCPSockTunClient.cs UDPSockTunClient.cs \
					TCPSockTunServer.cs UDPSockTunServer.cs SockTunHandle.cs \
					ClientSockTunHandle.cs ServerSockTunHandle.cs TunnelDestroyedEvent.cs \
					AddrInfo.cs IPAddr.cs

RESXFILES=		LoggerForm.resx

RESOURCEFILES=	$(patsubst %.resx,$(LIBNAME).%.resources,$(RESXFILES))

CLIFILES=		testcli.cs
SVRFILES=		testsvr.cs

DLLNAME=			$(LIBNAME).dll
CLIEXENAME=		TestCli.exe
SVREXENAME=		TestSvr.exe

GLOBALLIBS=		-r:System.Windows.Forms -r:System.Drawing -r:System.Data \
					-r:Mono.Security

RESOURCELIBS=	$(patsubst %,-resource:%,$(RESOURCEFILES))

DLLLIBS=			$(GLOBALLIBS) $(RESOURCELIBS)
EXELIBS=			$(GLOBALLIBS) -lib:. -r:$(LIBNAME)

INCLUDES=

GLOBALCFLAGS=	-debug -nowarn:0414
#GLOBALCFLAGS=	-debug -d:DEBUG_TUN -nowarn:0414

GLOBALDEPS=		Makefile


################
# Linux specific
################

CCFLAGS=			$(GLOBALCFLAGS) $(INCLUDES)


#############
# Build rules
#############

all:	$(DLLNAME)

test:	$(DLLNAME) $(CLIEXENAME) $(SVREXENAME)

$(LIBNAME).%.resources:	%.resx $(GLOBALDEPS)
	resgen2 $*.resx $(LIBNAME).$*.resources

$(CLIEXENAME):	$(CLIFILES) $(GLOBALDEPS) $(DLLNAME)
	$(CC) $(CCFLAGS) $(EXELIBS) -out:$(CLIEXENAME) $(CLIFILES)

$(SVREXENAME):	$(SVRFILES) $(GLOBALDEPS) $(DLLNAME)
	$(CC) $(CCFLAGS) $(EXELIBS) -out:$(SVREXENAME) $(SVRFILES)

$(DLLNAME):	$(LIBFILES) $(RESOURCEFILES) $(GLOBALDEPS)
	$(CC) $(CCFLAGS) $(DLLLIBS) -target:library -out:$(DLLNAME) $(LIBFILES)
	

####################
# Other useful rules
####################

clean:
	rm -f *.exe *.dll *.mdb *.resources

