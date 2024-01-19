CREATE TABLE [LNG].[UC_X_ReasonAccountHist] (
    [ID]            BIGINT        NOT NULL,
    [AccountNumber] NVARCHAR (50) NOT NULL,
    [AccountName]   NVARCHAR (50) NOT NULL,
    [Active]        BIT           NOT NULL,
    [CreatedBy]     NCHAR (10)    NULL,
    [CreatedDate]   DATETIME      NULL,
    [UpdatedBy]     NCHAR (10)    NULL,
    [UpdatedDate]   DATE          NULL
);

