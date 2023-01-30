--------------------------------------------------------------------------------------------------
--                                                                            
--  File Name:   SetupDoormanServiceDBConfig.sql                                 
--                                                                            
--  Description: It sets up Doorman Service instance detail in dbo.UC_X_ConfigPropDetail table of LoyaltyDB.                           
---------------------------------------------------------------------------------------------------


Declare @DoormanConfigId bigint;
Select @DoormanConfigId = ConfigID from dbo.UC_X_Config where ConfigCode = 'DOORMAN_CONFIG';

IF @DoormanConfigId IS NOT NULL 
  AND EXISTS (SELECT 1 FROM dbo.UC_X_ConfigPropDetail where ConfigID = @DoormanConfigId AND ConfigValue1 = 'DoormanServiceURI')
BEGIN

UPDATE dbo.UC_X_ConfigPropDetail SET
ConfigValue2 = '**Protocol**://**DomainSpecificHostName**:**PORT**/DoormanService'
where ConfigID = @DoormanConfigId AND ConfigValue1 = 'DoormanServiceURI';

END;