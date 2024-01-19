

CREATE PROCEDURE [LNG].[usp_UC_X_Lounge_Insert]
	@Name nvarchar(50),
	@Description nvarchar(50),
	@Active bit,
	@NonGamingCompPrice decimal(18,2),
	@RevenueCenter VARCHAR(50),
	@CreatedBy varchar(10)
AS
BEGIN
	DECLARE @id BIGINT

	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	INSERT LNG.UC_X_Lounge (Name, Description, Active, NonGamingCompPrice, RevenueCenter, CreatedBy, CreatedDate)
	VALUES (@Name, @Description, @Active, @NonGamingCompPrice, @RevenueCenter, @CreatedBy, GETDATE())
	
	SET @id = @@IDENTITY
	
	RETURN @id
	
END