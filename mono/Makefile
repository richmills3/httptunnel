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

APPNAME=			FireDrill

EXEFILES=		main.cs MainWindowNew.cs MainWindowNew.designer.cs \
					EditTunnelForm.cs EditTunnelForm.designer.cs \
					ViewClientTunnelForm.cs ViewClientTunnelForm.designer.cs \
					ViewServerTunnelForm.cs ViewServerTunnelForm.designer.cs \
					EditConfigForm.cs EditConfigForm.designer.cs

RESXFILES=		EditConfigForm.resx EditTunnelForm.resx MainWindowNew.resx \
					ViewClientTunnelForm.resx ViewServerTunnelForm.resx

RESOURCEFILES=	$(patsubst %.resx,$(APPNAME).%.resources,$(RESXFILES))

EXENAME=			$(APPNAME).exe

LIBDIRS=			LibHTTPTunnel

GLOBALLIBS=		-r:System.Windows.Forms -r:System.Drawing -r:System.Data \
					-r:Mono.Security

RESOURCELIBS=	$(patsubst %,-resource:%,$(RESOURCEFILES))

EXELIBS=			$(GLOBALLIBS) $(RESOURCELIBS) -lib:./$(LIBDIRS) -r:HTTPTunnel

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

# Top level
.PHONY:	all
all:	libdirs $(RESOURCEFILES) $(EXENAME)


# Library
.PHONY:	libdirs $(LIBDIRS)
libdirs:	$(LIBDIRS)

$(LIBDIRS):
	$(MAKE) -C $@
	cp $(LIBDIRS)/HTTPTunnel.dll* .


# Resource files
$(APPNAME).%.resources:	%.resx $(GLOBALDEPS)
	resgen2 $*.resx $(APPNAME).$*.resources

# Application
$(EXENAME):	$(EXEFILES) $(GLOBALDEPS) libdirs
	$(CC) $(CCFLAGS) $(EXELIBS) -out:$(EXENAME) $(EXEFILES)


####################
# Other useful rules
####################

.PHONY:	clean
clean:
	cd $(LIBDIRS) && $(MAKE) clean
	rm -f *.exe *.mdb *.dll *.resources

