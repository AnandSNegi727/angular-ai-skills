CREATE TABLE [LNG].[UC_PL_LoungeTier] (
    [ID]            BIGINT     IDENTITY (1, 1) NOT NULL,
    [TierID]        BIGINT     NOT NULL,
    [FreeEntry]     BIT        NOT NULL,
    [EntriesPerDay] INT        NOT NULL,
    [CreatedBy]     NCHAR (10) NULL,
    [CreatedDate]   DATETIME   NULL,
    [UpdatedBy]     NCHAR (10) NULL,
    [UpdatedDate]   DATETIME   NULL
);

