
using System.Collections.Generic;
using System.Data;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared.BusinessObjects.NetworkSubnet;

namespace BUSINESS.Manager
{
    public class PropertyNetworkRangeManager
    {
        #region Private Fields
        IPropertyNetworkRangeDAL _propertyNetworkRangeDAL; 
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyNetworkRangeManager"/> class.
        /// </summary>
        public PropertyNetworkRangeManager()
        {
            _propertyNetworkRangeDAL = new PropertyNetworkRangeDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyNetworkRangeManager"/> class.
        /// </summary>
        /// <param name="propertyNetworkRangeDAL">The property network range dal.</param>
        public PropertyNetworkRangeManager(IPropertyNetworkRangeDAL propertyNetworkRangeDAL)
        {
            _propertyNetworkRangeDAL = propertyNetworkRangeDAL;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Properties the network subnet configuration get.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="visibility">if set to <c>true</c> [visibility].</param>
        /// <returns></returns>
        public List<PropertyNetworkSubnetConfig> PropertyNetworkSubnetConfig_GET(long propertyID, bool visibility = true)
        {
            return _propertyNetworkRangeDAL.PropertyNetworkSubnetConfig_GET(propertyID, visibility);
        }        

        /// <summary>
        /// Gets all property.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="propList">The property list.</param>
        /// <returns></returns>
        public DataSet GetAllProperty(string name, string propList)
        {
            return _propertyNetworkRangeDAL.GetAllPropertyByName(name, propList);
        }

        /// <summary>
        /// Updates the network range.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public long UpdateNetworkRange(long id, string UpdatedBy)
        {
            return _propertyNetworkRangeDAL.UpdateNetworkRange(id, UpdatedBy);
        }

        /// <summary>
        /// Inserts the return prize.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="FromOctet1">From octet1.</param>
        /// <param name="FromOctet2">From octet2.</param>
        /// <param name="FromOctet3">From octet3.</param>
        /// <param name="ToOctet1">To octet1.</param>
        /// <param name="ToOctet2">To octet2.</param>
        /// <param name="ToOctet3">To octet3.</param>
        /// <param name="AddedBy">The added by.</param>
        /// <returns></returns>
        public long InsertReturnPrize(long PropertyID, string FromOctet1, string FromOctet2, string FromOctet3, string ToOctet1, string ToOctet2, string ToOctet3, string AddedBy)
        {
            return _propertyNetworkRangeDAL.InsertNetworkRange(PropertyID, FromOctet1, FromOctet2, FromOctet3, ToOctet1, ToOctet2, ToOctet3, AddedBy);
        } 
        #endregion
    }
}
