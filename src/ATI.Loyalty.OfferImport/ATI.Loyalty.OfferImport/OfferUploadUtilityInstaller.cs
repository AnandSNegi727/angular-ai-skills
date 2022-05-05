using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Configuration;
using System.IO;
using ATI.Loyalty.OfferImport.ApplicationMode;


namespace ATI.Loyalty.OfferImport
{
    [RunInstaller(true)]
    public partial class OfferUploadUtilityInstaller : System.Configuration.Install.Installer
    {
        public OfferUploadUtilityInstaller()
        {
            InitializeComponent();
        }

        const string DATABASE_CONNECTION_SETUP_KEY = "LOYALTYCORECONNECTION";
        const string Loyalty_CORE_DB_KEY = "LoyaltyCoreDB";
        const string TARGET_DIRECTORY_KEY = "targetDir";
        const string LogoImage_Key = "LOGOIMAGE";
        string ApplicationMode = string.Empty;

        public override void Install(IDictionary stateSaver)
        {
            frmApplicationMode objfrmApp = new frmApplicationMode(this.Context, this.Context.Parameters[TARGET_DIRECTORY_KEY].ToString());
            objfrmApp.BringToFront();
            objfrmApp.TopMost = true;
            objfrmApp.ShowDialog();
            base.Install(stateSaver);

            // Retrieve configuration settings
            string targetDirectory = this.Context.Parameters[TARGET_DIRECTORY_KEY];
            string connectionstring = this.Context.Parameters[DATABASE_CONNECTION_SETUP_KEY];
            string LogoImage = this.Context.Parameters[LogoImage_Key];


            if (connectionstring == null)
            {
                throw new InstallException("You did not specify a LoyaltyCore database to use!");
            }

            try
            {
                string path = Path.Combine(targetDirectory, "ATI.Loyalty.OfferImport.exe");
                Configuration config = ConfigurationManager.OpenExeConfiguration(path);
                config.ConnectionStrings.ConnectionStrings[Loyalty_CORE_DB_KEY].ConnectionString = connectionstring;
                config.AppSettings.Settings["LOGOIMAGE"].Value = LogoImage;
                ApplicationMode = File.ReadAllText(targetDirectory + "\\ApplicationMode.txt");
                if (string.IsNullOrEmpty(ApplicationMode))
                {
                    config.AppSettings.Settings["APPLICATIONMODE"].Value = "Standard";
                }
                else
                {
                    config.AppSettings.Settings["APPLICATIONMODE"].Value = ApplicationMode;
                }
                config.Save();
                File.Delete(targetDirectory + "\\ApplicationMode.txt");
            }
            catch (Exception ex)
            {
                throw new Exception("Unable to set configuration settings.", ex);
            }
        }
    }
}
