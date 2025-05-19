using Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace BUSINESS.DAL
{
    public class AssetGroupDAL
    {
        public static List<Property> GetProperty()
        {
            List<Property> properties = new List<Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_Property_GetAll]");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, 1);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        Property eventDetail = new Property();
                        eventDetail.PropertyId = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        eventDetail.PropertyName = reader.GetString(reader.GetOrdinal("PropertyName"));
                        properties.Add(eventDetail);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProperty", "AssetGroupDAL", ex.Message);
            }
            return properties;
        }

        public static List<AssetGroup> GetAssetGroup(AssetGroup assetGroup)
        {
            List<AssetGroup> assetGroups = new List<AssetGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[RewardRule].[usp_UC_X_AssetGroup_Get]");
            if (assetGroup.AssetGroupID > 0)
                db.AddInParameter(dbCommand, "@AssetGroupID", DbType.Int64, assetGroup.AssetGroupID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, assetGroup.Name);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, assetGroup.Active);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        AssetGroup eventDetail = new AssetGroup();
                        eventDetail.AssetGroupID = reader.GetInt64(reader.GetOrdinal("AssetGroupID"));
                        eventDetail.Name = reader.GetString(reader.GetOrdinal("Name"));
                        eventDetail.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        assetGroups.Add(eventDetail);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAssetGroup", "AssetGroupDAL", ex.Message);
            }
            return assetGroups;
        }

        public static List<AssetsIdentifier> GetAssetsByProperty(AssetGroup assetGroup)
        {
            List<AssetsIdentifier> properties = new List<AssetsIdentifier>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[RewardRule].[usp_UC_X_Asset_Get]");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, assetGroup.PropertyID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, 1);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        AssetsIdentifier eventDetail = new AssetsIdentifier();
                        eventDetail.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        eventDetail.AssetIdentifier = reader.GetString(reader.GetOrdinal("AssetIdentifier"));
                        eventDetail.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        eventDetail.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        properties.Add(eventDetail);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAssetsByProperty", "AssetGroupDAL", ex.Message);
            }
            return properties;
        }

        public static List<AssetGroup> GetAssetsByAssetGroup(long assetGroupId, long propertyID)
        {
            List<AssetGroup> assetGroups = new List<AssetGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[RewardRule].[usp_UC_X_AssetGroup_Get]");
            db.AddInParameter(dbCommand, "@AssetGroupID", DbType.Int64, assetGroupId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        AssetGroup eventDetail = new AssetGroup();
                        eventDetail.AssetGroupID = reader.GetInt64(reader.GetOrdinal("AssetGroupID"));
                        eventDetail.Name = reader.GetString(reader.GetOrdinal("Name"));
                        eventDetail.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        eventDetail.AssetID = reader.GetInt64(reader.GetOrdinal("AssetID"));
                        eventDetail.AssetIdentifier = reader.GetString(reader.GetOrdinal("AssetIdentifier"));
                        eventDetail.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        assetGroups.Add(eventDetail);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAssetsByAssetGroup", "AssetGroupDAL", ex.Message);
            }
            return assetGroups;
        }

        public static long InsertAssetGroup(string Name, bool Active)
        {
            long iret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_AssetGroup_Insert");
            try
            {
                db.AddInParameter(dbCommand, "@Name", DbType.String, Name);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, Active);
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertAssetGroup", "AssetGroupDAL", ex.Message);
                return 0;
            }
            return iret;
        }

        public static void DeleteAssetGroupAssetRef(AssetGroup assetGroup)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_AssetGroupAssetRef_Delete");
            try
            {
                db.AddInParameter(dbCommand, "@AssetGroupID", DbType.Int64, assetGroup.AssetGroupID);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, assetGroup.PropertyID);
                db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteAssetGroupAssetRef", "AssetGroupDAL", ex.Message);
            }
        }

        public static List<StaggingBulkAsset> InsertBulkAssets(string ImportFilePath, long AssetGroupID, String CsvDataString, string CreatedBy)
        {
            List<StaggingBulkAsset> bulkAssets = new List<StaggingBulkAsset>();
            _ = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("RewardRule.USP_UC_PL_BulkProcess_Insert");
                db.AddInParameter(dbCommand, "@ImportFilePath", DbType.String, ImportFilePath);
                db.AddInParameter(dbCommand, "@AssetGroupID", DbType.Int64, AssetGroupID);
                db.AddInParameter(dbCommand, "@CsvDataString", DbType.String, CsvDataString);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, CreatedBy);

                DataSet dataSet = db.ExecuteDataSet(dbCommand);
                bulkAssets = ConversionHelper.ConvertDataTableToList<StaggingBulkAsset>(dataSet.Tables[0]);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertBulkAssets", "AssetGroupDAL", ex.Message);
            }
            return bulkAssets;

        }

        public static long BulkInsertStatus(long ID)
        {
            long iret = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = null;
                dbCommand = db.GetStoredProcCommand("RewardRule.USP_UC_PL_BulkInsertStatus_Update");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BulkInsertStatus", "AssetGroupDAL", ex.Message);
            }
            return iret;
        }

        public static long UpdateAssetGroup(AssetGroup assetGroup)
        {
            long iret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_AssetGroup_Update");
            try
            {
                db.AddInParameter(dbCommand, "@AssetGroupID", DbType.Int64, assetGroup.AssetGroupID);
                db.AddInParameter(dbCommand, "@Name", DbType.String, assetGroup.Name);
                db.AddInParameter(dbCommand, "@Active", DbType.String, assetGroup.Active);
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateAssetGroup", "AssetGroupDAL", ex.Message);
            }
            return iret;
        }

        public static long InsertAssetGroupAssetRef(long AssetGroupID, long AssetID)
        {
            long iret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("RewardRule.usp_UC_X_AssetGroupAssetRef_Insert");
            try
            {
                db.AddInParameter(dbCommand, "@AssetGroupID", DbType.Int64, AssetGroupID);
                db.AddInParameter(dbCommand, "@AssetID", DbType.Int64, AssetID);
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertAssetGroupAssetRef", "AssetGroupDAL", ex.Message);
                return 0;
            }
            return iret;
        }
    }
}