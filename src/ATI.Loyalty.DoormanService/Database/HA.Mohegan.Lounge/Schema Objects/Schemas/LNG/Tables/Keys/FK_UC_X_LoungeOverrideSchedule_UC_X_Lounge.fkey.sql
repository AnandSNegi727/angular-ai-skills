ALTER TABLE [LNG].[UC_X_LoungeOverrideSchedule]
    ADD CONSTRAINT [FK_UC_X_LoungeOverrideSchedule_UC_X_Lounge] FOREIGN KEY ([LoungeID]) REFERENCES [LNG].[UC_X_Lounge] ([ID]) ON DELETE NO ACTION ON UPDATE NO ACTION;

