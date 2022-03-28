CREATE TABLE [dbo].[UC_X_LoungeRedemptionType] (
    [ID]          INT           NOT NULL,
    [Type]        NVARCHAR (50) NOT NULL,
    [Description] NVARCHAR (50) NOT NULL,
    [CreatedBy]   NCHAR (10)    NULL,
    [CreatedDate] DATETIME      NULL,
    [UpdatedBy]   NCHAR (10)    NULL,
    [UpdatedDate] DATETIME      NULL
);

