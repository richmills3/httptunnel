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
CC=				g++
SVRAUTH=			FILE
SSL=				NO
NAME=				HTTPTUNNEL

LIBDIRS=			libhttptun
APPOBJS=			main.o


# Default auth settings
AUTHLIBS=

# Default SSL settings
SSLLIBS=
SSLKEY=
SSLCERT=
SSLDEPENDS=

# Default linker settings
LNFLAGS=


# Server authentication settings
ifeq ($(SVRAUTH),DB)
AUTHLIBS=		-lmysqlpp
endif

# SSL settings
ifeq ($(SSL),YES)
SSLKEY=			SSLKey.pem
SSLCERT=			SSLCert.pem
SSLDEPENDS=		$(SSLKEY) $(SSLCERT)
endif


# Application name
TUNLIBNAME=		libhttptun/libhttptun.a
FDSNAME=			Firedrill
FDANAME=			firedrill
HTSNAME=			HTTPTunnel
HTANAME=			httptunnel
ifeq ($(NAME),FIREDRILL)
NAMEFLAGS=		-DSTRNAME=\"${FDSNAME}\"
APPNAME=			$(FDANAME)
else
NAMEFLAGS=		-DSTRNAME=\"${HTSNAME}\"
APPNAME=			$(HTANAME)
endif


# Build objects
TUNAPPOBJS=		$(APPOBJS)
GLOBALLIBS=		-lpthread


# Linux specific
ifeq ($(findstring Linux,$(OS)),Linux)
ifeq ($(SSL),YES)
SSLLIBS=			-lssl -lcrypto
endif
PLATFORMLIBS=	$(SSLLIBS)
LNFLAGS=	-rdynamic
endif

# Solaris specific
ifeq ($(findstring SunOS,$(OS)),SunOS)
ifeq ($(SSL),YES)
SSLLIBS=			-L/usr/local/ssl/lib -lssl -lcrypto -ldl
endif
PLATFORMLIBS=	$(SSLLIBS) -lsocket -lnsl -lrt
endif

# Mac OS X specific
ifeq ($(findstring Darwin,$(OS)),Darwin)
ifeq ($(SSL),YES)
SSLLIBS=			-lssl -lcrypto
endif
PLATFORMLIBS=	$(SSLLIBS)
endif

# Cygwin specific
ifeq ($(findstring CYGWIN,$(OS)),CYGWIN)
ifeq ($(SSL),YES)
SSLLIBS=			-lssl -lcrypto
endif
PLATFORMLIBS=	$(SSLLIBS)
endif


# Includes & compile flags
VERSION=			1.4.1
INCLUDES=		-I. -I./libhttptun
#DEBUGCFLAGS=	-g -DDEBUG_TUN -DDEBUG_LOG_DATA -DDEBUG_THREADS -DDEBUG_EVENTS
#DEBUGCFLAGS=	-g -DDEBUG_TUN -DDEBUG_HTTP_MSG_LOSS
DEBUGCFLAGS=	-g -DDEBUG_TUN
#DEBUGCFLAGS=	-g
GLOBALCFLAGS=	-Wall -DVERSION=\"$(VERSION)\" $(NAMEFLAGS) $(DEBUGCFLAGS)
CCFLAGS=			$(GLOBALCFLAGS) $(INCLUDES)
LIBS=				$(GLOBALLIBS) $(AUTHLIBS) $(PLATFORMLIBS)

# Dependencies
GLOBALDEPS=		Makefile
TUNAPPDEPENDS=	$(patsubst %.o,%.d,$(TUNAPPOBJS))
DEPENDS=			$(TUNAPPDEPENDS) $(TSTAPPDEPENDS)


#############
# Build rules
#############

# Top level
.PHONY:	all
all:	depend libdirs $(APPNAME) $(SSLDEPENDS)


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


# SSL
$(SSLKEY):
	openssl genrsa -out $(SSLKEY) 1024

$(SSLCERT):	$(SSLKEY)
	openssl req -new -x509 -key $(SSLKEY) -batch -subj /O=TheLinuxAcademy \
	-out $(SSLCERT)


# Library
.PHONY:	libdirs $(LIBDIRS)
libdirs:	$(LIBDIRS)

$(LIBDIRS):
	$(MAKE) -C $@


# Application
$(APPNAME):	$(TUNAPPOBJS) libdirs
	$(CC) $(LNFLAGS) -o $(APPNAME) $(TUNAPPOBJS) $(TUNLIBNAME) $(LIBS)

%.o:	%.cc $(GLOBALDEPS)
	$(CC) -c $(CCFLAGS) $*.cc


####################
# Other useful rules
####################

.PHONY:	clean
clean:
	cd libhttptun && $(MAKE) clean
	rm -f $(APPNAME) *.o *.d core* *.pem

