using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IConfigADGroupDAL
    {
        /// <summary>
        /// Gets the ad group list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <returns></returns>
        List<ADGroup> GetADGroupList(long? ADGroupID, string ADGroupName);

        /// <summary>
        /// Inserts the ad group.
        /// </summary>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <param name="Global">if set to <c>true</c> [global].</param>
        /// <returns></returns>
        long InsertADGroup(string ADGroupName, bool Global);

        /// <summary>
        /// Updates the ad group.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <param name="Global">if set to <c>true</c> [global].</param>
        /// <returns></returns>
        long UpdateADGroup(long ADGroupID, string ADGroupName, bool Global);

        /// <summary>
        /// Deletes the ad group.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <returns></returns>
        int DeleteADGroup(long ADGroupID);

        /// <summary>
        /// Saves the ad group property list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="DefaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        Tuple<long, string> SaveADGroupPropertyList(DataTable dtADGroup,bool isBulk ,string createdBy, bool isUpdate,bool IsGroupPropertyMapping);

        /// <summary>
        /// Gets the ad group property list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <returns></returns>
        List<ADGroupProperty> GetADGroupPropertyList(long ADGroupID);

        /// <summary>
        /// Gets all active properties.
        /// </summary>
        /// <returns></returns>
        DataSet GetAllActiveProperties();

        /// <summary>
        /// Gets the property list by ad groups.
        /// </summary>
        /// <param name="ADGroupIds">The ad group ids.</param>
        /// <param name="ADGroupNames">The ad group names.</param>
        /// <returns></returns>
        DataSet GetPropertyListByADGroups(string ADGroupIds, string ADGroupNames);

        /// <summary>
        /// Saves the comp limits.
        /// </summary>
        /// <param name="adGroup">The ad group.</param>
        /// <returns></returns>
        bool SaveCompLimits(ADGroup adGroup);

        /// <summary>
        /// Gets the adjustment limits for all ADGroups
        /// </summary>
        /// <returns></returns>
        List<Ati.Buckets.Models.BO.Cache.Limits.BucketAdjustmentLimit> GetADGroupAdjustmentLimits(int bucketViewId);
    }
}
