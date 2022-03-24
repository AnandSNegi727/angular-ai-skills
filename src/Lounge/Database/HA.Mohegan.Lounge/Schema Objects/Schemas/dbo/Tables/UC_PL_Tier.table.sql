CREATE TABLE [dbo].[UC_PL_Tier] (
    [PlayerTierID]   BIGINT       IDENTITY (1, 1) NOT NULL,
    [PlayerID]       BIGINT       NOT NULL,
    [TierID]         BIGINT       NOT NULL,
    [EarnedDate]     DATETIME     NULL,
    [ExpirationDate] DATETIME     NULL,
    [CreatedBy]      VARCHAR (30) NULL,
    [CreatedDate]    DATETIME     NULL,
    [UpdatedBy]      VARCHAR (30) NULL,
    [UpdatedDate]    DATETIME     NULL
);

