using ATI.Loyalty.Common.Shared;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Configuration.Install;
using System.Diagnostics;
using System.DirectoryServices;
using System.IO;
using System.ServiceModel.Configuration;
using System.Web.Configuration;
//using System.Windows;
//using System.Windows.Forms;


namespace ATI.Loyalty.WebApp
{
    [RunInstaller(true)]
    public partial class PUMAInstaller : Installer
    {
        public PUMAInstaller()
        {
            InitializeComponent();
        }

        const string IPPORT = "IGTIPPort";
        const string PROVIDE_NMAE = "System.Data.SqlClient";
               

        public override void Install(System.Collections.IDictionary stateSaver)
        {
            base.Install(stateSaver);

            // Retrieve configuration settings
            string targetSite = Context.Parameters["targetsite"];
            string targetVDir = Context.Parameters["targetvdir"];
            string targetDirectory = Context.Parameters["targetdir"];
            string connectionstring = Context.Parameters["db"];
            string progressBarUrl = Context.Parameters["progressbarurl"];
           // strIPPort = Context.Parameters["IPPORT"];
          


            if (targetSite == null)
                throw new InstallException("IIS Site Name Not Specified!");

            if (targetSite.StartsWith("/LM/"))
                targetSite = targetSite.Substring(4);

            if (connectionstring == null)
                throw new InstallException("You did not specify a HaloCore database to use!");
            
            RegisterScriptMaps(targetSite, targetVDir);

            ConfigureDatabase(targetSite, targetVDir, connectionstring);

            UpdateEndPoint(progressBarUrl, targetVDir, targetSite);
        }

        void RegisterScriptMaps(string targetSite, string targetVDir)
        {
            // Calculate Windows path
            string sysRoot = System.Environment.GetEnvironmentVariable("SystemRoot");

            // Launch aspnet_regiis.exe utility to configure mappings
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = Path.Combine(sysRoot, @"Microsoft.NET\Framework\v4.0.30319\aspnet_regiis.exe");
            info.Arguments = string.Format("-s {0}/ROOT/{1}", targetSite, targetVDir);
            info.CreateNoWindow = true;
            info.UseShellExecute = false;

            Process.Start(info);
        }

        void ConfigureDatabase(string targetSite, string targetVDir, string connectionString)
        {
            // Retrieve "Friendly Site Name" from IIS for TargetSite
            DirectoryEntry entry = new DirectoryEntry("IIS://LocalHost/" + targetSite);
            string friendlySiteName = entry.Properties["ServerComment"].Value.ToString();

            // Open Application's Web.Config
            Configuration config = WebConfigurationManager.OpenWebConfiguration("/" + targetVDir, friendlySiteName);

            // Create and add new connection string setting for web.config
            ConnectionStringSettings appDatabase = new ConnectionStringSettings();
            appDatabase.Name = GlobalConstants.HALOCoreCnnString;
            appDatabase.ProviderName = PROVIDE_NMAE;
            appDatabase.ConnectionString = connectionString.Replace(@"\", "\\");

            ConnectionStringSettings pennDatabase = new ConnectionStringSettings();
            pennDatabase.Name = GlobalConstants.PennDB;
            pennDatabase.ProviderName = PROVIDE_NMAE;
            pennDatabase.ConnectionString = connectionString.Replace(@"\", "\\");

            config.ConnectionStrings.ConnectionStrings.Clear();
            
            config.ConnectionStrings.ConnectionStrings.Add(appDatabase);
            config.ConnectionStrings.ConnectionStrings.Add(pennDatabase);
           // config.AppSettings.Settings[IPPORT].Value = strIPPort;
            // Persist web.config settings
            config.Save();
        }

        //Method to update the endpoints to your web.config:
        //Kishore - Having it as switch case to extend it further in future for other end points as well
        void UpdateEndPoint(string progressBarUrl, string targetVDir, string targetSite)
        {
            // Retrieve "Friendly Site Name" from IIS for TargetSite
            DirectoryEntry entry = new DirectoryEntry("IIS://LocalHost/" + targetSite);
            string friendlySiteName = entry.Properties["ServerComment"].Value.ToString();

            // Open Application's Web.Config
            Configuration config = WebConfigurationManager.OpenWebConfiguration("/" + targetVDir, friendlySiteName);
            ClientSection clientSection = config.GetSection("system.serviceModel/client") as ClientSection;
            Uri uriOutput;
            foreach (ChannelEndpointElement endpoint in clientSection.Endpoints)
            {
                switch (endpoint.Name)
                {
                    case "BasicHttpBinding_IProgressBarSer":
                        {
                            if (Uri.TryCreate(progressBarUrl, UriKind.RelativeOrAbsolute, out uriOutput))
                                endpoint.Address = uriOutput;

                        }
                        break;
                }
            }

            config.Save();
        }
    }
}
