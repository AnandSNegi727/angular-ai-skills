using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.Common.Shared.BusinessObjects.NetworkSubnet;

namespace BUSINESS.Interfaces
{
    public interface IPropertyNetworkRangeDAL
    {
        /// <summary>
        /// Properties the network subnet configuration get.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="visibility">if set to <c>true</c> [visibility].</param>
        /// <returns></returns>
        List<PropertyNetworkSubnetConfig> PropertyNetworkSubnetConfig_GET(long propertyID, bool visibility = true);
        
        /// <summary>
        /// Decrypts the ip address.
        /// </summary>
        /// <param name="IP">The ip.</param>
        /// <returns></returns>
        string DecryptIPAddress(string IP);
        /// <summary>
        /// Decrypts the octets.
        /// </summary>
        /// <param name="ipOctet">The ip octet.</param>
        /// <returns></returns>
        string DecryptOctets(string ipOctet);
        /// <summary>
        /// Gets the name of all property by.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="propList">The property list.</param>
        /// <returns></returns>
        DataSet GetAllPropertyByName(string name = null, string propList = null);
        /// <summary>
        /// Updates the network range.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        long UpdateNetworkRange(long ID, string UpdatedBy);
        /// <summary>
        /// Inserts the network range.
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
        long InsertNetworkRange(long PropertyID, string FromOctet1, string FromOctet2, string FromOctet3, string ToOctet1, string ToOctet2, string ToOctet3, string AddedBy);

    }
}
