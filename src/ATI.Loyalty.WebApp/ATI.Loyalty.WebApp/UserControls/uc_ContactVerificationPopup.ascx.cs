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
using ATI.Loyalty.Common.Data2.VerificationAPIHelper;
using System.Web;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_ContactVerificationPopup : BaseUserControl
    {        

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
                var response = GetSugguestedContactsFromServer(GetVerificationQueryParams(playerAddresses, playerEmails));
                var contactVerifications = GetContactVerifications(playerAddresses, playerEmails);

                gvContactVerification.Visible = true;
                gvContactVerification.DataSource = contactVerifications;
                gvContactVerification.DataBind();
                upContactVerification.Update();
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
                foreach(GridViewRow suggetedAddress in gvContactVerification.Rows)
                {
                    CheckBox chkEarner = (CheckBox)suggetedAddress.FindControl("chkAccept");                    
                    if (Convert.ToBoolean(chkEarner.Checked))
                    {
                        //string ReferenceNumber = (string)gvContactVerification.DataKeys[suggetedAddress.RowIndex].Value;                        
                    }                    
                }
                var enrollPlayer = (EnrollNewPlayer)this.Page;
                enrollPlayer.IgnoreAndSave();
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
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
                row.Cells[1].Text = row.Cells[1].Text.Replace("\n", "<br />");
                row.Cells[2].Text = row.Cells[2].Text.Replace("\n", "<br />");
            }
        }

        private List<ContactVerification> GetContactVerifications(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails)
        {
            List<ContactVerification> contactVerifications = new List<ContactVerification>();

            foreach (var playerAddress in playerAddresses)
            {
                ContactVerification contactVerification = new ContactVerification();
                contactVerification.ReferenceNumber = playerAddress.ReferenceNumber;
                contactVerification.Type = playerAddress.AddressType;
                contactVerification.CurrentAddress = GetPlayerAddress(playerAddress);
                contactVerification.SuggestedAddress = GetPlayerAddress(playerAddress);  //TODO get sugested data from API response.
                contactVerification.Remark = "Address Corrected"; //TODO some parsing function to show remark.

                contactVerifications.Add(contactVerification);                
            }

            foreach (var playerEmail in playerEmails)
            {
                ContactVerification contactVerification = new ContactVerification();
                contactVerification.ReferenceNumber = playerEmail.ReferenceNumber;
                contactVerification.Type = playerEmail.EmailTypeDesc;
                contactVerification.CurrentAddress = playerEmail.EmailAddress;
                contactVerification.SuggestedAddress = playerEmail.EmailAddress;   //TODO get sugested data from API response.
                contactVerification.Remark = "Address Corrected"; //TODO some parsing function to show remark.

                contactVerifications.Add(contactVerification);
            }

            return contactVerifications;
        }

        private string GetPlayerSuggestedAddress(PlayerAddress playerAddress, List<VerificationResponse> verificationResponses)
        {
            string suggestedAddress = string.Empty;
            //var suggestedAddressReponse = verificationResponses.Where(x => x.RefrenceNumber.Split(',').Equals(playerAddress.ReferenceNumber, StringComparison.InvariantCultureIgnoreCase));
            //if(suggestedAddressReponse != null)
            //{

            //}
            return suggestedAddress;
        }

        private string GetPlayerAddress(PlayerAddress playerAddress)
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.Append("Address1-" + playerAddress.Address1 + Environment.NewLine);
            stringBuilder.Append("Address2-" + playerAddress.Address2 + Environment.NewLine);
            stringBuilder.Append("City-" + playerAddress.City + Environment.NewLine);
            stringBuilder.Append("State-" + playerAddress.StateCode + Environment.NewLine);
            stringBuilder.Append("Country-" + playerAddress.CountryCode + Environment.NewLine);
            stringBuilder.Append("ZipCode-" + playerAddress.ZipCode + Environment.NewLine);
            return stringBuilder.ToString();
        }

        private List<VerificationQueryParams> GetVerificationQueryParams(List<PlayerAddress> playerAddresses, List<PlayerEmail> playerEmails)
        {
            List<VerificationQueryParams> verificationQueryParamslist = new List<VerificationQueryParams>();
            VerificationQueryParams verificationQueryParams;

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
                        State = string.IsNullOrEmpty(playerAddresses[i].StateCode) ? string.Empty : playerAddresses[i].StateCode,
                        Country = string.IsNullOrEmpty(playerAddresses[i].CountryCode) ? string.Empty : playerAddresses[i].CountryCode,
                        PostalCode = string.IsNullOrEmpty(playerAddresses[i].ZipCode) ? string.Empty : playerAddresses[i].ZipCode
                    };
                    verificationQueryParams.Email = playerEmails.Count <= i ? null : playerEmails[i].EmailAddress;
                    if (!(playerEmails.Count <= i))
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ReferenceNumber + "," + playerEmails[i].ReferenceNumber;
                    }
                    else
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ReferenceNumber;
                    }
                    verificationQueryParams.PropertyCode = "D1";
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
                        State = string.IsNullOrEmpty(playerAddresses[i].StateCode) ? string.Empty : playerAddresses[i].StateCode,
                        Country = string.IsNullOrEmpty(playerAddresses[i].CountryCode) ? string.Empty : playerAddresses[i].CountryCode,
                        PostalCode = string.IsNullOrEmpty(playerAddresses[i].ZipCode) ? string.Empty : playerAddresses[i].ZipCode
                    };
                    verificationQueryParams.Email = string.IsNullOrEmpty(playerEmails[i].EmailAddress) ? string.Empty : playerEmails[i].EmailAddress;
                    if (!(playerAddresses.Count <= i))
                    {
                        verificationQueryParams.ReferenceNumber = playerAddresses[i].ReferenceNumber + "," + playerEmails[i].ReferenceNumber;
                    }
                    else
                    {
                        verificationQueryParams.ReferenceNumber = playerEmails[i].ReferenceNumber;
                    }
                    verificationQueryParams.PropertyCode = "D1";
                    verificationQueryParamslist.Add(verificationQueryParams);
                }
            }

            return verificationQueryParamslist;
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
                    VerificationResponse verificationResponse = AtiVerificationApiHelper.AccessApi(loginUserId, menuId).VerifyAddressAndEmail(verificationQueryParam).FirstOrDefault();
                    if (verificationResponse != null)
                    {
                        verificationResponseList.Add(verificationResponse);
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
