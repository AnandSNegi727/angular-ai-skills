using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Web.UI.MobileControls;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using ATI.Loyalty.WebApp.Utitlity;
using System.Collections.Generic;
using Label = System.Web.UI.WebControls.Label;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class ManagePlayerInterests : BasePage
    {
        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        string UserName = string.Empty;
        bool _disableAllPreferenceGrid = false;
        PreferenceDAL objPreferenceDal = new PreferenceDAL();
        private static bool IsAdGroupProperty = false;

        private CurrentPreferenceDetails SelectedPreference
        {
            get
            {
                return (ViewState["IsOriginalPreference"] != null) ? (CurrentPreferenceDetails)ViewState["IsOriginalPreference"] : null;
            }
            set
            {
                ViewState["IsOriginalPreference"] = value;
            }
        }

        private string _viewedPreferenceIDs
        {
            get
            {
                return ViewState["ViewedPreferenceID"] as string;
            }
            set
            {
                ViewState["ViewedPreferenceID"] = value;
            }
        }

        private string _allPreferenceIDs
        {
            get
            {
                return ViewState["AllPreferenceID"] as string;
            }
            set
            {
                ViewState["AllPreferenceID"] = value;
            }
        }

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("MANAGEPLAYERINTEREST,MANAGEPLAYERPREFERENCE", "MANAGE PLAYER INTERESTS", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                if (Session["UserSessionData"] == null)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "LogoutToMain();", true);
                }
                else
                {
                    _objGetSessionInfo = new SessionInfo();
                    if (Session["UserSessionData"] != null)
                    {
                        _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                    }
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    if (!_objGroupPermission.MANAGEPLAYERINTEREST && !_objGroupPermission.MANAGEPLAYERPREFEERENCE)
                    {
                        string Msg = "User does not have permissions to use this function";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Manage Player Interests", "PumaMessage('" + Msg + "', 'Manage Player Interests');", true);
                        //return;
                    }
                    else
                    {
                        if (_objGroupPermission.MANAGEPLAYERINTEREST)
                        {
                            pnlInterest.Visible = true;
                            btnTabInterest.CssClass = "nav-link active";
                            btnTabPreference.CssClass = "nav-link";
                        }
                        else if (!_objGroupPermission.MANAGEPLAYERINTEREST && _objGroupPermission.MANAGEPLAYERPREFEERENCE)
                        {
                            pnlPrefrence.Visible = true;
                            btnTabPreference.CssClass = "nav-link active";
                            btnTabInterest.CssClass = "nav-link";
                        }
                    }

                    try
                    {
                        hdnTopPreferenceThread.Value = "";
                        if (!IsPostBack)
                        {
                            getInterests();
                            ToggleControl(false);
                            #region Preference
                            if (!_objGroupPermission.MANAGEPLAYERPREFEERENCE)
                            {
                                btnTabPreference.Visible = false;
                                pnlPrefrence.Visible = false;
                            }

                            if (_objGroupPermission.PREFERENCEVIEWALL || _objGroupPermission.PREFERENCEVIEWDEFAULTPROP)
                            {
                                BindProperty();
                                long? PropertyId = null;
                                BindCategory(PropertyId);
                                BindAllPreferences(Convert.ToInt64(Session["PlayerId"]), null, null);
                            }
                            else
                            {
                                btnTabPreference.Visible = false;
                                pnlPrefrence.Visible = false;
                                btnTabInterest.CssClass = "nav-link";
                                btnTabPreference.CssClass = "nav-link";
                            }
                            if (!_objGroupPermission.MANAGEPLAYERINTEREST)
                            {
                                btnTabInterest.Visible = false;
                                pnlInterest.Visible = false;
                                btnTabPreference.CssClass = "nav-link";
                                btnTabInterest.CssClass = "nav-link";
                            }
                            else
                            {
                                pnlPrefrence.Visible = false;
                            }

                            hdnCurrentUser.Value = _objGetSessionInfo.LoginName;
                            ViewState["AdGroupPreoperties"] = objPreferenceDal.ADGroupUserPropertyAccess(_objGetSessionInfo.ADGroups);

                            #endregion
                        }

                        if (_objGroupPermission.PREFERENCEVIEWALL && (!_objGroupPermission.PREFERENCEADDALL && _objGroupPermission.PREFERENCEADDDEFAULT))
                        {
                            List<PreferenceProperty> lstAdProperties = (List<PreferenceProperty>)ViewState["AdGroupPreoperties"];
                            if (lstAdProperties.Where(x => x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue)).Count() > 0)
                            {
                                lnkAddPreference.Enabled = true;
                            }
                            else
                            {
                                lnkAddPreference.Enabled = false;
                            }

                        }
                        if (!_objGroupPermission.PREFERENCEVIEWALL && (!_objGroupPermission.PREFERENCEADDALL && _objGroupPermission.PREFERENCEADDDEFAULT))
                        {
                            List<PreferenceProperty> lstAdProperties = (List<PreferenceProperty>)ViewState["AdGroupPreoperties"];
                            if (lstAdProperties.Where(x => x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue)).Count() > 0)
                            {
                                lnkAddPreference.Enabled = true;
                            }
                            else
                            {
                                lnkAddPreference.Enabled = false;
                            }
                        }

                        if ((!_objGroupPermission.PREFERENCEVIEWALL && !_objGroupPermission.PREFERENCEADDALL) && (_objGroupPermission.PREFERENCEVIEWDEFAULTPROP && _objGroupPermission.PREFERENCEADDDEFAULT))
                        {
                            lnkAddPreference.Enabled = true;
                        }
                        if (_objGroupPermission.PREFERENCEADDALL)
                        {
                            lnkAddPreference.Enabled = true;
                        }
                        if (_objGroupPermission.PREFERENCEDELETEOTHERALL)
                            hdndeleteotherall.Value = "1";
                        else
                            hdndeleteotherall.Value = "0";

                    }

                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "Manage Player Interests", ex.Message);
                    }
                }
            }

        }
        #endregion Page Load

        #region GET NON SELECTED INTERESTS

        private void getInterests()
        {
            try
            {
                lstNonSelectedInterest.Items.Clear();
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                PlayerInterestDAL objPlayerInterest = new PlayerInterestDAL();
                if (objSessionInfo.GlobalPrivilege)
                {
                    DataSet dsNonSelectedInterests = objPlayerInterest.GetAllInterest(Convert.ToInt64(Session["PlayerId"]));

                    DataSet dsSelectedInterests = objPlayerInterest.GetAllPlayerInterest(Convert.ToInt64(Session["PlayerId"]));

                    BindNonSelected(dsNonSelectedInterests);
                    BindSelected(dsSelectedInterests);

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getInterests", "ManagePlayerInterests", ex.Message);

            }
        }

        private void BindNonSelected(DataSet ds)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstNonSelectedInterest.DataSource = ds;
                lstNonSelectedInterest.DataTextField = "Name";
                lstNonSelectedInterest.DataValueField = "ID";
                lstNonSelectedInterest.DataBind();
            }

        }

        private void BindSelected(DataSet ds)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstSelectedInterest.DataSource = ds;
                lstSelectedInterest.DataTextField = "Name";
                lstSelectedInterest.DataValueField = "ID";
                lstSelectedInterest.DataBind();

                if (lstSelectedInterest.Items.Count > 0)
                {
                    foreach (ListItem item in lstSelectedInterest.Items)
                    {
                        item.Selected = true;
                    }
                }
            }

        }

        #endregion GET NON SELECTED INTERESTS

        #region Move Interests Items

        protected void btnAddInterest_Click(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            MoveInterestItems(true);
        }

        protected void btnAddAllInterest_Click(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            MoveAllInterestItems(true);
        }

        protected void btnRemoveInterest_Click(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            MoveInterestItems(false);
        }

        protected void btnRemoveAllInterest_Click(object sender, EventArgs e)
        {

            btnSave.Visible = true;
            MoveAllInterestItems(false);
        }

        #endregion Move Interests Items

        #region Private methods

        private void MoveInterestItems(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstNonSelectedInterest.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstNonSelectedInterest.Items[i].Selected)
                        {
                            lstSelectedInterest.Items.Add(lstNonSelectedInterest.Items[i]);
                            lstSelectedInterest.ClearSelection();
                            lstNonSelectedInterest.Items.Remove(lstNonSelectedInterest.Items[i]);

                            MarkSelected(lstSelectedInterest);
                        }
                    }
                }

                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstSelectedInterest.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstSelectedInterest.Items[i].Selected)
                        {
                            lstNonSelectedInterest.Items.Add(lstSelectedInterest.Items[i]);
                            lstNonSelectedInterest.ClearSelection();
                            lstSelectedInterest.Items.Remove(lstSelectedInterest.Items[i]);
                        }

                    }
                }
                ToggleControl(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveInterestItems", "ManagePlayerInterests", ex.Message);

            }
        }

        private void MoveAllInterestItems(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = lstNonSelectedInterest.Items.Count - 1; i >= 0; i--)
                    {
                        lstSelectedInterest.Items.Add(lstNonSelectedInterest.Items[i]);
                        lstSelectedInterest.ClearSelection();
                        lstNonSelectedInterest.Items.Remove(lstNonSelectedInterest.Items[i]);

                        MarkSelected(lstSelectedInterest);
                    }

                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstSelectedInterest.Items.Count - 1; i >= 0; i--)
                    {
                        lstNonSelectedInterest.Items.Add(lstSelectedInterest.Items[i]);
                        lstNonSelectedInterest.ClearSelection();
                        lstSelectedInterest.Items.Remove(lstSelectedInterest.Items[i]);

                    }
                }
                ToggleControl(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveAllInterestItems", "ManagePlayerInterests", ex.Message);

            }
        }

        private void MarkSelected(ListBox lstSelectedInterest)
        {
            if (lstSelectedInterest.Items.Count > 0)
            {
                foreach (ListItem item in lstSelectedInterest.Items)
                {
                    item.Selected = true;
                }
            }
        }

        private void ToggleControl(bool value)
        {
            if (value)
            {
                btnSave.Visible = true;
                btnCancel.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
                btnCancel.Visible = false;
            }
        }

        #endregion Private methods

        #region Save Cancel

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                long saved;
                string strInterestIds = "";
                for (int i = lstSelectedInterest.Items.Count - 1; i >= 0; i--)
                {
                    strInterestIds = strInterestIds + lstSelectedInterest.Items[i].Value.ToString() + ",";
                }
                if (strInterestIds != "")
                {
                    strInterestIds = strInterestIds.Substring(0, strInterestIds.Length - 1);
                }

                PlayerInterestDAL objPlayerInterest = new PlayerInterestDAL();

                saved = objPlayerInterest.Interest_InsAndUpdate(Convert.ToInt64(Session["PlayerId"]), strInterestIds, UserName);
                //System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                ToggleControl(false);
                getInterests();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManagePlayerInterests", ex.Message);
            }

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            getInterests();
            ToggleControl(false);
        }
        #endregion Save Cancel

        #region Prefrences

        protected void btnTabInterest_Click(object sender, EventArgs e)
        {
            pnlInterest.Visible = true;
            pnlPrefrence.Visible = false;
            btnTabInterest.AddCssClass("active");
            btnTabPreference.RemoveCssClass("active");
        }

        protected void btnTabPreference_Click(object sender, EventArgs e)
        {
            pnlPrefrence.Visible = true;
            pnlInterest.Visible = false;
            btnTabPreference.AddCssClass("active");
            btnTabInterest.RemoveCssClass("active");
        }

        private void ReloadViewMode()
        {
            try
            {
                ulViewPreference.Visible = true;
                ulAddPreference.Visible = false;
                BindPreference();
                txtAddPreference.Text = string.Empty;
                txtAddPreference.Visible = false;
                grdSelectedPreferenceThread.DataSource = null;
                grdSelectedPreferenceThread.DataBind();
                grdSelectedPreferenceThread.Visible = true;
                _disableAllPreferenceGrid = false;
                grdAllPreferences.Enabled = true;
                lnkEditPreference.Enabled = false;
                lnkDeletePreference.Enabled = false;
                lnkReply.Enabled = false;
                ddlProperty.Enabled = true;
                ddlCategory.Enabled = true;
                dvPreferenceHistory.Visible = false;
                lblEditedBy.Text = string.Empty;
                lblAddedBy.Text = string.Empty;
                lblErrorMessage.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReloadViewMode", "ViewPreferencePopup", ex.Message);
            }
        }

        private void DisableFilter()
        {
            ddlProperty.Enabled = false;
            ddlCategory.Enabled = false;
        }

        private bool ValidatePreferences()
        {
            try
            {
                if (FormValidator.IsRequired(txtAddPreference, lblErrorMessage, "Comment text")) return false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidatePreferences", "ViewPreferencesPopup", ex.Message);
            }
            return true;
        }

        protected void lnkAddPreference_OnClick(object sender, EventArgs e)
        {
            try
            {
                ReloadViewMode();
                hdnIsReply.Value = "0";
                grdSelectedPreferenceThread.Visible = false;
                txtAddPreference.Visible = true;
                ulViewPreference.Visible = false;
                ulAddPreference.Visible = true;
                grdAllPreferences.Enabled = false;
                _disableAllPreferenceGrid = true;
                dvPreferenceHistory.Visible = true;
                lblErrorMessage.Text = string.Empty;
                txtAddPreference.Focus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkAddPreference_OnClick", "ManagePlayerInterests", ex.Message);
            }
        }

        protected void lnkEditPreference_OnClick(object sender, EventArgs e)
        {
            DisableFilter();
            try
            {
                if (!string.IsNullOrEmpty(hdnPreferenceEntryID.Value))
                {
                    grdSelectedPreferenceThread.Visible = false;
                    txtAddPreference.Visible = true;
                    ulViewPreference.Visible = false;
                    ulAddPreference.Visible = true;
                    grdAllPreferences.Enabled = false;
                    _disableAllPreferenceGrid = true;
                    dvPreferenceHistory.Visible = true;
                    PreferenceDAL dal = new PreferenceDAL();
                    var PreferenceEntryDetails = dal.GetPreferenceEntryByKey(Convert.ToInt64(hdnPreferenceEntryID.Value));
                    if (PreferenceEntryDetails != null && PreferenceEntryDetails.Tables.Count > 0 && PreferenceEntryDetails.Tables[0].Rows.Count > 0)
                    {
                        if (_objGroupPermission.PREFERENCEEDITALL && SelectedPreference.PreferenceEntryID == Convert.ToInt64(hdnPreferenceEntryID.Value))
                        {
                            ddlProperty.Enabled = false;
                            ddlCategory.Enabled = false;
                        }

                        txtAddPreference.Text = PreferenceEntryDetails.Tables[0].Rows[0]["Preference"].ToString();
                        lblAddedBy.Text = "Added By " + PreferenceEntryDetails.Tables[0].Rows[0]["CreatedBy"].ToString() + "On " + PreferenceEntryDetails.Tables[0].Rows[0]["CreatedDate"].ToString();

                        if (PreferenceEntryDetails.Tables[0].Rows[0]["UpdatedDate"] != null && PreferenceEntryDetails.Tables[0].Rows[0]["UpdatedDate"] is DateTime)
                        {
                            lblEditedBy.Text = "Edited By " + PreferenceEntryDetails.Tables[0].Rows[0]["UpdatedBy"].ToString() + "On " + PreferenceEntryDetails.Tables[0].Rows[0]["UpdatedDate"].ToString();
                        }
                    }
                    else
                    {
                        ReloadViewMode();
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkEditPreference_OnClick", "ManagePlayerInterests", ex.Message);
            }
        }

        protected void lnkDeletePreference_OnClick(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(hdnPreferenceEntryID.Value) && SelectedPreference != null)
            {
                try
                {
                    if (SelectedPreference.PreferenceEntryID != Convert.ToInt64(hdnPreferenceEntryID.Value))
                    {
                        CurrentPreferenceDetails Preference = SelectedPreference;
                        Preference.Active = false;
                        Preference.UpdatedBy = _objGetSessionInfo.LoginName;
                        Preference.UpdatedDate = DateTime.Now;
                        Preference.PreferenceEntryID = Convert.ToInt64(hdnPreferenceEntryID.Value);
                        long result = objPreferenceDal.UpdatePreferenceEntry(Preference);

                    }
                    else if (!string.IsNullOrEmpty(hdnPreferenceID.Value))
                    {
                        CurrentPreferenceDetails Preference = SelectedPreference;
                        Preference.Active = false;
                        Preference.UpdatedDate = DateTime.Now;
                        Preference.UpdatedBy = _objGetSessionInfo.LoginName;
                        if (Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                            Preference.PropertyID = Convert.ToInt64(ddlProperty.SelectedValue);

                        long? CategoryID = null;
                        if (Convert.ToInt64(ddlCategory.SelectedValue) > 0)
                            CategoryID = Convert.ToInt64(ddlProperty.SelectedValue);
                        long result = objPreferenceDal.Update_Preference(Preference, CategoryID, false);
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("lnkDeletePreference_OnClick", "ManagePlayerInterestPreference", ex.Message);
                }
                ddlProperty.SelectedValue = "0";
                long? PropertyID = null;
                BindCategory(PropertyID);
                ReloadViewMode();
            }
        }

        protected void lnkReply_OnClick(object sender, EventArgs e)
        {
            DisableFilter();
            grdSelectedPreferenceThread.Visible = false;
            txtAddPreference.Visible = true;
            ulViewPreference.Visible = false;
            ulAddPreference.Visible = true;
            grdAllPreferences.Enabled = false;
            _disableAllPreferenceGrid = true;
            dvPreferenceHistory.Visible = true;
            txtAddPreference.Focus();
            try
            {
                if (!string.IsNullOrEmpty(hdnPreferenceID.Value))
                {
                    var PreferenceDetail = objPreferenceDal.GetByKey(Convert.ToInt32(hdnPreferenceID.Value));
                    if (PreferenceDetail != null && PreferenceDetail.Tables.Count > 0 && PreferenceDetail.Tables[0].Rows.Count > 0)
                    {
                        ddlProperty.Enabled = false;
                        ddlCategory.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkReply_OnClick", "ManagePlayerInterestPreference", ex.Message);
            }
        }

        protected void lnkCancel_OnClick(object sender, EventArgs e)
        {
            ReloadViewMode();
        }

        protected void lnkSavePreference_OnClick(object sender, EventArgs e)
        {
            try
            {
                if (ValidatePreferences())
                {
                    if (!string.IsNullOrEmpty(hdnIsReply.Value))
                    {
                        if (hdnIsReply.Value == "0")
                        {
                            PreferenceEntity preference = new PreferenceEntity();
                            preference.PlayerID = Convert.ToInt64(Session["PlayerId"]);
                            if (Convert.ToInt64(ddlCategory.SelectedValue) > 0)
                                preference.PreferenceCategoryID = Convert.ToInt64(ddlCategory.SelectedValue);
                            preference.CreatedBy = _objGetSessionInfo.LoginName;
                            if (Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                                preference.PropertyID = Convert.ToInt64(ddlProperty.SelectedValue);
                            long result1 = objPreferenceDal.Create_Preference(preference, _objGetSessionInfo.LoginName, txtAddPreference.Text); // Verified
                            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                        }
                        else if (hdnIsReply.Value == "1")
                        {
                            PreferenceEntryEntity Preference = new PreferenceEntryEntity
                            {
                                PreferenceEntryDate = DateTime.Now,
                                CreatedDate = DateTime.Now,
                                Active = true,
                                PreferenceID = Convert.ToInt64(hdnPreferenceID.Value),
                                User = _objGetSessionInfo.LoginName,
                                Preference = txtAddPreference.Text.ToString(),
                                CreatedBy = _objGetSessionInfo.LoginName,
                            };
                            long result = objPreferenceDal.InsertPreferenceEntry(Preference);
                        }
                        else if (hdnIsReply.Value == "2")
                        {
                            if (SelectedPreference.PreferenceEntryID == Convert.ToInt64(hdnPreferenceEntryID.Value))
                            {
                                CurrentPreferenceDetails Preference = new CurrentPreferenceDetails
                                {
                                    Preference = txtAddPreference.Text.Trim(),
                                    PreferenceEntryID = Convert.ToInt64(hdnPreferenceEntryID.Value),
                                    UpdatedBy = _objGetSessionInfo.LoginName,
                                    UpdatedDate = DateTime.Now,
                                    User = _objGetSessionInfo.LoginName,
                                    Edited = true,
                                    Active = true,
                                    PreferenceID = SelectedPreference.PreferenceID
                                };
                                if (Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                                    Preference.PropertyID = Convert.ToInt64(ddlProperty.SelectedValue);

                                long? PreferenceCategoryID = null;
                                if (Convert.ToInt64(ddlCategory.SelectedValue) > 0)
                                    PreferenceCategoryID = Convert.ToInt64(ddlCategory.SelectedValue);
                                long result = objPreferenceDal.Update_Preference(Preference, PreferenceCategoryID, true);
                            }
                            else
                            {
                                CurrentPreferenceDetails Preference = new CurrentPreferenceDetails
                                {
                                    Preference = txtAddPreference.Text.Trim(),
                                    PreferenceEntryID = Convert.ToInt64(hdnPreferenceEntryID.Value),
                                    UpdatedBy = _objGetSessionInfo.LoginName,
                                    UpdatedDate = DateTime.Now,
                                    User = _objGetSessionInfo.LoginName,
                                    Edited = true,
                                    Active = true
                                };
                                long result = objPreferenceDal.UpdatePreferenceEntry(Preference);
                            }
                        }
                        ddlProperty.SelectedValue = "0";
                        long? PropertyID = null;
                        BindCategory(PropertyID);
                        ReloadViewMode();
                    }
                }
                else
                {
                    _disableAllPreferenceGrid = true;
                    grdAllPreferences.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkSaveComment_Click", "ViewCommentPopup", ex.Message);
            }
        }

        #region BindDropdowns/Grids

        protected void BindProperty()
        {
            ADGroupLocationDAL dal = new ADGroupLocationDAL();
            try
            {
                List<PreferenceProperty> lstProperty = new List<PreferenceProperty>();
                if (_objGroupPermission.PREFERENCEVIEWALL)
                    lstProperty = objPreferenceDal.GetAllActiveProperty();
                else
                {
                    lstProperty = objPreferenceDal.ADGroupUserPropertyAccess(_objGetSessionInfo.ADGroups);
                }

                lstProperty = lstProperty.OrderBy(x => x.PropertyName).ToList();
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataSource = lstProperty;
                ddlProperty.DataBind();
                ddlProperty.Items.Insert(0, new ListItem("ALL", "0"));
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindddlLocation", "ViewCommentPopup", ex.Message);
            }
        }

        protected void BindCategory(long? PropertyID)
        {
            try
            {
                var preferenceCategories = objPreferenceDal.GetCategoryByPropertyID(PropertyID);
                ddlCategory.DataTextField = "Name";
                ddlCategory.DataValueField = "ID";
                ddlCategory.DataSource = preferenceCategories;
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new ListItem("ALL", "0"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindCategory", "ManagePlayerInterestPreferences", ex.Message);
            }
        }

        protected void BindAllPreferences(long PlayerID, long? PropertyID, long? CategoryID, bool ADGroups = false)
        {
            try
            {
                DataSet Preferences = objPreferenceDal.GetActive(Convert.ToInt64(Session["PlayerId"]), PropertyID, CategoryID, _objGetSessionInfo.ADGroups, _objGetSessionInfo.LoginName, ADGroups);
                grdAllPreferences.DataSource = Preferences;
                grdAllPreferences.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAllPreference", "ViewPreferencePopup", ex.Message);
            }
        }
        #endregion

        protected void ddlProperty_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            long? PropertyID = null;
            if (Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                PropertyID = Convert.ToInt64(ddlProperty.SelectedValue);
            BindCategory(PropertyID);

            ReloadViewMode();
            if (!_objGroupPermission.PREFERENCEADDALL && _objGroupPermission.PREFERENCEADDDEFAULT)
            {
                List<PreferenceProperty> lstAdProperties = (List<PreferenceProperty>)ViewState["AdGroupPreoperties"];
                if (lstAdProperties.Where(x => x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue)).Count() > 0)
                {
                    lnkAddPreference.Enabled = true;
                }
                else
                {
                    lnkAddPreference.Enabled = false;
                }
            }
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "CallMyFunction", "DisablelnkButtons()", true);
        }

        protected void ddlCategory_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadViewMode();
        }

        protected override void Render(HtmlTextWriter writer)
        {

            try
            {
                foreach (GridViewRow row in grdAllPreferences.Rows)
                {
                    if (_disableAllPreferenceGrid != true)
                    {
                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                            row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                            row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdAllPreferences,
                                "SelectRow$" + ((HiddenField)row.FindControl("hdnID")).Value, true);

                        }
                    }
                }

                foreach (GridViewRow row in grdSelectedPreferenceThread.Rows)
                {
                    if (_disableAllPreferenceGrid != true)
                    {
                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                            row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                            row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdSelectedPreferenceThread,
                                "SelectRow$" + ((HiddenField)row.FindControl("hdnPreferenceEntryID")).Value, true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Render", "ViewPreferencePopup", ex.Message);
            }

            base.Render(writer);
        }

        private void SelectGridRow(long id, bool isEventGrid = true)
        {
            try
            {
                if (isEventGrid)
                {
                    grdAllPreferences.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
                    {
                        if (x.RowType == DataControlRowType.DataRow)
                        {
                            var hdnId = x.FindControl("hdnID") as HiddenField;
                            if (hdnId != null && hdnId.Value == id.ToString())
                            {
                                x.Cells[0].BackColor = ColorTranslator.FromHtml("#A1DCF2");
                            }
                            else
                            {
                                x.Cells[0].BackColor = Color.White;
                            }
                        }
                    });
                }
                else
                {
                    grdSelectedPreferenceThread.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
                    {
                        
                        if (x.RowType == DataControlRowType.DataRow)
                        {
                            var hdnPreferenceEntryID = x.FindControl("hdnPreferenceEntryID") as HiddenField;
                            if (hdnPreferenceEntryID != null && hdnPreferenceEntryID.Value == id.ToString())
                            {
                                x.Cells[0].BackColor = ColorTranslator.FromHtml("#A1DCF2");
                            }
                            else
                            {
                                x.Cells[0].BackColor = Color.White;
                            }                                
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SelectGridRow", "ViewPreferencePopup", ex.Message);
            }
        }

        private void BindOriginalPreferences(long PreferenceID)
        {
            PreferenceDAL dal = new PreferenceDAL();
            List<PreferenceProperty> lstAdProperties = (List<PreferenceProperty>)ViewState["AdGroupPreoperties"];
            try
            {
                var originalPreferences = dal.GetPreferenceEntryByPreference(PreferenceID);
                if (originalPreferences != null && originalPreferences.Tables.Count > 0 && originalPreferences.Tables[0].Rows.Count > 0)
                {
                    hdnTopPreferenceThread.Value = Convert.ToString(originalPreferences.Tables[0].Rows[0]["ID"]);
                    grdSelectedPreferenceThread.DataSource = originalPreferences;
                    grdSelectedPreferenceThread.DataBind();
                    BindProperty();
                    if (originalPreferences.Tables.Count > 0 && originalPreferences.Tables[0].Rows.Count > 0)
                        ddlProperty.SelectedValue = originalPreferences.Tables[0].Rows[0]["PropertyID"] == DBNull.Value
                            ? "0"
                            : Convert.ToString(originalPreferences.Tables[0].Rows[0]["PropertyID"]);
                    else
                    {
                        ddlProperty.SelectedValue = "0";
                    }

                    if (Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                        BindCategory(Convert.ToInt64(ddlProperty.SelectedValue));

                    if (originalPreferences.Tables.Count > 0 && originalPreferences.Tables[0].Rows.Count > 0)
                        ddlCategory.SelectedValue = originalPreferences.Tables[0].Rows[0]["PreferenceCategoryID"] == DBNull.Value
                            ? "0"
                            : Convert.ToString(originalPreferences.Tables[0].Rows[0]["PreferenceCategoryID"]);
                    else
                    {
                        ddlCategory.SelectedValue = "0";
                    }

                    if (lstAdProperties.Where(x => x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue)).Count() > 0)
                        IsAdGroupProperty = true;
                    else
                    {
                        IsAdGroupProperty = false;
                    }



                }

                if (originalPreferences != null && originalPreferences.Tables.Count > 0 && originalPreferences.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(originalPreferences.Tables[0].Rows[0]["IsOriginalPreference"].ToString()))
                    {
                        SelectedPreference = new CurrentPreferenceDetails();
                        SelectedPreference.IsOriginalPreference = Convert.ToBoolean(originalPreferences.Tables[0].Rows[0]["IsOriginalPreference"].ToString());
                        if (!string.IsNullOrEmpty(originalPreferences.Tables[0].Rows[0]["Preference"].ToString()))
                            SelectedPreference.Preference = originalPreferences.Tables[0].Rows[0]["Preference"].ToString();
                        SelectedPreference.PreferenceID = Convert.ToInt64(originalPreferences.Tables[0].Rows[0]["PreferenceID"].ToString());
                        SelectedPreference.PreferenceEntryID = Convert.ToInt64(originalPreferences.Tables[0].Rows[0]["ID"].ToString());
                        if (!string.IsNullOrEmpty(originalPreferences.Tables[0].Rows[0]["PropertyID"].ToString()))
                        {
                            SelectedPreference.PropertyID = Convert.ToInt64(originalPreferences.Tables[0].Rows[0]["PropertyID"].ToString());
                            ddlProperty.SelectedValue = originalPreferences.Tables[0].Rows[0]["PropertyID"].ToString();
                        }
                        else
                        {
                            ddlProperty.SelectedValue = "0";
                        }
                        if (!string.IsNullOrEmpty(originalPreferences.Tables[0].Rows[0]["PreferenceCategoryID"].ToString()))
                        {
                            ddlCategory.SelectedValue = originalPreferences.Tables[0].Rows[0]["PreferenceCategoryID"].ToString();
                        }
                        else
                        {
                            ddlCategory.SelectedValue = "0";
                        }
                        SelectedPreference.Active = Convert.ToBoolean(originalPreferences.Tables[0].Rows[0]["Active"].ToString());

                        hdnOriginalPreferenceBy.Value = originalPreferences.Tables[0].Rows[0]["UserID"].ToString();

                        if (lstAdProperties.Where(x => x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue)).Count() > 0)
                            IsAdGroupProperty = true;
                        else
                        {
                            IsAdGroupProperty = false;
                        }

                    }
                    else
                        SelectedPreference.IsOriginalPreference = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindOriginalPreferences", "ViewPreferencePopup", ex.Message);
            }

        }

        private void SelectPreferenceEntryGridRow(long id, bool isEventGrid = true)
        {
            try
            {
                if (isEventGrid)
                {
                    grdSelectedPreferenceThread.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
                    {
                        if (x.RowType == DataControlRowType.DataRow)
                        {
                            var hdnId = x.FindControl("hdnPreferenceEntryID") as HiddenField;
                            if (hdnId != null && hdnId.Value == id.ToString())
                            {
                                x.Cells[0].BackColor = ColorTranslator.FromHtml("#A1DCF2");
                                var hdnUser = x.FindControl("hdnOrignator") as HiddenField;
                                hdnOriginalPreferenceBy.Value = hdnId != null ? hdnUser.Value : hdnOriginalPreferenceBy.Value;
                            }
                            else
                            {
                                x.Cells[0].BackColor = Color.White;
                            }
                        }
                    });
                }
                else
                {
                    grdSelectedPreferenceThread.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
                    {
                        if (x.RowType == DataControlRowType.DataRow)
                        {
                            var hdnId = Convert.ToInt64(grdSelectedPreferenceThread.DataKeys[x.RowIndex].Value);
                            x.Cells[0].BackColor = hdnId == id ? ColorTranslator.FromHtml("#A1DCF2") : Color.White;
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SelectPreferenceEntryGridRow", "ViewPreferencePopup", ex.Message);
            }
        }

        private void DisablelnkButtons()
        {
            lnkDeletePreference.Enabled = false;
            lnkEditPreference.Enabled = false;
            lnkReply.Enabled = false;
        }

        protected void grdAllPreferences_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetScroll", "setMessageDivScroll();", true);
                if (e.CommandName == "SelectRow")
                {
                    DisablelnkButtons();
                    SelectGridRow(Convert.ToInt64(e.CommandArgument));
                    _viewedPreferenceIDs += e.CommandArgument.ToString() + ',';
                    BindOriginalPreferences(Convert.ToInt64(e.CommandArgument));
                    hdnPreferenceID.Value = e.CommandArgument.ToString();
                    grdSelectedPreferenceThread.Visible = true;

                    if (IsAdGroupProperty)
                    {
                        if (_objGroupPermission.PREFERENCEREPLYTOALL || _objGroupPermission.PREFERENCEREPLYTODEFAULT)
                        {
                            lnkReply.Enabled = true;
                        }
                    }
                    else
                    {
                        if (_objGroupPermission.PREFERENCEREPLYTOALL)
                        {
                            lnkReply.Enabled = true;
                        }
                    }
                    if (hdnTopPreferenceThread.Value != "")
                    {
                        SelectDefaultvalue(Convert.ToInt64(hdnTopPreferenceThread.Value));
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("grdAllPreferences_OnRowCommand", "ViewPreferencePopup", ex.Message);
            }
        }

        protected void grdSelectedPreferenceThread_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "SelectRow")
                {
                    SelectPreferenceEntryGridRow(Convert.ToInt64(e.CommandArgument));
                    SelectGridRow(Convert.ToInt64(e.CommandArgument), false);
                    hdnPreferenceEntryID.Value = e.CommandArgument.ToString();
                    if (IsAdGroupProperty)
                    {
                        if (_objGroupPermission.PREFERENCEEDITALL || _objGroupPermission.PREFERENCEEDITDEFAULT)
                        {
                            lnkEditPreference.Enabled = true;
                        }
                        if (_objGroupPermission.PREFERENCEDELETEOTHERALL || _objGroupPermission.PREFERENCEDELETEOTHERDEFAULT)
                        {
                            lnkDeletePreference.Enabled = true;
                        }
                    }
                    else
                    {
                        if (_objGroupPermission.PREFERENCEEDITALL)
                        {
                            lnkEditPreference.Enabled = true;
                        }
                        if (_objGroupPermission.PREFERENCEDELETEOTHERALL)
                        {
                            lnkDeletePreference.Enabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("grdSelectedPreferenceThread_OnRowCommand", "ViewPreferencePopup", ex.Message);
            }
        }

        protected void BindPreference()
        {
            long? PropertyId = null;
            long? CategoryID = null;
            if (Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                PropertyId = Convert.ToInt64(ddlProperty.SelectedValue);
            if (Convert.ToInt64(ddlCategory.SelectedValue) > 0)
                CategoryID = Convert.ToInt64(ddlCategory.SelectedValue);
            BindAllPreferences(Convert.ToInt64(Session["PlayerId"]), PropertyId, CategoryID);
        }

        public void SelectDefaultvalue(Int64 PrefId)
        {
            SelectPreferenceEntryGridRow(Convert.ToInt64(PrefId));
            hdnPreferenceEntryID.Value = PrefId.ToString();
            if (IsAdGroupProperty)
            {
                if (_objGroupPermission.PREFERENCEEDITALL || _objGroupPermission.PREFERENCEEDITDEFAULT)
                {
                    lnkEditPreference.Enabled = true;
                }
                if (_objGroupPermission.PREFERENCEDELETEOTHERALL || _objGroupPermission.PREFERENCEDELETEOTHERDEFAULT)
                {
                    lnkDeletePreference.Enabled = true;
                }
            }
            else
            {
                if (_objGroupPermission.PREFERENCEEDITALL)
                {
                    lnkEditPreference.Enabled = true;
                }
                if (_objGroupPermission.PREFERENCEDELETEOTHERALL)
                {
                    lnkDeletePreference.Enabled = true;
                }
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion
    }


}
