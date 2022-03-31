CREATE   PROCEDURE [dbo].[USP_UC_X_FunctionGroups_lst](@UserGroupList VARCHAR(max))      
AS      
BEGIN     
      
 DECLARE @UserGroup TABLE(ADGroupID INT)      
      
  INSERT INTO @UserGroup      
  SELECT ADGroupID      
  FROM dbo.UC_U_ADGroup    
   WHERE ADGroupID IN (SELECT * FROM ufnSplit_ADGroup(@UserGroupList))      
   -- AND  ActiveFlag = 1      
       
  SELECT UPPER(ISNULL(c.FunctionName,'')) as FunctionName    
   , a.ADGroupID    
   , b.FunctionId      
   FROM @UserGroup a      
   JOIN dbo.UC_X_GroupFunctionXref b      
    On a.ADGroupID = b.ADGroupId      
   JOIN dbo.UC_X_Function c      
    On c.FunctionId = b.FunctionId      
   WHERE b.Active = 1     
    AND c.ActiveFlag = 1     
     
  RETURN 0      
/*      
Sample call      
EXEC [MAS].[ML_X_FunctionGroups_lst] 'Idsindevelopers'XC_bellagio_Fdesk,XC_bellagio_reception,xc_belagio_spa'      
*/      
END