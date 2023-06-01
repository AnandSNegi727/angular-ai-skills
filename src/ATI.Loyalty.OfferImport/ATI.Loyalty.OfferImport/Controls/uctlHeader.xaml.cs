using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.OfferImport.DAL;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for uctlHeader.xaml
    /// </summary>
    public partial class uctlHeader : UserControl
    {
        /// <summary>
        /// The bulkcardprint
        /// </summary>
        private const string OFFERIMPORT = "Offer Import";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFULL = "Successful";
        public uctlHeader()
        {
            InitializeComponent();
        }

        private void UserControl_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                Application.Current.MainWindow.DragMove();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Window_MouseDown", "ATI.Loyalty.OfferImport.MainWindow", ex.Message);
            }
        }

        private void CrossButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(App.CurrentUserId))
                    AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(App.CurrentUserId, OFFERIMPORT, SUCCESSFULL, App.UserDefaultPropId, App.IpAddress, true);
                App.Current.Shutdown();
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("CrossButton_Click", "uctlHeader", ex.ToString());
            }

        }
    }
}
