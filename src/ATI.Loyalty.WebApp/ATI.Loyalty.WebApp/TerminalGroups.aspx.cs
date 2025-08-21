using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TerminalGroups : BasePage
    {
        #region PUBLIC DECLARATIONS
        GroupPermissionInfo _objGroupPermission;
        TerminalOfferManager terminalOfferManager = new TerminalOfferManager();
        List<Terminal> _locationTypeList;
        List<Terminal> _locationList;
        List<Terminal> _addedLocationList;
        List<Terminal> _removedLocationList;
        SessionInfo _objSessionInfo;

        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                
                if (this.ValidatePageOnInitialization("REVENUECENTERGROUPVIEW", "Terminal Groups", ref _objSessionInfo, ref _objGroupPermission, CommonPopup))
                {

                    if (!_objGroupPermission.REVENUECENTERGROUPEDIT)
                    {
                        btnAddTerminalGroup.Enabled = false;
                        btnSave.Enabled = false;
                        btnAddTerminalGroup.CssClass = "btn btn-tool bg-secondary disabled";
                        btnSave.CssClass = "btn btn-tool bg-secondary";
                    }

                    if (!_objGroupPermission.REVENUECENTERVIEW)
                    {
                        btnTerminals.Visible = false;
                    }
                  
                    if (ddlProperty.SelectedValue != "")
                        _locationTypeList = terminalOfferManager.GetActiveTerminals(Convert.ToInt64(ddlProperty.SelectedValue), Session["AssignedProperties"].ToString());
                    Session["PropertyTypeList"] = _locationTypeList;
                    if (!IsPostBack)
                    {
                        BindProperty();
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        ddlStatus.SelectedValue = ActiveFilter.Active.ToString();
                        SearchTerminals();
                    }
                    else
                    {
                        _locationTypeList = (List<Terminal>)Session["PropertyTypeList"];
                        _locationList = (List<Terminal>)Session["PropertyList"];
                        _addedLocationList = (List<Terminal>)Session["AddedPropertyList"];
                        _removedLocationList = (List<Terminal>)Session["RemovedPropertyList"];
                        SetMessage(false, false, string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Revenue Centers", ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion

        #region Page Level Events

        protected void BindProperty()
        {
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> propertiesList = terminalOfferManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = propertiesList.Where(x => userProps.Contains(x.ID.ToString())).ToList();

            result.Insert(0, new LookupInfo() { ID = 0, Name = "Select" });
            ddlProperty.DataSource = result;
            ddlProperty.DataTextField = "Name";
            ddlProperty.DataValueField = "ID";
            ddlProperty.DataBind();
            result.RemoveAt(0);

            result.Insert(0, new LookupInfo() { ID = 0, Name = Localize("AllSelection") });
            ddlPropertyFilter.DataSource = result;
            ddlPropertyFilter.DataTextField = "Name";
            ddlPropertyFilter.DataValueField = "ID";
            ddlPropertyFilter.DataBind();
        }

        protected void btnAddTerminalGroup_Click(object sender, EventArgs e)
        {
            ResetTerminals();

            chkActive.Checked = true;
            hidID.Value = "-1";
            btnSave.Visible = true;
            pnlConfiguration.Enabled = true;
            hidbtnAdd.Value = "true";
            DisplayLocation();
        }

        private void ApplyListBoxFilter()
        {
            SearchTerminals();
        }

        private void SearchTerminals()
        {
            try
            {
                List<TerminalGroup> list = terminalOfferManager.GetTerminalGroupListData(null, Session["AssignedProperties"].ToString());
                if (txtFilter.Text != "") list = list.FindAll(x => x.GroupName.ToLower().Contains(txtFilter.Text.ToLower()));
                if (ddlPropertyFilter.SelectedValue != "0") list = list.FindAll(x => x.PropertyID == Convert.ToInt64(ddlPropertyFilter.SelectedValue));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), hidActiveFilter.Value.ToString()))
                {
                    case ActiveFilter.Active:
                        list = list.FindAll(x => x.Active);
                        break;
                    case ActiveFilter.Inactive:
                        list = list.FindAll(x => !x.Active);
                        break;
                    case ActiveFilter.All:
                        break;
                }
                lstBaseTerminalGroup.DataSource = list;
                lstBaseTerminalGroup.DataTextField = "GroupName";
                lstBaseTerminalGroup.DataValueField = "TerminalGroupID";
                lstBaseTerminalGroup.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "BaseReinvestment", ex.Message);
            }
            finally
            {
            }
            ResetTerminals();
            pnlConfiguration.Enabled = false;
            btnSave.Visible = false;
        }

        private void ResetTerminals(long? PropertyID = null)
        {
            ddlProperty.SelectedIndex = -1;
            hidbtnAdd.Value = "false";
            txtGroupName.Text = "";
            if (PropertyID == null)
                PropertyID = 0;
            _locationTypeList = terminalOfferManager.GetActiveTerminals(PropertyID, Session["AssignedProperties"].ToString());
            Session["PropertyTypeList"] = _locationTypeList;

            _locationList = new List<Terminal>();
            _addedLocationList = new List<Terminal>();
            _removedLocationList = new List<Terminal>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;
            hidGroupName.Value = "";
            lstLocation1.Items.Clear();
            lstLocation2.Items.Clear();
            txtIncludeRoleSearch.Text = "";
            txtNotIncludedSearch.Text = "";
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void ddlPropertyFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        enum ActiveFilter { Active, Inactive, All }

        protected void DdlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidActiveFilter.Value = string.Empty;
            if (ddlStatus.SelectedValue.Equals(ActiveFilter.Active.ToString()))
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
            }
            else if (ddlStatus.SelectedValue.Equals(ActiveFilter.Inactive.ToString()))
            {
                hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            }
            else
            {
                hidActiveFilter.Value = ActiveFilter.All.ToString();
            }
            ApplyListBoxFilter();
        }
        
        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }

        protected void btnFilter1_Click(object sender, ImageClickEventArgs e)
        {
            DisplayLocation();
        }

        protected void btnFilter2_Click(object sender, ImageClickEventArgs e)
        {
            DisplayLocation();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetTerminals();
            lstBaseTerminalGroup.ClearSelection();
        }

        private void SaveRecord()
        {
            long ID = 0;
            string userName = string.Empty;
            SessionInfo objgetSessionInfo = new SessionInfo();
            objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
            userName = objgetSessionInfo.LoginName;
            TerminalGroup terminalGroup = new TerminalGroup();
            terminalGroup.TerminalGroupID = Convert.ToInt64(hidID.Value);
            terminalGroup.PropertyID = Convert.ToInt64(ddlProperty.SelectedValue);
            terminalGroup.GroupName = txtGroupName.Text;
            terminalGroup.Active = chkActive.Checked;
            terminalGroup.CreatedBy = userName;
            terminalGroup.UpdatedBy = userName;

            string strTerminalID = "";
            foreach (ListItem li in lstLocation2.Items)
            {
                strTerminalID += li.Value;
                strTerminalID += ",";
            }

            terminalGroup.TerminalIDs = strTerminalID.Remove(strTerminalID.Length - 1);
            if (hidID.Value == "-1")
                ID = terminalOfferManager.InsertTerminalGroups(terminalGroup);
            else
                ID = terminalOfferManager.UpdateTerminalGroups(terminalGroup);

            if (ID > 0)
            {
            	ScriptManager.RegisterStartupScript(this, GetType(), "ShowAlertModalPopup", "ShowAlertModalPopup('','" + Localize("PopHeader") + "', '"+ Localize("SuccessMessage") +"'); AutoClose();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ShowAlertModalPopup", "ShowAlertModalPopup('','" + Localize("PopHeader") + "', '" + Localize("ErrorMessage") + "'); AutoClose();", true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateRecord())
                SaveRecord();
        }

        private bool ValidateRecord()
        {
            if (string.IsNullOrEmpty(txtGroupName.Text.Trim()))
            {
                SetMessage(true, false, Localize("RevenuecenterGroupBlankMessage"));                
                return false;
            }
            if (ddlProperty.SelectedValue == "0")
            {
                SetMessage(true, false, Localize("PropertyBlankMessage"));
                return false;
            }
            List<TerminalGroup> list = terminalOfferManager.GetTerminalGroupListData(null, null);
            if (hidID.Value == "-1")
            {
                list = list.FindAll(x => x.GroupName.ToLower() == txtGroupName.Text.ToLower());
                if (list.Count > 0)
                {
                    SetMessage(true, false, String.Format(Localize("DuplicateRevenueCenterMessage"), txtGroupName.Text));
                    return false;
                }
            }
            else
            {
                list = list.Where(x => x.GroupName.ToLower() == txtGroupName.Text.ToLower() && x.GroupName != hidGroupName.Value).ToList();
                if (list.Count > 0)
                {
                    SetMessage(true, false, String.Format(Localize("DuplicateRevenueCenterMessage"), txtGroupName.Text));
                    return false;
                }
            }
            if (lstLocation2.Items.Count == 0)
            {
                SetMessage(true, false, Localize("RevenueCenterBlankMessage"));
                return false;
            }
            return true;
        }

        protected void btnNotIncludedSearch_Click(object sender, ImageClickEventArgs e)
        {
            DisplayLocation1();
        }

        protected void btnIncludedSearch_Click(object sender, ImageClickEventArgs e)
        {
            DisplayLocation2();
        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {

            foreach (ListItem one in lstLocation2.Items)
            {
                if (one.Selected)
                {
                    RemoveOne(Convert.ToString(one.Value));
                }
            }
            
            DisplayLocation();
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            foreach (ListItem one in lstLocation2.Items)
            {
                RemoveOne(one.Value);
            }
            DisplayLocation();
        }

        private void RemoveOne(string TerminalID)
        {
            Terminal one = _locationTypeList.Find(x => x.TerminalID.ToString() == TerminalID);
            if (one != null)
            {
                if (_addedLocationList.Exists(x => x.TerminalID == one.TerminalID))
                    _addedLocationList.RemoveAll(x => x.TerminalID == one.TerminalID);
                else
                    _removedLocationList.Add(one);
            }
        }

        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            foreach (ListItem one in lstLocation1.Items)
            {
                if (one.Selected)
                {
                    AddOne(Convert.ToString(one.Value));
                }
            }
            DisplayLocation();
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            foreach (ListItem one in lstLocation1.Items)
            {
                AddOne(one.Value);
            }
            DisplayLocation();
        }

        private void AddOne(string TerminalID)
        {
            Terminal one = _locationTypeList.Find(x => x.TerminalID.ToString() == TerminalID);
            if (one != null)
            {
                if (_removedLocationList.Exists(x => x.TerminalID == one.TerminalID))
                    _removedLocationList.RemoveAll(x => x.TerminalID == one.TerminalID);
                else
                    _addedLocationList.Add(one);
            }
        }

        protected void lstBaseTerminalGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            txtIncludeRoleSearch.Text = string.Empty;
            txtNotIncludedSearch.Text = string.Empty;
            DisplayTerminals(Convert.ToInt64(lstBaseTerminalGroup.SelectedValue));
            if (_objGroupPermission.REVENUECENTERGROUPEDIT)
            {
                pnlConfiguration.Enabled = true;
            }
            else
            {
                pnlConfiguration.Enabled = false;
                btnSave.Enabled = false;
                btnAddTerminalGroup.Enabled = false;
                btnSave.AddCssClass("InactiveCommandButton");
                btnSave.AddCssClass("RemoveButtonhover");
            }
        }

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            switch (imgBtn.ID)
            {
                case "btnTerminalGroups":
                    Response.Redirect("~/TerminalGroups.aspx", true);
                    break;
                case "btnTerminals":
                    Response.Redirect("~/ManagePOSTerminals.aspx", true);
                    break;
            }
        }

        private void DisplayTerminals(long BaseTerminalGroupID)
        {
            TerminalGroup one = terminalOfferManager.GetTerminalGroupListData(BaseTerminalGroupID, Session["AssignedProperties"].ToString())[0];
            ResetTerminals(one.PropertyID);
            hidID.Value = BaseTerminalGroupID.ToString();
            hidGroupName.Value = one.GroupName;
            var data = ddlProperty.Items.FindByValue(one.PropertyID.ToString());
            if(data != null)
                ddlProperty.SelectedValue = one.PropertyID.ToString();

            txtGroupName.Text = one.GroupName;
            chkActive.Checked = one.Active;

            _locationList = terminalOfferManager.GetTerminalGroupsByID(BaseTerminalGroupID, one.PropertyID);

            _addedLocationList = new List<Terminal>();
            _removedLocationList = new List<Terminal>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;

            DisplayLocation();
        }

        private void SetVales(long? BaseTerminalGroupID, long? PropertyID)
        {

            if (BaseTerminalGroupID == -1)
                BaseTerminalGroupID = null;

            if (hidbtnAdd.Value == "false")
                _locationList = terminalOfferManager.GetTerminalGroupsByID(BaseTerminalGroupID, PropertyID);

            _addedLocationList = new List<Terminal>();
            _removedLocationList = new List<Terminal>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;

            DisplayLocation();
        }

        private void DisplayLocation()
        {
            List<Terminal> list2 = new List<Terminal>();
            foreach (Terminal one in _locationList)
            {
                list2.Add(new Terminal() { TerminalID = one.TerminalID, LoyaltyID = one.LoyaltyID, PropertyID = one.PropertyID }); //
            }
            list2.AddRange(_addedLocationList);
            foreach (Terminal one in _removedLocationList)
            {
                list2.Remove(list2.Find(x => x.TerminalID == one.TerminalID));
            }

            List<Terminal> list1 = new List<Terminal>();
            list1.AddRange(_locationTypeList);
            foreach (Terminal one in list2)
            {
                list1.Remove(list1.Find(x => x.TerminalID == one.TerminalID));
            }

            lstLocation1.DataSource = list1;
            lstLocation1.DataBind();
            lstLocation2.DataSource = list2;
            lstLocation2.DataBind();
        }

        private void DisplayLocation1()
        {
            List<Terminal> list2 = new List<Terminal>();
            foreach (Terminal one in _locationList)
            {
                list2.Add(new Terminal() { TerminalID = one.TerminalID, LoyaltyID = one.LoyaltyID, PropertyID = one.PropertyID }); //
            }
            list2.AddRange(_addedLocationList);
            foreach (Terminal one in _removedLocationList)
            {
                list2.Remove(list2.Find(x => x.TerminalID == one.TerminalID));
            }

            List<Terminal> list1 = new List<Terminal>();
            list1.AddRange(_locationTypeList);
            foreach (Terminal one in list2)
            {
                list1.Remove(list1.Find(x => x.TerminalID == one.TerminalID));
            }

            if (!String.IsNullOrEmpty(txtNotIncludedSearch.Text))
            {
                list1.RemoveAll(x => !x.LoyaltyID.Contains(txtNotIncludedSearch.Text));

            }

            lstLocation1.DataSource = list1;
            lstLocation1.DataBind();

        }

        private void DisplayLocation2()
        {
            List<Terminal> list2 = new List<Terminal>();
            foreach (Terminal one in _locationList)
            {
                list2.Add(new Terminal() { TerminalID = one.TerminalID, LoyaltyID = one.LoyaltyID, PropertyID = one.PropertyID }); //
            }
            list2.AddRange(_addedLocationList);
            foreach (Terminal one in _removedLocationList)
            {
                list2.Remove(list2.Find(x => x.TerminalID == one.TerminalID));
            }

            List<Terminal> list1 = new List<Terminal>();
            list1.AddRange(_locationTypeList);
            foreach (Terminal one in list2)
            {
                list1.Remove(list1.Find(x => x.TerminalID == one.TerminalID));
            }

            if (!String.IsNullOrEmpty(txtIncludeRoleSearch.Text))
            {
                list2.RemoveAll(x => !x.LoyaltyID.Contains(txtIncludeRoleSearch.Text));
            }

            lstLocation2.DataSource = list2;
            lstLocation2.DataBind();
        }

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstLocation1.Items.Clear();
            lstLocation2.Items.Clear();
            SetVales(Convert.ToInt64(hidID.Value), Convert.ToInt64(ddlProperty.SelectedValue));
        }

        #endregion

        private void SetMessage(bool error, bool success, string message)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
            lblSuccessMessage.Text = success ? System.Net.WebUtility.HtmlEncode(message) : string.Empty;
            lblErrorMessage.Text = error ? System.Net.WebUtility.HtmlEncode(message) : string.Empty;
        }

    }
}
