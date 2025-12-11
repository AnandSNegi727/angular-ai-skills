using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Common.Interfaces
{
    public interface ILoginManager
    {
        /// <summary>
        /// Logins the specified user name.
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="Password">The password.</param>
        /// <param name="Domain">The domain.</param>
        /// <param name="LocationID">The location identifier.</param>
        /// <param name="corpProp">The corp prop.</param>
        /// <param name="employeeNumber">employee Number.</param>
        /// <param name="activeDirectoryGroupInfos">Ad groups info</param>
        /// <param name="IpAddress">The ip address.</param>
        /// <returns></returns>
        LoginResponse Login(string UserName, string Password, string Domain, long LocationID, string corpProp, int employeeNumber, List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos, string IpAddress = null);
    }
}
