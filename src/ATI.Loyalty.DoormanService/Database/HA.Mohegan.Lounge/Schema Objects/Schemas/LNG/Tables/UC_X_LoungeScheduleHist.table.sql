CREATE TABLE [LNG].[UC_X_LoungeScheduleHist] (
    [ID]           BIGINT          IDENTITY (1, 1) NOT NULL,
    [LoungeID]     BIGINT          NOT NULL,
    [Name]         NVARCHAR (50)   NOT NULL,
    [Description]  NVARCHAR (50)   NOT NULL,
    [OffPeakPrice] DECIMAL (18, 2) NOT NULL,
    [PeakPrice]    DECIMAL (18, 2) NOT NULL,
    [Monday]       BIT             NOT NULL,
    [Tuesday]      BIT             NOT NULL,
    [Wednesday]    BIT             NOT NULL,
    [Thursday]     BIT             NOT NULL,
    [Friday]       BIT             NOT NULL,
    [Saturday]     BIT             NOT NULL,
    [Sunday]       BIT             NOT NULL,
    [Active]       BIT             NOT NULL,
    [CreatedBy]    NCHAR (10)      NULL,
    [CreatedDate]  DATETIME        NULL,
    [UpdatedBy]    NCHAR (10)      NULL,
    [UpdatedDate]  DATETIME        NULL
);

