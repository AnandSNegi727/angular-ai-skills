using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Rewards.Data.Achiever;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace ATI.Loyalty.Rewards.DAL
{
    /// <summary>
    /// 
    /// </summary>
    public class AchieverDAL
    {
        /// <summary>
        /// The database
        /// </summary>
        readonly Database db;
        /// <summary>
        /// The log dal
        /// </summary>
        readonly LogDAL _logDAL = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="AchieverDAL"/> class.
        /// </summary>
        public AchieverDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logDAL = new LogDAL();
        }

        /// <summary>
        /// Randoms the identifier.
        /// </summary>
        /// <returns></returns>
        public long RandomID()
        {
            TimeSpan diff = DateTime.Now.Subtract(DateTime.Now.Date);
            return diff.Ticks;
        }
        /// <summary>
        /// Creates the list.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="elements">The elements.</param>
        /// <returns></returns>
        //public static List<T> CreateList<T>(params T[] elements)
        //{
        //    return new List<T>(elements);
        //}

        #region Achiever
        /// <summary>
        /// News the event.
        /// </summary>
        /// <returns></returns>
        //public AVEvent NewEvent()
        //{
        //    AVEvent one = new AVEvent();
        //    one.Active = true;
        //    one.tmp = true;
        //    one.ID = RandomID();
        //    one.InvitedPatronsRun = new List<AVEventInvitedPatronsRun>();
        //    one.InvitedPatrons = new List<AVEventInvitedPatrons>();
        //    one.EventCriteriaList = new List<AVEventCriteria>();
        //    one.EventActionList = new List<AVEventAction>();
        //    one.EventScheduleType = EventScheduleType.Relative;
        //    one.EventScheduleFrequencyType = EventScheduleFrequencyType.Monthly;
        //    one.EventListType = EventListType.ParticipationOnly;
        //    return one;
        //}
        /// <summary>
        /// News the achiever.
        /// </summary>
        /// <returns></returns>
        public Achiever NewAchiever()
        {
            Achiever one = new Achiever();
            one.tmp = true;
            one.ID = RandomID();
            one.Name = "New";
            one.Description = "New Description";
            one.RedemptionExpirationPeriodType = 1;
            one.RedemptionExpirationPeriod = 1;
            one.PreventAwardOnTierChange = true;
            one.Redemption = 1;
            one.Status = 2;
            one.AchieverCriteriaList = new List<AVAchieverCriteria>();
            one.AVEvents = new List<AVEvent>();
            return one;
        }

        /// <summary>
        /// Lists the achievers.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns></returns>
        //public List<Achiever> ListAchievers(long? status)
        //{
        //    List<Achiever> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_Achiever_Get);

        //        if (status.HasValue)
        //        {
        //            db.AddInParameter(cmd, "@AchieverStatusID", DbType.Int64, status.Value);
        //        }

        //        result = new List<Achiever>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new Achiever();
        //                ReadAchiever(reader, data);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Gets the achiever.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        //public Achiever GetAchiever(long ID)
        //{
        //    Achiever result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_Achiever_Get);

        //        db.AddInParameter(cmd, "@ID", DbType.Int64, ID);

        //        result = new Achiever();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                ReadAchiever(reader, result);
        //            }
        //        }

        //        //Read Sub-Objects
        //        result.AchieverCriteriaList = GetAchieverCriteria(ID);
        //        result.AVEvents = GetAchieverEvents(ID);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "GetAchiever", ex);
        //        throw ;
        //    }

        //    result.MarkCommitted();
        //    return result;
        //}

        /// <summary>
        /// Saves the achiever.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        //public Achiever SaveAchiever(Achiever one)
        //{
        //    IDbConnection connection = null;

        //    try
        //    {
        //        connection = db.CreateConnection();
        //        connection.Open();
        //        System.Data.Common.DbTransaction transaction = connection.BeginTransaction() as System.Data.Common.DbTransaction;

        //        try
        //        {
        //            InsertOrUpdateAchiever(one, transaction);

        //            //After successful save go back and mark tmp Items
        //            one.MarkCommitted();
        //            transaction.Commit();

        //            return one;
        //        }
        //        catch (Exception ex)
        //        {                 

        //            if (transaction != null)
        //            {
        //                transaction.Rollback();
        //            }
        //            _logDAL.InsertLog("AchieverDAL", "SaveAchiever", ex);
        //            throw ;
        //        }
        //        finally
        //        {
        //            if (transaction != null)
        //            {
        //                transaction.Dispose();
        //            }
                    
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception
        //        _logDAL.InsertLog("AchieverDAL", "SaveAchiever", ex);
        //        throw ;
        //    }
        //    finally
        //    {
        //        if (connection != null)
        //        {
        //            connection.Close();
        //        }
        //    }           
        //}

        /// <summary>
        /// Reads the achiever.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        //private void ReadAchiever(IDataReader reader, Achiever data)
        //{
        //    data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //    data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //    data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //    data.Status = SafeDataUtil.SafeLong(reader["AchieverStatusID"]);
        //    data.FromDate = SafeDataUtil.SafeDateTime(reader["FromDate"]);
        //    data.ToDate = SafeDataUtil.SafeDateTime(reader["ToDate"]);
        //    data.Redemption = SafeDataUtil.SafeLong(reader["AchieverRedemptionTypeID"]);
        //    data.RedemptionExpirationPeriod = SafeDataUtil.SafeInt(reader["AchieverRedemptionExpirationPeriod"]);
        //    data.RedemptionExpirationPeriodType = SafeDataUtil.SafeLong(reader["AchieverRedemptionExpirationPeriodTypeID"]);
        //    data.ShowAtKiosk = SafeDataUtil.SafeBool(reader["ShowAtKiosk"]);
        //    data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //    data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //    data.PreventAwardOnTierChange = SafeDataUtil.SafeBool(reader["PreventAwardOnTierChange"]);
        //}

        /// <summary>
        /// Inserts the or update achiever.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        //private void InsertOrUpdateAchiever(Achiever data, DbTransaction transaction)
        //{
        //    try
        //    {
        //        if (data.tmp || data.update)
        //        {
        //            string sproc = null;

        //            if (data.tmp)
        //            {
        //                //sproc = DBCommands.usp_UC_AV_Achiever_Insert;
        //            }
        //            else
        //            {
        //                sproc = DBCommands.usp_UC_AV_Achiever_Update;
        //            }

        //            var cmd = db.GetStoredProcCommand(sproc);

        //            //If update provide ID
        //            if (!data.tmp)
        //            {
        //                db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //            }

        //            //Data Parameters
        //            db.AddInParameter(cmd, "@Name", DbType.String, data.Name);
        //            db.AddInParameter(cmd, "@Description", DbType.String, data.Description);
        //            db.AddInParameter(cmd, "@AchieverStatusID", DbType.Int64, data.Status);
        //            db.AddInParameter(cmd, "@FromDate", DbType.DateTime, data.FromDate);
        //            db.AddInParameter(cmd, "@ToDate", DbType.DateTime, data.ToDate);
        //            db.AddInParameter(cmd, "@AchieverRedemptionTypeID", DbType.Int64, data.Redemption);
        //            db.AddInParameter(cmd, "@AchieverRedemptionExpirationPeriod", DbType.Int32, data.RedemptionExpirationPeriod);
        //            db.AddInParameter(cmd, "@AchieverRedemptionExpirationPeriodTypeID", DbType.Int64, data.RedemptionExpirationPeriodType);
        //            db.AddInParameter(cmd, "@ShowAtKiosk", DbType.Boolean, data.ShowAtKiosk);
        //            db.AddInParameter(cmd, "@Active", DbType.Boolean, true);
        //            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);
        //            db.AddInParameter(cmd, "@PreventAwardOnTierChange", DbType.String, data.PreventAwardOnTierChange);

        //            using (var reader = db.ExecuteReader(cmd, transaction))
        //            {
        //                while (reader.Read())
        //                {
        //                    ReadAchiever(reader, data);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception
        //        _logDAL.InsertLog("AchieverDAL", "InsertOrUpdateAchiever", ex);
        //        throw ; //Make sure transaction is rolled back.
        //    }

        //    //Save Sub-Objects
        //    SaveSubObjects(data, transaction);
        //}


        /// <summary>
        /// Saves the sub objects.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        //private void SaveSubObjects(Achiever data, DbTransaction transaction)
        //{
        //    //if (data.AchieverCriteriaList != null)
        //    //{
        //    //    foreach (var criteria in data.AchieverCriteriaList)
        //    //    {
        //    //        criteria.AchieverID = data.ID;
        //    //        InsertOrUpdateAchieverCriteria(criteria, transaction);
        //    //    }
        //    //}

        //    if (data.AVEvents != null)
        //    {
        //        foreach (var avevent in data.AVEvents)
        //        {
        //            avevent.AchieverID = data.ID;
        //            InsertOrUpdateAchieverEvent(avevent, transaction);
        //        }
        //    }
        //}
        /// <summary>
        /// Gets the achiever criteria.
        /// </summary>
        /// <param name="AchieverID">The achiever identifier.</param>
        /// <returns></returns>
        //private List<AVAchieverCriteria> GetAchieverCriteria(long AchieverID)
        //{
        //    List<AVAchieverCriteria> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverCriteria_Get);
        //        db.AddInParameter(cmd, "@AchieverID", DbType.Int64, AchieverID);

        //        result = new List<AVAchieverCriteria>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVAchieverCriteria data = new AVAchieverCriteria();
        //                ReadAchieverCriteria(reader, data);

        //                data.tmp = false;
        //                result.Add(data);
        //            }
        //        }

        //        //Read In Criteria And Criteria Type
        //        foreach (var data in result)
        //        {
        //            var criteriaList = GetAVCriteria(data.CriteriaID, null);

        //            if (criteriaList == null || criteriaList.Count == 0)
        //            {
        //                _logDAL.InsertLog(LogType.Info, "AchieverDAL", "GetAchieverCriteria", "Failed to retrieve criteria for AVAchieverCriteria object");
        //                break ;
        //            }

        //            data.Criteria = criteriaList[0];

        //            var criteriaTypeList = GetAVCriteriaType(data.Criteria.CriteriaTypeID);

        //            if (criteriaTypeList == null || criteriaTypeList.Count == 0)
        //            {
        //                _logDAL.InsertLog(LogType.Info, "AchieverDAL", "GetAchieverCriteria", "Failed to retrieve criteria type for AVAchieverCriteria object");
        //                break;                       
        //            }

        //            data.CriteriaType = criteriaTypeList[0];
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception
        //        _logDAL.InsertLog("AchieverDAL", "GetAchieverCriteria", ex);
        //        throw ;
        //    }

        //    return result;
        //}

        /// <summary>
        /// Reads the achiever criteria.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        //private void ReadAchieverCriteria(IDataReader reader, AVAchieverCriteria data)
        //{
        //    data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //    data.AchieverID = SafeDataUtil.SafeLong(reader["AchieverID"]);
        //    data.CriteriaID = SafeDataUtil.SafeLong(reader["CriteriaID"]);
        //    data.CriteriaValue = SafeDataUtil.SafeString(reader["CriteriaValue"]);
        //    data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //    data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //}

        /// <summary>
        /// Inserts the or update achiever criteria.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        //void InsertOrUpdateAchieverCriteria(AVAchieverCriteria data, DbTransaction transaction)
        //{
        //    try
        //    {
        //        if (data.tmp && !data.Active)
        //        {
        //            return; //Deleted before initial save, ignore.
        //        }

        //        if (data.tmp || data.update)
        //        {
        //            string sproc = null;

        //            if (data.tmp)
        //            {
        //                sproc = DBCommands.usp_UC_AV_AchieverCriteria_Insert;
        //            }
        //            else
        //            {
        //                sproc = DBCommands.usp_UC_AV_AchieverCriteria_Update;
        //            }

        //            var cmd = db.GetStoredProcCommand(sproc);

        //            //If update provide ID
        //            if (!data.tmp)
        //            {
        //                db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //            }

        //            //Data Parameters
        //            db.AddInParameter(cmd, "@AchieverID", DbType.Int64, data.AchieverID);
        //            db.AddInParameter(cmd, "@CriteriaID", DbType.Int64, data.CriteriaID);
        //            db.AddInParameter(cmd, "@CriteriaValue", DbType.String, data.CriteriaValue);
        //            db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);
        //            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);

        //            using (var reader = db.ExecuteReader(cmd, transaction))
        //            {
        //                while (reader.Read())
        //                {
        //                    ReadAchieverCriteria(reader, data);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception
        //        _logDAL.InsertLog("AchieverDAL", "InsertOrUpdateAchieverCriteria", ex);
        //        throw ;
        //    }
        //}

        /// <summary>
        /// Gets the achiever events.
        /// </summary>
        /// <param name="AchieverID">The achiever identifier.</param>
        /// <returns></returns>
        //private List<AVEvent> GetAchieverEvents(long AchieverID)
        //{
        //    List<AVEvent> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEvents_Get);
        //        db.AddInParameter(cmd, "@AchieverID", DbType.Int64, AchieverID);

        //        result = new List<AVEvent>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEvent data = new AVEvent();
        //                ReadAchieverEvent(reader, data);

        //                data.tmp = false;
        //                result.Add(data);
        //            }
        //        }

        //        //Get Invited Patron Counts
        //        foreach (var data in result)
        //        {
        //            cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEvents_GetInvitedPatronCounts);
        //            db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, data.ID);

        //            using (var reader = db.ExecuteReader(cmd))
        //            {
        //                while (reader.Read())
        //                {
        //                    data.WhiteListedPlayerCount = SafeDataUtil.SafeInt(reader["WhiteListCount"]);
        //                    data.BlackListedPlayerCount = SafeDataUtil.SafeInt(reader["BlackListCount"]);
        //                }
        //            }
        //        }

        //        //Read In Child Objects
        //        foreach (var data in result)
        //        {
        //            data.InvitedPatrons = new List<AVEventInvitedPatrons>(); //Empty list for now
        //            data.InvitedPatronsRun = new List<AVEventInvitedPatronsRun>(); //Empty list for now

        //            data.EventFixedConfig = GetAchieverEventFixedConfig(data.ID);
        //            data.EventRelativeDailyConfig = GetAchieverEventRelativeDailyConfig(data.ID);
        //            data.EventRelativeWeeklyConfig = GetAchieverEventRelativeWeeklyConfig(data.ID);
        //            data.EventRelativeMonthlyConfig = GetAchieverEventRelativeMonthlyConfig(data.ID);
        //            data.EventCriteriaList = GetAchieverEventCriteria(data.ID);
        //            data.EventActionList = GetAchieverEventActions(data.ID);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "GetAchieverEvents", ex);
        //        throw ;
        //    }

        //    return result;
        //}

        /// <summary>
        /// Reads the achiever event.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        //private void ReadAchieverEvent(IDataReader reader, AVEvent data)
        //{
        //    data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //    data.AchieverID = SafeDataUtil.SafeLong(reader["AchieverID"]);
        //    data.Name = SafeDataUtil.SafeString(reader["EventName"]);
        //    data.Description = SafeDataUtil.SafeString(reader["EventDescription"]);
        //    data.EventScheduleType = (EventScheduleType)Enum.ToObject(typeof(EventScheduleType), SafeDataUtil.SafeLong(reader["ScheduleTypeID"]));
        //    data.EventScheduleFrequencyType = (EventScheduleFrequencyType)Enum.ToObject(typeof(EventScheduleFrequencyType), SafeDataUtil.SafeLong(reader["ScheduleFrequencyID"]));
        //    data.ListExists = SafeDataUtil.SafeBool(reader["ListExists"]);
        //    data.EventListType = (EventListType)Enum.ToObject(typeof(EventListType), SafeDataUtil.SafeLong(reader["ListType"]));
        //    data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //    data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //}

        /// <summary>
        /// Inserts the or update achiever event.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        //void InsertOrUpdateAchieverEvent(AVEvent data, DbTransaction transaction)
        //{
        //    try
        //    {
        //        if (data.tmp && !data.Active)
        //        {
        //            return; //Deleted before initial save, ignore.
        //        }

        //        if (data.tmp || data.update)
        //        {
        //            string sproc = null;

        //            if (data.tmp)
        //            {
        //                sproc = DBCommands.usp_UC_AV_AchieverEvents_Insert;
        //            }
        //            else
        //            {
        //                sproc = DBCommands.usp_UC_AV_AchieverEvents_Update;
        //            }

        //            var cmd = db.GetStoredProcCommand(sproc);

        //            //If update provide ID
        //            if (!data.tmp)
        //            {
        //                db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //            }

        //            //Data Parameters
        //            db.AddInParameter(cmd, "@AchieverID", DbType.Int64, data.AchieverID);
        //            db.AddInParameter(cmd, "@EventName", DbType.String, data.Name);
        //            db.AddInParameter(cmd, "@EventDescription", DbType.String, data.Description);
        //            db.AddInParameter(cmd, "@ScheduleTypeID", DbType.Int64, (long)data.EventScheduleType);
        //            db.AddInParameter(cmd, "@ScheduleFrequencyID", DbType.Int64, (long)data.EventScheduleFrequencyType);
        //            db.AddInParameter(cmd, "@ListExists", DbType.Boolean, data.ListExists);
        //            db.AddInParameter(cmd, "@ListType", DbType.Int64, (long)data.EventListType);
        //            db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);
        //            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);

        //            using (var reader = db.ExecuteReader(cmd, transaction))
        //            {
        //                while (reader.Read())
        //                {
        //                    ReadAchieverEvent(reader, data);
        //                }
        //            }
        //        }

        //        //Insert / Update Child Objects
        //        if (data.EventFixedConfig != null)
        //        {
        //            data.EventFixedConfig.EventID = data.ID;
        //            InsertOrUpdateAchieverEventFixedConfig(data.EventFixedConfig, transaction, data.tmp);
        //        }

        //        if (data.EventRelativeDailyConfig != null)
        //        {
        //            data.EventRelativeDailyConfig.EventID = data.ID;
        //            InsertOrUpdateAchieverEventRelativeDailyConfig(data.EventRelativeDailyConfig, transaction, data.tmp);
        //        }

        //        if (data.EventRelativeWeeklyConfig != null)
        //        {
        //            data.EventRelativeWeeklyConfig.EventID = data.ID;
        //            InsertOrUpdateAchieverEventRelativeWeeklyConfig(data.EventRelativeWeeklyConfig, transaction, data.tmp);
        //        }

        //        if (data.EventRelativeMonthlyConfig != null)
        //        {
        //            data.EventRelativeMonthlyConfig.EventID = data.ID;
        //            InsertOrUpdateAchieverEventRelativeMonthlyConfig(data.EventRelativeMonthlyConfig, transaction, data.tmp);
        //        }

        //        if (data.EventCriteriaList != null)
        //        {
        //            foreach (var criteria in data.EventCriteriaList)
        //            {
        //                criteria.EventID = data.ID;
        //                InsertOrUpdateAchieverEventCriteria(criteria, transaction);
        //            }
        //        }

        //        if (data.EventActionList != null)
        //        {
        //            foreach (var action in data.EventActionList)
        //            {
        //                if (action.ActionType == EventActionType.IssuePrize)
        //                {
        //                    action.ActionPrize.EventID = data.ID;
        //                    action.ActionPrize.Active = action.Active;
        //                }
        //                if (action.ActionType == EventActionType.SendMessage)
        //                {
        //                    action.ActionEmail.EventID = data.ID;
        //                    action.ActionEmail.Active = action.Active;
        //                }

        //                InsertOrUpdateAchieverEventAction(action, transaction);
        //            }
        //        }

        //        if (data.InvitedPatronsRun != null)
        //        {
        //            foreach (var invitedPatronRun in data.InvitedPatronsRun)
        //            {
        //                CompleteAchieverEventInvitedPatronsRun(invitedPatronRun.ID);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "InsertOrUpdateAchieverEvent", ex);
        //        throw ; 
        //    }
        //}





        /// <summary>
        /// Clears the alternate achiever event configuration.
        /// </summary>
        /// <param name="AchieverEventID">The achiever event identifier.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="isFixed">if set to <c>true</c> [is fixed].</param>
        /// <param name="isDaily">if set to <c>true</c> [is daily].</param>
        /// <param name="isWeekly">if set to <c>true</c> [is weekly].</param>
        /// <param name="isMonthly">if set to <c>true</c> [is monthly].</param>
        /// <returns></returns>
        //public bool ClearAlternateAchieverEventConfig(long AchieverEventID, DbTransaction transaction, bool isFixed, bool isDaily, bool isWeekly, bool isMonthly)
        //{
        //    bool needsInsert = false;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventClearPeriodConfig);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, AchieverEventID);
        //        db.AddInParameter(cmd, "@IsFixed", DbType.Boolean, isFixed);
        //        db.AddInParameter(cmd, "@IsDaily", DbType.Boolean, isDaily);
        //        db.AddInParameter(cmd, "@IsWeekly", DbType.Boolean, isWeekly);
        //        db.AddInParameter(cmd, "@IsMonthly", DbType.Boolean, isMonthly);

        //        using (var reader = db.ExecuteReader(cmd, transaction))
        //        {
        //            while (reader.Read())
        //            {
        //                needsInsert = SafeDataUtil.SafeBool(reader["NeedsInsert"]);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "ClearAlternateAchieverEventConfig", ex);
        //        throw ;
        //    }

        //    return needsInsert;
        //}

        /// <summary>
        /// Gets the achiever event fixed configuration.
        /// </summary>
        /// <param name="EventID">The event identifier.</param>
        /// <returns></returns>
        //private AVEventFixedConfig GetAchieverEventFixedConfig(long EventID)
        //{
        //    AVEventFixedConfig result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventFixedConfig_Get);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, EventID);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = new AVEventFixedConfig();

        //                ReadAchieverEventFixedConfig(reader, result);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "GetAchieverEventFixedConfig", ex);
        //        throw ;
        //    }

        //    return result;
        //}

        /// <summary>
        /// Reads the achiever event fixed configuration.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        private void ReadAchieverEventFixedConfig(IDataReader reader, AVEventFixedConfig data)
        {
            data.ID = SafeDataUtil.SafeLong(reader["ID"]);
            data.EventID = SafeDataUtil.SafeLong(reader["AchieverEventID"]);
            data.FromDate = SafeDataUtil.SafeDateTime(reader["FromDate"]);
            data.ToDate = SafeDataUtil.SafeDateTime(reader["ToDate"]);
            data.Active = SafeDataUtil.SafeBool(reader["Active"]);
            data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        }

        /// <summary>
        /// Inserts the or update achiever event fixed configuration.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="insert">if set to <c>true</c> [insert].</param>
        //void InsertOrUpdateAchieverEventFixedConfig(AVEventFixedConfig data, DbTransaction transaction, bool insert)
        //{
        //    try
        //    {
        //        //Clear active flags of alternative config types in the DB and return if a new config entry is needed
        //        //for this type.
        //        insert = ClearAlternateAchieverEventConfig(data.EventID, transaction, true, false, false, false);

        //        string sproc = null;

        //        if (insert)
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventFixedConfig_Insert;
        //        }
        //        else
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventFixedConfig_Update;
        //        }

        //        var cmd = db.GetStoredProcCommand(sproc);

        //        //If update provide ID
        //        if (!insert)
        //        {
        //            db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //        }

        //        //Data Parameters
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, data.EventID);
        //        db.AddInParameter(cmd, "@FromDate", DbType.DateTime, data.FromDate);
        //        db.AddInParameter(cmd, "@ToDate", DbType.DateTime, data.ToDate);
        //        db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);
        //        db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);

        //        using (var reader = db.ExecuteReader(cmd, transaction))
        //        {
        //            while (reader.Read())
        //            {
        //                ReadAchieverEventFixedConfig(reader, data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "InsertOrUpdateAchieverEventFixedConfig", ex);
        //        throw ; 
        //    }
        //}




        /// <summary>
        /// Gets the achiever event relative daily configuration.
        /// </summary>
        /// <param name="EventID">The event identifier.</param>
        /// <returns></returns>
        //private AVEventRelativeDailyConfig GetAchieverEventRelativeDailyConfig(long EventID)
        //{
        //    AVEventRelativeDailyConfig result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventRelativeDailyConfig_Get);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, EventID);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = new AVEventRelativeDailyConfig();

        //                ReadAchieverEventRelativeDailyConfig(reader, result);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "GetAchieverEventRelativeDailyConfig", ex);
        //        throw ;
        //    }

        //    return result;
        //}

        /// <summary>
        /// Reads the achiever event relative daily configuration.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        //private void ReadAchieverEventRelativeDailyConfig(IDataReader reader, AVEventRelativeDailyConfig data)
        //{
        //    data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //    data.EventID = SafeDataUtil.SafeLong(reader["AchieverEventID"]);
        //    data.PeriodCount = SafeDataUtil.SafeLong(reader["PeriodCount"]);
        //    data.FromTime = SafeDataUtil.SafeTime(reader["FromTime"]);
        //    data.ToTime = SafeDataUtil.SafeTime(reader["ToTime"]);
        //    data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //    data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //}

        /// <summary>
        /// Inserts the or update achiever event relative daily configuration.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="insert">if set to <c>true</c> [insert].</param>
        //void InsertOrUpdateAchieverEventRelativeDailyConfig(AVEventRelativeDailyConfig data, DbTransaction transaction, bool insert)
        //{
        //    try
        //    {
        //        //Clear active flags of alternative config types in the DB and return if a new config entry is needed
        //        //for this type.
        //        insert = ClearAlternateAchieverEventConfig(data.EventID, transaction, false, true, false, false);

        //        string sproc = null;

        //        if (insert)
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventRelativeDailyConfig_Insert;
        //        }
        //        else
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventRelativeDailyConfig_Update;
        //        }

        //        var cmd = db.GetStoredProcCommand(sproc);

        //        //If update provide ID
        //        if (!insert)
        //        {
        //            db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //        }

        //        //Data Parameters
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, data.EventID);
        //        db.AddInParameter(cmd, "@PeriodCount", DbType.Int64, data.PeriodCount);
        //        //Timespan needs to be converted to DateTime, only the time compnent will be used. Has to be a date later than 1753 so "Now" is used.
        //        db.AddInParameter(cmd, "@FromTime", DbType.DateTime, DateTime.Now.Date.Add(data.FromTime));
        //        db.AddInParameter(cmd, "@ToTime", DbType.DateTime, DateTime.Now.Date.Add(data.ToTime));
        //        db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);
        //        db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);

        //        using (var reader = db.ExecuteReader(cmd, transaction))
        //        {
        //            while (reader.Read())
        //            {
        //                ReadAchieverEventRelativeDailyConfig(reader, data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "InsertOrUpdateAchieverEventRelativeDailyConfig", ex);
        //        throw ; 
        //    }
        //}



        /// <summary>
        /// Gets the achiever event relative weekly configuration.
        /// </summary>
        /// <param name="EventID">The event identifier.</param>
        /// <returns></returns>
        //private AVEventRelativeWeeklyConfig GetAchieverEventRelativeWeeklyConfig(long EventID)
        //{
        //    AVEventRelativeWeeklyConfig result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventRelativeWeeklyConfig_Get);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, EventID);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = new AVEventRelativeWeeklyConfig();

        //                ReadAchieverEventRelativeWeeklyConfig(reader, result);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "GetAchieverEventRelativeWeeklyConfig", ex);
        //        throw ;
        //    }

        //    return result;
        //}

        /// <summary>
        /// Reads the achiever event relative weekly configuration.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        //private void ReadAchieverEventRelativeWeeklyConfig(IDataReader reader, AVEventRelativeWeeklyConfig data)
        //{
        //    data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //    data.EventID = SafeDataUtil.SafeLong(reader["AchieverEventID"]);
        //    data.PeriodCount = SafeDataUtil.SafeLong(reader["PeriodCount"]);
        //    data.Monday = SafeDataUtil.SafeBool(reader["Monday"]);
        //    data.Tuesday = SafeDataUtil.SafeBool(reader["Tuesday"]);
        //    data.Wednesday = SafeDataUtil.SafeBool(reader["Wednesday"]);
        //    data.Thursday = SafeDataUtil.SafeBool(reader["Thursday"]);
        //    data.Friday = SafeDataUtil.SafeBool(reader["Friday"]);
        //    data.Saturday = SafeDataUtil.SafeBool(reader["Saturday"]);
        //    data.Sunday = SafeDataUtil.SafeBool(reader["Sunday"]);
        //    data.FromTime = SafeDataUtil.SafeTime(reader["FromTime"]);
        //    data.ToTime = SafeDataUtil.SafeTime(reader["ToTime"]);
        //    data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //    data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //}

        /// <summary>
        /// Inserts the or update achiever event relative weekly configuration.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="insert">if set to <c>true</c> [insert].</param>
        //void InsertOrUpdateAchieverEventRelativeWeeklyConfig(AVEventRelativeWeeklyConfig data, DbTransaction transaction, bool insert)
        //{
        //    try
        //    {
        //        //Clear active flags of alternative config types in the DB and return if a new config entry is needed
        //        //for this type.
        //        insert = ClearAlternateAchieverEventConfig(data.EventID, transaction, false, false, true, false);

        //        string sproc = null;

        //        if (insert)
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventRelativeWeeklyConfig_Insert;
        //        }
        //        else
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventRelativeWeeklyConfig_Update;
        //        }

        //        var cmd = db.GetStoredProcCommand(sproc);

        //        //If update provide ID
        //        if (!insert)
        //        {
        //            db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //        }

        //        //Data Parameters
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, data.EventID);
        //        db.AddInParameter(cmd, "@PeriodCount", DbType.Int64, data.PeriodCount);
        //        db.AddInParameter(cmd, "@Monday", DbType.Boolean, data.Monday);
        //        db.AddInParameter(cmd, "@Tuesday", DbType.Boolean, data.Tuesday);
        //        db.AddInParameter(cmd, "@Wednesday", DbType.Boolean, data.Wednesday);
        //        db.AddInParameter(cmd, "@Thursday", DbType.Boolean, data.Thursday);
        //        db.AddInParameter(cmd, "@Friday", DbType.Boolean, data.Friday);
        //        db.AddInParameter(cmd, "@Saturday", DbType.Boolean, data.Saturday);
        //        db.AddInParameter(cmd, "@Sunday", DbType.Boolean, data.Sunday);
        //        db.AddInParameter(cmd, "@FromTime", DbType.DateTime, DateTime.Now.Date.Add(data.FromTime));
        //        db.AddInParameter(cmd, "@ToTime", DbType.DateTime, DateTime.Now.Date.Add(data.ToTime));
        //        db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);
        //        db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);

        //        using (var reader = db.ExecuteReader(cmd, transaction))
        //        {
        //            while (reader.Read())
        //            {
        //                ReadAchieverEventRelativeWeeklyConfig(reader, data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "InsertOrUpdateAchieverEventRelativeWeeklyConfig", ex);
        //        throw;
        //    }
        //}







        /// <summary>
        /// Gets the achiever event relative monthly configuration.
        /// </summary>
        /// <param name="EventID">The event identifier.</param>
        /// <returns></returns>
        //private AVEventRelativeMonthlyConfig GetAchieverEventRelativeMonthlyConfig(long EventID)
        //{
        //    AVEventRelativeMonthlyConfig result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventRelativeMonthlyConfig_Get);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, EventID);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = new AVEventRelativeMonthlyConfig();

        //                ReadAchieverEventRelativeMonthlyConfig(reader, result);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex;
        //    }

        //    return result;
        //}

        /// <summary>
        /// Reads the achiever event relative monthly configuration.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        private void ReadAchieverEventRelativeMonthlyConfig(IDataReader reader, AVEventRelativeMonthlyConfig data)
        {
            data.ID = SafeDataUtil.SafeLong(reader["ID"]);
            data.EventID = SafeDataUtil.SafeLong(reader["AchieverEventID"]);
            data.PeriodCount = SafeDataUtil.SafeLong(reader["PeriodCount"]);
            data.FromTime = SafeDataUtil.SafeTime(reader["FromTime"]);
            data.ToTime = SafeDataUtil.SafeTime(reader["ToTime"]);
            data.EachSelected = SafeDataUtil.SafeBool(reader["EachSelected"]);
            data.EachdayNumber = SafeDataUtil.SafeLong(reader["EachDayNumber"]);
            data.EveryOrderTypeID = SafeDataUtil.SafeLong(reader["EveryOrderTypeID"]);
            data.EveryDayTypeID = SafeDataUtil.SafeLong(reader["EveryDayTypeID"]);
            data.AnchorMonthID = SafeDataUtil.SafeLong(reader["AnchorMonthID"]);
            data.Active = SafeDataUtil.SafeBool(reader["Active"]);
            data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        }

        /// <summary>
        /// Inserts the or update achiever event relative monthly configuration.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="insert">if set to <c>true</c> [insert].</param>
        //void InsertOrUpdateAchieverEventRelativeMonthlyConfig(AVEventRelativeMonthlyConfig data, DbTransaction transaction, bool insert)
        //{
        //    try
        //    {
        //        //Clear active flags of alternative config types in the DB and return if a new config entry is needed
        //        //for this type.
        //        insert = ClearAlternateAchieverEventConfig(data.EventID, transaction, false, false, false, true);

        //        string sproc = null;

        //        if (insert)
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventRelativeMonthlyConfig_Insert;
        //        }
        //        else
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventRelativeMonthlyConfig_Update;
        //        }

        //        var cmd = db.GetStoredProcCommand(sproc);

        //        //If update provide ID
        //        if (!insert)
        //        {
        //            db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //        }

        //        //Data Parameters
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, data.EventID);
        //        db.AddInParameter(cmd, "@PeriodCount", DbType.Int64, data.PeriodCount);
        //        db.AddInParameter(cmd, "@FromTime", DbType.DateTime, DateTime.Now.Date.Add(data.FromTime));
        //        db.AddInParameter(cmd, "@ToTime", DbType.DateTime, DateTime.Now.Date.Add(data.ToTime));
        //        db.AddInParameter(cmd, "@EachSelected", DbType.Boolean, data.EachSelected);
        //        db.AddInParameter(cmd, "@EachDayNumber", DbType.Int64, data.EachdayNumber);
        //        db.AddInParameter(cmd, "@EveryOrderTypeID", DbType.Int64, data.EveryOrderTypeID);
        //        db.AddInParameter(cmd, "@EveryDayTypeID", DbType.Int64, data.EveryDayTypeID);
        //        db.AddInParameter(cmd, "@AnchorMonthID", DbType.Int64, data.AnchorMonthID);
        //        db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);
        //        db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);

        //        using (var reader = db.ExecuteReader(cmd, transaction))
        //        {
        //            while (reader.Read())
        //            {
        //                ReadAchieverEventRelativeMonthlyConfig(reader, data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex; //Make sure transaction is rolled back.
        //    }
        //}




        /// <summary>
        /// Gets the achiever event criteria.
        /// </summary>
        /// <param name="EventID">The event identifier.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception">
        /// Failed to retrieve criteria for AVAchieverEventCriteria object
        /// or
        /// Failed to retrieve criteria type for AVAchieverEventCriteria object
        /// </exception>
        //private List<AVEventCriteria> GetAchieverEventCriteria(long EventID)
        //{
        //    List<AVEventCriteria> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventCriteria_Get);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, EventID);

        //        result = new List<AVEventCriteria>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEventCriteria data = new AVEventCriteria();
        //                ReadAchieverEventCriteria(reader, data);

        //                data.tmp = false;
        //                result.Add(data);
        //            }
        //        }

        //        //Read In Criteria And Criteria Type
        //        foreach (var data in result)
        //        {
        //            var criteriaList = GetAVCriteria(data.CriteriaID, null);

        //            if (criteriaList == null || criteriaList.Count == 0)
        //            {
        //                throw new Exception("Failed to retrieve criteria for AVAchieverEventCriteria object");
        //            }

        //            data.Criteria = criteriaList[0];

        //            var criteriaTypeList = GetAVCriteriaType(data.Criteria.CriteriaTypeID);

        //            if (criteriaTypeList == null || criteriaTypeList.Count == 0)
        //            {
        //                throw new Exception("Failed to retrieve criteria type for AVAchieverEventCriteria object");
        //            }

        //            data.CriteriaType = criteriaTypeList[0];
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex;
        //    }

        //    return result;
        //}

        /// <summary>
        /// Reads the achiever event criteria.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        //private void ReadAchieverEventCriteria(IDataReader reader, AVEventCriteria data)
        //{
        //    data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //    data.EventID = SafeDataUtil.SafeLong(reader["AchieverEventID"]);
        //    data.CriteriaID = SafeDataUtil.SafeLong(reader["CriteriaID"]);
        //    data.CriteriaValue = SafeDataUtil.SafeString(reader["CriteriaValue"]);
        //    data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //    data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //}

        /// <summary>
        /// Inserts the or update achiever event criteria.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        //void InsertOrUpdateAchieverEventCriteria(AVEventCriteria data, DbTransaction transaction)
        //{
        //    try
        //    {
        //        if (data.tmp && !data.Active)
        //        {
        //            return; //Deleted before initial save, ignore.
        //        }

        //        if (data.tmp || data.update)
        //        {
        //            string sproc = null;

        //            if (data.tmp)
        //            {
        //                sproc = DBCommands.usp_UC_AV_AchieverEventCriteria_Insert;
        //            }
        //            else
        //            {
        //                sproc = DBCommands.usp_UC_AV_AchieverEventCriteria_Update;
        //            }

        //            var cmd = db.GetStoredProcCommand(sproc);

        //            //If update provide ID
        //            if (!data.tmp)
        //            {
        //                db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //            }

        //            //Data Parameters
        //            db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, data.EventID);
        //            db.AddInParameter(cmd, "@CriteriaID", DbType.Int64, data.CriteriaID);
        //            db.AddInParameter(cmd, "@CriteriaValue", DbType.String, data.CriteriaValue);
        //            db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);
        //            db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);

        //            using (var reader = db.ExecuteReader(cmd, transaction))
        //            {
        //                while (reader.Read())
        //                {
        //                    ReadAchieverEventCriteria(reader, data);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex; //Make sure transaction is rolled back.
        //    }
        //}

        /// <summary>
        /// Gets the achiever event actions.
        /// </summary>
        /// <param name="EventID">The event identifier.</param>
        /// <returns></returns>
        //private List<AVEventAction> GetAchieverEventActions(long EventID)
        //{
        //    List<AVEventAction> result = null;

        //    try
        //    {
        //        result = new List<AVEventAction>();

        //        //Get Prize Actions
        //        GetAchieverEventPrizes(result, EventID);

        //        //Get Message Actions
        //        GetAchieverEventMessageTemplates(result, EventID);
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex;
        //    }

        //    //Assign IDs because there may be a conflict between the ID of a Message Template and Prize
        //    int i = 1;
        //    foreach (var item in result)
        //    {
        //        item.ID = i++;
        //    }

        //    return result;
        //}

        /// <summary>
        /// Inserts the or update achiever event action.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        //void InsertOrUpdateAchieverEventAction(AVEventAction data, DbTransaction transaction)
        //{
        //    try
        //    {
        //        if (data.tmp && !data.Active)
        //        {
        //            return; //Deleted before initial save, ignore.
        //        }

        //        if (data.tmp || data.update)
        //        {
        //            if (data.ActionType == EventActionType.IssuePrize)
        //            {
        //                InsertOrUpdateAchieverEventPrize(data.ActionPrize, transaction, data.tmp);
        //                //data.ID = data.ActionPrize.ID;
        //                data.Active = data.ActionPrize.Active;
        //            }

        //            if (data.ActionType == EventActionType.SendMessage)
        //            {
        //                InsertOrUpdateAchieverEventMessageTemplates(data.ActionEmail, transaction, data.tmp);
        //                //data.ID = data.ActionEmail.ID;
        //                data.Active = data.ActionEmail.Active;
        //            }

        //            data.tmp = false;
        //            data.update = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex; //Make sure transaction is rolled back.
        //    }
        //}







        /// <summary>
        /// Gets the achiever event message templates.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="EventID">The event identifier.</param>
        //private void GetAchieverEventMessageTemplates(List<AVEventAction> result, long EventID)
        //{
        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventMessageTemplate_Get);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, EventID);

        //        var messageActions = GetAVEmailActionList();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEventAction data = new AVEventAction();
        //                data.ActionType = EventActionType.SendMessage;
        //                data.ActionEmail = new AVEventEmail();
        //                data.Description = ""; //No description in any standard field.

        //                ReadAchieverEventMessageTemplate(reader, data.ActionEmail);

        //                data.ActionEmail.EmailAction = (from act in messageActions where (act.ID == data.ActionEmail.EmailActionID) select act).First();

        //                data.Active = data.ActionEmail.Active;

        //                data.tmp = false;
        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex;
        //    }
        //}

        /// <summary>
        /// Reads the achiever event message template.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        //private void ReadAchieverEventMessageTemplate(IDataReader reader, AVEventEmail data)
        //{
        //    data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //    data.EventID = SafeDataUtil.SafeLong(reader["AchieverEventID"]);
        //    data.TemplateID = SafeDataUtil.SafeLong(reader["TemplateID"]);
        //    data.EmailActionID = SafeDataUtil.SafeLong(reader["AchieverEventActionID"]);
        //    data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //    data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //}

        /// <summary>
        /// Inserts the or update achiever event message templates.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="insert">if set to <c>true</c> [insert].</param>
        //void InsertOrUpdateAchieverEventMessageTemplates(AVEventEmail data, DbTransaction transaction, bool insert)
        //{
        //    try
        //    {
        //        string sproc = null;

        //        if (insert)
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventMessageTemplate_Insert;
        //        }
        //        else
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventMessageTemplate_Update;
        //        }

        //        var cmd = db.GetStoredProcCommand(sproc);

        //        //If update provide ID
        //        if (!insert)
        //        {
        //            db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //        }

        //        //Data Parameters
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, data.EventID);
        //        db.AddInParameter(cmd, "@TemplateID", DbType.Int64, data.TemplateID);
        //        db.AddInParameter(cmd, "@AchieverEventActionID", DbType.Int64, data.EmailActionID);
        //        db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);
        //        db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);

        //        using (var reader = db.ExecuteReader(cmd, transaction))
        //        {
        //            while (reader.Read())
        //            {
        //                ReadAchieverEventMessageTemplate(reader, data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex; //Make sure transaction is rolled back.
        //    }
        //}








        /// <summary>
        /// Gets the achiever event prizes.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="EventID">The event identifier.</param>
        //private void GetAchieverEventPrizes(List<AVEventAction> result, long EventID)
        //{
        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventPrizes_Get);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, EventID);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEventAction data = new AVEventAction();
        //                data.ActionType = EventActionType.IssuePrize;
        //                data.ActionPrize = new AVEventPrize();
        //                data.Description = ""; //No description in any standard field.

        //                ReadAchieverEventPrize(reader, data.ActionPrize);

        //                data.Active = data.ActionPrize.Active;

        //                data.tmp = false;
        //                result.Add(data);
        //            }
        //        }

        //        //Get Associated Prize Actions
        //        foreach (var data in result)
        //        {
        //            var prizeActions = GetAVPrizeActionList(data.ActionPrize.PrizeActionID);
        //            if (prizeActions.Count != 0)
        //            {
        //                data.ActionPrize.PrizeAction = prizeActions[0];
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex;
        //    }
        //}

        /// <summary>
        /// Reads the achiever event prize.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="data">The data.</param>
        //private void ReadAchieverEventPrize(IDataReader reader, AVEventPrize data)
        //{
        //    data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //    data.EventID = SafeDataUtil.SafeLong(reader["AchieverEventID"]);
        //    data.PrizeActionID = SafeDataUtil.SafeLong(reader["PrizeID"]);
        //    data.RedeemedMessage = SafeDataUtil.SafeString(reader["RedeemedMessage"]);
        //    data.RedeemedFailedMessage = SafeDataUtil.SafeString(reader["RedeemFailedMessage"]);
        //    data.TemplateID = SafeDataUtil.SafeLong(reader["PrintTemplateID"]);
        //    data.PrizePrint = SafeDataUtil.SafeBool(reader["Selected"]);
        //    data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //    data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //}

        /// <summary>
        /// Inserts the or update achiever event prize.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="transaction">The transaction.</param>
        /// <param name="insert">if set to <c>true</c> [insert].</param>
        //void InsertOrUpdateAchieverEventPrize(AVEventPrize data, DbTransaction transaction, bool insert)
        //{
        //    try
        //    {
        //        string sproc = null;

        //        if (insert)
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventPrizes_Insert;
        //        }
        //        else
        //        {
        //            sproc = DBCommands.usp_UC_AV_AchieverEventPrizes_Update;
        //        }

        //        var cmd = db.GetStoredProcCommand(sproc);

        //        //If update provide ID
        //        if (!insert)
        //        {
        //            db.AddInParameter(cmd, "@ID", DbType.Int64, data.ID);
        //        }

        //        //Data Parameters
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, data.EventID);
        //        db.AddInParameter(cmd, "@PrizeID", DbType.Int64, data.PrizeActionID);
        //        db.AddInParameter(cmd, "@RedeemedMessage", DbType.String, data.RedeemedMessage);
        //        db.AddInParameter(cmd, "@RedeemFailedMessage", DbType.String, data.RedeemedFailedMessage);
        //        db.AddInParameter(cmd, "@PrintTemplateID", DbType.Int64, data.TemplateID);
        //        db.AddInParameter(cmd, "@Selected", DbType.Boolean, data.PrizePrint);
        //        db.AddInParameter(cmd, "@Active", DbType.Boolean, data.Active);
        //        db.AddInParameter(cmd, "@UpdatedBy", DbType.String, data.UpdatedBy);

        //        using (var reader = db.ExecuteReader(cmd, transaction))
        //        {
        //            while (reader.Read())
        //            {
        //                ReadAchieverEventPrize(reader, data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex; //Make sure transaction is rolled back.
        //    }
        //}


        #endregion

        #region Achiever Schedule & Configuration
        /// <summary>
        /// Gets the av status list.
        /// </summary>
        /// <returns></returns>
        //public List<AVStatus> GetAVStatusList()
        //{
        //    List<AVStatus> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverStatus_Get);

        //        result = new List<AVStatus>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVStatus data = new AVStatus();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Status"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //UC_AV_AchieverStatus
        //    //return CreateList(new AVStatus(1, "Inactive"), new AVStatus(2, "In Development"), new AVStatus(3, "Awaiting Approval"), new AVStatus(4, "Active"));
        //}

        /// <summary>
        /// Gets the av redemption type list.
        /// </summary>
        /// <returns></returns>
        //public List<AVRedemptionType> GetAVRedemptionTypeList()
        //{
        //    List<AVRedemptionType> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverRedemptionType_Get);

        //        result = new List<AVRedemptionType>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVRedemptionType data = new AVRedemptionType();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //UC_AV_AchieverRedemptionType
        //    //return CreateList(new AVRedemptionType(1, "Redeem One of Many"), new AVRedemptionType(2, "Redeem All"));
        //}

        /// <summary>
        /// Gets the av redemption expiration period type list.
        /// </summary>
        /// <returns></returns>
        //public List<AVRedemptionExpirationPeriodType> GetAVRedemptionExpirationPeriodTypeList()
        //{
        //    List<AVRedemptionExpirationPeriodType> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverRedemptionExpirationPeriodType_Get);

        //        result = new List<AVRedemptionExpirationPeriodType>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVRedemptionExpirationPeriodType data = new AVRedemptionExpirationPeriodType();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //UC_AV_AchieverRedemptionsExpirationPeriodType
        //    //return CreateList(new AVRedemptionExpirationPeriodType(1, "DD"), new AVRedemptionExpirationPeriodType(2, "MM"));
        //}

        #endregion

        #region Action
        /// <summary>
        /// Gets the av event action type list.
        /// </summary>
        /// <returns></returns>
        //public List<AVEventActionType> GetAVEventActionTypeList()
        //{
        //    List<AVEventActionType> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventActionType_Get);

        //        result = new List<AVEventActionType>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEventActionType data = new AVEventActionType();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["ActionType"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //                data.TemplateTypeID = SafeDataUtil.SafeLong(reader["TemplatetypeID"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //UC_AV_AchieverEventActionType
        //    //return CreateList(new AVEventActionType(1, "Issue Prize",1), new AVEventActionType(2, "Send Message",2));
        //}

        /// <summary>
        /// Gets the av template list.
        /// </summary>
        /// <param name="templateTypeID">The template type identifier.</param>
        /// <returns></returns>
        //public List<AVTemplate> GetAVTemplateList(long templateTypeID)
        //{
        //    List<AVTemplate> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_Template_Get);
        //        db.AddInParameter(cmd, "@TemplateTypeID", DbType.Int64, templateTypeID);

        //        result = new List<AVTemplate>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVTemplate data = new AVTemplate();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = ""; //There is no description from database
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //                data.TemplateTypeID = SafeDataUtil.SafeLong(reader["TemplatetypeID"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //UC_AV_Template
        //    //if (templateTypeID == 1)
        //    //    return CreateList(new AVTemplate(1, "Default Prize Voucher", 1));
        //    //else 
        //    //    return CreateList(new AVTemplate(2, "Message Template", 2));
        //}

        /// <summary>
        /// Gets the av prize action list.
        /// </summary>
        /// <returns></returns>
        //public List<AVPrizeAction> GetAVPrizeActionList()
        //{
        //    return GetAVPrizeActionList(null);
        //}

        /// <summary>
        /// Gets the av prize action list.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        //public List<AVPrizeAction> GetAVPrizeActionList(long? ID)
        //{
        //    List<AVPrizeAction> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventAction_GetPrizes);

        //        if (ID.HasValue)
        //        {
        //            db.AddInParameter(cmd, "@ID", DbType.Int64, ID.Value);
        //        }

        //        result = new List<AVPrizeAction>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVPrizeAction data = new AVPrizeAction();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //comes from UC_X_Prize
        //    //Special - Need to create a separate stored proc, so we can fix from DB if this ever breaks (data change)
        //    //return CreateList(new AVPrizeAction(1, "$100 Free Slot Play"), new AVPrizeAction(2, "100 Points"), new AVPrizeAction(3, "$100 Free Bet"), new AVPrizeAction(4, "$125 Cash"));
        //}

        /// <summary>
        /// Gets the av email action list.
        /// </summary>
        /// <returns></returns>
        //public List<AVEmailAction> GetAVEmailActionList()
        //{
        //    List<AVEmailAction> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventAction_GetEmailActions);

        //        result = new List<AVEmailAction>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEmailAction data = new AVEmailAction();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //uc_av_achievereventaction
        //    //Special - Need to create a separate stored proc, so we can fix from DB if this ever breaks (data change)
        //    //return CreateList(new AVEmailAction(1, "Send Email"), new AVEmailAction(2, "Send Mail"), new AVEmailAction(3, "Send SMS"));
        //}
        #endregion

        #region Criteria
        /// <summary>
        /// Gets the av criteria.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="criteriaTypeId">The criteria type identifier.</param>
        /// <returns></returns>
        //public List<AVCriteria> GetAVCriteria(long? id, long? criteriaTypeId)
        //{
        //    List<AVCriteria> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_Criteria_Get);

        //        if (id.HasValue)
        //        {
        //            db.AddInParameter(cmd, "ID", DbType.Int64, id.Value);
        //        }

        //        if (criteriaTypeId.HasValue)
        //        {
        //            db.AddInParameter(cmd, "CriteriaTypeID", DbType.Int64, criteriaTypeId.Value);
        //        }

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            result = new List<AVCriteria>();

        //            while (reader.Read())
        //            {
        //                AVCriteria data = new AVCriteria();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.CriteriaTypeID = SafeDataUtil.SafeLong(reader["CriteriaTypeID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["CriteriaName"]);
        //                data.Description = SafeDataUtil.SafeString(reader["CriteriaDescription"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                int dataEntryType = SafeDataUtil.SafeInt(reader["DataEntryType"]);
        //                data.DataEntryType = (AVDataEntryType)dataEntryType;

        //                data.ListQuery = SafeDataUtil.SafeString(reader["ListQuery"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Gets the type of the av criteria.
        /// </summary>
        /// <returns></returns>
        //public List<AVCriteriaType> GetAVCriteriaType()
        //{
        //    return GetAVCriteriaType(null);
        //}

        /// <summary>
        /// Gets the type of the av criteria.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        //public List<AVCriteriaType> GetAVCriteriaType(long? id)
        //{
        //    //First Query all Criteria Types
        //    List<AVCriteriaType> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_CriteriaType_Get);

        //        if (id.HasValue)
        //        {
        //            db.AddInParameter(cmd, "@ID", DbType.Int64, id.Value);
        //        }

        //        result = new List<AVCriteriaType>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVCriteriaType data = new AVCriteriaType();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
        //                data.SortOrder = SafeDataUtil.SafeInt(reader["SortOrder"]);
        //                data.Program = SafeDataUtil.SafeBool(reader["Program"]);
        //                data.Event = SafeDataUtil.SafeBool(reader["Event"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    if(result != null)
        //    {
        //        //Query Criteria for each Type
        //        foreach (var criteriaType in result)
        //        {
        //            try
        //            {
        //                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_Criteria_Get);
        //                db.AddInParameter(cmd, "CriteriaTypeID", DbType.Int64, criteriaType.ID);

        //                var criteria = new List<AVCriteria>();

        //                using (var reader = db.ExecuteReader(cmd))
        //                {
        //                    while (reader.Read())
        //                    {
        //                        AVCriteria data = new AVCriteria();
        //                        data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                        data.CriteriaTypeID = SafeDataUtil.SafeLong(reader["CriteriaTypeID"]);
        //                        data.Name = SafeDataUtil.SafeString(reader["CriteriaName"]);
        //                        data.Description = SafeDataUtil.SafeString(reader["CriteriaDescription"]);
        //                        data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                        data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                        int dataEntryType = SafeDataUtil.SafeInt(reader["DataEntryType"]);
        //                        data.DataEntryType = (AVDataEntryType)dataEntryType;

        //                        data.ListQuery = SafeDataUtil.SafeString(reader["ListQuery"]);

        //                        criteria.Add(data);
        //                    }
        //                }

        //                criteriaType.CriteriaList = criteria;
        //            }
        //            catch (Exception)
        //            {
        //                //RSTD: Exception
        //            }
        //        }
           
        //    }

        //    return result;
        //}
        /// <summary>
        /// Gets the av criteria list1.
        /// </summary>
        /// <returns></returns>
        public List<AVCriteria> GetAVCriteriaList1()
        {
            List<AVCriteria> list = new List<AVCriteria>();
            AVCriteria one = new AVCriteria();
            one.ID = 1;
            one.Name = "Tier Equal";
            one.CriteriaTypeID = 1;
            one.DataEntryType = AVDataEntryType.DropDown;
            one.ListQuery = "Core|Silver";
            list.Add(one);
            one = new AVCriteria();
            one.ID = 2;
            one.CriteriaTypeID = 1;
            one.Name = "Minimum Tier";
            one.DataEntryType = AVDataEntryType.DropDown;
            list.Add(one);
            one.ListQuery = "Min|Core|Silver";
            one = new AVCriteria();
            one.ID = 5;
            one.CriteriaTypeID = 1;
            one.Name = "Minimum Points";
            one.DataEntryType = AVDataEntryType.Textbox;
            list.Add(one);
            return list;
        }
        /// <summary>
        /// Gets the av criteria1.
        /// </summary>
        /// <returns></returns>
        public AVCriteria GetAVCriteria1()
        {
            AVCriteria one = new AVCriteria();
            one.ID = 1;
            one.Name = "Tier Equal";
            one.CriteriaTypeID = 1;
            one.DataEntryType = AVDataEntryType.DropDown;
            one.ListQuery = "Core|Silver";
            return one;
        }
        /// <summary>
        /// Gets the av criteria11.
        /// </summary>
        /// <returns></returns>
        public AVCriteria GetAVCriteria11()
        {
            AVCriteria one = new AVCriteria();
            one.ID = 11;
            one.Name = "Property Equal";
            one.CriteriaTypeID = 1;
            one.DataEntryType = AVDataEntryType.DropDown;
            one.ListQuery = "Mohegan Sun|House Advantage";
            return one;
        }
        /// <summary>
        /// Gets the av criteria list2.
        /// </summary>
        /// <returns></returns>
        //public List<AVCriteria> GetAVCriteriaList2()
        //{
        //    List<AVCriteria> list = new List<AVCriteria>();
        //    AVCriteria one = new AVCriteria();
        //    one.ID = 11;
        //    one.Name = "Property Equal";
        //    one.CriteriaTypeID = 1;
        //    one.DataEntryType = AVDataEntryType.DropDown;
        //    one.ListQuery = "Mohegan Sun|House Advantage";
        //    list.Add(one);
        //    return list;
        //}
        /// <summary>
        /// Gets the av achiever criteria list.
        /// </summary>
        /// <returns></returns>
        //public List<AVAchieverCriteria> GetAVAchieverCriteriaList()
        //{
        //    //UC_AV_AchieverCriteria
        //    List<AVAchieverCriteria> list = new List<AVAchieverCriteria>();
        //    AVAchieverCriteria one = new AVAchieverCriteria();
        //    one.Criteria = GetAVCriteria1();
        //    one.ID = 1;
        //    one.CriteriaType = GetAVCriteriaType()[0];
        //    one.CriteriaValue = "Core";
        //    list.Add(one);

        //    one = new AVAchieverCriteria();
        //    one.Criteria = GetAVCriteria11();
        //    one.ID = 2;
        //    one.CriteriaType = GetAVCriteriaType()[1];
        //    one.CriteriaValue = "Mohegan Sun";
        //    list.Add(one);
        //    return list;
        //}

        /// <summary>
        /// Gets the av criteria value list.
        /// </summary>
        /// <param name="ListQuery">The list query.</param>
        /// <returns></returns>
        public List<AVCriteriaValue> GetAVCriteriaValueList(string ListQuery)
        {
            List<AVCriteriaValue> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(ListQuery);

                result = new List<AVCriteriaValue>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        AVCriteriaValue data = new AVCriteriaValue(null, null);
                        data.Name = SafeDataUtil.SafeString(reader[0]);
                        data.ID = data.Name;
                        result.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }
        #endregion

        #region Event Schedule & List
        /// <summary>
        /// Gets the av event schedule type list.
        /// </summary>
        /// <returns></returns>
        //public List<AVEventScheduleType> GetAVEventScheduleTypeList()
        //{
        //    List<AVEventScheduleType> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventScheduleType_Get);

        //        result = new List<AVEventScheduleType>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEventScheduleType data = new AVEventScheduleType();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //UC_AV_AchieverEventScheduleType
        //    //return CreateList(new AVEventScheduleType(1, "Relative"), new AVEventScheduleType(2, "Fixed"));
        //}

        /// <summary>
        /// Gets the av event schedule frequency list.
        /// </summary>
        /// <returns></returns>
        //public List<AVEventScheduleFrequency> GetAVEventScheduleFrequencyList()
        //{
        //    List<AVEventScheduleFrequency> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventScheduleFrequency_Get);

        //        result = new List<AVEventScheduleFrequency>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEventScheduleFrequency data = new AVEventScheduleFrequency();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //UC_AV_AchieverEventScheduleFrequency
        //    //return CreateList(new AVEventScheduleFrequency(1, "Daily"), new AVEventScheduleFrequency(2, "Weekly"), new AVEventScheduleFrequency(3, "Monthly"));
        //}

        /// <summary>
        /// Gets the av event list type list.
        /// </summary>
        /// <returns></returns>
        //public List<AVEventListType> GetAVEventListTypeList()
        //{
        //    List<AVEventListType> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventListType_Get);

        //        result = new List<AVEventListType>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                AVEventListType data = new AVEventListType();
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = SafeDataUtil.SafeString(reader["Description"]);
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;

        //    //UC_AV_AchieverEventListType
        //    //return CreateList(new AVEventListType(1, "Participation Only"), new AVEventListType(2, "Action Criteria In List"));
        //}

        /// <summary>
        /// Finds the player identifier.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        //public long FindPlayerID(string universalPlayerID)
        //{
        //    long result = 0;
        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_FindPlayerID);
        //        db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, universalPlayerID);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = SafeDataUtil.SafeLong(reader["PlayerID"]);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Gets the ev anchormonth list.
        /// </summary>
        /// <returns></returns>
        //public List<EVAnchorMonth> GetEVAnchormonthList()
        //{
        //    List<EVAnchorMonth> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventAnchorMonth_Get);

        //        result = new List<EVAnchorMonth>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                EVAnchorMonth data = new EVAnchorMonth(0, null);
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //                data.Description = data.Name;
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Gets the ev every order type list.
        /// </summary>
        /// <returns></returns>
        //public List<EVEveryOrderType> GetEVEveryOrderTypeList()
        //{
        //    List<EVEveryOrderType> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventMonthlyOrderType_Get);

        //        result = new List<EVEveryOrderType>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                EVEveryOrderType data = new EVEveryOrderType(0, null);
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["OrderType"]);
        //                data.Description = data.Name;
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Gets the ev every day type list.
        /// </summary>
        /// <returns></returns>
        //public List<EVEveryDayType> GetEVEveryDayTypeList()
        //{
        //    List<EVEveryDayType> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEventMonthlyDayType_Get);

        //        result = new List<EVEveryDayType>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                EVEveryDayType data = new EVEveryDayType(0, null);
        //                data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //                data.Name = SafeDataUtil.SafeString(reader["DayType"]);
        //                data.Description = data.Name;
        //                data.Active = SafeDataUtil.SafeBool(reader["Active"]);
        //                data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}


        #endregion


        #region Patron Lists

        /// <summary>
        /// Begins the achiever event invited patrons run.
        /// </summary>
        /// <param name="run">The run.</param>
        //public void BeginAchieverEventInvitedPatronsRun(AVEventInvitedPatronsRun run)
        //{
        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatronsRun_Insert);

        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, run.EventID);
        //        db.AddInParameter(cmd, "@ListFile", DbType.String, run.ListFile);
        //        db.AddInParameter(cmd, "@User", DbType.String, run.User);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                run.ID = SafeDataUtil.SafeLong(reader["RunID"]);
        //                run.RunDate = SafeDataUtil.SafeDateTime(reader["RunDate"]);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex;
        //    }
        //}

        /// <summary>
        /// Adds the achiever event invited patron.
        /// </summary>
        /// <param name="InvitedPatronRunID">The invited patron run identifier.</param>
        /// <param name="AchieverEventID">The achiever event identifier.</param>
        /// <param name="invitedPatron">The invited patron.</param>
        //public void AddAchieverEventInvitedPatron(long InvitedPatronRunID, long AchieverEventID, AVEventInvitedPatrons invitedPatron)
        //{
        //    try
        //    {
        //        string sproc = null;

        //        if (InvitedPatronRunID != 0)
        //        {
        //            sproc = DBCommands.usp_UC_AV_InvitedPatronsUnsaved_Insert;
        //        }
        //        else
        //        {
        //            sproc = DBCommands.usp_UC_AV_InvitedPatrons_Insert;
        //        }

        //        var cmd = db.GetStoredProcCommand(sproc);

        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, AchieverEventID);
        //        db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, invitedPatron.UniversalPlayerID);
        //        db.AddInParameter(cmd, "@RunID", DbType.Int64, InvitedPatronRunID);
        //        db.AddInParameter(cmd, "@BlackListed", DbType.Boolean, invitedPatron.BlackListed);
        //        db.AddInParameter(cmd, "@CriteriaID", DbType.Int64, invitedPatron.CriteriaID);
        //        db.AddInParameter(cmd, "@CriteriaValue", DbType.String, invitedPatron.CriteriaValue);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                invitedPatron.ID = SafeDataUtil.SafeLong(reader["InviteID"]);
        //                invitedPatron.InvitedDate = SafeDataUtil.SafeDateTime(reader["InviteDate"]);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logDAL.InsertLog("AchieverDAL", "AddAchieverEventInvitedPatron", ex);
        //        throw;
        //    }
        //}

        /// <summary>
        /// Completes the achiever event invited patrons run.
        /// </summary>
        /// <param name="InvitedPatronRunID">The invited patron run identifier.</param>
        /// <returns></returns>
        //public bool CompleteAchieverEventInvitedPatronsRun(long InvitedPatronRunID)
        //{
        //    int result = -1;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatrons_CommitRun);

        //        db.AddInParameter(cmd, "@RunID", DbType.Int64, InvitedPatronRunID);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = SafeDataUtil.SafeInt(reader["Result"]);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex;
        //    }

        //    if (result == 1)
        //    {
        //        return true;
        //    }

        //    return false;
        //}

        /// <summary>
        /// Clears the achiever event invited patrons.
        /// </summary>
        /// <param name="EventID">The event identifier.</param>
        /// <returns></returns>
        //public bool ClearAchieverEventInvitedPatrons(long EventID)
        //{
        //    int result = -1;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatrons_ClearList);

        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, EventID);

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = SafeDataUtil.SafeInt(reader["Result"]);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception

        //        throw ex;
        //    }

        //    if (result == 1)
        //    {
        //        return true;
        //    }

        //    return false;
        //}



        /// <summary>
        /// Gets the achiever invited patrons unsaved.
        /// </summary>
        /// <param name="RunID">The run identifier.</param>
        /// <param name="AchieverEventID">The achiever event identifier.</param>
        /// <returns></returns>
        //public List<AVEventInvitedPatrons> GetAchieverInvitedPatronsUnsaved(long? RunID, long? AchieverEventID)
        //{
        //    List<AVEventInvitedPatrons> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatronsUnsaved_Get);

        //        db.AddInParameter(cmd, "@RunID", DbType.Int64, RunID);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, AchieverEventID);

        //        result = new List<AVEventInvitedPatrons>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new AVEventInvitedPatrons();

        //                //data.PlayerID = SafeDataUtil.SafeLong(reader["PlayerID"]);
        //                data.BlackListed = SafeDataUtil.SafeBool(reader["BlackListed"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Gets the achiever invited patrons.
        /// </summary>
        /// <param name="RunID">The run identifier.</param>
        /// <param name="AchieverEventID">The achiever event identifier.</param>
        /// <returns></returns>
        //public List<AVEventInvitedPatrons> GetAchieverInvitedPatrons(long? RunID, long? AchieverEventID)
        //{
        //    List<AVEventInvitedPatrons> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatrons_Get);

        //        db.AddInParameter(cmd, "@RunID", DbType.Int64, RunID);
        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, AchieverEventID);

        //        result = new List<AVEventInvitedPatrons>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new AVEventInvitedPatrons();

        //                //data.PlayerID = SafeDataUtil.SafeLong(reader["PlayerID"]);
        //                data.BlackListed = SafeDataUtil.SafeBool(reader["BlackListed"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Gets the achiever invited patrons run.
        /// </summary>
        /// <param name="AchieverEventID">The achiever event identifier.</param>
        /// <returns></returns>
        //public List<AVEventInvitedPatronsRun> GetAchieverInvitedPatronsRun(long AchieverEventID)
        //{
        //    List<AVEventInvitedPatronsRun> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatronsRun_Get);

        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, AchieverEventID);

        //        result = new List<AVEventInvitedPatronsRun>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new AVEventInvitedPatronsRun();

        //                data.ID = SafeDataUtil.SafeLong(reader["RunID"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Lists the invited players count.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="achieverId">The achiever identifier.</param>
        /// <returns></returns>
        //public long ListInvitedPlayersCount(string universalPlayerId, long achieverId)
        //{
        //    long result = 0;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatrons_ListPatronInvitedEventsCount);

        //        db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, universalPlayerId);
        //        db.AddInParameter(cmd, "@AchieverID", DbType.Int64, achieverId);

        //        result = 0;

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = SafeDataUtil.SafeLong(reader["Count"]);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Lists the player invited events.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="achieverId">The achiever identifier.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <returns></returns>
        //public List<PlayerAchieverEventInvitation> ListPlayerInvitedEvents(string universalPlayerId, long achieverId, long pageSize, long pageIndex)
        //{
        //    List<PlayerAchieverEventInvitation> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatrons_ListPatronInvitedEvents);

        //        db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, universalPlayerId);
        //        db.AddInParameter(cmd, "@AchieverID", DbType.Int64, achieverId);
        //        db.AddInParameter(cmd, "@PageSize", DbType.Int64, pageSize);
        //        db.AddInParameter(cmd, "@PageIndex", DbType.Int64, pageIndex);

        //        result = new List<PlayerAchieverEventInvitation>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new PlayerAchieverEventInvitation();

        //                data.EventName = SafeDataUtil.SafeString(reader["EventName"]);
        //                data.UniversalPlayerID = SafeDataUtil.SafeString(reader["UniversalPlayerID"]);
        //                data.CriteriaName = SafeDataUtil.SafeString(reader["CriteriaName"]);
        //                data.CriteriaValue = SafeDataUtil.SafeString(reader["CriteriaValue"]);
        //                data.RunID = SafeDataUtil.SafeLong(reader["RunID"]);
        //                data.BlackListed = SafeDataUtil.SafeBool(reader["BlackListed"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Lists the invited players count.
        /// </summary>
        /// <param name="achieverEventId">The achiever event identifier.</param>
        /// <param name="blackListed">if set to <c>true</c> [black listed].</param>
        /// <returns></returns>
        //public long ListInvitedPlayersCount(long achieverEventId, bool blackListed)
        //{
        //    long result = 0;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatrons_ListPatronsForEventCount);

        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, achieverEventId);
        //        db.AddInParameter(cmd, "@BlackListed", DbType.Boolean, blackListed);

        //        result = 0;

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = SafeDataUtil.SafeLong(reader["Count"]);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Lists the invited players.
        /// </summary>
        /// <param name="achieverEventId">The achiever event identifier.</param>
        /// <param name="blackListed">if set to <c>true</c> [black listed].</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <returns></returns>
        //public List<PlayerAchieverEventInvitation> ListInvitedPlayers(long achieverEventId, bool blackListed, long pageSize, long pageIndex)
        //{
        //    List<PlayerAchieverEventInvitation> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_InvitedPatrons_ListPatronsForEvent);

        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.Int64, achieverEventId);
        //        db.AddInParameter(cmd, "@BlackListed", DbType.Boolean, blackListed);
        //        db.AddInParameter(cmd, "@PageSize", DbType.Int64, pageSize);
        //        db.AddInParameter(cmd, "@PageIndex", DbType.Int64, pageIndex);

        //        result = new List<PlayerAchieverEventInvitation>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new PlayerAchieverEventInvitation();

        //                data.EventName = SafeDataUtil.SafeString(reader["EventName"]);
        //                data.UniversalPlayerID = SafeDataUtil.SafeString(reader["UniversalPlayerID"]);
        //                data.CriteriaName = SafeDataUtil.SafeString(reader["CriteriaName"]);
        //                data.CriteriaValue = SafeDataUtil.SafeString(reader["CriteriaValue"]);
        //                data.RunID = SafeDataUtil.SafeLong(reader["RunID"]);
        //                data.BlackListed = SafeDataUtil.SafeBool(reader["BlackListed"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}


        /// <summary>
        /// Gets the invited players.
        /// </summary>
        /// <param name="startRows">The start rows.</param>
        /// <param name="maxRows">The maximum rows.</param>
        /// <param name="EventID">The event identifier.</param>
        /// <param name="Blacklist">if set to <c>true</c> [blacklist].</param>
        /// <returns></returns>
        //public List<PlayerAchieverEventInvitation> GetInvitedPlayers(int startRows, int maxRows, long EventID, Boolean Blacklist)
        //{
        //    if (EventID == 0)
        //        return new List<PlayerAchieverEventInvitation>();
        //    else
        //        return ListInvitedPlayers(EventID, Blacklist, maxRows, startRows / maxRows + 1);
        //}
        /// <summary>
        /// Gets the invited players count.
        /// </summary>
        /// <param name="EventID">The event identifier.</param>
        /// <param name="Blacklist">if set to <c>true</c> [blacklist].</param>
        /// <returns></returns>
        //public int GetInvitedPlayersCount(long EventID, Boolean Blacklist)
        //{
        //    if (EventID == 0)
        //        return 0;
        //    else
        //        return (int)ListInvitedPlayersCount(EventID, Blacklist);
        //}

        #endregion


        #region Earned Achiever Events

        /// <summary>
        /// Gets the earned achiever events count.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        //public long GetEarnedAchieverEventsCount(string universalPlayerID)
        //{
        //    long result = 0;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_EarnedAchieverEvent_EarnedEventsForPatronCount);

        //        db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, universalPlayerID);

        //        result = 0;

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = SafeDataUtil.SafeLong(reader["Count"]);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}
        /// <summary>
        /// Gets the next achiever point.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        //public decimal GetNextAchieverPoint(long playerID)
        //{
        //    decimal result = 0;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_ProgramAchieverHorizonList_Get);

        //        db.AddInParameter(cmd, "@playerID", DbType.Int64, playerID);
        //        db.AddInParameter(cmd, "@maxCount", DbType.Int32, 1);
        //        result = 0;

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = SafeDataUtil.SafeDecimal(reader["Distance"]);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_PersonalAchieverHorizonList_Get);

        //        db.AddInParameter(cmd, "@playerID", DbType.Int64, playerID);
        //        db.AddInParameter(cmd, "@maxCount", DbType.Int32, 1);
        //        decimal result1 = result;

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result1 = SafeDataUtil.SafeDecimal(reader["Distance"]);
        //            }
        //        }
        //        if (result1 < result) result = result1;
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }
        //    return result;
        //}
        /// <summary>
        /// Lists the earned achiever event prizes.
        /// </summary>
        /// <param name="achieverEventID">The achiever event identifier.</param>
        /// <returns></returns>
        //public List<EarnedAchieverEventPrize> ListEarnedAchieverEventPrizes(long achieverEventID)
        //{
        //    List<EarnedAchieverEventPrize> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_AchieverEvent_GetPrizes);

        //        db.AddInParameter(cmd, "@AchieverEventID", DbType.String, achieverEventID);

        //        result = new List<EarnedAchieverEventPrize>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new EarnedAchieverEventPrize();

        //                data.Name = SafeDataUtil.SafeString(reader["Name"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        /// <summary>
        /// Lists the earned achiever events.
        /// </summary>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <returns></returns>
        //public List<EarnedAchieverEvent> ListEarnedAchieverEvents(string universalPlayerID, long pageSize, long pageIndex)
        //{
        //    List<EarnedAchieverEvent> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_EarnedAchieverEvent_EarnedEventsForPatron);

        //        db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, universalPlayerID);
        //        db.AddInParameter(cmd, "@PageSize", DbType.Int64, pageSize);
        //        db.AddInParameter(cmd, "@PageIndex", DbType.Int64, pageIndex);

        //        result = new List<EarnedAchieverEvent>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new EarnedAchieverEvent();

        //                data.AchieverEventID = SafeDataUtil.SafeLong(reader["AchieverEventID"]);
        //                data.EventName = SafeDataUtil.SafeString(reader["EventName"]);
        //                data.RedemptionType = SafeDataUtil.SafeString(reader["RedemptionType"]);
        //                data.ExpireDate = SafeDataUtil.SafeDateTime(reader["ExpireDate"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        #endregion

        /// <summary>
        /// Lists the achiever redemptions.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="maxCount">The maximum count.</param>
        /// <returns></returns>
        //public List<AchieverRedemptions> ListAchieverRedemptions(long playerID, long maxCount)
        //{
        //    List<AchieverRedemptions> result = null;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_AchieverRedemptions_Get);

        //        db.AddInParameter(cmd, "@PlayerID", DbType.Int64, playerID);
        //        db.AddInParameter(cmd, "@MaxCount", DbType.Int64, maxCount);

        //        result = new List<AchieverRedemptions>();

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                var data = new AchieverRedemptions();

        //                data.PrizeTypeID = SafeDataUtil.SafeLong(reader["PrizeTypeID"]);
        //                data.AchieverEventName = SafeDataUtil.SafeString(reader["AchieverEventName"]);
        //                data.AchieverEventDescription = SafeDataUtil.SafeString(reader["AchieverEventDescription"]);
        //                data.PrizeName = SafeDataUtil.SafeString(reader["PrizeName"]);
        //                data.RedemptionLocation = SafeDataUtil.SafeString(reader["RedemptionLocation"]);
        //                data.Total = SafeDataUtil.SafeDecimal(reader["Total"]);
        //                data.PrizeValue = SafeDataUtil.SafeDecimal(reader["PrizeValue"]);
        //                data.RedeemedDate = SafeDataUtil.SafeDateTime(reader["RedeemedDate"]);

        //                result.Add(data);
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        #region Void Achiever
        /// <summary>
        /// Voids the achiever.
        /// </summary>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="EarnedAchieverEventID">The earned achiever event identifier.</param>
        /// <returns></returns>
        //public int VoidAchiever(string UpdatedBy, long EarnedAchieverEventID)
        //{
        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_EarnedAchieverEvent_Void);

        //        db.AddInParameter(cmd, "@UserID", DbType.AnsiString, UpdatedBy);
        //        db.AddInParameter(cmd, "@EarnedAchieverEventID", DbType.Int64, EarnedAchieverEventID);

        //        int rs = Convert.ToInt32(db.ExecuteScalar(cmd));
        //        return rs;
        //    }
        //    catch (Exception)
        //    {
        //        return -1;
        //    }
        //}
        #endregion
    }
}