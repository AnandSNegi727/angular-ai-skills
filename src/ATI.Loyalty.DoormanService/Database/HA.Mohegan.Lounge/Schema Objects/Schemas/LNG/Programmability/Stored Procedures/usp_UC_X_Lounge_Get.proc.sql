
CREATE PROCEDURE [LNG].[usp_UC_X_Lounge_Get]
	@LoungeID bigint = null
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT
		ID,
		[Name],
		[Description],
		[NonGamingCompPrice],
		[RevenueCenter]
	FROM LNG.UC_X_Lounge (NOLOCK)
	WHERE
		ID = ISNULL(@LoungeID, ID)
END