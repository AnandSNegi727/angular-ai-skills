CREATE TABLE [LNG].[UC_X_ReasonCodeHist] (
    [ID]          BIGINT        IDENTITY (1, 1) NOT NULL,
    [Code]        NCHAR (10)    NOT NULL,
    [Description] NVARCHAR (50) NOT NULL,
    [AccountID]   BIGINT        NULL,
    [Active]      BIT           NOT NULL,
    [CreatedBy]   NCHAR (10)    NULL,
    [CreatedDate] DATETIME      NULL,
    [UpdatedBy]   NCHAR (10)    NULL,
    [UpdatedDate] DATETIME      NULL
);

