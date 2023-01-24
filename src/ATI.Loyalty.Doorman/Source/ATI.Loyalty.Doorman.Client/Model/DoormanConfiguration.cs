using System;
using System.Net;
using ATI.Loyalty.Doorman.Client.DoormanService;
using ATI.Loyalty.Doorman.Client.Properties;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Client.Model
{
    public class DoormanConfiguration
    {
        private static DoormanConfiguration instance;
        private static string lockStr = "lockStr";

        private DoormanConfiguration()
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

        public static DoormanConfiguration Instance()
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
            instance = new DoormanConfiguration();
            instance.IsSuccess = false;
            try
            {
                DoormanServiceClient client = new DoormanServiceClient();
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
