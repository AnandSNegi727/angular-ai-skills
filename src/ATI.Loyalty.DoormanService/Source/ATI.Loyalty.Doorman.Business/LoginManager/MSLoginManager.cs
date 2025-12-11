using System;
using System.Collections.Generic;
//using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Authentication.Interfaces;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Doorman.Common.Constants;
using Serilog;
using ILogger = Serilog.ILogger;
using ATI.Loyalty.Common.Authentication;

namespace ATI.Loyalty.Doorman.Business.LoginManager
{
    public class MSLoginManager : LoginManager, ILoginManager
    {
        
        #region Private Variables
        /// <summary>
        /// The employee identifier attribute
        /// </summary>
        private string _employeeIDAttribute = "employeeID";
        /// <summary>
        /// The basichttpbinding activity
        /// </summary>
        private const string BASICHTTPBINDING_ACTIVITY = "BasicHttpBinding_Activity";
        /// <summary>
        /// The g1
        /// </summary>
        private const string G1 = "G1";
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="MSLoginManager"/> class.
        /// </summary>
        public MSLoginManager(ILogger logger) : base(logger)
        {
            
        }
        #endregion

        #region Public Methods

        /// <summary>
        /// Logins the specified user name.
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="Password">The password.</param>
        /// <param name="Domain">The domain.</param>
        /// <param name="LocationID">The location identifier.</param>
        /// <param name="corpProp">corpProp</param>
        /// <param name="employeeNumber">employeeNumber</param>
        /// <param name="activeDirectoryGroupInfos">activeDirectoryGroupInfos</param>
        /// <param name="IpAddress"></param>
        /// <returns></returns>

        public override LoginResponse Login(string UserName, string Password, string Domain, long LocationID, string corpProp, int employeeNumber, List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos, string IpAddress = null)
        {
            LoginResponse response = new LoginResponse { Success = false };
            try
            {
                response = LoginUser(UserName, Password, Domain, LocationID, corpProp, employeeNumber, activeDirectoryGroupInfos, IpAddress);

                if (response != null && response.Success)
                {
                    string aCSCID = string.Empty;

                    string activityURL = _config.GetConfigPropDetailValue(DoormanConstants.PlayerActivityServiceURLConfigName, corpProp);

                    using (ActivityService.ActivityClient client = new ActivityService.ActivityClient(BASICHTTPBINDING_ACTIVITY, activityURL))
                    {
                        if (_config.UserSecurityEnabled(corpProp))
                        {
                            client.ClientCredentials.UserName.UserName = _config.AuthUserName(corpProp);
                            client.ClientCredentials.UserName.Password = _config.AuthPassword(corpProp);
                        }

                        aCSCID = client.getAcscEnteredBy(G1, response.EmployeeNumber);
                    }

                    response.ACSCID = aCSCID;
                }
            }
            catch (Exception ex)
            {
                if (response != null)
                {
                    response.Success = false;
                }
                _logger.Information(ex.Message, 0, LocationID);
            }

            return response;
        }
        #endregion

        #region Protected Methods
        /// <summary>
        /// Gets the employee number.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="corpProp"></param>
        /// <param name="employeeNumber"></param>
        /// <returns></returns>
        protected override bool GetEmployeeNumber(IADSHelper helper, string corpProp, out int employeeNumber)
        {
            employeeNumber = 0;
            SafeData data = new SafeData();
            _employeeIDAttribute = data.SafeString(_config.GetConfigPropDetailValue(DoormanConstants.EmployeeIDAttributeConfigName, corpProp));
            var empStr = helper.GetAttribute(_employeeIDAttribute);
            if (!int.TryParse(empStr, out employeeNumber))
                return false;

            return true;
        }
        #endregion
    }
}
