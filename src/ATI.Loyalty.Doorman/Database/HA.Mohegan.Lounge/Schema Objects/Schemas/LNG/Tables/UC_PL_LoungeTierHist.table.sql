CREATE TABLE [LNG].[UC_PL_LoungeTierHist] (
    [ID]            BIGINT          IDENTITY (1, 1) NOT NULL,
    [TierID]        BIGINT          NOT NULL,
    [LoungePrice]   DECIMAL (18, 2) NULL,
    [EntriesPerDay] INT             NOT NULL,
    [CreatedBy]     NCHAR (10)      NULL,
    [CreatedDate]   DATETIME        NULL,
    [UpdatedBy]     NCHAR (10)      NULL,
    [UpdatedDate]   DATETIME        NULL
);

