using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlOfferDetails.xaml
    /// </summary>
    public partial class uctlPlayerOfferDetails : UserControl
    {
        ClientManager clientmanger = new ClientManager();

        public uctlPlayerOfferDetails()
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOfferDetails CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {



        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlOfferDetails.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOfferDetails UserControl_Unloaded -->" + ex.Message);
            }
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            if (this.Visibility != Visibility.Visible)
                return;

            DialogTitleLabel.Text = string.Format("{0} {1}{2} Offers                    {3}", ClientManager.AccountDetails.Title, ClientManager.AccountDetails.FirstName, ClientManager.AccountDetails.LastName, ClientManager.AccountDetails.UniversalId);
            Offer objOfferDetails = clientmanger.GetOfferDetails(ClientManager.CurrentSelectedOfferMasterId, ClientManager.CurrentSelectedPlayerOfferId);

            txtOfferName.Text = string.IsNullOrEmpty(objOfferDetails.OfferName) ? string.Empty : objOfferDetails.OfferName;
            txtOfferStartDate.Text = objOfferDetails.OfferStartDate.HasValue ? objOfferDetails.OfferStartDate.Value.ToString() : string.Empty;
            txtIssueAmount.Text = objOfferDetails.IssuedAmount.HasValue ? objOfferDetails.IssuedAmountPresentation : string.Empty;
            txtRedeemedAmount.Text = objOfferDetails.RedemptionAmount.HasValue ? objOfferDetails.RedemptionAmountPresentation : string.Empty;
            txtExpiration.Text = objOfferDetails.ExpirationDateTimeOffSet.HasValue ? Convert.ToDateTime(Convert.ToString(objOfferDetails.ExpirationDateTimeOffSet).Replace(" +00:00", "")).ToString() : string.Empty;
            txtStatus.Text = string.IsNullOrEmpty(objOfferDetails.Status) ? string.Empty : objOfferDetails.Status;
            txtUserID.Text = string.IsNullOrEmpty(objOfferDetails.UserID) ? string.Empty : objOfferDetails.UserID;
            txtRedeemedDate.Text = ATI.Loyalty.Lite.Client.BusinessLogics.CommonBusiness.ConvertToLocalDateTime(objOfferDetails.RedeemedDate);
            txtVoidedDate.Text = ATI.Loyalty.Lite.Client.BusinessLogics.CommonBusiness.ConvertToLocalDateTime(objOfferDetails.VoidedDate);
            txtMemo.Text = string.IsNullOrEmpty(objOfferDetails.Memo) ? string.Empty : objOfferDetails.Memo;
            txtAvailableAmount.Text = objOfferDetails.AvailableAmount.HasValue ? objOfferDetails.AvailableAmountPresentation : string.Empty;
            txtCampaignName.Text = string.IsNullOrEmpty(objOfferDetails.CampaignName) ? string.Empty : objOfferDetails.CampaignName;
            txtSegmentName.Text = string.IsNullOrEmpty(objOfferDetails.SegmentName) ? string.Empty : objOfferDetails.SegmentName;
            txtRedeemedProperty.Text = string.IsNullOrEmpty(objOfferDetails.RedeemedProperty) ? string.Empty : objOfferDetails.RedeemedProperty;
            txtLocation.Text = string.IsNullOrEmpty(objOfferDetails.Location) ? string.Empty : objOfferDetails.Location;
            txtPrivate.Text = objOfferDetails.PrivateOffer;
            lblPrivate.Text = ATI.Loyalty.Lite.Client.Resources.Resource.PrivateOfferLabel;
            txtDisclaimer.Text = string.IsNullOrEmpty(objOfferDetails.Disclaimer) ? string.Empty : objOfferDetails.Disclaimer;
            var lstProperty = new List<String>();
            string properties = string.IsNullOrEmpty(objOfferDetails.PropertyName) ? string.Empty : objOfferDetails.PropertyName;
            string[] prp = properties.Split(',').Distinct().ToArray();
            foreach (var item in prp)
            {
                lstProperty.Add(item);
            }
            lstProperties.ItemsSource = lstProperty;
            ClientManager.logEvent(LogLevel.INFO, "uctlOfferDetails.xaml loaded.");
        }

        private void LblClose_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlOfferDetails CloseButton_Click -->" + ex.Message);
            }
        }

    }
}
