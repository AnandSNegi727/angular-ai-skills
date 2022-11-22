using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;

namespace GiftPointsRedemptionClient
{
    /// <summary>
    /// Application Installer
    /// </summary>
    [RunInstaller(true)]
    public partial class Installer : System.Configuration.Install.Installer
    {
        private const string TargetDir_Dep_Key = "targetDir";        
        private const string App_ConnectionString = "CONNECTIONSTRING";
        /// <summary>
        /// Constructor
        /// </summary>
        public Installer()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Install function
        /// </summary>
        /// <param name="stateSaver"></param>
        public override void Install(IDictionary stateSaver)
        {
            base.Install(stateSaver);
            string targetdir = this.Context.Parameters[TargetDir_Dep_Key];           
            string connectionString = this.Context.Parameters[App_ConnectionString];
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new Exception("Cannot Proceed with Installation. Connection String for application should be defined.");
            }

            try
            {
                string path = targetdir + "ATI.Loyalty.InventoryCashCheckout.exe";
                Configuration config = ConfigurationManager.OpenExeConfiguration(path);                
                config.ConnectionStrings.ConnectionStrings["OasisLoyaltyDB"].ConnectionString = connectionString;
                config.Save();

            }
            catch (Exception ex)
            {
                throw new Exception("Unable to set configuration settings.", ex);
            }
        }
    }
}
