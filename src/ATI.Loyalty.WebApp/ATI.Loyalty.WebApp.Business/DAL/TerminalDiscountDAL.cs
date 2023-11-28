using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace BUSINESS.DAL
{
    public class TerminalDiscountDAL
    {
        #region Member Variables
        
        public readonly Database _db;
        public readonly LogDAL _logger;
        #endregion

        #region Constants
        private const string UPDATED_BY = "@UpdatedBy";
        #endregion

        #region Constructor

        public TerminalDiscountDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
        }

        #endregion
        
        #region Terminal Groups

        /// <summary>
        /// To Get Property List.
        /// </summary>
        /// <returns>List of Properyt Info.</returns>
        public static List<LookupInfo> GetPropertyList(string PropertyIDs)
        {
            List<LookupInfo> propertyList = new List<LookupInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Property_GetActive");
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, PropertyIDs);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.Name = reader.GetString(reader.GetOrdinal("PropertyName"));
                        propertyList.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyList", "TerminalDiscountDAL", ex.Message);
            }
            return propertyList;
        }

        /// <summary>
        /// To Get Terminal Group List
        /// </summary>
        /// <param name="TerminalGroupID"></param>
        /// <returns></returns>
        public static List<TerminalGroupDiscount> GetTerminalGroupListData(long PropertyID)
        {
            List<TerminalGroupDiscount> lstTerminalGroup = new List<TerminalGroupDiscount>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_TerminalDiscountGroups_GetByPropertyId");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
            try
            {
                TerminalGroupDiscount terminalGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        terminalGroup = new TerminalGroupDiscount();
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
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupListData", "TerminalDiscountDAL", ex.Message);
            }
            return lstTerminalGroup;
        }
        #endregion

        #region Discount Mapping

        /// <summary>
        /// To Get All Discounts List.
        /// </summary>
        /// <returns></returns>
        public static List<LookupInfo> GetActiveDiscountsByPropertyId(long? propertyId = null)
        {
            List<LookupInfo> discounts = new List<LookupInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_Discount_GetActiveByPropertyId]");
            if (propertyId != null && propertyId != 0)
            {
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
            }
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal("DiscountId"));
                        data.Name = reader.GetString(reader.GetOrdinal("DiscountName"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        discounts.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveDiscountsByPropertyId", "TerminalDiscountDAL", ex.Message);
            }
            return discounts;
        }

        public static List<LookupInfo> GetActiveDiscountsForNullPropertyID(DateTime? startDate = null, DateTime? endDate = null)
        {
            List<LookupInfo> discounts = new List<LookupInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_Discount_GetActiveDiscounts]");
            if (startDate.HasValue)
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, startDate.Value);
            if (endDate.HasValue)
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, endDate.Value);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal("DiscountId"));
                        data.Name = reader.GetString(reader.GetOrdinal("DiscountName"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.PropertyIds = !reader.IsDBNull(reader.GetOrdinal("PropertyIDs")) ? reader.GetString(reader.GetOrdinal("PropertyIDs")) : string.Empty;
                        discounts.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveDiscounts", "TerminalDiscountDAL", ex.Message);
            }
            return discounts;

        }

        /// <summary>
        /// Get Terminal details By Group ID.
        /// </summary>
        /// <param name="terminalGroupID"></param>
        /// <returns></returns>
        public static List<TerminalGroupDiscount> GetTerminalDiscountGroupsByID(long propertyId, long discountID)
        {
            List<TerminalGroupDiscount> lstTerminalGroup = new List<TerminalGroupDiscount>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_TerminalDiscountsGroups_GetByID]");
            db.AddInParameter(dbCommand, "@TerminalDiscountId", DbType.Int64, discountID);
            if (propertyId != 0)
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            try
            {
                TerminalGroupDiscount terminalGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        terminalGroup = new TerminalGroupDiscount();
                        terminalGroup.DiscountID = reader.GetInt64(reader.GetOrdinal("DiscountId"));
                        terminalGroup.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("TerminalGroupID"));
                        terminalGroup.GroupName = reader.GetString(reader.GetOrdinal("GroupName"));
                        lstTerminalGroup.Add(terminalGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTerminalDiscountGroupsByID", "TerminalDiscountDAL", ex.Message);
            }
            return lstTerminalGroup;
        }

        /// <summary>
        /// To Insert Terminal Groups.
        /// </summary>
        /// <param name="discountId">The discount identifier.</param>
        /// <param name="terminalGroupIds">The terminal group ids.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="successCode">The success code.</param>
        /// <param name="successMessage">The success message.</param>
        public static void InsertTerminalGroups(long discountId, string terminalGroupIds, string updatedBy, out long successCode, out string successMessage)
        {
            successCode = 0;
            successMessage = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountTerminalGroups_InsUpd]");

            db.AddInParameter(dbCommand, "@DiscountID", DbType.Int64, discountId);
            db.AddInParameter(dbCommand, "@TerminalGroupIDs", DbType.String, terminalGroupIds);
            db.AddInParameter(dbCommand, UPDATED_BY, DbType.String, updatedBy);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        successCode = reader.GetInt64(reader.GetOrdinal("Code"));
                        successMessage = reader.GetString(reader.GetOrdinal("Message"));
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertDiscountTerminalGroups", "TerminalDiscountDAL", ex.Message);
            }
        }

        /// <summary>
        /// Get All the Terminal Groups Based on given PropertyID
        /// </summary>
        /// <param name="PropertyID">Key to fetch the respective TerminalGroups</param>
        /// <returns>List of TerminalGroupDiscount</returns>
        public static List<TerminalGroupDiscount> GetTerminalGroupsByPropertyID(long PropertyID)
        {
            List<TerminalGroupDiscount> TerminalGroups = new List<TerminalGroupDiscount>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_TerminalGroups_GetByPropertyId]");
            db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, PropertyID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new TerminalGroupDiscount();
                        data.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("GroupID"));
                        data.GroupName = reader.GetString(reader.GetOrdinal("GroupName"));
                        TerminalGroups.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupsByPropertyID", "TerminalDiscountDAL", ex.Message);
            }
            return TerminalGroups;
        }


        public static List<TerminalGroup> GetTerminalGroupsByPropertyIDs(string PropertyIDs)
        {
            List<TerminalGroup> TerminalGroups = new List<TerminalGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_TerminalGroups_GetByMultiplePropId]");
            db.AddInParameter(dbCommand, "@PropertyId", DbType.String, PropertyIDs);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new TerminalGroup();
                        data.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("GroupID"));
                        data.GroupName = reader.GetString(reader.GetOrdinal("GroupName"));
                        TerminalGroups.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupsByPropertyIDs", "TerminalDiscountDAL", ex.Message);
            }
            return TerminalGroups;
        }


        /// <summary>
        /// Gets all the Discounts based on given TerminalGroupID and PropertyID
        /// </summary>
        /// <param name="TerminalGroupID">Key to fetch the respective Discounts</param>
        /// <param name="PropertyID">Key to fetch the respective Discounts</param>
        /// <returns>List of Discounts</returns>
        public static List<DiscountGroup> GetActiveDiscountGroupListData(long TerminalGroupID, long PropertyID)
        {
            List<DiscountGroup> lstDiscountGroup = new List<DiscountGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.[USP_UC_X_Discounts_GetByTerminalGroupID]");
            db.AddInParameter(dbCommand, "@TerminalGroupId", DbType.Int64, TerminalGroupID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
            try
            {
                DiscountGroup discountGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        discountGroup = new DiscountGroup();
                        discountGroup.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("TerminalGroupId"));
                        discountGroup.DiscountId = reader.GetInt64(reader.GetOrdinal("DiscountId"));
                        discountGroup.DiscountName = reader.GetString(reader.GetOrdinal("DiscountName"));
                        lstDiscountGroup.Add(discountGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveDiscountGroupListData", "TerminalDiscountDAL", ex.Message);
            }
            return lstDiscountGroup;

        }
        /// <summary>
        /// Inserts Discount-TerminalGroupMapping to DB.
        /// </summary>
        /// <param name="terminalGroupId">The terminal group identifier.</param>
        /// <param name="discountIds">The discount ids.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="successCode">The success code.</param>
        /// <param name="successMessage">The success message.</param>
        public static void InsertDiscountTerminalGroups(long terminalGroupId, string discountIds,string updatedBy, out long successCode, out string successMessage)
        {
            successCode = 0;
            successMessage = string.Empty;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountsTerminalGroup_InsUpd]");

            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, terminalGroupId);
            db.AddInParameter(dbCommand, "@DiscountIDs", DbType.String, discountIds);
            db.AddInParameter(dbCommand, UPDATED_BY, DbType.String, updatedBy);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        successCode = reader.GetInt64(reader.GetOrdinal("Code"));
                        successMessage = reader.GetString(reader.GetOrdinal("Message"));
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertDiscountTerminalGroups", "TerminalDiscountDAL", ex.Message);
            }
        }

        /// <summary>
        /// Gets all the Discounts based on TerminalGroup and PropertyID
        /// </summary>
        /// <param name="TerminalGroupID"></param>
        /// <param name="PropertyID"></param>
        /// <returns>List of Discounts</returns>
        public static List<DiscountGroup> GetDiscountTerminalGroupListData(long PropertyID)
        {
            List<DiscountGroup> lstDiscountTerminalGroup = new List<DiscountGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_DiscountTerminalGroup_GetAll]");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);

            try
            {
                DiscountGroup terminalGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        terminalGroup = new DiscountGroup();
                        terminalGroup.DiscountId = reader.GetInt64(reader.GetOrdinal("DiscountID"));
                        terminalGroup.DiscountName = reader.GetString(reader.GetOrdinal("DiscountName"));
                        terminalGroup.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        terminalGroup.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        lstDiscountTerminalGroup.Add(terminalGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDiscountTerminalGroupListData", "TerminalDiscountDAL", ex.Message);
            }
            return lstDiscountTerminalGroup;
        }
        #endregion
    }
}