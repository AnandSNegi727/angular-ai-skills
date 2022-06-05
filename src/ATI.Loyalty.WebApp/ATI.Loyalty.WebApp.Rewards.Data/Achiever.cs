using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data.Achiever
{
    #region Achiever
    public class Achiever
    {
        public bool tmp { set; get; }
        public bool update { get; set; }

        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public long Status { set; get; }
        public DateTime FromDate { set; get; }
        public DateTime ToDate { set; get; }
        public long Redemption { set; get; }
        public long RedemptionExpirationPeriodType { set; get; }
        public int RedemptionExpirationPeriod { set; get; }
        public bool ShowAtKiosk { get; set; }
        public bool PreventAwardOnTierChange { get; set; }
        public List<AVAchieverCriteria> AchieverCriteriaList { set; get; }
        public List<AVEvent> AVEvents { set; get; }

        public void MarkCommitted()
        {
            tmp = false;
            update = false;

            if (AchieverCriteriaList != null)
            {
                //Remove Tmp-Inactive items (deleted before intial commit)
                AchieverCriteriaList.RemoveAll(x => x.tmp && !x.Active);

                foreach (var criteria in AchieverCriteriaList) { criteria.MarkCommitted(); }
            }

            if (AVEvents != null)
            {
                //Remove Tmp-Inactive items (deleted before intial commit)
                AVEvents.RemoveAll(x => x.tmp && !x.Active);

                foreach (var avevent in AVEvents) { avevent.MarkCommitted(); }
            }
        }
    }

    #region AV Schedule
    public class AVStatus
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVStatus(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public AVStatus() { }
    }
    public class AVRedemptionType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVRedemptionType(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public AVRedemptionType() { }
    }
    public class AVRedemptionExpirationPeriodType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVRedemptionExpirationPeriodType(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public AVRedemptionExpirationPeriodType() { }
    }
    #endregion

    #region AV Criteria
    public class AVCriteriaType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public int SortOrder { set; get; }
        public bool Program { set; get; }
        public bool Event { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public List<AVCriteria> CriteriaList { set; get; }
    }
    public enum AVDataEntryType { DropDown = 1, Textbox = 0 }
    public class AVCriteria
    {
        public long ID { set; get; }
        public long CriteriaTypeID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public AVDataEntryType DataEntryType { set; get; }
        public string ListQuery { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
    public class AVAchieverCriteria
    {
        public bool tmp { set; get; }
        public bool update { get; set; }

        public long ID { set; get; }
        public long AchieverID { set; get; }
        public long CriteriaID { set; get; }
        public AVCriteria Criteria { set; get; }
        public AVCriteriaType CriteriaType { set; get; }
        public string CriteriaValue { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public string CriteriaTypeName { get { return CriteriaType.Name; } }
        public string CriteriaName { get { return Criteria.Name; } }

        public void MarkCommitted() { tmp = false; update = false; }
    }
    public class AVCriteriaValue
    {
        public string ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVCriteriaValue(string id, string name)
        {
            this.ID = id;
            this.Name = name;
        }
    }


    #endregion
    #endregion

    #region Event
    public class AVEvent
    {
        public bool tmp { set; get; }
        public bool update { get; set; }

        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }

        public long AchieverID { set; get; }
        // schedule
        public EventScheduleType EventScheduleType { set; get; }
        public EventScheduleFrequencyType EventScheduleFrequencyType { set; get; }
        public AVEventFixedConfig EventFixedConfig { set; get; }
        public AVEventRelativeDailyConfig EventRelativeDailyConfig { set; get; }
        public AVEventRelativeWeeklyConfig EventRelativeWeeklyConfig { set; get; }
        public AVEventRelativeMonthlyConfig EventRelativeMonthlyConfig { set; get; }
        // Event List
        public EventListType EventListType { set; get; }
        public bool ListExists { set; get; }
        public List<AVEventInvitedPatronsRun> InvitedPatronsRun { set; get; }
        public List<AVEventInvitedPatrons> InvitedPatrons { set; get; }
        // Event Criteria
        public List<AVEventCriteria> EventCriteriaList { set; get; }
        // Event Action
        public List<AVEventAction> EventActionList { set; get; }

        // Invited Patron Counts (Read-Only)
        public int WhiteListedPlayerCount { get; set; }
        public int BlackListedPlayerCount { get; set; }

        public void MarkCommitted()
        {
            tmp = false;
            update = false;

            if (EventCriteriaList != null)
            {
                //Remove Tmp-Inactive items (deleted before intial commit)
                EventCriteriaList.RemoveAll(x => x.tmp && !x.Active);

                foreach (var criteria in EventCriteriaList) { criteria.MarkCommitted(); }
            }

            if (EventActionList != null)
            {
                //Remove Tmp-Inactive items (deleted before intial commit)
                EventActionList.RemoveAll(x => x.tmp && !x.Active);

                foreach (var action in EventActionList) { action.MarkCommitted(); }
            }

            if (InvitedPatronsRun != null)
            {
                InvitedPatronsRun.Clear();
            }
        }
    }

    #region Event Schedule
    public enum EventScheduleType { Relative = 1, Fixed = 2 }
    public enum EventScheduleFrequencyType { Daily = 1, Weekly = 2, Monthly = 3 }
    public class AVEventScheduleType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVEventScheduleType(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public AVEventScheduleType() { }
    }
    public class AVEventScheduleFrequency
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVEventScheduleFrequency(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public AVEventScheduleFrequency() { }
    }
    public class AVEventFixedConfig
    {
        public long ID { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime FromDate { set; get; }
        public DateTime ToDate { set; get; }
        public long EventID { set; get; }
    }
    public class AVEventRelativeDailyConfig
    {
        public long ID { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public long PeriodCount { set; get; }
        public TimeSpan FromTime { set; get; }
        public TimeSpan ToTime { get; set; }
        public long EventID { set; get; }
    }
    public class AVEventRelativeWeeklyConfig
    {
        public long ID { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public long PeriodCount { set; get; }
        public TimeSpan FromTime { set; get; }
        public TimeSpan ToTime { set; get; }
        public bool Monday { set; get; }
        public bool Tuesday { set; get; }
        public bool Wednesday { set; get; }
        public bool Thursday { set; get; }
        public bool Friday { set; get; }
        public bool Saturday { set; get; }
        public bool Sunday { set; get; }
        public long EventID { set; get; }
    }
    public class AVEventRelativeMonthlyConfig
    {
        public long ID { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public long PeriodCount { set; get; }
        public TimeSpan FromTime { set; get; }
        public TimeSpan ToTime { set; get; }
        public bool EachSelected { set; get; }
        public long EachdayNumber { set; get; }
        public long? EveryOrderTypeID { set; get; }
        public long? EveryDayTypeID { set; get; }
        public long AnchorMonthID { set; get; }
        public long EventID { set; get; }
    }
    public class EVAnchorMonth
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public EVAnchorMonth(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }
    }

    public class EVEveryOrderType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public EVEveryOrderType(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }
    }
    public class EVEveryDayType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public EVEveryDayType(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }
    }

    #endregion

    #region Event List
    public enum EventListType { ParticipationOnly = 1, ActionCriteriaInList = 2 }
    public class AVEventListType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVEventListType(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public AVEventListType()
        { }
    }
    public class AVEventInvitedPatronsRun
    {
        public bool tmp { set; get; }
        public bool update { get; set; }

        public long ID { set; get; }
        public long EventID { set; get; }
        public string ListFile { set; get; }
        public DateTime RunDate { set; get; }
        public string User { set; get; }
    }
    public class AVEventInvitedPatrons
    {
        public long ID { set; get; }
        public long EventID { set; get; }
        public string UniversalPlayerID { set; get; }
        public long RunID { set; get; }
        public DateTime InvitedDate { set; get; }
        public bool BlackListed { set; get; }
        public long? CriteriaID { get; set; }
        public string CriteriaValue { get; set; }
    }
    #endregion

    #region Event Criteria
    public class AVEventCriteria
    {
        public bool tmp { set; get; }
        public bool update { get; set; }

        public long ID { set; get; }
        public long EventID { set; get; }
        public long CriteriaID { set; get; }
        public AVCriteria Criteria { set; get; }
        public AVCriteriaType CriteriaType { set; get; }
        public string CriteriaValue { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public string CriteriaTypeName { get { return CriteriaType.Name; } }
        public string CriteriaName { get { return Criteria.Name; } }

        public void MarkCommitted() { tmp = false; update = false; }
    }
    #endregion

    #region Event Action
    public enum EventActionType { IssuePrize = 1, SendMessage = 2 }
    public class AVEventActionType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public long TemplateTypeID { set; get; }
        public AVEventActionType(long id, string name, long type)
        {
            this.ID = id;
            this.Name = name;
            TemplateTypeID = type;
        }

        public AVEventActionType() { }
    }

    public class AVEventAction
    {
        public bool tmp { set; get; }
        public bool update { get; set; }

        public long ID { set; get; }
        public string ActionName
        {
            get
            {
                if (this.ActionType == EventActionType.IssuePrize)
                {
                    return this.ActionPrize.PrizeAction == null ? "Invalid Prize" : this.ActionPrize.PrizeAction.Name;
                }
                else
                {
                    return this.ActionEmail.EmailAction == null ? "Invalid Email" : this.ActionEmail.EmailAction.Name;
                }
            }
        }
        public string ActionTypeName
        {
            get
            {
                return this.ActionType.ToString();
            }
        }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public EventActionType ActionType { set; get; }
        public AVEventEmail ActionEmail { set; get; }
        public AVEventPrize ActionPrize { set; get; }

        public void MarkCommitted() { tmp = false; update = false; }
    }

    public class AVTemplateType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVTemplateType(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }
    }
    public class AVTemplate
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public long TemplateTypeID { set; get; }
        public AVTemplate(long id, string name, long type)
        {
            this.ID = id;
            this.Name = name;
            this.TemplateTypeID = type;
        }

        public AVTemplate() { }
    }

    public class AVPrizeAction
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVPrizeAction(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public AVPrizeAction() { }
    }
    public class AVEmailAction
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVEmailAction(long id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        public AVEmailAction() { }
    }


    public class AVEventEmail
    {
        public long ID { set; get; }
        public long EventID { set; get; }
        public long TemplateID { set; get; }
        public long EmailActionID { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVEmailAction EmailAction { set; get; }

    }
    public class AVEventPrize
    {
        public long ID { set; get; }
        public long EventID { set; get; }
        public long TemplateID { set; get; }
        public long PrizeActionID { set; get; }
        public bool PrizePrint { set; get; }
        public string RedeemedMessage { set; get; }
        public string RedeemedFailedMessage { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public AVPrizeAction PrizeAction { set; get; }
    }



    #endregion

    public class EarnedAchieverEvent
    {
        public long AchieverEventID { get; set; }
        public string EventName { get; set; }
        public string RedemptionType { get; set; }
        public DateTime ExpireDate { get; set; }
    }

    public class EarnedAchieverEventPrize
    {
        public string Name { get; set; }
    }

    public class AchieverRedemptions
    {
        public DateTime RedeemedDate { set; get; }
        public string AchieverEventName { set; get; }
        public string AchieverEventDescription { set; get; }
        public string PrizeName { set; get; }
        public string RedemptionLocation { set; get; }
        public decimal Total { set; get; }
        public long PrizeTypeID { set; get; }
        public decimal PrizeValue { set; get; }
    }

    #endregion

    #region Player Search
    public class PlayerAchieverEventInvitation
    {
        public string EventName { get; set; }
        public string UniversalPlayerID { get; set; }
        public string CriteriaName { get; set; }
        public string CriteriaValue { get; set; }
        public long RunID { get; set; }
        public bool BlackListed { get; set; }
    }
    #endregion
}
