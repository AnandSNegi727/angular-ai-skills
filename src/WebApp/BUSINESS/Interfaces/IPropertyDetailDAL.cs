using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPropertyDetailDAL
    {
        /// <summary>
        /// Gets the configuration property details information.
        /// </summary>
        /// <returns></returns>
        DataSet GetConfigPropertyDetailsInfo();
        /// <summary>
        /// Gets the property identifier.
        /// </summary>
        /// <returns></returns>
        DataSet GetPropertyID();
        /// <summary>
        /// Inserts the property details.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="configValue3">The configuration value3.</param>
        /// <param name="configValue4">The configuration value4.</param>
        /// <param name="configValue5">The configuration value5.</param>
        /// <param name="configValue6">The configuration value6.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="updatedBy">The updated by.</param>
        void InsertPropertyDetails(long configID, long propertyID, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string createdBy, string updatedBy);
        /// <summary>
        /// Updates the property detail.
        /// </summary>
        /// <param name="configPropertyID">The configuration property identifier.</param>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="PropertyId">The property identifier.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="configValue3">The configuration value3.</param>
        /// <param name="configValue4">The configuration value4.</param>
        /// <param name="configValue5">The configuration value5.</param>
        /// <param name="configValue6">The configuration value6.</param>
        /// <param name="updatedBy">The updated by.</param>
        void UpdatePropertyDetail(long configPropertyID, long configID, long PropertyId, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string updatedBy);
        /// <summary>
        /// Deletes the property details.
        /// </summary>
        /// <param name="PropertyDetailId">The property detail identifier.</param>
        /// <returns></returns>
        bool DeletePropertyDetails(long PropertyDetailId);
        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        DataSet GetPropertyByPropID(long lnPropId);

    }
}
