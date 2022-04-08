using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.DirectoryServices;
using System.Linq;
using System.Configuration;
using System.Web.Configuration;


namespace HALo.BulkUpdateUtility
{
    [RunInstaller(true)]
    public partial class BulkUpdateUtilityInstaller : System.Configuration.Install.Installer
    {
        public BulkUpdateUtilityInstaller()
        {
            InitializeComponent();
        }

        const string DATABASE_CONNECTION_SETUP_KEY = "HALOCORECONNECTION";
        const string HALO_CORE_DB_KEY = "HaloCoreDB";
        const string TARGET_DIRECTORY_KEY = "targetDir";
        

        public override void Install(IDictionary stateSaver)
        {
           base.Install(stateSaver);

           // Retrieve configuration settings
           string targetDirectory = Context.Parameters[TARGET_DIRECTORY_KEY];
           string connectionstring = Context.Parameters[DATABASE_CONNECTION_SETUP_KEY];

           if (connectionstring == null)
           {
               throw new InstallException("You did not specify a HaloCore database to use!");
           }

           try
           {
               string path = targetDirectory + "BulkUpdateUtility.exe";

               Configuration config = ConfigurationManager.OpenExeConfiguration(path);

               config.ConnectionStrings.ConnectionStrings[HALO_CORE_DB_KEY].ConnectionString = connectionstring;

               config.Save();
           }
           catch (Exception ex)
           {
               throw new Exception("Unable to set configuration settings.", ex);
           }
        }
    }
}
