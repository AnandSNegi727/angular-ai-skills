CREATE TABLE [dbo].[UC_X_GroupFunctionXref] (
    [GroupFunctionXrefID] BIGINT       IDENTITY (1, 1) NOT NULL,
    [FunctionID]          BIGINT       NULL,
    [Active]              BIT          NULL,
    [Status]              CHAR (1)     NULL,
    [CreatedBy]           VARCHAR (30) NULL,
    [CreatedDate]         DATETIME     NULL,
    [UpdatedBy]           VARCHAR (30) NULL,
    [UpdatedDate]         DATETIME     NULL,
    [ADGroupID]           BIGINT       NULL
);

