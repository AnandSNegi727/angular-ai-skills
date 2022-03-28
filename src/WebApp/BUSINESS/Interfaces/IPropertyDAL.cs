using ATI.Loyalty.Common.Shared;
using HA.HALo.Common.Shared;
using HA.HALo.WebApp.Entity;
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
    public interface IPropertyDAL
    {
        /// <summary>
        /// Gets all property.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <returns></returns>
        DataSet GetAllProperty(int ruleID);
        /// <summary>
        /// Gets the non property play property.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="strPropertyList">The string property list.</param>
        /// <param name="blGlobal">if set to <c>true</c> [bl global].</param>
        /// <returns></returns>
        DataSet GetNonPropPlayProperty(long? playerID, string strPropertyList, bool blGlobal);

        /// <summary>
        /// Gets the property by rule identifier.
        /// </summary>
        /// <param name="ruleID">The rule identifier.</param>
        /// <returns></returns>
        DataSet GetPropertyByRuleID(int ruleID);
        /// <summary>
        /// Inserts the property image.
        /// </summary>
        /// <param name="objPropertyImage">The object property image.</param>
        /// <returns></returns>
        long InsertPropertyImage(PropertyImage objPropertyImage);
        /// <summary>
        /// Gets the property image by property identifier.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        PropertyImage GetPropertyImageByPropertyID(long propertyId);

        /// <summary>
        /// Gets all list property.
        /// </summary>
        /// <returns></returns>
        DataSet GetAllListProperty();

        List<Property> GetAllProperties(bool global);
    }
}
