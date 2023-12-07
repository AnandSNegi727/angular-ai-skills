

CREATE PROCEDURE [LNG].[usp_UC_X_Lounge_Update]
	@LoungeID bigint,
	@Name nvarchar(50) = null,
	@Description nvarchar(50) = null,
	@Active bit = null,
	@NonGamingCompPrice DECIMAL(18,2) = null,
	@RevenueCenter VARCHAR(50) = null,
	@UpdatedBy varchar(10)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	UPDATE LNG.UC_X_Lounge SET
		Name = ISNULL(@Name, Name),
		Description = ISNULL(@Description, Description),
		Active = ISNULL(@Active, Active),
		NonGamingCompPrice = ISNULL(@NonGamingCompPrice, NonGamingCompPrice),
		RevenueCenter = ISNULL(@RevenueCenter, RevenueCenter),
		UpdatedBy = @UpdatedBy,
		UpdatedDate = GETDATE()
	WHERE
		ID = @LoungeID
END