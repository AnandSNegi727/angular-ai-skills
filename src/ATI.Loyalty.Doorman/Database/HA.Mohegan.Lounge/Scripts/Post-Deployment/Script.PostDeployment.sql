INSERT UC_X_Config SELECT 100, 'LoungeServiceURI','URI of lounge service','http://localhost:8080/LoungeService',null,null,null,null,null,null,null
INSERT UC_X_Config SELECT 101, 'PlayerActivityServiceURL','URI of player activity service','http://localhost:8381/activities/2.0.0/',null,null,null,null,null,null,null
INSERT UC_X_Config SELECT 102, 'PlayerCompServiceURL','URI of player comp service','http://localhost:53655/playerCompService/v1.1.0/',null,null,null,null,null,null,null
INSERT UC_X_Config SELECT 103, 'LoungeDayStart','The hour of the day when a lounge day rolls to the next day; 0 = midnight','4',null,null,null,null,null,1,1
INSERT UC_X_Config SELECT 104, 'EmployeeIDAttribute','AD attribute name for employee number','employeeID',null,null,null,null,null,1,1
INSERT UC_X_Config SELECT 315, 'singlepropertymode','Y = single property; N = multiproperty','Y',null,null,null,null,null,1,1
INSERT UC_X_Config SELECT 315, 'corpprop','When in single property mode; this is the corp / prop','G1',null,null,null,null,null,1,1
insert UC_X_Config select 21, 'ADDOMAIN','Domain info','ADDomain',null,null,null,null,null,1,null
insert UC_X_Config select 22, 'LDAPPATH','LDAP Path','LDAP://10.0.1.245:389/DC=LME,DC=local',null,null,null,null,null,1,null

insert UC_X_configdetail select 21,1,'LME.local','lmetest','CMP8qjJh87nnJyvYayEwmDDKDqKyL4CEXyCsO67NEJ8=','UC','LDAP://10.0.1.245:389/DC=LME,DC=local',null,null,null,null,null,null,null,null,null,1,null
insert UC_X_configdetail select 21,1,'IDSINDIA','sreejithv','nWvx4F1H9TDiAgE1J78lKg==','IDS','LDAP://domain.IDSINDIA.co.in/OU=IDSINDIA-Family,DC=domain,DC=IDSINDIA,DC=co,DC=in',null,null,null,null,null,null,null,null,null,1,null
insert UC_X_configdetail select 21,1,'HOUSEADV-AD.local','lmetest','lmetest','UC','LDAP://10.0.1.245:389/DC=HouseADV-AD,DC=local',null,null,null,null,null,null,null,null,null,1,null

INSERT UC_X_Function SELECT 149,NULL,'LOUNGELOGIN','Allows users to log into the lounge application',1,1,10,null,null,null,null,null,null,null

INSERT UC_U_ADGroup SELECT 'UC_Admin',1

INSERT UC_X_GroupFunctionXref SELECT 1,1,1,NULL,NULL,NULL,NULL,1

INSERT LNG.UC_X_Lounge SELECT 1, 'Feather','Feather Lounge',1,22.00, 'FEA',NULL,NULL,NULL,NULL
INSERT LNG.UC_X_Lounge SELECT 2, 'Arrowhead','Arrowhead Lounge',1,19.00, 'ARR',NULL,NULL,NULL,NULL
INSERT LNG.UC_X_Lounge SELECT 3, 'Sachem','Sachem Lounge',1,14.00, 'SAC',NULL,NULL,NULL,NULL
INSERT LNG.UC_X_Lounge SELECT 4, '33rd Floor','33rd Floor Lounge',1,45.00, '33R',NULL,NULL,NULL,NULL

INSERT LNG.UC_X_LoungeSchedule SELECT 1, 'Feather Lounge','Feather Lounge',100,150,0,0,0,0,0,0,0,1,null,null,null,null
INSERT LNG.UC_X_LoungeSchedule SELECT 2, 'Arrowhead Lounge','Arrowhead Lounge',150,200,0,0,0,0,0,0,0,1,null,null,null,null
INSERT LNG.UC_X_LoungeSchedule SELECT 3, 'Sachem Lounge','Sachem Lounge',200,250,0,0,0,0,0,0,0,1,null,null,null,null
INSERT LNG.UC_X_LoungeSchedule SELECT 4, '33rd floor Lounge','33rd floor Lounge',250,300,0,0,0,0,0,0,0,1,null,null,null,null

INSERT LNG.UC_X_ReasonAccount SELECT 1, '2605990','XMARKETING',1,NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonAccount SELECT 2, '2605987','XTRIBE',1,NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonAccount SELECT 3, '2605998','XHOTELOPS',1,NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonAccount SELECT 4, '2605998','XHOTELSALES',1,NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonAccount SELECT 5, '2605993','XENTERTAINMENT',1,NULL,NULL,NULL,NULL

INSERT LNG.UC_X_ReasonCode SELECT 'A','Marketing/Exec Decision',1, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'B','Tribal Guest',2, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'C','Hotel Operations',3, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'D','Hotel Sales',4, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'E','Entertainment',5, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'F','Anniversary',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'G','Birthday',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'H','Combined Play',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'I','Exceeds 30 days',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'J','Exceeds 6 trips',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'K','Household Member',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'L','Lounge Guests',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'M','Mgmnt Decision Made',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'N','MRKTG Potential',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'O','New Player',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'P','OFF-LINE',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'Q','Qualifies/Meets',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'R','Quick Loss',NULL, 1, NULL,NULL,NULL,NULL
INSERT LNG.UC_X_ReasonCode SELECT 'S','Tier Program Benefit',NULL, 1, NULL,NULL,NULL,NULL