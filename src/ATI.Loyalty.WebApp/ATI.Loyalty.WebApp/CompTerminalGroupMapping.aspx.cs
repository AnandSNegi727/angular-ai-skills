using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class CompTerminalGroupMapping : BasePage
    {
        #region Variable Declaration
        GroupPermissionInfo _objGroupPermission;
        SessionInfo objGetSessionInfo;
        List<TerminalGroup> _locationTypeList;
        List<TerminalGroup> _locationList;
        List<TerminalGroup> _addedLocationList;
        List<TerminalGroup> _removedLocationList;
        List<CompGroup> _CompTypeList;
        TerminalCompManager terminalCompManager = new TerminalCompManager();
        List<CompGroup> _addedCompList;
        List<CompGroup> _removedCompList;
        List<CompGroup> _CompList;
        long propertyId = 0;
        #endregion

        #region Constants
        private const string PAYMENT_MAPPING = "OutletPosMapping.aspx";
        #endregion

        #region Page Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                SetPagePermissions();
                if (this.ValidatePageOnInitialization("VIEWMANAGECOMP", "Revenue Center Group Mapping", ref objGetSessionInfo, ref _objGroupPermission, CommonPopup))
                {
                    if (!IsPostBack)
                    {
                        BindProperty();
                        BindRevenueProperty();
                        BindRevenue(propertyId);
                        BindActiveComps(propertyId);
                        hidTabName.Value = "Revenue Center Group Mapping";
                        _locationTypeList = terminalCompManager.GetActiveTerminalGroupListData(ddlProperty.SelectedValue);
                        _CompTypeList = terminalCompManager.GetCompGroupListData(ddlPropertyRevenue.SelectedValue);
                        Session["PropertyTypeList"] = _locationTypeList;
                        Session["CompTypeList"] = _CompTypeList;
                    }
                    else
                    {
                        if (Session["PropertyTypeList"] != null)
                            _locationTypeList = (List<TerminalGroup>)Session["PropertyTypeList"];
                        if (Session["CompTypeList"] != null)
                            _CompTypeList = (List<CompGroup>)Session["CompTypeList"];

                        if (Session["PropertyList"] != null)
                            _locationList = (List<TerminalGroup>)Session["PropertyList"];
                        if (Session["AddedPropertyList"] != null)
                            _addedLocationList = (List<TerminalGroup>)Session["AddedPropertyList"];
                        if (Session["RemovedPropertyList"] != null)
                            _removedLocationList = (List<TerminalGroup>)Session["RemovedPropertyList"];

                        if (Session["CompList"] != null)
                            _CompList = (List<CompGroup>)Session["CompList"];
                        if (Session["AddedCompList"] != null)
                            _addedCompList = (List<CompGroup>)Session["AddedCompList"];
                        if (Session["RemovedCompList"] != null)
                            _removedCompList = (List<CompGroup>)Session["RemovedCompList"];
                        SetMessage(false, false, string.Empty);
                    }
                }
                }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "CompTerminalGroupMapping", ex.Message);
            }
        }
        #endregion
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #region Revenue Group
        private void BindRevenueProperty()
        {
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> properties = terminalCompManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = properties.Where(x => userProps.Contains(x.ID.ToString())).ToList();

            ddlPropertyRevenue.DataSource = result;
            ddlPropertyRevenue.DataTextField = "Name";
            ddlPropertyRevenue.DataValueField = "ID";
            ddlPropertyRevenue.DataBind();

            result.Insert(0, new LookupInfo() { ID = 0, Name = Localize("SelectDropdownText") });
            ddlPropertyRevenue.DataSource = result;
            ddlPropertyRevenue.DataTextField = "Name";
            ddlPropertyRevenue.DataValueField = "ID";
            ddlPropertyRevenue.DataBind();
        }

        private void BindRevenue(long PropertyID)
        {

            _locationList = terminalCompManager.GetTerminalGroupsByPropertyID(PropertyID);
            ddlRevenueCenterGroup.DataSource = _locationList;
            ddlRevenueCenterGroup.DataTextField = "GroupName";
            ddlRevenueCenterGroup.DataValueField = "TerminalGroupID";
            ddlRevenueCenterGroup.DataBind();

            _locationList.Insert(0, new TerminalGroup() { TerminalGroupID = 0, GroupName = Localize("SelectDropdownText") });
            ddlRevenueCenterGroup.DataSource = _locationList;
            ddlRevenueCenterGroup.DataTextField = "GroupName";
            ddlRevenueCenterGroup.DataValueField = "TerminalGroupID";
            ddlRevenueCenterGroup.DataBind();

        }
        #endregion

        public string Comp_Action
        {
            get
            {
                return (ViewState["Comp_Action"] != null) ? (string)ViewState["Comp_Action"] : null;
            }
            set
            {
                ViewState["Comp_Action"] = value;
            }
        }
        private void BindProperty()
        {
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> properties = terminalCompManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = properties.Where(x => userProps.Contains(x.ID.ToString())).ToList();
            ddlProperty.DataSource = result;
            ddlProperty.DataTextField = "Name";
            ddlProperty.DataValueField = "ID";
            ddlProperty.DataBind();
            result.Insert(0, new LookupInfo() { ID = 0, Name = Localize("SelectDropdownText") });
            ddlProperty.DataSource = result;
            ddlProperty.DataTextField = "Name";
            ddlProperty.DataValueField = "ID";
            ddlProperty.DataBind();
        }

        private void BindActiveComps(long propertyId)
        {

            List<LookupInfo> comps = terminalCompManager.GetActiveCompsByPropertyId(propertyId);
            ddlCompName.DataSource = comps;
            ddlCompName.DataTextField = "Name";
            ddlCompName.DataValueField = "ID";
            ddlCompName.DataBind();

            comps.Insert(0, new LookupInfo() { ID = 0, Name = Localize("SelectDropdownText") });
            ddlCompName.DataSource = comps;
            ddlCompName.DataTextField = "Name";
            ddlCompName.DataValueField = "ID";
            ddlCompName.DataBind();

        }
        private void SetPagePermissions()
        {
            objGetSessionInfo = new SessionInfo();

            if (Session["UserSessionData"] != null)
            {
                objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
            }
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            btnOutletTypes.Enabled = _objGroupPermission.VIEWMANAGEOUTLETTYPES;
            btnOutlets.Enabled = _objGroupPermission.VIEWMANAGEOUTLET;
            btnCompItems.Enabled = _objGroupPermission.VIEWMANAGECOMPITEMS;
            btnTerminalGroupMapping.Enabled = _objGroupPermission.REVENUECENTERGROUPMAPVIEW;
            btnPosMapping.Enabled = _objGroupPermission.VIEWEDITPAYMENTMAPPING;

            if (!_objGroupPermission.REVENUECENTERGROUPMAPEDIT)
            {
                btnSave.Enabled = false;
                btnSave.RemoveCssClass("CommandButton");
                btnSave.AddCssClass("InactiveCommandButton");
                btnSave.AddCssClass("RemoveButtonhover");
            }
        }
        private void ResetTerminals()
        {
            ddlProperty.SelectedIndex = -1;
            ddlPropertyRevenue.SelectedIndex = -1;
            lstLocation1.Items.Clear();
            lstLocation2.Items.Clear();
            Session["PropertyTypeList"] = _locationTypeList;
            Session["CompTypeList"] = _CompTypeList;
            _locationList = new List<TerminalGroup>();
            _addedLocationList = new List<TerminalGroup>();
            _removedLocationList = new List<TerminalGroup>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;

            _CompList = new List<CompGroup>();
            _addedCompList = new List<CompGroup>();
            _removedCompList = new List<CompGroup>();
            Session["CompList"] = _CompList;
            Session["AddedCompList"] = _addedCompList;
            Session["RemovedCompList"] = _removedCompList;
            ddlProperty_SelectedIndexChanged(this, new EventArgs());
            ddlPropertyRevenue_SelectedIndexChanged(this, new EventArgs());
        }

        protected void rblRevenueToComps_CheckedChanged(object sender, EventArgs e)
        {
            rblCompsToRevenue.Checked = false;
            pnlCompToRevenue.Visible = false;
            pnlRevenueToComps.Visible = true;
            ddlProperty.SelectedIndex = -1;
            ddlCompName.SelectedIndex = -1;
            lstLocation1.Items.Clear();
            lstLocation2.Items.Clear();
            txtIncludeRevenueSearch.Text = "";
            txtNotIncludeRevenueSearch.Text = "";
        }

        protected void rblCompsToRevenue_CheckedChanged(object sender, EventArgs e)
        {
            rblRevenueToComps.Checked = false;
            pnlRevenueToComps.Visible = false;
            pnlCompToRevenue.Visible = true;
            ddlPropertyRevenue.SelectedIndex = -1;
            ddlRevenueCenterGroup.SelectedIndex = -1;
            lstCompInclude.Items.Clear();
            lstCompIDExclude.Items.Clear();
            txtExcludeCompSearch.Text = "";
            txtIncludeCompSearch.Text = "";
        }

        protected void ddlCompName_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetSearchControl();
            lstLocation1.Items.Clear();
            lstLocation2.Items.Clear();
            txtIncludeRevenueSearch.Text = "";
            txtNotIncludeRevenueSearch.Text = "";
            DisplayTerminals(Convert.ToInt64(ddlCompName.SelectedValue));
            if (ddlCompName.SelectedValue == "0")
            {
                lstLocation1.Items.Clear();
                lstLocation2.Items.Clear();
            }
            btnSave.Visible = true;
        }
        public void DisplayTerminals(long BaseCompID)
        {
            _locationList = terminalCompManager.GetTerminalCompGroupsByID(BaseCompID, Convert.ToInt64(ddlProperty.SelectedValue));

            _addedLocationList = new List<TerminalGroup>();
            _removedLocationList = new List<TerminalGroup>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;
            DisplayLocation();
        }

        protected void btnCompSearch_Click(object sender, EventArgs e)
        {

        }
        private bool ValidateRecord()
        {
            if (ddlProperty.SelectedValue == "0")
            {
                SetMessage(true, false, Localize("InvalidPropertyText"));
                return false;
            }
            if (ddlCompName.SelectedValue == "0")
            {
                SetMessage(true, false, Localize("InvalidCompText"));
                return false;
            }

            return true;
        }
        private bool ValidateRevenue()
        {
            if (ddlPropertyRevenue.SelectedValue == "0")
            {
                SetMessage(true, false, Localize("InvalidPropertyText"));
                return false;
            }
            if (ddlRevenueCenterGroup.SelectedValue == "0")
            {
                SetMessage(true, false, Localize("InvalidRevenueCenterText"));
                return false;
            }
            return true;
        }

        private void SaveRecord()
        {
            try
            {
                long ID = 0;
                string userName = string.Empty;
                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                userName = objgetSessionInfo.LoginName;

                if (rblRevenueToComps.Checked == true)
                {
                    CompGroupXRef compGroupXRef = new CompGroupXRef();
                    compGroupXRef.compGroup = new CompGroup();
                    compGroupXRef.TerminalGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);

                    string strCompID = "";
                    foreach (ListItem li in lstCompInclude.Items)
                    {
                        strCompID += li.Value;
                        strCompID += ",";
                    }
                    if (strCompID.Length != 0)
                        compGroupXRef.compGroup.CompIDs = strCompID.Remove(strCompID.Length - 1);
                    else
                        compGroupXRef.compGroup.CompIDs = string.Empty;

                    ID = terminalCompManager.InsertTerminalCompGroups(compGroupXRef);
                    if (ID != 0)
                    {

                        if (ID == -1)
                        {
                            SetMessage(true, false, Localize("InvalidCompMappingText"));
                        }
                        else
                        {
                            SetMessage(false, true, Localize("SuccessText"));
                            lstCompIDExclude.Items.Clear();
                            lstCompInclude.Items.Clear();
                            ddlPropertyRevenue.SelectedIndex = -1;
                            ddlRevenueCenterGroup.SelectedIndex = -1;
                        }
                    }
                    else
                    {
                        SetMessage(true, false, Localize("ErrorText"));
                    }
                }
                else
                {
                    CompTerminalGroupXRef compTerminalGroupXRef = new CompTerminalGroupXRef();
                    compTerminalGroupXRef.terminalGroup = new TerminalGroup();
                    compTerminalGroupXRef.CompMasterId = Convert.ToInt64(ddlCompName.SelectedValue);

                    string strTerminalID = "";
                    foreach (ListItem li in lstLocation2.Items)
                    {
                        strTerminalID += li.Value;
                        strTerminalID += ",";
                    }
                    if (strTerminalID.Length != 0)
                        compTerminalGroupXRef.terminalGroup.TerminalIDs = strTerminalID.Remove(strTerminalID.Length - 1);
                    else
                        compTerminalGroupXRef.terminalGroup.TerminalIDs = string.Empty;

                    ID = terminalCompManager.InsertCompTerminalGroups(compTerminalGroupXRef);

                    if (ID != 0)
                    {

                        if (ID == -1)
                        {
                            SetMessage(true, false, Localize("InvalidTerminalGroupMappingText"));
                        }
                        else
                        {
                            SetMessage(false, true, Localize("SuccessText"));
                            ResetTerminals();
                        }
                    }
                    else
                    {
                        SetMessage(true, false, Localize("ErrorText"));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }
        private void ResetSearchControl()
        {
            txtIncludeCompSearch.Text = string.Empty;
            txtExcludeCompSearch.Text = string.Empty;

            txtIncludeRevenueSearch.Text = string.Empty;
            txtNotIncludeRevenueSearch.Text = string.Empty;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (rblRevenueToComps.Checked && ValidateRevenue())
            {
                SaveRecord();
            }
            else if (!rblRevenueToComps.Checked && ValidateRecord())
            {
                SaveRecord();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (!IsCenterGroupingUnChanged())
            {
                Comp_Action = "Cancel";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                ResetTerminals();
            }
        }

        protected void ddlPropertyRevenue_SelectedIndexChanged(object sender, EventArgs e)
        {
            propertyId = Convert.ToInt64(ddlPropertyRevenue.SelectedValue);
            BindRevenue(propertyId);
            _CompTypeList = terminalCompManager.GetCompGroupListData(ddlPropertyRevenue.SelectedValue.ToString());
            Session["CompTypeList"] = _CompTypeList;
            if (ddlRevenueCenterGroup.SelectedValue == "0")
            {
                lstCompInclude.Items.Clear();
                lstCompIDExclude.Items.Clear();
                txtExcludeCompSearch.Text = "";
                txtIncludeRevenueSearch.Text = "";
            }
        }

        protected void ddlRevenueCenterGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetSearchControl();
            lstCompInclude.Items.Clear();
            lstCompIDExclude.Items.Clear();
            txtExcludeCompSearch.Text = "";
            txtIncludeRevenueSearch.Text = "";
            DisplayComps(Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue), Convert.ToInt64(ddlPropertyRevenue.SelectedValue));
            btnSave.Visible = true;
            if (ddlRevenueCenterGroup.SelectedValue == "0")
            {
                lstCompInclude.Items.Clear();
                lstCompIDExclude.Items.Clear();
            }
        }
        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetSearchControl();
            propertyId = Convert.ToInt64(ddlProperty.SelectedValue);
            _locationTypeList = terminalCompManager.GetActiveTerminalGroupListData(ddlProperty.SelectedValue);
            Session["PropertyTypeList"] = _locationTypeList;
            BindActiveComps(propertyId);
            Session["PropertyIdComp"] = ddlProperty.SelectedValue;
            if (ddlCompName.SelectedValue == "0")
            {
                lstLocation1.Items.Clear();
                lstLocation2.Items.Clear();
                txtIncludeRevenueSearch.Text = "";
                txtNotIncludeRevenueSearch.Text = "";
            }
        }

        private void DisplayComps(long TerminalGroupID, long PropertyID)
        {
            _CompList = terminalCompManager.GetActiveCompGroupListData(TerminalGroupID, PropertyID);
            lstCompInclude.DataSource = _CompList;
            lstCompInclude.DataBind();
            _addedCompList = new List<CompGroup>();
            _removedCompList = new List<CompGroup>();
            Session["CompList"] = _CompList;
            Session["AddedCompList"] = _addedCompList;
            Session["RemovedCompList"] = _removedCompList;
            DisplayCompsInList();
        }
        private void DisplayCompsInList()
        {
            List<CompGroup> list2 = new List<CompGroup>();
            foreach (CompGroup one in _CompList)
            {
                list2.Add(new CompGroup() { TerminalGroupID = one.TerminalGroupID, CompMasterId = one.CompMasterId, CompName = one.CompName });
            }
            if (_addedCompList != null)
            {
                list2.AddRange(_addedCompList);
            }
            foreach (CompGroup one in _removedCompList)
            {
                list2.Remove(list2.Find(x => x.CompMasterId == one.CompMasterId));
            }

            List<CompGroup> list1 = new List<CompGroup>();
            if (_CompTypeList != null)
            {
                list1.AddRange(_CompTypeList);
            }
            foreach (CompGroup one in list2)
            {
                list1.Remove(list1.Find(x => x.CompMasterId == one.CompMasterId));
            }

            lstCompIDExclude.DataSource = list1;
            lstCompIDExclude.DataBind();
            lstCompInclude.DataSource = list2;
            lstCompInclude.DataBind();
        }
        private void DisplayCompGroups(long TerminalGroupID, string SearchFilter = "")
        {
            long PropertyID = Convert.ToInt64(ddlPropertyRevenue.SelectedValue);
            _CompList = terminalCompManager.GetActiveCompGroupListData(TerminalGroupID, PropertyID);
            lstCompInclude.DataSource = _CompList;
            lstCompInclude.DataBind();

            _addedCompList = new List<CompGroup>();
            _removedCompList = new List<CompGroup>();
            Session["CompList"] = _CompList;
            Session["AddedCompList"] = _addedCompList;
            Session["RemovedCompList"] = _removedCompList;
            DisplaySearchedComp(SearchFilter);
        }
        private void DisplaySearchedComp(string SearchFilter = "")
        {

            List<CompGroup> list2 = new List<CompGroup>();
            foreach (CompGroup one in _CompList)
            {
                list2.Add(new CompGroup() { TerminalGroupID = one.TerminalGroupID, CompMasterId = one.CompMasterId, CompName = one.CompName });
            }
            if (_addedCompList != null)
            {
                list2.AddRange(_addedCompList);
            }
            foreach (CompGroup one in _removedCompList)
            {
                list2.Remove(list2.Find(x => x.CompMasterId == one.CompMasterId));
            }

            List<CompGroup> list1 = new List<CompGroup>();
            if (_CompTypeList != null)
            {
                list1.AddRange(_CompTypeList);
            }
            foreach (CompGroup one in list2)
            {
                list1.Remove(list1.Find(x => x.CompMasterId == one.CompMasterId));
            }

            if (SearchFilter == "NotIncluded")
            {
                list1 = list1.FindAll(x => x.CompName.ToLower().Contains(txtExcludeCompSearch.Text.ToLower()));
            }
            if (SearchFilter == "Included")
            {
                list2 = list2.FindAll(x => x.CompName.ToLower().Contains(txtIncludeCompSearch.Text.ToLower()));
            }

            lstCompIDExclude.DataSource = list1;
            lstCompIDExclude.DataBind();
            lstCompInclude.DataSource = list2;
            lstCompInclude.DataBind();
        }
        private void DisplayCompRevenueCenter(long BaseCompID, string SearchFilter = "")
        {
            long PropId = 0;
            PropId = Convert.ToInt64(Convert.ToInt64(ddlProperty.SelectedValue));
            _locationList = terminalCompManager.GetTerminalCompGroupsByID(BaseCompID, PropId);

            _addedLocationList = new List<TerminalGroup>();
            _removedLocationList = new List<TerminalGroup>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;
            DisplayLocation(SearchFilter);
        }

        private void DisplayLocation(string SearchFilter = "")
        {
            List<TerminalGroup> list2 = new List<TerminalGroup>();
            foreach (TerminalGroup one in _locationList)
            {
                list2.Add(new TerminalGroup() { CompID = one.CompID, TerminalGroupID = one.TerminalGroupID, GroupName = one.GroupName }); //
            }
            if (_addedLocationList != null)
            {
                list2.AddRange(_addedLocationList);
            }
            foreach (TerminalGroup one in _removedLocationList)
            {
                list2.Remove(list2.Find(x => x.TerminalGroupID == one.TerminalGroupID));
            }

            List<TerminalGroup> list1 = new List<TerminalGroup>();
            if (_locationTypeList != null)
            {
                list1.AddRange(_locationTypeList);
            }
            foreach (TerminalGroup one in list2)
            {
                list1.Remove(list1.Find(x => x.TerminalGroupID == one.TerminalGroupID));
            }

            if (SearchFilter == "NotIncluded")
            {
                list1 = list1.FindAll(x => x.GroupName.ToLower().Contains(txtNotIncludeRevenueSearch.Text.ToLower()));
            }
            if (SearchFilter == "Included")
            {
                list2 = list2.FindAll(x => x.GroupName.ToLower().Contains(txtIncludeRevenueSearch.Text.ToLower()));
            }

            lstLocation1.DataSource = list1;
            lstLocation1.DataBind();
            lstLocation2.DataSource = list2;
            lstLocation2.DataBind();
        }
        #region Move list Item
        private void MoveIncludeItems(bool isAdd, string panel)
        {
            try
            {
                if (panel == "Comp")
                {
                    if (isAdd)
                    {
                        for (int i = lstCompIDExclude.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstCompIDExclude.Items[i].Selected)
                            {
                                lstCompInclude.Items.Add(lstCompIDExclude.Items[i]);
                                lstCompInclude.ClearSelection();
                                lstCompIDExclude.Items.Remove(lstCompIDExclude.Items[i]);
                            }
                        }
                    }

                    else
                    {
                        for (int i = lstCompInclude.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstCompInclude.Items[i].Selected)
                            {
                                lstCompIDExclude.Items.Add(lstCompInclude.Items[i]);
                                lstCompIDExclude.ClearSelection();
                                lstCompInclude.Items.Remove(lstCompInclude.Items[i]);
                            }
                        }
                    }
                }
                else
                {
                    if (isAdd)
                    {
                        for (int i = lstLocation1.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstLocation1.Items[i].Selected)
                            {
                                lstLocation2.Items.Add(lstLocation1.Items[i]);
                                lstLocation2.ClearSelection();
                                lstLocation1.Items.Remove(lstLocation1.Items[i]);
                            }
                        }
                    }
                    else
                    {
                        for (int i = lstLocation2.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstLocation2.Items[i].Selected)
                            {
                                lstLocation1.Items.Add(lstLocation2.Items[i]);
                                lstLocation1.ClearSelection();
                                lstLocation2.Items.Remove(lstLocation2.Items[i]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveIncludeItems", "CompTerminalGroupMapping", ex.Message);

            }
        }
        private void MoveAllIncludeItems(bool isAddAll, string panel)
        {
            try
            {
                if (panel == "Comp")
                {
                    if (isAddAll)
                    {
                        for (int i = lstCompIDExclude.Items.Count - 1; i >= 0; i--)
                        {
                            lstCompInclude.Items.Add(lstCompIDExclude.Items[i]);
                            lstCompInclude.ClearSelection();
                            lstCompIDExclude.Items.Remove(lstCompIDExclude.Items[i]);

                        }

                    }
                    else
                    {
                        for (int i = lstCompInclude.Items.Count - 1; i >= 0; i--)
                        {
                            lstCompIDExclude.Items.Add(lstCompInclude.Items[i]);
                            lstCompIDExclude.ClearSelection();
                            lstCompInclude.Items.Remove(lstCompInclude.Items[i]);

                        }
                    }
                }
                else
                {
                    if (isAddAll)
                    {
                        for (int i = lstLocation1.Items.Count - 1; i >= 0; i--)
                        {
                            lstLocation2.Items.Add(lstLocation1.Items[i]);
                            lstLocation2.ClearSelection();
                            lstLocation1.Items.Remove(lstLocation1.Items[i]);

                        }

                    }
                    else
                    {
                        for (int i = lstLocation2.Items.Count - 1; i >= 0; i--)
                        {
                            lstLocation1.Items.Add(lstLocation2.Items[i]);
                            lstLocation1.ClearSelection();
                            lstLocation2.Items.Remove(lstLocation2.Items[i]);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveAllIncludeItems", "CompTerminalGroupMapping", ex.Message);

            }
        }
        protected void btnAddCompOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(false, "Comp");
        }

        protected void btnAddCompAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(false, "Comp");
        }

        protected void btnRemoveCompAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(true, "Comp");
        }

        protected void btnRemoveCompOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(true, "Comp");
        }

        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(false, "");
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(false, "");
        }
        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(true, "");
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(true, "");
        }
        #endregion       

        // todo :need to remove 
        protected void btnIncludeRevenueSearch_Click(object sender, ImageClickEventArgs e)
        {
            long compId = Convert.ToInt64(ddlCompName.SelectedValue);
            DisplayCompRevenueCenter(compId, "Included");
        }
        // todo :need to remove 
        protected void btnNotIncludeRevenueSearch_Click(object sender, ImageClickEventArgs e)
        {
            long compId = Convert.ToInt64(ddlCompName.SelectedValue);
            DisplayCompRevenueCenter(compId, "NotIncluded");
        }

        protected void TxtNotIncludeRevenueSearch_OnTextChanged(object sender, EventArgs e)
        {
            long compId = Convert.ToInt64(ddlCompName.SelectedValue);
            DisplayCompRevenueCenter(compId, "NotIncluded");
        }

        protected void TxtIncludeRevenueSearch_OnTextChanged(object sender, EventArgs e)
        {
            long compId = Convert.ToInt64(ddlCompName.SelectedValue);
            DisplayCompRevenueCenter(compId, "Included");
        }

        protected void TxtExcludeCompSearch_OnTextChanged(object sender, EventArgs e)
        {
            long TGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);
            DisplayCompGroups(TGroupID, "NotIncluded");
        }

        protected void TxtIncludeCompSearch_OnTextChanged(object sender, EventArgs e)
        {
            long TGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);
            DisplayCompGroups(TGroupID, "Included");
        }

        // todo :need to remove 
        protected void btnIncludedSearch_Click(object sender, ImageClickEventArgs e)
        {
            long TGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);
            DisplayCompGroups(TGroupID, "Included");
        }

        // todo : need to remove 
        protected void btnNotIncludedSearch_Click(object sender, ImageClickEventArgs e)
        {
            long TGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);
            DisplayCompGroups(TGroupID, "NotIncluded");
        }

        protected void btnOutlets_Click(object sender, EventArgs e)
        {
            if (!IsCenterGroupingUnChanged())
            {
                Comp_Action = "Outlets";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"ManageOutlet.aspx?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnOutletTypes_Click(object sender, EventArgs e)
        {
            if (!IsCenterGroupingUnChanged())
            {
                Comp_Action = "OutletTypes";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"ManageOutletType.aspx?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnCompItems_Click(object sender, EventArgs e)
        {
            if (!IsCenterGroupingUnChanged())
            {
                Comp_Action = "CompItems";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"ManageCompItem.aspx?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnTerminalGroupMapping_Click(object sender, EventArgs e)
        {
            if (!IsCenterGroupingUnChanged())
            {
                Comp_Action = "TerminalGroupMapping";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"CompTerminalGroupMapping.aspx?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnPosMapping_Click(object sender, EventArgs e)
        {
            if (!IsCenterGroupingUnChanged())
            {
                Comp_Action = "PosMap";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"{PAYMENT_MAPPING}?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            ResetTerminals();
        }

        private void SetMessage(bool error, bool success, string message)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
            lblSuccessMessage.Text = success ? message : string.Empty;
            lblErrorMessage.Text = error ? message : string.Empty;
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            switch (Comp_Action)
            {
                case "Cancel":
                    Response.Redirect($"CompTerminalGroupMapping.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "Outlets":
                    Response.Redirect($"ManageOutlet.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "OutletTypes":
                    Response.Redirect($"ManageOutletType.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "CompItems":
                    Response.Redirect($"ManageCompItem.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "PosMap":
                    Response.Redirect($"OutletPosMapping.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "TerminalGroupMapping":
                    Response.Redirect($"CompTerminalGroupMapping.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;
            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        protected void btnDialogCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        private bool IsCenterGroupingUnChanged()
        {
            bool isChanged = false;

            isChanged = txtIncludeCompSearch.Text == string.Empty &&
                txtExcludeCompSearch.Text == string.Empty &&
                ddlProperty.SelectedIndex == 0 &&
                ddlPropertyRevenue.SelectedIndex == 0 &&
                ddlProperty.SelectedIndex == 0 &&
                ddlRevenueCenterGroup.SelectedIndex == 0 &&
                rblRevenueToComps.Checked &&
                !rblCompsToRevenue.Checked;

            return isChanged;
        }
    }
}