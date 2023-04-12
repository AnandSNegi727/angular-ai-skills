--------------------------------------------------------------------------------------------------
--                                                                            
--  File Name:   SetupDoormanServiceDBConfig.sql                                 
--                                                                            
--  Description: It sets up Doorman Service instance detail in dbo.UC_X_ConfigPropDetail table of LoyaltyDB.                           
---------------------------------------------------------------------------------------------------


DECLARE @DoormanConfigId bigint,
@PropertyId bigint;

SELECT @DoormanConfigId = ConfigID 
FROM dbo.UC_X_Config 
WHERE ConfigCode = 'DOORMAN_CONFIG';

SELECT @PropertyId = PropertyID 
FROM dbo.UC_X_Property 
WHERE CorpProp = '**PROPERTYCODE**';

IF @DoormanConfigId IS NOT NULL 
  AND @PropertyId IS NOT NULL
BEGIN
  IF EXISTS (SELECT 1 FROM dbo.UC_X_ConfigPropDetail WHERE ConfigID = @DoormanConfigId AND PropertyID = @PropertyId  AND ConfigValue1 = 'DoormanServiceURI')
  BEGIN
  
  UPDATE dbo.UC_X_ConfigPropDetail SET
    ConfigValue2 = '**Protocol**://**DomainSpecificHostName**:**PORT**/DoormanService',
    ActiveFlag = 1,
    UpdatedBy = 'Install',
    UpdatedDate = GETDATE()
  WHERE ConfigID = @DoormanConfigId 
    AND PropertyID = @PropertyId
    AND ConfigValue1 = 'DoormanServiceURI';
  
  END;
  ELSE
  BEGIN
  
  INSERT INTO dbo.UC_X_ConfigPropDetail 
  (
    ConfigID,
    PropertyID,
    ActiveFlag,
    ConfigValue1, 
    ConfigValue2, 
    CreatedBy, 
    CreatedDate
  )
  SELECT 
    @DoormanConfigId, 
    @PropertyId, 
    1, 
    'DoormanServiceURI', 
    '**Protocol**://**DomainSpecificHostName**:**PORT**/DoormanService', 
    'Install', 
    GETDATE();
  
  END;
END;