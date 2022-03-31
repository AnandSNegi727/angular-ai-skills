using BUSINESS.DAL;
using Entity;
using System.Collections.Generic;

namespace BUSINESS.Manager
{
    public class AssetGroupManager
    {
        public List<Property> GetProperty()
        {
            return AssetGroupDAL.GetProperty();
        }

        public List<AssetGroup> GetAssetGroup(AssetGroup assetGroup)
        {
            return AssetGroupDAL.GetAssetGroup(assetGroup);
        }

        public List<AssetsIdentifier> GetAssetsByProperty(AssetGroup assetGroup)
        {
            return AssetGroupDAL.GetAssetsByProperty(assetGroup);
        }

        public List<AssetGroup> GetAssetsByAssetGroup(long assetGroupId, long propertyid)
        {
            return AssetGroupDAL.GetAssetsByAssetGroup(assetGroupId,propertyid);
        }

        public long InsertAssetGroup(string Name, bool Active)
        {
            return AssetGroupDAL.InsertAssetGroup(Name, Active);
        }

        public void DeleteAssetGroupAssetRef(AssetGroup assetGroup)
        {
            AssetGroupDAL.DeleteAssetGroupAssetRef(assetGroup);
        }

        public List<StaggingBulkAsset> InsertBulkAssets(string ImportFilePath, long AssetGroupID, System.String CsvDataString, string CreatedBy)
        {
            return AssetGroupDAL.InsertBulkAssets(ImportFilePath, AssetGroupID, CsvDataString, CreatedBy);
        }

        public long BulkInsertStatus(long ID)
        {
            return AssetGroupDAL.BulkInsertStatus(ID);
        }

        public long UpdateAssetGroup(AssetGroup assetGroup)
        {
            return AssetGroupDAL.UpdateAssetGroup(assetGroup);
        }

        public long InsertAssetGroupAssetRef(long AssetGroupID, long AssetID)
        {
            return AssetGroupDAL.InsertAssetGroupAssetRef(AssetGroupID, AssetID);
        }
    }
}
