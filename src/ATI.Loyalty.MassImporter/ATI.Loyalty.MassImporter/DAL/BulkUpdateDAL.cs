using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Permissions;
using System.Transactions;
using System.Windows;
using Ati.BulkUpdateUtility.Entities;
using ATI.BulkUpdateUtility.Entities;
using ATI.BulkUpdateUtility.Logger;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.BulkUpdateUtility.Entities;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.MassImporter.Resources;

namespace ATI.Loyalty.BulkUpdateUtility.DAL
{
    /// <summary>
    /// Bulk Update Data Access Layer
    /// </summary>
    public class BulkUpdateDAL
    {
        private const string UcMuAwardType = "dbo.UC_MU_AwardType";
        private const string AwardTypeId = "AwardTypeId";
        private const string TransactionId = "TransactionId";
        private const string UpdatedBy = "UpdatedBy";
        private const string UpdatedDate = "UpdatedDate";
        private const string BucketType = "BucketType";
        private const string UcXBucketAwardTypeUpdate = "USP_UC_X_BucketAwardTypeUpdate";
        private const string ParamRunId = "@RunID";
        private const string ParamUpdatedBy = "@UpdatedBy";
        private const string Result = "RESULT";
        private const string UcMuPlayerAward = "dbo.UC_MU_PlayerAward";
        private const string UcMuPlCompDetail = "dbo.UC_MU_CompIssuance";
        private const string UcMuPatronClub = "dbo.UC_MU_PatronClub";
        private const string PlayerAwardId = "PlayerAwardId";
        private const string PatronAdjustmentId = "PatronAdjustmentId";
        private static int _bulkConnectionTimeout;
        private const string ParamUserPropertyId = "@UserPropertyId";
        private const string ParamIsDapOverrideGranted = "@IsDapOverrideGranted";
        /// <summary>
        /// Database Object
        /// </summary>
        private static Database db = null;

        /// <summary>
        /// Static Constructor
        /// </summary>
        static BulkUpdateDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTY_DB);
            string timeout = ConfigurationManager.AppSettings["BulkConnectionTimeout"].ToString();
            _bulkConnectionTimeout = int.TryParse(timeout, out _bulkConnectionTimeout) ? _bulkConnectionTimeout : 300;           
        }

        /// <summary>
        /// Get List Of UpdateType supported by this utility
        /// </summary>
        /// <returns></returns>
        public static List<UpdateType> ListUpdateTypes()
        {
            List<UpdateType> retList = new List<UpdateType>();

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_UpdateType_GetAll");

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        UpdateType item = new UpdateType();
                        item.ID = safeData.SafeLong(reader["ID"], 0);
                        item.Name = safeData.SafeString(reader["Name"]);
                        item.Description = safeData.SafeString(reader["Description"]);

                        retList.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                retList.Clear();
            }

            return retList;
        }

        /// <summary>
        /// Get List Of Batch ID / Run ID / Execution ID
        /// </summary>
        /// <returns></returns>
        public static List<OnboardingRun> ListPreviousBulkUpdates()
        {
            List<OnboardingRun> retList = new List<OnboardingRun>();

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_OnboardingRun_GetAll");

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        OnboardingRun item = new OnboardingRun();
                        item.RunID = safeData.SafeLong(reader["RunId"], 0);
                        item.FileName = safeData.SafeString(reader["FileName"]);
                        //item.Description = safeData.SafeString(reader["UpdateType"]);
                        item.UpdateType = safeData.SafeLong(reader["UpdateType"], 0);
                        retList.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                retList.Clear();
            }

            return retList;
        }

        /// <summary>
        /// Get Update Type by Batch ID / Run ID / Execution
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        public static long GetUpdateType(long runId)
        {
            long updateTypdID = 0;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_Batch_GetDetails");
                db.AddInParameter(dbCommand, "@runId", DbType.Int64, runId);
                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        updateTypdID = safeData.SafeLong(reader[0], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                updateTypdID = 0;
            }

            return updateTypdID;
        }

        /// <summary>
        /// Get Uploaded Record Count by UpdateType/UploadType
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="updateType"></param>
        /// <returns></returns>
        public static int UploadedRecordCount(long runId, long updateType)
        {
            int count = 0;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_Batch_GetCount");
                db.AddInParameter(dbCommand, "@runId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@updateType", DbType.Int64, updateType);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        count = safeData.SafeInt(reader[0], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                count = 0;
            }

            return count;
        }

        /// <summary>
        ///  Get New Batch ID / Run ID / Execution ID for New Upload 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="uploadTypeId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static long CreateRun(string fileName, long uploadTypeId, string userId, long propertyID)
        {
            long runId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_OnboardingRun_Insert");
                db.AddInParameter(dbCommand, "UpdateType", DbType.Int64, uploadTypeId);
                db.AddInParameter(dbCommand, "FileName", DbType.String, fileName);
                db.AddInParameter(dbCommand, "CreatedBy", DbType.String, userId);
                db.AddInParameter(dbCommand, "CreatedDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, UpdatedBy, DbType.String, userId);
                db.AddInParameter(dbCommand, UpdatedDate, DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "Active", DbType.Boolean, true);
                db.AddInParameter(dbCommand, "UploadStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "PushStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "RunStatusDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "PropertyID", DbType.Int64, propertyID);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        runId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                runId = -1;
            }

            return runId;
        }

        /// <summary>
        /// Inserts the address.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="UniversalID">The universal identifier.</param>
        /// <param name="Address1">The address1.</param>
        /// <param name="Address2">The address2.</param>
        /// <param name="Address3">The address3.</param>
        /// <param name="City">The city.</param>
        /// <param name="state">The state.</param>
        /// <param name="zip">The zip.</param>
        /// <param name="zip4">The zip4.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="Primary">The primary.</param>
        /// <param name="CountryCode">The country code.</param>
        /// <param name="Active">The active.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="Preferred">The preferred.</param>
        /// <returns></returns>
        public static long InsertAddress(AddressNCOA objAddress)
        {
            long addressId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_PatronAddress_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, objAddress.RunId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, objAddress.UniversalPlayerID);
                db.AddInParameter(dbCommand, "@AdressType", DbType.String, objAddress.AddressType);
                if (objAddress.Address1 != string.Empty)
                    db.AddInParameter(dbCommand, "@Address1", DbType.String, objAddress.Address1);
                if (objAddress.Address2 != string.Empty)
                    db.AddInParameter(dbCommand, "@Address2", DbType.String, objAddress.Address2);
                if (objAddress.Address3 != string.Empty)
                    db.AddInParameter(dbCommand, "@Address3", DbType.String, objAddress.Address3);
                if (objAddress.Zip != string.Empty)
                    db.AddInParameter(dbCommand, "@Zip", DbType.String, objAddress.Zip);
                if (objAddress.Zip4 != string.Empty)
                    db.AddInParameter(dbCommand, "@zip4", DbType.String, objAddress.Zip4);
                if (objAddress.City != string.Empty)
                    db.AddInParameter(dbCommand, "@City", DbType.String, objAddress.City);
                if (objAddress.State != string.Empty)
                    db.AddInParameter(dbCommand, "@State", DbType.String, objAddress.State);
                if (objAddress.CountryCode != string.Empty)
                    db.AddInParameter(dbCommand, "@CountryCode", DbType.String, objAddress.CountryCode);

                db.AddInParameter(dbCommand, "@Status", DbType.String, objAddress.Status);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, objAddress.ProcessStatus);
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, objAddress.ProcessStatusDate);
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, null);
                if (objAddress.Primary != string.Empty)
                    db.AddInParameter(dbCommand, "@Primary", DbType.String, objAddress.Primary);
                if (objAddress.Active != string.Empty)
                    db.AddInParameter(dbCommand, "@Active", DbType.String, objAddress.Active);
                if (objAddress.UpdatedBy != string.Empty)
                    db.AddInParameter(dbCommand, ParamUpdatedBy, DbType.String, objAddress.UpdatedBy);
                if (objAddress.Preferred != string.Empty)
                    db.AddInParameter(dbCommand, "@Preferred", DbType.String, objAddress.Preferred);
                if (objAddress.Comment != string.Empty)
                    db.AddInParameter(dbCommand, "@UploadComment", DbType.String, objAddress.Comment);
                db.AddInParameter(dbCommand, "@CommentPriorityId", DbType.Int64, objAddress.CommentPriorityId);
                db.AddInParameter(dbCommand, "@CommentExpirationDate", DbType.DateTime, objAddress.CommentExpirationDate);
                db.AddInParameter(dbCommand, "@CommentDepartmentId", DbType.Int64, (objAddress.CommentDepartmentId > 0) ? objAddress.CommentDepartmentId : null);
                db.AddInParameter(dbCommand, "@CommentLocationId", DbType.Int64, (objAddress.CommentLocationId > 0) ? objAddress.CommentLocationId : null);
                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        addressId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {objAddress.RunId}: {ex.ToString()}");
                addressId = -1;
            }

            return addressId;
        }

        /// <summary>
        /// Insert Patron Phone
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="UniversalID"></param>
        /// <param name="country"></param>
        /// <param name="areaCode"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="callToPhone"></param>
        /// <param name="excludePhone"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static long InsertPhone(long runId, string UniversalID, string country, string areaCode, string phoneNumber, string callToPhone, string excludePhone, string userId)
        {
            long patronTelephoneId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_PatronPhone_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalID);
                db.AddInParameter(dbCommand, "@PhoneDesignation", DbType.String, null); //TODO:
                db.AddInParameter(dbCommand, "@Primary", DbType.String, null);
                db.AddInParameter(dbCommand, "@Country", DbType.String, country);
                db.AddInParameter(dbCommand, "@AreaCode", DbType.String, areaCode);
                db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phoneNumber);
                db.AddInParameter(dbCommand, "@CallToPhone", DbType.String, callToPhone);
                db.AddInParameter(dbCommand, "@ExcludePhone", DbType.String, excludePhone);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, null);
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, null);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronTelephoneId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                patronTelephoneId = -1;
            }

            return patronTelephoneId;
        }

        /// <summary>
        /// Insert Patron Tier
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="UniversalID"></param>
        /// <param name="TierID"></param>
        /// <param name="expiryDate"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static long InsertTier(List<PlayerTier> lstPlayerTier)
        {
            long id = 0;
            using (DbConnection con = db.CreateConnection())
            {
                try
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                    {
                        using (var bulkCopy = new SqlBulkCopy(con.ConnectionString, SqlBulkCopyOptions.FireTriggers))
                        {
                            bulkCopy.BatchSize = lstPlayerTier.Count;
                            bulkCopy.DestinationTableName = UcMuPatronClub;

                            var table = new DataTable();
                            var props = typeof(PlayerTier).GetProperties().Where(x => !x.Name.Equals("PatronClubId", StringComparison.InvariantCultureIgnoreCase)
                                         || !x.Name.Equals("TransactionID", StringComparison.InvariantCultureIgnoreCase)
                                       || !x.Name.Equals("IsLinkedPlayerImpacted", StringComparison.InvariantCultureIgnoreCase)
                                       ).ToList();
                            foreach (var playerTier in props)
                            {
                                bulkCopy.ColumnMappings.Add(playerTier.Name, playerTier.Name);
                                table.Columns.Add(playerTier.Name, Nullable.GetUnderlyingType(playerTier.PropertyType) ?? playerTier.PropertyType);
                            }

                            var values = new object[props.Count];
                            foreach (var item in lstPlayerTier)
                            {
                                values[0] = item.RunID;
                                values[1] = item.UniversalPlayerID;
                                values[2] = item.TierID;
                                values[3] = item.ExpireDate;
                                values[4] = item.ProcessStatus;
                                values[5] = item.ProcessStatusDate;
                                values[6] = item.Comments;
                                table.Rows.Add(values);
                            }
                            bulkCopy.BulkCopyTimeout = _bulkConnectionTimeout;
                            bulkCopy.WriteToServer(table);
                            scope.Complete();
                            id = 1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "BulkUploadDAL", $"{ex.ToString()}");
                    MessageBox.Show(Resource.PLAYERTIERUPLOADFAILED);
                }
            }
            return id;
        }

        /// <summary>
        /// Insert Patron Tier Points
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="UniversalID"></param>
        /// <param name="tierPoints"></param>
        /// <param name="tierPointEarnedDate"></param>
        /// <param name="gamingDate"></param>
        /// <param name="propertyID"></param>
        /// <returns></returns>
        public static long InsertTierPoint(long runId, string UniversalID, double tierPoints, DateTime tierPointEarnedDate, DateTime gamingDate, long propertyID)
        {
            long patronTPId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_PatronTierPointDetail_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalID);
                db.AddInParameter(dbCommand, "@TierPoints", DbType.Double, tierPoints);
                db.AddInParameter(dbCommand, "@TierPointEarnedDate", DbType.DateTime, tierPointEarnedDate);
                db.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, gamingDate);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, null);
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, null);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronTPId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                patronTPId = -1;
            }

            return patronTPId;
        }

        /// <summary>
        /// Insert Patron Comp
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="UniversalID"></param>
        /// <param name="compEarned"></param>
        /// <param name="tierPointEarnedDate"></param>
        /// <param name="gamingDate"></param>
        /// <param name="propertyID"></param>
        /// <param name="subType"></param>
        /// <returns></returns>
        public static long InsertComp(long runId, string UniversalID, double compEarned, DateTime tierPointEarnedDate, DateTime gamingDate, long propertyID, string subType)
        {
            long patronCompId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_PatronCompEarnedBalance_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalID);
                db.AddInParameter(dbCommand, "@Earned", DbType.Double, compEarned);
                db.AddInParameter(dbCommand, "@TransactionDate", DbType.DateTime, tierPointEarnedDate);
                db.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, gamingDate);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, null);
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, null);
                db.AddInParameter(dbCommand, "@SubType", DbType.String, subType);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronCompId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                patronCompId = -1;
            }

            return patronCompId;
        }

        /// <summary>
        /// Insert Patron Comments/Remark
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="universalPlayerID"></param>
        /// <param name="priorityID"></param>
        /// <param name="departmentID"></param>
        /// <param name="corpProp"></param>
        /// <param name="expirationDate"></param>
        /// <param name="user"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        public static long InsertRemarksMemos(long runId, string universalPlayerID, long priorityID, long departmentID, string corpProp, DateTime expirationDate, string user, string comment)
        {
            long remarksMemosID = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_PatronComment_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerID);
                db.AddInParameter(dbCommand, "@Priority", DbType.Int64, priorityID);
                db.AddInParameter(dbCommand, "@DepartmentID", DbType.Int64, departmentID);
                db.AddInParameter(dbCommand, "@CorpProp", DbType.String, corpProp);
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, expirationDate);
                db.AddInParameter(dbCommand, "@UserID", DbType.String, user);
                db.AddInParameter(dbCommand, "@UserComment ", DbType.String, comment);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, null);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, null);
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, null);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        remarksMemosID = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                remarksMemosID = -1;
            }

            return remarksMemosID;
        }

        /// <summary>
        /// Inserts the email.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="UniversalID">The universal identifier.</param>
        /// <param name="email">The email.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="primary">The primary.</param>
        /// <param name="Active">The active.</param>
        /// <param name="ExcludeEmail">The exclude email.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="BadEmail">The bad email.</param>
        /// <param name="OptIn">The opt in.</param>
        /// <param name="GlobalPreference">The global preference.</param>
        /// <param name="ContactStatusTypeID">The contact status type identifier.</param>
        /// <param name="Preferred">The preferred.</param>
        /// <returns></returns>
        public static long InsertEmail(long runId, string UniversalID, string email, string userId, string primary, string Active, string ExcludeEmail, string updatedBy, string BadEmail, string OptIn, string GlobalPreference, string ContactStatusTypeID, string Preferred)
        {
            long patronTelephoneId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_PatronEmail_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalID);
                db.AddInParameter(dbCommand, "@Email", DbType.String, email);
                db.AddInParameter(dbCommand, "@EmailType", DbType.String, string.Empty);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, null);
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, null);
                if (primary != string.Empty)
                    db.AddInParameter(dbCommand, "@Primary", DbType.String, primary);
                if (Active != string.Empty)
                    db.AddInParameter(dbCommand, "@Active", DbType.String, Active);
                if (ExcludeEmail != string.Empty)
                    db.AddInParameter(dbCommand, "@ExcludeEmail", DbType.String, ExcludeEmail);
                if (updatedBy != string.Empty)
                    db.AddInParameter(dbCommand, ParamUpdatedBy, DbType.String, updatedBy);
                if (BadEmail != string.Empty)
                    db.AddInParameter(dbCommand, "@BadEmail", DbType.String, BadEmail);
                if (OptIn != string.Empty)
                    db.AddInParameter(dbCommand, "@OptIn", DbType.String, OptIn);
                if (GlobalPreference != string.Empty)
                    db.AddInParameter(dbCommand, "@GlobalPreference", DbType.String, GlobalPreference);
                if (ContactStatusTypeID != string.Empty)
                    db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, Convert.ToInt64(ContactStatusTypeID));
                if (Preferred != string.Empty)
                    db.AddInParameter(dbCommand, "@Preferred", DbType.String, Preferred);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronTelephoneId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                patronTelephoneId = -1;
            }

            return patronTelephoneId;
        }

        /// <summary>
        /// Insert Patron Points
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="UniversalID"></param>
        /// <param name="pointEarned"></param>
        /// <param name="pointEarnedDate"></param>
        /// <param name="gamingDate"></param>
        /// <param name="propertyId"></param>
        /// <param name="subType"></param>
        /// <returns></returns>
        public static long InsertPoint(long runId, string UniversalID, double pointEarned, DateTime pointEarnedDate, DateTime gamingDate, long propertyId, string subType)
        {
            long patronPointId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_PatronPoint_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalID);
                db.AddInParameter(dbCommand, "@Earned", DbType.Double, pointEarned);
                db.AddInParameter(dbCommand, "@TransactionDate", DbType.DateTime, pointEarnedDate);
                db.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, gamingDate);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, null);
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, null);
                db.AddInParameter(dbCommand, "@SubType", DbType.String, subType);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronPointId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                patronPointId = -1;
            }

            return patronPointId;
        }

        /// <summary>
        /// Inserts the bucket adjustment.
        /// </summary>
        /// <param name="BucketAdjustments">The bucket adjustments.</param>
        public static void InsertBucketAdjustment(List<BucketAdjustment> BucketAdjustments)
        {
            using (DbConnection con = db.CreateConnection())
            {   using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                {
                    using (var bulkCopy = new SqlBulkCopy(con.ConnectionString, SqlBulkCopyOptions.FireTriggers))
                        {
                            bulkCopy.BatchSize = BucketAdjustments.Count;
                            bulkCopy.DestinationTableName = "UC_MU_BucketAdjustment";

                            var table = new DataTable();
                            var props =
                                    typeof(BucketAdjustment).GetProperties()
                                    .Where(x => !x.Name.Equals(PatronAdjustmentId, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(TransactionId, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(UpdatedBy, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(UpdatedDate, StringComparison.InvariantCultureIgnoreCase)).ToList();

                            foreach (var adjustments in props)
                            {
                                bulkCopy.ColumnMappings.Add(adjustments.Name, adjustments.Name);
                                table.Columns.Add(adjustments.Name, Nullable.GetUnderlyingType(adjustments.PropertyType) ?? adjustments.PropertyType);
                            }

                            var values = new object[props.Count];
                            foreach (var item in BucketAdjustments)
                            {
                                values[0] = item.RunId;
                                values[1] = item.UniversalPlayerId;
                                values[2] = item.AdjustedAmount;
                                values[3] = item.TransactionDate;
                                values[4] = item.CorpProp;
                                values[5] = item.ProcessStatus;
                                values[6] = item.ProcessStatusDate;
                                values[7] = item.Comments;
                                values[8] = item.BucketView;
                                values[9] = item.Bucket;
                                values[10] = item.IsFreePlay;
                                values[11] = item.ExpirationDate;
                                values[12] = item.IsUniversal;
                                values[13] = item.CreatedBy;
                                values[14] = item.CreatedDate;
                                table.Rows.Add(values);
                            }
                            bulkCopy.BulkCopyTimeout = _bulkConnectionTimeout;
                            bulkCopy.WriteToServer(table);
                            scope.Complete();
                        }
                    }
            }
        }

        /// <summary>
        /// Insert Patron OptIn
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="universalPlayerId"></param>
        /// <param name="optinTypeId"></param>
        /// <param name="optinStatus"></param>
        /// <returns></returns>
        public static long InsertPlayerOptin(long runId, string universalPlayerId, string OptInTypeName, string OptInSubTypeName, int optinStatus)
        {
            long playerOptinId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PatronOptin_Insert");
                db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerId);
                db.AddInParameter(dbCommand, "@OptInTypeName", DbType.String, OptInTypeName);
                db.AddInParameter(dbCommand, "@OptInSubTypeName", DbType.String, OptInSubTypeName);
                db.AddInParameter(dbCommand, "@Optin", DbType.Boolean, optinStatus == 1 ? true : false);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, null);


                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        playerOptinId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                playerOptinId = -1;
            }

            return playerOptinId;
        }

        /// <summary>
        /// Insert Patron Offer
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="UniversalPlayerID"></param>
        /// <param name="OfferCode"></param>
        /// <param name="universalPlayerId"></param>
        /// <param name="BarCode"></param>
        /// <param name="ProcessStatus"></param>
        /// <param name="ProcessStatusDate"></param>
        /// <returns></returns>
        public static long InsertPlayerOffer(long runId, string universalPlayerId, long SegmentId, string BarCode)
        {
            long insertid = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_MU_PlayerOffer_Insert");
                db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, runId);

                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, universalPlayerId);
                db.AddInParameter(dbCommand, "@SegmentID", DbType.AnsiString, SegmentId);
                db.AddInParameter(dbCommand, "@BarCode", DbType.AnsiString, BarCode);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);

                var safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        insertid = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                insertid = -1;
            }

            return insertid;
        }

        public static long InsertPOSTerminalGroups(long runId, string GroupName, string CampaignCode, string SegmentName, string OfferCode)
        {
            long insertid = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_MU_POSOfferGroupMapping_Insert");
                db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@GroupName", DbType.AnsiString, GroupName);
                db.AddInParameter(dbCommand, "@CampaignCode", DbType.AnsiString, CampaignCode);
                db.AddInParameter(dbCommand, "@SegmentName", DbType.AnsiString, SegmentName);
                db.AddInParameter(dbCommand, "@OfferCode", DbType.AnsiString, OfferCode);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);

                var safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        insertid = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                insertid = -1;
            }

            return insertid;
        }
        /// <summary>
        /// Insert Offer Master template into staging table
        /// </summary>
        /// <param name="RunID"></param>
        /// <param name="CompaignCode"></param>
        /// <param name="CompaignName"></param>
        /// <param name="SegmentName"></param>
        /// <param name="OfferName"></param>
        /// <param name="ShortDescription"></param>
        /// <param name="FullDescription"></param>
        /// <param name="OfferTypeName"></param>
        /// <param name="Amount"></param>
        /// <param name="AllowPartialRedeemption"></param>
        /// <param name="OfferCode"></param>
        /// <param name="VisibleAfterDateTime"></param>
        /// <param name="AvailableStartDateTime"></param>
        /// <param name="AvailableEndDatetime"></param>
        /// <param name="CorpProp"></param>
        /// <param name="Printable"></param>
        /// <returns></returns>
        public static long InsertOfferMaster(long RunID, string CompaignCode, string CompaignName, string SegmentName, string OfferName, string ShortDescription, string FullDescription, string OfferTypeName, decimal Amount, Boolean AllowPartialRedeemption, string OfferCode, DateTime VisibleAfterDateTime, DateTime VisibleEndDateTime, DateTime AvailableStartDateTime, DateTime AvailableEndDatetime, string CorpProp, bool Printable, bool Reservable, string visibleDays)
        {
            long id = 0;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_MU_OFFERMASTER_Insert");
                db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, RunID);

                db.AddInParameter(dbCommand, "@CampaignCode", DbType.AnsiString, CompaignCode);
                db.AddInParameter(dbCommand, "@CampaignName", DbType.AnsiString, CompaignName);
                db.AddInParameter(dbCommand, "@SegmentName", DbType.AnsiString, SegmentName);
                db.AddInParameter(dbCommand, "@OfferCode", DbType.AnsiString, OfferCode);
                db.AddInParameter(dbCommand, "@OfferName", DbType.AnsiString, OfferName);
                db.AddInParameter(dbCommand, "@ShortDescription", DbType.AnsiString, ShortDescription);
                db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, FullDescription);
                db.AddInParameter(dbCommand, "@OfferTypeName", DbType.AnsiString, OfferTypeName);
                db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, Amount);
                db.AddInParameter(dbCommand, "@AllowPartialRedemption", DbType.Boolean, AllowPartialRedeemption);
                db.AddInParameter(dbCommand, "@VisibleAfterDateTime", DbType.AnsiString, VisibleAfterDateTime);
                db.AddInParameter(dbCommand, "@VisibleEndDateTime", DbType.AnsiString, VisibleEndDateTime);
                db.AddInParameter(dbCommand, "@AvailableStartDate", DbType.DateTime, AvailableStartDateTime);
                db.AddInParameter(dbCommand, "@AvailableEndDate", DbType.DateTime, AvailableEndDatetime);
                db.AddInParameter(dbCommand, "@CorpProp", DbType.AnsiString, CorpProp);
                db.AddInParameter(dbCommand, "@Printable", DbType.Boolean, Printable);
                db.AddInParameter(dbCommand, "@Reservable", DbType.Boolean, Reservable);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);
                db.AddInParameter(dbCommand, "@VisibleDays", DbType.AnsiString, visibleDays);

                var safeData = new SafeData();
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        id = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {RunID}: {ex.ToString()}");
                id = -1;
            }

            return id;
        }
        /// <summary>
        /// Insert offer black out date
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="OfferType"></param>
        /// <param name="BlackOutStartDateTime"></param>
        /// <param name="BlackOutEndDateTime"></param>
        /// <returns></returns>
        public static long InsertOfferExclusion(long runId, long OfferMasterID, DateTime BlackOutStartDateTime, DateTime BlackOutEndDateTime, string BlackOutName)
        {
            long insertid = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_MU_OfferMasterBlackOutDate_Insert]");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, OfferMasterID);
                db.AddInParameter(dbCommand, "@BlackOutStartDateTime", DbType.DateTime, BlackOutStartDateTime);
                db.AddInParameter(dbCommand, "@BlackOutEndDateTime", DbType.DateTime, BlackOutEndDateTime);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);
                db.AddInParameter(dbCommand, "@BlackOutName", DbType.AnsiString, BlackOutName);

                var safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        insertid = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                insertid = -1;
            }

            return insertid;
        }
        /// <summary>
        /// Insert offer master disclaimer
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="OfferType"></param>
        /// <param name="BlackOutStartDateTime"></param>
        /// <param name="BlackOutEndDateTime"></param>
        /// <returns></returns>
        public static long InsertOfferMasterDisclaimer(long runId, long OfferMasterID, string Desc)
        {
            long insertid = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[usp_UC_MU_OfferMasterDisclaimer_Insert]");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@OfferMasterID", DbType.Int64, OfferMasterID);
                db.AddInParameter(dbCommand, "@Decsription", DbType.AnsiString, Desc);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);

                var safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        insertid = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                insertid = -1;
            }

            return insertid;
        }
        /// <summary>
        /// Insert offer black out date
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="OfferType"></param>
        /// <param name="BlackOutStartDateTime"></param>
        /// <param name="BlackOutEndDateTime"></param>
        /// <returns></returns>
        public static void InsertBucketAwardExclusion(long runID, List<BucketAwardBlackoutDetail> blackoutDetail)
        {
            using (DbConnection con = db.CreateConnection())
            {
                try
                {

                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                    {
                        using (var bulkCopy = new SqlBulkCopy(con.ConnectionString, SqlBulkCopyOptions.FireTriggers))
                        {

                            bulkCopy.BatchSize = blackoutDetail.Count;
                            bulkCopy.DestinationTableName = "UC_MU_BucketAwardBlackOutDate";

                            var table = new DataTable();
                            var props =
                                    typeof(BucketAwardBlackoutDetail).GetProperties().Where(x => !x.Name.Equals("BlackOutDateId", StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals("ProcessStatusDate", StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(UpdatedBy, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(UpdatedDate, StringComparison.InvariantCultureIgnoreCase)
                                        ).ToList();
                            foreach (var blackouttype in props)
                            {
                                bulkCopy.ColumnMappings.Add(blackouttype.Name, blackouttype.Name);
                                table.Columns.Add(blackouttype.Name, Nullable.GetUnderlyingType(blackouttype.PropertyType) ?? blackouttype.PropertyType);
                            }

                            var values = new object[props.Count];
                            foreach (var item in blackoutDetail)
                            {
                                values[0] = runID;
                                values[1] = item.BlackOutName;
                                values[2] = item.BucketAwardTypeName;
                                values[3] = item.ScheduleType;
                                values[4] = item.StartDate;
                                values[5] = item.EndDate;
                                values[6] = item.MondayStart;
                                values[7] = item.MondayEnd;
                                values[8] = item.TuesdayStart;
                                values[9] = item.TuesdayEnd;
                                values[10] = item.WednesdayStart;
                                values[11] = item.WednesdayEnd;
                                values[12] = item.ThursdayStart;
                                values[13] = item.ThursdayEnd;
                                values[14] = item.FridayStart;
                                values[15] = item.FridayEnd;
                                values[16] = item.SaturdayStart;
                                values[17] = item.SaturdayEnd;
                                values[18] = item.SundayStart;
                                values[19] = item.SundayEnd;
                                values[20] = item.MondayEnabled;
                                values[21] = item.TuesdayEnabled;
                                values[22] = item.WednesdayEnabled;
                                values[23] = item.ThursdayEnabled;
                                values[24] = item.FridayEnabled;
                                values[25] = item.SaturdayEnabled;
                                values[26] = item.SundayEnabled;
                                values[27] = item.MondayAllDay;
                                values[28] = item.TuesdayAllDay;
                                values[29] = item.WednesdayAllDay;
                                values[30] = item.ThursdayAllDay;
                                values[31] = item.FridayAllDay;
                                values[32] = item.SaturdayAllDay;
                                values[33] = item.SundayAllDay;
                                values[34] = item.ProcessStatus;
                                values[35] = item.Comments;
                                values[36] = App.CurrentUserID;
                                values[37] = DateTime.Now;
                                table.Rows.Add(values);
                            }
                            bulkCopy.BulkCopyTimeout = _bulkConnectionTimeout;
                            bulkCopy.WriteToServer(table);
                            scope.Complete();
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "BulkUploadDAL", $"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runID}: {ex.ToString()}");
                    MessageBox.Show("BucketAward Blackout Upload Failed");
                }
            }
        }
        /// <summary>
        /// Get Process Status of Patron Address
        /// </summary>
        /// <param name="addressId"></param>
        /// <returns></returns>
        public static DataSet ProcessMassAddressUpdate(long addressId, string adGroups, long runId)
        {
            DataSet result = null;

            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(30)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassAddressUpdate"))
                    {
                        db.AddInParameter(dbCommand, "@patronAddressID", DbType.Int64, addressId);
                        db.AddInParameter(dbCommand, "@adGroups", DbType.String, adGroups);
                        db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                        db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);
                        db.AddInParameter(dbCommand, "@IsEditCreditAccount", DbType.Boolean, App.IsEditCreditAccountGranted);
                        SafeData safeData = new SafeData();
                        result = db.ExecuteDataSet(dbCommand);
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred for PatronAddressId : {addressId} in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
            }

            return result;
        }

        public static bool IsReprocessRetransmitVisible(string status, string updateType, long runId)
        {
            bool result = false;

            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(30)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_MUPatronStatusExists_sel "))
                    {
                        db.AddInParameter(dbCommand, "@RunID", DbType.Int64, runId);
                        db.AddInParameter(dbCommand, "@UpdateType", DbType.String, updateType);
                        db.AddInParameter(dbCommand, "@StatusCodes", DbType.String, status);

                        SafeData safeData = new SafeData();
                        long rows = 0;
                        using (var reader = db.ExecuteReader(dbCommand))
                        {
                            while (reader.Read())
                            {
                                rows = safeData.SafeLong(reader["Result"], 0);
                            }
                        }

                        if (rows > 0)
                        {
                            result = true;
                        }
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred for IsReprocessRetransmitVisible as {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Process Status of Patron Email
        /// </summary>
        /// <param name="patronEmailID"></param>
        /// <returns></returns>
        public static DataSet ProcessMassEmailUpdate(long patronEmailID, long runId)
        {
            DataSet ds = null;

            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(30)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassEmailUpdate"))
                    {
                        db.AddInParameter(dbCommand, "@patronEmailID", DbType.Int64, patronEmailID);
                        db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                        db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);
                        db.AddInParameter(dbCommand, "@IsEditCreditAccount", DbType.Boolean, App.IsEditCreditAccountGranted);
                        SafeData safeData = new SafeData();
                        ds = db.ExecuteDataSet(dbCommand);                      
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred for PatronEmailId : {patronEmailID} in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
            }

            return ds;
        }

        /// <summary>
        /// Get Process Status of Patron Tier
        /// </summary>
        /// <param name="patronClubId"></param>
        /// <returns></returns>
        public static DataSet ProcessMassTierUpdate(long patronClubId, long runId)
        {
            DataSet ds;
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(30)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassClubUpdate"))
                    {
                        db.AddInParameter(dbCommand, "@patronClubId", DbType.Int64, patronClubId);
                        db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                        db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);
                        ds = db.ExecuteDataSet(dbCommand);
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "BulkUploadDAL", $"Error Occurred for PatronClubId : {patronClubId} in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                ds = null;
            }

            return ds;
        }

        /// <summary>
        /// Get Process Status of Patron Phone
        /// </summary>
        /// <param name="patronTelephoneId"></param>
        /// <returns></returns>
        public static DataSet ProcessMassPhoneUpdate(long patronTelephoneId, long runId)
        {
            DataSet ds = null;

            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(30)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassPhoneUpdate"))
                    {
                        db.AddInParameter(dbCommand, "@patronTelephoneId", DbType.Int64, patronTelephoneId);
                        db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                        db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);
                        db.AddInParameter(dbCommand, "@IsEditCreditAccount", DbType.Boolean, App.IsEditCreditAccountGranted);
                        SafeData safeData = new SafeData();
                        ds = db.ExecuteDataSet(dbCommand);                        
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred for PatronTelephoneId : {patronTelephoneId} in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");              
            }

            return ds;
        }

        /// <summary>
        /// Get Process Status of Patron Tier Point
        /// </summary>
        /// <param name="patronTierPointId"></param>
        /// <returns></returns>
        public static bool ProcessMassTierPointUpdate(long patronTierPointId)
        {
            bool result = false;
            long rows = 0;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassTierPointUpdate");
                db.AddInParameter(dbCommand, "@patronTierPointId", DbType.Int64, patronTierPointId);
                db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);
                var resultset = db.ExecuteDataSet(dbCommand);
                if (resultset.HasData(1))
                {
                    SafeData safeData = new SafeData();
                    rows = safeData.SafeLong(resultset.Tables[1].Rows[0]["RESULT"], 0);
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Process Status of Patron Comp
        /// </summary>
        /// <param name="patronCompId"></param>
        /// <returns></returns>
        public static bool ProcessMassCompUpdate(long patronCompId)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassCompUpdate");
                db.AddInParameter(dbCommand, "@PatronCompId", DbType.Int64, patronCompId);
                db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);

                SafeData safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Process Status of Patron Remarks
        /// </summary>
        /// <param name="remarksMemosId"></param>
        /// <returns></returns>
        public static bool ProcessRemarksMemosUpdate(long remarksMemosId)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassCommentUpdate");
                db.AddInParameter(dbCommand, "@patronCommentID", DbType.Int64, remarksMemosId);
                db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);

                SafeData safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Process Status of Patron Optin
        /// </summary>
        /// <param name="optinID"></param>
        /// <returns></returns>
        public static bool ProcessOptinsUpdate(long optinID)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassOptinUpdate");
                db.AddInParameter(dbCommand, "@patronOptinID", DbType.Int64, optinID);

                SafeData safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        /// <summary>
        /// Get Process Status of Patron Offers
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool ProcessOfferMasterDisclaimerUpdate(long id)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_MU_ProcessMassOfferMasterDisclaimerUpdate]");
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, id);

                var safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        /// <summary>
        /// Process Offer Blackout Update
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool ProcessOfferBlackoutUpdate(long id)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("ofr.USP_UC_X_OfferMasterBlackOutDateUpdate");
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, id);

                var safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        /// <summary>
        /// Process Bucket Award Blackout Update
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool ProcessBucketAwardBlackoutUpdate(long runId)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_BucketAwardBlackOutDateUpdate");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                var safeData = new SafeData();

                long rows = 0;
                long.TryParse(db.ExecuteScalar(dbCommand).ToString(),out rows);

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        /// <summary>
        /// Get Process Status of Patron Offers
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool ProcessOfferUpdate(long id)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("ofr.USP_UC_MU_ProcessMassPlayerOfferUpdate");
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, id);

                var safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Process Status of Offer Master
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool ProcessOfferMasterUpdate(long id)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("ofr.USP_UC_MU_ProcessMassOfferMasterUpdate");
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, id);

                var safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        /// <summary>
        /// Get Process Status of Patron Point
        /// </summary>
        /// <param name="patronPointId"></param>
        /// <returns></returns>
        public static bool ProcessMassPointUpdate(long patronPointId)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassPatronPointUpdate");
                db.AddInParameter(dbCommand, "@PatronPointId", DbType.Int64, patronPointId);
                db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);

                SafeData safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        public static bool GetBucketAdjustmentBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_BucketAdjustmentBatchProgress_Sel");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        switch (reader["ProcessStatus"].ToString())
                            {
                            case "P":
                                processedCount = safeData.SafeInt(reader["RecordCount"], 0);
                                break;
                            case "O":
                            case "T":
                                openCount = safeData.SafeInt(reader["RecordCount"], 0);
                                break;
                            case "E":
                                errorCount = safeData.SafeInt(reader["RecordCount"], 0);
                                break;
                        }
                    }
                    totalCount = processedCount + openCount + errorCount;
                    result = true;
                }
            }
            catch (Exception)
            {
                result = false;
            }

            return result;
        }
        public static bool ProcessMassBucketAdjustment(long runId)
        {
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_BucketAdjustment_mrg"))
                    {
                        dbCommand.CommandTimeout = _bulkConnectionTimeout;
                        db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, runId);
                        db.AddInParameter(dbCommand, ParamUpdatedBy, DbType.Int32, App.UserIdForApi);
                        db.AddInParameter(dbCommand, ParamUserPropertyId, DbType.Int64, App.UserDefaultPropId);
                        db.AddInParameter(dbCommand, ParamIsDapOverrideGranted, DbType.Boolean, App.IsDAPOVERRIDEGranted);
                        db.ExecuteNonQuery(dbCommand);
                    }
                    result = true;
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError("ProcessMassBucketAdjustment", "BulkUploadDAL", $"{ex.ToString()}");
                result = false;
            }
            return result;
        }

        public static bool ProcessMassTierUpdateValidate (long runId)
        {
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UCMUPatronClub_upd"))
                    {
                        dbCommand.CommandTimeout = _bulkConnectionTimeout;
                        db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, runId);
                        db.AddInParameter(dbCommand, ParamUserPropertyId, DbType.Int64, App.UserDefaultPropId);
                        db.AddInParameter(dbCommand, ParamIsDapOverrideGranted, DbType.Boolean, App.IsDAPOVERRIDEGranted);
                        db.ExecuteNonQuery(dbCommand);
                    }
                    result = true;
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError("ProcessMassTierUpdateValidate", "BulkUploadDAL", $"{ex.ToString()}");
                result = false;
            }
            return result;
        }


        /// <summary>
        /// Get Player Address Process Progress
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="openCount">The open count.</param>
        /// <param name="processedCount">The processed count.</param>
        /// <param name="errorCount">The error count.</param>
        /// <param name="totalCount">The total count.</param>
        /// <param name="skipped">The skipped.</param>
        /// <returns></returns>
        public static bool GetPlayerAddressBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount, out int skipped, out int errorInProperty, out int transmitted, out int validated)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;
            skipped = 0;
            transmitted = 0;
            errorInProperty = 0;
            validated = 0;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerAddressBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["LoyaltyUpdated"], 0);
                        errorCount = safeData.SafeInt(reader["ErrorLoyaltyUpdate"], 0);
                        skipped = safeData.SafeInt(reader["Skipped"], 0);
                        transmitted = safeData.SafeInt(reader["Transmitted"], 0);
                        errorInProperty = safeData.SafeInt(reader["ErrorPropertyUpdate"], 0);
                        validated = safeData.SafeInt(reader["Validated"], 0);
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Tier Process Progress
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="openCount">The open count.</param>
        /// <param name="processedCount">The processed count.</param>
        /// <param name="errorCount">The error count.</param>
        /// <param name="totalCount">The total count.</param>
        /// <param name="skipped">The skipped.</param>
        /// <returns></returns>
        public static bool GetPlayerTierBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount, out int skipped, out int errorInProperty, out int transmitted, out int validated)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;
            skipped = 0;
            transmitted = 0;
            errorInProperty = 0;
            validated = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerTierBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["LoyaltyUpdated"], 0);
                        errorCount = safeData.SafeInt(reader["ErrorLoyaltyUpdate"], 0);
                        skipped = safeData.SafeInt(reader["Skipped"], 0);
                        transmitted = safeData.SafeInt(reader["Transmitted"], 0);
                        errorInProperty= safeData.SafeInt(reader["ErrorPropertyUpdate"], 0);
                        validated = safeData.SafeInt(reader["Validated"], 0);
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "BulkUploadDAL", $"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Email Process Progress
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="openCount">The open count.</param>
        /// <param name="processedCount">The processed count.</param>
        /// <param name="errorCount">The error count.</param>
        /// <param name="totalCount">The total count.</param>
        /// <param name="skipped">The skipped.</param>
        /// <returns></returns>
        public static bool GetPlayerEmailBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount, out int skipped, out int errorInProperty, out int transmitted, out int validated)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;
            skipped = 0;
            transmitted = 0;
            errorInProperty = 0;
            validated = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerEmailBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["LoyaltyUpdated"], 0);
                        errorCount = safeData.SafeInt(reader["ErrorLoyaltyUpdate"], 0);
                        skipped = safeData.SafeInt(reader["Skipped"], 0);
                        transmitted = safeData.SafeInt(reader["Transmitted"], 0);
                        errorInProperty = safeData.SafeInt(reader["ErrorPropertyUpdate"], 0);
                        validated = safeData.SafeInt(reader["Validated"], 0);
                        result = true;

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Phone Process Progress
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="openCount">The open count.</param>
        /// <param name="processedCount">The processed count.</param>
        /// <param name="errorCount">The error count.</param>
        /// <param name="totalCount">The total count.</param>
        /// <param name="skipped">The skipped.</param>
        /// <returns></returns>
        public static bool GetPlayerPhoneBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount, out int skipped, out int errorInProperty, out int transmitted, out int validated)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;
            skipped = 0;
            transmitted = 0;
            errorInProperty = 0;
            validated = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerPhoneBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["LoyaltyUpdated"], 0);
                        errorCount = safeData.SafeInt(reader["ErrorLoyaltyUpdate"], 0);
                        skipped = safeData.SafeInt(reader["Skipped"], 0);
                        transmitted = safeData.SafeInt(reader["Transmitted"], 0);
                        errorInProperty = safeData.SafeInt(reader["ErrorPropertyUpdate"], 0);
                        validated = safeData.SafeInt(reader["Validated"], 0);
                        result = true;

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Tier Point Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetPlayerTierPointBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerTierPointBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Comp Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetPlayerCompBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerCompBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Point Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetPlayerPointBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerPointBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Remark/Comment Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetRemarksMemosBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerCommentBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Optin Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetOptinsBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerOptinBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Offer Master Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetOfferMasterBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_MU_OFFERMASTERBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Offers Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetOfferBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_MU_PL_OfferBatchProgress_Get]");
                db.AddInParameter(dbCommand, "@runId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetPOSTerminalGroupsBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_MU_POSOfferGroupMappingBatchProgress_Get]");
                db.AddInParameter(dbCommand, "@runId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Offer Master Disclaimer Batch Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetOfferMasterDisclaimerBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_MU_OffermasterDisclaimerBatchProgress_Get]");
                db.AddInParameter(dbCommand, "@runId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Offers Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetOfferExclusionBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[OFR].[USP_UC_MU_OfferBlackOutBatchProgress_Get]");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        public static bool GetBucketAwardExclusionBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_MU_BucketAwardBlackOutBatchProgress_Get]");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        /// <summary>
        /// Get Batch Outbound Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="transmittedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetBatchOutboundProgress(long runId, out int openCount, out int processedCount, out int transmittedCount, out int errorCount, out int totalCount)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            transmittedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_BatchOutboundProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        transmittedCount = safeData.SafeInt(reader["Transmitted"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Reprocess Batch ID / Run ID / Execution ID
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="updateType"></param>
        /// <returns></returns>
        public static bool Reprocess(long runId, long updateType)
        {
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(30)))
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_Batch_InboundReprocess");
                    db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                    db.AddInParameter(dbCommand, "@updateType", DbType.Int64, updateType);
                    SafeData safeData = new SafeData();
                    int count = db.ExecuteNonQuery(dbCommand);
                    result = true;
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Retransmit Batch ID / Run ID / Execution ID
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        public static bool Retransmit(long runId)
        {
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(30)))
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_Batch_OutboundReprocess");
                    db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                    SafeData safeData = new SafeData();
                    int count = db.ExecuteNonQuery(dbCommand);
                    result = true;
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// GetPlayerGiftsBatchProgress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetPlayerGiftsBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = false;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_PlayerGiftsBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Insert Gifts
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="UniversalID"></param>
        /// <param name="compEarned"></param>
        /// <param name="tierPointEarnedDate"></param>
        /// <param name="gamingDate"></param>
        /// <param name="propertyID"></param>
        /// <returns></returns>
        public static long InsertGifts(long runId, string UniversalID, double compEarned, DateTime tierPointEarnedDate, DateTime gamingDate, long propertyID)
        {
            long patronCompId = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_MU_PatronGifts_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalID);
                db.AddInParameter(dbCommand, "@Earned", DbType.Double, compEarned);
                db.AddInParameter(dbCommand, "@TransactionDate", DbType.DateTime, tierPointEarnedDate);
                db.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, gamingDate);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                db.AddInParameter(dbCommand, "@ProcessStatus", DbType.String, "O");
                db.AddInParameter(dbCommand, "@ProcessStatusDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, null);
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, null);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, App.CurrentUserID);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronCompId = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                patronCompId = -1;
            }

            return patronCompId;
        }

        /// <summary>
        /// Process MassGiftsUpdate
        /// </summary>
        /// <param name="patronGiftId"></param>
        /// <returns></returns>
        public static bool ProcessMassGiftsUpdate(long patronGiftId)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_MU_ProcessMassGiftsUpdate");
                db.AddInParameter(dbCommand, "@PatronGiftId", DbType.Int64, patronGiftId);
                db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);

                SafeData safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        public static bool IsBarCodeExist(string barCode)
        {
            DbCommand dbCommand = null;
            bool isExists = false;
            try
            {
                dbCommand = db.GetStoredProcCommand("OFR.USP_UC_PL_Barcode_IsExist");
                db.AddInParameter(dbCommand, "@Barcode", DbType.AnsiString, barCode);
                return isExists = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                isExists = false;
            }
            return isExists;

        }

        public static bool ProcessPOSTerminalGroupsUpdate(long id)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("ofr.USP_UC_MU_ProcessMassPOSOfferGroupMappingUpdate");
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, id);

                var safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Insert Award Type
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="Name"></param>
        /// <param name="buckettype"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="amount"></param>    
        /// <returns></returns>
        public static long InsertAwardType(long runId, string name, string bucketType, string corpProp, DateTime startDate, DateTime endDate, decimal amount, bool isKiosk,string comments,string status)
        {
            long insertid = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_MU_AwardType_Insert");

                db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, name);
                db.AddInParameter(dbCommand, "@BucketView", DbType.AnsiString, bucketType);
                db.AddInParameter(dbCommand, "@CropProp", DbType.AnsiString, corpProp);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, startDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, endDate);
                db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, amount);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);
                db.AddInParameter(dbCommand, "@IsKiosk", DbType.Boolean, isKiosk);
                db.AddInParameter(dbCommand, "@Comments", DbType.AnsiString, comments);
                db.AddInParameter(dbCommand, "@Status", DbType.AnsiString, status);
                var safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        insertid = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                insertid = -1;
            }

            return insertid;
        }

        /// <summary>
        /// Inserts the type of the award.
        /// </summary>
        /// <param name="lstBucketAwardType">Type of the LST bucket award.</param>
        public static void InsertAwardType(List<BucketAwardType> lstBucketAwardType)
        {
            using (DbConnection con = db.CreateConnection())
            {
                try
                {
                    
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                    {
                        using (var bulkCopy = new SqlBulkCopy(con.ConnectionString, SqlBulkCopyOptions.FireTriggers))
                        {
                            bulkCopy.BatchSize = lstBucketAwardType.Count;
                            bulkCopy.DestinationTableName = UcMuAwardType;

                            var table = new DataTable();
                            var props =
                                    typeof(BucketAwardType).GetProperties().Where(x => !x.Name.Equals(AwardTypeId, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(TransactionId, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(UpdatedBy, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(UpdatedDate, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(BucketType, StringComparison.InvariantCultureIgnoreCase)
                                        ).ToList();
                            foreach (var bucketAwardType in props)
                            {
                                bulkCopy.ColumnMappings.Add(bucketAwardType.Name, bucketAwardType.Name);
                                table.Columns.Add(bucketAwardType.Name, Nullable.GetUnderlyingType(bucketAwardType.PropertyType) ?? bucketAwardType.PropertyType);
                            }

                            var values = new object[props.Count];
                            foreach (var item in lstBucketAwardType)
                            {
                                values[0] = item.RunId;
                                values[1] = item.Name;
                                values[2] = item.BucketView;
                                values[3] = item.CorpProp;
                                values[4] = item.StartDate;
                                values[5] = item.EndDate;
                                values[6] = item.Amount;
                                values[7] = item.ProcessStatus;
                                values[8] = item.ProcessStatusDate;
                                values[9] = item.Comments;
                                values[10] = item.CreatedBy;
                                values[11] = item.CreatedDate;
                                values[12] = item.IsKiosk;
                                values[13] = item.IsPrivate;
                                table.Rows.Add(values);
                            }
                            bulkCopy.BulkCopyTimeout = _bulkConnectionTimeout;
                            bulkCopy.WriteToServer(table);
                            scope.Complete();

                            //saved = 1;
                        }
                    }
                }
                catch(Exception ex)
                {
                    LoggingManagerBulkUpload.LogError("InsertAwardType", "BulkUploadDAL",$"{ex.ToString()}");
                    MessageBox.Show(Resource.AWARDULOADFAILED);
                }
            }
        }

        /// <summary>
        /// Get Process Status of Award Type
        /// </summary>
        /// <param name="RunId"></param>
        /// <returns></returns>
        public static bool ProcessAwardTypeUpdate(long runId)
         {
            bool result = false;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand(UcXBucketAwardTypeUpdate);
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, runId);
                db.AddInParameter(dbCommand, ParamUpdatedBy, DbType.AnsiString, App.CurrentUserID);
                var safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "BulkUploadDAL",$"{ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Get Player Offers Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetAwardTypeBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_MU_AwardTypeBatchProgress_Get");
                db.AddInParameter(dbCommand, "@runId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Inserts the player award.
        /// </summary>
        /// <param name="RunID">The run identifier.</param>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <param name="AwardType">Type of the award.</param>
        /// <returns></returns>
        public static long InsertPlayerAward(long RunID, string UniversalPlayerID, string AwardType)
        {
            long id = 0;
            try
            {
                using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_MU_PlayerAward_Insert"))
                {
                    db.AddInParameter(dbCommand, "@RunId", DbType.Int64, RunID);
                    db.AddInParameter(dbCommand, "@UniversalPlayerId", DbType.AnsiString, UniversalPlayerID);
                    db.AddInParameter(dbCommand, "@AwardType", DbType.AnsiString, AwardType);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.AnsiString, App.UserDefaultPropId);
                    var safeData = new SafeData();
                    using (var reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            id = safeData.SafeLong(reader[Result], 0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {RunID}: {ex.ToString()}");
                id = -1;
            }

            return id;
        }

        public static long InsertPlayerAward(List<PlayerAward> PlayerAwards)
        {
            long id = 0;
            using (DbConnection con = db.CreateConnection())
            {
                try
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                    {
                        using (var bulkCopy = new SqlBulkCopy(con.ConnectionString, SqlBulkCopyOptions.FireTriggers))
                        {
                            bulkCopy.BatchSize = PlayerAwards.Count;
                            bulkCopy.DestinationTableName = UcMuPlayerAward;

                            var table = new DataTable();
                            var props =
                                    typeof(PlayerAward).GetProperties().Where(x => !x.Name.Equals(PlayerAwardId, StringComparison.InvariantCultureIgnoreCase)
                                        || !x.Name.Equals(TransactionId, StringComparison.InvariantCultureIgnoreCase)
                                        ).ToList();
                            foreach (var playerAward in props)
                            {
                                bulkCopy.ColumnMappings.Add(playerAward.Name, playerAward.Name);
                                table.Columns.Add(playerAward.Name, Nullable.GetUnderlyingType(playerAward.PropertyType) ?? playerAward.PropertyType);
                            }
                            
                            var values = new object[props.Count];
                            foreach (var item in PlayerAwards)
                            {
                                values[0] = item.RunId;
                                values[1] = item.UniversalPlayerId;
                                values[2] = item.AwardType;
                                values[3] = item.ProcessStatus;
                                values[4] = item.ProcessStatusDate;
                                values[5] = item.Comments;
                                values[6] = item.CreatedBy; 
                                values[7] = item.CreatedDate;
                                values[8] = App.UserDefaultPropId;
                                values[9] = item.UpdatedBy;
                                values[10] = item.UpdatedDate;
                                table.Rows.Add(values);
                            }
                            bulkCopy.BulkCopyTimeout = _bulkConnectionTimeout;
                            bulkCopy.WriteToServer(table);
                            scope.Complete();
                            id = 1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggingManagerBulkUpload.LogError("InsertPlayerAward", "BulkUploadDAL", $"{ex.ToString()}");
                    MessageBox.Show(Resource.PLAYERAWARDUPLOADFAILED);
                }
            }
            return id;
        }

        public static long InsertPlayerComps(List<PlayerComp> PlayerComps)
        {
            long id = 0;
            using (DbConnection con = db.CreateConnection())
            {
                try
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                    {
                        using (var bulkCopy = new SqlBulkCopy(con.ConnectionString, SqlBulkCopyOptions.FireTriggers))
                        {
                            bulkCopy.BatchSize = PlayerComps.Count;
                            bulkCopy.DestinationTableName = UcMuPlCompDetail;

                            var table = new DataTable();
                            var props =
                                    typeof(PlayerComp).GetProperties().Where(x => !x.Name.Equals("ID", StringComparison.InvariantCultureIgnoreCase)
                                        ).ToList();
                            foreach (var playerComps in props)
                            {
                                bulkCopy.ColumnMappings.Add(playerComps.Name, playerComps.Name);
                                table.Columns.Add(playerComps.Name, Nullable.GetUnderlyingType(playerComps.PropertyType) ?? playerComps.PropertyType);
                            }

                            var values = new object[props.Count];
                            foreach (var item in PlayerComps)
                            {
                                values[0] = item.RunID;
                                values[1] = item.UniversalPlayerID;
                                values[2] = item.CompDate;
                                values[3] = item.CompIssuer;
                                values[4] = item.CompQuantity;
                                values[5] = item.CompValue;
                                values[6] = item.CompCost;
                                values[7] = item.BucketViewName;
                                values[8] = item.CompName;
                                values[9] = item.OutletType;
                                values[10] = item.OutletName;
                                values[11] = item.CompStatus;
                                values[12] = item.CorpProp;
                                values[13] = item.CreatedBy;
                                values[14] = item.CreatedDate;
                                values[15] = item.ProcessStatus;
                                values[16] = item.ProcessStatusDate;
                                values[17] = item.Comments;
                                values[18] = item.UpdatedBy;
                                values[19] = item.UpdatedDate;
                                values[20] = item.UserPropertyID;
                                table.Rows.Add(values);
                            }
                            bulkCopy.BulkCopyTimeout = _bulkConnectionTimeout;
                            bulkCopy.WriteToServer(table);
                            scope.Complete();
                            id = 1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggingManagerBulkUpload.LogError("InsertPlayerComp", "BulkUploadDAL", $"{ex.ToString()}");
                    MessageBox.Show(Resource.PLAYERCOMPUPLOADFAILED);
                }
            }
            return id;
        }


        /// <summary>
        /// Get Player Award Process Progress
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="openCount"></param>
        /// <param name="processedCount"></param>
        /// <param name="errorCount"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public static bool GetPlayerAwardBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_MU_PlayerAwardBatchProgress_Get");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }
        /// <summary>
        /// Get Process Status of Player Awards
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool ProcessPlayerAwardUpdate(long runId)
        {
            bool result = false;
            try
            {   using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_MU_ProcessMassPlayerAwardUpdate"))
                    {
                        dbCommand.CommandTimeout = _bulkConnectionTimeout;
                        db.AddInParameter(dbCommand, ParamRunId, DbType.Int64, runId);
                        db.AddInParameter(dbCommand, ParamUpdatedBy, DbType.Int64, App.UserIdForApi);
                        db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                        db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);
                        db.AddInParameter(dbCommand, "@IsPermitted", DbType.Boolean, App.IsPrivateAwardAssignGranted);
                        db.ExecuteNonQuery(dbCommand);
                    }
                    scope.Complete();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "BulkUploadDAL", $"{ex.ToString()}");
                result = false;
            }
            return result;
        }

        public static long InsertPlayerComps(long RunID, string UniversalPlayerID, DateTime CompDate, string CompIssuer, int CompQuantity, decimal CompValue, decimal CompCost, string BucketName, string CompName, string OutletType, string CorpProp, string CompStatus)
        {
            long id = 0;
            try
            {
                DateTime CompDateCheck = new DateTime();
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_MU_PL_CompDetail_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, RunID);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, UniversalPlayerID);
                if (CompDateCheck != CompDate)
                    db.AddInParameter(dbCommand, "@CompDate", DbType.DateTime, CompDate);
                db.AddInParameter(dbCommand, "@CompIssuer", DbType.AnsiString, CompIssuer);
                db.AddInParameter(dbCommand, "@CompQuantity", DbType.Int16, CompQuantity);
                db.AddInParameter(dbCommand, "@CompValue", DbType.Decimal, CompValue);
                db.AddInParameter(dbCommand, "@CompCost", DbType.Decimal, CompCost);
                db.AddInParameter(dbCommand, "@BucketType", DbType.AnsiString, BucketName);
                db.AddInParameter(dbCommand, "@CompName", DbType.AnsiString, CompName);
                db.AddInParameter(dbCommand, "@OutletType", DbType.AnsiString, OutletType);
                db.AddInParameter(dbCommand, "@CompStatus", DbType.AnsiString, CompStatus);
                db.AddInParameter(dbCommand, "@CorpProp", DbType.AnsiString, CorpProp);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);
                var safeData = new SafeData();
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        id = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {RunID}: {ex.ToString()}");
                id = -1;
            }

            return id;
        }

        public static bool ProcessPlayerCompsUpdate(long id)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_MU_PL_ProcessMassCompDetailUpdate");
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, id);
                db.AddInParameter(dbCommand, "@UserPropertyId", DbType.Int64, App.UserDefaultPropId);
                db.AddInParameter(dbCommand, "@IsDapOverrideGranted", DbType.Boolean, App.IsDAPOVERRIDEGranted);

                var safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        public static bool GetPlayerCompsBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UCMUCompIssuanceBatchProgress_Sel");
                db.AddInParameter(dbCommand, "@runId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }


        public static long InsertPickXEntry(long RunID, string UniversalPlayerID, int entryCount, long promotionId, bool activate)
        {
            long id = 0;
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("UPR.usp_UC_MU_PickXEntry_Insert");
                db.AddInParameter(dbCommand, "@RunId", DbType.Int64, RunID);
                db.AddInParameter(dbCommand, "@PromotionID", DbType.Int64, promotionId);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, UniversalPlayerID);
                db.AddInParameter(dbCommand, "@EntryCount", DbType.Int16, entryCount);
                db.AddInParameter(dbCommand, "@Activate", DbType.Boolean, activate);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, App.CurrentUserID);
                var safeData = new SafeData();
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        id = safeData.SafeLong(reader[Result], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {RunID}: {ex.ToString()}");
                id = -1;
            }

            return id;
        }

        public static bool ProcessPickXEntry(long id)
        {
            bool result = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("UPR.USP_UC_MU_ProcessMassPickXEntry");
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, id);

                var safeData = new SafeData();

                long rows = 0;

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        rows = safeData.SafeLong(reader[Result], 0);
                    }
                }

                if (rows > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        public static bool GetPickXEntryBatchProgress(long runId, out int openCount, out int processedCount, out int errorCount, out int totalCount)
        {
            bool result = true;
            openCount = 0;
            processedCount = 0;
            errorCount = 0;
            totalCount = 0;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("UPR.USP_UC_MU_PickXEntryBatchProgress_Get");
                db.AddInParameter(dbCommand, "@runId", DbType.Int64, runId);

                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        totalCount = safeData.SafeInt(reader["BatchSize"], 0);
                        openCount = safeData.SafeInt(reader["Open"], 0);
                        processedCount = safeData.SafeInt(reader["Processed"], 0);
                        errorCount = safeData.SafeInt(reader["Error"], 0);

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name} for Batch ID: {runId}: {ex.ToString()}");
                result = false;
            }

            return result;
        }

        public static bool usp_UC_L_OverrideLog_LoginResult(string userId, string result, long propertyId, bool isLogoff = false)
        {
            bool rt = false;

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_L_OverrideLog_LoginResult]");
                db.AddInParameter(dbCommand, "UserID", DbType.String, userId);
                db.AddInParameter(dbCommand, "ApplicationName", DbType.String, "Mass Importer");
                db.AddInParameter(dbCommand, "Result", DbType.String, result);
                db.AddInParameter(dbCommand, "PropertyID", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "IPAddress", DbType.String, getLocalIPAddress());
                db.AddInParameter(dbCommand, "@IsLogoff", DbType.Boolean, isLogoff);
                db.ExecuteNonQuery(dbCommand);

                rt = true;
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error Occurred in {MethodBase.GetCurrentMethod().Name}: {ex.ToString()}");
                rt = false;
            }
            return rt;
        }

        public static string getLocalIPAddress()
        {
            string localIPAddress = string.Empty;

            using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0))
            {
                socket.Connect("10.0.0.0", 65530);
                IPEndPoint endPoint = socket.LocalEndPoint as IPEndPoint;
                localIPAddress = endPoint.Address.ToString();
            }

            return localIPAddress;
        }

        public static bool UpdateStatusForReprocessretransmit(long runId, string updateType, char oldStatus, char newStatus)
        {
            bool result = false;
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(_bulkConnectionTimeout)))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_MUPatronStatusReprocessRetransmit_upd"))
                    {
                        dbCommand.CommandTimeout = _bulkConnectionTimeout;
                        db.AddInParameter(dbCommand, "@RunID", DbType.Int64, runId);
                        db.AddInParameter(dbCommand, "@UpdateType", DbType.String, updateType);
                        db.AddInParameter(dbCommand, "@OldStatus", DbType.AnsiStringFixedLength, oldStatus);
                        db.AddInParameter(dbCommand, "@NewStatus", DbType.AnsiStringFixedLength, newStatus);
                        db.ExecuteNonQuery(dbCommand);
                    }
                    result = true;
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError("UpdateStatusForReprocessretransmit", "BulkUploadDAL", $"{ex.ToString()}");
                result = false;
            }
            return result;
        }
    }
}