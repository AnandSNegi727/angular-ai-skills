using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Flex.DAL;
using HA.Flex.Data;
using HA.Flex.Data.Achiever;
using HA.Flex.Data.ChoiceCredit;

namespace HA.Flex.DAL.TestConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine();
            ShowMenu();

            bool done = false;

            RulesDAL rulesDAL = null;//new RulesDAL();
            long detailRuleID = 0;

            while (!done)
            {
                ConsoleKeyInfo key = Console.ReadKey();
                Console.WriteLine();

                switch (key.Key)
                {
                    case ConsoleKey.R:
                        if (rulesDAL != null)
                        {
                            Console.WriteLine("Initiating Rules List");
                            var rules = rulesDAL.GetRules(false, false, false, 10, 1);

                            Console.WriteLine(String.Format("Results Returned: {0}", rules.Count));

                            foreach (var rule in rules)
                            {
                                Console.WriteLine("Rule: RuleID = '{0}'", rule.RuleID);
                                detailRuleID = rule.RuleID;
                            }

                            Console.WriteLine("Rule Listing Complete");
                        }
                        else
                            Console.WriteLine("RuleDAL Not Created");
                        break;
                    case ConsoleKey.D:
                        if (rulesDAL != null)
                        {
                            Console.WriteLine("Initiating Rule Detail List");
                            var rules = rulesDAL.GetRuleDetails(detailRuleID);

                            Console.WriteLine(String.Format("Results Returned: {0}", rules.Count));

                            foreach (var rule in rules)
                            {
                                Console.WriteLine("Rule: RuleID = '{0}', RuleName='{1}', RuleFormula='{2}'", rule.RuleID, rule.RuleName, rule.RuleFormula);
                            }

                            Console.WriteLine("Rule Detail Listing Complete");
                        }
                        else
                            Console.WriteLine("RuleDAL Not Created");
                        break;
                    case ConsoleKey.T:
                        if (rulesDAL != null)
                        {
                            Console.WriteLine("Initiating Tasks List");
                            var results = rulesDAL.GetTasks();

                            Console.WriteLine(String.Format("Results Returned: {0}", results.Count));

                            foreach (var result in results)
                            {
                                Console.WriteLine("Rule: TaskID = '{0}', TaskName='{1}'", result.TaskID, result.TaskName);
                            }

                            Console.WriteLine("Task Listing Complete");
                        }
                        else
                            Console.WriteLine("RuleDAL Not Created");
                        break;
                    case ConsoleKey.V:
                        if (rulesDAL != null)
                        {
                            Console.WriteLine("Initiating Variable List");
                            var results = rulesDAL.GetVariables(10000003);

                            Console.WriteLine(String.Format("Results Returned: {0}", results.Count));

                            foreach (var result in results)
                            {
                                Console.WriteLine("Rule: VariableID = '{0}', VariableName='{1}', DataType='{2}'", result.VariableID, result.VariableName, result.DataType);
                            }

                            Console.WriteLine("Variable Listing Complete");
                        }
                        else
                            Console.WriteLine("RuleDAL Not Created");
                        break;
                    case ConsoleKey.E:
                        if (rulesDAL != null)
                        {
                            Console.WriteLine("Initiating GetEnumeratedOptions");
                            var results = rulesDAL.GetEnumeratedOptions("flx.usp_UC_RE_LIST_Properties");

                            Console.WriteLine(String.Format("Results Returned: {0}", results.Count));

                            foreach (var result in results)
                            {
                                Console.WriteLine("Rule: ID = '{0}', Name='{1}'", result.OptionID, result.Name);
                            }

                            Console.WriteLine("Enumerated Options Listing Complete");
                        }
                        else
                            Console.WriteLine("RuleDAL Not Created");
                        break;
                    case ConsoleKey.C:
                        if (rulesDAL != null)
                        {
                            Console.WriteLine("Initiating GetVariables With Category 'Issue Prize'");
                            var categories = rulesDAL.GetVariables(10000082);

                            Console.WriteLine(String.Format("Categories Returned: {0}", categories.Count));

                            foreach (var category in categories)
                            {
                                Console.WriteLine("Category: Name = '{0}', InputAPI='{1}'", category.VariableName, category.InputAPI);

                                Console.WriteLine("\tIntiating GetEnumeratedOptions for Category");
                                var options = rulesDAL.GetEnumeratedOptions(category.InputAPI);

                                foreach (var option in options)
                                {
                                    Console.WriteLine("\tOption: Name = '{0}' ID = '{1}' ", option.Name, option.OptionID);
                                }
                            }

                            Console.WriteLine("Enumerated Options Listing Complete");
                        }
                        else
                            Console.WriteLine("RuleDAL Not Created");
                        break;
                    case ConsoleKey.S:
                        {
                            AchieverDAL dal = new AchieverDAL();

                            //Test Static Data Calls
                            Console.WriteLine("Calling GetAVStatusList:");
                            {
                                var result = dal.GetAVStatusList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVRedemptionTypeList:");
                            {
                                var result = dal.GetAVRedemptionTypeList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVRedemptionExpirationPeriodTypeList:");
                            {
                                var result = dal.GetAVRedemptionExpirationPeriodTypeList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVEventActionTypeList:");
                            {
                                var result = dal.GetAVEventActionTypeList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVTemplateList(1):");
                            {
                                var result = dal.GetAVTemplateList(1);
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVTemplateList(2):");
                            {
                                var result = dal.GetAVTemplateList(2);
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVPrizeActionList:");
                            {
                                var result = dal.GetAVPrizeActionList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVEmailActionList:");
                            {
                                var result = dal.GetAVEmailActionList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVCriteriaType:");
                            {
                                var result = dal.GetAVCriteriaType();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);

                                    if (data.CriteriaList != null)
                                    {
                                        if (data.CriteriaList.Count > 0)
                                        {
                                            foreach (var subdata in data.CriteriaList)
                                            {
                                                Console.WriteLine("\t\tCriteria: ID = {0}, Name='{1}'", subdata.ID, subdata.Name);
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("\t\tCriteria is empty");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("\t\tCriteria is null");
                                    }
                                }
                            }

                            Console.WriteLine("Calling GetAVEventScheduleTypeList:");
                            {
                                var result = dal.GetAVEventScheduleTypeList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVEventScheduleFrequencyList:");
                            {
                                var result = dal.GetAVEventScheduleFrequencyList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetAVEventListTypeList:");
                            {
                                var result = dal.GetAVEventListTypeList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetEVAnchormonthList:");
                            {
                                var result = dal.GetEVAnchormonthList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetEVEveryOrderTypeList:");
                            {
                                var result = dal.GetEVEveryOrderTypeList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }

                            Console.WriteLine("Calling GetEVEveryDayTypeList:");
                            {
                                var result = dal.GetEVEveryDayTypeList();
                                foreach (var data in result)
                                {
                                    Console.WriteLine("\tID = {0}, Name='{1}'", data.ID, data.Name);
                                }
                            }


                        }
                        break;
                    case ConsoleKey.L:
                        {
                            AchieverDAL dal = new AchieverDAL();

                            var acvlist = dal.ListAchievers(null);

                            if (acvlist == null)
                            {
                                Console.WriteLine("Error Retrieving Achiever List");
                                break;
                            }

                            Console.WriteLine("Achiever Entries Found {0}", acvlist.Count);

                            foreach (var acv in acvlist)
                            {
                                Console.WriteLine(String.Format("Achiever: ID = {0}", acv.ID));
                                Console.WriteLine(String.Format("Achiever: Name = {0}", acv.Name));
                                Console.WriteLine(String.Format("Achiever: Description = {0}", acv.Description));
                                Console.WriteLine(String.Format("Achiever: Active = {0}", acv.Active));
                                Console.WriteLine(String.Format("Achiever: UpdatedBy = {0}", acv.UpdatedBy));
                                Console.WriteLine(String.Format("Achiever: Status = {0}", acv.Status));
                                Console.WriteLine(String.Format("Achiever: FromDate = {0}", acv.FromDate));
                                Console.WriteLine(String.Format("Achiever: ToDate = {0}", acv.ToDate));
                                Console.WriteLine(String.Format("Achiever: Redemption = {0}", acv.Redemption));
                                Console.WriteLine(String.Format("Achiever: RedemptionExpirationPeriodType = {0}", acv.RedemptionExpirationPeriodType));
                                Console.WriteLine(String.Format("Achiever: RedemptionExpirationPeriod = {0}", acv.RedemptionExpirationPeriod));
                                Console.WriteLine(String.Format("Achiever: ShowAtKiosk = {0}", acv.ShowAtKiosk));
                            }

                            Console.WriteLine("End of Achiever List Readout");
                        }

                        break;

                    case ConsoleKey.G:
                        {
                            AchieverDAL dal = new AchieverDAL();

                            Console.WriteLine("GetAchiever Enter ID: ");
                            string idstr = Console.ReadLine();
                            long id = 0;

                            try
                            {
                                id = long.Parse(idstr);
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Invalid ID");
                                break;
                            }

                            var acv = dal.GetAchiever(id);

                            if (acv == null)
                            {
                                Console.WriteLine("ID Not Found or Error Retrieving");
                                break;
                            }

                            Console.WriteLine(String.Format("Achiever: ID = {0}", acv.ID));
                            Console.WriteLine(String.Format("Achiever: Name = {0}", acv.Name));
                            Console.WriteLine(String.Format("Achiever: Description = {0}", acv.Description));
                            Console.WriteLine(String.Format("Achiever: Active = {0}", acv.Active));
                            Console.WriteLine(String.Format("Achiever: UpdatedBy = {0}", acv.UpdatedBy));
                            Console.WriteLine(String.Format("Achiever: Status = {0}", acv.Status));
                            Console.WriteLine(String.Format("Achiever: FromDate = {0}", acv.FromDate));
                            Console.WriteLine(String.Format("Achiever: ToDate = {0}", acv.ToDate));
                            Console.WriteLine(String.Format("Achiever: Redemption = {0}", acv.Redemption));
                            Console.WriteLine(String.Format("Achiever: RedemptionExpirationPeriodType = {0}", acv.RedemptionExpirationPeriodType));
                            Console.WriteLine(String.Format("Achiever: RedemptionExpirationPeriod = {0}", acv.RedemptionExpirationPeriod));
                            Console.WriteLine(String.Format("Achiever: ShowAtKiosk = {0}", acv.ShowAtKiosk));

                            if (acv.AchieverCriteriaList != null)
                            {
                                Console.WriteLine("Achiever: AchieverCriteria Count = {0}", acv.AchieverCriteriaList.Count);
                                foreach (var criteria in acv.AchieverCriteriaList)
                                {
                                    Console.WriteLine("\tAchieverCriteria: ID = {0}", criteria.ID);
                                    Console.WriteLine("\tAchieverCriteria: CriteriaID = {0}", criteria.CriteriaID);
                                    Console.WriteLine("\tAchieverCriteria: CriteriaName = {0}", criteria.CriteriaName);
                                    Console.WriteLine("\tAchieverCriteria: CriteriaTypeName = {0}", criteria.CriteriaTypeName);
                                    Console.WriteLine("\tAchieverCriteria: CriteriaValue = {0}", criteria.CriteriaValue);
                                }
                            }
                            else
                            {
                                Console.WriteLine("Achiever: Criteria is NULL");
                            }

                            if (acv.AVEvents != null)
                            {
                                Console.WriteLine("Achiever: AVEvents Count = {0}", acv.AVEvents.Count);
                                foreach (var avevent in acv.AVEvents)
                                {
                                    Console.WriteLine("\tAVEvent: ID = {0}", avevent.ID);
                                    Console.WriteLine("\tAVEvent: Name = {0}", avevent.Name);
                                    Console.WriteLine("\tAVEvent: Description = {0}", avevent.Description);
                                    Console.WriteLine("\tAVEvent: EventScheduleType = {0}", avevent.EventScheduleType);
                                    Console.WriteLine("\tAVEvent: EventScheduleFrequencyType = {0}", avevent.EventScheduleFrequencyType);
                                    Console.WriteLine("\tAVEvent: EventListType = {0}", avevent.EventListType);
                                    Console.WriteLine("\tAVEvent: ListExists = {0}", avevent.ListExists);

                                    //Fixed
                                    if (avevent.EventFixedConfig != null)
                                    {
                                        Console.WriteLine("\t\tEventFixedConfig: FromDate = {0}", avevent.EventFixedConfig.FromDate);
                                        Console.WriteLine("\t\tEventFixedConfig: ToDate = {0}", avevent.EventFixedConfig.ToDate);
                                    }
                                    else
                                    {
                                        Console.WriteLine("\tAVEvent: EventFixedConfig is NULL");
                                    }

                                    //Daily
                                    if (avevent.EventRelativeDailyConfig != null)
                                    {
                                        Console.WriteLine("\t\tEventRelativeDailyConfig: PeriodCount = {0}", avevent.EventRelativeDailyConfig.PeriodCount);
                                        Console.WriteLine("\t\tEventRelativeDailyConfig: FromTime = {0}", avevent.EventRelativeDailyConfig.FromTime);
                                        Console.WriteLine("\t\tEventRelativeDailyConfig: ToTime = {0}", avevent.EventRelativeDailyConfig.ToTime);
                                    }
                                    else
                                    {
                                        Console.WriteLine("\tAVEvent: EventRelativeDailyConfig is NULL");
                                    }

                                    //Weekly
                                    if (avevent.EventRelativeWeeklyConfig != null)
                                    {
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: PeriodCount = {0}", avevent.EventRelativeWeeklyConfig.PeriodCount);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: FromTime = {0}", avevent.EventRelativeWeeklyConfig.FromTime);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: ToTime = {0}", avevent.EventRelativeWeeklyConfig.ToTime);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: Monday = {0}", avevent.EventRelativeWeeklyConfig.Monday);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: Tuesday = {0}", avevent.EventRelativeWeeklyConfig.Tuesday);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: Wednesday = {0}", avevent.EventRelativeWeeklyConfig.Wednesday);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: Thursday = {0}", avevent.EventRelativeWeeklyConfig.Thursday);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: Friday = {0}", avevent.EventRelativeWeeklyConfig.Friday);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: Saturday = {0}", avevent.EventRelativeWeeklyConfig.Saturday);
                                        Console.WriteLine("\t\tEventRelativeWeeklyConfig: Sunday = {0}", avevent.EventRelativeWeeklyConfig.Sunday);
                                    }
                                    else
                                    {
                                        Console.WriteLine("\tAVEvent: EventRelativeWeeklyConfig is NULL");
                                    }

                                    //Monthly
                                    if (avevent.EventRelativeMonthlyConfig != null)
                                    {
                                        Console.WriteLine("\t\tEventRelativeMonthlyConfig: PeriodCount = {0}", avevent.EventRelativeMonthlyConfig.PeriodCount);
                                        Console.WriteLine("\t\tEventRelativeMonthlyConfig: FromTime = {0}", avevent.EventRelativeMonthlyConfig.FromTime);
                                        Console.WriteLine("\t\tEventRelativeMonthlyConfig: ToTime = {0}", avevent.EventRelativeMonthlyConfig.ToTime);
                                        Console.WriteLine("\t\tEventRelativeMonthlyConfig: EveryDayTypeID = {0}", avevent.EventRelativeMonthlyConfig.EveryDayTypeID);
                                        Console.WriteLine("\t\tEventRelativeMonthlyConfig: EveryOrderTypeID = {0}", avevent.EventRelativeMonthlyConfig.EveryOrderTypeID);
                                        Console.WriteLine("\t\tEventRelativeMonthlyConfig: EachdayNumber = {0}", avevent.EventRelativeMonthlyConfig.EachdayNumber);
                                        Console.WriteLine("\t\tEventRelativeMonthlyConfig: AnchorMonthID = {0}", avevent.EventRelativeMonthlyConfig.AnchorMonthID);
                                        Console.WriteLine("\t\tEventRelativeMonthlyConfig: EachSelected = {0}", avevent.EventRelativeMonthlyConfig.EachSelected);
                                    }
                                    else
                                    {
                                        Console.WriteLine("\tAVEvent: EventRelativeMonthlyConfig is NULL");
                                    }

                                    if (avevent.EventCriteriaList != null)
                                    {
                                        Console.WriteLine("\tAVEvent: EventCriteria Count = {0}", avevent.EventCriteriaList.Count);
                                        foreach (var criteria in avevent.EventCriteriaList)
                                        {
                                            Console.WriteLine("\t\tEventCriteria: ID = {0}", criteria.ID);
                                            Console.WriteLine("\t\tEventCriteria: CriteriaID = {0}", criteria.CriteriaID);
                                            Console.WriteLine("\t\tEventCriteria: CriteriaName = {0}", criteria.CriteriaName);
                                            Console.WriteLine("\t\tEventCriteria: CriteriaTypeName = {0}", criteria.CriteriaTypeName);
                                            Console.WriteLine("\t\tEventCriteria: CriteriaValue = {0}", criteria.CriteriaValue);
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("\tAVEvent: Criteria is NULL");
                                    }

                                    if (avevent.EventActionList != null)
                                    {
                                        Console.WriteLine("\tAVEvent: EventActions Count = {0}", avevent.EventActionList.Count);
                                        foreach (var action in avevent.EventActionList)
                                        {
                                            if (action.ActionType == EventActionType.IssuePrize)
                                            {
                                                Console.WriteLine("\t\tEventAction: ID = {0}", action.ID);
                                                Console.WriteLine("\t\tEventAction: Type = IssuePrize");
                                                Console.WriteLine("\t\tEventAction: PrizeActionID = {0}", action.ActionPrize.PrizeActionID);
                                                Console.WriteLine("\t\tEventAction: RedeemedMessage = {0}", action.ActionPrize.RedeemedMessage);
                                                Console.WriteLine("\t\tEventAction: RedeemedFailedMessage = {0}", action.ActionPrize.RedeemedFailedMessage);
                                                Console.WriteLine("\t\tEventAction: PrizePrint = {0}", action.ActionPrize.PrizePrint);
                                            }
                                            if (action.ActionType == EventActionType.SendMessage)
                                            {
                                                Console.WriteLine("\t\tEventAction: ID = {0}", action.ID);
                                                Console.WriteLine("\t\tEventAction: Type = SendMessage");
                                                Console.WriteLine("\t\tEventAction: EmailActionID = {0}", action.ActionEmail.EmailActionID);
                                                Console.WriteLine("\t\tEventAction: TemplateID = {0}", action.ActionEmail.TemplateID);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("\tAVEvent: ActionList is NULL");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Achiever: AVEVents is NULL");
                            }

                            Console.WriteLine("Achiever Listing Complete");
                        }
                        break;
                    case ConsoleKey.W:
                        {
                            AchieverDAL dal = new AchieverDAL();

                            Achiever data = new Achiever();

                            data.tmp = true;
                            data.ID = 0;
                            data.Name = "TestConsole";
                            data.Description = "Test Console Achiever";
                            data.Active = true;
                            data.Status = 1;
                            data.ShowAtKiosk = true;
                            data.FromDate = DateTime.Now;
                            data.ToDate = DateTime.Now + new TimeSpan(1, 0, 0, 0);
                            data.Redemption = 1;
                            data.RedemptionExpirationPeriod = 1;
                            data.RedemptionExpirationPeriodType = 1;
                            data.UpdatedBy = "TEST";

                            data.AchieverCriteriaList = new List<AVAchieverCriteria>();
                            AVAchieverCriteria avcrit = new AVAchieverCriteria();
                            avcrit.tmp = true;
                            avcrit.AchieverID = 0;
                            avcrit.ID = 0;
                            avcrit.Active = true;
                            avcrit.CriteriaID = 1;
                            avcrit.CriteriaValue = "100";
                            avcrit.UpdatedBy = "TEST";

                            data.AchieverCriteriaList.Add(avcrit);

                            data.AVEvents = new List<AVEvent>();
                            AVEvent avevent = new AVEvent();
                            avevent.tmp = true;
                            avevent.AchieverID = 0;
                            avevent.ID = 0;
                            avevent.Active = true;
                            avevent.UpdatedBy = "TEST";
                            avevent.Name = "TestConsole";
                            avevent.Description = "Test Console Achiever";
                            avevent.EventScheduleType = EventScheduleType.Fixed;
                            avevent.EventScheduleFrequencyType = EventScheduleFrequencyType.Monthly;
                            avevent.EventListType = EventListType.ActionCriteriaInList;
                            avevent.ListExists = false;
                            avevent.EventListType = EventListType.ParticipationOnly;

                            data.AVEvents.Add(avevent);

                            Console.WriteLine("Saving new Achiever");
                            var acv = dal.SaveAchiever(data);

                            if (acv == null || acv.ID == 0)
                            {
                                Console.WriteLine("Error Saving");
                                break;
                            }

                            Console.WriteLine(String.Format("Achiever: ID = {0}", acv.ID));

                            Console.WriteLine("Achiever Save Complete");
                        }
                        break;
                    case ConsoleKey.I:
                        {
                            AchieverDAL dal = new AchieverDAL();
                            long eventId = 5;

                            Console.WriteLine("Invite Patron List Test");

                            Console.WriteLine("Creating Run For Event {0}", eventId);

                            AVEventInvitedPatronsRun run = new AVEventInvitedPatronsRun();
                            run.EventID = eventId;
                            run.ListFile = "ConsoleTest";
                            run.User = "ConsoleTest";

                            dal.BeginAchieverEventInvitedPatronsRun(run);

                            Console.WriteLine("RunID = {0}", run.ID);
                            Console.WriteLine("--------------------");
                            Console.WriteLine();

                            Console.WriteLine("Inviting Patrons");

                            AVEventInvitedPatrons patron = new AVEventInvitedPatrons();
                            patron.BlackListed = false;

                            patron.UniversalPlayerID = "G1003374283";
                            Console.WriteLine("Inviting PlayerID = {0}", patron.UniversalPlayerID);
                            dal.AddAchieverEventInvitedPatron(run.ID, eventId, patron);

                            patron.UniversalPlayerID = "G1003374284";
                            Console.WriteLine("Inviting PlayerID = {0}", patron.UniversalPlayerID);
                            dal.AddAchieverEventInvitedPatron(run.ID, eventId, patron);

                            patron.UniversalPlayerID = "G1003374285";
                            Console.WriteLine("Inviting PlayerID = {0}", patron.UniversalPlayerID);
                            dal.AddAchieverEventInvitedPatron(run.ID, eventId, patron);

                            Console.WriteLine();
                            var unsavedInvites = dal.GetAchieverInvitedPatronsUnsaved(null, eventId);
                            var savedInvites = dal.GetAchieverInvitedPatrons(null, eventId);

                            Console.WriteLine("Current Unsaved Patrons Count = {0}", unsavedInvites.Count);
                            foreach (var invite in unsavedInvites)
                            {
                                Console.WriteLine("Player ID = {0}", invite.UniversalPlayerID);
                            }

                            Console.WriteLine("Current Saved Patrons Count = {0}", savedInvites.Count);
                            foreach (var invite in savedInvites)
                            {
                                Console.WriteLine("Player ID = {0}", invite.UniversalPlayerID);
                            }

                            Console.WriteLine("---------------------");
                            Console.WriteLine();

                            Console.WriteLine("Committing Invites");
                            Console.WriteLine();

                            dal.CompleteAchieverEventInvitedPatronsRun(run.ID);

                            unsavedInvites = dal.GetAchieverInvitedPatronsUnsaved(null, eventId);
                            savedInvites = dal.GetAchieverInvitedPatrons(null, eventId);

                            Console.WriteLine("Current Unsaved Patrons Count = {0}", unsavedInvites.Count);
                            foreach (var invite in unsavedInvites)
                            {
                                Console.WriteLine("Player ID = {0}", invite.UniversalPlayerID);
                            }

                            Console.WriteLine("Current Saved Patrons Count = {0}", savedInvites.Count);
                            foreach (var invite in savedInvites)
                            {
                                Console.WriteLine("Player ID = {0}", invite.UniversalPlayerID);
                            }

                            Console.WriteLine("---------------------");
                            Console.WriteLine();

                            Console.WriteLine("Clearing List");
                            Console.WriteLine();

                            dal.ClearAchieverEventInvitedPatrons(eventId);

                            unsavedInvites = dal.GetAchieverInvitedPatronsUnsaved(null, eventId);
                            savedInvites = dal.GetAchieverInvitedPatrons(null, eventId);
                            var runs = dal.GetAchieverInvitedPatronsRun(eventId);

                            Console.WriteLine("Current Unsaved Patrons Count = {0}", unsavedInvites.Count);
                            foreach (var invite in unsavedInvites)
                            {
                                Console.WriteLine("Player ID = {0}", invite.UniversalPlayerID);
                            }

                            Console.WriteLine("Current Saved Patrons Count = {0}", savedInvites.Count);
                            foreach (var invite in savedInvites)
                            {
                                Console.WriteLine("Player ID = {0}", invite.UniversalPlayerID);
                            }

                            Console.WriteLine("Current Runs for Event Count = {0}", runs.Count);
                            foreach (var vrun in runs)
                            {
                                Console.WriteLine("RunID = {0}", vrun.ID);
                            }
                        }
                        break;
                    case ConsoleKey.P:
                        {
                            AchieverDAL dal = new AchieverDAL();
                            long eventId = 8;

                            Console.WriteLine("Clearing Periodic Configurations for Event {0}", eventId);
                            bool insert = dal.ClearAlternateAchieverEventConfig(eventId, null, true, false, false, false);
                            Console.WriteLine("Fixed Insert = {0}", insert);

                            insert = dal.ClearAlternateAchieverEventConfig(eventId, null, false, true, false, false);
                            Console.WriteLine("Daily Insert = {0}", insert);

                            insert = dal.ClearAlternateAchieverEventConfig(eventId, null, false, false, true, false);
                            Console.WriteLine("Weekly Insert = {0}", insert);

                            insert = dal.ClearAlternateAchieverEventConfig(eventId, null, false, false, false, true);
                            Console.WriteLine("Monthly Insert = {0}", insert);

                            Console.WriteLine("Done");
                        }
                        break;
                    case ConsoleKey.U:
                        ChoiceCreditRedemption();
                        break;
                    case ConsoleKey.M:
                        ShowMenu();
                        break;
                    case ConsoleKey.X:
                        done = true;
                        break;
                }
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("R:       GetRules");
            Console.WriteLine("D:       GetRuleDetails");
            Console.WriteLine("T:       GetTasks");
            Console.WriteLine("V:       GetVariables");
            Console.WriteLine("E:       GetEnumeratedOptions");
            Console.WriteLine("C:       Test Derived Category");
            Console.WriteLine("S:       Test Achiever Static Data");
            Console.WriteLine("L:       List Achievers");
            Console.WriteLine("G:       GetAchiever");
            Console.WriteLine("W:       SaveNewAchiever");
            Console.WriteLine("I:       Patron Invite Test");
            Console.WriteLine("P:       Clear Achiever Event");
            Console.WriteLine("U:       Choice Credit");
            Console.WriteLine();
            Console.WriteLine("M:       Show Menu");
            Console.WriteLine("X:       Exit");
        }

        public static void ChoiceCreditRedemption()
        {
            ChoiceCreditDAL ccDAL = new ChoiceCreditDAL();

            Console.WriteLine();

            Console.WriteLine("B: Get Player Choice Credit Balance");
            Console.WriteLine("L: List Activities");
            Console.WriteLine("R: Redeem Choice Credits");

            ConsoleKeyInfo key = Console.ReadKey();
            Console.WriteLine();

            switch (key.Key)
            {
                case ConsoleKey.B:
                    {
                        Console.Write("Univeral Player ID: ");
                        string upid = Console.ReadLine();
                    }
                    break;
                case ConsoleKey.L:
                    {
                        //Activities
                        Console.Write("Univeral Player ID: ");
                        string upid = Console.ReadLine();
                        Console.WriteLine("Retrieving Activities");
                        string CorpProp = string.Empty;
                        bool NineDigit = true;
                        var actList = ccDAL.GetAvailableChoiceCreditActivities(upid, CorpProp, NineDigit);
                        if (actList == null)
                        {
                            Console.WriteLine("Error retrieving list");
                        }
                        else if (actList.Count == 0)
                        {
                            Console.WriteLine("No activities returned");
                        }
                        else
                        {
                            foreach (var act in actList)
                            {
                                Console.WriteLine("(Activity)");
                                Console.WriteLine("ActivityID:       {0}", act.ActivityID);
                                Console.WriteLine("Name:             {0}", act.Name);
                                Console.WriteLine("TicketsAvailable: {0}", act.TicketsAvailable);
                                Console.WriteLine("ActivityDateTime: {0}", act.ActivityDateTime);
                                Console.WriteLine("Cost:             {0}", act.Cost);
                                Console.WriteLine("GroupCode:        {0}", act.GroupCode);
                                Console.WriteLine("GroupType:        {0}", act.GroupType);
                            }
                        }
                    }
                    break;
                case ConsoleKey.R:
                    {
                        Console.Write("ActivityID: ");
                        string actId = Console.ReadLine();
                        Console.Write("Ticket Count: ");
                        string amt = Console.ReadLine();
                        Console.Write("Univeral Player ID: ");
                        string upid = Console.ReadLine();
                        Console.Write("Group Code: ");
                        string groupCode = Console.ReadLine();
                        Console.Write("Group Type: ");
                        string groupType = Console.ReadLine();
                        Console.Write("User: ");
                        string user = Console.ReadLine();

                        bool result = false; // = ccDAL.RedeemActivityWithChoiceCredits(Convert.ToInt64(actId), Convert.ToInt32(amt), upid, groupCode, groupType, user, 10.0m);
                        if (!result)
                        {
                            Console.WriteLine("Redeem failed.");
                        }
                        else
                        {
                            Console.WriteLine("Redeem Succedded");
                        }
                    }
                    break;
            }
        }
    }


}
