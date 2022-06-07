using System;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Reflection;
using System.Transactions;
using System.Data.SqlClient;
using BUSINESS.PlayerArchiveModels;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using ATI.Loyalty.Common.Shared.Interface;
using ATI.Loyalty.Common.Shared.Enum;

namespace BUSINESS.DAL
{
    public class ConfigurationPlayerArchiveDAL
    {

        private readonly Database _db;

        private readonly ILoggingManagerWrapper _loggerDebug;

        #region String Constant

        private const string SaveBulkPlayerArchives = "SaveBulkPlayerArchive";
        private const string SaveAndUpdateConfigurationPlayerArchiveDAL = "SaveAndUpdateConfigurationPlayerArchiveDAL";
        private const string SaveAndUpdateSchedulePlayerArchiveDAL = "SaveAndUpdateSchedulePlayerArchiveDAL";

        #endregion

        #region "Proc Constant "

        private const string UspPlayerArchivingRuleEventsSel = "usp_PlayerArchivingRuleEvents_sel";

        private const string UspPlayerArchivingDetailsMassUploadIns = "usp_PlayerArchivingDetailsMassUpload_ins";

        private const string UspPlayerArchivingDoNotArchiveMassUploadIns = "usp_PlayerArchivingDoNotArchiveMassUpload_ins";

        private const string UspPlayerArchivingRuleMrg = "usp_PlayerArchivingRule_mrg";

        private const string UspPlayerArchivingSchedulesMrg = "usp_PlayerArchivingSchedules_mrg";

        private const string UspPlayerArchivingSchedulesSel = "usp_PlayerArchivingSchedules_sel";

        #endregion

        #region "Proc  variable Constant "

        private const string PlayerArchivalData = "@PlayerArchivalData";
        private const string UserID = "@UserID";
        private const string OperationType = "@OperationType";
        private const string AuthorizerID = "@AuthorizerID";
        private const string PlayerArchivingRuleID = "@PlayerArchivingRuleID";
        private const string PlayerArchival_Rules = "@PlayerArchivalRules";
        private const string PlayerArchivingRuleName = "@PlayerArchivingRuleName";
        private const string InActivityPeriod = "@InactivityPeriod";
        private const string TimePeriodID = "@TimePeriodID";
        private const string PurgeBalance = "@PurgeBalance";
        private const string Active = "@Active";
        private const string MenuID = "@MenuID";
        private const string PlayerArchivingScheduleID = "@PlayerArchivingScheduleID";
        private const string ScheduleTypeID = "@ScheduleTypeID";
        private const string ScheduleDate = "@ScheduleDate";
        private const string ScheduleTime = "@ScheduleTime";
        private const string Frequency = "@Frequency";
        private const string Value = "@Value";
        private const string ScheduleMonth = "@ScheduleMonth";

        private const string Source = "@source";

        #endregion


        /// <summary>Initializes a new instance of the <see cref="ConfigurationPlayerArchiveDAL" /> class.</summary>
        public ConfigurationPlayerArchiveDAL(ILoggingManagerWrapper logger)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _loggerDebug = logger;


        }

        /// <summary>Gets the type of all player archival activities link.</summary>
        /// <returns></returns>
        public DataSet GetAllPlayerArchivalRuleEvents()
        {

            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.GetAllPlayerArchivalRuleEvents.Start");
            var ds = new DataSet();
            try
            {

                DbCommand dbCommand = _db.GetStoredProcCommand(UspPlayerArchivingRuleEventsSel);

                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                throw ex;
            }
            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.GetAllPlayerArchivalRuleEvents.End");
            return ds;

        }


        /// <summary>Save Configuration settings and update.</summary>
        /// <param name="PlayerArchiveData">The player archive Data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="OperationType">OperationType.</param>
        /// 
        /// <returns>it will return total upload record and processed record and no of error and error list</returns>
        public DataSet SaveBulkPlayerArchive(DataTable playerArchiveData, Int32 userId, string operationType, string authorizerId, string source)
        {
            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.SaveBulkPlayerArchive.Start");

            DataSet ds = new DataSet();
            string procName = string.Empty;
            if (operationType.Equals(PlayerArchiveOperationTypeEnum.ArchiveBulk.GetDescription(),StringComparison.InvariantCultureIgnoreCase) 
                || operationType.Equals(PlayerArchiveOperationTypeEnum.Archive.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
                || operationType.Equals(PlayerArchiveOperationTypeEnum.UnArchiveBulk.GetDescription(), StringComparison.InvariantCultureIgnoreCase)
                || operationType.Equals(PlayerArchiveOperationTypeEnum.UnArchive.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
            {
                procName = UspPlayerArchivingDetailsMassUploadIns;
            }
            else
            {
                procName = UspPlayerArchivingDoNotArchiveMassUploadIns;
            }


            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            //long save = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(procName))

                    {
                        database.AddInParameter(dbCommand, PlayerArchivalData, SqlDbType.Structured, playerArchiveData);
                        database.AddInParameter(dbCommand, UserID, DbType.Int64, userId);
                        database.AddInParameter(dbCommand, OperationType, DbType.String, operationType);
                        database.AddInParameter(dbCommand, AuthorizerID, DbType.String, authorizerId);
                        database.AddInParameter(dbCommand, Source, DbType.String, source);
                        dbCommand.CommandTimeout = 300;
                        ds = database.ExecuteDataSet(dbCommand);
                        
                        scope.Complete();

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, SaveBulkPlayerArchives, ex.ToString());
            }

            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.SaveBulkPlayerArchive.End");
            return ds;
        }

        /// <summary>Save Configuration settings and update.</summary>
        /// <param name="PlayerConfugurationActivityData">The Configuration Activity Data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        public int SaveAndUpdatePlayerArchiveConfiguration(DataTable playerConfugurationActivityData, Int32 userId, int playerArchivingRuleID, int menudId, string playerArchivingRuleName, int inActivityPeriod, int timePeriodID, bool purgeBalance, bool activee)
        {
            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.SaveAndUpdatePlayerArchiveConfiguration.Start");

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            long save = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(UspPlayerArchivingRuleMrg))
                    {
                        SqlParameter parameter = new SqlParameter(PlayerArchivingRuleID, SqlDbType.SmallInt, 250)
                        {
                            Direction = ParameterDirection.InputOutput
                        };
                        if (playerArchivingRuleID == 0)
                        {
                            parameter.Value = 0;
                        }
                        else
                        {
                            parameter.Value = playerArchivingRuleID;
                        }

                        dbCommand.Parameters.Add(parameter);
                        database.AddInParameter(dbCommand, PlayerArchival_Rules, SqlDbType.Structured, playerConfugurationActivityData);
                        database.AddInParameter(dbCommand, PlayerArchivingRuleName, DbType.String, playerArchivingRuleName);
                        database.AddInParameter(dbCommand, InActivityPeriod, DbType.Int64, inActivityPeriod);
                        database.AddInParameter(dbCommand, TimePeriodID, DbType.Int64, timePeriodID);
                        database.AddInParameter(dbCommand, PurgeBalance, DbType.Int64, purgeBalance);
                        database.AddInParameter(dbCommand, Active, DbType.Boolean, activee);
                        database.AddInParameter(dbCommand, UserID, DbType.Int64, userId);
                        database.AddInParameter(dbCommand, MenuID, DbType.Int32, menudId);
                        save = DBUtil.Parse<Int64>(database.ExecuteNonQuery(dbCommand));
                        playerArchivingRuleID = Convert.ToInt32(dbCommand.Parameters[PlayerArchivingRuleID].Value);
                        scope.Complete();

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, SaveAndUpdateConfigurationPlayerArchiveDAL, ex.ToString());
            }

            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.SaveAndUpdatePlayerArchiveConfiguration.End");
            return playerArchivingRuleID;
        }

        /// <summary>Save Schedule insert and update.</summary>
        /// <param name="PlayerScheduleData">The Schedule Data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        public int SaveAndUpdateSchedule(PlayerArchivingSchedule playerScheduleobj)
        {
            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.SaveAndUpdateSchedule.Start");

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            int playerArchivingScheduleID = 0;

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {

                    using (DbCommand dbCommand = db.GetStoredProcCommand(UspPlayerArchivingSchedulesMrg))
                    {
                        SqlParameter parameter = new SqlParameter(PlayerArchivingScheduleID, SqlDbType.Int, 250)
                        {
                            Direction = ParameterDirection.InputOutput

                        };
                        if (playerScheduleobj.PlayerArchivingScheduleID != 0)
                        {
                            parameter.Value = playerScheduleobj.PlayerArchivingScheduleID;
                        }
                        else
                        {
                            parameter.Value = DBNull.Value;
                        }

                        dbCommand.Parameters.Add(parameter);

                        database.AddInParameter(dbCommand, PlayerArchivingRuleID, DbType.Int64, playerScheduleobj.PlayerArchivingRuleID);
                        database.AddInParameter(dbCommand, ScheduleTypeID, DbType.Int64, playerScheduleobj.ScheduleTypeID);
                        database.AddInParameter(dbCommand, ScheduleDate, DbType.DateTime, playerScheduleobj.ScheduleDate);
                        database.AddInParameter(dbCommand, ScheduleTime, DbType.DateTime, playerScheduleobj.ScheduleTime);
                        database.AddInParameter(dbCommand, Frequency, DbType.Int64, playerScheduleobj.Frequency);
                        database.AddInParameter(dbCommand, Value, DbType.String, playerScheduleobj.Value);
                        database.AddInParameter(dbCommand, ScheduleMonth, DbType.Int32, playerScheduleobj.ScheduleMonth);
                        database.AddInParameter(dbCommand, UserID, DbType.Int64, playerScheduleobj.UserID);
                        database.AddInParameter(dbCommand, MenuID, DbType.Int64, playerScheduleobj.MenuID);

                        DBUtil.Parse<Int64>(database.ExecuteNonQuery(dbCommand));
                        playerArchivingScheduleID = Convert.ToInt32(dbCommand.Parameters[PlayerArchivingScheduleID].Value);
                        scope.Complete();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, SaveAndUpdateSchedulePlayerArchiveDAL, ex.ToString());
            }
            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.SaveAndUpdateSchedule.End");
            return playerArchivingScheduleID;
        }

        /// <summary>Get All Schedule Data.</summary>
        /// <param name="PlayerScheduleData">The Schedule Data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        public DataTable GetAllPlayerArchivalSchedule(int playerArchivingRuleID)
        {
            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.GetAllPlayerArchivalSchedule.Start");
            var dt = new DataTable();
            try
            {

                DbCommand dbCommand = _db.GetStoredProcCommand(UspPlayerArchivingSchedulesSel);
                _db.AddInParameter(dbCommand, PlayerArchivingRuleID, DbType.Int64, playerArchivingRuleID);
                dt = _db.ExecuteDataSet(dbCommand).Tables[0];
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                throw ex;
            }
            _loggerDebug.WriteInfo("ConfugurePlayerArchiveSettings.GetAllPlayerArchivalSchedule.End");
            return dt;

        }
    }
}