using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.Logging;
using System.Windows;
using System.Windows.Controls;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for uctlMessageBox.xaml
    /// </summary>
    public partial class uctlMessageBox : UserControl
    {
        public uctlMessageBox()
        {
            InitializeComponent();
            LoggingManager.WriteInfo("****** Warning messages !! *******");
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            BulkUploadUtlity.HideMessageBox();
        }
    }
}
