CREATE TABLE [LNG].[UC_X_Lounge] (
    [ID]                 BIGINT          NOT NULL,
    [Name]               NVARCHAR (50)   NOT NULL,
    [Description]        NVARCHAR (50)   NOT NULL,
    [Active]             BIT             NOT NULL,
    [NonGamingCompPrice] DECIMAL (18, 2) NULL,
    [RevenueCenter]      NVARCHAR (50)   NULL,
    [CreatedBy]          NCHAR (10)      NULL,
    [CreatedDate]        DATETIME        NULL,
    [UpdatedBy]          NCHAR (10)      NULL,
    [UpdatedDate]        DATETIME        NULL
);

