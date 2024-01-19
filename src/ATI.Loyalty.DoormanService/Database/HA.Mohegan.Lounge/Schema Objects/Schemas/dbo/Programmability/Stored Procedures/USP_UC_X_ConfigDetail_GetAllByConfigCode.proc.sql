CREATE PROC [dbo].[USP_UC_X_ConfigDetail_GetAllByConfigCode](      
 @ConfigId  BIGINT = NULL,      
 @ConfigCode  VARCHAR(30) = NULL,      
 @ConfigDetailId BIGINT = NULL      
)       
AS      
BEGIN      
 SELECT a.ConfigDetailId,      
   b.ConfigId,       
   b.ConfigCode,       
   b.ConfigDescription,       
   b.ConfigValue1,       
   b.ConfigValue2,       
   a.ConfigValue1 ConfigDetailValue1,      
   a.ConfigValue2 ConfigDetailValue2,      
   a.ConfigValue3 ConfigDetailValue3,      
   a.ConfigValue4 ConfigDetailValue4,      
   a.ConfigValue5 ConfigDetailValue5,      
   a.ConfigValue6 ConfigDetailValue6,      
   a.CreatedBy,      
   a.CreatedDate,      
   a.UpdatedBy,      
   a.UpdatedDate,    
   a.ActiveFlag,
	Visible = ISNULL(a.Visible, 0),
	Editable = ISNULL(a.Editable, 0)
 FROM UC_X_ConfigDetail a WITH (NOLOCK)      
  JOIN UC_X_Config b WITH (NOLOCK)      
   ON a.ConfigId = b.ConfigId      
 WHERE b.ConfigId   = ISNULL(@ConfigId, b.ConfigId)     
     AND b.ConfigCode  = ISNULL(@ConfigCode, b.ConfigCode)         
    AND a.ConfigDetailId = ISNULL(@ConfigDetailId, a.ConfigDetailId)   
    AND  a.Visible = 1  
    AND  b.Visible = 1    
 ORDER BY ConfigId      
END     
    
BEGIN     
 SELECT MAX(ConfigDetailId) As MAXConfigDetailId  from  UC_X_ConfigDetail with (NOLOCK)    
END