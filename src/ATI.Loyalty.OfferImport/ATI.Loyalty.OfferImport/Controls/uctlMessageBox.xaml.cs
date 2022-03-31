using OfferUploadUtility.Common;
using OfferUploadUtility.Logging;
using System.Windows;
using System.Windows.Controls;

namespace OfferUploadUtility.Controls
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
