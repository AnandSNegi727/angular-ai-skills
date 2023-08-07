using System;
using System.Collections.Generic;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Linq;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using Entity;
using System.Data.Common;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL.Utilities;
using BUSINESS.Interfaces;

namespace BUSINESS.DAL
{
    public class DiscountPromotionDAL : IDiscountPromotionDAL
    {
        #region Public Methods

        /// <summary>
        /// The xc CNN string
        /// </summary>
        private const string XcCnnString = "LoyaltyConnString";
        /// <summary>
        /// The discountcrieria delete
        /// </summary>
        private const string DISCOUNTCRIERIA_DELETE = "dbo.USP_UC_X_DiscountsCriteriaDiscount_Delete";
        /// <summary>
        /// The discountcriteriaid parameter
        /// </summary>
        private const string DISCOUNTCRITERIAID_PARAM = "@DiscountCiteriaID";
        /// <summary>
        /// The discountid parameter
        /// </summary>
        private const string DISCOUNTID_PARAM = "@DiscountID";
        /// <summary>
        /// The updatedby parameter
        /// </summary>
        private const string UPDATEDBY_PARAM = "@UpdatedBy";
        #endregion

        /// <summary>
        /// Gets the discount history.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="DiscountHistoryID">The discount history identifier.</param>
        /// <returns></returns>
        public List<DiscountDetail> GetDiscountHistory(string PlayerID, long DiscountHistoryID)
        {
            List<DiscountDetail> dsDiscountHistorySummary = new List<DiscountDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_PL_DiscountHist_Get]");
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, PlayerID);
            if (DiscountHistoryID != 0)
            {
                db.AddInParameter(dbCommand, "@DiscountHistoryID", DbType.Int64, DiscountHistoryID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            DiscountDetail dsDetail = new DiscountDetail();
                            dsDetail.DiscountID = DataParser.GetSafeLong(dataReader, "DiscountID", 0);
                            dsDetail.DiscountHistoryID = DataParser.GetSafeLong(dataReader, "DiscountHistoryID", 0);
                            dsDetail.DiscountName = DataParser.GetSafeString(dataReader, "DiscountName", string.Empty);
                            dsDetail.StartDate = DataParser.GetSafeDateTime(dataReader, "TransactionDate", DateTime.MinValue);
                            dsDetail.EndDate = DataParser.GetSafeDateTime(dataReader, "GamingDate", DateTime.MinValue);
                            dsDetail.Status = DataParser.GetSafeString(dataReader, "Status", string.Empty);
                            dsDetail.FlatAmount = DataParser.GetSafeDecimal(dataReader, "Amount", 0);
                            dsDetail.Percentage = DataParser.GetSafeDecimal(dataReader, "Percentage", 0);
                            dsDetail.DiscountAmount = DataParser.GetSafeDecimal(dataReader, "DiscountAmount", 0);
                            dsDetail.TotalAmount = DataParser.GetSafeDecimal(dataReader, "TotalAmount", 0);
                            dsDetail.Property = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty);
                            dsDetail.OutletID = DataParser.GetSafeString(dataReader, "OutletName", string.Empty);
                            dsDetail.RevenueCenter = DataParser.GetSafeString(dataReader, "RevenueCenter", string.Empty);
                            dsDetail.TerminalID = DataParser.GetSafeString(dataReader, "POSTerminalID", string.Empty);
                            dsDetail.UserID = DataParser.GetSafeString(dataReader, "UserID", string.Empty);
                            dsDiscountHistorySummary.Add(dsDetail);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDiscountHistory", "Discounts", ex.Message);
            }
            return dsDiscountHistorySummary;
        }

        /// <summary>
        /// Inserts the group discount mapping.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <param name="GroupIDs">The group i ds.</param>
        public void InsertGroupDiscountMapping(long DiscountID, string GroupIDs)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountGroupMapping_Insert]");
            db.AddInParameter(dbCommand, DISCOUNTID_PARAM, DbType.Int64, DiscountID);
            db.AddInParameter(dbCommand, "@GroupIDs", DbType.String, GroupIDs);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertGroupDiscountMapping", "DiscountDal", ex.Message);
            }

        }

        /// <summary>
        /// Gets the group discount mapping.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        public DataTable GetGroupDiscountMapping(long DiscountID)
        {
            DataSet dsGroupDiscountMapping = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountGroupMapping_Get]");
            db.AddInParameter(dbCommand, DISCOUNTID_PARAM, DbType.Int64, DiscountID);

            try
            {
                dsGroupDiscountMapping = db.ExecuteDataSet(dbCommand);
                if (dsGroupDiscountMapping != null && dsGroupDiscountMapping.Tables != null && dsGroupDiscountMapping.Tables.Count > 0)
                {
                    dt = dsGroupDiscountMapping.Tables[0];
                    if (dsGroupDiscountMapping != null && dsGroupDiscountMapping.Tables != null && dsGroupDiscountMapping.Tables.Count > 0)
                    {
                        dt = dsGroupDiscountMapping.Tables[0];
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetGroupDiscountMapping", "DiscountsDAL", ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Gets the alldiscount group.
        /// </summary>
        /// <param name="TerminalGroupID">The terminal group identifier.</param>
        /// <returns></returns>
        public List<TerminalGroup> GetAlldiscountGroup(long? TerminalGroupID)
        {
            List<TerminalGroup> lstTerminalGroup = new List<TerminalGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_TerminalGroup_GetAll]");
            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, TerminalGroupID);

            try
            {
                TerminalGroup terminalGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        terminalGroup = new TerminalGroup();
                        terminalGroup.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("TerminalGroupID"));
                        terminalGroup.GroupName = reader.GetString(reader.GetOrdinal("GroupName"));
                        terminalGroup.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        terminalGroup.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        lstTerminalGroup.Add(terminalGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupListData", "TerminalOfferDAL", ex.Message);
            }
            return lstTerminalGroup;
        }

        /// <summary>
        /// Gets the list query.
        /// </summary>
        /// <param name="DiscountCriteriaID">The discount criteria identifier.</param>
        /// <param name="criteriatype">The criteriatype.</param>
        /// <returns></returns>
        public Dictionary<int, string> GetListQuery(long DiscountCriteriaID, string criteriatype = null)
        {
            Dictionary<int, string> _listQueryResult = new Dictionary<int, string>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountCriteria_ListQuery]");
            db.AddInParameter(dbCommand, "@DiscountCriteriaID", DbType.Int64, DiscountCriteriaID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            if (criteriatype == "UserGroup (equal to)")
                                _listQueryResult.Add(Convert.ToInt32(dataReader["ID"]), Convert.ToString(dataReader["NAME"]));
                            else
                                _listQueryResult.Add(Convert.ToInt32(dataReader["ID"]), Convert.ToString(dataReader["Value"]));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDiscountPromotionDetail", "DiscountsDAL", ex.Message);
            }
            return _listQueryResult;
        }

        /// <summary>
        /// Deletes the criteria value.
        /// </summary>
        /// <param name="DiscountCiteriaID">The discount citeria identifier.</param>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        public void DeleteCriteriaValue(long DiscountCiteriaID, long DiscountID, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(XcCnnString);
            var dbCommand = db.GetStoredProcCommand(DISCOUNTCRIERIA_DELETE);
            db.AddInParameter(dbCommand, DISCOUNTCRITERIAID_PARAM, DbType.Int64, DiscountCiteriaID);
            db.AddInParameter(dbCommand, DISCOUNTID_PARAM, DbType.Int64, DiscountID);
            db.AddInParameter(dbCommand, UPDATEDBY_PARAM, DbType.String, UpdatedBy);
            db.ExecuteNonQuery(dbCommand);
        }

        /// <summary>
        /// Creates the discount promotion.
        /// </summary>
        /// <param name="objPromo">The object promo.</param>
        public int CreateDiscountPromotion(DiscountPromotion objPromo)
        {
            int result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            using (DbConnection connection = db.CreateConnection())
            {
                connection.Open();

                string PropertyIDs = string.Empty;
                string PropertyGroupIDs = string.Empty;

                if (objPromo.AssociatedProperties != null && objPromo.AssociatedProperties.Any())
                {
                    PropertyGroupIDs = String.Join(",", objPromo.AssociatedProperties.Where(x => x.IsPropertyGroup == true).Select(x => x.PropertyId));
                    PropertyIDs = String.Join(",", objPromo.AssociatedProperties.Where(x => x.IsPropertyGroup == false).Select(x => x.PropertyId));
                }

                var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountPromotion_Create]");
                PopulateCommandParams(objPromo, db, dbCommand);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objPromo.CreatedBy);
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.String, objPromo.CreatedDate);
                db.AddInParameter(dbCommand, "@PropertyGroupIDs", DbType.String, PropertyGroupIDs);
                db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, PropertyIDs);
                try
                {
                    var DiscountID = SafeDataUtil.SafeLong(db.ExecuteScalar(dbCommand));
                    var dbCriteriaCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountsCriteriaDiscount_Insert]");
                    foreach (var item in objPromo.DiscountCriteriaValues)
                    {
                        dbCriteriaCommand.Parameters.Clear();
                        db.AddInParameter(dbCriteriaCommand, "@CriteriaID", DbType.Int64, item.CriteriaID);
                        db.AddInParameter(dbCriteriaCommand, "@CriteriaValue", DbType.String, item.CriteriaValue);
                        db.AddInParameter(dbCriteriaCommand, DISCOUNTID_PARAM, DbType.Int64, DiscountID);
                        db.AddInParameter(dbCriteriaCommand, "@UserName", DbType.String, objPromo.CreatedBy);

                        result = db.ExecuteNonQuery(dbCriteriaCommand);
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("CreateDiscountPromotion", "DiscountsDAL", ex.Message);
                    result = 2;
                }
            }
            return result;
        }

        /// <summary>
        /// Updates the discount promotion.
        /// </summary>
        /// <param name="objPromo">The object promo.</param>
        public int UpdateDiscountPromotion(DiscountPromotion objPromo)
        {
            string PropertyIDs = string.Empty;
            string PropertyGroupIDs = string.Empty;
            int result = 0;

            if (objPromo.AssociatedProperties != null && objPromo.AssociatedProperties.Any())
            {
                PropertyGroupIDs = String.Join(",", objPromo.AssociatedProperties.Where(x => x.IsPropertyGroup == true).Select(x => x.PropertyId));
                PropertyIDs = String.Join(",", objPromo.AssociatedProperties.Where(x => x.IsPropertyGroup == false).Select(x => x.PropertyId));
            }

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            using (DbConnection connection = db.CreateConnection())
            {
                connection.Open();
                var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountPromotion_Update]");

                PopulateCommandParams(objPromo, db, dbCommand);
                db.AddInParameter(dbCommand, DISCOUNTID_PARAM, DbType.Int64, objPromo.DiscountID);
                db.AddInParameter(dbCommand, UPDATEDBY_PARAM, DbType.String, objPromo.UpdatedBy);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.String, objPromo.UpdatedDate);
                db.AddInParameter(dbCommand, "@PropertyGroupIDs", DbType.String, PropertyGroupIDs);
                db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, PropertyIDs);
                try
                {
                    result = db.ExecuteNonQuery(dbCommand);
                    var db1 = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
                    var dbCriteriaCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountsCriteriaDiscount_Insert]");
                    foreach (var item in objPromo.DiscountCriteriaValues)
                    {
                        dbCriteriaCommand.Parameters.Clear();
                        db.AddInParameter(dbCriteriaCommand, "@CriteriaID", DbType.Int64, item.CriteriaID);
                        db.AddInParameter(dbCriteriaCommand, "@CriteriaValue", DbType.String, item.CriteriaValue);
                        db.AddInParameter(dbCriteriaCommand, DISCOUNTID_PARAM, DbType.Int64, objPromo.DiscountID);
                        db.AddInParameter(dbCriteriaCommand, "@UserName", DbType.String, objPromo.UpdatedBy);
                        db.ExecuteNonQuery(dbCriteriaCommand);
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("UpdateDiscountPromotion", "DiscountsDAL", ex.Message);
                    result = 2;
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the discount promotion detail.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        public DiscountPromotion GetDiscountPromotionDetail(long DiscountID)
        {
            DiscountPromotion discPromotionObj = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountPromotion_Get]");
            db.AddInParameter(dbCommand, DISCOUNTID_PARAM, DbType.Int64, DiscountID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            discPromotionObj = new DiscountPromotion();
                            discPromotionObj.DiscountCriteria = new List<string>();

                            discPromotionObj.DiscountTypeID = DataParser.GetSafeLong(dataReader, "DiscountTypeID", 0);
                            discPromotionObj.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                            discPromotionObj.Description = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                            discPromotionObj.Amount = DataParser.GetSafeDecimal(dataReader, "Amount", 0);
                            discPromotionObj.Percentage = DataParser.GetSafeDecimal(dataReader, "Percentage", 0);
                            discPromotionObj.DailyMaximum = DataParser.GetSafeDecimal(dataReader, "DailyMaximum", 0);
                            discPromotionObj.DailyUsage = DataParser.GetSafeLong(dataReader, "DailyUsage", 0);
                            discPromotionObj.WeeklyUsage = DataParser.GetSafeLong(dataReader, "WeeklyUsage", 0);
                            discPromotionObj.MaximumUsage = DataParser.GetSafeLong(dataReader, "MaximumUsage", 0);
                            discPromotionObj.IsActiveMonday = DataParser.GetSafeBool(dataReader, "ActiveMonday", false);
                            discPromotionObj.IsActiveTuesday = DataParser.GetSafeBool(dataReader, "ActiveTuesday", false);
                            discPromotionObj.IsActiveWednesday = DataParser.GetSafeBool(dataReader, "ActiveWednesday", false);
                            discPromotionObj.IsActiveThursday = DataParser.GetSafeBool(dataReader, "ActiveThursday", false);
                            discPromotionObj.IsActiveFriday = DataParser.GetSafeBool(dataReader, "ActiveFriday", false);
                            discPromotionObj.IsActiveSaturday = DataParser.GetSafeBool(dataReader, "ActiveSaturday", false);
                            discPromotionObj.IsActiveSunday = DataParser.GetSafeBool(dataReader, "ActiveSunday", false);
                            discPromotionObj.StartDate = DataParser.GetSafeDateTime(dataReader, "StartDate", DateTime.MinValue);
                            discPromotionObj.EndDate = DataParser.GetSafeDateTime(dataReader, "EndDate", DateTime.MinValue);
                            discPromotionObj.SortOrder = DataParser.GetSafeInt(dataReader, "SortOrder", 0);
                            discPromotionObj.IsActive = DataParser.GetSafeBool(dataReader, "Active", false);
                            discPromotionObj.Properties = DataParser.GetSafeString(dataReader, "Properties", string.Empty);
                            discPromotionObj.RevenueCentre = DataParser.GetSafeString(dataReader, "RevenueCenter", string.Empty);

                            if (dataReader.NextResult())
                            {

                                while (dataReader.Read())
                                {
                                    string DiscountCriteria = DataParser.GetSafeString(dataReader, "CriteriaName", string.Empty);
                                    discPromotionObj.DiscountCriteria.Add(DiscountCriteria);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDiscountPromotionDetail", "DiscountsDAL", ex.Message);
            }
            return discPromotionObj;

        }



        /// <summary>
        /// Gets the Discount-Property Mappings for given DiscountID.
        /// </summary>
        /// <param name="DiscountID">DiscountID against whom mappings has to be retrieved.</param>
        /// <returns>
        /// List of Properties.
        /// </returns>
        public static List<Property> USP_UC_X_PropertyDiscountMapping_Get(long DiscountID)
        {
            List<Property> lstProperty = new List<Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XcCnnString);
            DbCommand dbCommand;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_PropertyDiscountMapping_Get");
            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, DiscountID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        Property propertyDetails = new Property();
                        propertyDetails.PropertyId = SafeDataUtil.SafeLong(reader["PropertyID"]);
                        propertyDetails.PropertyName = SafeDataUtil.SafeString(reader["PropertyName"]);
                        propertyDetails.IsPropertyGroup = SafeDataUtil.SafeBool(reader["IsGroup"].ToString());
                        lstProperty.Add(propertyDetails);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_X_PropertyDiscountMapping_Get", "DiscountPromotionDal", ex.Message);
            }
            return lstProperty;

        }

        /// <summary>
        /// This method inserts the Discount-Property Mappings in table UC_X_PropertyDiscountMapping.
        /// </summary>
        /// <param name="DiscountID">DiscountID against whom the Properties are to be associated.</param>
        /// <param name="propertyIDs">propertyIDs in string form separated by ','. For EX "1,2,3,4"</param>
        /// <returns>
        /// once the PropertyDiscountMapping is Updated it returns PropertyDiscountMappingID.
        /// </returns>
        public static string USP_UC_X_PropertyDiscountMapping_Insert(long DiscountID, string propertyIDs)
        {
            string result = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XcCnnString);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("USP_UC_X_PropertyDiscountMapping_Insert");

            db.AddInParameter(dbCommand, DISCOUNTID_PARAM, DbType.Int64, DiscountID);
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIDs);

            try
            {

                DataSet ds = db.ExecuteDataSet(dbCommand);
                DataTable dt = ds.Tables[0];
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    result = row["ResultReason"].ToString();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_X_PropertyDiscountMapping_Insert", "DiscountPromotionDal", ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Gets the available discounts.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public List<DiscountDetail> GetAvailableDiscounts(string PlayerID)
        {
            List<DiscountDetail> dsAvailableDiscount = new List<DiscountDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Discounts_Get_Gateway]");
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, PlayerID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            DiscountDetail dsDetail = new DiscountDetail();
                            dsDetail.DiscountID = DataParser.GetSafeLong(dataReader, "DiscountID", 0);
                            dsDetail.DiscountName = DataParser.GetSafeString(dataReader, "DiscountName", string.Empty);
                            dsDetail.StartDate = DataParser.GetSafeDateTime(dataReader, "StartTime", DateTime.MinValue);
                            dsDetail.EndDate = DataParser.GetSafeDateTime(dataReader, "EndTime", DateTime.MinValue);
                            // dsDetail.Status = DataParser.GetSafeString(dataReader, "Status", string.Empty);
                            dsDetail.FlatAmount = DataParser.GetSafeDecimal(dataReader, "Amount", 0);
                            dsDetail.Percentage = DataParser.GetSafeDecimal(dataReader, "Percentage", 0);
                            dsDetail.DiscountAmount = DataParser.GetSafeDecimal(dataReader, "DiscountAmount", 0);
                            dsDetail.TotalAmount = DataParser.GetSafeDecimal(dataReader, "TotalAmount", 0);
                            dsDetail.Property = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty);
                            dsAvailableDiscount.Add(dsDetail);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAvailableDiscounts", "Discounts", ex.Message);
            }
            return dsAvailableDiscount;
        }

        /// <summary>
        /// Gets all discount locations.
        /// </summary>
        /// <param name="discountID">The discount identifier.</param>
        /// <returns></returns>
        public List<Property> GetAllDiscountLocations(long? discountID = null)
        {
            List<Property> lstProp = new List<Property>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CorporateReward_PropertyGroupProperty_Get");
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.Int64, discountID);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader != null && reader.Read())
                    {
                        Property objProperty = new Property();
                        objProperty.PropertyId = SafeDataUtil.SafeLong(reader["Id"]);
                        objProperty.PropertyName = SafeDataUtil.SafeString(reader["PropertyName"]);
                        objProperty.IsPropertyGroup = SafeDataUtil.SafeBool(reader["IsPropertyGroup"].ToString());
                        lstProp.Add(objProperty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRedemptionLocation", "CorporateRewardsDAL", ex.Message);
            }

            return lstProp;
        }

        /// <summary>
        /// Gets the CorporateReward-Property Mappings for given CorporateReward.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns>
        /// Corporate Reward Instance with updated Mappings.
        /// </returns>
        public List<Property> GetDiscountPropertyMapping(long DiscountID)
        {
            List<Property> lstProperty = new List<Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_PropertyDiscountMapping_Get");
            db.AddInParameter(dbCommand, DISCOUNTID_PARAM, DbType.Int64, DiscountID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        Property propertyDetails = new Property();
                        propertyDetails.PropertyId = SafeDataUtil.SafeLong(reader["PropertyID"]);
                        propertyDetails.PropertyName = SafeDataUtil.SafeString(reader["PropertyName"]);
                        propertyDetails.IsPropertyGroup = SafeDataUtil.SafeBool(reader["IsGroup"].ToString());
                        lstProperty.Add(propertyDetails);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_X_PropertyCorporateRewardMapping_Get", "CorporateRewardsDAL", ex.Message);
            }
            return lstProperty;

        }

        /// <summary>
        /// Gets the discount criteria list.
        /// </summary>
        /// <returns></returns>
        public DataTable GetDiscountCriteriaList()
        {
            DataSet dsDiscountCriteria = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountCriteria_GetAll]");
            try
            {
                dsDiscountCriteria = db.ExecuteDataSet(dbCommand);
                if (dsDiscountCriteria != null && dsDiscountCriteria.Tables != null && dsDiscountCriteria.Tables.Count > 0)
                {
                    dt = dsDiscountCriteria.Tables[0];
                    if (dsDiscountCriteria != null && dsDiscountCriteria.Tables != null && dsDiscountCriteria.Tables.Count > 0)
                    {
                        dt = dsDiscountCriteria.Tables[0];
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDiscountCriteriaList", "DiscountsDAL", ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Gets the discount criteri by discount identifier.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        /// <returns></returns>
        public DataTable GetDiscountCriteriByDiscountID(long DiscountID)
        {
            DataSet dsDiscountCriteria = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountsCriteriaDiscount_Get]");
            db.AddInParameter(dbCommand, DISCOUNTID_PARAM, DbType.Int64, DiscountID);
            try
            {
                dsDiscountCriteria = db.ExecuteDataSet(dbCommand);
                if (dsDiscountCriteria != null && dsDiscountCriteria.Tables != null && dsDiscountCriteria.Tables.Count > 0)
                {
                    dt = dsDiscountCriteria.Tables[0];
                    if (dsDiscountCriteria != null && dsDiscountCriteria.Tables != null && dsDiscountCriteria.Tables.Count > 0)
                    {
                        dt = dsDiscountCriteria.Tables[0];
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDiscountCriteriaByDiscountID", "DiscountsDAL", ex.Message);
            }
            return dt;
        }


        #region Private Methods

        /// <summary>
        /// Populates the command parameters.
        /// </summary>
        /// <param name="objPromo">The object promo.</param>
        /// <param name="db">The database.</param>
        /// <param name="dbCommand">The database command.</param>
        private void PopulateCommandParams(DiscountPromotion objPromo, Database db, DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@DiscountTypeID", DbType.Int64, objPromo.DiscountTypeID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objPromo.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, objPromo.Description);
            db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, objPromo.Amount);
            db.AddInParameter(dbCommand, "@Percentage", DbType.Decimal, objPromo.Percentage);
            db.AddInParameter(dbCommand, "@DailyMaximum", DbType.Decimal, objPromo.DailyMaximum);
            db.AddInParameter(dbCommand, "@DailyUsage", DbType.Int64, objPromo.DailyUsage);
            db.AddInParameter(dbCommand, "@WeeklyUsage", DbType.Int64, objPromo.WeeklyUsage);
            db.AddInParameter(dbCommand, "@MaximumUsage", DbType.Int64, objPromo.MaximumUsage);
            db.AddInParameter(dbCommand, "@ActiveMonday", DbType.Boolean, objPromo.IsActiveMonday);
            db.AddInParameter(dbCommand, "@ActiveTuesday", DbType.Boolean, objPromo.IsActiveTuesday);
            db.AddInParameter(dbCommand, "@ActiveWednesday", DbType.Boolean, objPromo.IsActiveWednesday);
            db.AddInParameter(dbCommand, "@ActiveThursday", DbType.Boolean, objPromo.IsActiveThursday);
            db.AddInParameter(dbCommand, "@ActiveFriday", DbType.Boolean, objPromo.IsActiveFriday);
            db.AddInParameter(dbCommand, "@ActiveSaturday", DbType.Boolean, objPromo.IsActiveSaturday);
            db.AddInParameter(dbCommand, "@ActiveSunday", DbType.Boolean, objPromo.IsActiveSunday);
            db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, objPromo.StartDate == DateTime.MinValue ? null : objPromo.StartDate);
            db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, objPromo.EndDate == DateTime.MinValue ? null : objPromo.EndDate);
            db.AddInParameter(dbCommand, "@SortOrder", DbType.Int32, objPromo.SortOrder);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objPromo.IsActive);
            db.AddInParameter(dbCommand, "@RevenueCenter", DbType.String, objPromo.RevenueCentre);

        }

        #endregion
    }
}