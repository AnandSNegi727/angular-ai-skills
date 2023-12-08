CREATE TABLE [dbo].[UC_X_Tier] (
    [TierID]         BIGINT          IDENTITY (1, 1) NOT NULL,
    [TierName]       VARCHAR (50)    NULL,
    [TierThreshold]  DECIMAL (18, 8) NULL,
    [AutoPromote]    BIT             NULL,
    [AutoDemote]     BIT             NULL,
    [InvitationOnly] BIT             NULL,
    [Visible]        BIT             NULL,
    [Active]         BIT             NULL,
    [SortOrder]      INT             NULL,
    [CreatedDate]    DATETIME        NULL,
    [CreatedBy]      VARCHAR (30)    NULL,
    [UpdatedDate]    DATETIME        NULL,
    [UpdatedBy]      VARCHAR (30)    NULL,
    [ATITierID]      VARCHAR (25)    NULL,
    [BallyTierID]    VARCHAR (25)    NULL,
    [BallyTierID2]   VARCHAR (25)    NULL
);

