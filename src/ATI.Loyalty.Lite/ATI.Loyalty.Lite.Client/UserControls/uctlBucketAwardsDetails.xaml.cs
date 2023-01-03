using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlBucketAwardsDetails.xaml
    /// </summary>
    public partial class uctlBucketAwardsDetails : UserControl
    {
        ClientManager clientmanger = new ClientManager();
        public uctlBucketAwardsDetails()
        {
            InitializeComponent();
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwardsDetails CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {



        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlBucketAwardsDetails.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwardsDetails UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            if (this.Visibility != Visibility.Visible)
                return;

            DialogTitleLabel.Text = string.Format("{0}, {1}  {2}", ClientManager.AccountDetails.LastName, ClientManager.AccountDetails.FirstName, ClientManager.AccountDetails.UniversalId);
            List<BucketAwardDetail> objBucketAwardDetails = clientmanger.GetPlayerBucketAwardsByID(ClientManager.CurrentSelectedAwardId, null);
            if ((objBucketAwardDetails != null) && (objBucketAwardDetails.Count > 0))
            {

                txtAwardName.Text = string.IsNullOrEmpty(objBucketAwardDetails[0].AwardName) ? string.Empty : objBucketAwardDetails[0].AwardName;
                txtStartDate.Text = objBucketAwardDetails[0].StartDate.HasValue ? objBucketAwardDetails[0].StartDate.Value.ToString() : string.Empty;
                txtIssueAmount.Text = objBucketAwardDetails[0].IssuedAmount.HasValue ? clientmanger.GetFormatedBalance(objBucketAwardDetails[0].IssuedAmount.Value, ClientManager.CurrentSelectedBucketViewName) : string.Empty;
                txtRedeemedAmount.Text = objBucketAwardDetails[0].RedeemedAmount.HasValue ? clientmanger.GetFormatedBalance(objBucketAwardDetails[0].RedeemedAmount.Value, ClientManager.CurrentSelectedBucketViewName) : string.Empty;
                txtEndDate.Text = objBucketAwardDetails[0].EndDate.HasValue ? objBucketAwardDetails[0].EndDate.Value.ToString() : string.Empty;
                txtStatus.Text = string.IsNullOrEmpty(objBucketAwardDetails[0].Status) ? string.Empty : objBucketAwardDetails[0].Status;
                txtUserID.Text = string.IsNullOrEmpty(objBucketAwardDetails[0].UserID) ? string.Empty : objBucketAwardDetails[0].UserID;
                txtRedeemedDate.Text = objBucketAwardDetails[0].RedeemedDated.HasValue ? Convert.ToDateTime(objBucketAwardDetails[0].RedeemedDated.Value.ToString()).ToString() : string.Empty;
                txtVoidedDate.Text = objBucketAwardDetails[0].VoidedDate.HasValue ? Convert.ToDateTime(objBucketAwardDetails[0].VoidedDate.Value.ToString()).ToString() : string.Empty;
                txtMemo.Text = string.IsNullOrEmpty(objBucketAwardDetails[0].Memo) ? string.Empty : objBucketAwardDetails[0].Memo;
                txtAvailableAmount.Text = objBucketAwardDetails[0].AvailableAmount.HasValue ? clientmanger.GetFormatedBalance(objBucketAwardDetails[0].AvailableAmount.Value, ClientManager.CurrentSelectedBucketViewName) : string.Empty;
                txtRedeemedProperty.Text = string.IsNullOrEmpty(objBucketAwardDetails[0].RedeemedProperty) ? string.Empty : objBucketAwardDetails[0].RedeemedProperty;
                txtLocation.Text = string.IsNullOrEmpty(objBucketAwardDetails[0].RedeemedLocation) ? string.Empty : objBucketAwardDetails[0].RedeemedLocation;
                txtPrivate.Text = ClientManager.CurrentSelectedPrivateAward;
                txtDisclaimer.Text = ""; //string.IsNullOrEmpty(objBucketAwardDetails[0].Disclaimer) ? string.Empty : objBucketAwardDetails[0].Disclaimer;
                var lstProperty = new List<String>();
                string properties = string.IsNullOrEmpty(objBucketAwardDetails[0].Properties) ? string.Empty : objBucketAwardDetails[0].Properties;
                string[] prp = properties.Split(',').Distinct().ToArray();
                foreach (var item in prp)
                {
                    lstProperty.Add(item);
                }
                lstProperties.ItemsSource = lstProperty;
            }
            ClientManager.logEvent(LogLevel.INFO, "uctlBucketAwardsDetails.xaml loaded.");
        }

        private void LblClose_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwardsDetails CloseButton_Click -->" + ex.Message);
            }
        }
    }
}
