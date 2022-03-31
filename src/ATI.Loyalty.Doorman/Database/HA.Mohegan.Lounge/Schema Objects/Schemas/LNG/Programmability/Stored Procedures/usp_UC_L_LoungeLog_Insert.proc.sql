
CREATE PROCEDURE LNG.usp_UC_L_LoungeLog_Insert
	@LogLevel	INT,
	@Message	VARCHAR(MAX),
	@PlayerID	BIGINT = NULL,
	@LoungeID	BIGINT = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	INSERT LNG.UC_L_LoungeLog (Date, LogLevel, PlayerID, LoungeID, Message)
	VALUES(GETDATE(), @LogLevel, @PlayerID, @LoungeID, @Message)
END