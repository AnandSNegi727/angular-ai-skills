namespace ATI.Loyalty.Rewards.DAL
{

    public class DBCommands
    {
        public static readonly string USP_UC_RE_SEL_RULES = "RewardRule.usp_UC_RE_SEL_Rules";
        public static readonly string USP_UC_RE_SEL_RULEDETAILS = "RewardRule.usp_UC_RE_SEL_RuleDetails";
        public static readonly string USP_UC_RE_UPD_RULESORTORDER = "RewardRule.usp_UC_RE_UPD_RuleSortOrder";
        public static readonly string USP_UC_RE_UPD_RULE = "RewardRule.usp_UC_RE_UPD_Rule";
        public static readonly string USP_UC_RE_SEL_VARIABLE = "RewardRule.usp_UC_RE_SEL_Variable";
        public static readonly string USP_UC_RE_INS_RULE = "RewardRule.usp_UC_RE_INS_Rule";
        public static readonly string USP_UC_RE_DEL_RULE = "RewardRule.usp_UC_RE_DEL_Rule";
        public static readonly string USP_UC_RE_SEL_DERIVEDVARIABLECATEGORY = "RewardRule.usp_UC_RE_SEL_DerivedVariableCategory";
        public static readonly string USP_UC_RE_SEL_VARIABLESFORVALIDATION = "RewardRule.usp_UC_RE_SEL_VariablesForValidation";
        public static readonly string usp_UC_AV_AchieverEventClearPeriodConfig = "flx.usp_UC_AV_AchieverEventClearPeriodConfig";


        public static readonly string usp_UC_AV_InvitedPatronsRun_Get = "flx.usp_UC_AV_InvitedPatronsRun_Get";
        public static readonly string usp_UC_AV_InvitedPatronsRun_Insert = "flx.usp_UC_AV_InvitedPatronsRun_Insert";

        public static readonly string usp_UC_AV_FindPlayerID = "RewardRule.usp_UC_AV_FindPlayerID";

        public static readonly string usp_UC_PL_RedeemChoiceCredits_WebApp = "dbo.usp_UC_PL_RedeemChoiceCredits_WebApp";

        public static readonly string USP_UC_X_Config_Get = "dbo.USP_UC_X_Config_Get";

        public static readonly string usp_UC_L_ApplicationLog_Insert = "dbo.usp_UC_L_ApplicationLog_Insert";
        
        public static readonly string usp_UC_PL_InvitedPatronsRun_Insert = "lng.usp_UC_PL_InvitedPatronsRun_Insert";
        public static readonly string usp_UC_PL_InvitedPatronsUnsaved_Insert = "lng.usp_UC_PL_InvitedPatronsUnsaved_Insert";
        public static readonly string usp_UC_PL_InvitedPatrons_Insert = "lng.usp_UC_PL_InvitedPatrons_Insert";
        public static readonly string usp_UC_PL_InvitedPatrons_CommitRun = "lng.usp_UC_PL_InvitedPatrons_CommitRun";
        public static readonly string usp_UC_PL_InvitedPatrons_ClearList = "lng.usp_UC_PL_InvitedPatrons_ClearList";
        public static readonly string usp_UC_PL_InvitedPatrons_ListPatronForPlayer = "lng.usp_UC_PL_InvitedPatrons_ListPatronForPlayer";
        public static readonly string usp_UC_PL_InvitedPatrons_ListPatronsForDoorman = "lng.usp_UC_PL_InvitedPatrons_ListPatronsForLounge";
        public static readonly string usp_UC_PL_InvitedPatrons_ListPatronsForDoormanCount = "lng.usp_UC_PL_InvitedPatrons_ListPatronsForLoungeCount";

        public static readonly string usp_UC_X_DoormanAccess_Get = "lng.usp_UC_X_Lounge_Get";
        public static readonly string usp_UC_X_DoormanAccess_Update = "lng.usp_UC_X_Lounge_Update";
        public static readonly string usp_GroupOtherBenefits_mrg = "Groups.usp_GroupOtherBenefits_mrg";

        public static readonly string usp_UC_X_ExchangeExpirePeriodType_Get = "exc.usp_UC_X_ExchangeExpirePeriodType_Get";
        public static readonly string usp_UC_X_ExchangeSlotPlayConfig_Delete = "exc.usp_UC_X_ExchangeSlotPlayConfig_Delete";
        public static readonly string usp_UC_X_ExchangeSlotPlayConfig_Get = "exc.usp_UC_X_ExchangeSlotPlayConfig_Get";
        public static readonly string usp_UC_X_ExchangeSlotPlayConfig_Insert = "exc.usp_UC_X_ExchangeSlotPlayConfig_Insert";
        public static readonly string usp_UC_X_ExchangeSlotPlayConfig_Update = "exc.usp_UC_X_ExchangeSlotPlayConfig_Update";

        public static readonly string usp_UC_X_ExchangeFreeTableBetConfig_Delete = "exc.usp_UC_X_ExchangeFreeTableBetConfig_Delete";
        public static readonly string usp_UC_X_ExchangeFreeTableBetConfig_Get = "exc.usp_UC_X_ExchangeFreeTableBetConfig_Get";
        public static readonly string usp_UC_X_ExchangeFreeTableBetConfig_Insert = "exc.usp_UC_X_ExchangeFreeTableBetConfig_Insert";
        public static readonly string usp_UC_X_ExchangeFreeTableBetConfig_Update = "exc.usp_UC_X_ExchangeFreeTableBetConfig_Update";

        public static readonly string usp_UC_X_ExchangeCompConfig_Delete = "exc.usp_UC_X_ExchangeCompConfig_Delete";
        public static readonly string usp_UC_X_ExchangeCompConfig_Get = "exc.usp_UC_X_ExchangeCompConfig_Get";
        public static readonly string usp_UC_X_ExchangeCompConfig_Insert = "exc.usp_UC_X_ExchangeCompConfig_Insert";
        public static readonly string usp_UC_X_ExchangeCompConfig_Update = "exc.usp_UC_X_ExchangeCompConfig_Update";

        public static readonly string usp_UC_X_ExchangeMatchPlayConfig_Delete = "exc.usp_UC_X_ExchangeMatchPlayConfig_Delete";
        public static readonly string usp_UC_X_ExchangeMatchPlayConfig_Get = "exc.usp_UC_X_ExchangeMatchPlayConfig_Get";
        public static readonly string usp_UC_X_ExchangeMatchPlayConfig_Insert = "exc.usp_UC_X_ExchangeMatchPlayConfig_Insert";
        public static readonly string usp_UC_X_ExchangeMatchPlayConfig_Update = "exc.usp_UC_X_ExchangeMatchPlayConfig_Update";

        public static readonly string usp_UC_X_ExchangeDefinition_Delete = "exc.usp_UC_X_ExchangeDefinition_Delete";
        public static readonly string usp_UC_X_ExchangeDefinition_Get = "exc.usp_UC_X_ExchangeDefinition_Get";
        public static readonly string usp_UC_X_ExchangeDefinition_Insert = "exc.usp_UC_X_ExchangeDefinition_Insert";
        public static readonly string usp_UC_X_ExchangeDefinition_AvailableTier_Get = "exc.usp_UC_X_ExchangeDefinition_AvailableTier_Get";

        public static readonly string usp_UC_PL_PlayerChoiceCreditBalance_GET = "dbo.usp_UC_PL_PlayerChoiceCreditBalance_GET";
    }
}
