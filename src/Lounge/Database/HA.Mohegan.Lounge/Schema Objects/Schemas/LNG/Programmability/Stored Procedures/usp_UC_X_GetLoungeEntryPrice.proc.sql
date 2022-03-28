


CREATE PROCEDURE [LNG].[usp_UC_X_GetLoungeEntryPrice] 
	@LoungeID	BIGINT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	
	DECLARE @Price	MONEY
	DECLARE @now	DATETIME
	
	SET @now = GETDATE()
	
	-- check if an override price is active
	SELECT TOP 1 
		@Price = Price
	FROM LNG.UC_X_LoungeOverrideSchedule (NOLOCK)
	WHERE
		LoungeID = @LoungeID AND
		StartTime <= @now AND
		EndTime >= @now AND
		Active = 1
		
	IF (@Price IS NOT NULL)
		SELECT @Price
	ELSE		
	BEGIN 
	
		DECLARE @DayName VARCHAR(20)
		DECLARE @Query VARCHAR(MAX)
		
		-- get today's day name, according to server time
		SET @DayName = DATENAME(dw, @now)
		
		SET @Query = 
		'
			DECLARE @PeakPrice MONEY
			DECLARE @OffPeakPrice MONEY
			DECLARE @PeakTime	BIT
			
			SELECT TOP 1 
				@PeakTime = ' + @DayName + ' ,
				@PeakPrice = PeakPrice,
				@OffPeakPrice = OffPeakPrice
			FROM LNG.UC_X_LoungeSchedule (NOLOCK)				
			WHERE
				LoungeID = ' + CONVERT(VARCHAR, @LoungeID) + ' AND
				Active = 1
				
			IF ISNULL(@PeakTime,0) = 0
				SELECT @OffPeakPrice
			ELSE
				SELECT @PeakPrice '
				
		EXEC(@Query)
	END
END