using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.EAPI.Entities.Verification;
using ATI.Loyalty.WebApp.Common;
using System.Text;
using ATI.Loyalty.Common.Data.VerificationAPIHelper;
using System.Web;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared;
using BUSINESS.Manager;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using ATI.Loyalty.WebApp.Business.DAL;
using ATI.Loyalty.WebApp.Entity.Enums;
using ATI.EAPI.Entities.Verification.Constants;
using ATI.Loyalty.Common.Data.Models;
using ATI.Loyalty.Common.Shared.BusinessObjects;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_ContactVerificationPopup : BaseUserControl
    {
        #region Constants

        private const string OKANDENROLL = "OK and Enroll";
        private const string OKANDUPDATE = "OK and Update";        
        private const string API_ERROR_GENERIC_MSSAGE = "Service Unavailable";
        private const string EmailControl = "ucPlayerEmail";
        private const string AddressControl = "ucPlayerAddress";
        private const string ADDRESS_ERROR_START_STRING = "A";
        private const string EMAIL_ERROR_START_STRING = "E";
        private const string GENERIC_ERROR_CODE = "G";
        private const string API_GENERIC_ERROR_CODE = "1001";
        private const string EMPTY_CELL_VALUE = "&nbsp;";

        #endregion

        #region Properties

        private IEnumerable<PlayerAddress> PlayerAddresses
        {
            get => (IEnumerable<PlayerAddress>)ViewState["PlayerAddress"];
            set => ViewState["PlayerAddress"] = value;
        }

        private IEnumerable<PlayerEmail> PlayerEmails
        {
            get => (IEnumerable<PlayerEmail>)ViewState["PlayerEmail"];
            set => ViewState["PlayerEmail"] = value;
        }

        private IEnumerable<ContactVerificationResponse> VerificationResponses
        {
            get => (ViewState["ContactVerificationResponse"] != null) ? (IEnumerable<ContactVerificationResponse>)ViewState["ContactVerificationResponse"] : new List<ContactVerificationResponse>();
            set => ViewState["ContactVerificationResponse"] = value;
        }

        public IEnumerable<ContactVerification> ContactVerifications
        {
            get => (ViewState["ContactVerifications"] != null) ? (IEnumerable<ContactVerification>)ViewState["ContactVerifications"] : new List<ContactVerification>();
            set => ViewState["ContactVerifications"] = value;
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            }
        }

        private void ResetGridView()
        {
            gvContactVerification.DataSource = null;
            gvContactVerification.DataBind();
        }

        public void BindAddressAndEmailInGrid(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails)
        {
            try
            {
                List<ContactVerificationResponse> verificationResponse = new List<ContactVerificationResponse>();
                if (playerAddresses.Count > 0 || playerEmails.Count > 0)
                {
                    verificationResponse = GetSugguestedContactsFromServer(GetVerificationQueryParams(playerAddresses, playerEmails));
                    this.VerificationResponses = verificationResponse;
                }
                this.PlayerAddresses = playerAddresses;
                this.PlayerEmails = playerEmails;

                ContactVerifications = GetContactVerifications(playerAddresses, playerEmails, verificationResponse);

                gvContactVerification.DataSource = ContactVerifications;
                gvContactVerification.DataBind();
                upContactVerification.Update();

                if (Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE] != null &&
                    Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE].ToString().Equals(ContactVerificationConstant.ENROLL, StringComparison.CurrentCultureIgnoreCase))
                {
                    btnOkContactVerification.Text = OKANDENROLL;
                }
                else
                {
                    btnOkContactVerification.Text = OKANDUPDATE;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }

        protected void btnCancelContactVerification_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ContactVerificationHide", "HideContactVerificationPopupModal();", true);
        }

        protected void btnOkContactVerification_Click(object sender, EventArgs e)
        {
            try
            {
                List<PlayerAddress> playerAddresses = new List<PlayerAddress>();
                List<PlayerEmail> playerEmails = new List<PlayerEmail>();

                ContactVerificationStatusDAL contactVerificationStatusDAL = new ContactVerificationStatusDAL();
                List<ContactVerificationStatus> contactVerificationStatuses = contactVerificationStatusDAL.GetAllContactVerificationStatus();

                foreach (GridViewRow suggetedAddress in gvContactVerification.Rows)
                {
                    string ReferenceNumber = suggetedAddress.Cells[0].Text;
                    CheckBox chkAccept = (CheckBox)suggetedAddress.FindControl("chkAccept");
                    if (Convert.ToBoolean(chkAccept.Checked))
                    {
                        var contactVerificationStatus = contactVerificationStatuses.Where(x => x.Id == (int)ContactVerificationStatusEnum.VERIFIED).FirstOrDefault();
                        var playerAddress = GetPlayerAddressSuggested(ReferenceNumber);
                        if (playerAddress != null)
                        {
                            playerAddress.ContactVerificationStatusId = contactVerificationStatus.Id;
                            playerAddresses.Add(playerAddress);
                        }
                        var playerEmail = GetPlayerEmailSuggested(ReferenceNumber);
                        if (playerEmail != null)
                        {
                            playerEmail.ContactVerificationStatusId = contactVerificationStatus.Id;
                            playerEmails.Add(playerEmail);
                        }
                    }
                    else
                    {
                        ContactVerificationStatus contactVerificationStatus = null;
                        if (chkAccept.Enabled)
                            contactVerificationStatus = contactVerificationStatuses.Where(x => x.Id == (int)ContactVerificationStatusEnum.IGNORED).FirstOrDefault();
                        else
                            contactVerificationStatus = contactVerificationStatuses.Where(x => x.Id == (int)ContactVerificationStatusEnum.NOTVERIFIED).FirstOrDefault();

                        var playerAddress = PlayerAddresses.Where(x => x.ReferenceNumber == ReferenceNumber).FirstOrDefault();
                        if (playerAddress != null)
                        {
                            playerAddress.ContactVerificationStatusId = contactVerificationStatus.Id;
                            playerAddresses.Add(playerAddress);
                        }
                        var playerEmail = PlayerEmails.Where(x => x.ReferenceNumber == ReferenceNumber).FirstOrDefault();
                        if (playerEmail != null)
                        {
                            playerEmail.ContactVerificationStatusId = contactVerificationStatus.Id;
                            playerEmails.Add(playerEmail);
                        }
                    }
                }

                if (Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE] != null &&
                    Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE].ToString().IsIn(ContactVerificationConstant.ENROLL, ContactVerificationConstant.EDIT))
                {
                    var enrollPlayer = (EnrollNewPlayer)this.Page;
                    enrollPlayer.IgnoreAndSave(playerAddresses, playerEmails);
                }
                if (Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE] != null &&
                    Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE].ToString().Equals(ContactVerificationConstant.CONTACTINFORMATIONADDRESSSOURCE, StringComparison.CurrentCultureIgnoreCase))
                {
                    var saveAddress = (UpdateContactInformationMail_PopUp)this.Page;
                    saveAddress.SaveAddress(playerAddresses);
                }
                if (Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE] != null &&
                    Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE].ToString().Equals(ContactVerificationConstant.EMAIL, StringComparison.CurrentCultureIgnoreCase))
                {
                    var saveEmail = (UpdateContactInformationEmail_PopUp)this.Page;
                    saveEmail.SaveEmail(playerEmails);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private PlayerEmail GetPlayerEmailSuggested(string ReferenceNumber)
        {
            var playerEmail = PlayerEmails.Where(x => x.ReferenceNumber == ReferenceNumber).FirstOrDefault();
            if (playerEmail != null)
            {
                var verifiedContact = VerificationResponses.Where(v => v.VerificationResponse.RefrenceNumber != null && v.VerificationResponse.RefrenceNumber.Contains(ReferenceNumber.Replace(EmailControl, string.Empty)))?.FirstOrDefault();
                if (verifiedContact != null && verifiedContact.VerificationResponse.Email != null)
                {
                    playerEmail.EmailAddress = verifiedContact.VerificationResponse.Email;
                }
            }
            return playerEmail;
        }

        private PlayerAddress GetPlayerAddressSuggested(string ReferenceNumber)
        {
            var playerAddress = PlayerAddresses.Where(x => x.ReferenceNumber == ReferenceNumber).FirstOrDefault();
            if (playerAddress != null)
            {
                var verifiedContact = VerificationResponses.Where(v => v.VerificationResponse.RefrenceNumber != null && v.VerificationResponse.RefrenceNumber.Contains(ReferenceNumber.Replace(AddressControl, string.Empty)))?.FirstOrDefault();
                if (verifiedContact != null && verifiedContact.VerificationResponse.Address != null)
                {
                    playerAddress.Address1 = verifiedContact.VerificationResponse.Address.Address1;
                    playerAddress.Address2 = verifiedContact.VerificationResponse.Address.Address2;
                    playerAddress.City = verifiedContact.VerificationResponse.Address.City;
                    playerAddress.State = verifiedContact.VerificationResponse.Address.State;
                    playerAddress.Country = verifiedContact.VerificationResponse.Address.Country;
                    var zipCodes = verifiedContact.VerificationResponse.Address.PostalCode.Split('-').ToList();
                    playerAddress.ZipCode = zipCodes.Count >= 1 ? zipCodes[0] : "";
                    playerAddress.ZipPlusFour = zipCodes.Count > 1 ? zipCodes[1] : "";
                    playerAddress.StateCodeID = GetStateCodeId(verifiedContact.VerificationResponse.Address.StateFullName);
                    playerAddress.CountryCodeID = GetCountryCodeId(verifiedContact.VerificationResponse.Address.Country);
                }
            }
            return playerAddress;
        }

        public void ShowContactVerification()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ContactVerification", "ContactVerificationPopupModal('" + "Contact Verification" + "');", true);
        }

        protected void gvContactVerification_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            GridViewRow row = e.Row;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                SetRemarksColumnInGrid(row);

                row.Cells[2].Text = row.Cells[2].Text.Replace("\n", "<br />");
                row.Cells[3].Text = row.Cells[3].Text.Replace("\n", "<br />");
                row.Cells[4].Text = row.Cells[4].Text.Replace("\n", "<br />");
            }
        }

        private void SetRemarksColumnInGrid(GridViewRow row)
        {
            var referenceNumber = row.Cells[0].Text;
            referenceNumber = referenceNumber.Replace(AddressControl, string.Empty).Replace(EmailControl, string.Empty);
            var verifiedContact = VerificationResponses.Where(v => v.VerificationResponse.RefrenceNumber != null && v.VerificationResponse.RefrenceNumber.Contains(referenceNumber))?.FirstOrDefault();
            if (verifiedContact != null)
            {
                CheckBox chkAccept = (CheckBox)row.FindControl("chkAccept");
                if (verifiedContact.Success)
                {
                    bool isEnabled, isChecked = false;

                    (isEnabled, isChecked) = SetAcceptEnableDisable(row.Cells[5].Text);

                    chkAccept.Enabled = isEnabled;
                    chkAccept.Checked = isChecked;
                }
                else
                {
                    row.Cells[4].Text = string.IsNullOrWhiteSpace(verifiedContact.ErrorMessage) ? string.Empty : verifiedContact.ErrorMessage;                    
                    chkAccept.Enabled = false;
                    chkAccept.Checked = false;
                }
            }
        }

        private (bool,bool) SetAcceptEnableDisable(string resultCode)
        {
            bool isEnabled = false;
            bool isChecked = false;
            if (!string.IsNullOrEmpty(resultCode))
            {
                IEnumerable<string> errorCodes = resultCode.Split(',').ToList().Distinct();
                foreach (string errorCode in errorCodes)
                {
                    if (errorCode == VerificationErrorCode.InvalidAddress
                        || errorCode == VerificationErrorCode.ProductKeyError
                        || errorCode == VerificationErrorCode.ProviderURLError
                        || errorCode == VerificationErrorCode.ProviderServiceError
                        || errorCode == VerificationErrorCode.LicenseKeyORIntegrationError
                        || errorCode == VerificationErrorCode.NonSupportedCountry
                        || errorCode == VerificationErrorCode.EmailError
                        || errorCode == VerificationErrorCode.StateORPostalMandatory
                        || errorCode == EMPTY_CELL_VALUE
                        || errorCode == API_GENERIC_ERROR_CODE
                        || errorCode == ((int)System.Net.HttpStatusCode.BadRequest).ToString())
                    {
                        isEnabled = false;
                    }
                    else
                    {
                        isEnabled = true;
                    }
                }
                //Below code will assure that submitted Address/Email is verified 
                //In this case we will default check the accept check box
                if (errorCodes != null 
                    && errorCodes.Count() == 1 
                    && errorCodes.Any(x => x.Equals(VerificationErrorCode.AddressSuccess) 
                    || x.Equals(VerificationErrorCode.EmailSuccess)))
                {
                    isChecked = true;
                }
                else
                {
                    isChecked = false;
                }
            }
            return (isEnabled,isChecked);
        }

        private List<ContactVerification> GetContactVerifications(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails, List<ContactVerificationResponse> verificationResponses)
        {
            List<ContactVerification> contactVerifications = new List<ContactVerification>();

            foreach (var playerAddress in playerAddresses)
            {
                ContactVerification contactVerification = new ContactVerification();
                contactVerification.ReferenceNumber = playerAddress.ReferenceNumber;
                contactVerification.Type = playerAddress.AddressType;
                contactVerification.CurrentAddress = GetPlayerAddress(playerAddress).ToString();
                contactVerification.SuggestedAddress = GetSuggestedAddress(playerAddress.ReferenceNumber, verificationResponses, out string remarks, out string errorCode).ToString();
                contactVerification.Remark = remarks;
                contactVerification.ResultCode = errorCode;
                if(!(errorCode.Contains(VerificationErrorCode.NonSupportedCountry) && playerEmails.Count == 0))
                {
                    contactVerifications.Add(contactVerification);
                }                
            }

            foreach (var playerEmail in playerEmails)
            {
                ContactVerification contactVerification = new ContactVerification();
                contactVerification.ReferenceNumber = playerEmail.ReferenceNumber;
                contactVerification.Type = playerEmail.EmailTypeDesc;
                contactVerification.CurrentAddress = playerEmail.EmailAddress;
                contactVerification.SuggestedAddress = GetPlayerSuggetedEmail(playerEmail.ReferenceNumber, verificationResponses, out string remarks, out string errorCode).ToString();
                contactVerification.Remark = remarks;
                contactVerification.ResultCode = errorCode;
                contactVerifications.Add(contactVerification);
            }

            return contactVerifications;
        }

        private StringBuilder GetPlayerAddress(PlayerAddress address)
        {
            StringBuilder contactBuilder = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(address.Address1)) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.Address2)) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.City)) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.State)) { contactBuilder.Append($"State - {address.State}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.Country)) { contactBuilder.Append($"Country - {address.Country}").AppendLine(); }
            if (!string.IsNullOrWhiteSpace(address.ZipCode)) { contactBuilder.Append($"{nameof(address.ZipCode)} - {address.ZipCode}-{address.ZipPlusFour}").AppendLine(); }

            return contactBuilder;
        }

        private static StringBuilder GetSuggestedAddress(string controlName, List<ContactVerificationResponse> verificationResponses, out string remarks, out string resultCode)
        {
            remarks = resultCode = string.Empty;
            StringBuilder contactBuilder = new StringBuilder();
            if (verificationResponses.IsNullOrEmpty()) return contactBuilder;
            var verifiedContact = verificationResponses.Where(v => v.VerificationResponse.RefrenceNumber != null && v.VerificationResponse.RefrenceNumber.Contains(controlName.Replace(AddressControl, string.Empty)))?.FirstOrDefault();

            if (verifiedContact != null && verifiedContact.Success 
                && verifiedContact.VerificationResponse != null)
            {
                List<string> errorCodes = GetResultCode(verifiedContact.VerificationResponse, ADDRESS_ERROR_START_STRING);
                if (errorCodes.Any(e => e.Equals(VerificationErrorCode.InvalidAddress)))
                {
                    contactBuilder = new StringBuilder();
                    errorCodes = errorCodes.Where(e => e.Equals(VerificationErrorCode.InvalidAddress)).ToList();                    
                }
                else
                {
                    var address = verifiedContact.VerificationResponse.Address;
                    if(address != null)
                    {
                        if (!string.IsNullOrWhiteSpace(address.Address1)) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
                        if (!string.IsNullOrWhiteSpace(address.Address2)) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
                        if (!string.IsNullOrWhiteSpace(address.City)) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
                        if (!string.IsNullOrWhiteSpace(address.StateFullName)) { contactBuilder.Append($"{nameof(address.State)} - {address.StateFullName}").AppendLine(); }
                        if (!string.IsNullOrWhiteSpace(address.Country)) { contactBuilder.Append($"{nameof(address.Country)} - {address.Country}").AppendLine(); }
                        if (!string.IsNullOrWhiteSpace(address.PostalCode)) { contactBuilder.Append($"ZipCode - {address.PostalCode}").AppendLine(); }
                    }                    
                }

                remarks = GetRemarks(string.Join(",", errorCodes), true);
                resultCode = string.Join(",", errorCodes);
            }
            else
            {
                remarks = verifiedContact?.ErrorMessage;
                resultCode = verifiedContact?.ErrorCode;
            }
            return contactBuilder;
        }

        private static List<string> GetResultCode(VerificationResponse verifiedContact, string controlName)
        {
            verifiedContact.ResultCode = string.IsNullOrEmpty(verifiedContact.ResultCode) ? string.Empty : verifiedContact.ResultCode;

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

        private static string GetRemarks(string resultCode, bool AddressRemark)
        {
            StringBuilder remarkBuilder = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(resultCode))
            {
                var remarksCodeList = resultCode.Split(',').ToList().Distinct();
                if (remarksCodeList != null)
                {
                    if (AddressRemark)
                    {
                        remarksCodeList = remarksCodeList.Where(x => !x.StartsWith(EMAIL_ERROR_START_STRING)).ToList();
                    }
                    else
                    {
                        remarksCodeList = remarksCodeList.Where(x => !x.StartsWith(ADDRESS_ERROR_START_STRING)).ToList();
                    }
                }
                if(remarksCodeList != null && remarksCodeList.Any())
                {
                    foreach (var code in remarksCodeList)
                    {
                        var message = VerificationErrorCode.LoyaltyResultCodeMessages.Where(x => x.Key.Equals(code)).FirstOrDefault().Value;
                        if (!string.IsNullOrWhiteSpace(message))
                        {
                            remarkBuilder.Append(message).AppendLine();
                        }
                    }
                }
                
            }
            return remarkBuilder.ToString();
        }

        private static StringBuilder GetPlayerSuggetedEmail(string controlName, List<ContactVerificationResponse> verificationResponses, out string remarks, out string resultCode)
        {
            remarks = resultCode = string.Empty;
            StringBuilder contactBuilder = new StringBuilder();
            if (verificationResponses.IsNullOrEmpty()) return contactBuilder;
            var verifiedContact = verificationResponses.Where(v => v.VerificationResponse.RefrenceNumber != null && v.VerificationResponse.RefrenceNumber.Contains(controlName.Replace(EmailControl, string.Empty)))?.FirstOrDefault();

            if (verifiedContact != null && verifiedContact.Success &&
                verifiedContact.VerificationResponse != null && !string.IsNullOrWhiteSpace(verifiedContact.VerificationResponse.Email))
            {
                List<string> errorCodes = GetResultCode(verifiedContact.VerificationResponse, EMAIL_ERROR_START_STRING);
                if (errorCodes.Any(e => e.Equals(VerificationErrorCode.EmailError)))
                {
                    contactBuilder = new StringBuilder();
                    errorCodes = errorCodes.Where(e => e.Equals(VerificationErrorCode.EmailError)).ToList();                    
                }
                else
                {
                    contactBuilder.Append($"{verifiedContact.VerificationResponse.Email}").AppendLine();
                }

                remarks = GetRemarks(string.Join(",", errorCodes), false);
                resultCode = string.Join(",", errorCodes);
            }
            else
            {
                resultCode = verifiedContact?.ErrorCode;
                remarks = verifiedContact?.ErrorMessage;
            }
            return contactBuilder;
        }

        private List<VerificationQueryParams> GetVerificationQueryParams(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails)
        {
            List<VerificationQueryParams> verificationQueryParamslist = new List<VerificationQueryParams>();
            VerificationQueryParams verificationQueryParams;

            var propertyCode = GetPropertyCode();

            if (playerAddresses.Count > playerEmails.Count)
            {
                for (int i = 0; i < playerAddresses.Count; i++)
                {
                    verificationQueryParams = new VerificationQueryParams();
                    verificationQueryParams.Address = new EAPI.Entities.Verification.Address()
                    {
                        Address1 = string.IsNullOrWhiteSpace(playerAddresses[i].Address1) ? string.Empty : playerAddresses[i].Address1,
                        Address2 = string.IsNullOrWhiteSpace(playerAddresses[i].Address2) ? string.Empty : playerAddresses[i].Address2,
                        City = string.IsNullOrWhiteSpace(playerAddresses[i].City) ? string.Empty : playerAddresses[i].City,
                        State = string.IsNullOrWhiteSpace(playerAddresses[i].State) ? string.Empty : playerAddresses[i].State,
                        Country = string.IsNullOrWhiteSpace(playerAddresses[i].Country) ? string.Empty : playerAddresses[i].Country,
                        PostalCode = string.IsNullOrWhiteSpace(playerAddresses[i].ZipCode) ? string.Empty : GetZipCode(playerAddresses[i].ZipCode, playerAddresses[i].ZipPlusFour)
                    };
                    verificationQueryParams.Email = playerEmails.Count <= i ? string.Empty : playerEmails[i].EmailAddress;
                    if (!(playerEmails.Count <= i))
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ReferenceNumber.Replace(AddressControl, string.Empty) + "|" + playerEmails[i].ReferenceNumber.Replace(EmailControl, string.Empty);
                    }
                    else
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ReferenceNumber.Replace(AddressControl, string.Empty);
                    }
                    verificationQueryParams.PropertyCode = propertyCode;
                    verificationQueryParamslist.Add(verificationQueryParams);
                }
            }
            else
            {
                for (int i = 0; i < playerEmails.Count; i++)
                {
                    verificationQueryParams = new VerificationQueryParams();
                    verificationQueryParams.Address = playerAddresses.Count <= i ? new EAPI.Entities.Verification.Address() { Address1 = string.Empty, Address2 = string.Empty, City = string.Empty, Country = string.Empty, PostalCode = string.Empty, State = string.Empty, StateFullName = string.Empty } : new EAPI.Entities.Verification.Address()
                    {
                        Address1 = string.IsNullOrWhiteSpace(playerAddresses[i].Address1) ? string.Empty : playerAddresses[i].Address1,
                        Address2 = string.IsNullOrWhiteSpace(playerAddresses[i].Address2) ? string.Empty : playerAddresses[i].Address2,
                        City = string.IsNullOrWhiteSpace(playerAddresses[i].City) ? string.Empty : playerAddresses[i].City,
                        State = string.IsNullOrWhiteSpace(playerAddresses[i].State) ? string.Empty : playerAddresses[i].State,
                        Country = string.IsNullOrWhiteSpace(playerAddresses[i].Country) ? string.Empty : playerAddresses[i].Country,
                        PostalCode = string.IsNullOrWhiteSpace(playerAddresses[i].ZipCode) ? string.Empty : GetZipCode(playerAddresses[i].ZipCode, playerAddresses[i].ZipPlusFour)
                    };
                    verificationQueryParams.PropertyCode = propertyCode;
                    verificationQueryParams.Email = string.IsNullOrWhiteSpace(playerEmails[i].EmailAddress) ? string.Empty : playerEmails[i].EmailAddress;
                    if (!(playerAddresses.Count <= i))
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ReferenceNumber.Replace(AddressControl, string.Empty) + "|" + playerEmails[i].ReferenceNumber.Replace(EmailControl, string.Empty);
                    }
                    else
                    {
                        verificationQueryParams.ReferenceNumber = playerEmails[i].ReferenceNumber.Replace(EmailControl, string.Empty);
                    }
                    verificationQueryParamslist.Add(verificationQueryParams);
                }
            }

            return verificationQueryParamslist;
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

        private string GetPropertyCode()
        {
            string PropertyCode = string.Empty;
            PropertyDetailDAL propDetailDal = new PropertyDetailDAL();
            DataSet dsrows = propDetailDal.GetPropertyByPropID(Convert.ToInt32(Session["DefaultProp"].ToString())); ;
            PropertyCode = dsrows.Tables[0].Rows[0]["CorpProp"].ToString();
            return PropertyCode;
        }

        private long GetCountryCodeId(string countryName)
        {
            long countryCodeId = -1;
            DataSet ds = EnrollmentDAL.GetCountryCodeList(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]), null);
            if (ds != null && ds.Tables[0] != null)
            {
                var rowCol = ds.Tables[0].AsEnumerable();
                var SelectedValue = (from r in rowCol
                                     where r.Field<System.String>("CountryName").Equals(countryName, StringComparison.InvariantCultureIgnoreCase)
                                     select r).FirstOrDefault();
                if (SelectedValue != null)
                {
                    countryCodeId = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.COUNTRY_CODE_ID]);
                }
            }
            return countryCodeId;
        }

        private long? GetStateCodeId(string stateName)
        {
            long? stateCodeId = null;
            DataSet ds = UpdateContactInformationDAL.GetStateCodeList(null);
            if (ds != null && ds.Tables[0] != null)
            {
                var rowCol = ds.Tables[0].AsEnumerable();
                var SelectedValue = (from r in rowCol
                                     where r.Field<System.String>("StateCodeDesc").Equals(stateName, StringComparison.InvariantCultureIgnoreCase)
                                     select r).FirstOrDefault();
                if (SelectedValue != null)
                {
                    stateCodeId = DBUtil.Parse<Int64>(SelectedValue["StateCodeID"]);
                }
            }
            return stateCodeId;
        }

        private List<ContactVerificationResponse> GetSugguestedContactsFromServer(List<VerificationQueryParams> verificationQueryParams)
        {
            List<ContactVerificationResponse> verificationResponseList = new List<ContactVerificationResponse>();
            try
            {
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out long loginUserId);
                long? menuId = null;
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                if (long.TryParse(querystringMenuId, out var menuIdValue) && menuIdValue != 0)
                {
                    menuId = menuIdValue;
                }
                foreach (var verificationQueryParam in verificationQueryParams)
                {
                    ContactVerificationResponse contactVerificationResponse = new ContactVerificationResponse();
                    VerificationResponse verificationResponse = new VerificationResponse();
                    try
                    {
                        EAPIResultModel<IEnumerable<VerificationResponse>> eAPIResultModel = AtiVerificationApiHelper.AccessApi(loginUserId, menuId).VerifyAddressAndEmail(verificationQueryParam);
                        if (eAPIResultModel != null && eAPIResultModel.Success)
                        {
                            verificationResponse = eAPIResultModel.Result.Single.FirstOrDefault();
                            if (verificationResponse != null)
                            {
                                contactVerificationResponse.Success = eAPIResultModel.Success;
                                contactVerificationResponse.VerificationResponse = verificationResponse;
                            }
                        }
                        else if (eAPIResultModel != null && !eAPIResultModel.Success)
                        {
                            contactVerificationResponse.ErrorCode = eAPIResultModel.HttpStatusForResponse;
                            var eapiError = eAPIResultModel.Errors.FirstOrDefault();
                            if (eapiError != null)
                            {                                
                                contactVerificationResponse.ErrorMessage = string.IsNullOrWhiteSpace(eapiError.Message) ? API_ERROR_GENERIC_MSSAGE : eapiError.Message;
                            }
                            verificationResponse.RefrenceNumber = verificationQueryParam.ReferenceNumber;
                            contactVerificationResponse.VerificationResponse = verificationResponse;
                        }
                        else
                        {
                            contactVerificationResponse.VerificationResponse.RefrenceNumber = verificationQueryParam.ReferenceNumber;
                            contactVerificationResponse.VerificationResponse.ResultCode = API_GENERIC_ERROR_CODE;
                            contactVerificationResponse.ErrorCode = API_GENERIC_ERROR_CODE;
                            contactVerificationResponse.ErrorMessage = API_ERROR_GENERIC_MSSAGE;
                        }
                        verificationResponseList.Add(contactVerificationResponse);
                    }
                    catch (Exception ex)
                    {
                        if(verificationResponse != null)
                        {
                            verificationResponse.RefrenceNumber = verificationQueryParam.ReferenceNumber;
                        }                       
                        contactVerificationResponse.ErrorMessage = API_ERROR_GENERIC_MSSAGE;
                        contactVerificationResponse.ErrorCode = API_GENERIC_ERROR_CODE;
                        contactVerificationResponse.VerificationResponse = verificationResponse;
                        verificationResponseList.Add(contactVerificationResponse);
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return verificationResponseList;
        }
    }

}
