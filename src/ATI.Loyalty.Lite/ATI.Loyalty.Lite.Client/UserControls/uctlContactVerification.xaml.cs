using ATI.EAPI.Entities.Verification;
using ATI.EAPI.Entities.Verification.Constants;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlContactVerification.xaml
    /// </summary>
    public partial class uctlContactVerification : UserControl
    {
        private const string OKANDENROLL = "OK and Enroll";
        private const string OKANDUPDATE = "OK and Update";
        private const string EMAIL_CONTROL_NAME = "uctlPlayerEmail";
        private const string EMAIL_CONTROL_SHORT_NAME = "E";
        private const string ADDRESS_CONTROL_NAME = "uctlPlayerAddress";
        private const string ADDRESS_CONTROL_SHORT_NAME = "A";

        private uctlContactVerification Self;

        ClientManager clientManager = new ClientManager();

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
                        Remarks = remarks,
                        ResultCode = GetResultCode(address.ControlName, ClientManager.VerificationResponses)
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
                        SuggestedAddress = GetSuggestedEmail(email.ControlName, ClientManager.VerificationResponses, out remarks),
                        Remarks = remarks,
                        ResultCode = GetResultCode(email.ControlName, ClientManager.VerificationResponses)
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
                OKandEnrollbutton.Content = OKANDUPDATE;
            }
        }

        private string GetSuggestedEmail(string controlName, List<VerificationResponse> verificationResponses, out string remarks)
        {
            remarks = string.Empty;
            if (!string.IsNullOrWhiteSpace(controlName))
                controlName = controlName.Replace(EMAIL_CONTROL_NAME, EMAIL_CONTROL_SHORT_NAME);

            string verifiedEmail = string.Empty;
            if (verificationResponses.IsNullOrEmpty()) return verifiedEmail;
            var verifiedContact = verificationResponses.Count > 1 && !string.IsNullOrEmpty(controlName)
                ? verificationResponses.Where(v => v.RefrenceNumber.Contains(controlName))?.FirstOrDefault()
                : verificationResponses.FirstOrDefault();

            if (verifiedContact != null
                && !string.IsNullOrWhiteSpace(verifiedContact.Email))
            {
                var errorCodes = verifiedContact.ResultCode.Split(',')?.Where(v => v.StartsWith(EMAIL_CONTROL_SHORT_NAME))?.ToList();
                verifiedEmail = verifiedContact.Email;
                remarks = GetRemarks(string.Join(",", errorCodes));
            }
            return verifiedEmail;
        }

        private static StringBuilder GetCurrentAddress(PlayerAddress address)
        {
            StringBuilder contactBuilder = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(address.Address1)) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.Address2)) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.City)) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.State)) { contactBuilder.Append($"{nameof(address.State)} - {address.State}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.Country)) { contactBuilder.Append($"{nameof(address.Country)} - {address.Country}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.ZipCode)) { contactBuilder.Append($"{nameof(address.ZipCode)} - {address.ZipCode}-{address.ZipPlusFour}").AppendLine(); }

            return contactBuilder;
        }

        private static StringBuilder GetSuggestedAddress(string controlName, List<VerificationResponse> verificationResponses, out string remarks)
        {
            remarks = string.Empty;
            if (!string.IsNullOrWhiteSpace(controlName))
                controlName = controlName.Replace(ADDRESS_CONTROL_NAME, ADDRESS_CONTROL_SHORT_NAME);

            StringBuilder contactBuilder = new StringBuilder();
            if (verificationResponses.IsNullOrEmpty()) return contactBuilder;
            var verifiedContact = verificationResponses.Count > 1 && !string.IsNullOrEmpty(controlName)
                ? verificationResponses.Where(v => v.RefrenceNumber.Contains(controlName))?.FirstOrDefault()
                : verificationResponses.FirstOrDefault();

            if (verifiedContact != null)
            {
                var errorCodes = verifiedContact.ResultCode.Split(',')?.Where(v => v.StartsWith(ADDRESS_CONTROL_SHORT_NAME))?.ToList();
                var address = verifiedContact.Address;
                if (!string.IsNullOrWhiteSpace(address.Address1)) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
                if (!string.IsNullOrWhiteSpace(address.Address2)) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
                if (!string.IsNullOrWhiteSpace(address.City)) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
                if (!string.IsNullOrWhiteSpace(address.StateFullName)) { contactBuilder.Append($"{nameof(address.State)} - {address.StateFullName}").AppendLine(); }
                if (!string.IsNullOrWhiteSpace(address.Country)) { contactBuilder.Append($"{nameof(address.Country)} - {address.Country}").AppendLine(); }
                if (!string.IsNullOrWhiteSpace(address.PostalCode)) { contactBuilder.Append($"ZipCode - {address.PostalCode}").AppendLine(); }
                remarks = GetRemarks(string.Join(",", errorCodes));
            }
            return contactBuilder;
        }

        private static string GetRemarks(string resultCode)
        {
            StringBuilder remarkBuilder = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(resultCode))
            {
                var remarksCodeList = resultCode.Split(',').ToList();
                foreach (var code in remarksCodeList)
                {
                    var message = VerificationErrorCode.LoyaltyResultCodeMessages.Where(x => x.Key.Equals(code)).FirstOrDefault().Value;
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        remarkBuilder.Append(message).AppendLine();
                    }
                }
            }
            return remarkBuilder.ToString();
        }

        private static string GetResultCode(string controlName, List<VerificationResponse> verificationResponses)
        {
            string resultCode = string.Empty;
            string searchTerm = string.Empty;
            if (controlName != null)
            {
                searchTerm = controlName.StartsWith(ADDRESS_CONTROL_NAME) ? ADDRESS_CONTROL_SHORT_NAME : EMAIL_CONTROL_SHORT_NAME;
            }
            if (!verificationResponses.IsNullOrEmpty())
            {
                var verifiedContact = verificationResponses.Count > 1 && !string.IsNullOrEmpty(controlName)
                ? verificationResponses.Where(v => v.RefrenceNumber.Contains(controlName))?.FirstOrDefault()
                : verificationResponses.FirstOrDefault();

                if (verifiedContact != null)
                {
                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        var errorCodes = verifiedContact.ResultCode.Split(',')?.Where(v => v.StartsWith(searchTerm))?.ToList();
                        resultCode = string.Join(",", errorCodes);
                    }
                    else
                    {
                        return verifiedContact.ResultCode;
                    }
                }
            }
            return resultCode;
        }

        private void OKandEnrollbutton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var suggestedContacts = (List<ContactVerification>)ContactVerificationDataGrid.ItemsSource;
                var verifiedAddress = new List<PlayerAddress>();
                var verifiedEmails = new List<PlayerEmail>();

                if (Source.Equals(Constants.ContactVerificationConstant.ENROLL, StringComparison.CurrentCultureIgnoreCase)
                    || Source.Equals(Constants.ContactVerificationConstant.EDITPATRON, StringComparison.CurrentCultureIgnoreCase))
                {
                    verifiedAddress = new List<PlayerAddress>();
                    if (!suggestedContacts.IsNullOrEmpty())
                    {
                        var suggestedAddress = suggestedContacts.Where(s => s.ReferenceID.StartsWith(ADDRESS_CONTROL_NAME)).ToList();
                        var suggestedEmail = suggestedContacts.Where(s => s.ReferenceID.StartsWith(EMAIL_CONTROL_NAME)).ToList();
                        if (!suggestedAddress.IsNullOrEmpty())
                        {
                            foreach (var addr in suggestedAddress)
                            {
                                verifiedAddress.AddRange(GetVerifiedAddresses(addr.ReferenceID, addr.IsSelected));
                            }
                        }

                        if (!suggestedEmail.IsNullOrEmpty())
                        {
                            foreach (var email in suggestedEmail)
                            {
                                verifiedEmails.AddRange(GetVerifiedEmail(email.ReferenceID, email.IsSelected));
                            }
                        }

                        ((uctlEnrollPlayer)((Grid)Self.Parent).Parent).IgnoreAndSave(verifiedAddress, verifiedEmails);
                    }
                }
                else if (Source.Equals(Constants.ContactVerificationConstant.ADDRESS, StringComparison.CurrentCultureIgnoreCase))
                {
                    #region " Address "

                    verifiedAddress = new List<PlayerAddress>();
                    if (!suggestedContacts.IsNullOrEmpty()
                        && suggestedContacts.Any(s => s.IsSelected))
                    {
                        verifiedAddress.AddRange(GetVerifiedAddresses(string.Empty, true));
                        ((uctlUpdateContactInfoAddressPopup)((Grid)Self.Parent).Parent).IgnoreAndSave(verifiedAddress.FirstOrDefault(), (byte)ContactVerificationStatusEnum.VERIFIED);
                    }
                    else if (!suggestedContacts.IsNullOrEmpty()
                      && suggestedContacts.Any(s => !s.IsSelected))
                    {
                        ((uctlUpdateContactInfoAddressPopup)((Grid)Self.Parent).Parent).IgnoreAndSave(verifiedAddress.FirstOrDefault(), (byte)ContactVerificationStatusEnum.IGNORED);
                    }
                    else
                    {
                        ((uctlUpdateContactInfoAddressPopup)((Grid)Self.Parent).Parent).IgnoreAndSave(contactVerificationStatusID: (byte)ContactVerificationStatusEnum.NOTVERIFIED);
                    }

                    #endregion
                }
                else if (Source.Equals(Constants.ContactVerificationConstant.EMAIL, StringComparison.CurrentCultureIgnoreCase))
                {
                    #region " Email "

                    verifiedEmails = new List<PlayerEmail>();

                    if (!suggestedContacts.IsNullOrEmpty()
                        && suggestedContacts.Any(s => s.IsSelected))
                    {
                        verifiedEmails.AddRange(GetVerifiedEmail(string.Empty, true));
                        ((uctlUpdateContactInfoEmailPopup)((Grid)Self.Parent).Parent).IgnoreAndSave(verifiedEmails.FirstOrDefault(), (byte)ContactVerificationStatusEnum.VERIFIED);
                    }
                    else if (!suggestedContacts.IsNullOrEmpty()
                      && suggestedContacts.Any(s => !s.IsSelected))
                    {
                        ((uctlUpdateContactInfoEmailPopup)((Grid)Self.Parent).Parent).IgnoreAndSave(verifiedEmails.FirstOrDefault(), (byte)ContactVerificationStatusEnum.IGNORED);
                    }
                    else
                    {
                        ((uctlUpdateContactInfoEmailPopup)((Grid)Self.Parent).Parent).IgnoreAndSave(contactVerificationStatusID: (byte)ContactVerificationStatusEnum.NOTVERIFIED);
                    }

                    #endregion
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
                        verificationQueryParams.ReferenceNumber =
                            playerAddresses[i].ControlName.Replace(ADDRESS_CONTROL_NAME, ADDRESS_CONTROL_SHORT_NAME)
                            + "," + playerEmails[i].ControlName.Replace(EMAIL_CONTROL_NAME, EMAIL_CONTROL_SHORT_NAME);
                    }
                    else
                    {
                        if (playerAddresses[i].ControlName != null)
                        {
                            verificationQueryParams.ReferenceNumber = playerAddresses[i].ControlName.Replace(ADDRESS_CONTROL_NAME, ADDRESS_CONTROL_SHORT_NAME);
                        }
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
                        Address1 = string.IsNullOrWhiteSpace(playerAddresses[i].Address1) ? string.Empty : playerAddresses[i].Address1,
                        Address2 = string.IsNullOrWhiteSpace(playerAddresses[i].Address2) ? string.Empty : playerAddresses[i].Address2,
                        City = string.IsNullOrWhiteSpace(playerAddresses[i].City) ? string.Empty : playerAddresses[i].City,
                        State = string.IsNullOrWhiteSpace(playerAddresses[i].State) ? string.Empty : playerAddresses[i].State,
                        Country = string.IsNullOrWhiteSpace(playerAddresses[i].Country) ? string.Empty : playerAddresses[i].Country,
                        PostalCode = string.IsNullOrWhiteSpace(playerAddresses[i].ZipCode) ? string.Empty : playerAddresses[i].ZipCode
                    };
                    verificationQueryParams.Email = string.IsNullOrWhiteSpace(playerEmails[i].EmailAddress) ? string.Empty : playerEmails[i].EmailAddress;
                    if (!(playerAddresses.Count <= i))
                    {
                        verificationQueryParams.ReferenceNumber =
                            playerAddresses[i].ControlName.Replace(ADDRESS_CONTROL_NAME, ADDRESS_CONTROL_SHORT_NAME)
                            + "," + playerEmails[i].ControlName.Replace(EMAIL_CONTROL_NAME, EMAIL_CONTROL_SHORT_NAME);
                    }
                    else
                    {
                        if (playerEmails[i].ControlName != null)
                        {
                            verificationQueryParams.ReferenceNumber = playerEmails[i].ControlName.Replace(EMAIL_CONTROL_NAME, EMAIL_CONTROL_SHORT_NAME);
                        }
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
                    verificationQueryParam.Address = verificationQueryParam.Address == null ? new Address() : verificationQueryParam.Address;
                    ClientManager clientManager = new ClientManager();
                    try
                    {
                        VerificationResponse verificationResponse = clientManager.VerifyContactInformation(verificationQueryParam);
                        if (verificationResponse != null)
                        {
                            verificationResponseList.Add(verificationResponse);
                        }
                    }
                    catch (Exception)
                    {
                        // TODO : need to handled with proper message
                        VerificationResponse response = new VerificationResponse()
                        {
                            ResultCode = "1001",
                            RefrenceNumber = verificationQueryParam.ReferenceNumber
                        };
                        verificationResponseList.Add(response);
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {nameof(uctlContactVerification)} {nameof(GetSugguestedContacts)} -->" + ex.Message);
            }
            return verificationResponseList;
        }

        private List<PlayerAddress> GetVerifiedAddresses(string referenceId, bool isSelected)
        {
            var controlName = referenceId;
            var address = new List<PlayerAddress>();
            if (!string.IsNullOrWhiteSpace(referenceId))
                referenceId = referenceId.Replace(ADDRESS_CONTROL_NAME, ADDRESS_CONTROL_SHORT_NAME);

            var apiResponses = ClientManager.VerificationResponses.Where(r => r.RefrenceNumber.Contains(referenceId)).ToList();


            if (!apiResponses.IsNullOrEmpty() && isSelected)
            {
                foreach (var response in apiResponses)
                {
                    address.Add(new PlayerAddress()
                    {
                        Address1 = response.Address.Address1,
                        Address2 = response.Address.Address2,
                        City = response.Address.City,
                        State = response.Address.StateFullName,
                        StateCodeID = GetState(response.Address.StateFullName)?.StateCodeId,
                        Country = response.Address.Country,
                        CountryCodeID = GetCountry(response.Address.Country).CountryCodeID,
                        ZipCode = response.Address.PostalCode,
                        ControlName = controlName,
                        ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.VERIFIED
                    });
                }
            }
            else if (!apiResponses.IsNullOrEmpty() && !isSelected)
            {
                address.Add(new PlayerAddress()
                {
                    ControlName = controlName,
                    ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.IGNORED
                });
            }
            else
            {
                address.Add(new PlayerAddress()
                {
                    ControlName = controlName,
                    ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.NOTVERIFIED
                });
            }

            return address;
        }

        private List<PlayerEmail> GetVerifiedEmail(string referenceId, bool isSelected)
        {
            var controlName = referenceId;
            if (!string.IsNullOrWhiteSpace(referenceId))
                referenceId = referenceId.Replace(EMAIL_CONTROL_NAME, EMAIL_CONTROL_SHORT_NAME);

            var verifiedEmails = ClientManager.VerificationResponses.FirstOrDefault(r => r.RefrenceNumber.Contains(referenceId));
            var playerEmails = new List<PlayerEmail>();

            if (isSelected && verifiedEmails != null)
            {
                playerEmails.Add(new PlayerEmail()
                {
                    EmailAddress = verifiedEmails.Email,
                    ControlName = controlName,
                    ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.VERIFIED
                });
            }
            else if (!isSelected && verifiedEmails != null)
            {
                playerEmails.Add(new PlayerEmail()
                {
                    ControlName = controlName,
                    ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.IGNORED
                });
            }
            else
            {
                playerEmails.Add(new PlayerEmail()
                {
                    ControlName = controlName,
                    ContactVerificationStatusID = (byte)ContactVerificationStatusEnum.NOTVERIFIED
                });
            }
            return playerEmails;
        }

        private CountryCode GetCountry(string countryName)
        {
            CountryCode countryCode = new CountryCode();
            var countries = clientManager.GetCountryCodeList(ClientManager.PropertyID, null);
            if (!countries.IsNullOrEmpty())
            {
                countryCode = countries.Where(c => c.CountryName.Equals(countryName))?.FirstOrDefault();
            }
            return countryCode;
        }

        private StateCodeList GetState(string stateName)
        {
            StateCodeList stateCode = new StateCodeList();
            var stateCodes = clientManager.GetStateCodeList();
            if (!stateCodes.IsNullOrEmpty())
            {
                stateCode = stateCodes.Where(c => c.StateCodeDesc.Equals(stateName))?.FirstOrDefault();
            }
            return stateCode;
        }
    }
}
