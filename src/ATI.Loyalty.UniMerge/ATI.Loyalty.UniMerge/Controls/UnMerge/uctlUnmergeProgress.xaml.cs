using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace UniMerge.Controls.UnMerge
{
    /// <summary>
    /// Interaction logic for uctlUnmergeScreen.xaml
    /// </summary>
    public partial class uctlUnmergeProgress : UserControl
    {
        #region Private Variables
        private IUniMergeWebService _serviceClient = null;
        #endregion
        public uctlUnmergeProgress()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            App.SingleMerge.CurrentStep = 4;
            this.DataContext = App.SingleMerge;
            lblSurvivorMessage.Visibility = Visibility.Visible;
            lblVictimMessage.Visibility = Visibility.Visible;
            lblVictimMessage.Content = lblSurvivorMessage.Content = Constants.UniversalUnMergeRunning;
            LbVictimLastPlayedInfo.Visibility = Visibility.Hidden;
            LbSurvivorLastPlayedInfo.Visibility = Visibility.Hidden;
            PerformUniversalUnMerge();
            lblVictimMessage.Content = lblSurvivorMessage.Content = Constants.MsgUniversalUnMergeOnly;
        }

        private void BtnAction_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            MergeUtlity.Redirect(this, Constants.UcHome);
        }

        private void PerformUniversalUnMerge()
        {
            var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
            LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Loading Universe Merge Control");

            var progress = new uctlUniverseUnMerge(mergeDetail.MergeEnquirySessionId, mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.VictimPlayer.PlayerId, _serviceClient.GetUniversalPropertyId(), 0);
            Application app = Application.Current;
            progress.Owner = app.MainWindow;
            progress.ShowDialog();

            BtnAction.Content = Constants.BtnTextSendReport;
            BtnAction.Visibility = Visibility.Collapsed;

            BtnCancel.Content = Constants.BtnTextDone;
        }

    }
}
