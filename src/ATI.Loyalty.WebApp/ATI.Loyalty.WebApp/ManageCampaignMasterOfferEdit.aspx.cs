using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using HA.HALo.WebApp.CommonBase;

namespace HA.HALo.WebApp
{
    public partial class ManageCampaignMasterOfferEdit : BasePage
    {
        #region Members
        CampaignManagementManager manager = new CampaignManagementManager();
        TerminalOfferManager terminalOfferManager = new TerminalOfferManager();
        SessionInfo objSessionInfo = new SessionInfo();
        OfferDetails objOfferDetail = new OfferDetails();
        GroupPermissionInfo _objGroupPermission;
        OfferMasterEx objOfferMasterEx;
        List<TerminalGroup> _locationTypeList;
        List<TerminalGroup> _locationList;
        List<TerminalGroup> _addedLocationList;
        List<TerminalGroup> _removedLocationList;
        long ofrMasterId = 0;
        long CampaignID = 0;
        long SegmentID = 0;
        long OfferID = 0;
        string Mode = string.Empty;

        /// <summary>
        /// The pg
        /// </summary>
        private const string PG_ = "PG_";
        /// <summary>
        /// The identifier row
        /// </summary>
        private const string ID_ROW = "ID";
        /// <summary>
        /// The name row
        /// </summary>
        private const string NAME_ROW = "NAME";
        /// <summary>
        /// The kiosk distribution channel
        /// </summary>
        private const string KIOSK_DISTRIBUTION_CHANNEL = "KIOSK";
        /// <summary>
        /// The bco distribution channel
        /// </summary>
        private const string BCO_DISTRIBUTION_CHANNEL = "BCO";
        /// <summary>
        /// The comma split
        /// </summary>
        private const char COMMA_SPLIT = ',';

        private bool _CampaignStatus
        {
            get { return (bool)ViewState["_CampaignStatus"]; }
            set { ViewState["_CampaignStatus"] = value; }
        }

        private DataSet OfferSubTypes
        {
            get { return ViewState["OfferSubTypes"] == null ? new DataSet() : (DataSet)ViewState["OfferSubTypes"]; }
            set { ViewState["OfferSubTypes"] = value; }
        }

        private DataSet OfferTypes
        {
            get { return ViewState["OfferTypes"] == null ? new DataSet() : (DataSet)ViewState["OfferTypes"]; }
            set { ViewState["OfferTypes"] = value; }
        }

        public List<OfferDetails> objOfferGlobal
        {
            get { return ViewState["OfferDetails"] != null ? (List<OfferDetails>)ViewState["OfferDetails"] : null; }
            set { ViewState["OfferDetails"] = value; }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] == null)
                    Response.Redirect("Login.aspx", false);

                if (Session["UserSessionData"] != null)
                {
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
                if (Session["GROUPPERMISSIONS"] != null)
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                if (_objGroupPermission != null && !_objGroupPermission.MODIFYOFFERS)
                {
                    btnSave.Enabled = false;
                    btnSave.CssClass = "GoRight btn btnBlack disableButton";
                    // lnkAdd.Enabled = false;
                }

                lblMessage.Text = "";



                if (!Page.IsPostBack)
                {
                    if (_objGroupPermission != null)
                        chkPrivate.Visible = _objGroupPermission.MANAGEPRIVATEOFFER;

                    if (Request.QueryString["oid"] != "" && Request.QueryString["oid"] != null)
                    {
                        ofrMasterId = Convert.ToInt64(Request.QueryString["oid"]);
                    }
                    if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
                    {
                        CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
                    }
                    if (Request.QueryString["sid"] != "" && Request.QueryString["sid"] != null)
                    {
                        SegmentID = Convert.ToInt64(Request.QueryString["sid"]);
                    }
                    if (Request.QueryString["mode"] != "" && Request.QueryString["mode"] != null)
                    {
                        Mode = Convert.ToString(Request.QueryString["mode"]);
                        hdnMode.Value = Mode;
                    }

                    GetBreadCrumb(CampaignID, SegmentID);
                    BindStatus();
                    hdnCampaignID.Value = Convert.ToString(CampaignID);
                    hdnSegmentID.Value = Convert.ToString(SegmentID);
                    objOfferDetail.CampaignID = CampaignID;
                    objOfferDetail.SegmentID = SegmentID;
                    LoadOfferTypeData();
                    LoadOfferSubTypeData();
                    LoadPropertyData();
                    LoadDistributionChannel();
                    LoadBCOProgram();
                    LoadBCOPackage();
                    LoadBCOBookingType();
                    ControlShowHide();
                    LoadVisiblebeforeDays();
                    DataSet ds = manager.GetCampaignDetails(CampaignID);
                    if (Request.QueryString["oid"] != "" && Request.QueryString["oid"] != null)
                    {
                        OfferID = Convert.ToInt64(Request.QueryString["oid"]);
                        LoadSelectedMasterOfferData(OfferID);
                        txtOfferMasterID.Text = hdnMode.Value == "View" ? OfferID.ToString() : string.Empty;
                    }
                    CheckActiveCampStatus();
                    if (_objGroupPermission != null && !_objGroupPermission.MODIFYOFFERS && (Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Suspended") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Inactive") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Expired")))
                    {
                        EnableDisable(false);
                    }
                    ViewState["NotAssignedProperties"] = "";
                    LoadDisclaimer();
                    if (ddlBookingtype.SelectedValue != "0")
                    {
                        txtBookingPhone.ReadOnly = false;
                        txtBookingPhoneExt.ReadOnly = false;
                        txtBookingPhone.RemoveCssClass("disableTextBox");
                        txtBookingPhone.AddCssClass("form-control");
                        txtBookingPhoneExt.RemoveCssClass("disableTextBox");
                        txtBookingPhoneExt.AddCssClass("form-control");
                        txtBookingPhone.AddCssClass("numeric");
                        txtBookingPhoneExt.AddCssClass("numeric");
                    }

                    if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
                    {
                        CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
                        if (CampaignID > 0)
                        {
                            objOfferDetail.CampaignID = CampaignID;
                            LoadOfferData(objOfferDetail);
                        }
                    }
                }

                EnabaleDisableBCOContent(StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageMasterOffers", ex.Message);
            }
        }

        #region Private Methods

        private void ControlShowHide()
        {
            try
            {
                if (!StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
                {
                    pnlRowBCO.Visible = false;
                }
                else
                {
                    pnlRowBCO.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ControlShowHide", "ManageMasterOffers", ex.Message);
            }
        }

        private void IsEnabledControl(bool flag)
        {
            try
            {
                txtOfferName.Enabled = ddlOfferType.Enabled = ddlOfferSubType.Enabled = txtOfferAmount.Enabled = txtStartDate.Enabled = txtStarttime.Enabled = txtEndDate.Enabled = txtEndTime.Enabled =
                    chkLstWeekDays.Enabled = chkPrintable.Enabled = chkReserve.Enabled = chkPartialRedemptions.Enabled = txtOfferDescription.Enabled = txtAlternateOfferDescription.Enabled = ddlDisclaimer.Enabled = chkLstDistChannel.Enabled = chkKiosk.Enabled =
                    masterPanel.Enabled = ddlBcoPackage.Enabled = ddlBcoProgram.Enabled = txtFriendlyName.Enabled = txtFriendlydate.Enabled = txtFriendlyDescription.Enabled = txtPostingDate.Enabled =
                    txtFinalDate.Enabled = txtBCOdisclaimer.Enabled = ddlBookingtype.Enabled = chkbarCode.Enabled = chkPrintfromBCO.Enabled = chkDispalyAtBco.Enabled = chkOnlineOnly.Enabled = btnSave.Enabled =
                    chklstproperties.Enabled = flag;
                PostingDate.Disabled = FinalDate.Disabled = !flag;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsEnabledControl", "ManageMasterOffers", ex.Message);
            }
        }
        private void CheckActiveCampStatus()
        {
            try
            {
                _CampaignStatus = false;
                if (Request.QueryString["mode"] != "" && Request.QueryString["mode"] != null)
                {
                    Mode = Convert.ToString(Request.QueryString["mode"]);
                    var dsCampaignDetails = manager.GetCampaignDetails(CampaignID);
                    if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0)
                    {
                        if ((Mode == "View") && (Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignStatus"]) == "Active"))
                        {
                            if (_objGroupPermission.EDITCAMPAIGNSTATUS)
                            {
                                if (ddlOfferType.SelectedItem.Text == "Slot Dollar" && Convert.ToDateTime(txtStartDate.Text) < DateTime.Now)
                                {
                                    IsEnabledControl(false);
                                    lblMessage.Text = "The slot dollar cannot be updated due to the date.";
                                    _CampaignStatus = true;
                                }
                                else
                                {
                                    IsEnabledControl(true);
                                }
                            }
                            else
                            {
                                IsEnabledControl(false);
                            }
                        }
                    }
                    if (Mode == "Add")
                    {
                        IsEnabledControl(true);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckActiveCampStatus", "ManageMasterOffers", ex.Message);
            }
        }
        private void LoadVisiblebeforeDays()
        {
            try
            {
                var dsCampaignDetails = manager.GetCampaignDetails(CampaignID);
                if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0)
                {
                    txtVisibleBeforeDays.Text = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["VisibleBeforeDays"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["VisibleBeforeDays"] : string.Empty);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadVisiblebeforeDays", "ManageMasterOffers", ex.Message);
            }
        }
        private void LoadSelectedMasterOfferData(long offerMasterId)
        {
            try
            {
                if (offerMasterId > 0)
                {
                    hdnOfferMasterID.Value = Convert.ToString(offerMasterId);
                    DataSet dsOfferDetails = new DataSet();
                    OfferDetails objOfferDetails = new OfferDetails();
                    objOfferDetails.OfferID = offerMasterId;
                    string PropIDs = string.Empty;
                    dsOfferDetails = manager.GetOfferDetailbyOfferId(objOfferDetails);
                    if (dsOfferDetails != null && dsOfferDetails.Tables.Count > 0 && dsOfferDetails.Tables[0].Rows.Count > 0)
                    {
                        txtOfferMasterID.Text = hdnMode.Value == "View" ? offerMasterId.ToString() : string.Empty;
                        txtVisibleBeforeDays.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["VisibleBeforeDays"]);
                        txtOfferCode.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["OfferCode"]);
                        hidOfferCode.Value = txtOfferCode.Text.Trim();
                        txtOfferName.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["OfferName"]);
                        txtOfferAmount.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["Amount"]);
                        txtOfferDescription.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["Description"]);
                        txtAlternateOfferDescription.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["ShortDescription"]);

                        chkLstWeekDays.Items[0].Selected = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["ValidSunday"]).ToLower() == "true" ? true : false;
                        chkLstWeekDays.Items[1].Selected = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["ValidMonday"]).ToLower() == "true" ? true : false;
                        chkLstWeekDays.Items[2].Selected = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["ValidTuesday"]).ToLower() == "true" ? true : false;
                        chkLstWeekDays.Items[3].Selected = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["ValidWednesday"]).ToLower() == "true" ? true : false;
                        chkLstWeekDays.Items[4].Selected = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["ValidThursday"]).ToLower() == "true" ? true : false;
                        chkLstWeekDays.Items[5].Selected = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["ValidFriday"]).ToLower() == "true" ? true : false;
                        chkLstWeekDays.Items[6].Selected = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["ValidSaturday"]).ToLower() == "true" ? true : false;

                        chkPrintable.Checked = Convert.ToBoolean(dsOfferDetails.Tables[0].Rows[0]["Printable"]);
                        chkPartialRedemptions.Checked = Convert.ToBoolean(dsOfferDetails.Tables[0].Rows[0]["AllowPartialRedemption"]);
                        chkReserve.Checked = Convert.ToBoolean(dsOfferDetails.Tables[0].Rows[0]["Reservable"]);
                        txtStartDate.Text = dsOfferDetails.Tables[0].Rows[0]["AvailableStartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["AvailableStartDate"]).ToString("MM/dd/yyyy");
                        txtStarttime.Text = dsOfferDetails.Tables[0].Rows[0]["AvailableStartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["AvailableStartDate"]).ToShortTimeString();
                        txtEndDate.Text = dsOfferDetails.Tables[0].Rows[0]["AvailableEndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["AvailableEndDate"]).ToString("MM/dd/yyyy");
                        txtEndTime.Text = dsOfferDetails.Tables[0].Rows[0]["AvailableEndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["AvailableEndDate"]).ToShortTimeString();
                        // txtExternallyStartDateTime.Text = dsOfferDetails.Tables[0].Rows[0]["VisibleAfterDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["VisibleAfterDate"]).ToString("MM/dd/yyyy hh:mm tt");
                        //txtExternallyEndDateTime.Text = dsOfferDetails.Tables[0].Rows[0]["VisibleEndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0]["VisibleEndDate"]).ToString("MM/dd/yyyy hh:mm tt");
                        ddlOfferType.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["OfferTypeID"]);
                        LoadOfferSubTypeData();
                        ddlOfferSubType.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["OfferSubTypeID"]);


                        ddlBcoPackage.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["PackageID"]);

                        ddlStatus.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["Active"]);

                        DisplayOfferRevenueCenter(offerMasterId);
                        if (ddlOfferType.SelectedItem.Text.ToUpper() == "BONUSING")
                        {
                            chkKiosk.Visible = false;
                        }
                        else
                        {
                            chkKiosk.Visible = true;
                        }
                        if (_CampaignStatus)
                        {
                            if (ddlStatus.SelectedValue == "0")
                            {
                                ddlStatus.Enabled = false;
                                btnSave.Enabled = false;
                            }
                            else
                            {
                                ddlStatus_SelectedIndexChanged(null, null);
                            }
                        }

                        if (dsOfferDetails.Tables[0].Rows[0]["IsExpired"].ToString() == "True")
                        {
                            lblMessage.Text = String.Format("Offer: {0} has been expired", txtOfferName.Text);
                        }

                        var objP = dsOfferDetails.Tables[0].Rows[0]["Properties"] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["Properties"]);
                        var objPG = dsOfferDetails.Tables[0].Rows[0]["PropertyGroupIDs"] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["PropertyGroupIDs"]);

                        string notAssignedP = "";
                        string assignedPropertyList = "";
                        if (objP != String.Empty)
                        {
                            string[] k = objP.Split(',');
                            for (int m = 0; m <= k.Length - 1; m++)
                            {
                                for (int i = 0; i <= chklstproperties.Items.Count - 1; i++)
                                {
                                    if (chklstproperties.Items[i].Value == "PP_" + k[m].TrimStart())
                                    {
                                        chklstproperties.Items[i].Selected = true;

                                        if (!string.IsNullOrEmpty(assignedPropertyList.Trim()))
                                            assignedPropertyList = assignedPropertyList + ", " + chklstproperties.Items[i].Value;
                                        else
                                            assignedPropertyList = chklstproperties.Items[i].Value;
                                    }
                                }
                            }

                            string[] assignedlst = assignedPropertyList.Split(',');

                            foreach (var propId in k)
                            {
                                foreach (var values in assignedlst)
                                {
                                    if (propId.Trim() == values.Trim())
                                    {
                                        if (!string.IsNullOrEmpty(propId.Trim()))
                                            k = k.Where(s => s.Trim() != values.Trim()).ToArray();
                                    }
                                }
                            }

                            foreach (var item in k)
                            {
                                if (!string.IsNullOrEmpty(notAssignedP))
                                    notAssignedP += ", " + item;
                                else
                                    notAssignedP += item;
                            }

                            ViewState["NotAssignedProperties"] = notAssignedP;
                        }

                        //--------------------------------------------------------------------

                        string notAssignedPG = "";
                        string assignedPropertyGroupList = "";
                        if (objPG != String.Empty)
                        {
                            string[] k = objPG.Split(',');
                            for (int m = 0; m <= k.Length - 1; m++)
                            {
                                for (int i = 0; i <= chklstproperties.Items.Count - 1; i++)
                                {
                                    if (chklstproperties.Items[i].Value == "PG_" + k[m].TrimStart())
                                    {
                                        chklstproperties.Items[i].Selected = true;

                                        if (!string.IsNullOrEmpty(assignedPropertyGroupList.Trim()))
                                            assignedPropertyGroupList = assignedPropertyGroupList + ", " + chklstproperties.Items[i].Value;
                                        else
                                            assignedPropertyGroupList = chklstproperties.Items[i].Value;
                                    }
                                }
                            }

                            string[] assignedlst = assignedPropertyGroupList.Split(',');

                            foreach (var propId in k)
                            {
                                foreach (var values in assignedlst)
                                {
                                    if (propId.Trim() == values.Trim())
                                    {
                                        if (!string.IsNullOrEmpty(propId.Trim()))
                                            k = k.Where(s => s.Trim() != values.Trim()).ToArray();
                                    }
                                }
                            }

                            foreach (var item in k)
                            {
                                if (!string.IsNullOrEmpty(notAssignedPG))
                                    notAssignedPG += ", " + item;
                                else
                                    notAssignedPG += item;
                            }

                            ViewState["NotAssignedPropertiesGroup"] = notAssignedPG;
                        }

                        //---------------------------------------------------------------------

                        var distIds = dsOfferDetails.Tables[0].Rows[0]["DistributionIDs"] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["DistributionIDs"]);
                        if (distIds != String.Empty)
                        {
                            string[] k = distIds.Split(',');
                            for (int m = 0; m <= k.Length - 1; m++)
                            {
                                for (int i = 0; i <= chkLstDistChannel.Items.Count - 1; i++)
                                {
                                    if (chkLstDistChannel.Items[i].Value == k[m].TrimStart())
                                    {
                                        chkLstDistChannel.Items[i].Selected = true;
                                        if (k[m].TrimStart() == "4")
                                        {
                                            pnlRowBCO.Visible = true;
                                        }
                                    }
                                }
                            }

                            long kioskDistributionId;
                            if (long.TryParse(ViewState[KIOSK_DISTRIBUTION_CHANNEL]?.ToString(), out kioskDistributionId))
                            {
                                chkKiosk.Checked = k.Any(x => x.Equals(kioskDistributionId.ToString()));
                            }
                        }

                        var lst = new ListItem { Text = "Select", Value = "0" };
                        var list = manager.GetDisclaimer(null, Convert.ToInt64(ddlOfferSubType.SelectedValue), objP, objPG);
                        if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
                        {
                            ddlDisclaimer.DataSource = list;
                            ddlDisclaimer.DataValueField = "ID";
                            ddlDisclaimer.DataTextField = "Name";
                            ddlDisclaimer.DataBind();
                            ddlDisclaimer.Items.Insert(0, lst);
                        }
                        ddlDisclaimer.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["DisclaimerID"]);
                        txtDisclaimer.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["Disclaimer"]);

                        var panelName = dsOfferDetails.Tables[0].Rows[0]["PanelName"] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0]["PanelName"]);
                        hdnPanelName.Value = panelName;
                        if (dsOfferDetails.Tables[1] != null && dsOfferDetails.Tables[1].Rows.Count > 0)
                        {
                            BindOfferMoreDetails(dsOfferDetails.Tables[1], panelName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadSelectedMasterOfferData", "ManageMasterOffers", ex.Message);
            }
        }

        private void LoadOfferTypeData()
        {
            try
            {
                var li = new ListItem { Text = "Select", Value = "0" };
                OfferTypes = manager.GetOfferType(null);
                ddlOfferType.DataSource = OfferTypes;
                ddlOfferType.DataValueField = "OfferTypeId";
                ddlOfferType.DataTextField = "OfferTypeName";
                ddlOfferType.DataBind();
                ddlOfferType.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadOfferTypeData", "ManageMasterOffers", ex.Message);
            }
        }

        private void LoadOfferSubTypeData()
        {
            try
            {
                DataSet ds = manager.GetOfferSubType(Convert.ToInt64(ddlOfferType.SelectedValue));


                var li = new ListItem { Text = "Select", Value = "0" };
                if (ds.Tables[0].Rows.Count > 0)
                {
                    OfferSubTypes = ds;
                    ddlOfferSubType.DataSource = ds;
                    ddlOfferSubType.DataValueField = "ID";
                    ddlOfferSubType.DataTextField = "OfferSubTypeName";
                    ddlOfferSubType.DataBind();
                    ddlOfferSubType.Items.Insert(0, li);
                    //masterPanel.Visible = true;
                }
                else
                {
                    ddlOfferSubType.Items.Clear();
                    ddlOfferSubType.Items.Insert(0, li);
                    masterPanel.Visible = false;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadOfferSubTypeData", "ManageMasterOffers", ex.Message);
            }
        }

        private void LoadPropertyData()
        {
            try
            {
                var li = new ListItem { Text = "Select", Value = "0" };
                chklstproperties.DataSource = manager.GetPropAndPropGroup(Session["AssignedProperties"].ToString());
                chklstproperties.DataTextField = "Name";
                chklstproperties.DataValueField = "PropertyIDs";
                chklstproperties.DataBind();
                chklstproperties.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPropertyData", "ManageMasterOffers", ex.Message);
            }
        }

        private void LoadDistributionChannel()
        {
            try
            {
                chkLstDistChannel.DataSource = manager.GetDistributionChannelList();
                chkLstDistChannel.DataValueField = "ID";
                chkLstDistChannel.DataTextField = "Description";
                chkLstDistChannel.DataBind();
                if (!StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
                {
                    for (int i = chkLstDistChannel.Items.Count - 1; i >= 0; i--)
                    {
                        if (chkLstDistChannel.Items[i].Text.Equals(BCO_DISTRIBUTION_CHANNEL, StringComparison.InvariantCultureIgnoreCase))
                        {
                            chkLstDistChannel.Items.RemoveAt(i);
                        }
                        else if (chkLstDistChannel.Items[i].Text.Equals(KIOSK_DISTRIBUTION_CHANNEL, StringComparison.InvariantCultureIgnoreCase))
                        {
                            long kioskDistributionId = 0;
                            if (long.TryParse(chkLstDistChannel.Items[i].Value, out kioskDistributionId))
                            {
                                ViewState[KIOSK_DISTRIBUTION_CHANNEL] = kioskDistributionId;
                            }

                            chkLstDistChannel.Items.RemoveAt(i);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadDistributionChannel", "ManageMasterOffers", ex.Message);
            }
        }

        private void LoadBCOProgram()
        {
            try
            {
                BCOProgramManager bcoProgramManager = new BCOProgramManager();
                BCOProgramType bcoTrogramType = new BCOProgramType();
                bcoTrogramType.Active = true;
                var li = new ListItem { Text = "Select", Value = "0" };
                ddlBcoProgram.DataSource = bcoProgramManager.GetProgramType(bcoTrogramType);
                ddlBcoProgram.DataValueField = "BCOProgramId";
                ddlBcoProgram.DataTextField = "Name";
                ddlBcoProgram.DataBind();
                ddlBcoProgram.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadBCOProgram", "ManageMasterOffers", ex.Message);
            }
        }

        private void LoadBCOBookingType()
        {
            try
            {
                var li = new ListItem { Text = "Select", Value = "0" };
                ddlBookingtype.DataSource = manager.GetBCOBookingType(null);
                ddlBookingtype.DataValueField = "ID";
                ddlBookingtype.DataTextField = "Name";
                ddlBookingtype.DataBind();
                ddlBookingtype.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadBCOBookingType", "ManageMasterOffers", ex.Message);
            }
        }

        private void LoadBCOPackage()
        {
            try
            {
                var li = new ListItem { Text = "Select", Value = "0" };
                ddlBcoPackage.DataSource = manager.GetBCOPackage(null, CampaignID);
                ddlBcoPackage.DataValueField = "ID";
                ddlBcoPackage.DataTextField = "Name";
                ddlBcoPackage.DataBind();
                ddlBcoPackage.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadBCOPackage", "ManageMasterOffers", ex.Message);
            }
        }

        private void LoadDisclaimer()
        {
            try
            {
                var chklist = chklstproperties.SelectedValue.ToString();
                var chklistArray = chklist.Split(',');
                var PropertyGroupIDs = string.Empty;
                var ProperityList = string.Empty;
                foreach (string t in chklistArray)
                {
                    if ((Convert.ToString(t)).Contains("PG_"))
                        PropertyGroupIDs += string.Concat(Convert.ToString((t)).Replace("PG_", ""), ",");
                    if ((Convert.ToString(t)).Contains("PP_"))
                        ProperityList += string.Concat(Convert.ToString((t)).Replace("PP_", ""), ",");
                }

                var lst = new ListItem { Text = "Select", Value = "0" };
                var list = manager.GetDisclaimer(null, Convert.ToInt64(ddlOfferSubType.SelectedValue), ProperityList, PropertyGroupIDs);
                if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(ddlDisclaimer.SelectedValue);
                    ddlDisclaimer.DataSource = list;
                    ddlDisclaimer.DataValueField = "ID";
                    ddlDisclaimer.DataTextField = "Name";
                    ddlDisclaimer.DataBind();
                    ddlDisclaimer.Items.Insert(0, lst);

                    var rowCol = list.Tables[0].AsEnumerable();
                    var DisclaimerID = (from r in rowCol
                                        where r.Field<System.Int64>("ID") == Convert.ToInt64(selectedID)
                                        select r.Field<System.Int64>("ID")).FirstOrDefault<System.Int64>();
                    if (DisclaimerID != 0)
                    {
                        ddlDisclaimer.SelectedValue = Convert.ToString(selectedID);
                        txtDisclaimer.Text = (from r in rowCol
                                              where r.Field<System.Int64>("ID") == Convert.ToInt64(selectedID)
                                              select r.Field<System.String>("Disclaimer").ToString()).FirstOrDefault();
                    }
                    else
                    {
                        txtDisclaimer.Text = string.Empty;
                    }

                }
                else
                {
                    ddlDisclaimer.Items.Clear();
                    ddlDisclaimer.Items.Insert(0, lst);
                    txtDisclaimer.Text = string.Empty;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadDisclaimer", "ManageMasterOffers", ex.Message);
            }
        }

        public void ResetAllFilters()
        {
            try
            {
                txtOfferAmount.Text = string.Empty;
                txtOfferMasterID.Text = string.Empty;
                txtOfferCode.Text = string.Empty;
                txtOfferName.Text = string.Empty;
                txtStartDate.Text = string.Empty;
                txtStarttime.Text = string.Empty;
                txtEndDate.Text = string.Empty;
                txtEndTime.Text = string.Empty;
                chkPrintable.Checked = false;
                chkPartialRedemptions.Checked = false;
                chkReserve.Checked = false;
                chklstproperties.SelectedValue = "0";
                chkLstDistChannel.ClearSelection();
                chkKiosk.Checked = false;
                chkLstWeekDays.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ResetAllFilters", "ManageMasterOffers", ex.Message);
            }
        }

        public void ResetAll()
        {
            try
            {
                txtOfferMasterID.Text = string.Empty;
                txtOfferCode.Text = string.Empty;
                txtOfferName.Text = string.Empty;
                txtOfferAmount.Text = string.Empty;
                txtOfferDescription.Text = string.Empty;
                txtAlternateOfferDescription.Text = string.Empty;
                txtDisclaimer.Text = string.Empty;
                txtStarttime.Text = string.Empty;
                txtStartDate.Text = string.Empty;
                txtEndDate.Text = string.Empty;
                txtEndTime.Text = string.Empty;
                ddlStatus.SelectedIndex = -1;
                chkLstWeekDays.ClearSelection();

                chkPrintable.Checked = false;
                chkPartialRedemptions.Checked = false;
                chkReserve.Checked = false;
                LoadPropertyData();
                hdnOfferMasterID.Value = string.Empty;
                txtVisibleBeforeDays.Text = string.Empty;

                ddlOfferType.SelectedIndex = 0;
                ddlOfferSubType.SelectedIndex = 0;
                ddlBcoPackage.SelectedIndex = 0;
                ddlBcoProgram.SelectedIndex = 0;
                ddlBookingtype.SelectedIndex = 0;
                ddlDisclaimer.SelectedIndex = 0;
                hdnError.Value = "";
                if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
                {
                    CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
                    if (CampaignID > 0)
                    {
                        objOfferDetail.CampaignID = CampaignID;
                        LoadOfferData(objOfferDetail);
                    }
                }

                LstNonselectedsites.Items.Clear();
                lstselectedSites.Items.Clear();
                chkLstDistChannel.ClearSelection();
                chkKiosk.Checked = false;
                chkKiosk.Visible = true;
                txtAmenitiesBilldept.Text = string.Empty;
                ddlAmentyGenOffer.SelectedIndex = -1;
                ddlBcoPackage.SelectedIndex = 0;
                ddlBcoProgram.SelectedIndex = 0;
                txtFriendlyName.Text = string.Empty;
                txtFriendlydate.Text = string.Empty;
                txtFriendlyDescription.Text = string.Empty;
                txtPostingDate.Text = string.Empty;
                txtFinalDate.Text = string.Empty;
                txtBCOdisclaimer.Text = string.Empty;
                ddlBookingtype.SelectedIndex = 0;
                txtBookingPhone.Text = string.Empty;
                txtBookingPhoneExt.Text = string.Empty;
                chkbarCode.Checked = false;
                chkPrintfromBCO.Checked = false;
                chkDispalyAtBco.Checked = false;
                chkOnlineOnly.Checked = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ResetAll", "ManageMasterOffers", ex.Message);
            }
        }

        private void BindStatus()
        {
            try
            {
                DataTable dtStatus = new DataTable();
                dtStatus.Columns.Add(new DataColumn("Name", typeof(System.String)));
                dtStatus.Columns.Add(new DataColumn("ID", typeof(System.String)));

                dtStatus.Rows.Add(new string[] { "Active", "1" });
                dtStatus.Rows.Add(new string[] { "Inactive", "0" });

                ddlStatus.DataSource = dtStatus;
                ddlStatus.DataValueField = "ID";
                ddlStatus.DataTextField = "Name";
                ddlStatus.DataBind();
                ClearStatus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindStatus", "ManageMasterOffers", ex.Message);
            }
        }

        public void ClearStatus()
        {
            try
            {
                ddlStatus.ClearSelection();
                ddlStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClearStatus", "ManageMasterOffers", ex.Message);
            }
        }

        Dictionary<long, string> selectedOfferIds = new Dictionary<long, string>();
        private bool Validation()
        {
            if (chklstproperties.SelectedValue != "0" && ddlDisclaimer.SelectedValue == "0") // Because Disclaimer dropdown will be populated, when OfferType --> OfferSubType and Property have been selected.
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Please select a valid Offer Type, Offer SubType and then Disclaimer.');", true);
                return false;
            }

            if (ddlOfferType.SelectedValue != "0" && ddlOfferSubType.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Please select a valid Offer SubType.');", true);
                return false;
            }

            if (ddlOfferSubType.SelectedValue != "0" && chklstproperties.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Please select a valid Property/Property Group.');", true);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStartDate.Text) ^ string.IsNullOrWhiteSpace(txtStarttime.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Please select a valid combination of Start Date and Start Time.');", true);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEndDate.Text) ^ string.IsNullOrWhiteSpace(txtEndTime.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Please select a valid combination of End Date and End Time.');", true);
                return false;
            }

            var dsCampaignDetails = new DataSet();
            if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
            {
                CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
                DateTime? CampaignEnddateTime = null;

                dsCampaignDetails = manager.GetCampaignDetails(CampaignID);
                if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0)
                {
                    DateTime CampaignStartdateTime = Convert.ToDateTime(dsCampaignDetails.Tables[0].Rows[0]["CampaignStartDate"]);
                    if (dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"] != null)
                    {
                        CampaignEnddateTime = Convert.ToDateTime(dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"]);
                    }
                    if ((txtStartDate.Text != "") && (txtStarttime.Text != ""))
                    {
                        if (CampaignStartdateTime != null)
                        {
                            DateTime? ofrStartDateTime = DateTime.Parse(txtStartDate.Text + ' ' + txtStarttime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            if (CampaignStartdateTime > ofrStartDateTime)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Offer start date cannot be less than its campaign start date.');", true);
                                return false;
                            }
                        }
                    }
                    if ((txtEndDate.Text != "") && (txtEndTime.Text != ""))
                    {
                        if (CampaignEnddateTime != null)
                        {
                            DateTime? ofrEndDateTime = DateTime.Parse(txtEndDate.Text + ' ' + txtEndTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            if (CampaignEnddateTime < ofrEndDateTime)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Offer end date cannot be greater than its campaign end date.');", true);
                                return false;
                            }
                        }
                    }
                }
            }
            SegmentID = Convert.ToInt64(hdnSegmentID.Value);
            if (SegmentID > 0 && hdnOfferMasterID.Value != "")
            {
                List<OfferDetails> list = manager.GetMasterOffersListBySegmentID(SegmentID);
                list = list.FindAll(x => x.OfferCode.ToLower() == txtOfferCode.Text.ToLower().Trim() && x.SegmentID == SegmentID && x.OfferCode != hidOfferCode.Value);
                if (list.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Offer is already exists for this segment');", true);
                    return false;
                }
            }
            else
            {
                List<OfferDetails> list = manager.GetMasterOffersListBySegmentID(SegmentID);
                list = list.FindAll(x => x.OfferCode.ToLower() == txtOfferCode.Text.ToLower().Trim() && x.SegmentID == SegmentID);

                if (list.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Offer is already exists for this segment');", true);
                    return false;
                }
            }
            bool valid = false;
            Dictionary<long, string> selectedSegment = new Dictionary<long, string>();

            string status = string.Empty;
            string selectedOff = string.Empty;
            foreach (GridRecord grow in wdgMasterOfrList.Rows)
            {
                string rowSelected = Localize("SELECTED");
                string functionId = Convert.ToString(grow.Items[0].Value);
                bool isSelected = Convert.ToBoolean(grow.Items[1].Value);
                long segmentId = Convert.ToInt64(grow.Items[9].Value);
                if (isSelected)
                {
                    valid = true;
                    if (_objGroupPermission.MANAGEPRIVATEOFFER && chkPrivate.Checked)
                    {
                        if (selectedSegment.ContainsKey(segmentId))
                        {
                            status = $"{status},{rowSelected}";
                            selectedOff = $"{selectedOff},{functionId}";
                            selectedSegment[segmentId] = status;
                            selectedOfferIds[segmentId] = selectedOff;
                        }
                        else
                        {
                            status = rowSelected;
                            selectedOff = functionId;
                            selectedSegment.Add(segmentId, status);
                            selectedOfferIds.Add(segmentId, selectedOff);
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
            if (!valid)
            {
                lblMessage.Text = "Please select an offer.";
                return false;
            }
            string validationMessage = string.Empty;
            if (_objGroupPermission.MANAGEPRIVATEOFFER && chkPrivate.Checked && !CheckOfferSegmentPrivateOrNonPrivate(selectedSegment, ref validationMessage))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ErrorMessage", "SuccessMessage('" + validationMessage + "');", true);
                return false;
            }
            return true;
        }
        private bool CheckOfferSegmentPrivateOrNonPrivate(Dictionary<long, string> segmentCollection, ref string mess)
        {
            //Checking validation if private offer cannot be clubbed with non private offer and vice versa.            
            foreach (var item in segmentCollection.Keys)
            {
                List<OfferDetails> list = manager.GetMasterOffersListBySegmentID(item);

                var privateCount = list?.Where(x => x.IsPrivate.Value).Count();

                var nonPrivateCount = list?.Where(x => !x.IsPrivate.Value).Count();

                var selectionList = segmentCollection[item];

                var off = selectedOfferIds[item];

                string offerName = list.Where(x => x.OfferID == Convert.ToInt64(off.Split(',')[0])).FirstOrDefault()?.OfferName;

                if (privateCount.HasValue && privateCount.Value > 0 && selectionList.Split(',').Where(x => x.ToString() == Localize("SELECTED")).Count() == privateCount.Value && _objGroupPermission.MANAGEPRIVATEOFFER)
                {
                    continue;
                }
                else if (privateCount.HasValue && privateCount.Value > 0 && selectionList.Split(',').Where(x => x.ToString() == Localize("SELECTED")).Count() != privateCount.Value && !chkPrivate.Checked)
                {
                    mess = string.Format(Localize("PRIVATE_OFFER_VALIDATION_MESSAGE"), offerName);
                    return false;
                }

                else if (nonPrivateCount.HasValue && nonPrivateCount.Value > 0 && selectionList.Split(',').Where(x => x.ToString() == Localize("SELECTED")).Count() == nonPrivateCount.Value)
                {
                    continue;
                }

                else if (nonPrivateCount.HasValue && nonPrivateCount.Value > 0 && selectionList.Split(',').Where(x => x.ToString() == Localize("SELECTED")).Count() != nonPrivateCount.Value && chkPrivate.Checked)
                {
                    mess = string.Format(Localize("NONPRIVATE_OFFER_VALIDATION_MESSAGE"), offerName);
                    return false;
                }

            }
            return true;
        }
        public void GetBreadCrumb(long CampaignID, long SegmentID)
        {
            try
            {
                var campaignName = string.Empty;
                var segmentName = string.Empty;
                var campaignDetail = manager.GetCampaignDetails(CampaignID);

                Segment objSegment = new Segment();
                objSegment.SegmentID = SegmentID;
                if (Session["DefaultProp"] != null && !string.IsNullOrEmpty(Session["DefaultProp"].ToString()))
                {
                    objSegment.PropertyId = Convert.ToInt64(Session["DefaultProp"]);
                }
                var segmentDetail = manager.GetSegmentBySegmentID(objSegment);

                if (campaignDetail != null && campaignDetail.Tables.Count > 0 && campaignDetail.Tables[0].Rows.Count > 0)
                    campaignName = Convert.ToString(campaignDetail.Tables[0].Rows[0]["CampaignName"]);

                if (segmentDetail != null && segmentDetail.Tables.Count > 0 && segmentDetail.Tables[0].Rows.Count > 0)
                    segmentName = Convert.ToString(segmentDetail.Tables[0].Rows[0]["SegmentName"]);

                dvBCOffer.InnerHtml = string.Format("<span><a class='breadcrumb' href='ManageCampaignEdit.aspx?Campid={0}&mode=View'>{1}</a></span>" +
                                                    "<span>  >>  Modify Offers<span>"
                                                     , CampaignID.ToString(), campaignName, SegmentID.ToString(), segmentName);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBreadCrumb", "ManageMasterOffers", ex.Message);
            }
        }

        #endregion  Private Methods

        protected void btnViewBlackOuts_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnOfferMasterID.Value != "")
                {
                    Response.Redirect("ManageMasterOfferBlackouts.aspx?oid=" + hdnOfferMasterID.Value + "&cid=" + Request.QueryString["cid"] + "&sid=" + Request.QueryString["sid"], false);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Select an offer from the list.');", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnViewBlackOuts_Click", "ManageMasterOffers", ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            long result = 0;
            try
            {
                if (Validation())
                {
                    ucOverride1.OverrideTypeID = (long)OverRideType.ModifyOffers;
                    if (ucOverride1.ShowUI)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthenticationPopup", "AuthenticationPopup('Authorization');", true);
                    }
                    else
                    {
                        OfferDetails objOffer = new OfferDetails();
                        if (!string.IsNullOrWhiteSpace(hdnCampaignID.Value))
                            objOffer.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
                        if (!string.IsNullOrWhiteSpace(hdnSegmentID.Value))
                            objOffer.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
                        if (!string.IsNullOrWhiteSpace(txtOfferName.Text))
                            objOffer.OfferName = txtOfferName.Text.Trim();
                        if (ddlOfferType.SelectedValue != "0")
                            objOffer.OfferTypeID = Convert.ToInt64(ddlOfferType.SelectedValue);
                        if (ddlOfferSubType.SelectedValue != "0")
                            objOffer.OfferSubTypeID = Convert.ToInt64(ddlOfferSubType.SelectedValue);
                        if (txtOfferAmount.Text != "")
                            objOffer.Amount = Convert.ToDecimal(txtOfferAmount.Text);
                        if (!string.IsNullOrWhiteSpace(txtOfferDescription.Text))
                            objOffer.OfferDescription = txtOfferDescription.Text.Trim();
                        if (!string.IsNullOrWhiteSpace(txtAlternateOfferDescription.Text))
                            objOffer.AlternateDescription = txtAlternateOfferDescription.Text.Trim();
                        if (ddlDisclaimer.SelectedValue != "0")
                            objOffer.DisclaimerID = Convert.ToInt64(ddlDisclaimer.SelectedValue);
                        if (!string.IsNullOrWhiteSpace(txtVisibleBeforeDays.Text))
                            objOffer.VisibleBeforeDays = Convert.ToInt64(txtVisibleBeforeDays.Text);
                        string dte = txtStartDate.Text;
                        string tme = txtStarttime.Text;
                        if ((dte != "") && (tme != ""))
                        {
                            DateTime availablestartTime = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            objOffer.AvailableStartDateTime = availablestartTime;
                        }
                        string dteEnd = txtEndDate.Text;
                        string timeEnd = txtEndTime.Text;
                        if ((dteEnd != "") && (timeEnd != ""))
                        {
                            DateTime endDateTime = DateTime.Parse(dteEnd + ' ' + timeEnd, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            objOffer.AvailableEndDateTime = endDateTime;
                        }
                        objOffer.IsPrivate = chkPrivate.Checked ? true : default(bool?);
                        this.UpdateWeekDaySelection(objOffer);
                        objOffer.Printable = chkPrintable.Checked ? true : default(bool?);
                        objOffer.AllowPartialRedemption = chkPartialRedemptions.Checked ? true : default(bool?);
                        objOffer.Reservable = chkReserve.Checked ? true : default(bool?);
                        objOffer.Status = ddlStatus.SelectedValue;
                        var chklist = chklstproperties.SelectedValue.ToString();

                        var chklistArray = chklist.Split(',');
                        foreach (string t in chklistArray)
                        {
                            if ((Convert.ToString(t)).Contains("PG_"))
                                objOffer.PropertyGroupIDs += string.Concat(Convert.ToString((t)).Replace("PG_", ""), ",");
                            if ((Convert.ToString(t)).Contains("PP_"))
                                objOffer.ProperityList += string.Concat(Convert.ToString((t)).Replace("PP_", ""), ",");
                        }

                        string allAssignedProperties = ViewState["NotAssignedProperties"].ToString();

                        var chkDistributionlist = string.Join(", ", chkLstDistChannel.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
                        this.UseKioskDistributionChannel(ref chkDistributionlist);
                        objOffer.DistributionList = chkDistributionlist == string.Empty ? null : chkDistributionlist;
                        objOffer.PackageID = ddlBcoPackage.SelectedValue == "-1" ? (long?)null : Convert.ToInt64(ddlBcoPackage.SelectedValue);
                        objOfferMasterEx = SetOfferExValues();
                        objOffer.OfferMasterExDetails = objOfferMasterEx;
                        objOfferDetail.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
                        DataSet ds = manager.GetMasterOffersByCampaignDataSet(objOfferDetail);

                        OfferDetails offerDetails = new OfferDetails { CampaignID = Convert.ToInt64(hdnCampaignID.Value) };
                        var objOfferList = manager.GetMasterOffersByCampaign(offerDetails);

                        string hasAccess = "";
                        if (ds != null)
                        {
                            if (ds.Tables.Count > 0)
                            {
                                DataTable dt = ds.Tables[0];

                                foreach (DataRow dr in dt.Rows)
                                {
                                    foreach (GridRecord grow in wdgMasterOfrList.Rows)
                                    {
                                        string functionId = Convert.ToString(grow.Items[0].Value);
                                        bool isSelected = Convert.ToBoolean(grow.Items[1].Value);

                                        if (dr["ID"].ToString() == functionId)
                                        {
                                            dr["IsExpired"] = isSelected;
                                            break;
                                        }
                                    }
                                    if ((bool)dr["IsExpired"])
                                    {
                                        hasAccess += dr["ID"] + ",";
                                        objOffer.UpdatedBy = objSessionInfo.LoginName;
                                        objOffer.OfferID = Convert.ToInt64(dr["ID"]);
                                        objOfferMasterEx.OfferMasterID = Convert.ToInt64(dr["ID"]);
                                        objOffer.OfferMasterExDetails = objOfferMasterEx;

                                        if (!string.IsNullOrEmpty(dte) && string.IsNullOrEmpty(tme))
                                        {
                                            if (objOfferList.Exists(X => X.OfferID == objOffer.OfferID))
                                            {
                                                DateTime? asdt = objOfferList.First(X => X.OfferID == objOffer.OfferID).StartDate;
                                                objOffer.AvailableStartDateTime = DateTime.Parse(dte + ' ' + Convert.ToDateTime(asdt).TimeOfDay, CultureInfo.InvariantCulture, DateTimeStyles.None);
                                            }
                                        }

                                        if (!string.IsNullOrEmpty(dteEnd) && string.IsNullOrEmpty(timeEnd))
                                        {
                                            if (objOfferList.Exists(X => X.OfferID == objOffer.OfferID))
                                            {
                                                DateTime? asdt = objOfferList.First(X => X.OfferID == objOffer.OfferID).EndDate;
                                                objOffer.AvailableEndDateTime = DateTime.Parse(dteEnd + ' ' + Convert.ToDateTime(asdt).TimeOfDay, CultureInfo.InvariantCulture, DateTimeStyles.None);
                                            }
                                        }

                                        result = manager.UpdateMasterOfferDetailsCampaign(objOffer);
                                        if (result > 0)
                                        {
                                            string strTerminalID = "";
                                            foreach (ListItem li in lstselectedSites.Items)
                                            {
                                                strTerminalID += li.Value;
                                                strTerminalID += ",";
                                            }
                                            if (strTerminalID.Length != 0)
                                            {
                                                SaveRevenueCenterMapping(Convert.ToInt64(dr["ID"]));
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        if (hasAccess != "")
                            hasAccess = hasAccess.Substring(0, hasAccess.Length - 1);
                        if (result > 0)
                        {
                            objOfferDetail.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
                            ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully updated.');", true);
                            hdnError.Value = "Success";
                            LstNonselectedsites.Items.Clear();
                            lstselectedSites.Items.Clear();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageMasterOffers", ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have not been saved.');", true);
            }
        }


        private OfferMasterEx SetOfferExValues()
        {
            objOfferMasterEx = new OfferMasterEx();
            try
            {
                DateTime dt = new DateTime();
                var PanelType = ddlOfferType.SelectedItem.Text.Replace(" ", string.Empty).ToUpper();//hdnPanelName.Value;
                objOfferMasterEx.ProgramID = ddlBcoProgram.SelectedValue == "-1" ? (long?)null : Convert.ToInt64(ddlBcoProgram.SelectedValue);
                objOfferMasterEx.FriendlyName = txtFriendlyName.Text == "" ? null : txtFriendlyName.Text;
                objOfferMasterEx.FriendlyStartDate = txtFriendlydate.Text == "" ? null : txtFriendlydate.Text; ;
                objOfferMasterEx.FriendlyDescription = txtFriendlyDescription.Text == "" ? null : txtFriendlyDescription.Text;
                if (DateTime.TryParse(txtPostingDate.Text, out dt))
                {
                    objOfferMasterEx.PostingDate = Convert.ToDateTime(txtPostingDate.Text);
                }
                if (DateTime.TryParse(txtFinalDate.Text, out dt))
                {
                    objOfferMasterEx.FinalDate = Convert.ToDateTime(txtFinalDate.Text);
                }

                objOfferMasterEx.FriendlyDisclaimer = txtBCOdisclaimer.Text == "" ? null : txtBCOdisclaimer.Text; ;
                objOfferMasterEx.BookingTypeID = ddlBookingtype.SelectedValue == "0" ? (long?)null : Convert.ToInt64(ddlBookingtype.SelectedValue);
                objOfferMasterEx.BookingPhoneNumber = txtBookingPhone.Text;
                objOfferMasterEx.BookingPhoneExt = txtBookingPhoneExt.Text;

                objOfferMasterEx.PrintBCO = chkPrintfromBCO.Checked ? true : default(bool?);
                objOfferMasterEx.OnlineOnly = chkOnlineOnly.Checked ? true : default(bool?);
                objOfferMasterEx.BarCode = chkbarCode.Checked ? true : default(bool?);


                if (Enum.IsDefined(typeof(PanelTypeEnum), PanelType))
                {
                    switch ((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), PanelType))
                    {
                        case PanelTypeEnum.HOTEL:
                            objOfferMasterEx.BillingDepartment = txtHotelBillDept.Text;
                            objOfferMasterEx.GeneralOffer =
                                Convert.ToBoolean(ddlHotelGenOffer.SelectedValue == "0" ? "false" : "true");
                            objOfferMasterEx.YieldRank = txtHtlRank.Text;
                            objOfferMasterEx.ResnetCode = txtResnetCode.Text;
                            break;

                        case PanelTypeEnum.FOOD:
                            objOfferMasterEx.BillingDepartment = txtFoodBillDept.Text;
                            objOfferMasterEx.GeneralOffer =
                                Convert.ToBoolean(ddlFoodGenOffer.SelectedValue == "0" ? "false" : "true");
                            break;

                        case PanelTypeEnum.GAMING:
                            objOfferMasterEx.BillingDepartment = txtGameBillDept.Text;
                            objOfferMasterEx.GeneralOffer =
                                Convert.ToBoolean(ddlGameGenOffer.SelectedValue == "0" ? "false" : "true");
                            objOfferMasterEx.GroupCode = txtGameGrpCode.Text;
                            objOfferMasterEx.Multiplier = txtGameMultiplier.Text == "" ? (long?)null : Convert.ToInt64(txtGameMultiplier.Text);
                            break;

                        case PanelTypeEnum.PROMOTIONS:
                            objOfferMasterEx.BillingDepartment = txtPromotionBillDept.Text;
                            objOfferMasterEx.GeneralOffer =
                                Convert.ToBoolean(ddlPromoGenOffer.SelectedValue == "0" ? "false" : "true");
                            objOfferMasterEx.MysteryPrize = txtPromoMysterypPrize.Text;
                            objOfferMasterEx.SweepTakes = txtPromoSweepStakes.Text;
                            objOfferMasterEx.Entries = txtPromoEntry.Text == "" ? (long?)null : Convert.ToInt64(txtPromoEntry.Text);
                            break;

                        case PanelTypeEnum.EVENT:
                            objOfferMasterEx.BillingDepartment = txtEventBillDept.Text;
                            objOfferMasterEx.EventCode = txtEventCode.Text;
                            objOfferMasterEx.MaxGuests = txtEventGuest.Text == "" ? (long?)null : Convert.ToInt64(txtEventGuest.Text);
                            break;

                        case PanelTypeEnum.AMENITIES:
                            objOfferMasterEx.BillingDepartment = txtAmenitiesBilldept.Text;
                            objOfferMasterEx.GeneralOffer =
                                Convert.ToBoolean(ddlAmentyGenOffer.SelectedValue == "0" ? "false" : "true");
                            break;

                        case PanelTypeEnum.MISC:
                            objOfferMasterEx.BillingDepartment = txtMiscBilldept.Text;
                            objOfferMasterEx.GeneralOffer =
                                Convert.ToBoolean(ddlMiscGenOffer.SelectedValue == "0" ? "false" : "true");
                            objOfferMasterEx.MysteryPrize = txtMiscMysterypPrize.Text;
                            objOfferMasterEx.SweepTakes = txtMiscSweepStakes.Text;
                            objOfferMasterEx.Entries = txtMiscEntry.Text == "" ? (long?)null : Convert.ToInt64(txtMiscEntry.Text);
                            break;

                        case PanelTypeEnum.SLOTDOLLAR:
                            objOfferMasterEx.BillingDepartment = txtSlotBillDept.Text;
                            objOfferMasterEx.GeneralOffer =
                                Convert.ToBoolean(ddlSlotGenOffer.SelectedValue == "0" ? "false" : "true");
                            objOfferMasterEx.ReqOfferRedemption = Convert.ToBoolean(ddlSlotOfferRedemp.SelectedValue == "0" ? "false" : "true");
                            // objOfferMasterEx.EarnPoints = txtSlotEarnPoint.Text == "" ? (long?)null : Convert.ToInt64(txtSlotEarnPoint.Text);
                            objOfferMasterEx.EarnPoints = txtSlotEarnPoint.Text == "N" ? 0 : (long?)null;
                            objOfferMasterEx.EBonusCode = txtSlotEbonus.Text;
                            objOfferMasterEx.DaysToExpire = txtSlotDayExpire.Text == "" ? (long?)null : Convert.ToInt64(txtSlotDayExpire.Text);
                            objOfferMasterEx.DaysToQualify = txtSlotDayQualifier.Text == "" ? (long?)null : Convert.ToInt64(txtSlotDayQualifier.Text);
                            objOfferMasterEx.PlayAmount = txtSlotPlayAmount.Text == "" ? (decimal?)null : Convert.ToDecimal(txtSlotPlayAmount.Text);
                            objOfferMasterEx.GetAmount = txtGetAmount.Text == "" ? (decimal?)null : Convert.ToDecimal(txtGetAmount.Text);
                            objOfferMasterEx.CreditType = txtSlotCredit.Text;
                            objOfferMasterEx.PIN = Convert.ToBoolean(ddlSlotPin.SelectedValue == "0" ? "false" : "true");
                            objOfferMasterEx.Increment = txtSlotIncrement.Text == "" ? (decimal?)null : Convert.ToDecimal(txtSlotIncrement.Text);
                            break;
                        case PanelTypeEnum.TOURNAMENT:
                            objOfferMasterEx.BillingDepartment = txtTournamentBillDept.Text;
                            objOfferMasterEx.EventCode = txtTourEventCode.Text;
                            objOfferMasterEx.MaxGuests = txtTourGuest.Text == "" ? (long?)null : Convert.ToInt64(txtTourGuest.Text);
                            break;

                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SetOfferExValues", "ManageMasterOffers", ex.Message);
            }
            return objOfferMasterEx;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("ManageCampaigns.aspx", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "ManageMasterOffers", ex.Message);
            }
        }

        protected void ddlOfferType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlOfferType.SelectedItem.Text.ToUpper() == "BONUSING")
            {
                chkKiosk.Visible = false;
                chkPrivate.Checked = false;
                chkPrivate.Enabled = false;
                chkPrivate.ToolTip = Localize("BONUSING_CANNOT_PRIVATE");
            }
            else
            {
                chkKiosk.Visible = true;
                chkPrivate.Enabled = true;
                chkPrivate.ToolTip = string.Empty;
            }
            masterPanel.Visible = false;
            LoadOfferSubTypeData();
        }

        protected void ddlDisclaimer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var chklist = chklstproperties.SelectedValue.ToString();
                var chklistArray = chklist.Split(',');
                var PropertyGroupIDs = string.Empty;
                var ProperityList = string.Empty;
                foreach (string t in chklistArray)
                {
                    if ((Convert.ToString(t)).Contains("PG_"))
                        PropertyGroupIDs += string.Concat(Convert.ToString((t)).Replace("PG_", ""), ",");
                    if ((Convert.ToString(t)).Contains("PP_"))
                        ProperityList += string.Concat(Convert.ToString((t)).Replace("PP_", ""), ",");
                }
                DataSet ds = manager.GetDisclaimer(Convert.ToInt64(ddlDisclaimer.SelectedValue), Convert.ToInt64(ddlOfferSubType.SelectedValue), ProperityList, PropertyGroupIDs);
                txtDisclaimer.Text = ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0]["Disclaimer"].ToString() : string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlDisclaimer_SelectedIndexChanged", "ManageMasterOffers", ex.Message);
            }
        }

        protected void ddlOfferSubType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // To Load Disclaimer
            try
            {
                LoadDisclaimer();

                //DataSet dsPanel = manager.GetOfferSubTypePanel(Convert.ToInt64(ddlOfferSubType.SelectedValue));
                // if (dsPanel != null && dsPanel.Tables.Count > 0 && dsPanel.Tables[0].Rows.Count > 0)
                if (Convert.ToInt64(ddlOfferType.SelectedValue) > 0 && Convert.ToInt64(ddlOfferSubType.SelectedValue) > 0)
                {
                    masterPanel.Visible = true;
                    //var objPanelType = dsPanel.Tables[0].Rows[0]["PanelName"].ToString();
                    var objPanelType = ddlOfferType.SelectedItem.Text.ToString().Trim().ToUpper().Replace(" ", "");
                    hdnPanelName.Value = objPanelType;

                    if (Enum.IsDefined(typeof(PanelTypeEnum), objPanelType))
                    {
                        SubTypeElement objElement = new SubTypeElement();

                        var elementList = manager.GetSubTypeElement((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), objPanelType), Convert.ToString(ddlOfferSubType.SelectedItem.Text));
                        switch ((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), objPanelType))
                        {
                            case PanelTypeEnum.HOTEL:
                                pnlHotel.Visible = true;
                                pnlFood.Visible =
                                    pnlGaming.Visible =
                                        pnlPromotion.Visible =
                                            pnlEvents.Visible =
                                                pnlAmenities.Visible =
                                                    pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;



                                H_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                                if (H_GeneralOffer.Visible)
                                    BindGeneralOffer(ddlHotelGenOffer, listGeneralOffer(), "Value", "Text");
                                H_YieldRank.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.YieldRank).ElementVisibility;
                                H_ResnetCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.ResNetCode).ElementVisibility;
                                txtHtlRank.Text = string.Empty;
                                txtResnetCode.Text = string.Empty;
                                break;
                            case PanelTypeEnum.FOOD:
                                pnlFood.Visible = true;
                                pnlHotel.Visible =
                                    pnlGaming.Visible =
                                        pnlPromotion.Visible =
                                            pnlEvents.Visible =
                                                pnlAmenities.Visible =
                                                    pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;


                                F_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                                if (F_GeneralOffer.Visible)
                                    BindGeneralOffer(ddlFoodGenOffer, listGeneralOffer(), "Value", "Text");

                                break;
                            case PanelTypeEnum.GAMING:
                                pnlGaming.Visible = true;
                                pnlHotel.Visible =
                                    pnlFood.Visible =
                                        pnlEvents.Visible =
                                            pnlPromotion.Visible =
                                                pnlAmenities.Visible =
                                                    pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;


                                G_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                                if (G_GeneralOffer.Visible)
                                    BindGeneralOffer(ddlGameGenOffer, listGeneralOffer(), "Value", "Text");

                                F_GroupCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Multiplier).ElementVisibility;
                                F_Multiplier.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Multiplier).ElementVisibility;
                                txtGameGrpCode.Text = string.Empty;
                                txtGameMultiplier.Text = string.Empty;
                                break;
                            case PanelTypeEnum.PROMOTIONS:
                                pnlPromotion.Visible = true;
                                pnlHotel.Visible =
                                    pnlFood.Visible =
                                        pnlEvents.Visible =
                                            pnlGaming.Visible =
                                                pnlAmenities.Visible =
                                                    pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;


                                P_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                                if (P_GeneralOffer.Visible)
                                    BindGeneralOffer(ddlPromoGenOffer, listGeneralOffer(), "Value", "Text");

                                P_MysteryPrize.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MysteryPrize).ElementVisibility;
                                P_SweepStakes.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.SweepStakes).ElementVisibility;
                                P_Entries.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Entries).ElementVisibility;
                                txtPromoMysterypPrize.Text = string.Empty;
                                txtPromoSweepStakes.Text = string.Empty;
                                txtPromoEntry.Text = string.Empty;
                                break;
                            case PanelTypeEnum.EVENT:
                                pnlEvents.Visible = true;
                                pnlHotel.Visible =
                                    pnlFood.Visible =
                                        pnlPromotion.Visible =
                                            pnlGaming.Visible =
                                                pnlAmenities.Visible =
                                                    pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;


                                E_EventCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EventCode).ElementVisibility;
                                E_MaxGuests.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MaxGuests).ElementVisibility;
                                txtEventCode.Text = string.Empty;
                                txtEventGuest.Text = string.Empty;
                                break;

                            case PanelTypeEnum.AMENITIES:
                                pnlAmenities.Visible = true;
                                pnlHotel.Visible =
                                    pnlFood.Visible =
                                        pnlPromotion.Visible =
                                            pnlGaming.Visible =
                                                pnlEvents.Visible =
                                                    pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;


                                A_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                                if (A_GeneralOffer.Visible)
                                    BindGeneralOffer(ddlAmentyGenOffer, listGeneralOffer(), "Value", "Text");
                                break;

                            case PanelTypeEnum.MISC:
                                pnlMisc.Visible = true;
                                pnlPromotion.Visible =
                                  pnlHotel.Visible =
                                    pnlFood.Visible =
                                        pnlEvents.Visible =
                                            pnlGaming.Visible =
                                                pnlAmenities.Visible =
                                                    pnlSlotDoller.Visible = pnlTournament.Visible = false;


                                M_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                                if (M_GeneralOffer.Visible)
                                    BindGeneralOffer(ddlMiscGenOffer, listGeneralOffer(), "Value", "Text");

                                M_MysteryPrize.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MysteryPrize).ElementVisibility;
                                M_SweepStakes.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.SweepStakes).ElementVisibility;
                                M_Entries.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Entries).ElementVisibility;
                                txtMiscMysterypPrize.Text = string.Empty;
                                txtMiscSweepStakes.Text = string.Empty;
                                txtMiscEntry.Text = string.Empty;
                                break;

                            case PanelTypeEnum.SLOTDOLLAR:
                                pnlSlotDoller.Visible = true;
                                pnlHotel.Visible =
                                    pnlFood.Visible =
                                        pnlPromotion.Visible =
                                            pnlGaming.Visible =
                                                pnlAmenities.Visible = pnlEvents.Visible = pnlTournament.Visible = pnlMisc.Visible = false;


                                S_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                                if (ddlOfferType.SelectedItem.Text == "Slot Dollar")
                                {
                                    ddlSlotOfferRedemp.SelectedValue = "0";
                                }
                                if (S_GeneralOffer.Visible)
                                    BindGeneralOffer(ddlSlotGenOffer, listGeneralOffer(), "Value", "Text");

                                S_RequireOfferRedemption.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.RequireOfferRedemption).ElementVisibility;
                                S_EarnPoints.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EarnPoints).ElementVisibility;
                                S_EbonusCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EbonusCode).ElementVisibility;
                                S_DaysToExpire.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.DaysToExpire).ElementVisibility;
                                S_DaysToQualify.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.DaysToQualify).ElementVisibility;
                                S_PlayAmount.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.PlayAmount).ElementVisibility;
                                S_GetAmount.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GetAmount).ElementVisibility;
                                S_CreditType.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.CreditType).ElementVisibility;
                                S_PINRequired.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.PINRequired).ElementVisibility;
                                S_Increment.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Increment).ElementVisibility;
                                //txtSlotEarnPoint.Text = string.Empty;
                                txtSlotEbonus.Text = string.Empty;
                                txtSlotDayExpire.Text = string.Empty;
                                txtSlotDayQualifier.Text = string.Empty;
                                txtSlotPlayAmount.Text = string.Empty;
                                txtGetAmount.Text = txtOfferAmount.Text;
                                //txtSlotCredit.Text = string.Empty;
                                txtSlotIncrement.Text = string.Empty;
                                break;
                            case PanelTypeEnum.TOURNAMENT:
                                pnlTournament.Visible = true;
                                pnlHotel.Visible =
                                    pnlFood.Visible =
                                        pnlPromotion.Visible =
                                            pnlGaming.Visible =
                                                pnlAmenities.Visible = pnlEvents.Visible = pnlSlotDoller.Visible = pnlMisc.Visible = false;

                                T_EventCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EventCode).ElementVisibility;
                                T_MaxGuests.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MaxGuests).ElementVisibility;
                                txtTourEventCode.Text = string.Empty;
                                txtTourGuest.Text = string.Empty;
                                break;
                        }
                    }
                    else
                    {
                        masterPanel.Visible = false;
                    }
                }
                else
                {
                    masterPanel.Visible = false;

                }
                EnabaleDisableBCOContent(StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlOfferSubType_SelectedIndexChanged", "ManageMasterOffers", ex.Message);
            }
        }

        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                DataTable dt = (DataTable)dataBinder;
                if (dt != null && dt.Rows.Count > 0)
                {
                    drpObject.DataSource = dataBinder;
                    drpObject.DataTextField = text;
                    drpObject.DataValueField = value;
                    drpObject.DataBind();
                    var li = new ListItem { Text = customSelectText, Value = "-1" };
                    drpObject.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", "MasterOfferEdit", ex.Message);
            }
        }

        private void BindGeneralOffer(DropDownList drpObject, DataTable dataBinder, string value, string text)
        {
            try
            {
                DataTable dt = (DataTable)dataBinder;
                if (dt != null && dt.Rows.Count > 0)
                {
                    drpObject.DataSource = dataBinder;
                    drpObject.DataTextField = text;
                    drpObject.DataValueField = value;
                    drpObject.DataBind();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGeneralOffer", "MasterOfferEdit", ex.Message);
            }
        }

        private DataTable listGeneralOffer()
        {
            DataTable dt = new DataTable();
            try
            {
                dt.Columns.Add("Value");
                dt.Columns.Add("Text");
                DataRow dr = dt.NewRow();
                dr["Value"] = "0";
                dr["Text"] = "No";
                dt.Rows.Add(dr);

                dr = dt.NewRow();
                dr["Value"] = "1";
                dr["Text"] = "Yes";
                dt.Rows.Add(dr);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("listGeneralOffer", "ManageMasterOffers", ex.Message);
            }
            return dt;
        }

        private void BindOfferMoreDetails(DataTable objPanelType, string distIds)
        {
            try
            {
                ddlBcoProgram.SelectedValue = Convert.ToString(objPanelType.Rows[0]["ProgramID"]);
                txtFriendlyName.Text = Convert.ToString(objPanelType.Rows[0]["FriendlyName"]);
                txtFriendlydate.Text = Convert.ToString(objPanelType.Rows[0]["FriendlyStartDate"]);
                txtFriendlyDescription.Text = Convert.ToString(objPanelType.Rows[0]["FriendlyDescription"]);
                txtPostingDate.Text = objPanelType.Rows[0]["PostingDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(objPanelType.Rows[0]["PostingDate"]).ToString("MM/dd/yyyy");
                txtFinalDate.Text = objPanelType.Rows[0]["FinalDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(objPanelType.Rows[0]["FinalDate"]).ToString("MM/dd/yyyy");
                ddlBookingtype.SelectedValue = Convert.ToString(objPanelType.Rows[0]["BookingTypeID"]);
                txtBookingPhone.Text = Convert.ToString(objPanelType.Rows[0]["BookingPhoneNumber"]);
                txtBookingPhoneExt.Text = Convert.ToString(objPanelType.Rows[0]["BookingPhoneExt"]);
                txtBCOdisclaimer.Text = Convert.ToString(objPanelType.Rows[0]["FriendlyDisclaimer"]);
                chkPrintfromBCO.Checked = Convert.ToBoolean(objPanelType.Rows[0]["PrintBCO"]);
                chkOnlineOnly.Checked = Convert.ToBoolean(objPanelType.Rows[0]["OnlineOnly"]);
                chkbarCode.Checked = Convert.ToBoolean(objPanelType.Rows[0]["BarCode"]);

                var objPanelOfferType = ddlOfferType.SelectedItem.Text.ToString().Trim().ToUpper().Replace(" ", "");
                SubTypeElement objElement = new SubTypeElement();
                var elementList = manager.GetSubTypeElement((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), objPanelOfferType), Convert.ToString(ddlOfferSubType.SelectedItem.Text));

                if (Enum.IsDefined(typeof(PanelTypeEnum), objPanelOfferType))
                {
                    masterPanel.Visible = true;
                    switch ((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), objPanelOfferType))
                    {
                        case PanelTypeEnum.HOTEL:
                            pnlHotel.Visible = true;
                            pnlFood.Visible =
                                pnlGaming.Visible =
                                    pnlPromotion.Visible =
                                        pnlEvents.Visible =
                                            pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;


                            H_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                            if (H_GeneralOffer.Visible)
                                BindGeneralOffer(ddlHotelGenOffer, listGeneralOffer(), "Value", "Text");
                            H_YieldRank.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.YieldRank).ElementVisibility;
                            H_ResnetCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.ResNetCode).ElementVisibility;


                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtHotelBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] ==
                                                                 DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                if (H_GeneralOffer.Visible)
                                    ddlHotelGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? "0" : "1";
                                if (H_YieldRank.Visible)
                                    txtHtlRank.Text = objPanelType.Rows[0]["YieldRank"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["YieldRank"]);
                                if (H_ResnetCode.Visible)
                                    txtResnetCode.Text = objPanelType.Rows[0]["ResnetCode"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["ResnetCode"]);
                            }
                            break;
                        case PanelTypeEnum.FOOD:
                            pnlFood.Visible = true;
                            pnlHotel.Visible =
                                pnlGaming.Visible =
                                    pnlPromotion.Visible =
                                        pnlEvents.Visible =
                                            pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;

                            F_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                            if (F_GeneralOffer.Visible)
                                BindGeneralOffer(ddlFoodGenOffer, listGeneralOffer(), "Value", "Text");

                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtFoodBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                if (F_GeneralOffer.Visible)
                                    ddlFoodGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? "0" : "1";
                            }
                            break;
                        case PanelTypeEnum.GAMING:
                            pnlGaming.Visible = true;
                            pnlHotel.Visible =
                                pnlFood.Visible =
                                    pnlEvents.Visible =
                                        pnlPromotion.Visible =
                                            pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;

                            G_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                            if (G_GeneralOffer.Visible)
                                BindGeneralOffer(ddlGameGenOffer, listGeneralOffer(), "Value", "Text");
                            F_GroupCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Multiplier).ElementVisibility;
                            F_Multiplier.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Multiplier).ElementVisibility;

                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtGameBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                if (G_GeneralOffer.Visible)
                                    ddlGameGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? "0" : "1";
                                if (F_GroupCode.Visible)
                                    txtGameGrpCode.Text = objPanelType.Rows[0]["GroupCode"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["GroupCode"]);
                                if (F_Multiplier.Visible)
                                    txtGameMultiplier.Text = objPanelType.Rows[0]["Multiplier"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["Multiplier"]);
                            }
                            break;
                        case PanelTypeEnum.PROMOTIONS:
                            pnlPromotion.Visible = true;
                            pnlHotel.Visible =
                                pnlFood.Visible =
                                    pnlEvents.Visible =
                                        pnlGaming.Visible =
                                            pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;
                            P_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                            if (P_GeneralOffer.Visible)
                                BindGeneralOffer(ddlPromoGenOffer, listGeneralOffer(), "Value", "Text");

                            P_MysteryPrize.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MysteryPrize).ElementVisibility;
                            P_SweepStakes.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.SweepStakes).ElementVisibility;
                            P_Entries.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Entries).ElementVisibility;

                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtPromotionBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
                                      ? string.Empty
                                      : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                ddlPromoGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? "0" : "1";
                                if (P_MysteryPrize.Visible)
                                    txtPromoMysterypPrize.Text = objPanelType.Rows[0]["MysteryPrize"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["MysteryPrize"]);
                                if (P_SweepStakes.Visible)
                                    txtPromoSweepStakes.Text = objPanelType.Rows[0]["SweepTakes"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["SweepTakes"]);
                                if (P_Entries.Visible)
                                    txtPromoEntry.Text = objPanelType.Rows[0]["Entries"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["Entries"]);
                            }
                            break;
                        case PanelTypeEnum.EVENT:
                            pnlEvents.Visible = true;
                            pnlHotel.Visible =
                                pnlFood.Visible =
                                    pnlPromotion.Visible =
                                        pnlGaming.Visible =
                                            pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;
                            E_EventCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EventCode).ElementVisibility;
                            E_MaxGuests.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MaxGuests).ElementVisibility;

                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtEventBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                if (E_EventCode.Visible)
                                    txtEventCode.Text = objPanelType.Rows[0]["EventCode"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["EventCode"]);
                                if (E_MaxGuests.Visible)
                                    txtEventGuest.Text = objPanelType.Rows[0]["MaxGuests"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["MaxGuests"]);
                            }
                            break;
                        case PanelTypeEnum.AMENITIES:
                            pnlAmenities.Visible = true;
                            pnlHotel.Visible =
                                pnlFood.Visible =
                                    pnlPromotion.Visible =
                                        pnlGaming.Visible =
                                            pnlEvents.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = false;
                            A_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                            if (A_GeneralOffer.Visible)
                                BindGeneralOffer(ddlAmentyGenOffer, listGeneralOffer(), "Value", "Text");
                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtAmenitiesBilldept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                if (A_GeneralOffer.Visible)
                                    ddlAmentyGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? "0" : "1";
                            }
                            break;

                        case PanelTypeEnum.MISC:
                            pnlMisc.Visible = true;
                            pnlPromotion.Visible =
                            pnlHotel.Visible =
                                pnlFood.Visible =
                                    pnlEvents.Visible =
                                        pnlGaming.Visible =
                                            pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = false;
                            M_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                            if (M_GeneralOffer.Visible)
                                BindGeneralOffer(ddlMiscGenOffer, listGeneralOffer(), "Value", "Text");

                            M_MysteryPrize.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MysteryPrize).ElementVisibility;
                            M_SweepStakes.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.SweepStakes).ElementVisibility;
                            M_Entries.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Entries).ElementVisibility;

                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtMiscBilldept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
                                     ? string.Empty
                                     : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                ddlMiscGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? "0" : "1";
                                if (M_MysteryPrize.Visible)
                                    txtMiscMysterypPrize.Text = objPanelType.Rows[0]["MysteryPrize"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["MysteryPrize"]);
                                if (M_SweepStakes.Visible)
                                    txtMiscSweepStakes.Text = objPanelType.Rows[0]["SweepTakes"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["SweepTakes"]);
                                if (M_Entries.Visible)
                                    txtMiscEntry.Text = objPanelType.Rows[0]["Entries"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["Entries"]);
                            }
                            break;

                        case PanelTypeEnum.SLOTDOLLAR:
                            pnlSlotDoller.Visible = true;
                            pnlHotel.Visible =
                                pnlFood.Visible =
                                    pnlPromotion.Visible =
                                        pnlGaming.Visible =
                                            pnlAmenities.Visible = pnlEvents.Visible = pnlTournament.Visible = pnlMisc.Visible = false;

                            S_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
                            if (S_GeneralOffer.Visible)
                                BindGeneralOffer(ddlSlotGenOffer, listGeneralOffer(), "Value", "Text");

                            S_RequireOfferRedemption.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.RequireOfferRedemption).ElementVisibility;
                            S_EarnPoints.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EarnPoints).ElementVisibility;
                            S_EbonusCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EbonusCode).ElementVisibility;
                            S_DaysToExpire.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.DaysToExpire).ElementVisibility;
                            S_DaysToQualify.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.DaysToQualify).ElementVisibility;
                            S_PlayAmount.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.PlayAmount).ElementVisibility;
                            S_GetAmount.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GetAmount).ElementVisibility;
                            S_CreditType.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.CreditType).ElementVisibility;
                            S_PINRequired.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.PINRequired).ElementVisibility;
                            S_Increment.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Increment).ElementVisibility;

                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtSlotBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                if (S_GeneralOffer.Visible)
                                    ddlSlotGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? "0" : "1";
                                if (S_RequireOfferRedemption.Visible)
                                    ddlSlotOfferRedemp.SelectedValue = objPanelType.Rows[0]["ReqOfferRedemption"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToInt32(objPanelType.Rows[0]["ReqOfferRedemption"]).ToString();
                                //if (S_EarnPoints.Visible)
                                //    txtSlotEarnPoint.Text = objPanelType.Rows[0]["EarnPoints"] == DBNull.Value
                                //        ? string.Empty
                                //        : Convert.ToInt64(objPanelType.Rows[0]["EarnPoints"]) == 0 ? "N" : string.Empty;
                                if (S_EbonusCode.Visible)
                                    txtSlotEbonus.Text = objPanelType.Rows[0]["EBonusCode"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["EBonusCode"]);
                                if (S_DaysToExpire.Visible)
                                    txtSlotDayExpire.Text = objPanelType.Rows[0]["DaysToExpire"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["DaysToExpire"]);
                                if (S_DaysToQualify.Visible)
                                    txtSlotDayQualifier.Text = objPanelType.Rows[0]["DaysToQualify"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["DaysToQualify"]);
                                if (S_PlayAmount.Visible)
                                    txtSlotPlayAmount.Text = objPanelType.Rows[0]["PlayAmount"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(Convert.ToInt32(objPanelType.Rows[0]["PlayAmount"]));
                                if (S_GetAmount.Visible)
                                    txtGetAmount.Text = txtOfferAmount.Text;
                                //if (S_CreditType.Visible)
                                //    txtSlotCredit.Text = objPanelType.Rows[0]["CreditType"] == DBNull.Value
                                //        ? string.Empty
                                //        : String.Format("{0:0.00}", objPanelType.Rows[0]["CreditType"]);
                                if (S_PINRequired.Visible)
                                    ddlSlotPin.SelectedValue = objPanelType.Rows[0]["PIN"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["PIN"]).ToLower() == "false" ? "0" : "1";
                                if (S_Increment.Visible)
                                    txtSlotIncrement.Text = objPanelType.Rows[0]["Increment"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(Convert.ToInt32(objPanelType.Rows[0]["Increment"]));
                            }
                            break;
                        case PanelTypeEnum.TOURNAMENT:
                            pnlTournament.Visible = true;
                            pnlHotel.Visible =
                                pnlFood.Visible =
                                    pnlPromotion.Visible =
                                        pnlGaming.Visible =
                                            pnlAmenities.Visible = pnlEvents.Visible = pnlSlotDoller.Visible = pnlMisc.Visible = false;
                            T_EventCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EventCode).ElementVisibility;
                            T_MaxGuests.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MaxGuests).ElementVisibility;

                            if (objPanelType != null && objPanelType.Rows.Count > 0)
                            {
                                txtTournamentBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
                                if (T_EventCode.Visible)
                                    txtTourEventCode.Text = objPanelType.Rows[0]["EventCode"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["EventCode"]);
                                if (T_MaxGuests.Visible)
                                    txtTourGuest.Text = objPanelType.Rows[0]["MaxGuests"] == DBNull.Value
                                        ? string.Empty
                                        : Convert.ToString(objPanelType.Rows[0]["MaxGuests"]);
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindOfferMoreDetails", "ManageMasterOffers", ex.Message);
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnError.Value == "Success")
                {
                    ResetAll();
                    Response.Redirect("ManageCampaigns.aspx", false);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "Close();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "ManageMasterOffers", ex.Message);
            }
        }

        protected void ddlBookingtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlBookingtype.SelectedValue != "0")
            {
                txtBookingPhone.ReadOnly = false;
                txtBookingPhoneExt.ReadOnly = false;
                txtBookingPhone.RemoveCssClass("disableTextBox");
                txtBookingPhone.AddCssClass("form-control");
                txtBookingPhone.AddCssClass("numeric");
                txtBookingPhoneExt.RemoveCssClass("disableTextBox");
                txtBookingPhoneExt.AddCssClass("form-control");
                txtBookingPhoneExt.AddCssClass("numeric");
            }
            else
            {
                txtBookingPhone.ReadOnly = true;
                txtBookingPhoneExt.ReadOnly = true;
                txtBookingPhone.AddCssClass("form-control");
                txtBookingPhone.AddCssClass("disableTextBox");
                txtBookingPhoneExt.AddCssClass("form-control");
                txtBookingPhoneExt.AddCssClass("disableTextBox");
                txtBookingPhone.Text = string.Empty;
                txtBookingPhoneExt.Text = string.Empty;
            }
        }

        protected void btnPropertyChanged_Click(object sender, EventArgs e)
        {
            try
            {
                LoadDisclaimer();
                var chklist = chklstproperties.SelectedValue.ToString();
                var chklistArray = chklist.Split(COMMA_SPLIT);
                bool isPropertyGroup = false;

                foreach (string t in chklistArray)
                {
                    if ((Convert.ToString(t)).Contains(PG_))
                        isPropertyGroup = true;
                }

                if (chklstproperties.SelectedValue.Length > 3)
                {
                    _locationTypeList = terminalOfferManager.GetActiveTerminalGroupListData(chklstproperties.SelectedValue.Remove(0, 3), isPropertyGroup);
                }
                else
                {
                    _locationTypeList = terminalOfferManager.GetActiveTerminalGroupListData(chklstproperties.SelectedValue);
                }


                Session["PropertyTypeLists"] = _locationTypeList;
                DisplayOfferRevenueCenter(OfferID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPropertyChanged_Click", "ManageMasterOffers", ex.Message);
            }
        }

        protected void EnabaleDisableBCOContent(bool IsBCOEnabled)
        {
            pnlRowBCO.Visible = IsBCOEnabled;
            H_YieldRank.Visible = IsBCOEnabled;
            H_ResnetCode.Visible = IsBCOEnabled;
            A_GeneralOffer.Visible = IsBCOEnabled;
            H_GeneralOffer.Visible = IsBCOEnabled;
            F_GeneralOffer.Visible = IsBCOEnabled;
            G_GeneralOffer.Visible = IsBCOEnabled;
            P_GeneralOffer.Visible = IsBCOEnabled;
            M_GeneralOffer.Visible = IsBCOEnabled;
            P_MysteryPrize.Visible = IsBCOEnabled;
            M_MysteryPrize.Visible = IsBCOEnabled;
            P_SweepStakes.Visible = IsBCOEnabled;
            M_SweepStakes.Visible = IsBCOEnabled;
            M_Entries.Visible = IsBCOEnabled;
            P_Entries.Visible = IsBCOEnabled;
            E_EventCode.Visible = IsBCOEnabled;
            T_EventCode.Visible = IsBCOEnabled;
            E_MaxGuests.Visible = IsBCOEnabled;
            T_MaxGuests.Visible = IsBCOEnabled;
            if (ddlOfferType.SelectedItem.Text.ToString().Trim().ToUpper().Replace(" ", "") == OfferPanelElements.Multiplier.ToString())
                F_GroupCode.Visible = IsBCOEnabled;

            S_RequireOfferRedemption.Visible = IsBCOEnabled;
            S_EarnPoints.Visible = IsBCOEnabled;
            S_EbonusCode.Visible = IsBCOEnabled;
            S_CreditType.Visible = IsBCOEnabled;
            S_DaysToExpire.Visible = IsBCOEnabled;
            S_DaysToQualify.Visible = IsBCOEnabled;
            S_GeneralOffer.Visible = IsBCOEnabled;
            S_PlayAmount.Visible = IsBCOEnabled;
            S_GetAmount.Visible = IsBCOEnabled;
            S_PINRequired.Visible = IsBCOEnabled;
            S_Increment.Visible = IsBCOEnabled;

        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_CampaignStatus && ddlStatus.SelectedValue == "1")
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;
        }
        private void EnableDisable(bool Enable)
        {
            txtOfferName.Enabled = Enable;
            ddlStatus.Enabled = Enable;
            txtOfferCode.Enabled = Enable;
            chklstproperties.Enabled = Enable;
            ddlOfferType.Enabled = Enable;
            ddlOfferSubType.Enabled = Enable;
            txtOfferAmount.Enabled = Enable;
            txtStartDate.Enabled = Enable;
            txtStarttime.Enabled = Enable;
            txtEndDate.Enabled = Enable;
            txtEndTime.Enabled = Enable;
            chkLstWeekDays.Enabled = Enable;
            chkPrintable.Enabled = Enable;
            chkReserve.Enabled = Enable;
            chkPartialRedemptions.Enabled = Enable;
            txtOfferDescription.Enabled = Enable;
            txtAlternateOfferDescription.Enabled = Enable;
            ddlDisclaimer.Enabled = Enable;
            chkLstDistChannel.Enabled = Enable;
            chkKiosk.Enabled = Enable;
            masterPanel.Enabled = Enable;
            ddlBcoPackage.Enabled = Enable;
            ddlBcoProgram.Enabled = Enable;
            txtFriendlyName.Enabled = Enable;
            txtFriendlydate.Enabled = Enable;
            txtFriendlyDescription.Enabled = Enable;
            PostingDateDiv.Disabled = !Enable;
            FinalDateDiv.Disabled = !Enable;
            txtBCOdisclaimer.Enabled = Enable;
            ddlBookingtype.Enabled = Enable;
            txtBookingPhone.Enabled = Enable;
            txtBookingPhoneExt.Enabled = Enable;
            chkbarCode.Enabled = Enable;
            chkPrintfromBCO.Enabled = Enable;
            chkDispalyAtBco.Enabled = Enable;
            chkOnlineOnly.Enabled = Enable;
            btnSave.Enabled = Enable;

        }

        private void LoadOfferData(OfferDetails objOfferDetails)
        {
            var objOfferList = new List<OfferDetails>();
            objOfferDetails.IsActive = "1";
            objOfferList = manager.GetMasterOffersByCampaign(objOfferDetails);

            if (!_objGroupPermission.EDITCAMPAIGNSTATUS)
            {
                objOfferList.RemoveAll(X => X.OfferType.ToUpper() == "SLOT DOLLAR" && X.StartDate < DateTime.Now);
            }

            if (!_objGroupPermission.MANAGEPRIVATEOFFER)
            {
                //Removing all private segment if any offer from list of OfferDetails is private
                List<long> privateSegmentId = new List<long>();
                objOfferList.ForEach((OfferDetails off) =>
                {
                    if (off.IsPrivate.Value && !privateSegmentId.Contains(off.SegmentID))
                    {
                        privateSegmentId.Add(off.SegmentID);
                    }
                });

                objOfferList.RemoveAll(x => privateSegmentId.Any(y => y == x.SegmentID));
            }

            //wdgMasterOfrList.ClearDataSource();
            wdgMasterOfrList.DataSource = objOfferList;
            wdgMasterOfrList.DataBind();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ResetAll();
        }

        protected void btnAddInclude_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(true);
        }

        protected void btnNotIncludedSearch_Click(object sender, ImageClickEventArgs e)
        {
            DisplayOfferRevenueCenter(OfferID, "NotIncluded");
        }

        protected void btnIncludedSearch_Click(object sender, ImageClickEventArgs e)
        {
            DisplayOfferRevenueCenter(OfferID, "Included");
        }

        protected void btnAddAlInclude_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(true);
        }

        protected void btnRemoveInclude_Click(object sender, EventArgs e)
        {
            MoveIncludeItems(false);
        }

        protected void btnRemoveAllInclude_Click(object sender, EventArgs e)
        {
            MoveAllIncludeItems(false);
        }

        private void MoveIncludeItems(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = LstNonselectedsites.Items.Count - 1; i >= 0; i--)
                    {
                        if (LstNonselectedsites.Items[i].Selected)
                        {
                            lstselectedSites.Items.Add(LstNonselectedsites.Items[i]);
                            lstselectedSites.ClearSelection();
                            LstNonselectedsites.Items.Remove(LstNonselectedsites.Items[i]);
                        }
                    }
                }

                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstselectedSites.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstselectedSites.Items[i].Selected)
                        {
                            LstNonselectedsites.Items.Add(lstselectedSites.Items[i]);
                            LstNonselectedsites.ClearSelection();
                            lstselectedSites.Items.Remove(lstselectedSites.Items[i]);
                        }

                    }
                }
                string strTerminalID = "";
                foreach (ListItem li in lstselectedSites.Items)
                {
                    strTerminalID += li.Value;
                    strTerminalID += ",";
                }
                if (strTerminalID.Length != 0)
                {
                    btnSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveInterestItems", "ManagePlayerInterests", ex.Message);

            }
        }

        private void MoveAllIncludeItems(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = LstNonselectedsites.Items.Count - 1; i >= 0; i--)
                    {
                        lstselectedSites.Items.Add(LstNonselectedsites.Items[i]);
                        lstselectedSites.ClearSelection();
                        LstNonselectedsites.Items.Remove(LstNonselectedsites.Items[i]);

                    }

                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstselectedSites.Items.Count - 1; i >= 0; i--)
                    {
                        LstNonselectedsites.Items.Add(lstselectedSites.Items[i]);
                        LstNonselectedsites.ClearSelection();
                        lstselectedSites.Items.Remove(lstselectedSites.Items[i]);

                    }
                }
                string strTerminalID = "";
                foreach (ListItem li in lstselectedSites.Items)
                {
                    strTerminalID += li.Value;
                    strTerminalID += ",";
                }
                if (strTerminalID.Length != 0)
                {
                    btnSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveAllInterestItems", "ManagePlayerInterests", ex.Message);

            }
        }

        private void DisplayOfferRevenueCenter(long BaseOfferID, string SearchFilter = "")
        {
            long PropId = 0;
            if (chklstproperties.SelectedValue != "0")
            {
                PropId = Convert.ToInt64(chklstproperties.SelectedValue.Remove(0, 3));
                _locationList = terminalOfferManager.GetTerminalOfferGroupsByID(BaseOfferID, PropId);

                _addedLocationList = new List<TerminalGroup>();
                _removedLocationList = new List<TerminalGroup>();
                Session["PropertyList"] = _locationList;
                Session["AddedPropertyList"] = _addedLocationList;
                Session["RemovedPropertyList"] = _removedLocationList;
                DisplayLocation(SearchFilter);
            }

        }
        private void DisplayLocation(string SearchFilter = "")
        {
            _locationTypeList = (List<TerminalGroup>)Session["PropertyTypeLists"];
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
            //list1.AddRange(_locationTypeList.FindAll(x=>x.PropertyID.ToString()==ddlProperty.SelectedValue));
            list1.AddRange(_locationTypeList);
            foreach (TerminalGroup one in list2)
            {
                list1.Remove(list1.Find(x => x.TerminalGroupID == one.TerminalGroupID));
            }

            if (SearchFilter == "NotIncluded")
            {
                list1 = list1.FindAll(x => x.GroupName.ToLower().Contains(txtNotIncludedSearch.Text.ToLower()));
            }
            if (SearchFilter == "Included")
            {
                list2 = list2.FindAll(x => x.GroupName.ToLower().Contains(txtIncludeRoleSearch.Text.ToLower()));
            }

            LstNonselectedsites.DataSource = list1;
            LstNonselectedsites.DataBind();
            lstselectedSites.DataSource = list2;
            lstselectedSites.DataBind();
        }

        private void GetNotIncludedSearch()
        {

        }


        private void SaveRevenueCenterMapping(long OfferMasterID)
        {
            long ID = 0;
            string userName = string.Empty;
            SessionInfo objgetSessionInfo = new SessionInfo();
            objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
            userName = objgetSessionInfo.LoginName;

            OfferTerminalGroupXRef offerTerminalGroupXRef = new OfferTerminalGroupXRef();
            offerTerminalGroupXRef.terminalGroup = new TerminalGroup();
            offerTerminalGroupXRef.OfferMasterId = OfferMasterID;

            string strTerminalID = "";
            foreach (ListItem li in lstselectedSites.Items)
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
                    lblMessage.Text = "At least one terminal group needs to be mapped to an Offer.";
                    lblMessage.Visible = true;
                }
                else
                {
                    lblMessage.Text = "The changes have been successfully saved";
                }
            }
            else
            {
                lblMessage.Text = "An error has occurred and the changes could not be saved.";
                //wdwMessagePopUp.WindowState = DialogWindowState.Normal;
            }
        }

        protected void ucOverride1_OnCancel(object sender, EventArgs e)
        {
            ucOverride1.OverrideTypeID = (long)OverRideType.ModifyOffers;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divAuthentication');", true);

        }

        protected void ucOverride1_OnOK(object sender, OverrideEventArgs e)
        {
            long result = 0;
            try
            {
                if ((string)Session["Invalidpassword"] != "InvalidPass" && e.passEntered.HasValue)
                {
                    OfferDetails objOffer = new OfferDetails();
                    if (!string.IsNullOrWhiteSpace(hdnCampaignID.Value))
                        objOffer.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
                    if (!string.IsNullOrWhiteSpace(hdnSegmentID.Value))
                        objOffer.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
                    if (!string.IsNullOrWhiteSpace(txtOfferName.Text))
                        objOffer.OfferName = txtOfferName.Text.Trim();
                    if (ddlOfferType.SelectedValue != "0")
                        objOffer.OfferTypeID = Convert.ToInt64(ddlOfferType.SelectedValue);
                    if (ddlOfferSubType.SelectedValue != "0")
                        objOffer.OfferSubTypeID = Convert.ToInt64(ddlOfferSubType.SelectedValue);
                    if (!string.IsNullOrWhiteSpace(txtOfferAmount.Text))
                        objOffer.Amount = Convert.ToDecimal(txtOfferAmount.Text);
                    if (!string.IsNullOrWhiteSpace(txtOfferDescription.Text))
                        objOffer.OfferDescription = txtOfferDescription.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(txtAlternateOfferDescription.Text))
                        objOffer.AlternateDescription = txtAlternateOfferDescription.Text.Trim();
                    if (ddlDisclaimer.SelectedValue != "0")
                        objOffer.DisclaimerID = Convert.ToInt64(ddlDisclaimer.SelectedValue);
                    if (!string.IsNullOrWhiteSpace(txtVisibleBeforeDays.Text))
                        objOffer.VisibleBeforeDays = Convert.ToInt64(txtVisibleBeforeDays.Text);
                    string dte = txtStartDate.Text;
                    string tme = txtStarttime.Text;
                    if ((dte != "") && (tme != ""))
                    {
                        DateTime availablestartTime = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                        objOffer.AvailableStartDateTime = availablestartTime;
                    }
                    string dteEnd = txtEndDate.Text;
                    string timeEnd = txtEndTime.Text;
                    if ((dteEnd != "") && (timeEnd != ""))
                    {
                        DateTime endDateTime = DateTime.Parse(dteEnd + ' ' + timeEnd, CultureInfo.InvariantCulture, DateTimeStyles.None);
                        objOffer.AvailableEndDateTime = endDateTime;
                    }
                    objOffer.IsPrivate = chkPrivate.Checked ? true : default(bool?);
                    this.UpdateWeekDaySelection(objOffer);
                    objOffer.Printable = chkPrintable.Checked ? true : default(bool?);
                    objOffer.AllowPartialRedemption = chkPartialRedemptions.Checked ? true : default(bool?);
                    objOffer.Reservable = chkReserve.Checked ? true : default(bool?);
                    objOffer.Status = ddlStatus.SelectedValue;
                    var chklist = chklstproperties.SelectedValue.ToString();

                    var chklistArray = chklist.Split(',');
                    foreach (string t in chklistArray)
                    {
                        if ((Convert.ToString(t)).Contains("PG_"))
                            objOffer.PropertyGroupIDs += string.Concat(Convert.ToString((t)).Replace("PG_", ""), ",");
                        if ((Convert.ToString(t)).Contains("PP_"))
                            objOffer.ProperityList += string.Concat(Convert.ToString((t)).Replace("PP_", ""), ",");
                    }

                    string allAssignedProperties = ViewState["NotAssignedProperties"].ToString();
                    //if (!string.IsNullOrEmpty(chklist))
                    //{
                    //    if (!string.IsNullOrEmpty(allAssignedProperties))
                    //        allAssignedProperties = allAssignedProperties + ", " + chklist;
                    //    else
                    //        allAssignedProperties = chklist;
                    //}
                    //objOffer.ProperityList = allAssignedProperties == string.Empty ? null : allAssignedProperties;

                    var chkDistributionlist = string.Join(", ", chkLstDistChannel.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
                    this.UseKioskDistributionChannel(ref chkDistributionlist);
                    objOffer.DistributionList = string.IsNullOrWhiteSpace(chkDistributionlist) ? null : chkDistributionlist;
                    objOffer.PackageID = ddlBcoPackage.SelectedValue == "-1" ? (long?)null : Convert.ToInt64(ddlBcoPackage.SelectedValue);
                    objOfferMasterEx = SetOfferExValues();
                    objOffer.OfferMasterExDetails = objOfferMasterEx;
                    objOfferDetail.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
                    DataSet ds = manager.GetMasterOffersByCampaignDataSet(objOfferDetail);

                    OfferDetails offerDetails = new OfferDetails { CampaignID = Convert.ToInt64(hdnCampaignID.Value) };
                    var objOfferList = manager.GetMasterOffersByCampaign(offerDetails);

                    string hasAccess = "";
                    if (ds != null)
                    {
                        if (ds.Tables.Count > 0)
                        {
                            DataTable dt = ds.Tables[0];

                            foreach (DataRow dr in dt.Rows)
                            {
                                foreach (GridRecord grow in wdgMasterOfrList.Rows)
                                {
                                    string functionId = Convert.ToString(grow.Items[0].Value);
                                    bool isSelected = Convert.ToBoolean(grow.Items[1].Value);

                                    if (dr["ID"].ToString() == functionId)
                                    {
                                        dr["IsExpired"] = isSelected;
                                        break;
                                    }
                                }
                                if ((bool)dr["IsExpired"])
                                {
                                    hasAccess += dr["ID"] + ",";
                                    objOffer.UpdatedBy = objSessionInfo.LoginName;
                                    objOffer.OfferID = Convert.ToInt64(dr["ID"]);
                                    objOfferMasterEx.OfferMasterID = Convert.ToInt64(dr["ID"]);
                                    objOffer.OfferMasterExDetails = objOfferMasterEx;

                                    if (!string.IsNullOrEmpty(dte) && string.IsNullOrEmpty(tme))
                                    {
                                        if (objOfferList.Exists(X => X.OfferID == objOffer.OfferID))
                                        {
                                            DateTime? asdt = objOfferList.First(X => X.OfferID == objOffer.OfferID).StartDate;
                                            objOffer.AvailableStartDateTime = DateTime.Parse(dte + ' ' + Convert.ToDateTime(asdt).TimeOfDay, CultureInfo.InvariantCulture, DateTimeStyles.None);
                                        }
                                    }

                                    if (!string.IsNullOrEmpty(dteEnd) && string.IsNullOrEmpty(timeEnd))
                                    {
                                        if (objOfferList.Exists(X => X.OfferID == objOffer.OfferID))
                                        {
                                            DateTime? asdt = objOfferList.First(X => X.OfferID == objOffer.OfferID).EndDate;
                                            objOffer.AvailableEndDateTime = DateTime.Parse(dteEnd + ' ' + Convert.ToDateTime(asdt).TimeOfDay, CultureInfo.InvariantCulture, DateTimeStyles.None);
                                        }
                                    }

                                    result = manager.UpdateMasterOfferDetailsCampaign(objOffer);
                                    if (result > 0)
                                    {
                                        string strTerminalID = "";
                                        foreach (ListItem li in lstselectedSites.Items)
                                        {
                                            strTerminalID += li.Value;
                                            strTerminalID += ",";
                                        }
                                        if (strTerminalID.Length != 0)
                                        {
                                            SaveRevenueCenterMapping(Convert.ToInt64(dr["ID"]));
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (hasAccess != "")
                        hasAccess = hasAccess.Substring(0, hasAccess.Length - 1);
                    if (result > 0)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Status Change", "HideModelPopUp('divAuthentication');", true);
                        objOfferDetail.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
                        ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully updated.');", true);
                        hdnError.Value = "Success";
                        LstNonselectedsites.Items.Clear();
                        lstselectedSites.Items.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ucOverride1_OnOK", GetType().Name, ex.Message);
            }

        }

        /// <summary>
        /// Uses the kiosk distribution channel.
        /// </summary>
        /// <param name="chkDistributionlist">The CHK distributionlist.</param>
        private void UseKioskDistributionChannel(ref string chkDistributionlist)
        {
            if (chkKiosk.Checked)
            {
                long kioskDistributionId;
                if (long.TryParse(ViewState[KIOSK_DISTRIBUTION_CHANNEL]?.ToString(), out kioskDistributionId))
                {
                    chkDistributionlist = !string.IsNullOrWhiteSpace(chkDistributionlist) ?
                        chkDistributionlist + GlobalConstants.COMMA + kioskDistributionId.ToString()
                        : kioskDistributionId.ToString();
                }
            }
        }

        /// <summary>
        /// Updates the week day selection.
        /// </summary>
        /// <param name="objOffer">The object offer.</param>
        private void UpdateWeekDaySelection(OfferDetails objOffer)
        {
            var chkWeekDaylist = chkLstWeekDays.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(li => li.Selected).Select(x => x.Value).ToList<string>();
            if (!chkWeekDaylist.IsNullOrEmpty())
            {
                objOffer.SundayEnabled = chkWeekDaylist.Contains("Sunday");
                objOffer.MondayEnabled = chkWeekDaylist.Contains("Monday");
                objOffer.TuesdayEnabled = chkWeekDaylist.Contains("Tuesday");
                objOffer.WednesdayEnabled = chkWeekDaylist.Contains("Wednesday");
                objOffer.ThursdayEnabled = chkWeekDaylist.Contains("Thursday");
                objOffer.FridayEnabled = chkWeekDaylist.Contains("Friday");
                objOffer.SaturdayEnabled = chkWeekDaylist.Contains("Saturday");
            }
        }

        protected void wdgMasterOfrList_DataFiltering(object sender, FilteringEventArgs e)
        {
            if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
            {
                CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
                if (CampaignID > 0)
                {
                    objOfferDetail.CampaignID = CampaignID;
                    LoadOfferData(objOfferDetail);
                }
            }

        }
    }
}
