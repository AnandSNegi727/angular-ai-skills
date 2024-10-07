using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Entity;
using Entity;
using ATI.Loyalty.WebApp.Business;
using Infragistics.Web.UI.LayoutControls;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;


namespace ATI.Loyalty.WebApp
{
    public partial class OfferTerminalGroupMapping : BasePage
    {
        #region Private Members
        private SessionInfo objSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        TerminalOfferManager terminalOfferManager = new TerminalOfferManager();
        List<TerminalGroup> _locationTypeList;
        List<TerminalGroup> _locationList;
        List<TerminalGroup> _addedLocationList;
        List<TerminalGroup> _removedLocationList;

        List<OfferGroup> _addedOfferList;
        List<OfferGroup> _OfferTypeList;
        List<OfferGroup> _removedOfferList;
        List<OfferGroup> _offerList;
        public DropDownList ddlOfferNames { get { return ddlOfferName; } }
        long propertyId = 0;


        #endregion Private Members

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                if (!_objGroupPermission.VIEWACTIVEOFFERS)
                {
                    btnViewActiveOffers.Visible = false;
                }
                if (!_objGroupPermission.REVENUECENTERGROUPMAPVIEW)
                {
                    maincontent.Visible = false;
                }
                if (!_objGroupPermission.REVENUECENTERGROUPMAPEDIT)
                {
                    btnSave.Enabled = false;
                    btnSave.RemoveCssClass("CommandButton");
                    btnSave.AddCssClass("InactiveCommandButton");
                    btnSave.AddCssClass("RemoveButtonhover");
                }

                lblMessageGroup.Visible = false;
                wdwMessagePopUp.WindowState = DialogWindowState.Hidden;
                if (this.ValidatePageOnInitialization("REVENUECENTERGROUPMAPVIEW", "Revenue Center Group Mapping", ref objSessionInfo, ref _objGroupPermission, CommonPopup)){
                    if (!IsPostBack)
                    {
                        BindProperty();
                        BindRevenueProperty();
                        BindActiveOffers(propertyId);
                        BindRevenue(propertyId);
                        _locationTypeList = terminalOfferManager.GetActiveTerminalGroupListData(ddlProperty.SelectedValue);
                        _OfferTypeList = terminalOfferManager.GetOfferGroupListData(ddlPropertyRevenue.SelectedValue);
                        Session["PropertyTypeList"] = _locationTypeList;
                        Session["OfferTypeList"] = _OfferTypeList;
                        btnSave.Visible = true;
                    }
                    else
                    {
                        if (Session["PropertyTypeList"] != null)
                            _locationTypeList = (List<TerminalGroup>)Session["PropertyTypeList"];
                        if (Session["OfferTypeList"] != null)
                            _OfferTypeList = (List<OfferGroup>)Session["OfferTypeList"];

                        if (Session["PropertyList"] != null)
                            _locationList = (List<TerminalGroup>)Session["PropertyList"];
                        if (Session["AddedPropertyList"] != null)
                            _addedLocationList = (List<TerminalGroup>)Session["AddedPropertyList"];
                        if (Session["RemovedPropertyList"] != null)
                            _removedLocationList = (List<TerminalGroup>)Session["RemovedPropertyList"];


                        if (Session["OfferList"] != null)
                            _offerList = (List<OfferGroup>)Session["OfferList"];
                        if (Session["AddedOfferList"] != null)
                            _addedOfferList = (List<OfferGroup>)Session["AddedOfferList"];
                        if (Session["RemovedOfferList"] != null)
                            _removedOfferList = (List<OfferGroup>)Session["RemovedOfferList"];
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Terminal Groups", ex.Message);
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion Page Load

        #region Page Level Events

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            propertyId = Convert.ToInt64(ddlProperty.SelectedValue);
            if (propertyId != 0)
            {
                btnOfferSearch.Enabled = true;
            }
            else
            {
                btnOfferSearch.Enabled = false;
            }
            _locationTypeList = terminalOfferManager.GetActiveTerminalGroupListData(ddlProperty.SelectedValue);
            Session["PropertyTypeList"] = _locationTypeList;
            BindActiveOffers(propertyId);
            Session["PropertyIdOffer"] = ddlProperty.SelectedValue;
            if (ddlOfferName.SelectedValue == "0")
            {
                lstLocation1.Items.Clear();
                lstLocation2.Items.Clear();
                txtIncludeRevenueSearch.Text = "";
                txtNotIncludeRevenueSearch.Text = "";
            }
        }

        protected void ddlOfferName_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstLocation1.Items.Clear();
            lstLocation2.Items.Clear();
            txtIncludeRevenueSearch.Text = "";
            txtNotIncludeRevenueSearch.Text = "";
            DisplayTerminals(Convert.ToInt64(ddlOfferName.SelectedValue));
            if (ddlOfferName.SelectedValue == "0")
            {
                lstLocation1.Items.Clear();
                lstLocation2.Items.Clear();
            }
            btnSave.Visible = true;
        }

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            switch (imgBtn.ID)
            {
                case "btnViewActiveOffers":
                    Response.Redirect("~/ConfigurationOffers.aspx", true);
                    break;
                case "btnTerminalGroupMapping":
                    Response.Redirect("~/OfferTerminalGroupMapping.aspx", true);
                    break;
            }
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            ResetTerminals();
        }


        #region TerminalGroup Move In & Move Out

        #region AddRemove TerminalList
        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(true, "");
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(true, "");
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(false, "");
        }

        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(false, "");
        }
        #endregion
        #endregion TerminalGroup Move In & Move Out

        #region SAVE & CANCEL

        private bool ValidateRecord()
        {
            if (ddlProperty.SelectedValue == "0")
            {
                lblMessageGroup.Text = "Property name is required.";
                return false;
            }
            if (ddlOfferName.SelectedValue == "0")
            {
                lblMessageGroup.Text = "Offer name is required.";
                return false;
            }

            return true;
        }
        private bool ValidateRevenue()
        {
            if (ddlPropertyRevenue.SelectedValue == "0")
            {
                lblMessageGroup.Text = "Property name is required.";
                return false;
            }
            if (ddlRevenueCenterGroup.SelectedValue == "0")
            {
                lblMessageGroup.Text = "Revenue Center Group is required.";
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

                if (rblRevenueToOffers.Checked == true)
                {
                    OfferGroupXRef offerGroupXRef = new OfferGroupXRef();
                    offerGroupXRef.offerGroup = new OfferGroup();
                    offerGroupXRef.TerminalGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);

                    string strOfferID = "";
                    foreach (ListItem li in lstOfferInclude.Items)
                    {
                        strOfferID += li.Value;
                        strOfferID += ",";
                    }
                    if (strOfferID.Length != 0)
                        offerGroupXRef.offerGroup.OfferIDs = strOfferID.Remove(strOfferID.Length - 1);
                    else
                        offerGroupXRef.offerGroup.OfferIDs = string.Empty;

                    ID = terminalOfferManager.InsertTerminalOfferGroups(offerGroupXRef);
                    if (ID != 0)
                    {

                        if (ID == -1)
                        {
                            lblMessageGroup.Text = "At least one offer group needs to be mapped to an terminal.";
                            lblMessageGroup.Visible = true;
                        }
                        else
                        {
                            lblMessage.Text = "The changes have been successfully saved";
                            lstOfferExclude.Items.Clear();
                            lstOfferInclude.Items.Clear();
                            ddlPropertyRevenue.SelectedIndex = -1;
                            ddlRevenueCenterGroup.SelectedIndex = -1;
                            wdwMessagePopUp.WindowState = DialogWindowState.Normal;
                            ScriptManager.RegisterStartupScript(this, GetType(), "AutoClose", "AutoClose();", true);
                        }
                    }
                    else
                    {
                        lblMessage.Text = "An error has occurred and the changes could not be saved.";
                        wdwMessagePopUp.WindowState = DialogWindowState.Normal;
                    }


                }
                else
                {
                    OfferTerminalGroupXRef offerTerminalGroupXRef = new OfferTerminalGroupXRef();
                    offerTerminalGroupXRef.terminalGroup = new TerminalGroup();
                    offerTerminalGroupXRef.OfferMasterId = Convert.ToInt64(ddlOfferName.SelectedValue);

                    string strTerminalID = "";
                    foreach (ListItem li in lstLocation2.Items)
                    {
                        strTerminalID += li.Value;
                        strTerminalID += ",";
                    }
                    if (strTerminalID.Length != 0)
                        offerTerminalGroupXRef.terminalGroup.TerminalIDs = strTerminalID.Remove(strTerminalID.Length - 1);
                    else
                        offerTerminalGroupXRef.terminalGroup.TerminalIDs = string.Empty;

                    ID = terminalOfferManager.InsertOfferTerminalGroups(offerTerminalGroupXRef);

                    if (ID != 0)
                    {

                        if (ID == -1)
                        {
                            lblMessageGroup.Text = "At least one terminal group needs to be mapped to an Offer.";
                            lblMessageGroup.Visible = true;
                        }
                        else
                        {
                            lblMessage.Text = "The changes have been successfully saved";
                            ResetTerminals();
                            wdwMessagePopUp.WindowState = DialogWindowState.Normal;
                            ScriptManager.RegisterStartupScript(this, GetType(), "AutoClose", "AutoClose();", true);
                        }
                    }
                    else
                    {
                        lblMessage.Text = "An error has occurred and the changes could not be saved.";
                        wdwMessagePopUp.WindowState = DialogWindowState.Normal;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SaveRecord", "Terminal Groups", ex.Message);
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (rblRevenueToOffers.Checked == false)
            {
                if (ValidateRecord())
                    SaveRecord();
                else
                    lblMessageGroup.Visible = true;
            }
            else
            {
                if (ValidateRevenue())
                    SaveRecord();
                else
                    lblMessageGroup.Visible = true;
            }

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetTerminals();
        }

        private void ResetTerminals()
        {
            ddlProperty.SelectedIndex = -1;
            ddlPropertyRevenue.SelectedIndex = -1;
            lstLocation1.Items.Clear();
            lstLocation2.Items.Clear();
            lblMessageGroup.Visible = false;
            Session["PropertyTypeList"] = _locationTypeList;
            Session["OfferTypeList"] = _OfferTypeList;
            _locationList = new List<TerminalGroup>();
            _addedLocationList = new List<TerminalGroup>();
            _removedLocationList = new List<TerminalGroup>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;

            _offerList = new List<OfferGroup>();
            _addedOfferList = new List<OfferGroup>();
            _removedOfferList = new List<OfferGroup>();
            Session["OfferList"] = _offerList;
            Session["AddedOfferList"] = _addedOfferList;
            Session["RemovedOfferList"] = _removedOfferList;
            ddlProperty_SelectedIndexChanged(this, new EventArgs());
            ddlPropertyRevenue_SelectedIndexChanged(this, new EventArgs());
        }

        public void DisplayTerminals(long BaseOfferID)
        {
            _locationList = terminalOfferManager.GetTerminalOfferGroupsByID(BaseOfferID, Convert.ToInt64(ddlProperty.SelectedValue));

            _addedLocationList = new List<TerminalGroup>();
            _removedLocationList = new List<TerminalGroup>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;
            DisplayLocation();
        }

        private void DisplayLocation()
        {
            List<TerminalGroup> list2 = new List<TerminalGroup>();
            foreach (TerminalGroup one in _locationList)
            {
                list2.Add(new TerminalGroup() { OfferID = one.OfferID, TerminalGroupID = one.TerminalGroupID, GroupName = one.GroupName }); //
            }
            list2.AddRange(_addedLocationList);
            foreach (TerminalGroup one in _removedLocationList)
            {
                list2.Remove(list2.Find(x => x.TerminalGroupID == one.TerminalGroupID));
            }

            List<TerminalGroup> list1 = new List<TerminalGroup>();
            list1.AddRange(_locationTypeList);
            foreach (TerminalGroup one in list2)
            {
                list1.Remove(list1.Find(x => x.TerminalGroupID == one.TerminalGroupID));
            }

            lstLocation1.DataSource = list1;
            lstLocation1.DataBind();
            lstLocation2.DataSource = list2;
            lstLocation2.DataBind();
        }

        #endregion SAVE & CANCEL

        #endregion #region Page Level Events

        #region Private Methods

        private void BindProperty()
        {
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> properties = terminalOfferManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = properties.Where(x => userProps.Contains(x.ID.ToString())).ToList();
            ddlProperty.DataSource = result;
            ddlProperty.DataTextField = "Name";
            ddlProperty.DataValueField = "ID";
            ddlProperty.DataBind();

            result.Insert(0, new LookupInfo() { ID = 0, Name = "Select" });
            ddlProperty.DataSource = result;
            ddlProperty.DataTextField = "Name";
            ddlProperty.DataValueField = "ID";
            ddlProperty.DataBind();
        }

        private void BindActiveOffers(long propertyId)
        {

            List<LookupInfo> offers = terminalOfferManager.GetActiveOffersByPropertyId(propertyId);
            ddlOfferName.DataSource = offers;
            ddlOfferName.DataTextField = "Name";
            ddlOfferName.DataValueField = "ID";
            ddlOfferName.DataBind();

            offers.Insert(0, new LookupInfo() { ID = 0, Name = "Select" });
            ddlOfferName.DataSource = offers;
            ddlOfferName.DataTextField = "Name";
            ddlOfferName.DataValueField = "ID";
            ddlOfferName.DataBind();

        }

        #endregion  Private Methods

        #region RevenueCenterGroup

        private void BindRevenueProperty()
        {
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> properties = terminalOfferManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = properties.Where(x => userProps.Contains(x.ID.ToString())).ToList();

            ddlPropertyRevenue.DataSource = result;
            ddlPropertyRevenue.DataTextField = "Name";
            ddlPropertyRevenue.DataValueField = "ID";
            ddlPropertyRevenue.DataBind();

            result.Insert(0, new LookupInfo() { ID = 0, Name = "Select" });
            ddlPropertyRevenue.DataSource = result;
            ddlPropertyRevenue.DataTextField = "Name";
            ddlPropertyRevenue.DataValueField = "ID";
            ddlPropertyRevenue.DataBind();
        }

        private void BindOfferToList(long propertyId)
        {

            _locationTypeList = terminalOfferManager.GetTerminalGroupsByPropertyID(propertyId);
            lstOfferInclude.DataSource = _locationTypeList;
            lstOfferInclude.DataTextField = "GroupName";
            lstOfferInclude.DataValueField = "TerminalGroupID";
            lstOfferInclude.DataBind();
        }

        private void BindRevenue(long PropertyID)
        {

            _locationList = terminalOfferManager.GetTerminalGroupsByPropertyID(PropertyID);
            ddlRevenueCenterGroup.DataSource = _locationList;
            ddlRevenueCenterGroup.DataTextField = "GroupName";
            ddlRevenueCenterGroup.DataValueField = "TerminalGroupID";
            ddlRevenueCenterGroup.DataBind();

            _locationList.Insert(0, new TerminalGroup() { TerminalGroupID = 0, GroupName = "Select" });
            ddlRevenueCenterGroup.DataSource = _locationList;
            ddlRevenueCenterGroup.DataTextField = "GroupName";
            ddlRevenueCenterGroup.DataValueField = "TerminalGroupID";
            ddlRevenueCenterGroup.DataBind();

        }

        protected void ddlRevenueCenterGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstOfferInclude.Items.Clear();
            lstOfferExclude.Items.Clear();
            txtExcludeOfferSearch.Text = "";
            txtIncludeRevenueSearch.Text = "";
            DisplayOffers(Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue), Convert.ToInt64(ddlPropertyRevenue.SelectedValue));
            btnSave.Visible = true;
            if (ddlRevenueCenterGroup.SelectedValue == "0")
            {
                lstOfferInclude.Items.Clear();
                lstOfferExclude.Items.Clear();
            }
        }

        protected void rblRevenueToOffers_CheckedChanged(object sender, EventArgs e)
        {
            rblOfferToRevenue.Checked = false;
            pnlOfferToRevenue.Visible = false;
            pnlRevenueToOffers.Visible = true;
            ddlProperty.SelectedIndex = -1;
            ddlOfferName.SelectedIndex = -1;
            lstLocation1.Items.Clear();
            lstLocation2.Items.Clear();
            lblMessageGroup.Text = "";
            txtIncludeRevenueSearch.Text = "";
            txtNotIncludeRevenueSearch.Text = "";
        }

        protected void rblOfferToRevenue_CheckedChanged(object sender, EventArgs e)
        {
            rblRevenueToOffers.Checked = false;
            pnlRevenueToOffers.Visible = false;
            pnlOfferToRevenue.Visible = true;
            ddlPropertyRevenue.SelectedIndex = -1;
            ddlRevenueCenterGroup.SelectedIndex = -1;
            lstOfferInclude.Items.Clear();
            lstOfferExclude.Items.Clear();
            lblMessageGroup.Text = "";
            txtExcludeOfferSearch.Text = "";
            txtIncludeOfferSearch.Text = "";

        }

        protected void ddlPropertyRevenue_SelectedIndexChanged(object sender, EventArgs e)
        {
            propertyId = Convert.ToInt64(ddlPropertyRevenue.SelectedValue);
            BindRevenue(propertyId);
            _OfferTypeList = terminalOfferManager.GetOfferGroupListData(ddlPropertyRevenue.SelectedValue.ToString());
            Session["OfferTypeList"] = _OfferTypeList;
            if (ddlRevenueCenterGroup.SelectedValue == "0")
            {
                lstOfferInclude.Items.Clear();
                lstOfferExclude.Items.Clear();
                txtExcludeOfferSearch.Text = "";
                txtIncludeRevenueSearch.Text = "";
            }
        }

        protected void btnOfferSearch_Click(object sender, EventArgs e)
        {
            Session["Tag"] = "ScheduleAddOffer";

            string header = "Offer Search";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchOfferSearchPopUp", "LaunchOfferSearchPopUp('" + header + "');", true);
            ucOfferSearch.ResetControl();

        }
        public void CloseOfferSearchPopUp()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divOfferSearch');", true);
        }
        private void DisplayOffers(long TerminalGroupID, long PropertyID)
        {
            _offerList = terminalOfferManager.GetActiveOfferGroupListData(TerminalGroupID, PropertyID);
            lstOfferInclude.DataSource = _offerList;
            lstOfferInclude.DataBind();

            _addedOfferList = new List<OfferGroup>();
            _removedOfferList = new List<OfferGroup>();
            Session["OfferList"] = _offerList;
            Session["AddedOfferList"] = _addedOfferList;
            Session["RemovedOfferList"] = _removedOfferList;
            DisplayOffersInList();
        }

        private void DisplayOffersInList()
        {
            List<OfferGroup> list2 = new List<OfferGroup>();
            foreach (OfferGroup one in _offerList)
            {
                list2.Add(new OfferGroup() { TerminalGroupID = one.TerminalGroupID, OfferMasterId = one.OfferMasterId, OfferName = one.OfferName });
            }
            if (_addedOfferList != null)
            {
                list2.AddRange(_addedOfferList);
            }
            foreach (OfferGroup one in _removedOfferList)
            {
                list2.Remove(list2.Find(x => x.OfferMasterId == one.OfferMasterId));
            }

            List<OfferGroup> list1 = new List<OfferGroup>();
            if (_OfferTypeList != null)
            {
                list1.AddRange(_OfferTypeList);
            }
            foreach (OfferGroup one in list2)
            {
                list1.Remove(list1.Find(x => x.OfferMasterId == one.OfferMasterId));
            }

            lstOfferExclude.DataSource = list1;
            lstOfferExclude.DataBind();
            lstOfferInclude.DataSource = list2;
            lstOfferInclude.DataBind();
        }

        private void MoveIncludeItems(bool isAdd, string panel)
        {
            try
            {
                if (panel == "Offer")
                {
                    if (isAdd)
                    {
                        for (int i = lstOfferExclude.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstOfferExclude.Items[i].Selected)
                            {
                                lstOfferInclude.Items.Add(lstOfferExclude.Items[i]);
                                lstOfferInclude.ClearSelection();
                                lstOfferExclude.Items.Remove(lstOfferExclude.Items[i]);
                            }
                        }
                    }

                    else
                    {
                        for (int i = lstOfferInclude.Items.Count - 1; i >= 0; i--)
                        {
                            if (lstOfferInclude.Items[i].Selected)
                            {
                                lstOfferExclude.Items.Add(lstOfferInclude.Items[i]);
                                lstOfferExclude.ClearSelection();
                                lstOfferInclude.Items.Remove(lstOfferInclude.Items[i]);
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
                ErrorLoggerDAL.ErrorLog("MoveInterestItems", "ManagePlayerInterests", ex.Message);

            }
        }

        private void MoveAllIncludeItems(bool isAddAll, string panel)
        {
            try
            {
                if (panel == "Offer")
                {
                    if (isAddAll)
                    {
                        for (int i = lstOfferExclude.Items.Count - 1; i >= 0; i--)
                        {
                            lstOfferInclude.Items.Add(lstOfferExclude.Items[i]);
                            lstOfferInclude.ClearSelection();
                            lstOfferExclude.Items.Remove(lstOfferExclude.Items[i]);

                        }

                    }
                    else
                    {
                        for (int i = lstOfferInclude.Items.Count - 1; i >= 0; i--)
                        {
                            lstOfferExclude.Items.Add(lstOfferInclude.Items[i]);
                            lstOfferExclude.ClearSelection();
                            lstOfferInclude.Items.Remove(lstOfferInclude.Items[i]);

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
                ErrorLoggerDAL.ErrorLog("MoveAllInterestItems", "ManagePlayerInterests", ex.Message);

            }
        }
        #endregion

        #region -------------- Add Remove Offer In List ---------------------------

        protected void btnAddOfferOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(false, "Offer");
        }

        protected void btnAddOfferAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(false, "Offer");
        }

        protected void btnRemoveOfferAll_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(true, "Offer");
        }

        protected void btnRemoveOfferOne_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(true, "Offer");
        }


        #endregion

        #region SearchInList
        protected void btnIncludedSearch_Click(object sender, ImageClickEventArgs e)
        {
            long TGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);
            DisplayOfferGroups(TGroupID, "Included");
        }

        protected void btnNotIncludedSearch_Click(object sender, ImageClickEventArgs e)
        {
            long TGroupID = Convert.ToInt64(ddlRevenueCenterGroup.SelectedValue);
            DisplayOfferGroups(TGroupID, "NotIncluded");
        }

        protected void btnIncludeRevenueSearch_Click(object sender, ImageClickEventArgs e)
        {
            long offerId = Convert.ToInt64(ddlOfferName.SelectedValue);
            DisplayOfferRevenueCenter(offerId, "Included");
        }

        protected void btnNotIncludeRevenueSearch_Click(object sender, ImageClickEventArgs e)
        {
            long offerId = Convert.ToInt64(ddlOfferName.SelectedValue);
            DisplayOfferRevenueCenter(offerId, "NotIncluded");
        }

        private void DisplayOfferRevenueCenter(long BaseOfferID, string SearchFilter)
        {
            long PropId = 0;
            PropId = Convert.ToInt64(Convert.ToInt64(ddlProperty.SelectedValue));
            _locationList = terminalOfferManager.GetTerminalOfferGroupsByID(BaseOfferID, PropId);

            _addedLocationList = new List<TerminalGroup>();
            _removedLocationList = new List<TerminalGroup>();
            Session["PropertyList"] = _locationList;
            Session["AddedPropertyList"] = _addedLocationList;
            Session["RemovedPropertyList"] = _removedLocationList;
            DisplayLocation(SearchFilter);
        }

        private void DisplayLocation(string SearchFilter)
        {
            List<TerminalGroup> list2 = new List<TerminalGroup>();
            foreach (TerminalGroup one in _locationList)
            {
                list2.Add(new TerminalGroup() { OfferID = one.OfferID, TerminalGroupID = one.TerminalGroupID, GroupName = one.GroupName }); //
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

        private void DisplayOfferGroups(long TerminalGroupID, string SearchFilter = "")
        {
            long PropertyID = Convert.ToInt64(ddlPropertyRevenue.SelectedValue);
            _offerList = terminalOfferManager.GetActiveOfferGroupListData(TerminalGroupID, PropertyID);
            lstOfferInclude.DataSource = _offerList;
            lstOfferInclude.DataBind();

            _addedOfferList = new List<OfferGroup>();
            _removedOfferList = new List<OfferGroup>();
            Session["OfferList"] = _offerList;
            Session["AddedOfferList"] = _addedOfferList;
            Session["RemovedOfferList"] = _removedOfferList;
            DisplaySearchedOffer(SearchFilter);
        }

        private void DisplaySearchedOffer(string SearchFilter = "")
        {

            List<OfferGroup> list2 = new List<OfferGroup>();
            foreach (OfferGroup one in _offerList)
            {
                list2.Add(new OfferGroup() { TerminalGroupID = one.TerminalGroupID, OfferMasterId = one.OfferMasterId, OfferName = one.OfferName });
            }
            if (_addedOfferList != null)
            {
                list2.AddRange(_addedOfferList);
            }
            foreach (OfferGroup one in _removedOfferList)
            {
                list2.Remove(list2.Find(x => x.OfferMasterId == one.OfferMasterId));
            }

            List<OfferGroup> list1 = new List<OfferGroup>();
            if (_OfferTypeList != null)
            {
                list1.AddRange(_OfferTypeList);
            }
            foreach (OfferGroup one in list2)
            {
                list1.Remove(list1.Find(x => x.OfferMasterId == one.OfferMasterId));
            }

            if (SearchFilter == "NotIncluded")
            {
                list1 = list1.FindAll(x => x.OfferName.ToLower().Contains(txtExcludeOfferSearch.Text.ToLower()));
            }
            if (SearchFilter == "Included")
            {
                list2 = list2.FindAll(x => x.OfferName.ToLower().Contains(txtIncludeOfferSearch.Text.ToLower()));
            }

            lstOfferExclude.DataSource = list1;
            lstOfferExclude.DataBind();
            lstOfferInclude.DataSource = list2;
            lstOfferInclude.DataBind();
        }
        #endregion
    }
}