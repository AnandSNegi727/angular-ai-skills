using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.Configuration;
using System.DirectoryServices;
using System.Web.Configuration;
using ATI.Loyalty.Lite.Entity;


namespace ATI.Loyalty.Lite.ServiceHost
{
    [RunInstaller(true)]
    public partial class Installer : System.Configuration.Install.Installer
    {
        const string PROVIDE_NMAE = "System.Data.SqlClient";

        public Installer()
        {
            InitializeComponent();
        }
        public override void Install(IDictionary stateSaver)
        {
            base.Install(stateSaver);

            string targetSite = Context.Parameters["targetsite"];
            string targetVDir = Context.Parameters["targetvdir"];
            string targetDirectory = Context.Parameters["targetdir"];
            string connectionstringSideCar = Context.Parameters["SideCardb"];

            if (targetSite == null)
                throw new InstallException("IIS Site Name Not Specified!");

            if (targetSite.StartsWith("/LM/"))
                targetSite = targetSite.Substring(4);

            ConfigureDatabase(targetSite, targetVDir, connectionstringSideCar, null, null);
        }

        void ConfigureDatabase(string targetSite, string targetVDir, string connectionstringSideCar, string connectionstringBallys, string connectionstringHollywoodBR)
        {
            // Retrieve "Friendly Site Name" from IIS for TargetSite
            DirectoryEntry entry = new DirectoryEntry("IIS://LocalHost/" + targetSite);
            string friendlySiteName = entry.Properties["ServerComment"].Value.ToString();

            // Open Application's Web.Config
            Configuration config = WebConfigurationManager.OpenWebConfiguration("/" + targetVDir, friendlySiteName);

            // Create and add new connection string setting for KIOSK web.config
            ConnectionStringSettings appDatabase = new ConnectionStringSettings();
            appDatabase.Name = Constants.SIDECAR_DATABASE_CONNECTION_KEY;
            appDatabase.ProviderName = PROVIDE_NMAE;
            appDatabase.ConnectionString = connectionstringSideCar;

            ConnectionStringSettings pennDatabase = new ConnectionStringSettings();
            pennDatabase.Name = Constants.PENNDB_CONNECTION_KEY;
            pennDatabase.ProviderName = PROVIDE_NMAE;
            pennDatabase.ConnectionString = connectionstringSideCar;

           
            config.ConnectionStrings.ConnectionStrings.Clear();
            config.ConnectionStrings.ConnectionStrings.Add(appDatabase);
            config.ConnectionStrings.ConnectionStrings.Add(pennDatabase);

            config.ConnectionStrings.ConnectionStrings[Constants.SIDECAR_DATABASE_CONNECTION_KEY].ConnectionString = connectionstringSideCar;
            config.ConnectionStrings.ConnectionStrings[Constants.PENNDB_CONNECTION_KEY].ConnectionString = connectionstringSideCar;
            config.Save();
        }

    }
}
