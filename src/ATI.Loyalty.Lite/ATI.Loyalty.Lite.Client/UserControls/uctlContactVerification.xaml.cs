using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ATI.EAPI.Entities.Verification;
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
            string remarks = string.Empty;

            if (!ClientManager.PlayerAddresses.IsNullOrEmpty()
                || !ClientManager.PlayerEmails.IsNullOrEmpty())
            {
                ClientManager.VerificationResponses = GetSugguestedContacts(GetVerificationQueryParams(ClientManager.PlayerAddresses, ClientManager.PlayerEmails));
            }

            List<ContactVerification> contactVerificationList = new List<ContactVerification>();
            if (!ClientManager.PlayerAddresses.IsNullOrEmpty()
                && ClientManager.PlayerAddresses.Any(p => !p.AddressType.IsNullOrEmpty()))
            {
                foreach (var address in ClientManager.PlayerAddresses)
                {
                    contactVerificationList.Add(new ContactVerification()
                    {
                        ReferenceID = address.ControlName,
                        Type = address.AddressType,
                        CurrentAddress = GetCurrentAddress(address).ToString(),
                        SuggestedAddress = GetSuggestedAddress(address.ControlName, ClientManager.VerificationResponses, out remarks).ToString(),
                        Remarks = remarks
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

        private static StringBuilder GetCurrentAddress(PlayerAddress address)
        {
            StringBuilder contactBuilder = new StringBuilder();

            if (!address.Address1.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
            if (!address.Address2.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
            if (!address.City.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
            if (!address.State.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.State)} - {address.State}").AppendLine(); }
            if (!address.Country.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Country)} - {address.Country}").AppendLine(); }
            if (!address.ZipCode.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.ZipCode)} - {address.ZipCode}{address.ZipPlusFour}").AppendLine(); }

            return contactBuilder;
        }

        private static StringBuilder GetSuggestedAddress(string controlName, List<VerificationResponse> verificationResponses, out string remarks)
        {
            remarks = string.Empty;
            StringBuilder contactBuilder = new StringBuilder();
            if (verificationResponses.IsNullOrEmpty()) return contactBuilder;
            var verifiedContact = verificationResponses.Count > 1 && !string.IsNullOrEmpty(controlName)
                ? verificationResponses.Where(v => v.RefrenceNumber.Contains(controlName))?.FirstOrDefault()
                : verificationResponses.FirstOrDefault();

            if (verifiedContact != null)
            {
                var address = verifiedContact.Address;
                if (!address.Address1.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
                if (!address.Address2.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
                if (!address.City.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
                if (!address.State.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.State)} - {address.State}").AppendLine(); }
                if (!address.Country.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Country)} - {address.Country}").AppendLine(); }
                if (!address.PostalCode.IsNullOrEmpty()) { contactBuilder.Append($"ZipCode - {address.PostalCode}").AppendLine(); }
                remarks = verifiedContact.ResultCode;
            }
            return contactBuilder;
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

        private List<VerificationQueryParams> GetVerificationQueryParams(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails)
        {
            List<VerificationQueryParams> verificationQueryParamslist = new List<VerificationQueryParams>();
            VerificationQueryParams verificationQueryParams;

            if (playerAddresses.Count > playerEmails.Count)
            {
                for (int i = 0; i < playerAddresses.Count; i++)
                {
                    verificationQueryParams = new VerificationQueryParams
                    {
                        Address = new Address()
                        {
                            Address1 = string.IsNullOrEmpty(playerAddresses[i].Address1) ? string.Empty : playerAddresses[i].Address1,
                            Address2 = string.IsNullOrEmpty(playerAddresses[i].Address2) ? string.Empty : playerAddresses[i].Address2,
                            City = string.IsNullOrEmpty(playerAddresses[i].City) ? string.Empty : playerAddresses[i].City,
                            State = string.IsNullOrEmpty(playerAddresses[i].State) ? string.Empty : playerAddresses[i].State,
                            Country = string.IsNullOrEmpty(playerAddresses[i].Country) ? string.Empty : playerAddresses[i].Country,
                            PostalCode = string.IsNullOrEmpty(playerAddresses[i].ZipCode) ? string.Empty : playerAddresses[i].ZipCode
                        },
                        Email = playerEmails.Count <= i ? null : playerEmails[i].EmailAddress
                    };
                    if (!(playerEmails.Count <= i))
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ControlName + "," + playerEmails[i].ControlName;
                    }
                    else
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ControlName;
                    }
                    verificationQueryParams.PropertyCode = ClientManager.CorpProp;
                    verificationQueryParamslist.Add(verificationQueryParams);
                }
            }
            else
            {
                for (int i = 0; i < playerEmails.Count; i++)
                {
                    verificationQueryParams = new VerificationQueryParams();
                    verificationQueryParams.Address = playerAddresses.Count <= i ? null : new EAPI.Entities.Verification.Address()
                    {
                        Address1 = string.IsNullOrEmpty(playerAddresses[i].Address1) ? string.Empty : playerAddresses[i].Address1,
                        Address2 = string.IsNullOrEmpty(playerAddresses[i].Address2) ? string.Empty : playerAddresses[i].Address2,
                        City = string.IsNullOrEmpty(playerAddresses[i].City) ? string.Empty : playerAddresses[i].City,
                        State = string.IsNullOrEmpty(playerAddresses[i].State) ? string.Empty : playerAddresses[i].State,
                        Country = string.IsNullOrEmpty(playerAddresses[i].Country) ? string.Empty : playerAddresses[i].Country,
                        PostalCode = string.IsNullOrEmpty(playerAddresses[i].ZipCode) ? string.Empty : playerAddresses[i].ZipCode
                    };
                    verificationQueryParams.Email = string.IsNullOrEmpty(playerEmails[i].EmailAddress) ? string.Empty : playerEmails[i].EmailAddress;
                    if (!(playerAddresses.Count <= i))
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ControlName + "," + playerEmails[i].ControlName;
                    }
                    else
                    {
                        verificationQueryParams.ReferenceNumber = playerEmails[i].ControlName;
                    }
                    verificationQueryParams.PropertyCode = ClientManager.CorpProp;
                    verificationQueryParamslist.Add(verificationQueryParams);
                }
            }

            return verificationQueryParamslist;
        }

        private List<VerificationResponse> GetSugguestedContacts(List<VerificationQueryParams> verificationQueryParams)
        {
            List<VerificationResponse> verificationResponseList = new List<VerificationResponse>();
            try
            {
                foreach (var verificationQueryParam in verificationQueryParams)
                {
                    ClientManager clientManager = new ClientManager();
                    VerificationResponse verificationResponse = clientManager.VerifyContactInformation(verificationQueryParam);
                    if (verificationResponse != null)
                    {
                        verificationResponseList.Add(verificationResponse);
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {nameof(uctlContactVerification)} {nameof(GetSugguestedContacts)} -->" + ex.Message);
            }
            return verificationResponseList;
        }
    }
}
