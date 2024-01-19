ALTER TABLE [dbo].[UC_X_GroupFunctionXref]
    ADD CONSTRAINT [R_216_GroupFunctionXref] FOREIGN KEY ([FunctionID]) REFERENCES [dbo].[UC_X_Function] ([FunctionID]) ON DELETE NO ACTION ON UPDATE NO ACTION;

