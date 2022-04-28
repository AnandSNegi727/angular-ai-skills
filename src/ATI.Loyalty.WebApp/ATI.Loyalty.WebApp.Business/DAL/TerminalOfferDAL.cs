using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using Entity;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class TerminalOfferDAL
    {
        #region Member Variables
                
        public readonly Database _db;
        public readonly LogDAL _logger;

        #endregion

        #region Constructor

        public TerminalOfferDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }

        #endregion

        #region Terminals

        public static List<Terminal> GetTerminals(string propertyIDs)
        {
            var result = new List<Terminal>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Terminal_GetAll");
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIDs);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new Terminal
                        {
                            TerminalID = DataParser.GetSafeLong(reader, "TerminalID", 0),
                            HALoID = DataParser.GetSafeString(reader, "HALoID", string.Empty),
                            POSTerminalID = DataParser.GetSafeString(reader, "POSTerminalID", string.Empty),
                            PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty),

                        };
                        result.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TerminalOfferDAL", "GetTerminal", ex.Message);
            }
            return result;
        }

        public static bool IsExistsPOSTerminalId(string POSTerminalId, long PropertyID)
        {
            var result = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Terminal_IsValidTerminalPOS");
            db.AddInParameter(dbCommand, "@TerminalPOSID", DbType.String, POSTerminalId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);

            try
            {
                result = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TerminalOfferDAL", "IsExistsPOSTerminalId", ex.Message);
            }
            return result;
        }

        public static long InsertTerminal(Terminal terminal)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Terminal_Insert");

            db.AddInParameter(dbCommand, "@HALoID", DbType.String, terminal.HALoID);
            db.AddInParameter(dbCommand, "@POSTerminalID", DbType.String, terminal.POSTerminalID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, terminal.PropertyID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, terminal.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, terminal.CreatedBy);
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
                ErrorLoggerDAL.ErrorLog("InsertTerminal", "TerminalOfferDAL", ex.Message);
            }
            return saved;
        }

        public static long UpdateTerminal(Terminal terminal)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Terminal_Update");
            db.AddInParameter(dbCommand, "@TerminalID", DbType.String, terminal.TerminalID);
            db.AddInParameter(dbCommand, "@HALoID", DbType.String, terminal.HALoID);
            db.AddInParameter(dbCommand, "@POSTerminalID", DbType.String, terminal.POSTerminalID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, terminal.PropertyID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, terminal.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, terminal.UpdatedBy);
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
                ErrorLoggerDAL.ErrorLog("UpdateTerminal", "TerminalOfferDAL", ex.Message);
            }
            return saved;
        }

        public static DataSet GetTerminalbyID(long terminalID)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Terminal_GetByID");
                db.AddInParameter(dbCommand, "@TerminalID", DbType.Int64, terminalID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTerminalbyID", "TerminalOfferDAL", ex.Message);
            }

            return ds;
        }

        public static long DeleteTerminal(Terminal terminal)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Terminal_Delete");

            db.AddInParameter(dbCommand, "@HALoID", DbType.String, terminal.HALoID);
            db.AddInParameter(dbCommand, "@POSTerminalID", DbType.String, terminal.POSTerminalID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null && !string.IsNullOrEmpty(obj.ToString()))
                {
                    saved = 1;
                }
                else
                {
                    saved = 0;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TerminalOfferDAL", "DeleteTerminal", ex.Message);
            }
            return saved;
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
                ErrorLoggerDAL.ErrorLog("GetPropertyList", "TerminalOfferDAL", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupListData", "TerminalOfferDAL", ex.Message);
            }
            return lstTerminalGroup;
        }


        /// <summary>
        /// Get Terminal details By Group ID.
        /// </summary>
        /// <param name="terminalGroupID"></param>
        /// <returns></returns>
        public static List<Terminal> GetTerminalGroupsByID(long? terminalGroupID, long? propertyID)
        {
            List<Terminal> lstTerminal = new List<Terminal>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_TerminalGroups_GetByID");
            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, terminalGroupID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
            try
            {
                Terminal terminal = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        terminal = new Terminal();
                        terminal.TerminalGroupID = DataParser.GetSafeLong(reader, "TerminalGroupID", 0);
                        terminal.TerminalID = reader.GetInt64(reader.GetOrdinal("TerminalID"));
                        terminal.HALoID = reader.GetString(reader.GetOrdinal("HALoID"));
                        lstTerminal.Add(terminal);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupsByID", "TerminalOfferDAL", ex.Message);
            }
            return lstTerminal;
        }

        /// <summary>
        /// To Insert Terminal Groups.
        /// </summary>
        /// <param name="terminalGroup">object of Terminal Group.</param>
        /// <returns>long value</returns>
        public static long InsertTerminalGroups(TerminalGroup terminalGroup)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_TerminalGroup_Insert");

            db.AddInParameter(dbCommand, "@GroupName", DbType.String, terminalGroup.GroupName);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, terminalGroup.PropertyID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, terminalGroup.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, terminalGroup.CreatedBy);
            db.AddInParameter(dbCommand, "@TerminalIDs", DbType.String, terminalGroup.TerminalIDs);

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
                ErrorLoggerDAL.ErrorLog("InsertTerminalGroups", "TerminalOfferDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// To Update Terminal Groups.
        /// </summary>
        /// <param name="terminalGroup">Object of Terminal Group</param>
        /// <returns>long value</returns>
        public static long UpdateTerminalGroups(TerminalGroup terminalGroup)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_TerminalGroup_Update");

            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, terminalGroup.TerminalGroupID);
            db.AddInParameter(dbCommand, "@GroupName", DbType.String, terminalGroup.GroupName);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, terminalGroup.PropertyID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, terminalGroup.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, terminalGroup.UpdatedBy);
            db.AddInParameter(dbCommand, "@TerminalIDs", DbType.String, terminalGroup.TerminalIDs);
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
                ErrorLoggerDAL.ErrorLog("UpdateTerminalGroups", "TerminalOfferDAL", ex.Message);
            }
            return saved;
        }

        #endregion

        #region Offer Mapping

        /// <summary>
        /// To Get All Offer List.
        /// </summary>
        /// <returns></returns>
        public static List<LookupInfo> GetActiveOffers()
        {
            List<LookupInfo> offers = new List<LookupInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferMaster_GetActive");
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal("offerid"));
                        data.Name = reader.GetString(reader.GetOrdinal("offername"));
                        offers.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TerminalOfferDAL", "GetMasterOffers", ex.Message);
            }
            return offers;
        }

        /// <summary>
        /// To Get All Offer List.
        /// </summary>
        /// <returns></returns>
        public static List<LookupInfo> GetActiveOffersByPropertyId(long propertyId)
        {
            List<LookupInfo> offers = new List<LookupInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_OfferMaster_GetActiveByPropertyId");
            db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal("OfferMasterId"));
                        data.Name = reader.GetString(reader.GetOrdinal("OfferName"));
                        offers.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TerminalOfferDAL", "GetMasterOffers", ex.Message);
            }
            return offers;
        }

        /// <summary>
        /// Get Terminal details By Group ID.
        /// </summary>
        /// <param name="terminalGroupID"></param>
        /// <returns></returns>
        public static List<TerminalGroup> GetTerminalOfferGroupsByID(long terminalOfferMasterId, long propertyId, bool? isPropertyGroup = null)
        {
            List<TerminalGroup> lstTerminalGroup = new List<TerminalGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_TerminalOfrGroups_GetByID");
            db.AddInParameter(dbCommand, "@TerminalOfferMasterId", DbType.Int64, terminalOfferMasterId);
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
                        terminalGroup.OfferID = reader.GetInt64(reader.GetOrdinal("OfferMasterId"));
                        terminalGroup.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("TerminalGroupID"));
                        terminalGroup.GroupName = reader.GetString(reader.GetOrdinal("GroupName"));
                        lstTerminalGroup.Add(terminalGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupsByID", "TerminalOfferDAL", ex.Message);
            }
            return lstTerminalGroup;
        }

        /// <summary>
        /// To Insert Terminal Groups.
        /// </summary>
        /// <param name="terminalOfrGroup">object of Terminal Group.</param>
        /// <returns>long value</returns>
        public static long InsertOfferTerminalGroups(OfferTerminalGroupXRef terminalOfrGroup)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_TerminalOfrGroup_InsUpd");

            db.AddInParameter(dbCommand, "@OfferMasterId", DbType.Int64, terminalOfrGroup.OfferMasterId);
            db.AddInParameter(dbCommand, "@TerminalGroupIDs", DbType.String, (terminalOfrGroup.terminalGroup.TerminalIDs == string.Empty || terminalOfrGroup.terminalGroup.TerminalIDs == "") ? null : terminalOfrGroup.terminalGroup.TerminalIDs);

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
                ErrorLoggerDAL.ErrorLog("InsertTerminalGroups", "TerminalOfferDAL", ex.Message);
            }
            return saved;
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
                ErrorLoggerDAL.ErrorLog("GetTerminalGroupsByPropertyID", "TerminalOfferDAL", ex.Message);
            }
            return TerminalGroups;
        }

        public static List<OfferGroup> GetActiveOfferGroupListData(long TerminalGroupID, long PropertyID)
        {
            List<OfferGroup> lstOfferGroup = new List<OfferGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Offers_GetByID");
            db.AddInParameter(dbCommand, "@TerminalGroupId", DbType.Int64, TerminalGroupID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
            try
            {
                OfferGroup offerGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        offerGroup = new OfferGroup();
                        offerGroup.TerminalGroupID = reader.GetInt64(reader.GetOrdinal("TerminalGroupId"));
                        offerGroup.OfferMasterId = reader.GetInt64(reader.GetOrdinal("OfferMasterId"));
                        offerGroup.OfferName = reader.GetString(reader.GetOrdinal("OfferName"));
                        lstOfferGroup.Add(offerGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetActiveOfferGroupListData", "TerminalOfferDAL", ex.Message);
            }
            return lstOfferGroup;

        }

        public static long InsertTerminalOfferGroups(OfferGroupXRef offerGroup)
        {
            long saved = 1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferGroup_InsUpd");

            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, offerGroup.TerminalGroupID);
            db.AddInParameter(dbCommand, "@OfferGroupIDs", DbType.String, (offerGroup.offerGroup.OfferIDs == string.Empty || offerGroup.offerGroup.OfferIDs == "") ? null : offerGroup.offerGroup.OfferIDs);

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
                ErrorLoggerDAL.ErrorLog("InsertOfferTerminalGroups", "TerminalOfferDAL", ex.Message);
            }
            return saved;
        }

        public static List<OfferGroup> GetOfferGroupListData(long? TerminalGroupID, string PropertyID)
        {
            List<OfferGroup> lstofferGroup = new List<OfferGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_OfferGroup_GetAll");
            db.AddInParameter(dbCommand, "@TerminalGroupID", DbType.Int64, TerminalGroupID);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.String, PropertyID);

            try
            {
                OfferGroup terminalGroup = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        terminalGroup = new OfferGroup();
                        terminalGroup.OfferMasterId = reader.GetInt64(reader.GetOrdinal("OfferMasterId"));
                        terminalGroup.OfferName = reader.GetString(reader.GetOrdinal("OfferName"));
                        terminalGroup.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        terminalGroup.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        lstofferGroup.Add(terminalGroup);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferGroupListData", "TerminalOfferDAL", ex.Message);
            }
            return lstofferGroup;
        }
        #endregion
    }
}
