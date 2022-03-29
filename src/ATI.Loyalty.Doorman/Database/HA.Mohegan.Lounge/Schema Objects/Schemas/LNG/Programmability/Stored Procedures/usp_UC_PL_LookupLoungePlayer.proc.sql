--select * from lng.uc_pl_loungeredemption

--lng.usp_UC_PL_LookupLoungePlayer 'IX0000001'
--lng.usp_UC_PL_LookupLoungePlayer 'IX0000002'
--lng.usp_UC_PL_LookupLoungePlayer 'IX0000003'
--lng.usp_UC_PL_LookupLoungePlayer 'IX0000004'

CREATE PROCEDURE [LNG].[usp_UC_PL_LookupLoungePlayer]
	@UniversalID	VARCHAR(30)
AS
BEGIN
	SET NOCOUNT ON;
	
	DECLARE @playerId BIGINT
	DECLARE @FirstName VARCHAR(50)
	DECLARE @LastName VARCHAR(50)
	DECLARE @playerTier BIGINT
	DECLARE @playerTierName VARCHAR(50)
	DECLARE @freeEntry BIT
	DECLARE @entriesPerDay INT
	DECLARE @redeemedEntries INT
	DECLARE @loungeStartDayHour INT
	DECLARE @choiceCreditBalance BIGINT
	DECLARE @now DATETIME
	
	SET @loungeStartDayHour = 0 -- default to midnight
	SET @now = GETDATE()

	-- Get player by universal ID and gather tier id
	SELECT
		@playerId = p.PlayerID,
		@FirstName = p.FirstName,
		@LastName = p.LastName,
		@playerTier = t.TierID,
		@playerTierName = t.TierName
	FROM dbo.UC_PL_Player p (NOLOCK)
	JOIN dbo.UC_PL_Tier pt (NOLOCK) ON (p.playerID = pt.PlayerID)
	JOIN dbo.UC_X_Tier t (NOLOCK) ON (pt.TierID = t.TierID)
	WHERE
		p.UniversalPlayerID = @UniversalID
	
	SELECT TOP 1
		@loungeStartDayHour = CONVERT(INT, ISNULL(ConfigValue1,'0'))
	FROM dbo.UC_X_Config (NOLOCK)
	WHERE 
		ConfigCode = 'LoungeDayStart'
		
	-- see if player's tier allows free entry for the player
	-- if so, also return number of entries available per day, and the number used today.
	
	SELECT
		@freeEntry = FreeEntry,
		@entriesPerDay = EntriesPerDay
	FROM LNG.UC_PL_LoungeTier (NOLOCK)
	WHERE
		TierID = @playerTier;
	
	-- free entry players are allowed a number of guests to admit free per day
	-- look back to see how many have been redeemed
	IF (@freeEntry = 1)
	BEGIN
		DECLARE @loungeDateStart DATETIME
		DECLARE @today DATETIME
		
		SET @today = CONVERT(DATE, @now) -- time at midnight
		SET @loungeDateStart = DATEADD(HOUR, @loungeStartDayHour, @today)
		WHILE (@loungeDateStart > @now)
		BEGIN
			SET @loungeDateStart = DATEADD(DAY, -1, @loungeDateStart)
		END
		
		SELECT 
			@redeemedEntries = SUM(EntryCount)
		FROM LNG.UC_PL_LoungeRedemption (NOLOCK)
		WHERE
			Date > @loungeDateStart AND
			PlayerID = @playerId AND
			RedemptionType = 3  -- guest free entry
	END		
	
	-- lookup player's choice credit balance
	-- TODO:  find balance in UC_PL_BucketBalance table
	SET @choiceCreditBalance = 1000
	
	SELECT
		PlayerID = @playerId, 
		FirstName = @FirstName,
		LastName = @LastName,
		PlayerTierName = @playerTierName,
		PlayerTierID = @playerTier,
		FreeEntry = @freeEntry,
		EntriesPerDay = @entriesPerDay,
		EntriesRedeemed = ISNULL(@redeemedEntries,0),
		ChoiceCreditBalance = @choiceCreditBalance
		
END