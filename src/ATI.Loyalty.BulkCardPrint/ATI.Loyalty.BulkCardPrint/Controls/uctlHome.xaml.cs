using BulkCardPrintCardPrint.Common;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BulkCardPrintCardPrint.Controls
{
    /// <summary>
    /// Interaction logic for uctlHome.xaml
    /// </summary>
    public partial class uctlHome : UserControl
    {
        public uctlHome()
        {
            InitializeComponent();

            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }                        
            _EvaluatePermissions();
        }

        private void HomeControl_Loaded(object sender, RoutedEventArgs e)
        {
            BtnTab_OnClick(btnPrintTab, null);
        }

        private void BtnTab_OnClick(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            if (btn.Content.ToString().ToUpper() == "PRINT")
            {
                SetActiveTab(btnPrintTab);
                ControlRedirect.Redirect(GrdChildContentPanel, Constants.UcPrint);
            }
            else if (btn.Content.ToString().ToUpper() == "CONFIG")
            {
                SetActiveTab(btnconfigTab);
                ControlRedirect.Redirect(GrdChildContentPanel, Constants.UcConfig);
            }
            else if (btn.Content.ToString().ToUpper() == "HISTORY")
            {
                SetActiveTab(btnHistoryTab);               
                ControlRedirect.Redirect(GrdChildContentPanel, Constants.UcHistory);
            }
        }

        private void SetActiveTab(Button btnName)
        {
            var brush = Application.Current.FindResource("ButtonActiveBackGround") as SolidColorBrush;
            ResetTab();
            btnName.Background = brush;
        }

        private void ResetTab()
        {
            var brush = Application.Current.FindResource("ButtonInActiveBackGround") as SolidColorBrush;
            btnconfigTab.Background = btnHistoryTab.Background = btnPrintTab.Background = brush;
        }

        private void _EvaluatePermissions()
        {
            if (!App.Permissions.Contains("CARDPRINTADMINVIEW"))
            {
                btnconfigTab.Visibility = Visibility.Collapsed;
            }
            else
            {
                btnconfigTab.Visibility = Visibility.Visible;
            }
        }
    }
}
