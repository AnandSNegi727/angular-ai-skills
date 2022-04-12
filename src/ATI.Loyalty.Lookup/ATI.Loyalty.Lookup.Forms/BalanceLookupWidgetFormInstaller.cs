using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Configuration;


namespace BalanceLookupWidgetForms
{
    [RunInstaller(true)]
    public partial class BalanceLookupWidgetFormInstaller : System.Configuration.Install.Installer
    {
        public BalanceLookupWidgetFormInstaller()
        {
            InitializeComponent();
        }

        const string TARGET_DIRECTORY = "TARGETDIR";
        const string OPENGATEWAY_KEYVALUE_CLIENT = "OGKVCLIENT";
        const string OPENGATEWAY_KEYVALUE_AUTHORIZATION_KEY = "OGKVAUTHORIZATIONKEY";
        const string OPENGATEWAY_URL = "OGURL";
        const string ATI_DB_CONNECTION_STRING = "ATIDBCONNSTRING";
        const string WIN_OASIS_CONNECTION = "WinOasisConnection";

        public override void Install(IDictionary stateSaver)
        {
            base.Install(stateSaver);

            // retrieve configuration settings
            string targetDirectory = Context.Parameters[TARGET_DIRECTORY];
            string ogKeyValueClient = Context.Parameters[OPENGATEWAY_KEYVALUE_CLIENT];
            string ogKeyValueAuthKey = Context.Parameters[OPENGATEWAY_KEYVALUE_AUTHORIZATION_KEY];
            string ogUrl = Context.Parameters[OPENGATEWAY_URL];
            string atiDBConnString = Context.Parameters[ATI_DB_CONNECTION_STRING];

            if (string.IsNullOrEmpty(ogKeyValueClient))
            {
                throw new InstallException("You did not specify a Client Key Value");
            }

            if (string.IsNullOrEmpty(ogKeyValueAuthKey))
            {
                throw new InstallException("You did not specify an Authorization Key");
            }

            if (string.IsNullOrEmpty(ogUrl))
            {
                throw new InstallException("You did not specify an Open Gateway URL");
            }

            if (string.IsNullOrEmpty(atiDBConnString))
            {
                throw new InstallException("You did not specify an ATI DB Connection String");
            }

            try
            {
                string path = targetDirectory + "BalanceLookupWidgetForms.exe";

                Configuration config = ConfigurationManager.OpenExeConfiguration(path);

                config.ConnectionStrings.ConnectionStrings[WIN_OASIS_CONNECTION].ConnectionString = atiDBConnString;

                config.AppSettings.Settings["BalanceLookupWidgetForms_svcOpen_OpenGatewayMessage"].Value = ogUrl;
                config.AppSettings.Settings["Client"].Value = ogKeyValueClient;
                config.AppSettings.Settings["AuthorizationKey"].Value = ogKeyValueAuthKey;

                config.Save();

            }
            catch (Exception ex)
            {
                throw new Exception("Unable to set configuration settings.", ex);
            }
        }
    }
}
