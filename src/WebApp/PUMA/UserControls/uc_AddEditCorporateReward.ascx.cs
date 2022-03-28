using BUSINESS.Manager;
using HA.HALo.WebApp.Business;
using Entity;
using HA.HALo.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HA.HALo.WebApp.UserControls
{
    public partial class uc_AddEditCorporateReward : System.Web.UI.UserControl
    {
        #region Private Constants
        private const string USER_NAME = "username";
        private const string CORPORATE_REWARD_ID = "CorporateRewardID";
        //private const string NAME = "Name";
        #endregion

        #region Private Variables
        private GroupPermissionInfo groupPermission = null;
        private static List<PropertyToList> includedEvents = new List<PropertyToList>();
        #endregion

        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] == null)
                {
                    Response.Redirect("Login.aspx");
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                //   btnSave.Enabled = groupPermission.ADDCORPORATEREWARD;

                if (!IsPostBack)
                {
                    lblError.Text = string.Empty;
                    Page.Validate();
                    if (Session["CorporateRewardID"] != null)
                    {
                        DisplayCorporateReward(Convert.ToInt64(Session["CorporateRewardID"].ToString()));
                    }
                    else
                    {
                        ResetControls();
                    }

                }

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
            }
        }
        protected void ddlCountry_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            GetStateCode(Convert.ToInt64(ddlcountry.SelectedValue));
        }

        private void BindRedemptionLocationListBox(List<PropertyToList> includedEvents, List<PropertyToList> notIncludedEvents)
        {
            //Binding included Properties to listbox
            lstEventsIncluded.DataSource = includedEvents;
            lstEventsIncluded.DataTextField = "PropertyName";
            lstEventsIncluded.DataValueField = "PropertyID";
            lstEventsIncluded.DataBind();

            //Binding not included Properties to list box
            lstEventsNotIncluded.DataSource = notIncludedEvents;
            lstEventsNotIncluded.DataTextField = "PropertyName";
            lstEventsNotIncluded.DataValueField = "PropertyID";
            lstEventsNotIncluded.DataBind();
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            while (lstEventsNotIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstEventsNotIncluded.Items.Count; i++)
                {
                    lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
                    includedEvents.Add(new PropertyToList() { PropertyName = lstEventsNotIncluded.Items[i].Text, PropertyID = lstEventsNotIncluded.Items[i].Value });
                    lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
                }
            }
        }
        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            for (int i = lstEventsIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstEventsIncluded.Items[i].Selected)
                {
                    ListItem item = lstEventsIncluded.Items[i];
                    lstEventsNotIncluded.Items.Add(item);
                    lstEventsNotIncluded.ClearSelection();
                    lstEventsIncluded.Items.Remove(item);
                    includedEvents.Remove(includedEvents.Where(a => a.PropertyID == item.Value).FirstOrDefault());
                }
            }
        }
        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            while (lstEventsIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstEventsIncluded.Items.Count; i++)
                {
                    lstEventsNotIncluded.Items.Add(lstEventsIncluded.Items[i]);
                    lstEventsIncluded.Items.Remove(lstEventsIncluded.Items[i]);
                    includedEvents = new List<PropertyToList>();
                }
            }

        }
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            for (int i = lstEventsNotIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstEventsNotIncluded.Items[i].Selected)
                {
                    lstEventsIncluded.Items.Add(lstEventsNotIncluded.Items[i]);
                    includedEvents.Add(new PropertyToList() { PropertyName = lstEventsNotIncluded.Items[i].Text, PropertyID = lstEventsNotIncluded.Items[i].Value });
                    lstEventsIncluded.ClearSelection();
                    lstEventsNotIncluded.Items.Remove(lstEventsNotIncluded.Items[i]);
                }
            }

        }

        private void ResetControls(bool IsSet)
        {
            lstEventsIncluded.Enabled = IsSet;
            lstEventsNotIncluded.Enabled = IsSet;
            btnAddAll.Enabled = IsSet;
            btnAddOne.Enabled = IsSet;
            btnRemoveAll.Enabled = IsSet;
            btnRemoveOne.Enabled = IsSet;
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInputs())
                {
                    CorporateRewardInfo corpRewardInfo = new CorporateRewardInfo();
                    CorporateRewardManager mgr = new CorporateRewardManager();
                    corpRewardInfo.Name = txtCorpReward.Text;
                    corpRewardInfo.Active = chkActive.Checked;
                    corpRewardInfo.Description = txtDesc.Text;
                    corpRewardInfo.CompanyName = txtCompanyName.Text;
                    corpRewardInfo.CompanyCode = txtCompanyCode.Text;
                    corpRewardInfo.Address1 = txtAddress1.Text;
                    corpRewardInfo.Address2 = txtAddress2.Text;
                    corpRewardInfo.Address3 = txtAddress3.Text;
                    corpRewardInfo.City = txtCity.Text;
                    corpRewardInfo.Zip = txtZipCode.Text;
                    corpRewardInfo.Email = txtCompanyEmail.Text;
                    corpRewardInfo.Website = txtCompanyWebsite.Text;
                    corpRewardInfo.Phone = UnmaskedPhoneString(txtCompanyPhone.Text);
                    corpRewardInfo.Contact = txtCompanyContact.Text;
                    corpRewardInfo.Country = ddlcountry.SelectedValue == "0" ? string.Empty : ddlcountry.SelectedItem.Text;
                    corpRewardInfo.State = ddlState.SelectedValue == "0" ? string.Empty : ddlState.SelectedItem.Text;
                    corpRewardInfo.UserName = Session[USER_NAME] != null ? Session[USER_NAME].ToString() : string.Empty;
                    long corporateRewardID = 0;

                    string propertyIds = string.Empty;

                    if (lstEventsIncluded.Items.Count > 0)
                    {
                        List<string> selectedEvents = (from ListItem events in lstEventsIncluded.Items
                                                       select events.Value).ToList();

                        corpRewardInfo.AssociatedProperties = selectedEvents.Select(x => new Property()
                        {
                            PropertyId = Convert.ToInt64(x.Substring(0, x.IndexOf('#'))),
                            IsPropertyGroup = (x.Substring(x.IndexOf('#') + 1) == "PG" ? true : false)
                        }).ToList();

                        propertyIds = string.Join(",", selectedEvents);
                    }


                    if (Session[CORPORATE_REWARD_ID] != null && !String.IsNullOrEmpty(Session[CORPORATE_REWARD_ID].ToString()))
                    {
                        corpRewardInfo.CorporateRewardID = Convert.ToInt64(Session[CORPORATE_REWARD_ID].ToString());
                    }
                    if (corpRewardInfo.CorporateRewardID != 0)
                    {
                        corporateRewardID = mgr.UpdateCorporateReward(corpRewardInfo);
                    }
                    else
                    {
                        corporateRewardID = mgr.InsertCorporateReward(corpRewardInfo);
                    }
                    if (corporateRewardID != 0 && corporateRewardID != -1 && corporateRewardID != -2)
                    {
                        lblError.Text = Resources.Resource.CorporateReward_Success;
                        RefreshGridView();
                    }
                    else
                    {
                        if (corporateRewardID == -1)
                        {
                            lblError.Text = Resources.Resource.CorporateRewardExist;
                        }
                        else if (corporateRewardID == -2)
                        {
                            lblError.Text = Resources.Resource.CompanyCodeExist;
                        }
                        else
                        {
                            lblError.Text = Resources.Resource.CorporateReward_Error;
                        }
                    }

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), Resources.Resource.HIDE_PROGRESS_BAR, "HideProgressBar();", true);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Resources.Resource.SAVE_CLICK, Resources.Resource.ADD_EDIT_CORPORATE_REWARD, ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), Resources.Resource.HIDE_PROGRESS_BAR, "HideProgressBar();", true);
            }
        }
        private bool ValidateInputs()
        {
            if (IsInvalidEmailID(txtCompanyEmail, "Company Email")) return false;
            if (IsInvalidPhoneNumber(txtCompanyPhone, "Company Phone")) return false;
            if (IsInvalidCorporateReward(txtCorpReward, "Corporate Reward name ")) return false;
            if (IsInvalidCompanyCode(txtCompanyCode, "Company Code")) return false;
            if (IsInvalidUrl(txtCompanyWebsite, "Company Website")) return false;
            return true;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {  
            RefreshGridView();
        }
        #endregion

        #region Private Methods
        private void ResetControls()
        {
            txtCorpReward.Text = String.Empty;
            txtDesc.Text = String.Empty;
            chkActive.Checked = true;
            txtCompanyName.Text = String.Empty;
            txtCompanyCode.Text = String.Empty;
            txtCompanyContact.Text = String.Empty;
            txtAddress1.Text = String.Empty;
            txtAddress2.Text = String.Empty;
            txtCity.Text = String.Empty;
            txtZipCode.Text = String.Empty;
            txtCompanyEmail.Text = String.Empty;
            txtCompanyWebsite.Text = String.Empty;
            txtCompanyPhone.Text = String.Empty;
            txtCompanyContact.Text = String.Empty;
            // lblError.Visible = false;
            GetCountryCode(Convert.ToInt64(Session["DefaultProp"]), null);
            GetStateCode(Convert.ToInt64(ddlcountry.SelectedValue));
            CorporateRewardManager mgr = new CorporateRewardManager();
            List<Property> notIncludedEvents = mgr.GetAllRedemptionLocations();
            List<PropertyToList> notIncludedProperties = notIncludedEvents.Select(x => new PropertyToList
            {
                PropertyID = x.IsPropertyGroup ? x.PropertyId + "#PG" : x.PropertyId + "#PP",
                PropertyName = x.PropertyName
            }).ToList();
            List<PropertyToList> includedEvents = new List<PropertyToList>();
            BindRedemptionLocationListBox(includedEvents, notIncludedProperties);
        }
        private bool IsInvalidEmailID(TextBox one, string Msg)
        {
            try
            {
                const string regexEmail = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
                if (!string.IsNullOrEmpty(one.Text.Trim()) && !Regex.IsMatch(one.Text.Trim(), regexEmail))
                {
                    lblError.Visible = true;
                    lblError.Text = Msg + " is invalid";
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsInvalidEmailID", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
                return true;
            }
        }
        private bool IsInvalidPhoneNumber(TextBox one, string Msg)
        {
            try
            {
                if (!string.IsNullOrEmpty(one.Text.Trim()))
                {
                    string unmaskedPhone = UnmaskedPhoneString(one.Text);
                    if (string.IsNullOrWhiteSpace(unmaskedPhone) || unmaskedPhone.Length != 10)
                    {
                        lblError.Visible = true;
                        lblError.Text = Msg + " is invalid";
                        return true;
                    }
                    else if (IsValidLong(unmaskedPhone))
                    {
                        lblError.Visible = true;
                        lblError.Text = Msg + " is invalid";
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsInvalidPhoneNumber", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
                return true;
            }
        }

        private bool IsInvalidUrl(TextBox one, string Msg)
        {
            try
            {
                const string regexUrl = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
                if (!string.IsNullOrEmpty(one.Text.Trim()) && !Regex.IsMatch(one.Text.Trim(), regexUrl))
                {
                    lblError.Visible = true;
                    lblError.Text = Msg + " is invalid";
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsInvalidUrl", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
                return true;
            }
        }

        public static bool IsValidLong(string ValueToValidate)
        {
            long value;
            if (!Int64.TryParse(ValueToValidate, out value))
            {              
                return true;
            }
            return false;
        }

        private bool IsInvalidCorporateReward(TextBox one, string msg)
        {
            try
            {
                if (string.IsNullOrEmpty(one.Text.Trim()))
                {
                    lblError.Visible = true;
                    lblError.Text = msg + " is required";
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsInvalidPhoneNumber", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
                return true;
            }
        }

        private void DisplayCorporateReward(long CorporateRewardID)
        {
            try
            {
                ResetControls();
                if (CorporateRewardID != 0)
                {
                    CorporateRewardManager mgr = new CorporateRewardManager();
                    List<CorporateRewardInfo> lstcorpReward = new List<CorporateRewardInfo>();
                    CorporateRewardInfo corpReward = new CorporateRewardInfo();
                    lstcorpReward = mgr.GetCorporateReward(CorporateRewardID);

                    List<Property> IncludedEvents = mgr.GetPropertyCorporateRewardMapping(CorporateRewardID);
                    List<Property> notIncludedEvents = mgr.GetAllRedemptionLocations();
                    notIncludedEvents.RemoveAll(x => IncludedEvents.Exists(y => (x.PropertyId == y.PropertyId && x.PropertyName == y.PropertyName)));

                    List<PropertyToList> notIncludedProperties = notIncludedEvents.Select(x => new PropertyToList
                    {
                        PropertyID = x.IsPropertyGroup ? x.PropertyId + "#PG" : x.PropertyId + "#PP",
                        PropertyName = x.PropertyName
                    }).ToList();
                    List<PropertyToList> includedEvents = IncludedEvents.Select(x => new PropertyToList
                    {
                        PropertyID = x.IsPropertyGroup ? x.PropertyId + "#PG" : x.PropertyId + "#PP",
                        PropertyName = x.PropertyName
                    }).ToList();


                    BindRedemptionLocationListBox(includedEvents, notIncludedProperties);

                    if (lstcorpReward != null && lstcorpReward.Count > 0)
                    {
                        corpReward = lstcorpReward[0];
                        SetCorporateRewardValues(corpReward);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DisplayCorporateReward", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
            }
        }
        private void SetCorporateRewardValues(CorporateRewardInfo corpReward)
        {
            if (corpReward != null)
            {
                txtCorpReward.Text = corpReward.Name;
                chkActive.Checked = corpReward.Active;
                txtDesc.Text = corpReward.Description;
                txtCompanyName.Text = corpReward.CompanyName;
                txtCompanyCode.Text = corpReward.CompanyCode;
                txtAddress1.Text = corpReward.Address1;
                txtAddress2.Text = corpReward.Address2;
                txtAddress3.Text = corpReward.Address3;
                txtCity.Text = corpReward.City;
                txtZipCode.Text = corpReward.Zip;
                txtCompanyEmail.Text = corpReward.Email;
                txtCompanyWebsite.Text = corpReward.Website;
                if (!String.IsNullOrEmpty(corpReward.Phone))
                {
                    corpReward.Phone = Regex.Replace(corpReward.Phone, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
                }
                txtCompanyPhone.Text = corpReward.Phone;
                txtCompanyContact.Text = corpReward.Contact;

                //Set the selected country.
                if (corpReward.Country != null && !String.IsNullOrEmpty(corpReward.Country.ToString()))
                {
                    if (ddlcountry.Items.FindByText(corpReward.Country.ToString()) != null)
                    {
                        ddlcountry.SelectedIndex = ddlcountry.Items.IndexOf(ddlcountry.Items.FindByText(corpReward.Country.ToString()));
                    }
                }
                else
                {
                    ddlcountry.SelectedValue = "0";
                }

                //Set the Selected State
                if (ddlcountry.SelectedValue == "0")
                {
                    ddlState.SelectedValue = "0";
                }
                else
                {
                    GetStateCode(Convert.ToInt64(ddlcountry.SelectedValue));
                    if (ddlState.Items.FindByText(corpReward.State.ToString()) != null)
                    {
                        ddlState.SelectedIndex = ddlState.Items.IndexOf(ddlState.Items.FindByText(corpReward.State.ToString()));
                    }
                }

                //Getting associated properties to the corporate Reward
                //List<Property> notIncludedEvents = mgr.GetRedemptionLocations();
                //List<Property> associatedProperties = mgr.GetPropertyCorporateRewardMapping(CorporateRewardID);
                //includedEvents = (associatedProperties != null && associatedProperties.Count > 0) ? associatedProperties : new List<Property>();
                //if (includedEvents.Count > 0)
                //    notIncludedEvents.RemoveAll(x => includedEvents.Any(y => y.PropertyId == x.PropertyId));

                ////Bind List boxes
                //BindRedemptionLocationListBox(includedEvents, notIncludedEvents);
            }
        }
        private void GetCountryCode(long? propertyId = null, long? countryCodeId = null)
        {
            try
            {
                DataSet ds = UpdateContactInformationDAL.GetCountryCodeList(propertyId, countryCodeId);
                if (ds != null && ds.Tables[0] != null)
                {
                    BindDropDown(ddlcountry, ds.Tables[0], "CountryCodeID", "CountryName");
                    var results = from row in ds.Tables[0].AsEnumerable()
                                  where row.Field<int>("DefaultCountry").Equals(1)
                                  select row.Field<Int64>("CountryCodeID");
                    ddlcountry.SelectedValue = results.ToList()[0].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCountryCode", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
            }
        }
        private void GetStateCode(long CountryCodeID)
        {
            try
            {
                DataSet ds = UpdateContactInformationDAL.GetStateCodeList(CountryCodeID);
                if (CountryCodeID > 0)
                {               
                    if (ds != null && ds.Tables[0] != null)
                    {
                        BindDropDown(ddlState, ds.Tables[0], "StateCodeID", "StateCodeDesc");
                    }
                }
                else
                {
                    BindDropDown(ddlState, ds.Tables[0], "StateCodeID", "StateCodeDesc");

                }
            }
            catch (Exception ex)
            {

                ErrorLoggerDAL.ErrorLog("GetStateCode", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
            }
        }
        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text;
                drpObject.DataValueField = value;
                drpObject.DataBind();
                var li = new ListItem { Text = customSelectText, Value = "0" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", "Add Corporate Rewards Page", ex.Message);
            }
        }

        private string UnmaskedPhoneString(string phoneNumber)
        {
            return phoneNumber.Replace("(", string.Empty).Replace("-", string.Empty).Replace(")", string.Empty).Replace(" ", string.Empty);
        }

        private void RefreshGridView()
        {
            if (string.IsNullOrEmpty(Page.ClientQueryString))
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "redirectPage", "redirectPage();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "closePopUp", "closePopUp();", true);                
            }
        }

        /// <summary>
        /// Determines whether [is invalid company code] [the specified companycode].
        /// </summary>
        /// <param name="companycode">The companycode.</param>
        /// <param name="msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is invalid company code] [the specified companycode]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsInvalidCompanyCode(TextBox companycode, string msg)
        {
            try
            {
                if (string.IsNullOrEmpty(companycode.Text.Trim()))
                {
                    lblError.Visible = true;
                    lblError.Text = msg + " is required";
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsInvalidCompanyCode", "uc_AddEditCorporateReward.ascx.cs", ex.Message);
                return true;
            }
        }

        #endregion
    }

    class PropertyToList
    {
        public string PropertyID { get; set; }
        public string PropertyName { get; set; }
    }
}