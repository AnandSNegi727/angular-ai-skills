set SetupEXE=Lounge Client-10.1000.401.7
set HALO_DB_SERVER=172.28.70.23
set HALO_DB_NAME=HALOCOREDB
set HALO_DB_USER=sa
set HALO_DB_PASSWORD=Password1
set LoungeServiceURI=http://172.28.70.16:9972/LoungeService

"%SetupEXE%" /s /v" /qn /lv installlog_LoungeClient.txt" /v"EDIT_DB_SERVER=%HALO_DB_SERVER%" /v"EDIT_DB_NAME=%HALO_DB_NAME%" /v"EDIT_DB_USER=%HALO_DB_USER%" /v"EDIT_DB_PASSWORD=%HALO_DB_PASSWORD%" /v"EDIT_LOUNGE_SERVICE_URL=%LoungeServiceURI%" /debuglog

