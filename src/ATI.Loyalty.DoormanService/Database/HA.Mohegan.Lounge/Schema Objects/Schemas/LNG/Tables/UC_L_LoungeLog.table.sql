CREATE TABLE [LNG].[UC_L_LoungeLog] (
    [ID]       BIGINT        IDENTITY (1, 1) NOT NULL,
    [Date]     DATETIME      NOT NULL,
    [LogLevel] INT           NOT NULL,
    [PlayerID] BIGINT        NULL,
    [LoungeID] BIGINT        NULL,
    [Message]  VARCHAR (MAX) NOT NULL
);

