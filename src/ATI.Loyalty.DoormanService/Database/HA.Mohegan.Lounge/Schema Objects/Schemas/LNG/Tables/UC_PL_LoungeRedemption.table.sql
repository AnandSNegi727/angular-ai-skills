CREATE TABLE [LNG].[UC_PL_LoungeRedemption] (
    [ID]             BIGINT          IDENTITY (1, 1) NOT NULL,
    [PlayerID]       BIGINT          NULL,
    [UserID]         NVARCHAR (50)   NOT NULL,
    [LoungeID]       BIGINT          NOT NULL,
    [RedemptionType] INT             NULL,
    [EntryAmount]    DECIMAL (18, 2) NOT NULL,
    [EntryCount]     INT             NOT NULL,
    [Date]           DATETIME        NOT NULL,
    [ReasonCodeID]   BIGINT          NULL,
    [ComporID]       NVARCHAR (50)   NULL,
    [RefID]          BIGINT          NULL
);

