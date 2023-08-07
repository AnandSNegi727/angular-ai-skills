using ATI.Loyalty.Common.Data.TVPs;
using ATI.Loyalty.Common.Shared;
using BUSINESS.Interfaces;
using Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Transactions;

namespace ATI.Loyalty.WebApp.Business
{
    public class DashBoardBucketAwardDAL : IDashboardBucketAwardDAL
    {

        #region Constant values

        // SQL Parameters
        private const string Player_ID = "PlayerID";
        private const string RecordSeed = "iRecordSeed";
        private const string RecordCount = "iRecordCount";
        private const string Status_List = "StatusList";
        private const string DAP_OverRide_Permission = "DAPOverRidePermission";
        private const string SortDesc = "iSortDesc";
        private const string Bucket_Award_Name = "BucketAwardName";
        private const string TBucketViewIDs = "@tBucketViewIDs";
		private const string TProperties = "tProperties";
        private const string TBucketAwardTypeID = "tBucketAwardTypeID";
        private const string IsAssignedFromGroupsOption = "IsAssignedFromGroupsOption";
        private const string CORP_PROPS = "CorpProps";
        private const string Start_Date = "StartDate";
        private const string End_Date = "EndDate";
        private const string STATUS = "Status";
        private const string AMOUNT = "Amount";
        private const string BUCKET_VIEW = "BucketView";
        private const string Bucket_Award_Type_ID = "BucketAwardTypeID";
        private const string Bucket_Award_ID = "BucketAwardID";
        private const string Bucket_Award_Id_PARAM = "@BucketAwardId";
        private const string Is_Private = "IsPrivate";
        private const string Is_Kiosk = "IsKiosk";
        private const string BucketViewID = "BucketViewID";
        private const string Bucket_Award_Transaction_ID = "BucketAwardTransactionID";
        private const string START_DATE_PARAM = "StartDate";
        private const string END_DATE_PARAM = "EndDate";

        // Stored Procedures
        private const string USP_UC_X_BucketAwardReason_Get = "dbo.usp_UC_X_BucketAwardReason_Get";
        private const string USP_UC_PL_BucketAward_Get_ActiveByPlayer = "dbo.USP_UC_PL_BucketAward_Get_ActiveByPlayer";
        private const string USP_UC_PL_BucketAward_Get_NotAssignedByPlayer = "dbo.USP_UC_PL_BucketAward_Get_NotAssignedByPlayer";
        private const string USP_UC_PL_BucketAwardTransaction_Get = "dbo.USP_UC_PL_BucketAwardTransaction_Get";
        private const string USP_UC_PL_BucketAward_Insert = "dbo.usp_UC_PL_BucketAward_Insert";
        private const string USP_UC_PL_BucketAward_GetByBucketAward_ID = "dbo.USP_UC_PL_BucketAward_GetByBucketAwardID";
        private const string USP_UC_X_Property_CurrentDatetime = "dbo.usp_UC_X_Property_CurrentDatetime";
        private const string USP_UC_PL_PlayerAward_Batch_Active = "USP_UC_PL_PlayerAward_Batch_Active";
        private const string USP_UC_PL_PlayerAward_Void = "dbo.USP_UC_PL_PlayerAward_Void";
        private const string UC_X_BucketAwardExclusion_GetByBucketAwardTypeId = "dbo.UC_X_BucketAwardExclusion_GetByBucketAwardTypeId";
        
        #endregion
        #region GetBucketAwardByPlayerID
        /// <summary>
        /// Gets the bucket award reason.
        /// </summary>
        /// <returns></returns>
        public DataSet GetBucketAwardReason()
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_X_BucketAwardReason_Get);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());              
            }

            return ds;

        }

        /// <summary>
        /// Gets the bucket award.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="Status">The status.</param>
        /// <param name="DAPOverRidePermission">if set to <c>true</c> [dap over ride permission].</param>
        /// <param name="recordCount">Row count</param>
        /// <param name="recordSkip">Skip count</param>
        /// <returns>List of bucket wards</returns>
        public List<BucketAward> GetBucketAward(long PlayerID, string Status, bool DAPOverRidePermission, int recordSkip, int recordCount, List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null)
        {
            List<BucketAward> bucketAwards = new List<BucketAward>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_BucketAward_Get_ActiveByPlayer);
                if (PlayerID != 0)
                    db.AddInParameter(dbCommand, Player_ID, DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, RecordSeed, DbType.Int32, recordSkip);
                db.AddInParameter(dbCommand, RecordCount, DbType.Int32, recordCount);
                db.AddInParameter(dbCommand, Status_List, DbType.AnsiString, Status);
                db.AddInParameter(dbCommand, DAP_OverRide_Permission, DbType.Boolean, DAPOverRidePermission);
                db.AddInParameter(dbCommand, SortDesc, DbType.Boolean, 0);

                if (!string.IsNullOrWhiteSpace(bucketAwardName))
                    db.AddInParameter(dbCommand, Bucket_Award_Name, DbType.AnsiString, bucketAwardName);

                if (bucketViewId != null && bucketViewId.Count > 0)
                {
                    var itemsToPass = bucketViewId.Select(b => new BucketViewIdDetail() { BucketViewId = b });
                    TVP_BucketViewId dataPointStatusTvp = new TVP_BucketViewId(ATI.Loyalty.Common.Shared.GlobalConstants.BucketViewId_TVP);
                    dataPointStatusTvp.AddRange(itemsToPass);
                    dbCommand.Parameters.Add(dataPointStatusTvp.GetInputParameter<BucketViewIdDetail>("@tBucketViewIDs", itemsToPass));
                }

                if (propertyIds != null && propertyIds.Count > 0)
                {
                    var itemsToPassProp = propertyIds.Select(b => new PropertyIdDetail() { PropertyId = b });
                    TVP_PropertyId dataPointStatusTvpProp = new TVP_PropertyId(TProperties);
                    dataPointStatusTvpProp.AddRange(itemsToPassProp);
                    dbCommand.Parameters.Add(dataPointStatusTvpProp.GetInputParameter<PropertyIdDetail>(TProperties, itemsToPassProp));
                }

                var reader = db.ExecuteReader(dbCommand);
                while (reader.Read())
                {
                    BucketAward award = new BucketAward();
                    award.ID = Convert.ToInt64(reader[GlobalConstants.ID]);
                    award.Name = reader[GlobalConstants.NAME].ToString();
                    award.StartDate = Convert.ToDateTime(reader[Start_Date]);
                    award.EndDate = Convert.ToDateTime(reader[End_Date]);
                    award.Status = reader[STATUS].ToString();
                    award.Amount = Convert.ToDecimal(reader[AMOUNT]);
                    award.Remaining = Convert.ToDecimal(reader["Remaining"]);
                    award.PropertyName = reader["PropertyName"].ToString();
                    award.BlackOut = Convert.ToInt32(reader["BlackOut"]);
                    award.BucketAwardTypeId = Convert.ToInt64(reader[Bucket_Award_Type_ID]);
                    award.BucketView = reader[BUCKET_VIEW].ToString();
                    award.SourceTransactionId = reader["SourceTransactionID"] == DBNull.Value ? 0 : Convert.ToInt64(reader["SourceTransactionID"]);
                    if (Convert.ToBoolean(reader[Is_Kiosk]) == true)
                    {
                        award.IsKiosk = GlobalConstants.Yes;
                    }
                    else
                    {
                        award.IsKiosk = string.Empty;
                    }
                    if (Convert.ToBoolean(reader[Is_Private]) == true)
                        award.IsPrivate = GlobalConstants.Yes;
                    else
                        award.IsPrivate = GlobalConstants.No;

                    bucketAwards.Add(award);                    
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return bucketAwards;

        }

        /// <summary>
        /// Gets the not assigned bucket award.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="status">The status.</param>
        /// <returns>List of bucket wards</returns>
        public List<BucketAward> GetNotAssignedBucketAward(long PlayerID, string status, int recordSkip, int recordCount, bool? IsPrivate, List<short> bucketViewId = null, 
                                                           List<int> propertyIds = null, string bucketAwardName = null, DateTime ? startDate = null, DateTime? endDate = null,
                                                           List<long> awardIds = null, bool? isKiosk = null, bool isAdvanceSearch = false)
        {
            List<BucketAward> bucketAwards = new List<BucketAward>();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                SqlDatabase database = new SqlDatabase(db.ConnectionString);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_BucketAward_Get_NotAssignedByPlayer);
                if (PlayerID != 0)
                    database.AddInParameter(dbCommand, GlobalConstants.PLAYER_ID, DbType.Int64, PlayerID);
                database.AddInParameter(dbCommand, Status_List, DbType.String, status);
                database.AddInParameter(dbCommand, RecordSeed, DbType.Int32, recordSkip);
                database.AddInParameter(dbCommand, RecordCount, DbType.Int32, recordCount);
                database.AddInParameter(dbCommand, SortDesc, DbType.Boolean, 0);

                if (!string.IsNullOrWhiteSpace(bucketAwardName))
                    database.AddInParameter(dbCommand, Bucket_Award_Name , DbType.AnsiString, bucketAwardName);
                if(IsPrivate.HasValue)
                    database.AddInParameter(dbCommand, Is_Private, DbType.Boolean, IsPrivate);

                if (bucketViewId != null && bucketViewId.Count > 0)
                {
                    var itemsToPass = bucketViewId.Select(b => new BucketViewIdDetail() { BucketViewId = b });
                    TVP_BucketViewId dataPointStatusTvp = new TVP_BucketViewId(ATI.Loyalty.Common.Shared.GlobalConstants.BucketViewId_TVP);
                    dataPointStatusTvp.AddRange(itemsToPass);
                    dbCommand.Parameters.Add(dataPointStatusTvp.GetInputParameter<BucketViewIdDetail>( TBucketViewIDs, itemsToPass));
                }

                if (propertyIds != null && propertyIds.Count > 0)
                {
                    var itemsToPassProp = propertyIds.Select(b => new PropertyIdDetail() { PropertyId = b });
                    TVP_PropertyId dataPointStatusTvpProp = new TVP_PropertyId(TProperties);
                    dataPointStatusTvpProp.AddRange(itemsToPassProp);
                    dbCommand.Parameters.Add(dataPointStatusTvpProp.GetInputParameter<PropertyIdDetail>(TProperties, itemsToPassProp));
                }
                if (awardIds != null && awardIds.Count > 0)
                {
                    DataTable dtBucketAwardTypes = new DataTable();
                    dtBucketAwardTypes.Columns.Add(Bucket_Award_Type_ID, typeof(long));
                    foreach (var awardId in awardIds)
                    {
                        dtBucketAwardTypes.Rows.Add(awardId);
                    }
                    database.AddInParameter(dbCommand, TBucketAwardTypeID, SqlDbType.Structured, dtBucketAwardTypes);
                }
                if (startDate.HasValue)
                    database.AddInParameter(dbCommand, START_DATE_PARAM, DbType.DateTime, startDate.Value);
                if (endDate.HasValue)
                    database.AddInParameter(dbCommand, END_DATE_PARAM, DbType.DateTime, endDate.Value);
                if (isKiosk.HasValue)
                    database.AddInParameter(dbCommand, Is_Kiosk, DbType.Boolean, isKiosk.Value);
                database.AddInParameter(dbCommand, IsAssignedFromGroupsOption, DbType.Boolean, isAdvanceSearch);
                var reader = database.ExecuteReader(dbCommand);
                while (reader.Read())
                {
                    BucketAward award = new BucketAward();
                    award.ID = Convert.ToInt64(reader[GlobalConstants.ID]);
                    award.Name = reader[GlobalConstants.NAME].ToString();
                    award.StartDate = Convert.ToDateTime(reader[Start_Date]);
                    award.EndDate = Convert.ToDateTime(reader[End_Date]);
                    award.Amount = Convert.ToDecimal(reader[AMOUNT]);
                    award.PropertyName = reader[GlobalConstants.PROPERTY_NAME].ToString();
                    if (isAdvanceSearch)
                    {
                        award.CorpProps = Convert.ToString(reader[CORP_PROPS]);
                    }
                    award.BucketView = reader[BUCKET_VIEW].ToString();
                    if (Convert.ToBoolean(reader[Is_Kiosk]) == true)
                    {
                        award.IsKiosk = GlobalConstants.Yes;
                    }
                    else
                    {
                        award.IsKiosk = string.Empty;
                    }

                    if (Convert.ToBoolean(reader[Is_Private]) == true)
                        award.IsPrivate = GlobalConstants.Yes;
                    else
                        award.IsPrivate = GlobalConstants.No;

                    award.BucketViewId = Convert.ToInt32(reader[BucketViewID]);
                    bucketAwards.Add(award);                    
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return bucketAwards;

        }

        /// <summary>
        /// Gets the bucket award transaction.
        /// </summary>
        /// <param name="bucketAwardId">The bucket award identifier.</param>
        /// <returns></returns>
        public DataSet GetBucketAwardTransaction(long bucketAwardId)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_BucketAwardTransaction_Get);
                if (bucketAwardId != 0)
                    db.AddInParameter(dbCommand, Bucket_Award_ID, DbType.Int64, bucketAwardId);
                ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    ds.Tables[0].DefaultView.Sort = "TransactionDateTime asc";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return ds;

        }
        #endregion

        /// <summary>
        /// Usps the uc pl bucket award insert.
        /// </summary>
        /// <param name="bucketAwardTypeId">The bucket award type identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <param name="startDate">Award Start Date</param>
        /// <param name="endDate">Award End Date</param>
        /// <returns></returns>
        public long usp_UC_PL_BucketAward_Insert(long bucketAwardTypeId, long playerId, int createdBy, long defaultProperty, DateTime startDate, DateTime endDate)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(USP_UC_PL_BucketAward_Insert);
            try
            {
                db.AddInParameter(dbCommand, Bucket_Award_Type_ID, DbType.Int64, bucketAwardTypeId);
                db.AddInParameter(dbCommand, Player_ID , DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.Int32, createdBy);
                db.AddInParameter(dbCommand, "@DefaultPropertyID", DbType.Int64, defaultProperty);
                db.AddInParameter(dbCommand, Start_Date, DbType.DateTime, startDate);
                db.AddInParameter(dbCommand, End_Date, DbType.DateTime, endDate);

                return Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return 0;
            }
        }

        /// <summary>
        /// Usps the uc pl bucket award get by bucket award identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="bucketTransId">The bucket trans identifier.</param>
        /// <returns></returns>
        public DataSet USP_UC_PL_BucketAward_GetByBucketAwardID(long? BucketAwardId, long? bucketTransId)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_BucketAward_GetByBucketAward_ID);
                if (BucketAwardId != null)
                    db.AddInParameter(dbCommand, Bucket_Award_Id_PARAM, DbType.Int64, BucketAwardId);
                if (bucketTransId != null)
                    db.AddInParameter(dbCommand, Bucket_Award_Transaction_ID, DbType.Int64, bucketTransId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ds;
        }

        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public DateTime usp_UC_X_Property_CurrentDatetime(long propertyID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(USP_UC_X_Property_CurrentDatetime);
            try
            {
                db.AddInParameter(dbCommand, "@propertyID", DbType.Int64, propertyID);
                DateTime iret = Convert.ToDateTime(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return DateTime.Now;
            }
        }

        /// <summary>
        /// Gets the void uploaded award batch.
        /// </summary>
        /// <param name="BatchId">The batch identifier.</param>
        /// <returns></returns>
        public DataSet GetVoidUploadedAwardBatch(long? BatchId, int Skip = 0, int Top = 50)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PlayerAward_Batch_Active);
                db.AddInParameter(dbCommand, "@BatchId", DbType.Int64, BatchId);
                db.AddInParameter(dbCommand, "@Top", DbType.Int32, Top);
                db.AddInParameter(dbCommand, "@Skip", DbType.Int64, Skip);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return ds;

        }

        /// <summary>
        /// Buckets the award void.
        /// </summary>
        /// <param name="batchId">The batch id.</param>
        /// <param name="updatedby">The updatedby.</param>
        /// <param name="bucketAwardID">the bucket award id</param>
        /// <param name="userPropertyId">the user property  id</param>
        /// <param name="isDapOverrideGranted">is dap override granted</param>
        /// <returns></returns>
        public long VoidUploadedAwardBatch(long? batchId, long? bucketAwardID, long UpdatedBy, long userPropertyId, bool isDapOverrideGranted)
        {
            long processedCount = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                    using (DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_PL_PlayerAward_Void))
                    {
                        if (batchId.HasValue)
                            db.AddInParameter(dbCommand, "@BatchID", DbType.Int64, batchId);
                        db.AddInParameter(dbCommand, "@UpdatedBy", DbType.Int32, UpdatedBy);
                        if (bucketAwardID.HasValue)
                            db.AddInParameter(dbCommand, Bucket_Award_ID, DbType.Int64, bucketAwardID);
                        db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, userPropertyId);
                        db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, isDapOverrideGranted);
                        db.AddOutParameter(dbCommand, "@ProcessedPlayerCount ", DbType.Int64, 0);

                        db.ExecuteScalar(dbCommand);
                        //processedCount = Convert.ToInt64(db.GetParameterValue(dbCommand, "@ProcessedPlayerCount"));
                        //TODO: Above statement is returning an error "An SqlParameter with ParameterName '@ProcessedPlayerCount' is not contained by this SqlParameterCollection.". That is why fetching output value like next line code. 
                        processedCount = Convert.ToInt64(dbCommand.Parameters[dbCommand.Parameters.Count - 1].Value);
                        scope.Complete();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return processedCount;
        }

        /// <summary>
        /// Gets the bucket award exculsion.
        /// </summary>
        /// <param name="BucketAwardTypeID">The bucket award type identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetBucketAwardExculsion(long BucketAwardTypeID, long playerId)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(UC_X_BucketAwardExclusion_GetByBucketAwardTypeId);
                db.AddInParameter(dbCommand, Bucket_Award_Type_ID, DbType.Int64, BucketAwardTypeID);
                db.AddInParameter(dbCommand, GlobalConstants.PLAYER_ID, DbType.Int64, playerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return ds;

        }
    }
}