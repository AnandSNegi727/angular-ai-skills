CREATE TABLE [dbo].[UC_PL_Player] (
    [PlayerID]          BIGINT        IDENTITY (1, 1) NOT NULL,
    [UniversalPlayerID] CHAR (12)     NULL,
    [FirstName]         VARCHAR (50)  NOT NULL,
    [MiddleName]        VARCHAR (50)  NULL,
    [LastName]          VARCHAR (50)  NOT NULL,
    [Suffix]            VARCHAR (50)  NULL,
    [PreferredName]     VARCHAR (50)  NULL,
    [FullName]          VARCHAR (100) NULL,
    [BirthDate]         DATETIME      NULL,
    [PlayerVIP]         BIT           NULL,
    [Hosted]            BIT           NULL,
    [HexValue]          VARCHAR (32)  NULL,
    [TitleID]           BIGINT        NULL,
    [CreatedBy]         VARCHAR (30)  NULL,
    [CreatedDate]       DATETIME      NOT NULL,
    [UpdatedBy]         VARCHAR (30)  NULL,
    [UpdatedDate]       DATETIME      NOT NULL
);

