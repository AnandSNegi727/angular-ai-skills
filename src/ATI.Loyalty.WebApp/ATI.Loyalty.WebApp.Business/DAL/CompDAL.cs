using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.Config;
using System.Configuration;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Common.Shared.Entity;
using System.Web.Configuration;
using ATI.Loyalty.Common.Shared;
using System.Data.SqlClient;

namespace ATI.Loyalty.WebApp.Business
{
    public class CompDAL
    {
        #region GetCompDetails

        public static DataSet GetCompIssueDetails(long CompDetailid)
        {
            DataSet dsComp = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.HALOCoreCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_getCompIssuedetailForPrint");

            if (CompDetailid != 0)
            {
                db.AddInParameter(dbCommand, "@CompDetailid", DbType.Int64, CompDetailid);
            }


            try
            {
                dsComp = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompIssueDetails", "CompDAL", ex.Message);
            }
            return dsComp;

        }

        #endregion

        #region GetCompoItemDetails
        public static List<CompItemInfo> GetCompItem(long PropertyID)
        {
            List<CompItemInfo> lstObjCompItem = new List<CompItemInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompItem_GetAll");
            if (PropertyID != 0)
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.String, PropertyID);
            }


            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjCompItem = ReadCompoItemInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItem", "CompDAL", ex.Message);
            }

            return lstObjCompItem;
        }
        //to read Compo Item
        private static List<CompItemInfo> ReadCompoItemInfo(IDataReader dataReader)
        {
            List<CompItemInfo> lstCompoInfo = new List<CompItemInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        CompItemInfo objCompoInfo = new CompItemInfo();
                        objCompoInfo.CompItemID = DataParser.GetSafeLong(dataReader, "CompItemID", 0);
                        objCompoInfo.OutletID = DataParser.GetSafeLong(dataReader, "OutletID", 0);
                        objCompoInfo.CMSCompID = DataParser.GetSafeString(dataReader, "CMSCompID", string.Empty);

                        lstCompoInfo.Add(objCompoInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadCompoItemInfo", "CompDAL", ex.Message);
            }
            return lstCompoInfo;
        }


        #endregion

        #region GetCompDetailsByPlayerId

        /// <summary>
        /// Reads the compo details.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private static List<CompdetailsInfo> ReadCompoDetails(IDataReader dataReader)
        {
            List<CompdetailsInfo> lstCompoDetInfo = new List<CompdetailsInfo>();
            try
            {
                if (dataReader != null)
                {
                    String connString = ConfigurationManager.ConnectionStrings[ATI.Loyalty.Common.Shared.GlobalConstants.HALOCoreCnnString].ConnectionString;
                    while (dataReader.Read())
                    {
                        CompdetailsInfo objCompodetInfo = new CompdetailsInfo();
                        objCompodetInfo.BucketTypeId = DataParser.GetSafeLong(dataReader, "BucketTypeId", 0);
                        objCompodetInfo.CompdetailID = DataParser.GetSafeLong(dataReader, "CompDetailID", 0);
                        objCompodetInfo.TransactionDate = DataParser.GetSafeDateTime(dataReader, "TransactionDate", DateTime.MinValue);
                        objCompodetInfo.TransDate = DataParser.GetSafeDateTime(dataReader, "TransDate", DateTime.MinValue);
                        if (objCompodetInfo.TransDate == DateTime.MinValue)
                        {
                            objCompodetInfo.TransDate = DataParser.GetSafeDateTime(dataReader, "GamingDate", DateTime.MinValue);
                        }

                        objCompodetInfo.PropertyDesc = DataParser.GetSafeString(dataReader, "PropertyDesc", string.Empty);
                        objCompodetInfo.OutletDesc = DataParser.GetSafeString(dataReader, "OutletDesc", string.Empty);
                        objCompodetInfo.CompDesc = DataParser.GetSafeString(dataReader, "CompDesc", string.Empty);
                        objCompodetInfo.CompStatus = DataParser.GetSafeString(dataReader, "CompStatus", string.Empty);
                        objCompodetInfo.Type = DataParser.GetSafeString(dataReader, "Type", string.Empty);
                        int voidable = DataParser.GetSafeInt(dataReader, "Voidable", 0);
                        objCompodetInfo.Voidable = voidable != 0;
                        objCompodetInfo.CompAmount = DataParser.GetSafeDecimal(dataReader, "CompAmount", 0);
                        objCompodetInfo.CompAmount = NumberFormatterUtil.Format(objCompodetInfo.CompAmount, objCompodetInfo.BucketTypeId, connString);
                        objCompodetInfo.CompCost = DataParser.GetSafeDecimal(dataReader, "CompCost", 0);
                        objCompodetInfo.CompCost = NumberFormatterUtil.Format(objCompodetInfo.CompCost, objCompodetInfo.BucketTypeId, connString);
                        objCompodetInfo.CompReasonCode = DataParser.GetSafeString(dataReader, "CompReasonCode", string.Empty);
                        objCompodetInfo.CostToPlayer = objCompodetInfo.CompReasonCode.Contains("TourID:") ? 0 : objCompodetInfo.CompAmount;
                        lstCompoDetInfo.Add(objCompodetInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadCompoDetails", "CompDAL", ex.Message);
            }
            return lstCompoDetInfo;
        }
        #endregion

        #region GetDiscretionary Comp
        public static decimal GetDiscretionaryComp_GroupByProperty(long _lnplayerID)
        {
            DataSet dsComp = new DataSet();
            decimal dec_DiscretionaryComp = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.HALOCoreCnnString);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_DiscComp_GroupByProperty");

            if (_lnplayerID != 0)
                db.AddInParameter(dbCommand, "@PlayerId1", DbType.Int64, _lnplayerID);

            try
            {
                dsComp = db.ExecuteDataSet(dbCommand);
                if (dsComp.Tables.Count > 0)
                {
                    if (dsComp.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in dsComp.Tables[0].Rows)
                        {
                            if (dr["BucketBalance"] != DBNull.Value)
                            {
                                dec_DiscretionaryComp += Convert.ToDecimal(dr["BucketBalance"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDiscretionaryComp", "CompDAL", ex.Message);
            }
            return dec_DiscretionaryComp;

        }

        #endregion

        #region Outlet Type
        public static List<Entity.TypeInfo> GetOutletType(long ID = 0)
        {
            List<Entity.TypeInfo> lstOutletType = new List<Entity.TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_OutletType_GetAll");
            if (ID != 0) db.AddInParameter(dbCommand, "@OutletTypeID", DbType.Int64, ID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstOutletType = ReadOutletType(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletType", "CompDAL", ex.Message);
            }

            return lstOutletType;
        }
        //to read Compo Item
        private static List<Entity.TypeInfo> ReadOutletType(IDataReader dataReader)
        {
            List<Entity.TypeInfo> lstOutletType = new List<Entity.TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        Entity.TypeInfo objTypeInfo = new Entity.TypeInfo();
                        objTypeInfo.TypeID = DataParser.GetSafeLong(dataReader, "OutletTypeId", 0);
                        objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "OutletType", string.Empty);
                        objTypeInfo.TypeDesc = DataParser.GetSafeString(dataReader, "OutletTypeDesc", string.Empty);
                        objTypeInfo.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        objTypeInfo.External = DataParser.GetSafeBool(dataReader, "External", false);
                        objTypeInfo.Freeplay = DataParser.GetSafeBool(dataReader, "Freeplay", false);
                        lstOutletType.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadOutletType", "CompDAL", ex.Message);
            }
            return lstOutletType;
        }
        public static int InsertOutletType(string OutletType, string outletTypeDesc, string UserName, bool Active, bool External, bool Freeplay)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_X_OutletType_Ins");
            try
            {
                db.AddInParameter(dbCommand, "@OutletType", DbType.String, OutletType);
                db.AddInParameter(dbCommand, "@outletTypeDesc", DbType.String, outletTypeDesc);
                db.AddInParameter(dbCommand, "@UserName", DbType.String, UserName);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                db.AddInParameter(dbCommand, "@External", DbType.Boolean, External);
                db.AddInParameter(dbCommand, "@Freeplay", DbType.Boolean, Freeplay);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOutletType", "CompDAL", ex.Message);
                return 0;
            }
        }
        public static long UpdateOutletType(long ID, string OutletType, string outletTypeDesc, string UserName, bool Active, bool External, bool Freeplay)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_X_OutletType_Update");
            try
            {
                db.AddInParameter(dbCommand, "@OutletTypeId", DbType.Int64, ID);
                db.AddInParameter(dbCommand, "@OutletType", DbType.String, OutletType);
                db.AddInParameter(dbCommand, "@outletTypeDesc", DbType.String, outletTypeDesc);
                db.AddInParameter(dbCommand, "@UserName", DbType.String, UserName);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                db.AddInParameter(dbCommand, "@External", DbType.Boolean, External);
                db.AddInParameter(dbCommand, "@Freeplay", DbType.Boolean, Freeplay);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        dataReader.Read();
                        return DataParser.GetSafeLong(dataReader, "RESULT", 0);
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOutletType", "CompDAL", ex.Message);
                return 0;
            }
        }


        #endregion

        #region Outlet
        public static List<Entity.UC_X_Outlet> GetOutlet(long ID = 0)
        {
            List<Entity.UC_X_Outlet> lstOutlet = new List<Entity.UC_X_Outlet>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Outlet_Get");
            if (ID != 0) db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, ID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstOutlet = ReadOutlet(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutlet", "CompDAL", ex.Message);
            }

            return lstOutlet;
        }
        //to read Compo Item
        private static List<Entity.UC_X_Outlet> ReadOutlet(IDataReader dataReader)
        {
            List<Entity.UC_X_Outlet> list = new List<Entity.UC_X_Outlet>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        Entity.UC_X_Outlet obj = new Entity.UC_X_Outlet();
                        obj.OutletID = DataParser.GetSafeLong(dataReader, "OutletID", 0);
                        obj.OutletName = DataParser.GetSafeString(dataReader, "OutletName", string.Empty);
                        obj.OutletDesc = DataParser.GetSafeString(dataReader, "OutletDesc", string.Empty);
                        obj.OutletTypeId = DataParser.GetSafeLong(dataReader, "OutletTypeId", 0);
                        obj.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        obj.FormId = DataParser.GetSafeLong(dataReader, "FormId", 0);
                        obj.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        obj.AutoSettle = DataParser.GetSafeBool(dataReader, "AutoSettle", false);
                        obj.POSID = DataParser.GetSafeString(dataReader, "POSID", string.Empty);
                        list.Add(obj);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadOutlet", "CompDAL", ex.Message);
            }
            return list;
        }
        public static long InsertOutlet(long PropertyID, string OutletName, string OutletDesc, bool? Active, string UpdatedBy, long? FormId, long? OutletTypeId, bool? AutoSettle, string POSID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_X_Outlet_Insert");
            try
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@OutletName", DbType.AnsiString, OutletName);
                db.AddInParameter(dbCommand, "@OutletDesc", DbType.AnsiString, OutletDesc);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, UpdatedBy);
                db.AddInParameter(dbCommand, "@FormId", DbType.Int64, FormId);
                db.AddInParameter(dbCommand, "@OutletTypeId", DbType.Int64, OutletTypeId);
                db.AddInParameter(dbCommand, "@AutoSettle", DbType.Boolean, AutoSettle);
                db.AddInParameter(dbCommand, "@POSID", DbType.AnsiString, POSID);
                long iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOutlet", "CompDAL", ex.Message);
                return 0;
            }
        }
        public static long UpdateOutlet(long ID, long PropertyID, string OutletName, string OutletDesc, bool? Active, string UpdatedBy, long? FormId, long? OutletTypeId, bool? AutoSettle, string POSID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_X_Outlet_Update");
            try
            {
                db.AddInParameter(dbCommand, "@OutletId", DbType.Int64, ID);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@OutletName", DbType.AnsiString, OutletName);
                db.AddInParameter(dbCommand, "@OutletDesc", DbType.AnsiString, OutletDesc);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, UpdatedBy);
                db.AddInParameter(dbCommand, "@FormId", DbType.Int64, FormId);
                db.AddInParameter(dbCommand, "@OutletTypeId", DbType.Int64, OutletTypeId);
                db.AddInParameter(dbCommand, "@AutoSettle", DbType.Boolean, AutoSettle);
                db.AddInParameter(dbCommand, "@POSID", DbType.AnsiString, POSID);

                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        dataReader.Read();
                        return DataParser.GetSafeLong(dataReader, "RESULT", 0);
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOutlet", "CompDAL", ex.Message);
                return 0;
            }
        }

        #endregion

        #region CompItem
        public static List<Entity.UC_X_CompItem> GetCompItems(long ID = 0)
        {
            List<Entity.UC_X_CompItem> lstCompItem = new List<Entity.UC_X_CompItem>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompItem_GetAll");
            if (ID != 0) db.AddInParameter(dbCommand, "@CompItemID", DbType.Int64, ID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstCompItem = ReadCompItem(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItem", "CompDAL", ex.Message);
            }

            return lstCompItem;
        }
        //to read Compo Item
        private static List<Entity.UC_X_CompItem> ReadCompItem(IDataReader dataReader)
        {
            List<Entity.UC_X_CompItem> list = new List<Entity.UC_X_CompItem>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        Entity.UC_X_CompItem obj = new Entity.UC_X_CompItem();
                        obj.CompItemID = DataParser.GetSafeLong(dataReader, "CompItemID", 0);
                        obj.CompName = DataParser.GetSafeString(dataReader, "CompName", string.Empty);
                        obj.CompDesc = DataParser.GetSafeString(dataReader, "CompDesc", string.Empty);
                        obj.OutletID = DataParser.GetSafeLong(dataReader, "OutletID", 0);
                        obj.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        obj.FormId = DataParser.GetSafeLong(dataReader, "FormId", 0);
                        obj.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        obj.CompValue = DataParser.GetSafeDecimal(dataReader, "CompValue", 0);
                        obj.CompCost = DataParser.GetSafeDecimal(dataReader, "CompCost", 0);
                        obj.CMSCompID = DataParser.GetSafeString(dataReader, "CMSCompID", string.Empty);
                        list.Add(obj);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadCompItem", "CompDAL", ex.Message);
            }
            return list;
        }
        public static int InsertCompItem(long OutletID, string UpdatedBy, decimal CompValue, decimal internalCompValue, string CompName, string CompDesc, bool Active)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_X_CompItem_Insert");
            try
            {
                if (OutletID != 0) db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, OutletID);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, UpdatedBy);
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@CompValue", DbType.Decimal, CompValue);
                db.AddInParameter(dbCommand, "@CompCost", DbType.Decimal, internalCompValue);
                db.AddInParameter(dbCommand, "@CompName", DbType.AnsiString, CompName);
                db.AddInParameter(dbCommand, "@CompDesc", DbType.AnsiString, CompDesc);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCompItem", "CompDAL", ex.Message);
                return 0;
            }
        }
        public static int UpdateCompItem(long ID, long OutletID, string UpdatedBy, decimal CompValue, decimal internalCompValue, string CompName, string CompDesc, bool Active)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_X_CompItem_Update");
            try
            {
                db.AddInParameter(dbCommand, "@CompItemID", DbType.Int64, ID);
                if (OutletID != 0) db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, OutletID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, UpdatedBy);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(dbCommand, "@CompValue", DbType.Decimal, CompValue);
                db.AddInParameter(dbCommand, "@CompCost", DbType.Decimal, internalCompValue);
                db.AddInParameter(dbCommand, "@CompName", DbType.AnsiString, CompName);
                db.AddInParameter(dbCommand, "@CompDesc", DbType.AnsiString, CompDesc);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateCompItem", "CompDAL", ex.Message);
                return 0;
            }
        }
        #endregion

        #region Get Comp Items
        public static List<CompItemInfo> GetCompItemsByOutletType(long OutletTypeId, string ADGroupList)
        {
            List<CompItemInfo> lstCompItems = new List<CompItemInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("Usp_LoadCompItemsByCompType");
            try
            {
                db.AddInParameter(dbCommand, "@CompTypeId", DbType.Int64, OutletTypeId);
                db.AddInParameter(dbCommand, "@ADGroupList", DbType.String, ADGroupList);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstCompItems = ReadCompItems(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItemsByOutletType", "CompDAL", ex.Message);
            }
            lstCompItems = lstCompItems.OrderBy(x => x.CompItem).ToList();
            return lstCompItems;
        }
        //to read Compo Item
        private static List<CompItemInfo> ReadCompItems(IDataReader dataReader)
        {
            List<CompItemInfo> lstCompItems = new List<CompItemInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        CompItemInfo objTypeInfo = new CompItemInfo();
                        objTypeInfo.OutletID = DataParser.GetSafeLong(dataReader, "OutletId", 0);
                        objTypeInfo.CompItemID = DataParser.GetSafeLong(dataReader, "CompItemID", 0);
                        objTypeInfo.FormID = DataParser.GetSafeLong(dataReader, "FormId", 0);
                        objTypeInfo.FormName = DataParser.GetSafeString(dataReader, "FormName", string.Empty);
                        objTypeInfo.CompItem = DataParser.GetSafeString(dataReader, "CompName", string.Empty);
                        objTypeInfo.CompValue = DataParser.GetSafeDecimal(dataReader, "CompValue", 0);
                        objTypeInfo.CompDollarLImit = DataParser.GetSafeDecimal(dataReader, "CompDollarLImit", 0);
                        objTypeInfo.AutoSettle = DataParser.GetSafeBool(dataReader, "AutoSettle", false);
                        lstCompItems.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadCompItems", "CompDAL", ex.Message);
            }
            return lstCompItems;
        }


        #endregion

        #region CompInsert
       
        public static bool InsertCompDetailsAUDIT(long lnPlayerId, DateTime dtGamingDate, DateTime dtActualDateTime, string strPlayerCompID,
           string strAccountID, decimal decPlayerCompBalance, string strCompItemId, string strCompName, string strCompDesc, decimal decCompQuantity,
           decimal decCompGross, decimal decCompAmount, string strCompAutoRedeem, string strCompStatus)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_AUD_IssueCompDetailAudit_Insert");
            try
            {

                if (lnPlayerId != 0)
                    db.AddInParameter(dbCommand, "@PlayerID", DbType.String, lnPlayerId);
                db.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, dtGamingDate);
                db.AddInParameter(dbCommand, "@ActualDateTime", DbType.DateTime, dtActualDateTime);
                db.AddInParameter(dbCommand, "@PlayerCompID", DbType.String, strPlayerCompID);
                db.AddInParameter(dbCommand, "@AccountID", DbType.String, strAccountID);
                db.AddInParameter(dbCommand, "@PlayerCompBalance", DbType.Decimal, decPlayerCompBalance);
                db.AddInParameter(dbCommand, "@CompItemId", DbType.String, strCompItemId);
                db.AddInParameter(dbCommand, "@CompName", DbType.String, strCompName);
                db.AddInParameter(dbCommand, "@CompDesc", DbType.String, strCompDesc);
                db.AddInParameter(dbCommand, "@CompQuantity", DbType.Decimal, decCompQuantity);
                db.AddInParameter(dbCommand, "@CompGross", DbType.Decimal, decCompGross);
                db.AddInParameter(dbCommand, "@CompAmount", DbType.Decimal, decCompAmount);
                db.AddInParameter(dbCommand, "@CompAutoRedeem", DbType.String, strCompAutoRedeem);
                db.AddInParameter(dbCommand, "@CompStatus", DbType.String, strCompStatus);
                long iret = 0;
                iret = (long)db.ExecuteScalar(dbCommand);
                if (iret >= 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTierExpirationRules", "TierExpirationTestDAL", ex.Message);
                return false;
            }
        }
        #endregion

        #region Insert CompIssuancelog
        public static int InsertCompIssuanceLog(long lnPlayerID, long lnPropertyID,
         long lnCompdetailID, string strIssuedBy, string strIssuedIP, string strSupervisor, string strSupervisorComments)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("UC_L_CompIssuanceLog_ins");
            try
            {

                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, lnPlayerID);
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, lnPropertyID);
                db.AddInParameter(dbCommand, "@CompDetailId", DbType.Int64, lnCompdetailID);
                db.AddInParameter(dbCommand, "@IssuedBy", DbType.String, strIssuedBy);
                db.AddInParameter(dbCommand, "@IssuedIP", DbType.String, strIssuedIP);
                db.AddInParameter(dbCommand, "@Supervisor", DbType.String, strSupervisor);
                db.AddInParameter(dbCommand, "@SupervisorComments", DbType.String, strSupervisorComments);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCompIssuanceLog", "CompDAL", ex.Message);
                return 0;
            }
        }
        #endregion

        public static DataSet GetCompDetailsById(long lnCompDetailId)
        {
            DataSet dsResult = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_getCompDetail_ById");
            try
            {

                if (lnCompDetailId != 0)
                    db.AddInParameter(dbCommand, "@CompDetailId", DbType.Int64, lnCompDetailId);
                dsResult = db.ExecuteDataSet(dbCommand);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompDetailsById", "CompDAL", ex.Message);
                return dsResult;
            }
            return dsResult;
        }

        public static long usp_UC_PL_CompDetail_Update(long lnCompDetailID, string lnCompStatus, string user, DateTime updatedDate)
        {
            long retValue = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_CompDetail_Update");

            try
            {
                if (lnCompDetailID != 0)
                {
                    db.AddInParameter(dbCommand, "@CompDetailId", DbType.Int64, lnCompDetailID);
                    db.AddInParameter(dbCommand, "@CompStatus", DbType.String, lnCompStatus);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, user);
                    db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, updatedDate);
                }

                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        retValue = DataParser.GetSafeLong(reader, "RESULT", 0);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("usp_UC_PL_CompDetail_Update", "CompDAL", ex.Message);
            }
            return retValue;
        }

        public static decimal USP_UC_PL_DiscComp_Balance(long playerId, bool getComp)
        {
            decimal retValue = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_DiscComp_Balance");

            try
            {
                if (playerId > 0)
                {
                    db.AddInParameter(dbCommand, "@Playerid", DbType.Int64, playerId);
                    db.AddInParameter(dbCommand, "@getComp", DbType.Boolean, getComp);
                }

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        retValue = DataParser.GetSafeDecimal(reader, "Balance", 0);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_DiscComp_Balance", "CompDAL", ex.Message);
            }
            return retValue;
        }


        public static List<Entity.TypeInfo> GetForms(long ID = 0)
        {
            List<Entity.TypeInfo> lstForm = new List<Entity.TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Form_Get");
            if (ID != 0) db.AddInParameter(dbCommand, "@FormId", DbType.Int64, ID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstForm = ReadForms(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletType", "CompDAL", ex.Message);
            }

            return lstForm;
        }

        //to read Compo Item
        private static List<Entity.TypeInfo> ReadForms(IDataReader dataReader)
        {
            List<Entity.TypeInfo> lstForm = new List<Entity.TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        Entity.TypeInfo typeInfo = new Entity.TypeInfo();
                        typeInfo.TypeID = DataParser.GetSafeLong(dataReader, "FormId", 0);
                        typeInfo.TypeName = DataParser.GetSafeString(dataReader, "FormName", string.Empty);
                        typeInfo.TypeDesc = DataParser.GetSafeString(dataReader, "FormDesc", string.Empty);
                        typeInfo.Active = DataParser.GetSafeBool(dataReader, "activeFlag", false);
                        lstForm.Add(typeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadForms", "CompDAL", ex.Message);
            }
            return lstForm;
        }

        public static List<Entity.TypeInfo> GetProperty()
        {
            List<Entity.TypeInfo> lstProperty = new List<Entity.TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_Get");
            db.AddInParameter(dbCommand, "@Global", DbType.Boolean, true);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstProperty = ReadProperty(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProperty", "CompDAL", ex.Message);
            }

            return lstProperty;
        }

        private static List<Entity.TypeInfo> ReadProperty(IDataReader dataReader)
        {
            List<Entity.TypeInfo> lstProperty = new List<Entity.TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        Entity.TypeInfo objTypeInfo = new Entity.TypeInfo();
                        objTypeInfo.TypeID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty);
                        objTypeInfo.TypeDesc = DataParser.GetSafeString(dataReader, "PropertyDesc", string.Empty);
                        lstProperty.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadProperty", "CompDAL", ex.Message);
            }
            return lstProperty;
        }

        public static string getCompPrinterName(string configCode)
        {
            DataSet dsHost = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ConfigPropDetail_GetByConfigCode");
            db.AddInParameter(dbCommand, "ConfigCode", DbType.String, configCode);
            try
            {
                dsHost = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getCompPrinter", "getCompPrinterName", ex.Message);
            }
            return dsHost.Tables[0].Rows[0][0].ToString();
        }

        #region Limit Comps by Tier and Outlet

        #region Tier Limit

        /// <summary>
        /// To Get all Tier List.
        /// </summary>
        /// <returns>list of Comp Tier Limit.</returns>
        public static List<CompTierLimit> GetTierList()
        {
            List<CompTierLimit> lstCompTierLimit = new List<CompTierLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Tier_Get");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompTierLimit objCompTierLimit = new CompTierLimit();
                            objCompTierLimit.TierID = DataParser.GetSafeLong(dataReader, "TierID", 0);
                            objCompTierLimit.TierName = DataParser.GetSafeString(dataReader, "TierName", string.Empty);
                            objCompTierLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);

                            lstCompTierLimit.Add(objCompTierLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierList", "CompDAL", ex.Message);
            }

            return lstCompTierLimit;
        }

        /// <summary>
        /// To Add a Tier List.
        /// </summary>
        /// <returns>list of Comp Tier Limit.</returns>
        public static List<CompTierLimit> AddTierList()
        {
            List<CompTierLimit> lstCompTierLimit = new List<CompTierLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Tier_GetALLExceptUSedByTierLimit");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompTierLimit objCompTierLimit = new CompTierLimit();
                            objCompTierLimit.TierID = DataParser.GetSafeLong(dataReader, "TierID", 0);
                            objCompTierLimit.TierName = DataParser.GetSafeString(dataReader, "TierName", string.Empty);
                            objCompTierLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);

                            lstCompTierLimit.Add(objCompTierLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AddTierList", "CompDAL", ex.Message);
            }

            return lstCompTierLimit;
        }

        /// <summary>
        /// To Get all Tier Limit List.
        /// </summary>
        /// <returns>list of Comp Tier Limit.</returns>
        public static List<CompTierLimit> GetTierLimitList()
        {
            List<CompTierLimit> lstCompTierLimit = new List<CompTierLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_CompTierLimit_Get");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompTierLimit objCompTierLimit = new CompTierLimit();
                            objCompTierLimit.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                            objCompTierLimit.TierID = DataParser.GetSafeLong(dataReader, "TierID", 0);
                            objCompTierLimit.TierName = DataParser.GetSafeString(dataReader, "TierName", string.Empty);
                            objCompTierLimit.DailyLimit = DataParser.GetSafeDecimal(dataReader, "DailyLimit", 0);
                            objCompTierLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            lstCompTierLimit.Add(objCompTierLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierLimitList", "CompDAL", ex.Message);
            }

            return lstCompTierLimit;
        }

        /// <summary>
        /// To Insert Tier Limits.
        /// </summary>
        /// <param name="compTierLimit"></param>
        /// <returns></returns>
        public static int InsUpdTierLimit(CompTierLimit compTierLimit, string strUserName)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CompTierLimit_InsUpd");
            try
            {
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, compTierLimit.TierID);
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, compTierLimit.ID);
                db.AddInParameter(dbCommand, "@DailyLimit", DbType.Decimal, compTierLimit.DailyLimit);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                db.AddInParameter(dbCommand, "@IsTierLimit", DbType.Boolean, compTierLimit.IsTierLimit);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, strUserName);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, strUserName);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsUpdTierLimit", "CompDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// To Delete Tier Limits.
        /// </summary>
        /// <param name="compTierLimit"></param>
        /// <returns></returns>
        public static int DeleteTierLimit(long ID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CompTierLimit_DeleteByTierID");
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsUpdTierLimit", "CompDAL", ex.Message);
                return 0;
            }
        }

        public static List<Entity.TypeInfo> GetPropertyLimitComp()
        {
            List<Entity.TypeInfo> lstProperty = new List<Entity.TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_LimitComp_Get");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstProperty = ReadProperty(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProperty", "CompDAL", ex.Message);
            }

            return lstProperty;
        }

        #endregion Tier Limit

        #region Outlet Limit

        /// <summary>
        /// To get outlet list.
        /// </summary>
        /// <returns>list of outlets.</returns>
        public static List<CompOutletLimit> GetOutletList()
        {
            List<CompOutletLimit> lstOutlet = new List<CompOutletLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Outlet_Get");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompOutletLimit objCompOutletLimit = new CompOutletLimit();
                            objCompOutletLimit.OutletID = DataParser.GetSafeLong(dataReader, "OutletID", 0);
                            objCompOutletLimit.OutletName = DataParser.GetSafeString(dataReader, "OutletName", string.Empty);
                            objCompOutletLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            objCompOutletLimit.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                            lstOutlet.Add(objCompOutletLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletList", "CompDAL", ex.Message);
            }
            return lstOutlet;
        }

        /// <summary>
        /// To get outlet list.
        /// </summary>
        /// <returns>list of outlets.</returns>
        public static List<CompOutletLimit> GetOutletListExcluded(long? PropertyID)
        {
            List<CompOutletLimit> lstOutlet = new List<CompOutletLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Outlet_Get_ExludedLimitOutlet");
            try
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompOutletLimit objCompOutletLimit = new CompOutletLimit();
                            objCompOutletLimit.OutletID = DataParser.GetSafeLong(dataReader, "OutletID", 0);
                            objCompOutletLimit.OutletName = DataParser.GetSafeString(dataReader, "OutletName", string.Empty);
                            objCompOutletLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            objCompOutletLimit.TotalOutletCount = DataParser.GetSafeInt(dataReader, "TotalOutletCount", 0);
                            lstOutlet.Add(objCompOutletLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletList", "CompDAL", ex.Message);
            }
            return lstOutlet;
        }

        /// <summary>
        /// To Get all Tier Limit List.
        /// </summary>
        /// <returns>list of Comp Tier Limit.</returns>
        public static List<CompOutletLimit> GetOutletLimitList(long? PropertyID)
        {
            List<CompOutletLimit> lstCompTierLimit = new List<CompOutletLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_CompOutletTierLimit_Get");
            try
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompOutletLimit objCompOutletLimit = new CompOutletLimit();
                            objCompOutletLimit.OutletID = DataParser.GetSafeLong(dataReader, "CompOutletID", 0);
                            objCompOutletLimit.OutletName = DataParser.GetSafeString(dataReader, "OutletName", string.Empty);
                            objCompOutletLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            objCompOutletLimit.TierID = DataParser.GetSafeLong(dataReader, "TierID", 0);
                            objCompOutletLimit.DailyOutTierLimit = DataParser.GetSafeDecimal(dataReader, "DailyLimit", 0);
                            lstCompTierLimit.Add(objCompOutletLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletLimitList", "CompDAL", ex.Message);
            }
            return lstCompTierLimit;
        }

        /// <summary>
        /// To Insert Outlet Limits.
        /// </summary>
        /// <param name="compOutletLimit"></param>
        /// <returns></returns>
        public static int InsUpdOutletLimit(CompOutletLimit compOutletLimit, string strUserName)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CompOutletTierLimit_InsUpd");
            try
            {
                db.AddInParameter(dbCommand, "@OldCompOutletID", DbType.Int64, compOutletLimit.OldCompOutletID);
                db.AddInParameter(dbCommand, "@NewCompOutletID", DbType.Int64, compOutletLimit.NewCompOutletID);
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, compOutletLimit.TierID);
                db.AddInParameter(dbCommand, "@DailyLimit", DbType.Decimal, compOutletLimit.DailyOutTierLimit);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                db.AddInParameter(dbCommand, "@IsOutletLimit", DbType.Boolean, compOutletLimit.IsOutletLimit);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, strUserName);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, strUserName);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsUpdOutletLimit", "CompDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// To Delete Outlet Limits.
        /// </summary>
        /// <param name="compTierLimit"></param>
        /// <returns></returns>
        public static int DeleteOutletLimit(long OutletID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CompOutletTierLimit_DeleteByOutletID");
            try
            {
                db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, OutletID);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteOutletLimit", "CompDAL", ex.Message);
                return 0;
            }
        }

        #endregion Outlet Limit

        #region Comp Item
        public static List<CompItemLimit> GetCompItemsList(long ID = 0)
        {
            List<CompItemLimit> lstCompItemLimit = new List<CompItemLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompItem_GetAll");
            if (ID != 0) db.AddInParameter(dbCommand, "@CompItemID", DbType.Int64, ID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompItemLimit objCompItemLimit = new CompItemLimit();
                            objCompItemLimit.CompItemID = DataParser.GetSafeLong(dataReader, "CompItemID", 0);
                            objCompItemLimit.CompItemName = DataParser.GetSafeString(dataReader, "CompName", string.Empty);
                            objCompItemLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            lstCompItemLimit.Add(objCompItemLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItemsList", "CompDAL", ex.Message);
            }

            return lstCompItemLimit;
        }

        /// <summary>
        /// To get outlet list.
        /// </summary>
        /// <returns>list of outlets.</returns>
        public static List<CompItemLimit> GetCompItemListExcluded(long? OutletID)
        {
            List<CompItemLimit> lstCompItemLimit = new List<CompItemLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CompItem_Get_ExludedLimitCompItem");
            try
            {
                db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, OutletID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompItemLimit objCompItemLimit = new CompItemLimit();
                            objCompItemLimit.CompItemID = DataParser.GetSafeLong(dataReader, "CompItemID", 0);
                            objCompItemLimit.CompItemName = DataParser.GetSafeString(dataReader, "CompName", string.Empty);
                            objCompItemLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            objCompItemLimit.TotalCompItemCount = DataParser.GetSafeInt(dataReader, "TotalCompItemCount", 0);
                            lstCompItemLimit.Add(objCompItemLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItemListExcluded", "CompDAL", ex.Message);
            }
            return lstCompItemLimit;
        }

        /// <summary>
        /// To Get all Tier Limit List.
        /// </summary>
        /// <returns>list of Comp Tier Limit.</returns>
        public static List<CompItemLimit> GetCompItemLimitList(long? OutletID, long? PropertyID)
        {
            List<CompItemLimit> lstCompItemLimit = new List<CompItemLimit>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_CompItemTierLimit_Get");
            try
            {
                db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, OutletID);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            CompItemLimit objCompItemLimit = new CompItemLimit();
                            objCompItemLimit.CompItemID = DataParser.GetSafeLong(dataReader, "CompItemID", 0);
                            objCompItemLimit.CompItemName = DataParser.GetSafeString(dataReader, "CompName", string.Empty);
                            objCompItemLimit.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            objCompItemLimit.TierID = DataParser.GetSafeLong(dataReader, "TierID", 0);
                            objCompItemLimit.DailyCompItemLimit = DataParser.GetSafeDecimal(dataReader, "DailyLimit", 0);
                            lstCompItemLimit.Add(objCompItemLimit);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItemLimitList", "CompDAL", ex.Message);
            }
            return lstCompItemLimit;
        }

        /// <summary>
        /// To Insert Tier Limits.
        /// </summary>
        /// <param name="compTierLimit"></param>
        /// <returns></returns>
        public static int InsUpdCompItemTierLimit(CompItemLimit compTierLimit, string strUserName)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CompItemTierLimit_InsUpd");
            try
            {
                db.AddInParameter(dbCommand, "@OldCompItemID", DbType.Int64, compTierLimit.OldCompItemID);
                db.AddInParameter(dbCommand, "@NewCompItemID", DbType.Int64, compTierLimit.NewCompItemID);
                db.AddInParameter(dbCommand, "@TierID", DbType.Int64, compTierLimit.TierID);
                db.AddInParameter(dbCommand, "@DailyLimit", DbType.Decimal, compTierLimit.DailyCompItemLimit);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
                db.AddInParameter(dbCommand, "@IsCompItemLimit", DbType.Boolean, compTierLimit.IsCompItemLimit);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, strUserName);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, strUserName);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsUpdCompItemTierLimit", "CompDAL", ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// To Delete Outlet Limits.
        /// </summary>
        /// <param name="compTierLimit"></param>
        /// <returns></returns>
        public static int DeleteCompItemLimit(long CompItemID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CompItemTierLimit_DeleteByCompItemID");
            try
            {
                db.AddInParameter(dbCommand, "@CompItemID", DbType.Int64, CompItemID);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteCompItemLimit", "CompDAL", ex.Message);
                return 0;
            }
        }


        #endregion Comp Item

        #endregion Limit Comps by Tier

        public static List<CompItemSearch> GetCompItemDetails(string compItemName, string assignedProperties)
        {
            List<CompItemSearch> lstCompItemSearch = new List<CompItemSearch>();
            try
            {
                string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;

                using (var objSqlCon = new SqlConnection(strConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("dbo.usp_CompItem_sel", objSqlCon);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Parameters.AddWithValue("@CompName", compItemName);

                    DataTable tvpDatatable = new DataTable();
                    tvpDatatable.Columns.Add("PropertyID", typeof(long));
                    if (!string.IsNullOrEmpty(assignedProperties))
                    {
                        string[] lstProperties = assignedProperties.Split(',');
                        foreach (var property in lstProperties)
                        {
                            tvpDatatable.Rows.Add(property);
                        }
                    }
                    SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@Properties", tvpDatatable);
                    tvpParam.SqlDbType = SqlDbType.Structured;

                    if (objSqlCon.State != ConnectionState.Open)
                        objSqlCon.Open();
                    using (IDataReader dataReader = sqlCommand.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            CompItemSearch compItemSearch = new CompItemSearch();
                            compItemSearch.BucketName = Convert.ToString(dataReader["BucketViewName"]);
                            compItemSearch.BucketViewId = Convert.ToInt32(dataReader["BucketViewID"]);
                            compItemSearch.CompItemId = Convert.ToInt64(dataReader["CompItemID"]);
                            compItemSearch.CompItemName = Convert.ToString(dataReader["CompName"]);
                            compItemSearch.CompType = Convert.ToString(dataReader["OutletType"]);
                            compItemSearch.CompTypeId = Convert.ToInt64(dataReader["OutletTypeId"]);
                            compItemSearch.OutletName = Convert.ToString(dataReader["OutletName"]);
                            compItemSearch.OutletId = Convert.ToInt64(dataReader["OutletID"]);
                            compItemSearch.PropertyId = Convert.ToInt64(dataReader["PropertyID"]);
                            compItemSearch.PropertyName = Convert.ToString(dataReader["PropertyName"]);
                            lstCompItemSearch.Add(compItemSearch);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompItemDetails", "CompDAL", ex.Message);
            }
            return lstCompItemSearch;
        }
    }
}