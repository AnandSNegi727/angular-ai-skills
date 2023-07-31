using ATI.EAPI.Entities.Verification;
using ATI.EAPI.Entities.Verification.Constants;
using ATI.Loyalty.Common.Shared.BusinessObjects;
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
        private const string GENERIC_ERROR_CODE = "G";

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
            string errorCode = string.Empty;
            bool isSelected = false;

            if (!ClientManager.PlayerAddresses.IsNullOrEmpty()
                || !ClientManager.PlayerEmails.IsNullOrEmpty())
            {
                ClientManager.ContactVerificationResponses = clientManager.GetSugguestedContactsFromAPI(GetVerificationQueryParams(ClientManager.PlayerAddresses, ClientManager.PlayerEmails));
            }

            List<ContactVerification> contactVerificationList = new List<ContactVerification>();
            if (!ClientManager.PlayerAddresses.IsNullOrEmpty()
                && ClientManager.PlayerAddresses.Any(p => !p.AddressType.IsNullOrEmpty() && !(string.IsNullOrWhiteSpace(p.Address1) && string.IsNullOrWhiteSpace(p.Address2))))
            {
                foreach (var address in ClientManager.PlayerAddresses)
                {
                    var contactVerification = new ContactVerification()
                    {
                        ReferenceID = address.ControlName,
                        Type = address.AddressType,
                        CurrentAddress = GetCurrentAddress(address).ToString(),
                        SuggestedAddress = GetSuggestedAddress(address.ControlName, out remarks, out errorCode, out isSelected).ToString(),
                        Remarks = remarks,
                        ResultCode = errorCode,
                        IsSelected = isSelected
                    };
                    if (!(errorCode.Contains(VerificationErrorCode.NonSupportedCountry) && ClientManager.PlayerEmails.IsNullOrEmpty()))
                    {
                        contactVerificationList.Add(contactVerification);
                    }                    
                }
            }

            if (!ClientManager.PlayerEmails.IsNullOrEmpty()
                && ClientManager.PlayerEmails.Any(p => !p.EmailTypeDesc.IsNullOrEmpty()))
            {
                remarks = errorCode = string.Empty;
                foreach (var email in ClientManager.PlayerEmails)
                {
                    contactVerificationList.Add(new ContactVerification()
                    {
                        ReferenceID = email.ControlName,
                        Type = email.EmailTypeDesc,
                        CurrentAddress = email.EmailAddress,
                        SuggestedAddress = GetSuggestedEmail(email.ControlName, out remarks, out errorCode, out isSelected),
                        Remarks = remarks,
                        ResultCode = errorCode,
                        IsSelected = isSelected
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

        private string GetSuggestedEmail(string controlName, out string remarks, out string resultCode, out bool isSelected)
        {
            isSelected = false;
            string verifiedEmail = string.Empty;
            remarks = resultCode = string.Empty;
            if (ClientManager.ContactVerificationResponses.IsNullOrEmpty()) return verifiedEmail;

            if (!string.IsNullOrWhiteSpace(controlName)) controlName = controlName.Replace(EMAIL_CONTROL_NAME, EMAIL_CONTROL_SHORT_NAME);

            var verifiedContactResponse = ClientManager.ContactVerificationResponses.Count > 1 && !string.IsNullOrEmpty(controlName)
                                           ? ClientManager.ContactVerificationResponses.FirstOrDefault(v => v.VerificationResponse.RefrenceNumber.Contains(controlName))
                                           : ClientManager.ContactVerificationResponses.FirstOrDefault();
            if (verifiedContactResponse != null)
            {
                ProcessResponseMessageAndRemark(out remarks, out resultCode, ref isSelected, ref verifiedEmail, verifiedContactResponse);
            }
            return verifiedEmail;
        }

        private void ProcessResponseMessageAndRemark(out string remarks, out string resultCode, ref bool isSelected, ref string verifiedEmail, ContactVerificationResponse verifiedContactResponse)
        {
            if (verifiedContactResponse.Success
                                && !string.IsNullOrWhiteSpace(verifiedContactResponse.VerificationResponse.Email))
            {
                List<string> errorCodes = GetResultCode(verifiedContactResponse.VerificationResponse, EMAIL_CONTROL_SHORT_NAME);
                if (errorCodes.Any(e => e.Equals(VerificationErrorCode.EmailError)))
                {
                    errorCodes = errorCodes.Where(e => e.Equals(VerificationErrorCode.EmailError)).ToList();
                    remarks = GetRemarks(string.Join(",", errorCodes));
                    resultCode = string.Join(",", errorCodes);
                    verifiedEmail = string.Empty;
                }
                else
                {
                    verifiedEmail = verifiedContactResponse.VerificationResponse.Email;
                    remarks = GetRemarks(string.Join(",", errorCodes));
                    resultCode = string.Join(",", errorCodes);
                    isSelected = CheckBoxSelection(errorCodes);
                }
            }
            else
            {
                resultCode = verifiedContactResponse.ErrorCode;
                remarks = verifiedContactResponse.ErrorMessage;
            }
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

        private StringBuilder GetSuggestedAddress(string controlName, out string remarks, out string resultCode, out bool isSelected)
        {
            isSelected = false;
            remarks = resultCode = string.Empty;
            StringBuilder contactBuilder = new StringBuilder();
            if (ClientManager.ContactVerificationResponses.IsNullOrEmpty()) return contactBuilder;

            if (!string.IsNullOrWhiteSpace(controlName))
                controlName = controlName.Replace(ADDRESS_CONTROL_NAME, ADDRESS_CONTROL_SHORT_NAME);

            var verifiedContactResponse = ClientManager.ContactVerificationResponses.Count > 1 && !string.IsNullOrEmpty(controlName)
                ? ClientManager.ContactVerificationResponses.Where(v => v.VerificationResponse.RefrenceNumber.Contains(controlName))?.FirstOrDefault()
                : ClientManager.ContactVerificationResponses.FirstOrDefault();
            if (verifiedContactResponse != null)
            {
                ProcessAddressResponseAndRemark(ref remarks, ref resultCode, ref isSelected, ref contactBuilder, verifiedContactResponse);
            }
            return contactBuilder;
        }

        private void ProcessAddressResponseAndRemark(ref string remarks, ref string resultCode, ref bool isSelected, ref StringBuilder contactBuilder, ContactVerificationResponse verifiedContactResponse)
        {
            if (verifiedContactResponse.Success)
            {
                var verifiedContact = verifiedContactResponse?.VerificationResponse;
                if (verifiedContact != null)
                {
                    List<string> errorCodes = GetResultCode(verifiedContact, ADDRESS_CONTROL_SHORT_NAME);
                    if (errorCodes.Any(e => e.Equals(VerificationErrorCode.InvalidAddress)))
                    {
                        contactBuilder = new StringBuilder();
                        errorCodes = errorCodes.Where(e => e.Equals(VerificationErrorCode.InvalidAddress)).ToList();

                        remarks = GetRemarks(string.Join(",", errorCodes));
                        resultCode = string.Join(",", errorCodes);
                    }
                    else
                    {
                        var address = verifiedContact.Address;
                        if (address != null)
                        {
                            if (!string.IsNullOrWhiteSpace(address.Address1)) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
                            if (!string.IsNullOrWhiteSpace(address.Address2)) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
                            if (!string.IsNullOrWhiteSpace(address.City)) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
                            if (!string.IsNullOrWhiteSpace(address.StateFullName)) { contactBuilder.Append($"{nameof(address.State)} - {address.StateFullName}").AppendLine(); }
                            if (!string.IsNullOrWhiteSpace(address.Country)) { contactBuilder.Append($"{nameof(address.Country)} - {GetCountry(address.Country).CountryName}").AppendLine(); }
                            if (!string.IsNullOrWhiteSpace(address.PostalCode)) { contactBuilder.Append($"ZipCode - {address.PostalCode}").AppendLine(); }
                        }
                    }

                    remarks = GetRemarks(string.Join(",", errorCodes));
                    resultCode = string.Join(",", errorCodes);
                    isSelected = CheckBoxSelection(errorCodes);
                }
            }
            else
            {
                remarks = verifiedContactResponse.ErrorMessage;
                resultCode = verifiedContactResponse.ErrorCode;
            }
        }

        private static List<string> GetResultCode(VerificationResponse verifiedContact, string controlName)
        {
            var errorCodes = verifiedContact.ResultCode.Split(',').ToList().Distinct();
            if (errorCodes.Any(a => a.StartsWith(GENERIC_ERROR_CODE)))
            {
                errorCodes = errorCodes.Where(a => a.StartsWith(GENERIC_ERROR_CODE)).ToList();
            }
            else if (!string.IsNullOrWhiteSpace(controlName) && errorCodes.Any(a => a.StartsWith(controlName)))
            {
                errorCodes = errorCodes?.Where(v => v.StartsWith(controlName))?.ToList();
            }
            return errorCodes.ToList();
        }

        private static string GetRemarks(string resultCode)
        {
            StringBuilder remarkBuilder = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(resultCode))
            {
                var remarksCodeList = resultCode.Split(',').ToList().Distinct();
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
                switch (Source)
                {

                    case Constants.ContactVerificationConstant.ENROLL:
                    case Constants.ContactVerificationConstant.EDITPATRON:
                        var enrollment = ((uctlEnrollPlayer)((Grid)Self.Parent).Parent);
                        enrollment.btnEnrollOnly.IsEnabled = true;
                        enrollment.btnEnrollandPrint.IsEnabled = true;
                        enrollment.btnCancel.IsEnabled = true;
                        break;

                    case Constants.ContactVerificationConstant.ADDRESS:
                        var addressPopup = ((uctlUpdateContactInfoAddressPopup)((Grid)Self.Parent).Parent);
                        addressPopup.btnCancel.IsEnabled = true;
                        addressPopup.btnSave.IsEnabled = true;
                        break;

                    case Constants.ContactVerificationConstant.EMAIL:
                        var emailpopup = ((uctlUpdateContactInfoEmailPopup)((Grid)Self.Parent).Parent);
                        emailpopup.btnSave.IsEnabled = true;
                        emailpopup.btnCancel.IsEnabled = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {nameof(uctlContactVerification)} {nameof(Cancel_Click)} -->" + ex.Message);
            }
        }

        private List<VerificationQueryParams> GetVerificationQueryParams(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails)
        {
            List<VerificationQueryParams> verificationQueryParamslist = new List<VerificationQueryParams>();
            try
            {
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
                                PostalCode = string.IsNullOrEmpty(playerAddresses[i].ZipCode) ? string.Empty : GetZipCode(playerAddresses[i].ZipCode, playerAddresses[i].ZipPlusFour)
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
                        verificationQueryParams.Address = playerAddresses.Count <= i ? new Address() : new Address()
                        {
                            Address1 = string.IsNullOrWhiteSpace(playerAddresses[i].Address1) ? string.Empty : playerAddresses[i].Address1,
                            Address2 = string.IsNullOrWhiteSpace(playerAddresses[i].Address2) ? string.Empty : playerAddresses[i].Address2,
                            City = string.IsNullOrWhiteSpace(playerAddresses[i].City) ? string.Empty : playerAddresses[i].City,
                            State = string.IsNullOrWhiteSpace(playerAddresses[i].State) ? string.Empty : playerAddresses[i].State,
                            Country = string.IsNullOrWhiteSpace(playerAddresses[i].Country) ? string.Empty : playerAddresses[i].Country,
                            PostalCode = string.IsNullOrWhiteSpace(playerAddresses[i].ZipCode) ? string.Empty : GetZipCode(playerAddresses[i].ZipCode, playerAddresses[i].ZipPlusFour)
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
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {nameof(uctlContactVerification)} {nameof(GetVerificationQueryParams)} -->" + ex.Message);
            }

            return verificationQueryParamslist;
        }

        private List<PlayerAddress> GetVerifiedAddresses(string referenceId, bool isSelected)
        {
            var controlName = referenceId;
            var address = new List<PlayerAddress>();
            if (!string.IsNullOrWhiteSpace(referenceId))
                referenceId = referenceId.Replace(ADDRESS_CONTROL_NAME, ADDRESS_CONTROL_SHORT_NAME);

            var verificationResponse = from res in ClientManager.ContactVerificationResponses
                                       where res.Success
                                       select res.VerificationResponse;

            if (!verificationResponse.IsNullOrEmpty())
            {
                var apiResponses = verificationResponse.Where(r => r.RefrenceNumber.Contains(referenceId)).ToList();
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
                            CountryCodeID = !string.IsNullOrWhiteSpace(response.Address.Country) ? GetCountry(response.Address.Country).CountryCodeID : 0,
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
            var playerEmails = new List<PlayerEmail>();
            if (!string.IsNullOrWhiteSpace(referenceId))
                referenceId = referenceId.Replace(EMAIL_CONTROL_NAME, EMAIL_CONTROL_SHORT_NAME);

            var verificationResponse = from res in ClientManager.ContactVerificationResponses
                                       where res.Success
                                       select res.VerificationResponse;

            if (!verificationResponse.IsNullOrEmpty())
            {
                var verifiedEmails = verificationResponse.FirstOrDefault(r => r.RefrenceNumber.Contains(referenceId));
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

        private string GetZipCode(string ZipCode, string ZipPlusFour)
        {
            string zipCode = string.Empty;
            if (!string.IsNullOrWhiteSpace(ZipCode))
            {
                zipCode = ZipCode;
                if (!string.IsNullOrWhiteSpace(ZipPlusFour))
                {
                    zipCode = ZipCode + "-" + ZipPlusFour;
                }
            }
            return zipCode;
        }

        private bool CheckBoxSelection(List<string> errorCodes)
        {
            bool isSelected = false;
            //Below code will assure that submitted Address/Email is verified 
            //In this case we will default check the accept check box
            if (errorCodes != null
                && errorCodes.Count == 1
                && errorCodes.Any(x => x.Equals(VerificationErrorCode.AddressSuccess)
                || x.Equals(VerificationErrorCode.EmailSuccess)))
            {
                isSelected = true;
            }
            else
            {
                isSelected = false;
            }
            return isSelected;
        }
    }
}
