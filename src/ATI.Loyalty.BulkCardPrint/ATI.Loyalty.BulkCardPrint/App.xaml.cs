using System;
using System.Collections.Generic;
using System.Configuration;
using System.Windows;
using System.Windows.Threading;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using BulkCardPrint.DAL;
using BulkCardPrint.Entities;
using BulkCardPrint.Enum;
using Container = ATI.Loyalty.Common.Container;
namespace BulkCardPrint
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Dispatcher dispatcher { get { return App.mainWindow.Dispatcher; } }

        public static string CurrentUserId { get; set; }
        public static string CurrentDomain { get; set; }
        public static List<string> Permissions { get; set; }

        public static string AdGroupList { get; set; }
        public static string AssociatedPropertyIDs { get; set; }
        public static long UserDefaultPropId { get; set; }
        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        /// <value>
        /// The ip address.
        /// </value>
        public static string IpAddress { get; set; }

        public static int SessionUserId { get; set; }

        public static ConfigInfo ConfigValues { get; set; }
        public static PrintBatch PrintBatch { get; set; }
        public static PrinterInfo PrinterInfo { get; set; }
        public static string UniversalPlayerID { get; set; }

        public static List<Property> PropertyList { get; set; }
        public static List<States> StatesList { get; set; }
        public static Dictionary<long, Property> PropertiesById { get; private set; }
        public static Dictionary<string, string> PrintTemplates { get; private set; }
        public static List<EncoderItem> EncoderList { get; set; }
        public static MainWindow mainWindow { get; set; }

        public static bool IsSpyderOn { get; set; }

        public static bool IsConnectionStringFetched { get; set; }
        public static bool IsClientSecretDecrypted { get; set; }
        public static long CardBatchRunId { get; set; }
        public static bool IsMaxCardEnabled { get; set; }

        /// <summary>
        /// The bulkcardprint
        /// </summary>
        private const string BULKCARDPRINT = "Bulk Card Print";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFUL = "Successful";
        public static void LoadData()
        {
            try
            {
                ConfigValues = new ConfigInfo();
                PrintBatch = new PrintBatch();
                PrinterInfo = new PrinterInfo();

                ConfigValues = PrintBatch.ConfigInfo = ConfigDAL.Get("CARDBATCH_CONFIG");
                ConfigValues.EncryptionKey = ConfigDAL.GetConfigValue("PIN_ENCRYPTION_KEY");
                PrintBatch.NumberOfCards = PrintBatch.ConfigInfo.DefaultNumberToPrint;
                IsMaxCardEnabled = ConfigDAL.GetConfigValue(ConfigSectionNames.ENABLEMAXCARD).Trim().ToUpper() == "Y";
                App.PrintTemplates = CardBatchDAL.GetCardPrintTemplates();

                App.PropertyList = PropertyDAL.Get(null);

                PropertiesById = new Dictionary<long, Property>();

                if (App.PropertyList.Count > 0)
                    foreach (var prop in App.PropertyList)
                    {
                        PropertiesById[prop.PropertyId] = prop;
                    }

                EncoderList = new List<EncoderItem>
                {
                    new EncoderItem(EncoderType.DataCard),
                    new EncoderItem(EncoderType.OpenCard),
                    new EncoderItem(EncoderType.XPSCard)
                };

                string spyderServiceUrl;
                IsSpyderOn = ConfigDAL.GetSpyderConfig(out spyderServiceUrl);
                RegisterDependencies();
            }
            catch (System.Exception)
            {
                MessageBox.Show("Database not accessible.");
                App.Current.Shutdown();
            }
        }

        private static void RegisterDependencies()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LoyaltyDB"].ConnectionString;
            if (!Container.Unity.IsRegistered<IRepositoryHelper>())
                Container.Unity.RegisterInstance<IRepositoryHelper>(new RepositoryHelper(connectionString));
        }

        /// <summary>
        /// Handles the Exit event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ExitEventArgs"/> instance containing the event data.</param>
        private void Application_Exit(object sender, ExitEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(App.CurrentUserId))
                {
                    AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(App.CurrentUserId, BULKCARDPRINT, SUCCESSFUL, UserDefaultPropId, IpAddress, true);
                    App.CurrentUserId = null;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Application_Exit", "Application_Event", ex.ToString());
            }
        }
    }
}
