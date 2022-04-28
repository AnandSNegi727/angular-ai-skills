using System;
using System.Collections.Generic;
using System.Data;
using System.ServiceModel;

using Microsoft.Practices.EnterpriseLibrary.Data;

using HA.Flex.Data.ChoiceCredit;
using HA.Flex.Data.Config;
using HA.Flex.DAL.ActivityEvents;
using HA.Flex.DAL.Utilities;
using ATI.Loyalty.Common.Utility.Utilities;
using System.Configuration;
using System.Data.Common;
using ATI.Loyalty.Common.Shared;

namespace HA.Flex.DAL
{
    /// <summary>
    /// 
    /// </summary>
    public class ChoiceCreditDAL
    {
        /// <summary>
        /// The database
        /// </summary>
        Database db;

        private const string XCCnnString = "HALOCoreCnnString";

        /// <summary>
        /// The logger
        /// </summary>
        LogDAL logger = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChoiceCreditDAL"/> class.
        /// </summary>
        public ChoiceCreditDAL()
        {
            logger = new LogDAL();

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 

        }

        #region Redeem Choice Credit

        /// <summary>
        /// Gets the activity service client.
        /// </summary>
        /// <returns></returns>
        ActivityClient GetActivityServiceClient()
        {
            ActivityClient activityService = null;
            ActivityServiceConfig activityServiceConfig = null;

            logger.InsertLog(LogType.Trace, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient", "Begin GetActivityServiceClient");

            logger.InsertLog(LogType.Trace, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient", "Retrieiving Activity Service Configuration");

            ConfigDAL configDAL = new ConfigDAL();
            activityServiceConfig = configDAL.GetActivityServiceConfig();

            logger.InsertLog(LogType.Trace, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient", "Completed Retrieiving Activity Service Configuration");

            if (activityServiceConfig == null)
            {
                logger.InsertLog(LogType.Error, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient", "Failed to retreive Activity Service Configuration");
                return null;
            }

            if (activityServiceConfig.ActivityServiceURL == null)
            {
                logger.InsertLog(LogType.Error, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient", "Configuration for Activity Service URL Missing");
                return null;
            }

            if (activityServiceConfig.UseAuth &&
                (String.IsNullOrEmpty(activityServiceConfig.UserName.Trim()) || String.IsNullOrEmpty(activityServiceConfig.Password.Trim())))
            {
                logger.InsertLog(LogType.Error, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient", "Configuration for activity Service UserName or Password Missing");
            }

            logger.InsertLog(LogType.Info, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient", "Creating ActivityService Endpoint");
            try
            {
                activityService = new ActivityClient("BasicHttpBinding_Activity", new EndpointAddress(activityServiceConfig.ActivityServiceURL));
            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.GetActivityServiceClient", ex);
            }

            if (activityService != null && activityServiceConfig.UseAuth)
            {
                activityService.ClientCredentials.UserName.UserName = Utilities.Cryptography.DecryptString(activityServiceConfig.UserName);
                activityService.ClientCredentials.UserName.Password = Utilities.Cryptography.DecryptString(activityServiceConfig.Password);
                logger.InsertLog(LogType.Info, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient",
                    String.Format("Activity service endpoint authorization enabled, setting authorization User='{0}' Pass='{1}'", activityService.ClientCredentials.UserName.UserName, activityService.ClientCredentials.UserName.Password));
            }
            else
            {
                logger.InsertLog(LogType.Info, "WebApp", "ChoiceCreditDAL.Init", "Activity service endpoint authorization disabled.");
            }

            logger.InsertLog(LogType.Trace, "WebApp", "ChoiceCreditDAL.GetActivityServiceClient", "End GetActivityServiceClient SUCCESS");

            return activityService;
        }


        /// <summary>
        /// Gets the available choice credit activities.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="CorpProp">The corp property.</param>
        /// <param name="NineDigitPlayerId">if set to <c>true</c> [nine digit player identifier].</param>
        /// <returns></returns>
        public List<HA.Flex.Data.ChoiceCredit.Activity> GetAvailableChoiceCreditActivities(string universalPlayerId, string CorpProp, bool NineDigitPlayerId)
        {
            logger.InsertLog(LogType.Trace, "WebApp", "ChoiceCreditDAL.GetAvailableChoiceCreditActivities", String.Format("Begin GetAvailableChoiceCreditActivities univeralPlayerId = {0}", universalPlayerId));
            string corpProp;
            string account;
            if (NineDigitPlayerId)
            {
                if (universalPlayerId.Length != 9)
                {
                    logger.InsertLog(LogType.Error, "WebApp", "ChoiceCreditDAL.GetAvailableChoiceCreditActivities", String.Format("Invalid Universal PlayerID '{0}'", universalPlayerId));
                    return null;
                }
                corpProp = CorpProp;
                account = universalPlayerId;
            }
            else
            {
                if (universalPlayerId.Length != 11)
                {
                    logger.InsertLog(LogType.Error, "WebApp", "ChoiceCreditDAL.GetAvailableChoiceCreditActivities", String.Format("Invalid Universal PlayerID '{0}'", universalPlayerId));
                    return null;
                }
                corpProp = CorpProp;
                account = universalPlayerId.Substring(2, 9);
            }
            ActivityLookupRequest req = new ActivityLookupRequest();
            req.ActivityLookup = new ActivityLookup();
            req.ActivityLookup.ResortId = corpProp;
            req.ActivityLookup.ProfileID = new uniqueID[1];
            req.ActivityLookup.ProfileID[0] = new uniqueID();
            req.ActivityLookup.ProfileID[0].source = corpProp;
            req.ActivityLookup.ProfileID[0].Value = account;
            req.ActivityLookup.Activities = new ArrayOfActivityListActivityActivity[1];
            req.ActivityLookup.Activities[0] = new ArrayOfActivityListActivityActivity();
            req.ActivityLookup.Activities[0].ActivityType = "Halo";

            ActivityLookupResponse resp = null;

            ActivityClient activityService = GetActivityServiceClient();
            if (activityService == null)
            {
                logger.InsertLog(LogType.Error, "WebApp", "ChoiceCreditDAL.GetAvailableChoiceCreditActivities", String.Format("Failed to created Activity Service Client"));
                return null;
            }

            logger.InsertLog(LogType.Trace, "WebApp", "ChoiceCreditDAL.GetAvailableChoiceCreditActivities", String.Format("Calling Activity Service 'getUninvitedActivities'"));

            try
            {
                resp = activityService.getUninvitedActivities(req);
            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.GetAvailableChoiceCreditActivities", ex);
                return null;
            }

            logger.InsertLog(LogType.Trace, "WebApp", "ChoiceCreditDAL.GetAvailableChoiceCreditActivities", String.Format("Completed Activity Service 'getUninvitedActivities'"));

            List<HA.Flex.Data.ChoiceCredit.Activity> activities = new List<HA.Flex.Data.ChoiceCredit.Activity>();

            foreach (var activity in resp.ActivityLookupList[0].Activities)
            {
                HA.Flex.Data.ChoiceCredit.Activity choiceActivity = new HA.Flex.Data.ChoiceCredit.Activity();
                choiceActivity.ActivityID = Convert.ToInt64(activity.ActivityIDs[0].Value);
                choiceActivity.Name = activity.Name[0].Value;
                choiceActivity.Cost = new Decimal(activity.ticketValue);
                choiceActivity.TicketsAvailable = activity.availableTicketCount;
                choiceActivity.ActivityDateTime = activity.TimeSpan.Start;
                choiceActivity.GroupCode = activity.GroupCode;
                choiceActivity.GroupType = activity.groupType;

                activities.Add(choiceActivity);
            }


            logger.InsertLog(LogType.Trace, "WebApp", "ChoiceCreditDAL.GetAvailableChoiceCreditActivities", String.Format("End GetAvailableChoiceCreditActivities univeralPlayerId = {0} SUCCESS", universalPlayerId));
            return activities;
        }
        
        #endregion

        #region Exchange Choice Credit
        #region Tab Free Slot Play
        /// <summary>
        /// Exes the slot play get.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public List<ExSlotPlay> ExSlotPlayGet(long? id)
        {
            List<ExSlotPlay> result = new List<ExSlotPlay>();
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeSlotPlayConfig_Get);
                db.AddInParameter(cmd, "@ID", DbType.Int64, id);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        ExSlotPlay one = new ExSlotPlay();
                        one.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        one.Name = SafeDataUtil.SafeString(reader["Name"]);
                        one.Code = SafeDataUtil.SafeString(reader["Code"]);
                        one.FromDate = SafeDataUtil.SafeDateTime(reader["FromDate"]);
                        one.ToDate = SafeDataUtil.SafeDateTime(reader["ToDate"]);
                        one.ExpireTypeID = SafeDataUtil.SafeLong(reader["ExpirePeriodTypeID"]);
                        one.ChoiceCreditValue = SafeDataUtil.SafeInt(reader["ChoiceCreditValue"]);
                        one.Expire = SafeDataUtil.SafeInt(reader["Expire"]);
                        one.ExchangeValue = SafeDataUtil.SafeInt(reader["ExchangeValue"]);
                        if (reader["OnIcon"] != DBNull.Value) one.OnIcon = reader["OnIcon"] as byte[];
                        if (reader["OffIcon"] != DBNull.Value) one.OffIcon = reader["OffIcon"] as byte[];
                        result.Add(one);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExSlotPlayInsert", ex);
            }
            return result;
        }
        /// <summary>
        /// Exes the slot play update.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExSlotPlay ExSlotPlayUpdate(ExSlotPlay one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeSlotPlayConfig_Update);
                db.AddInParameter(cmd, "@ID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@Name", DbType.String, one.Name);
                db.AddInParameter(cmd, "@Code", DbType.String, one.Code);
                db.AddInParameter(cmd, "@ChoiceCreditValue", DbType.Int32, one.ChoiceCreditValue);
                db.AddInParameter(cmd, "@ExchangeValue", DbType.Int32, one.ExchangeValue);
                db.AddInParameter(cmd, "@Expire", DbType.Int32, one.Expire);
                db.AddInParameter(cmd, "@ExpirePeriodTypeID", DbType.Int64, one.ExpireTypeID);
                db.AddInParameter(cmd, "@FromDate", DbType.DateTime, one.FromDate);
                db.AddInParameter(cmd, "@OnIcon", DbType.Binary, one.OnIcon);
                db.AddInParameter(cmd, "@OffIcon", DbType.Binary, one.OffIcon);
                db.AddInParameter(cmd, "@ToDate", DbType.DateTime, one.ToDate);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExSlotPlayUpdate", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the slot play insert.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExSlotPlay ExSlotPlayInsert(ExSlotPlay one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeSlotPlayConfig_Insert);
                db.AddInParameter(cmd, "@Name", DbType.String, one.Name);
                db.AddInParameter(cmd, "@Code", DbType.String, one.Code);
                db.AddInParameter(cmd, "@ChoiceCreditValue", DbType.Int32, one.ChoiceCreditValue);
                db.AddInParameter(cmd, "@ExchangeValue", DbType.Int32, one.ExchangeValue);
                db.AddInParameter(cmd, "@Expire", DbType.Int32, one.Expire);
                db.AddInParameter(cmd, "@ExpirePeriodTypeID", DbType.Int64, one.ExpireTypeID);
                db.AddInParameter(cmd, "@FromDate", DbType.DateTime, one.FromDate);
                db.AddInParameter(cmd, "@ToDate", DbType.DateTime, one.ToDate);
                db.AddInParameter(cmd, "@OnIcon", DbType.Binary, one.OnIcon);
                db.AddInParameter(cmd, "@OffIcon", DbType.Binary, one.OffIcon);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        one.ID = SafeDataUtil.SafeLong(reader["ID"]);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExSlotPlayInsert", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the slot play delete.
        /// </summary>
        /// <param name="one">The one.</param>
        public void ExSlotPlayDelete(ExSlotPlay one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeSlotPlayConfig_Delete);
                db.AddInParameter(cmd, "@ID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExSlotPlayDelete", ex);
            }

            return;
        }
        #endregion

        #region Tab Free Table Bet
        /// <summary>
        /// Exes the free table bet get.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public List<ExFreeTableBet> ExFreeTableBetGet(long? id)
        {
            List<ExFreeTableBet> result = new List<ExFreeTableBet>();
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeFreeTableBetConfig_Get);
                db.AddInParameter(cmd, "@ID", DbType.Int64, id);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        ExFreeTableBet one = new ExFreeTableBet();
                        one.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        one.Name = SafeDataUtil.SafeString(reader["Name"]);
                        one.Code = SafeDataUtil.SafeString(reader["Code"]);
                        one.FromDate = SafeDataUtil.SafeDateTime(reader["FromDate"]);
                        one.ToDate = SafeDataUtil.SafeDateTime(reader["ToDate"]);
                        one.ExpireTypeID = SafeDataUtil.SafeLong(reader["ExpirePeriodTypeID"]);
                        one.ChoiceCreditValue = SafeDataUtil.SafeInt(reader["ChoiceCreditValue"]);
                        one.Expire = SafeDataUtil.SafeInt(reader["Expire"]);
                        one.ExchangeValue = SafeDataUtil.SafeInt(reader["ExchangeValue"]);
                        if (reader["OnIcon"] != DBNull.Value) one.OnIcon = reader["OnIcon"] as byte[];
                        if (reader["OffIcon"] != DBNull.Value) one.OffIcon = reader["OffIcon"] as byte[];
                        result.Add(one);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExFreeTableBetInsert", ex);
            }
            return result;
        }
        /// <summary>
        /// Exes the free table bet update.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExFreeTableBet ExFreeTableBetUpdate(ExFreeTableBet one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeFreeTableBetConfig_Update);
                db.AddInParameter(cmd, "@ID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@Name", DbType.String, one.Name);
                db.AddInParameter(cmd, "@Code", DbType.String, one.Code);
                db.AddInParameter(cmd, "@ChoiceCreditValue", DbType.Int32, one.ChoiceCreditValue);
                db.AddInParameter(cmd, "@ExchangeValue", DbType.Int32, one.ExchangeValue);
                db.AddInParameter(cmd, "@Expire", DbType.Int32, one.Expire);
                db.AddInParameter(cmd, "@ExpirePeriodTypeID", DbType.Int64, one.ExpireTypeID);
                db.AddInParameter(cmd, "@FromDate", DbType.DateTime, one.FromDate);
                db.AddInParameter(cmd, "@OnIcon", DbType.Binary, one.OnIcon);
                db.AddInParameter(cmd, "@OffIcon", DbType.Binary, one.OffIcon);
                db.AddInParameter(cmd, "@ToDate", DbType.DateTime, one.ToDate);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExFreeTableBetUpdate", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the free table bet insert.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExFreeTableBet ExFreeTableBetInsert(ExFreeTableBet one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeFreeTableBetConfig_Insert);
                db.AddInParameter(cmd, "@Name", DbType.String, one.Name);
                db.AddInParameter(cmd, "@Code", DbType.String, one.Code);
                db.AddInParameter(cmd, "@ChoiceCreditValue", DbType.Int32, one.ChoiceCreditValue);
                db.AddInParameter(cmd, "@ExchangeValue", DbType.Int32, one.ExchangeValue);
                db.AddInParameter(cmd, "@Expire", DbType.Int32, one.Expire);
                db.AddInParameter(cmd, "@ExpirePeriodTypeID", DbType.Int64, one.ExpireTypeID);
                db.AddInParameter(cmd, "@FromDate", DbType.DateTime, one.FromDate);
                db.AddInParameter(cmd, "@ToDate", DbType.DateTime, one.ToDate);
                db.AddInParameter(cmd, "@OnIcon", DbType.Binary, one.OnIcon);
                db.AddInParameter(cmd, "@OffIcon", DbType.Binary, one.OffIcon);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        one.ID = SafeDataUtil.SafeLong(reader["ID"]);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExFreeTableBetInsert", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the free table bet delete.
        /// </summary>
        /// <param name="one">The one.</param>
        public void ExFreeTableBetDelete(ExFreeTableBet one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeFreeTableBetConfig_Delete);
                db.AddInParameter(cmd, "@ID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExFreeTableBetDelete", ex);
            }

            return;
        }
        #endregion

        #region Tab Momentum Dollar (Comp)
        /// <summary>
        /// Exes the comp get.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public List<ExComp> ExCompGet(long? id)
        {
            List<ExComp> result = new List<ExComp>();
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeCompConfig_Get);
                db.AddInParameter(cmd, "@ID", DbType.Int64, id);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        ExComp one = new ExComp();
                        one.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        one.Name = SafeDataUtil.SafeString(reader["Name"]);
                        //one.Code = SafeDataUtil.SafeString(reader["Code"]);
                        one.FromDate = SafeDataUtil.SafeDateTime(reader["FromDate"]);
                        one.ToDate = SafeDataUtil.SafeDateTime(reader["ToDate"]);
                        //one.ExpireTypeID = SafeDataUtil.SafeLong(reader["ExpirePeriodTypeID"]);
                        one.ChoiceCreditValue = SafeDataUtil.SafeInt(reader["ChoiceCreditValue"]);
                        //one.Expire = SafeDataUtil.SafeInt(reader["Expire"]);
                        one.ExchangeValue = SafeDataUtil.SafeDecimal(reader["ExchangeValue"]);
                        if (reader["OnIcon"] != DBNull.Value) one.OnIcon = reader["OnIcon"] as byte[];
                        if (reader["OffIcon"] != DBNull.Value) one.OffIcon = reader["OffIcon"] as byte[];
                        result.Add(one);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExCompInsert", ex);
            }
            return result;
        }
        /// <summary>
        /// Exes the comp update.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExComp ExCompUpdate(ExComp one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeCompConfig_Update);
                db.AddInParameter(cmd, "@ID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@Name", DbType.String, one.Name);
                //db.AddInParameter(cmd, "@Code", DbType.String, one.Code);
                db.AddInParameter(cmd, "@ChoiceCreditValue", DbType.Int32, one.ChoiceCreditValue);
                db.AddInParameter(cmd, "@ExchangeValue", DbType.Decimal, one.ExchangeValue);
                //db.AddInParameter(cmd, "@Expire", DbType.Int32, one.Expire);
                //db.AddInParameter(cmd, "@ExpirePeriodTypeID", DbType.Int64, one.ExpireTypeID);
                db.AddInParameter(cmd, "@FromDate", DbType.DateTime, one.FromDate);
                db.AddInParameter(cmd, "@ToDate", DbType.DateTime, one.ToDate);
                db.AddInParameter(cmd, "@OnIcon", DbType.Binary, one.OnIcon);
                db.AddInParameter(cmd, "@OffIcon", DbType.Binary, one.OffIcon);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExCompUpdate", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the comp insert.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExComp ExCompInsert(ExComp one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeCompConfig_Insert);
                db.AddInParameter(cmd, "@Name", DbType.String, one.Name);
                //db.AddInParameter(cmd, "@Code", DbType.String, one.Code);
                db.AddInParameter(cmd, "@ChoiceCreditValue", DbType.Int32, one.ChoiceCreditValue);
                db.AddInParameter(cmd, "@ExchangeValue", DbType.Decimal, one.ExchangeValue);
                //db.AddInParameter(cmd, "@Expire", DbType.Int32, one.Expire);
                //db.AddInParameter(cmd, "@ExpirePeriodTypeID", DbType.Int64, one.ExpireTypeID);
                db.AddInParameter(cmd, "@FromDate", DbType.DateTime, one.FromDate);
                db.AddInParameter(cmd, "@ToDate", DbType.DateTime, one.ToDate);
                db.AddInParameter(cmd, "@OnIcon", DbType.Binary, one.OnIcon);
                db.AddInParameter(cmd, "@OffIcon", DbType.Binary, one.OffIcon);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        one.ID = SafeDataUtil.SafeLong(reader["ID"]);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExCompInsert", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the comp delete.
        /// </summary>
        /// <param name="one">The one.</param>
        public void ExCompDelete(ExComp one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeCompConfig_Delete);
                db.AddInParameter(cmd, "@ID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExCompDelete", ex);
            }

            return;
        }
        #endregion

        #region Tab Match Play
        /// <summary>
        /// Exes the match play get.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public List<ExMatchPlay> ExMatchPlayGet(long? id)
        {
            List<ExMatchPlay> result = new List<ExMatchPlay>();
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeMatchPlayConfig_Get);
                db.AddInParameter(cmd, "@ID", DbType.Int64, id);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        ExMatchPlay one = new ExMatchPlay();
                        one.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        one.Name = SafeDataUtil.SafeString(reader["Name"]);
                        one.Code = SafeDataUtil.SafeString(reader["Code"]);
                        one.FromDate = SafeDataUtil.SafeDateTime(reader["FromDate"]);
                        one.ToDate = SafeDataUtil.SafeDateTime(reader["ToDate"]);
                        one.ExpireTypeID = SafeDataUtil.SafeLong(reader["ExpirePeriodTypeID"]);
                        one.ChoiceCreditValue = SafeDataUtil.SafeInt(reader["ChoiceCreditValue"]);
                        one.Expire = SafeDataUtil.SafeInt(reader["Expire"]);
                        one.ExchangeValue = SafeDataUtil.SafeInt(reader["ExchangeValue"]);
                        if (reader["OnIcon"] != DBNull.Value) one.OnIcon = reader["OnIcon"] as byte[];
                        if (reader["OffIcon"] != DBNull.Value) one.OffIcon = reader["OffIcon"] as byte[];
                        result.Add(one);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExMatchPlayInsert", ex);
            }
            return result;
        }
        /// <summary>
        /// Exes the match play update.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExMatchPlay ExMatchPlayUpdate(ExMatchPlay one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeMatchPlayConfig_Update);
                db.AddInParameter(cmd, "@ID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@Name", DbType.String, one.Name);
                db.AddInParameter(cmd, "@Code", DbType.String, one.Code);
                db.AddInParameter(cmd, "@ChoiceCreditValue", DbType.Int32, one.ChoiceCreditValue);
                db.AddInParameter(cmd, "@ExchangeValue", DbType.Int32, one.ExchangeValue);
                db.AddInParameter(cmd, "@Expire", DbType.Int32, one.Expire);
                db.AddInParameter(cmd, "@ExpirePeriodTypeID", DbType.Int64, one.ExpireTypeID);
                db.AddInParameter(cmd, "@FromDate", DbType.DateTime, one.FromDate);
                db.AddInParameter(cmd, "@OnIcon", DbType.Binary, one.OnIcon);
                db.AddInParameter(cmd, "@OffIcon", DbType.Binary, one.OffIcon);
                db.AddInParameter(cmd, "@ToDate", DbType.DateTime, one.ToDate);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExMatchPlayUpdate", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the match play insert.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExMatchPlay ExMatchPlayInsert(ExMatchPlay one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeMatchPlayConfig_Insert);
                db.AddInParameter(cmd, "@Name", DbType.String, one.Name);
                db.AddInParameter(cmd, "@Code", DbType.String, one.Code);
                db.AddInParameter(cmd, "@ChoiceCreditValue", DbType.Int32, one.ChoiceCreditValue);
                db.AddInParameter(cmd, "@ExchangeValue", DbType.Int32, one.ExchangeValue);
                db.AddInParameter(cmd, "@Expire", DbType.Int32, one.Expire);
                db.AddInParameter(cmd, "@ExpirePeriodTypeID", DbType.Int64, one.ExpireTypeID);
                db.AddInParameter(cmd, "@FromDate", DbType.DateTime, one.FromDate);
                db.AddInParameter(cmd, "@ToDate", DbType.DateTime, one.ToDate);
                db.AddInParameter(cmd, "@OnIcon", DbType.Binary, one.OnIcon);
                db.AddInParameter(cmd, "@OffIcon", DbType.Binary, one.OffIcon);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        one.ID = SafeDataUtil.SafeLong(reader["ID"]);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExMatchPlayInsert", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the match play delete.
        /// </summary>
        /// <param name="one">The one.</param>
        public void ExMatchPlayDelete(ExMatchPlay one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeMatchPlayConfig_Delete);
                db.AddInParameter(cmd, "@ID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExMatchPlayDelete", ex);
            }

            return;
        }
        #endregion

        #region Tab Definition
        /// <summary>
        /// Exes the definition get.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public List<ExDefinition> ExDefinitionGet(long? id)
        {
            List<ExDefinition> result = new List<ExDefinition>();
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeDefinition_Get);
                db.AddInParameter(cmd, "@TierID", DbType.Int64, id);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        ExDefinition one = new ExDefinition();
                        one.TierID = SafeDataUtil.SafeLong(reader["TierID"]);
                        one.Name = SafeDataUtil.SafeString(reader["Name"]);
                        one.MaxPeriodExchange = SafeDataUtil.SafeLong(reader["MaxPeriodExchange"]);
                        result.Add(one);
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExDefinitionInsert", ex);
            }
            return result;
        }
        /// <summary>
        /// Exes the definition insert.
        /// </summary>
        /// <param name="one">The one.</param>
        /// <returns></returns>
        public ExDefinition ExDefinitionInsert(ExDefinition one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeDefinition_Insert);
                db.AddInParameter(cmd, "@TierID", DbType.Int64, one.TierID);
                db.AddInParameter(cmd, "@MaxPeriodExchange", DbType.Int64, one.MaxPeriodExchange);
                db.AddInParameter(cmd, "@Active", DbType.Boolean, one.Active);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExDefinitionInsert", ex);
            }

            return one;
        }
        /// <summary>
        /// Exes the definition delete.
        /// </summary>
        /// <param name="one">The one.</param>
        public void ExDefinitionDelete(ExDefinition one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeDefinition_Delete);
                db.AddInParameter(cmd, "@TierID", DbType.Int64, one.TierID);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("WebApp", "ChoiceCreditDAL.ExDefinitionDelete", ex);
            }

            return;
        }
        /// <summary>
        /// Looks up available tier get.
        /// </summary>
        /// <returns></returns>
        public List<LookUpType> LookUpAvailableTierGet()
        {
            List<LookUpType> result = null;
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeDefinition_AvailableTier_Get);
                result = new List<LookUpType>();
                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        LookUpType data = new LookUpType();
                        data.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        data.Name = SafeDataUtil.SafeString(reader["Name"]);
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

        /// <summary>
        /// Looks up type expire get.
        /// </summary>
        /// <returns></returns>
        public List<LookUpType> LookUpTypeExpireGet()
        {
            List<LookUpType> result = null;
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_ExchangeExpirePeriodType_Get);
                result = new List<LookUpType>();
                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        LookUpType data = new LookUpType();
                        data.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        data.Name = SafeDataUtil.SafeString(reader["Name"]);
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
    }
}
