using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using BulkCardPrint.DAL;
using BulkCardPrint.Entities;
using BulkCardPrint.Enum;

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

            }
            catch (System.Exception)
            {
                MessageBox.Show("Database not accessible.");
                App.Current.Shutdown();
            }
        }
    }
}
