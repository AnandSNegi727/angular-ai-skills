using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.DirectoryServices;
using System.Linq;
using System.Configuration;
using System.Web.Configuration;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.BulkUpdateUtility
{
    [RunInstaller(true)]
    public partial class BulkUpdateUtilityInstaller : System.Configuration.Install.Installer
    {
        public BulkUpdateUtilityInstaller()
        {
            InitializeComponent();
        }

        const string DATABASE_CONNECTION_SETUP_KEY = "HALOCORECONNECTION";
        const string ATI_LOYALTY_CORE_DB_KEY = GlobalConstants.LOYALTY_DB;
        const string TARGET_DIRECTORY_KEY = "targetDir";
        

        public override void Install(IDictionary stateSaver)
        {
           base.Install(stateSaver);

           // Retrieve configuration settings
           string targetDirectory = Context.Parameters[TARGET_DIRECTORY_KEY];
           string connectionstring = Context.Parameters[DATABASE_CONNECTION_SETUP_KEY];

           if (connectionstring == null)
           {
               throw new InstallException("You did not specify ATILoyalty database to use!");
           }

           try
           {
               string path = targetDirectory + "BulkUpdateUtility.exe";

               Configuration config = ConfigurationManager.OpenExeConfiguration(path);

               config.ConnectionStrings.ConnectionStrings[ATI_LOYALTY_CORE_DB_KEY].ConnectionString = connectionstring;

               config.Save();
           }
           catch (Exception ex)
           {
               throw new Exception("Unable to set configuration settings.", ex);
           }
        }
    }
}
