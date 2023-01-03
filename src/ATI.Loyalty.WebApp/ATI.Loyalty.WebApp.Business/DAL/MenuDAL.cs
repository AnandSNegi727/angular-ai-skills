using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
namespace ATI.Loyalty.WebApp.Business
{
    public class MenuDAL
    {
        public static List<MenuDetailsInfo> getAccessMenu(string _ADGroupList, bool isRestrictedPermission)
        {
            List<MenuDetailsInfo> lstObjMenuDetailsInfo = new List<MenuDetailsInfo>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AccessMenu_List");
                db.AddInParameter(dbCommand, "@SiteId", DbType.Int32, null);
                if (_ADGroupList != string.Empty)
                {
                    db.AddInParameter(dbCommand, "@ADGroupList", DbType.String, _ADGroupList);
                }

                db.AddInParameter(dbCommand, "@IsRestrictedPermission", DbType.Boolean, isRestrictedPermission);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjMenuDetailsInfo = ReaderToList(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getAccessMenu", "MenuDAL", ex.Message);
            }

            var details = lstObjMenuDetailsInfo.Where(u => u.MenuOption == true || u.MenuOption == null).ToList();
            return details;
        }

        public static List<MenuDetailsInfo> GetMenuDetail()
        {

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            List<MenuDetailsInfo> lstObjMenuInfo = new List<MenuDetailsInfo>();
            try
            {
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AccessMenu_get");
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjMenuInfo = ListMenuDetails(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMenuDetail", "MenuDAL", ex.Message);
            }
            return lstObjMenuInfo;
        }

        #region READER TO LIST

        private static List<MenuDetailsInfo> ReaderToList(IDataReader dataReader)
        {
            List<MenuDetailsInfo> lstObjMenuDetailsInfo = new List<MenuDetailsInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        MenuDetailsInfo objMenuDetailsInfo = new MenuDetailsInfo();
                        objMenuDetailsInfo.ParentAccessMenuId = DataParser.GetSafeLong(dataReader, "ParentAccessMenuId", 0);
                        objMenuDetailsInfo.AccessMenuId = DataParser.GetSafeLong(dataReader, "AccessMenuId", 0);
                        objMenuDetailsInfo.MenuName = DataParser.GetSafeString(dataReader, "MenuName", string.Empty);
                        objMenuDetailsInfo.DisplayName = DataParser.GetSafeString(dataReader, "DisplayName", string.Empty);
                        objMenuDetailsInfo.SortOrder = DataParser.GetSafeInt16(dataReader, "SortOrder", 0);
                        objMenuDetailsInfo.HasSubMenu = DataParser.GetSafeString(dataReader, "HasSubMenu", "N") == "Y" ? true : false;
                        objMenuDetailsInfo.HasAccess = DataParser.GetSafeString(dataReader, "HasAccess", "Y");
                        objMenuDetailsInfo.FunctionId = DataParser.GetSafeLong(dataReader, "FunctionId", 0);
                        objMenuDetailsInfo.CustomContentID = DataParser.GetSafeLong(dataReader, "CustomContentID", 0);
                        objMenuDetailsInfo.MenuOption = DataParser.GetSafeBool(dataReader, "MenuOption", false);
                        lstObjMenuDetailsInfo.Add(objMenuDetailsInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReaderToList", "MenuDAL", ex.Message);
            }

            return lstObjMenuDetailsInfo;
        }

        internal static List<MenuDetailsInfo> ListMenuDetails(IDataReader dataReader)
        {
            List<MenuDetailsInfo> lstObjMenuInfo = new List<MenuDetailsInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        MenuDetailsInfo objMenueInfo = new MenuDetailsInfo();
                        objMenueInfo.AccessMenuId = DataParser.GetSafeInt(dataReader, "AccessMenuId", 0);
                        objMenueInfo.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", String.Empty);
                        objMenueInfo.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        objMenueInfo.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", String.Empty);
                        objMenueInfo.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                        objMenueInfo.ActiveFlag = DataParser.GetSafeBool(dataReader, "ActiveFlag", false);
                        objMenueInfo.MenuId = DataParser.GetSafeInt(dataReader, "MenuId", 0);
                        objMenueInfo.ParentAccessMenuId = DataParser.GetSafeInt(dataReader, "ParentAccessMenuId", 0);
                        objMenueInfo.FunctionId = DataParser.GetSafeLong(dataReader, "FunctionId", 0);
                        objMenueInfo.MenuName = DataParser.GetSafeString(dataReader, "MenuName", string.Empty);
                        objMenueInfo.DisplayName = DataParser.GetSafeString(dataReader, "DisplayName", string.Empty);
                        objMenueInfo.Status = DataParser.GetSafeString(dataReader, "Status", string.Empty);
                        objMenueInfo.SortOrder = DataParser.GetSafeInt16(dataReader, "SortOrder", 0);
                        lstObjMenuInfo.Add(objMenueInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ListMenuDetails", "MenuDAL", ex.Message);
            }

            return lstObjMenuInfo;

        } 

        #endregion
    }
}