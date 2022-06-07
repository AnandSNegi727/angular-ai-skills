using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Rewards.DAL;

namespace BUSINESS.DAL
{
    public class TerminalCompDAL
    {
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
                ErrorLoggerDAL.ErrorLog("GetPropertyList", "TerminalCompDAL", ex.Message);
            }
            return propertyList;
        }

        /// <summary>
        /// To Get Terminal Group List
        /// </summary>
        /// <param name="TerminalGroupID"></param>
        /// <returns></returns>
        public static List<TerminalGroup> GetTerminalGroupListData(long? TerminalGroupID, string PropertyID, bool? isPropertyGroup = null)
        {
            List<TerminalGroup> lstTerminalGroup = new List<TerminalGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_TerminalGroup_GetAll");
            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, TerminalGroupID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.String, PropertyID);
            db.AddInParameter(dbCommand, "@IsPropertyGroup", DbType.Boolean, isPropertyGroup);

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
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupListData", "TerminalCompDAL", ex.Message);
            }
            return lstTerminalGroup;
        }

        public static List<TerminalGroup> GetTerminalGroupsByPropertyID(long PropertyID)
        {
            List<TerminalGroup> TerminalGroups = new List<TerminalGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_TerminalOfrGroups_GetByPropertyId");
            db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, PropertyID);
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
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupsByPropertyID", "TerminalCompDAL", ex.Message);
            }
            return TerminalGroups;
        }

        #endregion
        public static List<CompGroup> GetActiveCompGroupListData(long TerminalGroupID, long PropertyID)
        {
            List<CompGroup> lstOfferGroup = new List<CompGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CompItems_GetByID");
            db.AddInParameter(dbCommand, "@TerminalGroupId", DbType.Int64, TerminalGroupID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
            try
            {
                CompGroup offerGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        offerGroup = new CompGroup();
                        offerGroup.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("TerminalGroupID"));
                        offerGroup.CompMasterId = reader.GetInt64(reader.GetOrdinal("CompId"));
                        offerGroup.CompName = reader.GetString(reader.GetOrdinal("CompName"));
                        lstOfferGroup.Add(offerGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveCompGroupListData", "TerminalCompDAL", ex.Message);
            }
            return lstOfferGroup;

        }
        public static List<CompGroup> GetCompGroupListData(long? TerminalGroupID, string PropertyID)
        {
            List<CompGroup> lstcompGroup = new List<CompGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CompItemGroup_GetAll");
            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, TerminalGroupID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.String, PropertyID);

            try
            {
                CompGroup terminalGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        terminalGroup = new CompGroup();
                        terminalGroup.CompMasterId = reader.GetInt64(reader.GetOrdinal("CompId"));
                        terminalGroup.CompName = reader.GetString(reader.GetOrdinal("CompName"));
                        terminalGroup.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        terminalGroup.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        lstcompGroup.Add(terminalGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompGroupListData", "TerminalCompDAL", ex.Message);
            }
            return lstcompGroup;
        }
        /// <summary>
        /// To Get All Offer List.
        /// </summary>
        /// <returns></returns>
        public static List<LookupInfo> GetActiveCompsByPropertyId(long propertyId)
        {
            List<LookupInfo> comps = new List<LookupInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_CompItem_GetActiveByPropertyId");
            db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal("CompItemId"));
                        data.Name = reader.GetString(reader.GetOrdinal("CompName"));
                        comps.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TerminalCompDAL", "GetActiveCompsByPropertyId", ex.Message);
            }
            return comps;
        }

        /// <summary>
        /// Get Terminal details By Group ID.
        /// </summary>
        /// <param name="terminalGroupID"></param>
        /// <returns></returns>
        public static List<TerminalGroup> GetTerminalCompGroupsByID(long terminalCompMasterId, long propertyId, bool? isPropertyGroup = null)
        {
            List<TerminalGroup> lstTerminalGroup = new List<TerminalGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_TerminalCompGroups_GetByID");
            db.AddInParameter(dbCommand, "@TerminalCompItemId", DbType.Int64, terminalCompMasterId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@IsPropertyGroup", DbType.Boolean, isPropertyGroup);
            try
            {
                TerminalGroup terminalGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        terminalGroup = new TerminalGroup();
                        terminalGroup.CompID = reader.GetInt64(reader.GetOrdinal("CompitemID"));
                        terminalGroup.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("TerminalGroupID"));
                        terminalGroup.GroupName = reader.GetString(reader.GetOrdinal("GroupName"));
                        lstTerminalGroup.Add(terminalGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTerminalCompGroupsByID", "TerminalCompDAL", ex.Message);
            }
            return lstTerminalGroup;
        }
        public static long InsertTerminalCompGroups(CompGroupXRef compGroup)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CompGroup_InsUpd");

            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, compGroup.TerminalGroupID);
            db.AddInParameter(dbCommand, "@CompGroupIDs", DbType.String, (compGroup.compGroup.CompIDs == string.Empty || compGroup.compGroup.CompIDs == "") ? null : compGroup.compGroup.CompIDs);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTerminalCompGroups", "TerminalCompDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// To Insert Terminal Groups.
        /// </summary>
        /// <param name="terminalOfrGroup">object of Terminal Group.</param>
        /// <returns>long value</returns>
        public static long InsertCompTerminalGroups(CompTerminalGroupXRef terminalCompGroup)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_TerminalCompGroup_InsUpd");

            db.AddInParameter(dbCommand, "@CompItemId", DbType.Int64, terminalCompGroup.CompMasterId);
            db.AddInParameter(dbCommand, "@TerminalGroupIDs", DbType.String, (terminalCompGroup.terminalGroup.TerminalIDs == string.Empty || terminalCompGroup.terminalGroup.TerminalIDs == "") ? null : terminalCompGroup.terminalGroup.TerminalIDs);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCompTerminalGroups", "TerminalCompDAL", ex.Message);
            }
            return saved;
        }

    }
}