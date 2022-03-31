using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HA.Flex.DAL
{

    public class DBCommands
    {
        public static readonly string USP_UC_RE_SEL_RULES = "flx.usp_UC_RE_SEL_Rules";
        public static readonly string USP_UC_RE_SEL_RULEDETAILS = "flx.usp_UC_RE_SEL_RuleDetails";
        public static readonly string USP_UC_RE_GETRULECOUNT = "flx.usp_UC_RE_GetRuleCount";
        public static readonly string USP_UC_RE_SEL_VARIABLECATEGORIES = "flx.usp_UC_RE_SEL_VariableCategories";
        public static readonly string USP_UC_RE_SEL_TASKS = "flx.usp_UC_RE_SEL_Tasks";
        public static readonly string USP_UC_RE_UPD_RULESORTORDER = "flx.usp_UC_RE_UPD_RuleSortOrder";
        public static readonly string USP_UC_RE_UPD_RULE = "flx.usp_UC_RE_UPD_Rule";
        public static readonly string USP_UC_RE_SEL_VARIABLE = "flx.usp_UC_RE_SEL_Variable";
        public static readonly string USP_UC_RE_INS_RULE = "flx.usp_UC_RE_INS_Rule";
        public static readonly string USP_UC_RE_DEL_RULE = "flx.usp_UC_RE_DEL_Rule";
        public static readonly string USP_UC_RE_COPY_RULE = "flx.usp_UC_RE_COPY_Rule";
        public static readonly string USP_UC_RE_APP_SUBMIT_RULE = "flx.usp_UC_RE_APP_Submit_Rule";
        public static readonly string USP_UC_RE_GETEXPRESSION = "flx.usp_UC_RE_GetExpression";
        public static readonly string USP_UC_RE_SEL_DERIVEDVARIABLECATEGORY = "flx.usp_UC_RE_SEL_DerivedVariableCategory";
        public static readonly string USP_UC_RE_SEL_VARIABLESFORVALIDATION = "flx.usp_UC_RE_SEL_VariablesForValidation";

        public static readonly string usp_UC_AV_AchieverEventListType_Get = "flx.usp_UC_AV_AchieverEventListType_Get";
        public static readonly string usp_UC_AV_AchieverEventScheduleFrequency_Get = "flx.usp_UC_AV_AchieverEventScheduleFrequency_Get";
        public static readonly string usp_UC_AV_AchieverEventScheduleType_Get = "flx.usp_UC_AV_AchieverEventScheduleType_Get";
        public static readonly string usp_UC_AV_CriteriaType_Get = "flx.usp_UC_AV_CriteriaType_Get";
        public static readonly string usp_UC_AV_Criteria_Get = "flx.usp_UC_AV_Criteria_Get";
        public static readonly string usp_UC_AV_Template_Get = "flx.usp_UC_AV_Template_Get";
        public static readonly string usp_UC_AV_AchieverEventActionType_Get = "flx.usp_UC_AV_AchieverEventActionType_Get";
        public static readonly string usp_UC_AV_AchieverRedemptionExpirationPeriodType_Get = "flx.usp_UC_AV_AchieverRedemptionExpirationPeriodType_Get";
        public static readonly string usp_UC_AV_AchieverRedemptionType_Get = "flx.usp_UC_AV_AchieverRedemptionType_Get";
        public static readonly string usp_UC_AV_AchieverStatus_Get = "flx.usp_UC_AV_AchieverStatus_Get";
        public static readonly string usp_UC_AV_AchieverEventAction_GetEmailActions = "flx.usp_UC_AV_AchieverEventAction_GetEmailActions";
        public static readonly string usp_UC_AV_AchieverEventAction_GetPrizes = "flx.usp_UC_AV_AchieverEventAction_GetPrizes";
        public static readonly string usp_UC_PL_AchieverRedemptions_Get = "flx.usp_UC_PL_AchieverRedemptions_Get";

        public static readonly string usp_UC_AV_EarnedAchieverEvent_Void = "flx.usp_UC_AV_EarnedAchieverEvent_Void";

        public static readonly string usp_UC_AV_AchieverEventAnchorMonth_Get = "flx.usp_UC_AV_AchieverEventAnchorMonth_Get";
        public static readonly string usp_UC_AV_AchieverEventMonthlyOrderType_Get = "flx.usp_UC_AV_AchieverEventMonthlyOrderType_Get";
        public static readonly string usp_UC_AV_AchieverEventMonthlyDayType_Get = "flx.usp_UC_AV_AchieverEventMonthlyDayType_Get";

        public static readonly string usp_UC_AV_Achiever_Get = "flx.usp_UC_AV_Achiever_Get";
        public static readonly string usp_UC_AV_Achiever_Insert = "flx.usp_UC_AV_Achiever_Insert";
        public static readonly string usp_UC_AV_Achiever_Update = "flx.usp_UC_AV_Achiever_Update";

        public static readonly string usp_UC_AV_AchieverCriteria_Get = "flx.usp_UC_AV_AchieverCriteria_Get";
        public static readonly string usp_UC_AV_AchieverCriteria_Insert = "flx.usp_UC_AV_AchieverCriteria_Insert";
        public static readonly string usp_UC_AV_AchieverCriteria_Update = "flx.usp_UC_AV_AchieverCriteria_Update";

        public static readonly string usp_UC_AV_AchieverEvents_Get = "flx.usp_UC_AV_AchieverEvents_Get";
        public static readonly string usp_UC_AV_AchieverEvents_Insert = "flx.usp_UC_AV_AchieverEvents_Insert";
        public static readonly string usp_UC_AV_AchieverEvents_Update = "flx.usp_UC_AV_AchieverEvents_Update";
        public static readonly string usp_UC_AV_AchieverEvents_GetInvitedPatronCounts = "flx.usp_UC_AV_AchieverEvents_GetInvitedPatronCounts";

        public static readonly string usp_UC_AV_AchieverEventClearPeriodConfig = "flx.usp_UC_AV_AchieverEventClearPeriodConfig";

        public static readonly string usp_UC_AV_AchieverEventFixedConfig_Get = "flx.usp_UC_AV_AchieverEventFixedConfig_Get";
        public static readonly string usp_UC_AV_AchieverEventFixedConfig_Insert = "flx.usp_UC_AV_AchieverEventFixedConfig_Insert";
        public static readonly string usp_UC_AV_AchieverEventFixedConfig_Update = "flx.usp_UC_AV_AchieverEventFixedConfig_Update";

        public static readonly string usp_UC_AV_AchieverEventRelativeDailyConfig_Get = "flx.usp_UC_AV_AchieverEventRelativeDailyConfig_Get";
        public static readonly string usp_UC_AV_AchieverEventRelativeDailyConfig_Insert = "flx.usp_UC_AV_AchieverEventRelativeDailyConfig_Insert";
        public static readonly string usp_UC_AV_AchieverEventRelativeDailyConfig_Update = "flx.usp_UC_AV_AchieverEventRelativeDailyConfig_Update";

        public static readonly string usp_UC_AV_AchieverEventRelativeWeeklyConfig_Get = "flx.usp_UC_AV_AchieverEventRelativeWeeklyConfig_Get";
        public static readonly string usp_UC_AV_AchieverEventRelativeWeeklyConfig_Insert = "flx.usp_UC_AV_AchieverEventRelativeWeeklyConfig_Insert";
        public static readonly string usp_UC_AV_AchieverEventRelativeWeeklyConfig_Update = "flx.usp_UC_AV_AchieverEventRelativeWeeklyConfig_Update";

        public static readonly string usp_UC_AV_AchieverEventRelativeMonthlyConfig_Get = "flx.usp_UC_AV_AchieverEventRelativeMonthlyConfig_Get";
        public static readonly string usp_UC_AV_AchieverEventRelativeMonthlyConfig_Insert = "flx.usp_UC_AV_AchieverEventRelativeMonthlyConfig_Insert";
        public static readonly string usp_UC_AV_AchieverEventRelativeMonthlyConfig_Update = "flx.usp_UC_AV_AchieverEventRelativeMonthlyConfig_Update";

        public static readonly string usp_UC_AV_AchieverEventCriteria_Get = "flx.usp_UC_AV_AchieverEventCriteria_Get";
        public static readonly string usp_UC_AV_AchieverEventCriteria_Insert = "flx.usp_UC_AV_AchieverEventCriteria_Insert";
        public static readonly string usp_UC_AV_AchieverEventCriteria_Update = "flx.usp_UC_AV_AchieverEventCriteria_Update";

        public static readonly string usp_UC_AV_AchieverEventPrizes_Get = "flx.usp_UC_AV_AchieverEventPrizes_Get";
        public static readonly string usp_UC_AV_AchieverEventPrizes_Insert = "flx.usp_UC_AV_AchieverEventPrizes_Insert";
        public static readonly string usp_UC_AV_AchieverEventPrizes_Update = "flx.usp_UC_AV_AchieverEventPrizes_Update";

        public static readonly string usp_UC_AV_AchieverEventMessageTemplate_Get = "flx.usp_UC_AV_AchieverEventMessageTemplate_Get";
        public static readonly string usp_UC_AV_AchieverEventMessageTemplate_Insert = "flx.usp_UC_AV_AchieverEventMessageTemplate_Insert";
        public static readonly string usp_UC_AV_AchieverEventMessageTemplate_Update = "flx.usp_UC_AV_AchieverEventMessageTemplate_Update";

        public static readonly string usp_UC_AV_InvitedPatronsRun_Get = "flx.usp_UC_AV_InvitedPatronsRun_Get";
        public static readonly string usp_UC_AV_InvitedPatronsRun_Insert = "flx.usp_UC_AV_InvitedPatronsRun_Insert";

        public static readonly string usp_UC_AV_InvitedPatronsUnsaved_Get = "flx.usp_UC_AV_InvitedPatronsUnsaved_Get";
        public static readonly string usp_UC_AV_InvitedPatronsUnsaved_Insert = "flx.usp_UC_AV_InvitedPatronsUnsaved_Insert";

        public static readonly string usp_UC_AV_InvitedPatrons_Get = "flx.usp_UC_AV_InvitedPatrons_Get";
        public static readonly string usp_UC_AV_InvitedPatrons_Insert = "flx.usp_UC_AV_InvitedPatrons_Insert";
        public static readonly string usp_UC_AV_InvitedPatrons_CommitRun = "flx.usp_UC_AV_InvitedPatrons_CommitRun";
        public static readonly string usp_UC_AV_InvitedPatrons_ClearList = "flx.usp_UC_AV_InvitedPatrons_ClearList";

        public static readonly string usp_UC_AV_FindPlayerID = "flx.usp_UC_AV_FindPlayerID";

        public static readonly string usp_UC_AV_InvitedPatrons_ListPatronInvitedEvents = "flx.usp_UC_AV_InvitedPatrons_ListPatronInvitedEvents";
        public static readonly string usp_UC_AV_InvitedPatrons_ListPatronInvitedEventsCount = "flx.usp_UC_AV_InvitedPatrons_ListPatronInvitedEventsCountusp_UC_AV_InvitedPatrons_ListPatronInvitedEventsCount";
        public static readonly string usp_UC_AV_InvitedPatrons_ListPatronsForEvent = "flx.usp_UC_AV_InvitedPatrons_ListPatronsForEvent";
        public static readonly string usp_UC_AV_InvitedPatrons_ListPatronsForEventCount = "flx.usp_UC_AV_InvitedPatrons_ListPatronsForEventCount";

        public static readonly string usp_UC_AV_EarnedAchieverEvent_EarnedEventsForPatronCount = "flx.usp_UC_AV_EarnedAchieverEvent_EarnedEventsForPatronCount";
        public static readonly string usp_UC_AV_EarnedAchieverEvent_EarnedEventsForPatron = "flx.usp_UC_AV_EarnedAchieverEvent_EarnedEventsForPatron";
        public static readonly string usp_UC_PL_ProgramAchieverHorizonList_Get = "flx.usp_UC_PL_ProgramAchieverHorizonList_Get";
        public static readonly string usp_UC_PL_PersonalAchieverHorizonList_Get = "flx.usp_UC_PL_PersonalAchieverHorizonList_Get";
        public static readonly string usp_UC_AV_AchieverEvent_GetPrizes = "flx.usp_UC_AV_AchieverEvent_GetPrizes";

        public static readonly string usp_UC_PL_RedeemChoiceCredits_WebApp = "dbo.usp_UC_PL_RedeemChoiceCredits_WebApp";

        public static readonly string USP_UC_X_Config_Get = "dbo.USP_UC_X_Config_Get";

        public static readonly string usp_UC_L_ApplicationLog_Insert = "dbo.usp_UC_L_ApplicationLog_Insert";

        public static readonly string usp_UC_PL_InvitedPatronsRun_Get = "lng.usp_UC_PL_InvitedPatronsRun_Get";
        public static readonly string usp_UC_PL_InvitedPatronsRun_Insert = "lng.usp_UC_PL_InvitedPatronsRun_Insert";
        public static readonly string usp_UC_PL_InvitedPatronsUnsaved_Get = "lng.usp_UC_PL_InvitedPatronsUnsaved_Get";
        public static readonly string usp_UC_PL_InvitedPatronsUnsaved_Insert = "lng.usp_UC_PL_InvitedPatronsUnsaved_Insert";
        public static readonly string usp_UC_PL_InvitedPatrons_Get = "lng.usp_UC_PL_InvitedPatrons_Get";
        public static readonly string usp_UC_PL_InvitedPatrons_Insert = "lng.usp_UC_PL_InvitedPatrons_Insert";
        public static readonly string usp_UC_PL_InvitedPatrons_CommitRun = "lng.usp_UC_PL_InvitedPatrons_CommitRun";
        public static readonly string usp_UC_PL_InvitedPatrons_ClearList = "lng.usp_UC_PL_InvitedPatrons_ClearList";
        public static readonly string usp_UC_PL_InvitedPatrons_ListPatronForPlayer = "lng.usp_UC_PL_InvitedPatrons_ListPatronForPlayer";
        public static readonly string usp_UC_PL_InvitedPatrons_ListPatronsForLounge = "lng.usp_UC_PL_InvitedPatrons_ListPatronsForLounge";
        public static readonly string usp_UC_PL_InvitedPatrons_ListPatronsForLoungeCount = "lng.usp_UC_PL_InvitedPatrons_ListPatronsForLoungeCount";

        public static readonly string usp_UC_X_LoungeAccess_Get = "lng.usp_UC_X_Lounge_Get";
        public static readonly string usp_UC_X_LoungeAccess_Update = "lng.usp_UC_X_Lounge_Update";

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
