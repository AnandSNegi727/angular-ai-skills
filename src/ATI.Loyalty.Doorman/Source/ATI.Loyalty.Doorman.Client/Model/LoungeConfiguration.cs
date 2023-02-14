using System;
using System.Net;
using ATI.Loyalty.Doorman.Client.Properties;
using HA.HALo.Lounge.Common.Entity;
using ATI.Loyalty.Doorman.Client.LoungeClient;

namespace HA.HALo.Lounge.Client.Model
{
    public class LoungeConfiguration
    {
        private static LoungeConfiguration instance;
        private static string lockStr = "lockStr";

        private LoungeConfiguration()
        {
        }

        public static string ColorTheme
        {
            get
            {
                return Settings.Default.ColorTheme;
            }
        }

        public ApplicationData ConfigData { get; set; }

        public bool IsSuccess { get; set; }

        public String HostName { get; set; }

        public static LoungeConfiguration Instance()
        {
            if (instance == null)
            {
                lock (lockStr)
                {
                    if (instance == null)
                    {
                        LoadConfigData();
                    }
                }
            }
            return instance;
        }

        private static void LoadConfigData()
        {
            instance = new LoungeConfiguration();
            instance.IsSuccess = false;
            try
            {
                LoungeServiceClient client = new LoungeServiceClient();
                instance.ConfigData = client.GetApplicationData();
                instance.IsSuccess = instance.ConfigData.Success;

                instance.HostName = Dns.GetHostName();
            }
            catch (Exception ex)
            {
                instance.IsSuccess = false;
                String str = ex.Message;
            }
        }

        /// <summary>
        /// Logs the user login.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="isLogoff">if set to <c>true</c> [is logoff].</param>
        public void LogUserLogin(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
        {
            LoungeServiceClient client = new LoungeServiceClient();
            client.LogUserLogin(userId, applicationName, result, propertyId, ipAddress, isLogoff);
        }
    }
}
