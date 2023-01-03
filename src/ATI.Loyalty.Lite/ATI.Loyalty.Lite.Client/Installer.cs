using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Windows;
using WindowsInstaller;

namespace ATI.Loyalty.Lite.Client
{
    [RunInstaller(true)]
    public partial class Installer : System.Configuration.Install.Installer
    {
        private const string commProtocol_Key = "PROTOCOL";
        private const string serverNameOrIPAddress_Key = "SERVER";
        private const string serviceDirectory_Key = "SERVICEDIR";
        private const string TargetDir_Dep_Key = "targetDir";
        private const string App_Location_Key = "APPLOCATION";
        private const string AtiConnection_Key = "ATICONNECTION";
        private const string ModeOfOperation_Key = "MODEOFOPERATION";
        private const string SourceDir_Dep_Key = "sourceDir";
        private const string SESSIONID = "SESSIONID";

        public Installer()
        {
            InitializeComponent();
        }

        public override void Install(IDictionary stateSaver)
        {
            base.Install(stateSaver);
            string targetdir = this.Context.Parameters[TargetDir_Dep_Key];
            string serviceProtocol = this.Context.Parameters[commProtocol_Key];
            string serviceAddress = this.Context.Parameters[serverNameOrIPAddress_Key];
            string serviceDirectory = this.Context.Parameters[serviceDirectory_Key];
            string appLocation = this.Context.Parameters[App_Location_Key];
            string modeOfOperation = this.Context.Parameters[ModeOfOperation_Key];
            string atiConnection = this.Context.Parameters[AtiConnection_Key];
            var sourceDir = this.Context.Parameters[SourceDir_Dep_Key];
            string sesssionID = this.Context.Parameters[SESSIONID];

            if (string.IsNullOrEmpty(serviceProtocol))
            {
                throw new Exception("Cannot Proceed with Installation. Service Protocol should be defined.");
            }

            if (string.IsNullOrEmpty(serviceAddress))
            {
                throw new Exception("Cannot Proceed with Installation. Service IP Address or Long Name should be defined.");
            }

            if (string.IsNullOrEmpty(serviceDirectory))
            {
                throw new Exception("Cannot Proceed with Installation. Service (Virtual) Directory should be defined.");
            }

            if (string.IsNullOrEmpty(appLocation))
            {
                throw new Exception("Cannot Proceed with Installation. Location for application should be defined.");
            }

            if (string.IsNullOrEmpty(modeOfOperation))
            {
                throw new Exception("Cannot Proceed with Installation. Mode of Operation for application should be defined.");
            }

            if (string.IsNullOrEmpty(atiConnection))
            {
                throw new Exception("Cannot Proceed with Installation. Ati Connection for application should be defined.");
            }

            try
            {
                string configPath = Path.Combine(Path.Combine(targetdir, "AutoUpdater"), "ATI.Loyalty.Lite.Client.AutoUpdater.exe.config");

                string text = File.ReadAllText(configPath);

                text = text.Replace("*PROTOCOL*", serviceProtocol);
                text = text.Replace("*SERVER*", serviceAddress);
                text = text.Replace("*SERVICEDIR*", serviceDirectory);

                File.WriteAllText(configPath, text);

                targetdir = Path.Combine(targetdir, "Client");
                string productVersion = GetProductVersion(sourceDir + "HALo.SideCar.ClientSetUp.msi");
                string path = Path.Combine(targetdir, "ATI.Loyalty.Lite.Client.exe");
                Configuration config = ConfigurationManager.OpenExeConfiguration(path);
                config.AppSettings.Settings["ModeOfOperation"].Value = modeOfOperation;
                config.AppSettings.Settings["SessionId"].Value = sesssionID;
                var linkPathPartial = serviceProtocol + @"://" + serviceAddress + @"/" + serviceDirectory + @"/";
                var sectionGroup = config.SectionGroups["system.serviceModel"];
                if (sectionGroup != null)
                {
                    var rawXml = sectionGroup.Sections["client"].SectionInformation.GetRawXml();

                    var regex = new System.Text.RegularExpressions.Regex("endpoint address=\"(http|https)://[a-zA-Z0-9.:]+/([a-zA-Z0-9.]+/)*");
                    rawXml = regex.Replace(rawXml, "endpoint address=\"" + linkPathPartial);

                    var configurationSectionGroup = sectionGroup;
                    configurationSectionGroup.Sections["client"].SectionInformation.SetRawXml(rawXml);
                }
                config.AppSettings.Settings["ProductVersion"].Value = productVersion;
                config.ConnectionStrings.ConnectionStrings["WinOasisConnection"].ConnectionString = atiConnection;
                config.Save();

                path = Path.Combine(targetdir, "APPL.INI");

                using (var strwriter = new StreamWriter(path))
                {
                    strwriter.WriteLine("[5250_EMULATOR]");
                    strwriter.WriteLine("WS_PROFILE=" + appLocation);
                    strwriter.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Unable to set configuration settings.", ex);
            }
        }

        private string GetProductVersion(string msiPath)
        {
            Type type = Type.GetTypeFromProgID("WindowsInstaller.Installer");

            WindowsInstaller.Installer installer = (WindowsInstaller.Installer)

            Activator.CreateInstance(type);

            WindowsInstaller.Database db = installer.OpenDatabase(msiPath, MsiOpenDatabaseMode.msiOpenDatabaseModeReadOnly);

            WindowsInstaller.View dv = db.OpenView(
                 "SELECT `Value` FROM `Property` WHERE `Property`='ProductVersion'");

            WindowsInstaller.Record record = null;

            dv.Execute(record);

            record = dv.Fetch();

            return record.get_StringData(1).ToString();
        }
    }
}
