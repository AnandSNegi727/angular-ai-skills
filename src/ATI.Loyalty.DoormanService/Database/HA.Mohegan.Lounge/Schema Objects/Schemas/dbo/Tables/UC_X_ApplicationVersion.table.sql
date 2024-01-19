CREATE TABLE [dbo].[UC_X_ApplicationVersion] (
    [ID]          BIGINT         NOT NULL,
    [Application] NVARCHAR (50)  NOT NULL,
    [Version]     NVARCHAR (150) NOT NULL,
    [CreatedBy]   NCHAR (10)     NULL,
    [CreatedDate] DATETIME       NULL,
    [UpdatedBy]   NCHAR (10)     NULL,
    [UpdatedDate] DATETIME       NULL
);

