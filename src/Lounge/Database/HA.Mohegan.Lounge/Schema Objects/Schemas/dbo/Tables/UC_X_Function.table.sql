CREATE TABLE [dbo].[UC_X_Function] (
    [FunctionID]          BIGINT        NOT NULL,
    [FunctionCategoryID]  BIGINT        NULL,
    [FunctionName]        VARCHAR (30)  NULL,
    [FunctionDescription] VARCHAR (255) NULL,
    [ActiveFlag]          BIT           NULL,
    [Status]              CHAR (1)      NULL,
    [SortOrder]           SMALLINT      NULL,
    [CreatedBy]           VARCHAR (30)  NULL,
    [CreatedDate]         DATETIME      NULL,
    [UpdatedDate]         DATETIME      NULL,
    [UpdatedBy]           VARCHAR (30)  NULL,
    [PasswordFlag]        BIT           NULL,
    [CommentFlag]         BIT           NULL,
    [Global]              BIT           NULL
);

