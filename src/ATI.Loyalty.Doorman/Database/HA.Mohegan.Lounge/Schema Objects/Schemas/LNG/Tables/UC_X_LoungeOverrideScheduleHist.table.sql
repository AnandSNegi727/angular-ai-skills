CREATE TABLE [LNG].[UC_X_LoungeOverrideScheduleHist] (
    [ID]          BIGINT          IDENTITY (1, 1) NOT NULL,
    [Name]        NVARCHAR (50)   NOT NULL,
    [Description] NVARCHAR (50)   NOT NULL,
    [LoungeID]    BIGINT          NOT NULL,
    [Price]       DECIMAL (18, 2) NOT NULL,
    [StartTime]   DATETIME        NOT NULL,
    [EndTime]     DATETIME        NOT NULL,
    [Active]      BIT             NOT NULL,
    [CreatedBy]   NCHAR (10)      NULL,
    [CreatedDate] DATETIME        NULL,
    [UpdatedBy]   NCHAR (10)      NULL,
    [UpdatedDate] DATETIME        NULL
);

