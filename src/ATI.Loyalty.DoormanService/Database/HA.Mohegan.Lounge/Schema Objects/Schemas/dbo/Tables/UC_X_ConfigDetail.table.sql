CREATE TABLE [dbo].[UC_X_ConfigDetail] (
    [ConfigDetailID] BIGINT        IDENTITY (1, 1) NOT NULL,
    [ConfigID]       BIGINT        NULL,
    [ActiveFlag]     BIT           NULL,
    [ConfigValue1]   VARCHAR (255) NULL,
    [ConfigValue2]   VARCHAR (255) NULL,
    [ConfigValue3]   VARCHAR (255) NULL,
    [ConfigValue4]   VARCHAR (255) NULL,
    [ConfigValue5]   VARCHAR (255) NULL,
    [ConfigValue6]   VARCHAR (255) NULL,
    [CreatedDate]    DATETIME      NULL,
    [CreatedBy]      VARCHAR (30)  NULL,
    [UpdatedDate]    DATETIME      NULL,
    [UpdatedBy]      VARCHAR (30)  NULL,
    [ConfigValue7]   VARCHAR (255) NULL,
    [ConfigValue8]   VARCHAR (255) NULL,
    [ConfigValue9]   VARCHAR (255) NULL,
    [ConfigValue10]  VARCHAR (255) NULL,
    [Visible]        BIT           NULL,
    [Editable]       BIT           NULL
);

