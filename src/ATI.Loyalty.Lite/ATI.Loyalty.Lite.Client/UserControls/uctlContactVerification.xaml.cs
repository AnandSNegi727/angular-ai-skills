using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlContactVerification.xaml
    /// </summary>
    public partial class uctlContactVerification : UserControl
    {
        private const string OKANDENROLL = "OK and Enroll";
        private const string OK = "OK";

        private uctlContactVerification Self;

        public string Source { get; set; }

        public uctlContactVerification()
        {
            Self = this;
            InitializeComponent();
            DialogTitleLabel.Text = Constants.ContactVerificationConstant.TITLE;
        }

        public void BindContactVerificationGrid()
        {
            List<ContactVerification> contactVerificationList = new List<ContactVerification>();
            if (!ClientManager.PlayerAddresses.IsNullOrEmpty()
                && ClientManager.PlayerAddresses.Any(p => !p.AddressType.IsNullOrEmpty()))
            {
                foreach (var address in ClientManager.PlayerAddresses)
                {
                    StringBuilder currentAddressBuilder = new StringBuilder();

                    if (!address.Address1.IsNullOrEmpty()) { currentAddressBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
                    if (!address.Address2.IsNullOrEmpty()) { currentAddressBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
                    if (!address.City.IsNullOrEmpty()) { currentAddressBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
                    if (!address.State.IsNullOrEmpty()) { currentAddressBuilder.Append($"{nameof(address.State)} - {address.State}").AppendLine(); }
                    if (!address.Country.IsNullOrEmpty()) { currentAddressBuilder.Append($"{nameof(address.Country)} - {address.Country}").AppendLine(); }
                    if (!address.ZipCode.IsNullOrEmpty()) { currentAddressBuilder.Append($"{nameof(address.ZipCode)} - {address.ZipCode}{address.ZipPlusFour}").AppendLine(); }

                    contactVerificationList.Add(new ContactVerification()
                    {
                        ReferenceID = address.ControlName,
                        Type = address.AddressType,
                        CurrentAddress = currentAddressBuilder.ToString(),
                        SuggestedAddress = currentAddressBuilder.ToString(), // TODO : will be removed after verification services integration 
                        Remarks = "Address1 Corrected. ", // TODO : will be removed after verification services integration 
                    });
                }
            }

            if (!ClientManager.PlayerEmails.IsNullOrEmpty()
                && ClientManager.PlayerEmails.Any(p => !p.EmailTypeDesc.IsNullOrEmpty()))
            {
                foreach (var email in ClientManager.PlayerEmails)
                {
                    contactVerificationList.Add(new ContactVerification()
                    {
                        ReferenceID = email.ControlName,
                        Type = email.EmailTypeDesc,
                        CurrentAddress = email.EmailAddress,
                        SuggestedAddress = email.EmailAddress, // TODO : will be removed after verification services integration 
                        Remarks = "Domain Corrected. ", // TODO : will be removed after verification services integration 
                    });
                }
            }
            ContactVerificationDataGrid.ItemsSource = contactVerificationList;
            if (Source.Equals(Constants.ContactVerificationConstant.ENROLL, StringComparison.CurrentCultureIgnoreCase))
            {
                OKandEnrollbutton.Content = OKANDENROLL;
            }
            else
            {
                OKandEnrollbutton.Content = OK;
            }

        }

        private void OKandEnrollbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Source.Equals(Constants.ContactVerificationConstant.ENROLL, StringComparison.CurrentCultureIgnoreCase))
                {
                    ((uctlEnrollPlayer)((Grid)Self.Parent).Parent).IgnoreAndSave();
                }
                else if (Source.Equals(Constants.ContactVerificationConstant.ADDRESS, StringComparison.CurrentCultureIgnoreCase))
                {
                    ((uctlUpdateContactInfoAddressPopup)((Grid)Self.Parent).Parent).IgnoreAndSave();
                }
                else if (Source.Equals(Constants.ContactVerificationConstant.EMAIL, StringComparison.CurrentCultureIgnoreCase))
                {
                    ((uctlUpdateContactInfoEmailPopup)((Grid)Self.Parent).Parent).IgnoreAndSave();
                }
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {nameof(uctlContactVerification)} {nameof(OKandEnrollbutton_Click)} -->" + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {nameof(uctlContactVerification)} {nameof(Cancel_Click)} -->" + ex.Message);
            }
        }
    }
}
