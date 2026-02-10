using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    public class ConfigADGroupManager
    {
        /// <summary>
        /// The dal
        /// </summary>
        private readonly IConfigADGroupDAL configAdGroupDal = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigADGroupManager"/> class.
        /// </summary>
        public ConfigADGroupManager()
        {
            configAdGroupDal = new ConfigADGroupDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigADGroupManager"/> class.
        /// </summary>
        /// <param name="dbops">The dbops.</param>
        public ConfigADGroupManager(IConfigADGroupDAL dbops)
        {
            configAdGroupDal = dbops;
        }

        /// <summary>
        /// Gets the ad group list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <returns></returns>
        public List<ADGroup> GetADGroupList(long? ADGroupID, string ADGroupName)
        {
            List<ADGroup> list = configAdGroupDal.GetADGroupList(ADGroupID, ADGroupName);

            return list;
        }

        /// <summary>
        /// Saves the ad group.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <param name="Global">if set to <c>true</c> [global].</param>
        /// <returns></returns>
        public long SaveADGroup( long ADGroupID, string ADGroupName, bool Global)
        {
            long savedID = 0;

            if (ADGroupID != -1)
            {
                savedID = configAdGroupDal.UpdateADGroup(ADGroupID, ADGroupName, Global);
            }
            else
            {
                savedID = configAdGroupDal.InsertADGroup(ADGroupName, Global);
            }

            return savedID;
        }

        /// <summary>
        /// Deletes the ad group.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <returns></returns>
        public int DeleteADGroup(long ADGroupID)
        {
            return configAdGroupDal.DeleteADGroup(ADGroupID);
        }

        /// <summary>
        /// Gets the ad group property list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <returns></returns>
        public List<ADGroupProperty> GetADGroupPropertyList(long ADGroupID)
        {
            List<ADGroupProperty> adGroupPropertyList = new List<ADGroupProperty>();

            adGroupPropertyList = configAdGroupDal.GetADGroupPropertyList(ADGroupID);

            return adGroupPropertyList;
        }

        /// <summary>
        /// Saves the ad group property list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="DefaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        public Tuple<long,string> SaveADGroupPropertyList(DataTable dtADGroup, bool isBulk, string createdBy, bool isUpdate,bool isGroupPropertyMapping)
        {
            return configAdGroupDal.SaveADGroupPropertyList(dtADGroup, isBulk, createdBy, isUpdate, isGroupPropertyMapping);
        }

        /// <summary>
        /// Gets all active properties.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllActiveProperties()
        {
            DataSet allProperties = new DataSet();

            allProperties = configAdGroupDal.GetAllActiveProperties();

            return allProperties;
        }
        /// <summary>
        /// Gets the property list by ad groups.
        /// </summary>
        /// <param name="ADGroupIds">The ad group ids.</param>
        /// <param name="ADGroupNames">The ad group names.</param>
        /// <returns></returns>
        public DataSet GetPropertyListByADGroups(string ADGroupIds, string ADGroupNames)
        {
            DataSet allProperties = new DataSet();

            allProperties = configAdGroupDal.GetPropertyListByADGroups(ADGroupIds, ADGroupNames);

            return allProperties;
        }

        /// <summary>
        /// Saves the comp limits.
        /// </summary>
        /// <param name="adGroup">The ad group.</param>
        /// <returns></returns>
        public bool SaveCompLimits(ADGroup adGroup)
        {
            bool success = false;

            success = configAdGroupDal.SaveCompLimits(adGroup);

            return success;
        }

        /// <summary>
        ///  Gets the adjustment limits for all ADGroups
        /// </summary>
        /// <param name="adGroup"></param>
        /// <returns></returns>
        public List<Ati.Buckets.Models.BO.Cache.Limits.BucketAdjustmentLimit> GetADGroupAdjustmentLimits(int bucketViewId)
        {
            List<Ati.Buckets.Models.BO.Cache.Limits.BucketAdjustmentLimit> adGroupsAdjustmentLimits = new List<Ati.Buckets.Models.BO.Cache.Limits.BucketAdjustmentLimit>();

            adGroupsAdjustmentLimits = configAdGroupDal.GetADGroupAdjustmentLimits(bucketViewId);

            return adGroupsAdjustmentLimits;
        }
    }
}
