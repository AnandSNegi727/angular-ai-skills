using Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace BUSINESS.DAL
{
    class CustomButtonConfigurationDAL
    {

        #region Member Variables
        private const string XCCnnString = "HALOCoreCnnString";
        #endregion

        #region Insert CustomButton 
        public static long InsertCustomButtonDetail(CustomButtonConfigurationEntity entity)
        {
            long contentId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(XCCnnString); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CustomButtonDetail_Insert");
            db.AddInParameter(dbCommand, "@Name", DbType.String, entity.Name);
            db.AddInParameter(dbCommand, "@DisplayName", DbType.String, entity.DisplayName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            db.AddInParameter(dbCommand, "@URL", DbType.String, entity.URL);
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.Boolean, entity.UniversalPlayerID);
            db.AddInParameter(dbCommand, "@UserDefaultProperty", DbType.Boolean, entity.UserDefaultProperty);
            db.AddInParameter(dbCommand, "@UserProperties", DbType.Boolean, entity.UserProperties);
            db.AddInParameter(dbCommand, "@SelectedProperties", DbType.String, entity.SelectedProperties);
            db.AddInParameter(dbCommand, "@UserID", DbType.Boolean, entity.UserID);
            db.AddInParameter(dbCommand, "@UserSecurityGroups", DbType.Boolean, entity.UserSecurityGroups);
            db.AddInParameter(dbCommand, "@MenuOption", DbType.Boolean, entity.MenuOption);
            db.AddInParameter(dbCommand, "@Dashboard", DbType.Boolean, entity.Dashboard);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, entity.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, entity.CreatedDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, entity.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, entity.UpdatedDate);
          
            try
            {
                contentId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertCustomButtonDetail", "CustomButtonConfigurationDAL", ex.Message);
            }
            return contentId;
        }
        #endregion

        #region Update CustomButton
        public static long UpdateCustomButtonDetail(CustomButtonConfigurationEntity entity)
        {
            long contentId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(XCCnnString); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CustomButtonDetail_Update");
            db.AddInParameter(dbCommand, "@ContentID", DbType.Int64, entity.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, entity.Name);
            db.AddInParameter(dbCommand, "@DisplayName", DbType.String, entity.DisplayName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, entity.Active);
            db.AddInParameter(dbCommand, "@URL", DbType.String, entity.URL);
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.Boolean, entity.UniversalPlayerID);
            db.AddInParameter(dbCommand, "@UserDefaultProperty", DbType.Boolean, entity.UserDefaultProperty);
            db.AddInParameter(dbCommand, "@UserProperties", DbType.Boolean, entity.UserProperties);
            db.AddInParameter(dbCommand, "@SelectedProperties", DbType.String, entity.SelectedProperties);
            db.AddInParameter(dbCommand, "@UserID", DbType.Boolean, entity.UserID);
            db.AddInParameter(dbCommand, "@UserSecurityGroups", DbType.Boolean, entity.UserSecurityGroups);
            db.AddInParameter(dbCommand, "@MenuOption", DbType.Boolean, entity.MenuOption);
            db.AddInParameter(dbCommand, "@Dashboard", DbType.Boolean, entity.Dashboard);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, entity.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, entity.UpdatedDate);
            db.AddInParameter(dbCommand, "@IsChrome", DbType.Boolean, entity.IsChrome);

            try
            {
                contentId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateCustomButtonDetail", "CustomButtonConfigurationDAL", ex.Message);
            }
            return contentId;
        }
        #endregion


        #region Get CustomButtonDetail
        public static List<CustomButtonConfigurationEntity> GetCustomButtonDetail(CustomButtonConfigurationEntity objCustomEntity)
        {
            List<CustomButtonConfigurationEntity> _obj = new List<CustomButtonConfigurationEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(XCCnnString); 
            
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CustomButtonDetail_Get");
            if (objCustomEntity.DisplayName != null)
                db.AddInParameter(dbCommand, "@DisplayName", DbType.String, objCustomEntity.DisplayName);
            if (objCustomEntity.ID > 0)
                db.AddInParameter(dbCommand, "@contentId", DbType.Int64, objCustomEntity.ID);
            if (objCustomEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objCustomEntity.Active);
            try
            {
               using (IDataReader dataReader = db.ExecuteReader(dbCommand))
               {
                   if (dataReader != null)
                   {
                       while (dataReader.Read())
                       {
                            CustomButtonConfigurationEntity _objCustomButtonConfig = new CustomButtonConfigurationEntity
                            {
                                ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                                Name = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                                DisplayName = DataParser.GetSafeString(dataReader, "DisplayName", string.Empty),
                                Active = DataParser.GetSafeBool(dataReader, "Active", false),
                                URL = DataParser.GetSafeString(dataReader, "URL", string.Empty),
                                UniversalPlayerID = DataParser.GetSafeBool(dataReader, "UniversalPlayerID", false),
                                UserDefaultProperty = DataParser.GetSafeBool(dataReader, "UserDefaultProperty", false),
                                UserProperties = DataParser.GetSafeBool(dataReader, "UserProperties", false),
                                SelectedProperties = DataParser.GetSafeString(dataReader, "SelectedProperties", string.Empty),
                                UserID = DataParser.GetSafeBool(dataReader, "UserID", false),
                                UserSecurityGroups = DataParser.GetSafeBool(dataReader, "UserSecurityGroups", false),
                                MenuOption = DataParser.GetSafeBool(dataReader, "MenuOption", false),
                                Dashboard = DataParser.GetSafeBool(dataReader, "Dashboard", false),
                                IsChrome = DataParser.GetSafeBool(dataReader, "IsChrome", false)
                            };
                            _obj.Add(_objCustomButtonConfig);
                       }
                   }
               }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCustomButtonDetail", "CustomButtonConfigurationDAL", ex.Message);
            }
            return _obj;
        }
        #endregion

        #region GetCorpProp
        public static string GetCorpProp(string propertyId)
        {
            string res = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(XCCnnString); 

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_GetCorpProp");
            if (propertyId != null)
                db.AddInParameter(dbCommand, "@PropertyId", DbType.String, propertyId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            res = DataParser.GetSafeString(dataReader, "CorpProp", string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCorpProp", "CustomButtonConfigurationDAL", ex.Message);
            }
            return res;
        }
        #endregion

        public static string GetADGroupCorpProp(string userID)
        {
            string res = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(XCCnnString); 

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CorpPropForADGroup_get");
            if (userID != null)
                db.AddInParameter(dbCommand, "@userGroup", DbType.String, userID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            res = DataParser.GetSafeString(dataReader, "CorpProp", string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCorpProp", "GetADGroupCorpProp", ex.Message);
            }
            return res;
        }

        public static long IsPlayerExists(string universalPlayerID)
        {
            long res = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(XCCnnString); 

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Get_PlayerID_With_UniversalID");
            if (universalPlayerID != null)
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            res = DataParser.GetSafeLong(dataReader, "Result", 0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsPlayerExists", "CustomButtonConfigurationDAL", ex.Message);
            }
            return res;
        }


        #region IsCustomButtonAtive
        public static bool IsCustomButtonActive(long Id, long functionId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(XCCnnString); 

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_GetCorpProp");
            return false;

        }
        #endregion
    }
}

