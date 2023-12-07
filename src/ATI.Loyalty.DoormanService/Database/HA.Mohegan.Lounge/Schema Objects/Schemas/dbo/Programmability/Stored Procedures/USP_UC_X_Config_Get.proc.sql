---------------------------------------------------------------------------  
-- Select a single record from UC_X_Config  
----------------------------------------------------------------------------  
CREATE PROC [dbo].[USP_UC_X_Config_Get]  
 (  @ConfigID bigint=NULL,  
 @ConfigCode varchar(50) = NULL,  
 @ConfigDescription varchar(255) = NULL,  
 @ConfigValue1 varchar(255) = NULL,  
 @ConfigValue2 varchar(255) = NULL,  
 @GroupFlag bit = NULL,  
 @GroupDictionary varchar(255) = NULL,  
 @UpdatedDate datetime = NULL,  
 @UpdatedBy varchar(30) = NULL )   
AS  
  
SELECT [ConfigID],  
 [ConfigCode],  
 [ConfigDescription],  
 [ConfigValue1],  
 [ConfigValue2],  
 [GroupFlag],  
 [GroupDictionary],  
 [UpdatedDate],  
 [UpdatedBy]  
FROM UC_X_Config (NOLOCK)   
WHERE  [ConfigID] = ISNULL(@ConfigID,[ConfigID])  
 AND  [ConfigCode] = ISNULL(@ConfigCode,[ConfigCode])  

  
----------------------------------------------------------------------------------------------------------------------------