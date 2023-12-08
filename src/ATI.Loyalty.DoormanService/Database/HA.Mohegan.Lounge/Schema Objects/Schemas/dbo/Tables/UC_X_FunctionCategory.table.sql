CREATE TABLE [dbo].[UC_X_FunctionCategory] (
    [FunctionCategoryID]  BIGINT        NOT NULL,
    [Category]            VARCHAR (30)  NULL,
    [CategoryDescription] VARCHAR (255) NULL,
    [Status]              CHAR (1)      NULL,
    [Active]              BIT           NULL,
    [CreatedDate]         DATETIME      NULL,
    [CreatedBy]           VARCHAR (30)  NULL,
    [UpdatedDate]         DATETIME      NULL,
    [UpdatedBy]           VARCHAR (30)  NULL
);

