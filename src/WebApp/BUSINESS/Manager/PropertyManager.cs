using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.Common.Shared;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using HA.HALo.Common.Shared;
using HA.HALo.WebApp.Entity;

namespace BUSINESS.Manager
{
    public class PropertyManager
    {
        #region private variables
        /// <summary>
        /// The property dal
        /// </summary>
        private readonly IPropertyDAL _propertyDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyManager" /> class.
        /// </summary>
        public PropertyManager()
        {
            _propertyDAL = new PropertyDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public PropertyManager(IPropertyDAL _dbop)
        {
            _propertyDAL = _dbop;
        }
        #endregion

        /// <summary>
        /// Gets all property.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <returns></returns>
        public DataSet GetAllProperty(int ruleID)
        {
            return _propertyDAL.GetAllProperty(ruleID);
        }
        /// <summary>
        /// Gets the property by rule identifier.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyByRuleID(int ruleID)
        {
            return _propertyDAL.GetPropertyByRuleID(ruleID);
        }

        public List<Property> GetAllProperties(bool global)
        {
            return _propertyDAL.GetAllProperties(global);
        }
        /// <summary>
        /// Gets the non property play property.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobal">if set to <c>true</c> [bl global].</param>
        /// <returns></returns>
        public DataSet GetNonPropPlayProperty(long playerID, string strPropertyList, bool blGlobal)
        {
            return _propertyDAL.GetNonPropPlayProperty(playerID, strPropertyList, blGlobal);
        }

        /// <summary>
        /// Gets all list property.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllListProperty()
        {
            return _propertyDAL.GetAllListProperty();
        }

        /// <summary>
        /// Gets the property image by property identifier.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public PropertyImage GetPropertyImageByPropertyID(long propertyId)
        {
            return _propertyDAL.GetPropertyImageByPropertyID(propertyId);
        }

        public long InsertPropertyImage(PropertyImage objPropertyImage)
        {
            return _propertyDAL.InsertPropertyImage(objPropertyImage);
        }
    }
}
