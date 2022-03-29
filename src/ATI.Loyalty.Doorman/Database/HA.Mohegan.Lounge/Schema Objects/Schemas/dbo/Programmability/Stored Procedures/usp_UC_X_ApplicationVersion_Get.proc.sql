
CREATE PROCEDURE dbo.usp_UC_X_ApplicationVersion_Get
	@Application NVARCHAR(50) = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT 
		ID, 
		[Application], 
		[Version]
	FROM UC_X_ApplicationVersion (NOLOCK)
	WHERE [Application] = ISNULL(@Application, [Application])
END