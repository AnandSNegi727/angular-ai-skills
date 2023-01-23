using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.Configuration;
using System.Collections.Specialized;


namespace Lookup
{
    [RunInstaller(true)]
    public partial class LookupInstaller : System.Configuration.Install.Installer
    {
        public LookupInstaller()
        {
            InitializeComponent();
        }

        const string TARGET_DIRECTORY = "TARGETDIR";
        const string IntegrationGateway_KEYVALUE_CLIENT = "OGKVCLIENT";
        const string IntegrationGateway_KEYVALUE_AUTHORIZATION_KEY = "OGKVAUTHORIZATIONKEY";
        const string IntegrationGateway_URL = "OGURL";
        const string ATI_DB_CONNECTION_STRING = "ATIDBCONNSTRING";
        const string WIN_OASIS_CONNECTION = "WinOasisConnection";
        const string REQUESTOR_ID = "REQUESTORID";

        public override void Install(IDictionary stateSaver)
        {
            base.Install(stateSaver);

            // retrieve configuration settings
            string targetDirectory = Context.Parameters[TARGET_DIRECTORY];
            string ogKeyValueClient = Context.Parameters[IntegrationGateway_KEYVALUE_CLIENT];
            string ogKeyValueAuthKey = Context.Parameters[IntegrationGateway_KEYVALUE_AUTHORIZATION_KEY];
            string ogUrl = Context.Parameters[IntegrationGateway_URL];
            string atiDBConnString = Context.Parameters[ATI_DB_CONNECTION_STRING];
            string requestorId = Context.Parameters[REQUESTOR_ID];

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
            if (string.IsNullOrEmpty(requestorId))
            {
                throw new InstallException("You did not specify a Requestor ID");
            }
            try
            {
                string path = targetDirectory + "ATI.Loyalty.Lookup.exe";

                Configuration config = ConfigurationManager.OpenExeConfiguration(path);

                config.ConnectionStrings.ConnectionStrings[WIN_OASIS_CONNECTION].ConnectionString = atiDBConnString;

                string rawXML = config.SectionGroups["system.serviceModel"].Sections["client"].SectionInformation.GetRawXml();
                
                System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("endpoint address=\"http(s)?://[a-zA-Z0-9.\\-:]+/([a-zA-Z0-9.]+(/)?)*");
                rawXML = regex.Replace(rawXML, "endpoint address=\"" + ogUrl);

                //throw new InstallException(String.Format("client:{0}, auth:{1}, url:{2}, rawXML:{3}, ", ogKeyValueClient, ogKeyValueAuthKey, ogUrl, rawXML));

                config.SectionGroups["system.serviceModel"].Sections["client"].SectionInformation.SetRawXml(rawXML);

                config.AppSettings.Settings["Client"].Value = ogKeyValueClient;
                config.AppSettings.Settings["AuthorizationKey"].Value = ogKeyValueAuthKey;
                config.AppSettings.Settings["RequestorID"].Value = requestorId;
                config.Save();

            }
            catch (Exception ex)
            {
                throw new Exception("Unable to set configuration settings.", ex);
            }
        }
    }
}
