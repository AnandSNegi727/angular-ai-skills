CREATE TABLE [LNG].[UC_PL_LoungeRedemptionOverride] (
    [ID]             BIGINT          IDENTITY (1, 1) NOT NULL,
    [RedemptionID]   BIGINT          NOT NULL,
    [OverrideUserID] NVARCHAR (50)   NULL,
    [OverrideAmount] DECIMAL (18, 2) NULL,
    [ReasonCodeID]   BIGINT          NOT NULL
);

