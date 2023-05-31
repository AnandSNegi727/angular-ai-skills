using ATI.Loyalty.Common.Authentication;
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
    public interface ILoginDAL
    {
        /// <summary>
        /// Gets the ad domains.
        /// </summary>
        /// <returns></returns>
        DataSet getADDomains();
        /// <summary>
        /// Usps the uc l override log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogout = false);
        /// <summary>
        /// Gets the ad settings.
        /// </summary>
        /// <returns></returns>
        ADConfigSettingsInfo getADSettings();
        /// <summary>
        /// Gets the ad settings details.
        /// </summary>
        /// <param name="_LDAPPath">The LDAP path.</param>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns></returns>
        ADConfigSettingsInfo getADSettingsDetails(string _LDAPPath, string _configdetailcode);

    }
}
