ALTER TABLE [dbo].[UC_X_Function]
    ADD CONSTRAINT [R_215_Function] FOREIGN KEY ([FunctionCategoryID]) REFERENCES [dbo].[UC_X_FunctionCategory] ([FunctionCategoryID]) ON DELETE NO ACTION ON UPDATE NO ACTION;

