using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Threading;
using System.Windows;
using ATI.Loyalty.OfferImport.Entities;

namespace ATI.Loyalty.OfferImport
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            try
            {

                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["DefaultCulture"]))
                {
                    CultureInfo culture = new CultureInfo(ConfigurationManager.AppSettings["DefaultCulture"]);
                    Thread.CurrentThread.CurrentCulture = culture;
                    Thread.CurrentThread.CurrentUICulture = culture;
                }
                else
                {
                    CultureInfo cul = System.Windows.Input.InputLanguageManager.Current.CurrentInputLanguage;
                    Thread.CurrentThread.CurrentCulture = cul;
                    Thread.CurrentThread.CurrentUICulture = cul;
                }
            }
            catch
            {
                MessageBox.Show("Error Initializing Language, Please Restart !!");
                return;
            }
            InitializeComponent();   
            App.LstError=new List<ErrorLog>();
            App.UploadErrorList = new List<UploadError>();
        }            
    }
}
