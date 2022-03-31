



CREATE PROCEDURE [LNG].[usp_UC_PL_LoungeRedemption_Insert]
	@playerId		BIGINT,
	@userId			NVARCHAR(50),
	@loungeId		BIGINT,
	@redemptionType	INT,
	@entryAmount	DECIMAL(18, 2),
	@entryCount		INT,
	@reasonCodeId	BIGINT = NULL,
	@comporID		VARCHAR(50) = NULL,
	@refID			BIGINT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	INSERT UC_PL_LoungeRedemption (PlayerID, UserID, LoungeID, RedemptionType, EntryAmount, EntryCount, Date, ReasonCodeId, ComporID, RefID)
	VALUES (@playerId, @userId, @loungeId, @redemptionType, @entryAmount, @entryCount, GETDATE(), @reasonCodeId, @comporID, @refID)
	
	DECLARE @id BIGINT
	
	SET @id = @@IDENTITY
	
	SELECT @id
END