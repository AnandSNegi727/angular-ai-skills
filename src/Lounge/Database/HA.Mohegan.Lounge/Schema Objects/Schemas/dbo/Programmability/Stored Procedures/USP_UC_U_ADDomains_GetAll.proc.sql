CREATE PROC [dbo].[USP_UC_U_ADDomains_GetAll]
 
AS
Begin
select 
	dt.ConfigValue1 ADDomainName, 
	dt.ConfigDetailID ADDomainID 
	from dbo.UC_X_ConfigDetail dt 
	inner join dbo.UC_X_Config co  
	ON dt.ConfigID=co.ConfigID 
	where co.ConfigCode='ADDOMAIN'
End