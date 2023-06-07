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

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_ContactVerificationPopup : BaseUserControl
    {
        #region Constants

        private const string OKANDENROLL = "Ok & Enroll";
        private const string OK = "Ok";
        private const string API_ERROR = "A1001";
        private const string API_ERROR_GENERIC_MSSAGE = "Some error occured";
        private const string EmailControl = "ucPlayerEmail";
        private const string AddressControl = "ucPlayerAddress";
        private const string ADDRESS_ERROR_START_STRING = "A";
        private const string EMAIL_ERROR_START_STRING = "E";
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

        private IEnumerable<VerificationResponse> VerificationResponses
        {
            get => (IEnumerable<VerificationResponse>)ViewState["VerificationResponse"];
            set => ViewState["VerificationResponse"] = value;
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
            gvContactVerification.Columns.Clear();
            gvContactVerification.DataSource = null;
            gvContactVerification.DataBind();
            gvContactVerification.Visible = true;
        }

        public void BindAddressAndEmailInGrid(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails)
        {            
            try
            {
                List<VerificationResponse> verificationResponse = new List<VerificationResponse>();
                if (playerAddresses.Count > 0 || playerEmails.Count > 0)
                {
                    verificationResponse = GetSugguestedContactsFromServer(GetVerificationQueryParams(playerAddresses, playerEmails));
                    this.VerificationResponses = verificationResponse;
                }
                this.PlayerAddresses = playerAddresses;
                this.PlayerEmails = playerEmails;                
                
                var contactVerifications = GetContactVerifications(playerAddresses, playerEmails, verificationResponse);

                gvContactVerification.Visible = true;
                gvContactVerification.DataSource = contactVerifications;
                gvContactVerification.DataBind();
                upContactVerification.Update();

                if (Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE] != null &&
                    Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE].ToString().Equals(ContactVerificationConstant.ENROLL, StringComparison.CurrentCultureIgnoreCase))
                {
                    btnOkContactVerification.Text = OKANDENROLL;
                }
                else
                {
                    btnOkContactVerification.Text = OK;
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
                        if(playerAddress != null)
                        {
                            playerAddress.ContactVerificationStatusId = contactVerificationStatus.Id;
                            playerAddresses.Add(playerAddress);
                        }                        
                        var playerEmail = GetPlayerEmailSuggested(ReferenceNumber);
                        if(playerEmail != null)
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
                    Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE].ToString().Equals(ContactVerificationConstant.ENROLL, StringComparison.CurrentCultureIgnoreCase))
                {
                    var enrollPlayer = (EnrollNewPlayer)this.Page;
                    enrollPlayer.IgnoreAndSave(playerAddresses, playerEmails);
                }
                if (Session[ContactVerificationConstant.ADDRESS] != null &&
                    Session[ContactVerificationConstant.ADDRESS].ToString().Equals(ContactVerificationConstant.ADDRESS, StringComparison.CurrentCultureIgnoreCase))
                {
                    var saveAddress = (UpdateContactInformationMail_PopUp)this.Page;
                    //writing logic for save suggested address.
                    //saveAddress.SaveAddress(playerAddresses);
                }
                if (Session[ContactVerificationConstant.EMAIL] != null &&
                    Session[ContactVerificationConstant.EMAIL].ToString().Equals(ContactVerificationConstant.EMAIL, StringComparison.CurrentCultureIgnoreCase))
                {
                    var saveEmail = (UpdateContactInformationEmail_PopUp)this.Page;
                    saveEmail.SaveEmail(playerEmails);
                }
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private PlayerEmail GetPlayerEmailSuggested(string ReferenceNumber)
        {
            var playerEmail = PlayerEmails.Where(x => x.ReferenceNumber == ReferenceNumber).FirstOrDefault();
            if (playerEmail != null)
            {
                var verifiedContact = VerificationResponses.Where(v => v.RefrenceNumber.Contains(ReferenceNumber.Replace(EmailControl, string.Empty)))?.FirstOrDefault();
                if (verifiedContact != null)
                {
                    playerEmail.EmailAddress = verifiedContact.Email;                   
                }
            }
            return playerEmail;
        }

        private PlayerAddress GetPlayerAddressSuggested(string ReferenceNumber)
        {
            var playerAddress = PlayerAddresses.Where(x => x.ReferenceNumber == ReferenceNumber).FirstOrDefault();
            if (playerAddress != null)
            {
                var verifiedContact = VerificationResponses.Where(v => v.RefrenceNumber.Contains(ReferenceNumber.Replace(AddressControl, string.Empty)))?.FirstOrDefault();
                if(verifiedContact != null)
                {
                    playerAddress.Address1 = verifiedContact.Address.Address1;
                    playerAddress.Address2 = verifiedContact.Address.Address2;
                    playerAddress.City = verifiedContact.Address.City;
                    playerAddress.State = verifiedContact.Address.State;
                    playerAddress.Country = verifiedContact.Address.Country;
                    var zipCodes = verifiedContact.Address.PostalCode.Split('-').ToList();
                    playerAddress.ZipCode = zipCodes.Count >= 1 ? zipCodes[0] : "";
                    playerAddress.ZipPlusFour = zipCodes.Count > 1 ? zipCodes[1] : "";
                    playerAddress.StateCodeID = GetStateCodeId(verifiedContact.Address.StateFullName);
                    playerAddress.CountryCodeID = GetCountryCodeId(verifiedContact.Address.Country);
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
                if(row.Cells[3].Text == API_ERROR_GENERIC_MSSAGE)
                {
                    CheckBox chkAccept = (CheckBox)row.FindControl("chkAccept");
                    chkAccept.Enabled = false;
                }
                row.Cells[2].Text = row.Cells[2].Text.Replace("\n", "<br />");
                row.Cells[3].Text = row.Cells[3].Text.Replace("\n", "<br />");
                row.Cells[4].Text = row.Cells[4].Text.Replace("\n", "<br />");
            }
        }

        private List<ContactVerification> GetContactVerifications(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails, List<VerificationResponse> verificationResponses)
        {
            List<ContactVerification> contactVerifications = new List<ContactVerification>();

            foreach (var playerAddress in playerAddresses)
            {
                ContactVerification contactVerification = new ContactVerification();
                contactVerification.ReferenceNumber = playerAddress.ReferenceNumber;
                contactVerification.Type = playerAddress.AddressType;
                contactVerification.CurrentAddress = GetPlayerAddress(playerAddress).ToString();
                contactVerification.SuggestedAddress = GetSuggestedAddress(playerAddress.ReferenceNumber, verificationResponses, out string remarks).ToString();
                contactVerification.Remark = remarks;

                contactVerifications.Add(contactVerification);                
            }

            foreach (var playerEmail in playerEmails)
            {
                ContactVerification contactVerification = new ContactVerification();
                contactVerification.ReferenceNumber = playerEmail.ReferenceNumber;
                contactVerification.Type = playerEmail.EmailTypeDesc;
                contactVerification.CurrentAddress = playerEmail.EmailAddress;
                contactVerification.SuggestedAddress = GetPlayerSuggetedEmail(playerEmail.ReferenceNumber, verificationResponses, out string remarks).ToString();   
                contactVerification.Remark = remarks; 

                contactVerifications.Add(contactVerification);
            }

            return contactVerifications;
        }        

        private StringBuilder GetPlayerAddress(PlayerAddress address)
        {
            StringBuilder contactBuilder = new StringBuilder();

            if (!address.Address1.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
            if (!address.Address2.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
            if (!address.City.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
            if (!address.State.IsNullOrEmpty()) { contactBuilder.Append($"State - {address.State}").AppendLine(); }
            if (!address.Country.IsNullOrEmpty()) { contactBuilder.Append($"Country - {address.Country}").AppendLine(); }             
            if (!address.ZipCode.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.ZipCode)} - {address.ZipCode}-{address.ZipPlusFour}").AppendLine(); }
            
            return contactBuilder;
        }

        private static StringBuilder GetSuggestedAddress(string controlName, List<VerificationResponse> verificationResponses, out string remarks)
        {
            remarks = string.Empty;
            StringBuilder contactBuilder = new StringBuilder();
            if (verificationResponses.IsNullOrEmpty()) return contactBuilder;
            var verifiedContact = verificationResponses.Where(v => v.RefrenceNumber.Contains(controlName.Replace(AddressControl, string.Empty)))?.FirstOrDefault();

            if (verifiedContact != null)
            {
                var address = verifiedContact.Address;
                if (!address.Address1.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Address1)} - {address.Address1}").AppendLine(); }
                if (!address.Address2.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Address2)} - {address.Address2}").AppendLine(); }
                if (!address.City.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.City)} - {address.City}").AppendLine(); }
                if (!address.StateFullName.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.State)} - {address.StateFullName}").AppendLine(); }
                if (!address.Country.IsNullOrEmpty()) { contactBuilder.Append($"{nameof(address.Country)} - {address.Country}").AppendLine(); }
                if (!address.PostalCode.IsNullOrEmpty()) { contactBuilder.Append($"ZipCode - {address.PostalCode}").AppendLine(); }
                remarks = GetRemarks(verifiedContact.ResultCode, true);
            }
            return contactBuilder;
        }

        private static string GetRemarks(string resultCode, bool AddressRemark)
        {
            StringBuilder remarkBuilder = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(resultCode))
            {
                var remarksCodeList = resultCode.Split(',').ToList();
                if(remarksCodeList != null)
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
                foreach (var code in remarksCodeList)
                {
                    var message = VerificationErrorCode.LoyaltyResultCodeMessages.Where(x => x.Key.Equals(code)).FirstOrDefault().Value;
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        remarkBuilder.Append(message).AppendLine();
                    }
                    else
                    {
                        if(resultCode.Equals(API_ERROR, StringComparison.InvariantCultureIgnoreCase))
                        {
                            remarkBuilder.Append(API_ERROR_GENERIC_MSSAGE).AppendLine();
                        }                        
                    }
                }
            }
            return remarkBuilder.ToString();
        }

        private static StringBuilder GetPlayerSuggetedEmail(string controlName, List<VerificationResponse> verificationResponses, out string remarks)
        {
            remarks = string.Empty;
            StringBuilder contactBuilder = new StringBuilder();
            if (verificationResponses.IsNullOrEmpty()) return contactBuilder;
            var verifiedContact = verificationResponses.Where(v => v.RefrenceNumber.Contains(controlName.Replace(EmailControl, string.Empty)))?.FirstOrDefault();

            if (verifiedContact != null)
            {               
                if (!verifiedContact.Email.IsNullOrEmpty())
                {
                    contactBuilder.Append($"{verifiedContact.Email}").AppendLine();
                }
                remarks = GetRemarks(verifiedContact.ResultCode, false);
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
                        Address1 = string.IsNullOrEmpty(playerAddresses[i].Address1) ? string.Empty : playerAddresses[i].Address1,
                        Address2 = string.IsNullOrEmpty(playerAddresses[i].Address2) ? string.Empty : playerAddresses[i].Address2,
                        City = string.IsNullOrEmpty(playerAddresses[i].City) ? string.Empty : playerAddresses[i].City,
                        State = string.IsNullOrEmpty(playerAddresses[i].State) ? string.Empty : playerAddresses[i].State,
                        Country = string.IsNullOrEmpty(playerAddresses[i].Country) ? string.Empty : playerAddresses[i].Country,
                        PostalCode = string.IsNullOrEmpty(playerAddresses[i].ZipCode) ? string.Empty : GetZipCode(playerAddresses[i].ZipCode, playerAddresses[i].ZipPlusFour)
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
                        Address1 = string.IsNullOrEmpty(playerAddresses[i].Address1) ? string.Empty : playerAddresses[i].Address1,
                        Address2 = string.IsNullOrEmpty(playerAddresses[i].Address2) ? string.Empty : playerAddresses[i].Address2,
                        City = string.IsNullOrEmpty(playerAddresses[i].City) ? string.Empty : playerAddresses[i].City,
                        State = string.IsNullOrEmpty(playerAddresses[i].State) ? string.Empty : playerAddresses[i].State,
                        Country = string.IsNullOrEmpty(playerAddresses[i].Country) ? string.Empty : playerAddresses[i].Country,
                        PostalCode = string.IsNullOrEmpty(playerAddresses[i].ZipCode) ? string.Empty : GetZipCode(playerAddresses[i].ZipCode, playerAddresses[i].ZipPlusFour)
                    };
                    verificationQueryParams.PropertyCode = propertyCode;
                    verificationQueryParams.Email = string.IsNullOrEmpty(playerEmails[i].EmailAddress) ? string.Empty : playerEmails[i].EmailAddress;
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
            if (!string.IsNullOrEmpty(ZipCode))
            {
                zipCode = ZipCode;
                if (!string.IsNullOrEmpty(ZipPlusFour))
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
                if(SelectedValue != null)
                {
                    stateCodeId = DBUtil.Parse<Int64>(SelectedValue["StateCodeID"]);
                }
            }            
            return stateCodeId;
        }

        private List<VerificationResponse> GetSugguestedContactsFromServer(List<VerificationQueryParams> verificationQueryParams)
        {
            List<VerificationResponse> verificationResponseList = new List<VerificationResponse>();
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
                    VerificationResponse verificationResponse = new VerificationResponse();
                    try
                    {
                        verificationResponse = AtiVerificationApiHelper.AccessApi(loginUserId, menuId).VerifyAddressAndEmail(verificationQueryParam).FirstOrDefault();
                        if (verificationResponse != null)
                        {
                            verificationResponseList.Add(verificationResponse);
                        }
                    }
                    catch(Exception ex)
                    {
                        verificationResponse.ResultCode = "A1001";
                        verificationResponseList.Add(verificationResponse);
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
