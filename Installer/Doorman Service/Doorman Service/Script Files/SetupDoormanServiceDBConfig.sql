--------------------------------------------------------------------------------------------------
--                                                                            
--  File Name:   SetupDoormanServiceDBConfig.sql                                 
--                                                                            
--  Description: It sets up Doorman Service instance detail in dbo.HO_X_Config table of IntegrationDB.                           
---------------------------------------------------------------------------------------------------


Declare @DoormanConfigId bigint;
Select @DoormanConfigId = ConfigID from dbo.UC_X_Config where ConfigCode = 'LOUNGE_CONFIG';

IF @DoormanConfigId IS NOT NULL 
  AND EXISTS (SELECT 1 FROM dbo.UC_X_ConfigPropDetail where ConfigID = @DoormanConfigId AND ConfigValue1 = 'LoungeServiceURI')
BEGIN

UPDATE dbo.UC_X_ConfigPropDetail SET
ConfigValue2 = '**Protocol**://**DomainSpecificHostName**:**PORT**/LoungeService'
where ConfigID = @DoormanConfigId AND ConfigValue1 = 'LoungeServiceURI';

END;