using System;
using System.Net;
using ATI.Loyalty.Doorman.Client.Pinnacle.Properties;
using HA.HALo.Lounge.Common.Entity;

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
                LoungeClient.LoungeServiceClient client = new LoungeClient.LoungeServiceClient();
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
    }
}
