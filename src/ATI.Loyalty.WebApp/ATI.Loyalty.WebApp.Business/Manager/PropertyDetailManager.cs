using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class PropertyDetailManager
    {
        #region private variables
        /// <summary>
        /// The property detail dal
        /// </summary>
        private readonly IPropertyDetailDAL _propertyDetailDAL = null;
        #endregion

        #region constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyDetailManager" /> class.
        /// </summary>
        public PropertyDetailManager()
        {
            _propertyDetailDAL = new PropertyDetailDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyDetailManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public PropertyDetailManager(IPropertyDetailDAL _dbop)
        {
            _propertyDetailDAL = _dbop;
        }
        #endregion

        #region GetConfigInfo
        /// <summary>
        /// Gets the configuration property details information.
        /// </summary>
        /// <returns></returns>
        public DataSet GetConfigPropertyDetailsInfo()
        {
            return _propertyDetailDAL.GetConfigPropertyDetailsInfo();
        }
        #endregion

        #region GetPropertyID
        /// <summary>
        /// Gets the property identifier.
        /// </summary>
        /// <returns></returns>
        public DataSet GetPropertyID()
        {
            return _propertyDetailDAL.GetPropertyID();
        }

        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyByPropID(long lnPropId)
        {
            return _propertyDetailDAL.GetPropertyByPropID(lnPropId);
        }

        #endregion

        #region Update Property Details
        /// <summary>
        /// Updates the property detail.
        /// </summary>
        /// <param name="configDetailId">The configuration detail identifier.</param>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="configValue3">The configuration value3.</param>
        /// <param name="configValue4">The configuration value4.</param>
        /// <param name="configValue5">The configuration value5.</param>
        /// <param name="configValue6">The configuration value6.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void UpdatePropertyDetail(long configDetailId, long configID, long propertyID, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string updatedBy)
        {
            _propertyDetailDAL.UpdatePropertyDetail(configDetailId, configID, propertyID, activeFlag, configValue1, configValue2, configValue3, configValue4, configValue5, configValue6, updatedBy);
        }
        #endregion

        #region Insert Property Details
        /// <summary>
        /// Inserts the property detail.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="configValue3">The configuration value3.</param>
        /// <param name="configValue4">The configuration value4.</param>
        /// <param name="configValue5">The configuration value5.</param>
        /// <param name="configValue6">The configuration value6.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void InsertPropertyDetail(long configID, long propertyId, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string createdBy, string updatedBy)
        {
            _propertyDetailDAL.InsertPropertyDetails(configID, propertyId, activeFlag, configValue1, configValue2, configValue3, configValue4, configValue5, configValue6, createdBy, updatedBy);

        }
        #endregion

        #region Delete Property Details
        /// <summary>
        /// Deletes the configuration detail.
        /// </summary>
        /// <param name="propertyDetailId">The property detail identifier.</param>
        public void DeleteConfigDetail(long propertyDetailId)
        {
            _propertyDetailDAL.DeletePropertyDetails(propertyDetailId);
        }
        #endregion
    }
}
