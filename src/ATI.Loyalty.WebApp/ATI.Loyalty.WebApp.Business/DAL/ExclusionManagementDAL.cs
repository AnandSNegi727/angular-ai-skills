using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Transactions;
using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace BUSINESS.DAL
{
    public class ExclusionManagementDAL : IExclusionManagementDAL
    {
        #region Member Variables
        private const string XCCnnString = "LoyaltyConnString";
        private const string OUTPUT_PARAM = "@Success";
        private const string OUTPUT_PARAM_PROPERTY = "@PropertiesInTransit";
        private const int ExclusionTimeOut = 120; // set 2 minutes
        #endregion

        #region GetDAPDescription
        public static DataSet GetDAPDescription(long? propertyId, long? dapplanId)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_DAPPlan_GetAll_BydefaultProp");
            if (propertyId != null)
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            if (dapplanId != null)
                db.AddInParameter(dbCommand, "@DAPPlanID", DbType.Int64, dapplanId);
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }

            return dsProperty;

        }

        public static DataSet GetAllExclusionPlan(String propertyIds)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExclusionPlan_GetbyUserProperty");
            if (propertyIds != "")
                db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIds);
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }

            return dsProperty;

        }

        public static DataSet GetAllExclusionPlanByExclusionId(long? exclusionPlanID)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExclusionPlan_GetbyExclusionID");
            if (exclusionPlanID != null)
                db.AddInParameter(dbCommand, "@ExclusionID", DbType.Int64, exclusionPlanID);
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }

            return dsProperty;

        }
        #endregion

        #region regInsert
        public static long RegInsert(string playerID, string dapId, string effDate, string expDate, string strUser, string CreatedDate, string StatusCode, string PropertyID, long? sourcePropertyID, string userId, string authorizerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            long ret = 0;
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PUMA_Reg_Insert_Exclusion");
            db.AddInParameter(dbCommand, "@playerID", DbType.String, Convert.ToString(playerID));
            db.AddInParameter(dbCommand, "@DapPlanId", DbType.String, Convert.ToString(dapId));
            db.AddInParameter(dbCommand, "@effDate", DbType.String, Convert.ToString(effDate));
            db.AddInParameter(dbCommand, "@expDate", DbType.String, Convert.ToString(expDate));
            db.AddInParameter(dbCommand, "@userID", DbType.String, Convert.ToString(strUser));
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.String, Convert.ToString(CreatedDate));
            db.AddInParameter(dbCommand, "@StatusCode", DbType.String, Convert.ToString(StatusCode));
            db.AddInParameter(dbCommand, "@PropertyID", DbType.String, Convert.ToString(PropertyID));
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, sourcePropertyID);
            db.AddInParameter(dbCommand, "@LogInuserId", DbType.String, userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    ret = Convert.ToInt64(obj);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ret;
        }

        public static long RegDetailInsert(long PumaRegID, string cropprop)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            long ret = 0;
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_Puma_Reg_Detail_Insert");
            db.AddInParameter(dbCommand, "@PumaRegID", DbType.Int64, PumaRegID);
            db.AddInParameter(dbCommand, "@Value1", DbType.String, Convert.ToString(cropprop));
            try
            {
                ret = db.ExecuteNonQuery(dbCommand);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ret;
        }

        #endregion

        #region GetDAPGriddetails
        public static DataSet GetDAPGriddetails(long? playerID, string universalPlayerID)
        {
            DataSet dsProperty = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Reg_Get_Exclusion");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.Int64, universalPlayerID);
            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception)
            {
            }

            return dsProperty;

        }
        #endregion

        #region Configurable Exclusion
        /// <summary>
        /// Gets the restrictions.
        /// </summary>
        /// <returns></returns>
        public List<Restriction> GetRestrictions()
        {
            List<Restriction> restrictions = new List<Restriction>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_Restrictions_Get");
            try
            {
                using (DataSet dsRestrictions = db.ExecuteDataSet(dbCommand))
                {
                    if (dsRestrictions != null && dsRestrictions.Tables != null && dsRestrictions.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsRestrictions.Tables[0].Rows)
                        {
                            restrictions.Add(new Restriction()
                            {
                                Id = row["ID"] == DBNull.Value ? 0 : Convert.ToInt64(row["ID"]),
                                Name = row["Name"] == DBNull.Value ? string.Empty : Convert.ToString(row["Name"]),
                                Description = row["Description"] == DBNull.Value ? string.Empty : Convert.ToString(row["Description"]),
                                Active = row["Active"] == DBNull.Value ? false : Convert.ToBoolean(row["Active"]),
                                Priority = row["Priority"] == DBNull.Value ? default(int?) : Convert.ToInt16(row["Priority"]),
                                ExternalName = row["ExternalName"] == DBNull.Value ? null : Convert.ToString(row["ExternalName"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return restrictions;
        }

        /// <summary>
        /// Gets all properties.
        /// </summary>
        /// <param name="global">The active.</param>
        /// <returns></returns>
        public List<Property> GetAllProperties(bool? global = null)
        {
            List<Property> lstProperties = new List<Property>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Property_Get");
            db.AddInParameter(dbCommand, "@Global", DbType.Boolean, global);

            try
            {
                using (DataSet dsProperty = db.ExecuteDataSet(dbCommand))
                {
                    if (dsProperty != null && dsProperty.Tables != null && dsProperty.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsProperty.Tables[0].Rows)
                        {
                            lstProperties.Add(new Property()
                            {
                                PropertyId = row["PropertyID"] == DBNull.Value ? 0 : Convert.ToInt64(row["PropertyID"]),
                                PropertyName = row["PropertyName"] == DBNull.Value ? string.Empty : Convert.ToString(row["PropertyName"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return lstProperties;
        }

        /// <summary>
        /// Gets all configurable exclusion.
        /// </summary>
        /// <param name="exclusionId">The exclusion identifier.</param>
        /// <param name="isIncludeRestrictedList">if set to <c>true</c> [is include restricted list].</param>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        public List<ExclusionPlan> GetAllConfigurableExclusion(long? exclusionId = null, bool isIncludeRestrictedList = false, bool? active = null, string adGroups = "", long patronId = 0)
        {
            List<ExclusionPlan> lstExclusionPlan = new List<ExclusionPlan>();
            long configurableExclusionId = exclusionId.HasValue ? exclusionId.Value : 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_StatusCode_Get");
            if (exclusionId > 0)
                db.AddInParameter(dbCommand, "@ExclusionId", DbType.Int64, exclusionId);
            if (!string.IsNullOrEmpty(adGroups))
                db.AddInParameter(dbCommand, "@AdGroups", DbType.String, adGroups);
            if (patronId > 0)
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, patronId);
            db.AddInParameter(dbCommand, "@IsIncludeRestrictedList", DbType.Boolean, isIncludeRestrictedList);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            try
            {
                using (DataSet dsExclusionPlans = db.ExecuteDataSet(dbCommand))
                {
                    if (dsExclusionPlans != null && dsExclusionPlans.Tables != null && dsExclusionPlans.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsExclusionPlans.Tables[0].Rows)
                        {
                            lstExclusionPlan.Add(new ExclusionPlan()
                            {
                                ExclusionPlanId = DBUtil.Parse<long>(row["StatusCodeId"], 0),
                                Property = DBUtil.Parse<string>(row["Property"], string.Empty),
                                ExclusionPlanName = DBUtil.Parse<string>(row["StatusCode"], string.Empty),
                                ExclusionPlanDescription = DBUtil.Parse<string>(row["StatusCodeDesc"], string.Empty),
                                Active = DBUtil.Parse<bool>(row["Active"], false),
                                IsConfigurableExclusion = DBUtil.Parse<bool>(row["IsConfigurableExclusion"], false),
                                IsLocalExclusion = DBUtil.Parse<bool>(row["IsLocalExclusion"], false),
                                IsPurgeBalance = DBUtil.Parse<bool>(row["IsPurgeBalance"], false),
                                IsFlag = DBUtil.Parse<bool>(row["IsFlag"], false),
                                TimePeriodId = DBUtil.Parse<long>(row["TimePeriodId"], 0),
                                TimePeriod = DBUtil.Parse<string>(row["TimePeriod"], string.Empty),
                                TimeValue = DBUtil.Parse<long>(row["TimeValue"], 0),
                                ExclusionPlanNameString = DBUtil.Parse<string>(row["StatusCode"], string.Empty),
                                IsActiveOnPlayer = DBUtil.Parse<bool>(row["IsActiveOnPlayer"], false)
                            });
                        }

                        ExclusionPlan plan = lstExclusionPlan.FirstOrDefault(x => x.ExclusionPlanId == configurableExclusionId);

                        if (dsExclusionPlans != null && dsExclusionPlans.Tables != null && dsExclusionPlans.Tables.Count > 1 && plan != null)
                        {
                            plan.Restrictions = new List<Restriction>();
                            foreach (DataRow row in dsExclusionPlans.Tables[1].Rows)
                            {
                                plan.Restrictions.Add(new Restriction()
                                {
                                    Id = DBUtil.Parse<long>(row["RestrictionID"], 0)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return lstExclusionPlan;
        }


        /// <summary>
        /// Saves the configurable exclusion.
        /// </summary>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <returns></returns>
        public int SaveConfigurableExclusion(ExclusionPlan exclusionPlan)
        {
            string output = string.Empty;
            string properties = exclusionPlan.propertyDetail != null && exclusionPlan.propertyDetail.Count > 0 ? string.Join(",", from property in exclusionPlan.propertyDetail orderby property.PropertyCode ascending select property.PropertyCode.ToString()) : string.Empty;
            string restrictionIds = exclusionPlan.Restrictions != null && exclusionPlan.Restrictions.Count > 0 ? string.Join(",", from restriction in exclusionPlan.Restrictions orderby restriction.Id ascending select restriction.Id.ToString()) : string.Empty;
            var priorityRestriction = exclusionPlan.Restrictions.Where(x => x.Priority != null).OrderBy(x => x.Priority).FirstOrDefault();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_StatusCode_Mrg");
            dbCommand.CommandTimeout = ExclusionTimeOut;
            if (exclusionPlan.ExclusionPlanId > 0)
                db.AddInParameter(dbCommand, "ExclusionPlanId", DbType.Int64, exclusionPlan.ExclusionPlanId);
            db.AddInParameter(dbCommand, "Exclusion", DbType.String, exclusionPlan.ExclusionPlanName.Trim());
            db.AddInParameter(dbCommand, "PropertyRestrictedList", DbType.String, properties);
            db.AddInParameter(dbCommand, "RestrictionIds", DbType.String, restrictionIds);
            db.AddInParameter(dbCommand, "ExclusionDesc", DbType.String, exclusionPlan.ExclusionPlanDescription.Trim());
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, exclusionPlan.Active);
            db.AddInParameter(dbCommand, "IsConfigurableExclusion", DbType.Boolean, (exclusionPlan.ExclusionPlanId > 0) ? exclusionPlan.IsConfigurableExclusion : true);
            db.AddInParameter(dbCommand, "CreatedBy", DbType.String, exclusionPlan.CreatedBy);
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.String, exclusionPlan.UpdatedBy);
            db.AddInParameter(dbCommand, "UserDefaultProperty", DbType.String, exclusionPlan.CreatedPropertyID.Value);
            db.AddInParameter(dbCommand, "IsPurgeBalance", DbType.Boolean, exclusionPlan.IsPurgeBalance);
            db.AddInParameter(dbCommand, "IsFlag", DbType.Boolean, exclusionPlan.IsFlag);
            db.AddInParameter(dbCommand, "TimePeriodId", DbType.Int64, exclusionPlan.TimePeriodId);
            db.AddInParameter(dbCommand, "TimeValue", DbType.Int64, exclusionPlan.TimeValue);
            if (priorityRestriction != null && (exclusionPlan.IsConfigurableExclusion || exclusionPlan.ExclusionPlanId == 0))
            {
                db.AddInParameter(dbCommand, "Priority", DbType.Int16, priorityRestriction.Priority);
                db.AddInParameter(dbCommand, "StatusCodeExternalName", DbType.String, priorityRestriction.ExternalName);
            }
            
            db.AddOutParameter(dbCommand, OUTPUT_PARAM, DbType.Int16, 1);
            try
            {
                db.ExecuteScalar(dbCommand);
                output = db.GetParameterValue(dbCommand, OUTPUT_PARAM).ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return string.IsNullOrEmpty(output) ? 0 : Convert.ToInt16(output);
        }


        /// <summary>
        /// Assigns the exclusion to patron.
        /// </summary>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns></returns>
        public (long,string) AssignExclusionToPatron(ExclusionPlan exclusionPlan, long patronId, DateTime startDate, DateTime? endDate, bool isEdit)
        {
            string output = string.Empty;
            string outputProperty = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_StatusCode_Mrg_sh");

            db.AddInParameter(dbCommand, "PlayerId", DbType.Int64, patronId);
            db.AddInParameter(dbCommand, "StatusCodeId", DbType.Int64, exclusionPlan.ExclusionPlanId);
            db.AddInParameter(dbCommand, "StartDate", DbType.DateTime, startDate);
            db.AddInParameter(dbCommand, "EndDate", DbType.DateTime, endDate);
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, exclusionPlan.Active);
            db.AddInParameter(dbCommand, "CreatedBy", DbType.String, exclusionPlan.CreatedBy);
            db.AddInParameter(dbCommand, "ApprovedBy", DbType.String, exclusionPlan.Authorizer);
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.String, exclusionPlan.UpdatedBy);
            db.AddInParameter(dbCommand, "Source", DbType.String, exclusionPlan.Source);
            db.AddInParameter(dbCommand, "Operation", DbType.String, exclusionPlan.Operation);
            db.AddInParameter(dbCommand, "DefaultPropertyId", DbType.String, exclusionPlan.CreatedPropertyID.Value);
            db.AddInParameter(dbCommand, "IsEdit", DbType.Boolean, isEdit);
            db.AddInParameter(dbCommand, "ExclusionPlanNameIds", DbType.String, exclusionPlan.ExclusionPlanNameIds);
            db.AddInParameter(dbCommand, "Reason", DbType.String, exclusionPlan.Comment);
            db.AddInParameter(dbCommand, "TransactionDTO", DbType.DateTimeOffset, TimeZoneHelper.Instance.GetPropertyTimeZoneDate(exclusionPlan.CreatedPropertyID.Value, DateTimeOffset.Now)); // TimeZoneHelper.Instance.GetPropertyTimeZoneDate(TimeZoneHelper.Instance.GetTimeZoneByPropertyId(exclusionPlan.CreatedPropertyID.Value), DateTime.Now));
            if (exclusionPlan.ExclusionPlanNameId != null)
            {
                db.AddInParameter(dbCommand, "PlanNameId", DbType.Int16, exclusionPlan.ExclusionPlanNameId);
            }
            db.AddOutParameter(dbCommand, OUTPUT_PARAM, DbType.Int64, 0);
            db.AddOutParameter(dbCommand, OUTPUT_PARAM_PROPERTY, DbType.String,int.MaxValue);
            try
            {
                db.ExecuteScalar(dbCommand);
                output = db.GetParameterValue(dbCommand, OUTPUT_PARAM).ToString();
                outputProperty= db.GetParameterValue(dbCommand, OUTPUT_PARAM_PROPERTY).ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return string.IsNullOrEmpty(output) ? (-1, outputProperty): (Convert.ToInt64(output), outputProperty);
        }


        /// <summary>
        /// Assigns the exclusion to patrons.
        /// </summary>
        /// <param name="patrons">The patrons.</param>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="reasonId">The reason identifier.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <returns></returns>
        public DataTable AssignExclusionToPatrons(DataTable patrons, ExclusionPlan exclusionPlan, DateTime startDate, DateTime? endDate, long overrideTypeId, string ipAddress, long? reasonId, bool isPasswordUsed, char operation)
        {
            DataTable dtOutput = new DataTable();
            dtOutput.Columns.Add("Error Details");
            dtOutput.Rows.Add("Error occurred while assigning the Configured Exclusion. Check Error Log for more details.");
            try
            { 
                using (TransactionScope scope = new TransactionScope())
                {
                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                    DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_StatusCodeList_Mrg");
                    dbCommand.CommandTimeout = ExclusionTimeOut;
                    db.AddInParameter(dbCommand, "ExclusionPlanId", DbType.Int64, exclusionPlan.ExclusionPlanId);
                    db.AddInParameter(dbCommand, "TVPUniversalPlayerIds", SqlDbType.Structured, patrons);
                    db.AddInParameter(dbCommand, "DefaultPropertyId", DbType.Int64, exclusionPlan.CreatedPropertyID);
                    db.AddInParameter(dbCommand, "StartDate", DbType.DateTime, startDate);
                    db.AddInParameter(dbCommand, "EndDate", DbType.DateTime, endDate);
                    db.AddInParameter(dbCommand, "OverrideTypeId", DbType.Int64, overrideTypeId);
                    db.AddInParameter(dbCommand, "IPAddress", DbType.String, ipAddress);
                    if (reasonId.HasValue && reasonId.Value > 0)
                    {
                        db.AddInParameter(dbCommand, "ReasonID", DbType.Int64, reasonId);
                    }
                    db.AddInParameter(dbCommand, "PasswordUsed", DbType.Boolean, isPasswordUsed);
                    db.AddInParameter(dbCommand, "Comment", DbType.String, exclusionPlan.Comment);
                    db.AddInParameter(dbCommand, "CreatedBy", DbType.String, exclusionPlan.CreatedBy);
                    db.AddInParameter(dbCommand, "CreatedDTO", DbType.DateTimeOffset, TimeZoneHelper.Instance.GetPropertyTimeZoneDate(exclusionPlan.CreatedPropertyID.Value, DateTimeOffset.Now));
                    db.AddInParameter(dbCommand, "Operation", DbType.String, operation);
                    db.AddInParameter(dbCommand, "ApprovedBy", DbType.String, exclusionPlan.Authorizer);
                    db.AddInParameter(dbCommand, "ExclusionPlanNameIds", DbType.String, exclusionPlan.ExclusionPlanNameIds);

                    DataSet ds = db.ExecuteDataSet(dbCommand);
                    dtOutput = ds != null && ds.Tables.Count > 0 ? ds.Tables[0] : dtOutput;

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return dtOutput;
        }

        /// <summary>
        /// Removes the configured exclusion plan from patrons.
        /// </summary>
        /// <param name="patrons">The patrons.</param>
        /// <param name="exclusionPlan">The exclusion plan.</param>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="reasonId">The reason identifier.</param>
        /// <param name="isPasswordUsed">if set to <c>true</c> [is password used].</param>
        /// <param name="errorHeader"></param>
        /// <param name="errorMessage"></param>
        /// <returns></returns>
        public DataTable RemoveExclusionFromPatrons(DataTable patrons, ExclusionPlan exclusionPlan, long overrideTypeId, string ipAddress, long? reasonId, bool isPasswordUsed, string errorHeader, string errorMessage, char operation, DateTime endDateTime)
        {
            DataTable dtOutput = new DataTable();
            dtOutput.Columns.Add(errorHeader);
            dtOutput.Rows.Add(errorMessage);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    var db = (SqlDatabase)factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                    //Once the DB Proc is ready will be updating the Procedure Name/Parameters below.
                    DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_StatusCodeList_Mrg");
                    dbCommand.CommandTimeout = ExclusionTimeOut;
                    db.AddInParameter(dbCommand, "ExclusionPlanId", DbType.Int64, exclusionPlan.ExclusionPlanId);
                    db.AddInParameter(dbCommand, "TVPUniversalPlayerIds", SqlDbType.Structured, patrons);
                    db.AddInParameter(dbCommand, "DefaultPropertyId", DbType.Int64, exclusionPlan.CreatedPropertyID);
                    db.AddInParameter(dbCommand, "OverrideTypeId", DbType.Int64, overrideTypeId);
                    db.AddInParameter(dbCommand, "IPAddress", DbType.String, ipAddress);
                    if (reasonId.HasValue && reasonId.Value > 0)
                    {
                        db.AddInParameter(dbCommand, "ReasonID", DbType.Int64, reasonId);
                    }
                    db.AddInParameter(dbCommand, "PasswordUsed", DbType.Boolean, isPasswordUsed);
                    db.AddInParameter(dbCommand, "Comment", DbType.String, exclusionPlan.Comment);
                    db.AddInParameter(dbCommand, "CreatedBy", DbType.String, exclusionPlan.CreatedBy);
                    db.AddInParameter(dbCommand, "CreatedDTO", DbType.DateTimeOffset, TimeZoneHelper.Instance.GetPropertyTimeZoneDate(exclusionPlan.CreatedPropertyID.Value, DateTimeOffset.Now));
                    db.AddInParameter(dbCommand, "Operation", DbType.String, operation);
                    db.AddInParameter(dbCommand, "ApprovedBy", DbType.String, exclusionPlan.Authorizer);
                    db.AddInParameter(dbCommand, "ExclusionPlanNameIds", DbType.String, exclusionPlan.ExclusionPlanNameIds);
                    db.AddInParameter(dbCommand, "EndDate", DbType.DateTime, endDateTime);
                    DataSet ds = db.ExecuteDataSet(dbCommand);
                    dtOutput = ds != null && ds.Tables.Count > 0 ? ds.Tables[0] : dtOutput;

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return dtOutput;
        }

        /// <summary>
        /// Gets the patron exclusions.
        /// </summary>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="userGroup"></param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <returns></returns>
        public List<ExclusionPlan> GetPatronExclusions(long patronId, DateTime currentDate, string userGroup, bool active = true)
        {
            List<ExclusionPlan> lstExclusionPlan = new List<ExclusionPlan>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_StatusCode_Get");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, patronId);
            db.AddInParameter(dbCommand, "@CurrentDateTime", DbType.DateTime, currentDate);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
            db.AddInParameter(dbCommand, "@AdGroups", DbType.String, userGroup);
            try
            {
                using (DataSet dsExclusionPlans = db.ExecuteDataSet(dbCommand))
                {
                    if (dsExclusionPlans != null && dsExclusionPlans.Tables != null && dsExclusionPlans.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsExclusionPlans.Tables[0].Rows)
                        {
                            lstExclusionPlan.Add(new ExclusionPlan()
                            {
                                ExclusionPlanId = DBUtil.Parse<long>(row["StatusCodeId"], 0),
                                PlayerStatusCodeId = DBUtil.Parse<long>(row["PlayerStatusCodeId"], 0),
                                Property = DBUtil.Parse<string>(row["PropertyName"], string.Empty),
                                ExclusionPlanName = DBUtil.Parse<string>(row["StatusCode"], string.Empty),
                                StartDate = row["StartDate"] == DBNull.Value ? string.Empty : DBUtil.Parse<DateTime>(row["StartDate"]).ToString(ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat),
                                EndDate = row["EndDate"] == DBNull.Value ? string.Empty : DBUtil.Parse<DateTime>(row["EndDate"]).ToString(ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat),
                                Active = DBUtil.Parse<bool>(row["Active"], false),
                                IsRemovable = DBUtil.Parse<bool>(row["IsExclusionRemove"], false),
                                Comment = DBUtil.Parse<string>(row["Comments"], string.Empty),
                                IsConfigurableExclusion= DBUtil.Parse<bool>(row["IsConfigurableExclusion"], false),
                                IsLocalExclusion = DBUtil.Parse<bool>(row["IsLocalExclusion"], false),
                                ExclusionPlanDescription = DBUtil.Parse<string>(row["StatusCodeDesc"], string.Empty),
                                ExclusionPlanNameId = DBUtil.Parse<short>(row["ExclusionPlanIds"], 0),
                                ExclusionPlanNameString = DBUtil.Parse<string>(row["ExclusionPlanName"], string.Empty),
                                ExcludedPropertyIds = DBUtil.Parse<string>(row["GroupList"], string.Empty),
                                TransactionDTO = DBUtil.Parse<DateTimeOffset>(row["TransactionDTO"]),
                                StatusCode = DBUtil.Parse<string>(row["StatusCode"], string.Empty)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return lstExclusionPlan;
        }

        public List<PlayerExclusionFlagStatus> usp_UC_PL_StatusCodeFlag_Get(long PlayerId, DateTime currentDate)
        {
            List<PlayerExclusionFlagStatus> exclusionFlagStatus = new List<PlayerExclusionFlagStatus>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_StatusCodeFlag_Get");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, PlayerId);
            db.AddInParameter(dbCommand, "@CurrentDateTime ", DbType.DateTime, currentDate);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            PlayerExclusionFlagStatus playerExclusionFlagStatus = new PlayerExclusionFlagStatus();
                            playerExclusionFlagStatus.IsPlayerExclusion = Convert.ToBoolean(dataReader["IsPlayerExclusion"]);
                            playerExclusionFlagStatus.IsConfigurableExclusion = Convert.ToBoolean(dataReader["IsConfigurableExclusion"]);
                            playerExclusionFlagStatus.IsLocalExclusion = Convert.ToBoolean(dataReader["IsLocalExclusion"]);
                            playerExclusionFlagStatus.IsUniversalExclusion = Convert.ToBoolean(dataReader["IsUniversalExclusion"]);
                            playerExclusionFlagStatus.IsFlag = Convert.ToBoolean(dataReader["IsFlag"]);
                            exclusionFlagStatus.Add(playerExclusionFlagStatus);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return exclusionFlagStatus;
        }
        #endregion
    }
}