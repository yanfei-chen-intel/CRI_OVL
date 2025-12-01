@echo off
set RA4_STTD="\\al4file1.ra.intel.com\sdx"
set ODS_STTD="\\alpfile3.al.intel.com\sdx_ods"
set CD_SDX="\\s46file1.cd.intel.com\sdx"
set KM_SDX="\\s33file1.kssm.intel.com\sdx"
set NM_SDX="\\f21file6.rr.intel.com\sdx"

set AFO_HOP="\\alpfile4.al.intel.com\hop"
set NM_HOP="\\f21file5.rr.intel.com\hop"

net use I: /delete
echo map CD_SDX %CD_SDX%
net use I: %CD_SDX% /persistent:YES /Y
pause
