using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Utitlity.ProgressBar;
using ATI.Loyalty.WebApp.Business.CacheHelper;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Net;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageHostProgram : BasePage
    {
        #region Private, Read Only Members
        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        int _pageID = 0;
        readonly HostLocationDAL _hostLocDAL = new HostLocationDAL();
        readonly HostTypeDAL _hostTypeDAL = new HostTypeDAL();
        readonly PlayerTypeDAL _playerTypeDAL = new PlayerTypeDAL();
        readonly HostFlagDAL _hostFlagDAL = new HostFlagDAL();
        readonly PlayerHostDetailDAL _playerHostDAL = new PlayerHostDetailDAL();
        readonly HostPlayerDetailDAL _hostPlayerDAL = new HostPlayerDetailDAL();
        readonly UploadAssignmentDAL _uploadAssignmentDAL = new UploadAssignmentDAL();
        IExclusionManager _exclusionManager;
        private IProgressBar _progressBar = new ProgressBar();
        #endregion Private, Read Only Members

        #region Constant members
        public const string MANAGE_PLAYERS = "Manage Players";
        public const string MANAGE_HOST_LOCATIONS = "Manage Host Locations";
        public const string MANAGE_HOST_TYPE_DEF = "Manage Host Type Definitions";
        public const string MANAGE_PLAYER_TYPE_DEF = "Manage Player Type Definitions";
        public const string MANAGE_FLAG_INVENTORY = "Manage Flag Inventory";
        public const string GENERATE_HOST_PLAYER_LIST = "Generate Host Player List";
        public const string UPLOAD_PLAYER_HOST_ASSIGNMENT_LIST = "Upload Player Host Assignment List";
        public const string UPLOAD_PLAYER_PRIMARY_HOST_LIST = "Upload Player Primary Host List";
        public const string INVALID_FILE_FORMAT = "Please upload a valid .csv or .txt file.";

        public const string MAXIMUM_PLAYERS_COUNT_REACHED_MESSAGE = "Maximum players count for host reached.";
        public const string HOSTS_PER_PROPERTY_COUNT_REACHED_MESSAGE = "No. of hosts per property count for host type reached.";
        public const string HOSTS_UNIVERSE_COUNT_REACHED_MESSAGE = "No. of hosts in the universe count for host type reached.";
        public const string HOST_ADDED_MESSAGE = "Host Added successfully.";
        public const long ERRORCODE_HOST_MAXIMUMPLAYERS_LIMIT_REACHED = -1;
        public const long ERRORCODE_HOSTTYPE_PER_PROPERTY_LIMIT_REACHED = -2;
        public const long ERRORCODE_HOSTTYPE_IN_UNIVERSE_LIMIT_REACHED = -3;

        public const string INVALID_UPLOADED_FILE = "Uploaded file is invalid.";
        public const string NUMBER_OF_COLUMNS_ARE_INVALID = "Number of columns are invalid.";
        public const string UNIVERSALPLAYERID_NOT_IN_CORRECT_FORMAT = "One or more UniversalPlayerId are not in correct format.";
        public const string CORPPROP_NOT_IN_CORRECT_FORMAT = "One or more CorpProp are not in correct format.";
        public const string PRIMARYSTATUS_NOT_IN_CORRECT_FORMAT = "One or more PrimaryStatus are not in correct format.";
        public const string RECORDS_WITH_SAME_DATA = "There are few records with same data.";
        public const string VERIFY_THE_UPLOADED_FILE = "Please Verify the uploaded file.";
        public const string UPLOAD_PRIMARY_HOST = "Upload Primary Host";
        public const string ONLY_UPLOAD_XLS_OR_XLSX_FILE = "Only upload .xls or .xlsx file";
        public const string PLEASE_SELECT_FILE = "Please select a .xls or .xlsx file";
        public const string ERROR_PROCESSED_MESSAGE = "{0} records processed.";
        public const string SUCCESS_PROCESSED_MESSAGE = "All records are processed successfully.";
        public const string ERROR_FILE_UPLOAD = "File not uploaded. Please try again.";
        public const string PRIMARYSTATUS_VALIDATION_TYPE = "PrimaryStatus should be A or R.";
        public const string UNIVERSALPLAYERID_MISSING = "First field should be UniversalPlayerId.";
        public const string HOSTID_MISSING = "Second field should be HostId.";
        public const string CORPPROP_MISSING = "Third field should be CorpProp.";
        public const string PRIMARYSTATUS_MISSING = "Fourth field should be PrimaryStatus.";
        public const string DEFAULT_PROPERTY = "DefaultProp";
        private const string SELECTROW = "SelectRow";

        #endregion Constant members

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
           
                WCFProgressBar.OnCompleted += WCFProgressBar_OnCompleted;

                if (this.ValidatePageOnInitialization("MANAGEHOSTPROGRAM", "MANAGE HOST PROGRAM", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
                {


                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        LoadDefaultPage();
                    }
                    else
                    {
                        if (ddlAction.SelectedValue == "1" && hidPlayerID.Value != "")
                        {
                            BindPlayerHostList(Convert.ToInt64(hidPlayerID.Value));
                        }
                        else if (ddlAction.SelectedValue == "6" && hidHostID.Value != "")
                        {
                            BindHostList(Convert.ToInt64(hidHostID.Value));
                        }
                        else if (ddlAction.SelectedValue == "7" && hidPrevAssignedHostUploadID.Value != "")
                        {
                            ddlPreviousAssignments.SelectedValue = hidPrevAssignedHostUploadID.Value;
                        }
                    }
                    _pageID = Convert.ToInt32(ddlAction.SelectedValue);
                    // Clear Message Lables

                    ClearMessageLabel();
                    wdgPlayer.InitializeRow += wdgPlayer_InitializeRow;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageHostProgram", ex.Message);
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion Page Load

        #region Page Level Event

        protected void ddlAction_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisableAllPageBlocks();
            ResetControl();
            ToggleControl(false);
            CheckPermission();
            switch (_pageID)
            {
                case 1:
                    pnlPlayer.Visible = true;

                    break;
                case 2:
                    pnlLocation.Visible = true;

                    break;
                case 3:
                    pnlHostType.Visible = true;

                    break;
                case 4:
                    pnlPlayerType.Visible = true;

                    break;
                case 5:
                    pnlFlag.Visible = true;

                    break;
                case 6:
                    pnlHostList.Visible = true;

                    break;
                case 7:
                    pnlUploadAssignmnet.Visible = true;
                    if (!_objGroupPermission.UPLOADASSIGNMENTLIST)
                    {
                        rdbProcessNew.Visible = false;
                        fileUpload.Visible = false;
                        rdbProcessOld.Checked = true;
                        ddlPreviousAssignments.Visible = true;
                        ddlPreviousAssignments.Style.Remove("display");
                        imgUploadStart.Text = "Reprocess";
                    }
                    if (!_objGroupPermission.REPROCESSASSIGNMENTLIST)
                    {
                        rdbProcessOld.Visible = false;
                        ddlPreviousAssignments.Visible = false;
                    }
                    if (!_objGroupPermission.REPROCESSASSIGNMENTLIST && !_objGroupPermission.UPLOADASSIGNMENTLIST)
                    {
                        rdbProcessNew.Visible = false;
                        fileUpload.Visible = false;
                        rdbProcessOld.Visible = false;
                        ddlPreviousAssignments.Visible = false;
                        imgUploadStart.Visible = false;
                        imgUploadReset.Visible = false;
                    }
                    GetUploadAssignmentAll();
                    rdbProcessOld.Checked = false;
                    rdbProcessNew.Checked = true;
                    ScriptManager.RegisterStartupScript(Page, GetType(), "",
                        "ShowHideUploadFeature('" + (rdbProcessNew.Checked ? "rdbProcessNew" : "none") + "');", true);
                    break;
                case 8:
                    pnlUploadPrimaryHost.Visible = true;
                    break;
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            foreach (GridViewRow row in grdLocation.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                    row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                    row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdLocation,
                        "SelectRow$" + ((HiddenField)row.FindControl("hdnLocationID")).Value, true);
                }
            }
            foreach (GridViewRow row in grdHostType.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                    row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                    row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdHostType,
                        "SelectRow$" + ((HiddenField)row.FindControl("hdnHostTypeID")).Value, true);
                }
            }
            foreach (GridViewRow row in grdPlayerType.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                    row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                    row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdPlayerType,
                        "SelectRow$" + ((HiddenField)row.FindControl("hdnPlayerTypeID")).Value, true);
                }
            }
            foreach (GridViewRow row in grdFlag.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                    row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                    row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdFlag,
                        "SelectRow$" + ((HiddenField)row.FindControl("hdnFlagID")).Value, true);

                }
            }
            foreach (GridViewRow row in grdHostList.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                    row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                    row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdHostList,
                        "Select$" + ((HiddenField)row.FindControl("hdnHostID")).Value, true);
                }
            }
            base.Render(writer);
        }

        #endregion Page Level Event

        #region Private Methods

        /// <summary>
        /// Manipulate and Load default page as per the assigned Permission
        /// </summary>
        private void LoadDefaultPage()
        {
            imgUploadStart.Text = "Upload";
            if (_objGroupPermission.VIEWPLAYERHOST != false)
            {
                ddlAction.Items.Add(new ListItem(Convert.ToString(MANAGE_PLAYERS), "1"));
            }
            if (_objGroupPermission.VIEWHOSTLOCATION != false)
            {
                ddlAction.Items.Add(new ListItem(Convert.ToString(MANAGE_HOST_LOCATIONS), "2"));
            }
            if (_objGroupPermission.VIEWHOSTTYPE != false)
            {
                ddlAction.Items.Add(new ListItem(Convert.ToString(MANAGE_HOST_TYPE_DEF), "3"));
            }
            if (_objGroupPermission.VIEWPLAYERTYPE != false)
            {
                ddlAction.Items.Add(new ListItem(Convert.ToString(MANAGE_PLAYER_TYPE_DEF), "4"));
            }
            if (_objGroupPermission.VIEWHOSTFLAG != false)
            {
                ddlAction.Items.Add(new ListItem(Convert.ToString(MANAGE_FLAG_INVENTORY), "5"));
            }
            if (_objGroupPermission.VIEWHOSTPLAYERDETAIL != false)
            {
                ddlAction.Items.Add(new ListItem(Convert.ToString(GENERATE_HOST_PLAYER_LIST), "6"));
            }
            if (_objGroupPermission.UPLOADASSIGNMENTLIST != false || _objGroupPermission.REPROCESSASSIGNMENTLIST != false)
            {
                ddlAction.Items.Add(new ListItem(Convert.ToString(UPLOAD_PLAYER_HOST_ASSIGNMENT_LIST), "7"));
            }
            if (_objGroupPermission.ASSIGNPRIMARYHOSTBULK != false)
            {
                ddlAction.Items.Add(new ListItem(Convert.ToString(UPLOAD_PLAYER_PRIMARY_HOST_LIST), "8"));
            }
            if (ddlAction.Items.Count == 0)
            {
                Response.Redirect("~/Login.aspx", true);
            }
            SortActionValue();
            _pageID = (Convert.ToInt32(ddlAction.Items[0].Value));
            ddlAction_SelectedIndexChanged(this, EventArgs.Empty);
        }

        private void SortActionValue()
        {
            List<ListItem> list = new List<ListItem>();
            foreach (ListItem listItems in ddlAction.Items)
                list.Add(listItems);
            List<ListItem> sorted = list.OrderBy(b => b.Text).ToList();
            ddlAction.Items.Clear();
            foreach (ListItem listItems in sorted)
                ddlAction.Items.Add(listItems);
        }

        /// <summary>
        /// Checks Page Level Permissions
        /// </summary>
        private void CheckPermission()
        {
            switch (_pageID)
            {
                case 1:
                    #region Manage Player Permission
                    if (_objGroupPermission.ADDPLAYERHOST == false)
                    {
                        ddlPlayerType.Enabled = false;
                        pnlNotAssign.Enabled = false;
                        btnLocationSave.Enabled = false;
                        btnFlagCancel.Enabled = false;
                    }
                    if (_objGroupPermission.ADDPLAYERHOSTDETAIL == false)
                    {
                        lnkAdd.Visible = false;
                    }
                    if (_objGroupPermission.DELETEPLAYERHOSTDETAIL == false)
                    {

                    }
                    if (_objGroupPermission.VIEWPLAYERHOSTDETAILHISTORY == false)
                    {
                        lnkHistory.Enabled = false;
                    }

                    #endregion Manage Player Permission
                    break;
                case 2:
                    #region Host Location Permission
                    if (_objGroupPermission.ADDHOSTLOCATION == false)
                    {
                        lnkAddLocation.Enabled = false;
                    }
                    if (hidLocationID.Value != "-1" && hidLocationID.Value != string.Empty)
                    {
                        if (_objGroupPermission.UPDATEHOSTLOCATION == true)
                        {
                            txtLocation.Enabled = true;
                            ddlProperty.Enabled = true;
                            btnLocationSave.Enabled = true;
                            btnLocationCancel.Enabled = true;
                        }
                        else
                        {
                            txtLocation.Enabled = false;
                            ddlProperty.Enabled = false;
                            btnLocationSave.Enabled = false;
                            btnLocationCancel.Enabled = false;
                        }
                    }
                    if (_objGroupPermission.DELETEHOSTLOCATION == false)
                    {
                        btnLocationDelete.Enabled = false;
                    }

                    #endregion Host Location Permission
                    break;
                case 3:
                    #region Host Type Permissions

                    if (_objGroupPermission.ADDHOSTTYPE == false)
                    {
                        lnkAddHostType.Enabled = false;
                    }
                    if (hidHostTypeID.Value != "-1" && hidHostTypeID.Value != string.Empty)
                    {
                        if (_objGroupPermission.UPDATEHOSTTYPE == true)
                        {
                            txtHostType.Enabled = true;
                            txtMaxPlayer.Enabled = true;
                            txtNoOfHostsPerProperty.Enabled = true;
                            txtNoOfHostsInTheUniverse.Enabled = true;
                            btnHostTypeSave.Enabled = true;
                            btnHostTypeCancel.Enabled = true;
                        }
                        else
                        {
                            txtHostType.Enabled = false;
                            txtMaxPlayer.Enabled = false;
                            txtNoOfHostsPerProperty.Enabled = false;
                            txtNoOfHostsInTheUniverse.Enabled = false;
                            btnHostTypeSave.Enabled = false;
                            btnHostTypeCancel.Enabled = false;
                        }
                    }
                    if (_objGroupPermission.DELETEHOSTTYPE == false)
                    {
                        btnHostTypeDelete.Enabled = false;
                    }

                    #endregion Host Type Permissions
                    break;
                case 4:
                    #region Player Type Permissions

                    if (_objGroupPermission.ADDPLAYERTYPE == false)
                    {
                        lnkAddPlayerType.Enabled = false;
                    }
                    if (hidPlayerTypeID.Value != "-1" && hidPlayerTypeID.Value != string.Empty)
                    {
                        if (_objGroupPermission.UPDATEPLAYERTYPE == true)
                        {
                            txtPlayerType.Enabled = true;
                            btnPlayerTypeSave.Enabled = true;
                            btnPlayerTypeCancel.Enabled = true;
                        }
                        else
                        {
                            txtPlayerType.Enabled = false;
                            btnPlayerTypeSave.Enabled = false;
                            btnPlayerTypeCancel.Enabled = false;
                        }
                    }
                    if (_objGroupPermission.DELETEPLAYERTYPE == false)
                    {
                        btnPlayerTypeDelete.Enabled = false;
                    }

                    #endregion Player Type Permissions
                    break;
                case 5:
                    #region Flag Inventory Permissions

                    if (_objGroupPermission.ADDHOSTFLAG == false)
                    {
                        lnkAddFlag.Enabled = false;
                    }
                    if (hidFlagID.Value != "-1" && hidFlagID.Value != string.Empty)
                    {
                        if (_objGroupPermission.UPDATEHOSTFLAG == true)
                        {
                            txtFlag.Enabled = true;
                            ddlSurname.Enabled = true;
                            btnFlagSave.Enabled = true;
                            btnFlagCancel.Enabled = true;
                        }
                        else
                        {
                            txtFlag.Enabled = false;
                            ddlSurname.Enabled = false;
                            btnFlagSave.Enabled = false;
                            btnFlagCancel.Enabled = false;
                        }
                    }
                    if (_objGroupPermission.DELETEHOSTFLAG == false)
                    {
                        btnFlagDelete.Enabled = false;
                    }

                    #endregion Flag Inventory Permissions
                    break;
                case 6:
                    #region HostPlayerList Permissions

                    if (_objGroupPermission.EXPORTHOSTPLAYERDETAIL == false)
                    {
                        btnExportXLS.Enabled = false;
                        btnExportCSV.Enabled = false;
                        btnExportPDF.Enabled = false;
                    }

                    #endregion HostPlayerList Permissions
                    break;
                case 7:
                    break;
            }
        }

        private void DisableAllPageBlocks()
        {
            pnlPlayer.Visible = false;
            pnlLocation.Visible = false;
            pnlHostType.Visible = false;
            pnlPlayerType.Visible = false;
            pnlFlag.Visible = false;
            pnlHostList.Visible = false;
            pnlUploadAssignmnet.Visible = false;
            pnlUploadPrimaryHost.Visible = false;
            grdUploadAssignmnetHistory.Visible = false;
            grdUploadPrimaryHostHistory.Visible = false;
        }

        /// <summary>
        /// Reset the Controls on the Page
        /// </summary>
        /// <param name="page"></param>
        public void ResetControl()
        {
            switch (_pageID)
            {
                case 1:
                    txtPlayerId.Text = string.Empty;
                    lblPlayerName.Text = string.Empty;
                    lblPlayerUnvID.Text = string.Empty;
                    lblTier.Text = string.Empty;
                    txtProperty.Text = string.Empty;
                    ddlPlayerType.SelectedIndex = -1;
                    hidPlayerID.Value = "-1";
                    hidPlayerHostID.Value = "-1";
                    BindPlayerType();
                    BindPlayerHostList(-1);
                    BindPlayerHostListHostory(-1);
                    BindUnassignedHost();
                    lnkAdd.Visible = false;
                    break;
                case 2:
                    txtLocation.Text = string.Empty;
                    BindProperty();
                    GetLocationAll();
                    ddlProperty.SelectedIndex = -1;
                    hidLocationID.Value = "-1";
                    break;
                case 3:
                    txtHostType.Text = string.Empty;
                    txtMaxPlayer.Text = "";
                    txtNoOfHostsPerProperty.Text = "";
                    txtNoOfHostsInTheUniverse.Text = "";
                    hidHostTypeID.Value = "-1";
                    GetHostTypeAll();
                    break;
                case 4:
                    txtPlayerType.Text = string.Empty;
                    hidPlayerTypeID.Value = "-1";
                    GetPlayerTypeAll();
                    break;
                case 5:
                    txtFlag.Text = string.Empty;
                    //BindSurname();
                    //ddlSurname.SelectedIndex = -1;
                    hidFlagID.Value = "-1";
                    GetFlagAll();
                    break;
                case 6:
                    txtHostName.Text = string.Empty;
                    hidHostID.Value = "-1";
                    BindHostList();
                    GetHostAll();
                    dvHostHistory.Visible = false;
                    dvHostActive.Visible = true;
                    break;
                case 7:
                    ddlPreviousAssignments.Attributes.Add("display", "none");
                    GetUploadAssignmentAll();
                    break;
                case 8:
                    lblPrimaryHostUpload.Text = "";
                    grdUploadPrimaryHostHistory.Visible = false;
                    divPrimaryHostErrors.Visible = false;
                    break;
            }
        }

        public void ToggleControl(bool value)
        {
            switch (_pageID)
            {
                case 1:
                    lnkActive.Enabled = value;
                    lnkHistory.Enabled = value;
                    ddlPlayerType.Enabled = value;
                    pnlNotAssign.Enabled = value;
                    btnPlayerSave.Enabled = value;
                    btnPlayerCancel.Enabled = value;
                    break;
                case 2:
                    txtLocation.Enabled = value;
                    ddlProperty.Enabled = value;
                    btnLocationSave.Enabled = value;
                    btnLocationDelete.Enabled = value;
                    btnLocationCancel.Enabled = value;
                    break;
                case 3:
                    txtHostType.Enabled = value;
                    txtMaxPlayer.Enabled = value;
                    txtNoOfHostsPerProperty.Enabled = value;
                    txtNoOfHostsInTheUniverse.Enabled = value;
                    btnHostTypeSave.Enabled = value;
                    btnHostTypeDelete.Enabled = value;
                    btnHostTypeCancel.Enabled = value;
                    break;
                case 4:
                    txtPlayerType.Enabled = value;
                    btnPlayerTypeSave.Enabled = value;
                    btnPlayerTypeDelete.Enabled = value;
                    btnPlayerTypeCancel.Enabled = value;
                    break;
                case 5:
                    txtFlag.Enabled = value;
                    lnkAdd.Visible = value;
                    ddlSurname.Enabled = value;
                    btnFlagSave.Enabled = value;
                    btnFlagDelete.Enabled = value;
                    btnFlagCancel.Enabled = value;
                    break;
                case 6:
                    wdgHostList.Visible = value;
                    btnExportCSV.Visible = value;
                    btnExportPDF.Visible = value;
                    btnExportXLS.Visible = value;
                    btnHostCancel.Visible = value;
                    break;
                case 7:

                    break;
            }
        }

        private bool ValidLocation()
        {
            if (FormValidator.IsRequired(txtLocation, lblLocationMessage, "Location Name")) return false;

            //if (FormValidator.IsDropdownSelected(ddlProperty, lblLocationMessage, "Property Association")) return false;
            return true;
        }

        private bool ValidHostType()
        {
            if (FormValidator.IsRequired(txtHostType, lblHostTypeMessage, "Host Type name")) return false;

            if (FormValidator.IsRequired(txtMaxPlayer, lblHostTypeMessage, "Maximum Player")) return false;

            if (FormValidator.IsRequired(txtNoOfHostsPerProperty, lblHostTypeMessage, "No. Of Hosts Per Property")) return false;

            if (FormValidator.IsRequired(txtNoOfHostsInTheUniverse, lblHostTypeMessage, "No. Of Hosts In The Universe")) return false;

            if (FormValidator.IsValidLong(txtMaxPlayer.Text.Trim(), lblHostTypeMessage, "Maximum Player")) return false;

            if (FormValidator.IsValidLong(txtNoOfHostsPerProperty.Text.Trim(), lblHostTypeMessage, "No. Of Hosts Per Property")) return false;

            if (FormValidator.IsValidLong(txtNoOfHostsInTheUniverse.Text.Trim(), lblHostTypeMessage, "No. Of Hosts In The Universe")) return false;

            if (Convert.ToInt64(txtMaxPlayer.Text) < 1)
            {
                lblHostTypeMessage.Text = "Maximum Player(s) Should Be Greater Than Or Equal To 1";
                return false;
            }
            if (Convert.ToInt64(txtNoOfHostsPerProperty.Text) < 1)
            {
                lblHostTypeMessage.Text = "No. Of Hosts Per Property Should Be Greater Than Or Equal To 1";
                return false;
            }
            if (Convert.ToInt64(txtNoOfHostsInTheUniverse.Text) < 1)
            {
                lblHostTypeMessage.Text = "No. Of Hosts In The Universe Should Be Greater Than Or Equal To 1";
                return false;
            }
            if (Convert.ToInt64(txtNoOfHostsInTheUniverse.Text) < Convert.ToInt64(txtNoOfHostsPerProperty.Text))
            {
                lblHostTypeMessage.Text = "No. Of Hosts In The Universe Should Not Be Less Than No. Of Hosts Per Property";
                return false;
            }

            return true;
        }

        private bool ValidPlayerType()
        {
            if (FormValidator.IsRequired(txtPlayerType, lblPlayerTypeMessage, "Player Type name")) return false;
            return true;
        }

        private bool ValidFlag()
        {
            if (FormValidator.IsRequired(txtFlag, lblFlagMessage, "Flag name")) return false;

            return true;
        }

        private bool ValidPlayer()
        {
            if (FormValidator.IsDropdownSelected(ddlPlayerType, lblPlayerMessage, "Player Type")) return false;

            return true;
        }

        private void ClearMessageLabel()
        {
            lblLocationMessage.Text = string.Empty;
            lblHostTypeMessage.Text = string.Empty;
            lblPlayerTypeMessage.Text = string.Empty;
            lblFlagMessage.Text = string.Empty;
            lblPlayerMessage.Text = string.Empty;
            lblHostUpload.Text = string.Empty;
        }

        #endregion Private Methods

        #region Manage Player Page Block

        #region display

        private void BindPlayerType()
        {
            try
            {
                DataSet ds = _playerTypeDAL.GetAllPlayerTypeDefinition();
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    ddlPlayerType.DataSource = ds;
                    ddlPlayerType.DataTextField = "Name";
                    ddlPlayerType.DataValueField = "ID";
                    ddlPlayerType.DataBind();
                }
                ddlPlayerType.Items.Insert(0, new ListItem("None", "-1"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPlayerType", "ManagePlayerProgram", ex.Message);
            }
        }

        private void BindPlayerHostList(long playerId)
        {
            try
            {
                DataSet ds = _playerHostDAL.GetPlayerHost(playerId);
                DataTable dt = ds.Tables[0];
                dt.DefaultView.Sort = "HostName asc";
                dt = dt.DefaultView.ToTable();

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    wdgPlayer.Rows.Clear();
                }

                wdgPlayer.DataSource = ds;
                wdgPlayer.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPlayerHostList", "ManagePlayerProgram", ex.Message);
            }
        }

        private void BindPlayerHostListHostory(long playerId)
        {
            try
            {
                DataSet ds = _playerHostDAL.GetAllPlayerHostHist(playerId);
                wdgHistory.DataSource = ds;
                wdgHistory.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPlayerHostListHostory", "ManagePlayerProgram", ex.Message);
            }
        }

        private void BindUnassignedHost()
        {
            try
            {
                if (hidPlayerID.Value != "-1")
                {
                    DataSet ds = _playerHostDAL.GetPlayerHostUnassigned(Convert.ToInt64(hidPlayerID.Value));
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        ddlHost.DataSource = ds;
                        ddlHost.DataTextField = "HostName";
                        ddlHost.DataValueField = "ID";
                        ddlHost.DataBind();
                    }
                }
                ddlHost.Items.Insert(0, new ListItem(string.Empty, "-1"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPlayerType", "ManagePlayerProgram", ex.Message);
            }
        }

        #endregion display

        #region save and cancel

        protected void PlayerSave_Click(object sender, EventArgs e)
        {
            long count = 0;
            count = PlayerSave();
            if (count > 0)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideAndShowAddHost", "HideAndShowAddHost();", true);
            }
            else
            {
                lblPlayerMessage.Text = "Something has wrong. Please try again.";
                lblPlayerMessage.ForeColor = Color.Red;
            }
        }
        private long PlayerSave()
        {
            long playerId = Convert.ToInt64(hidPlayerID.Value);
            long playerHostId = Convert.ToInt64(hidPlayerHostID.Value == string.Empty ? "-1" : hidPlayerHostID.Value);
            long saved;

            if (playerHostId == -1)
            {
                saved = _playerHostDAL.PlayerHost_Insert(playerId, Convert.ToInt64(ddlPlayerType.SelectedValue), false, _objGetSessionInfo.LoginName);
                hidPlayerHostID.Value = Convert.ToString(saved);
            }
            else
            {
                saved = _playerHostDAL.PlayerHost_Update(playerHostId, playerId, Convert.ToInt64(ddlPlayerType.SelectedValue), false, _objGetSessionInfo.LoginName);
            }

            InvalidateCache(new List<string>
                                    {
                                        lblPlayerUnvID.Text.Trim() + "-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo
                                    });
            return saved;
        }

        protected void btnPlayerSave_Click(object sender, EventArgs e)
        {
            if (ValidPlayer())
            {
                long playerHostId = Convert.ToInt64(hidPlayerHostID.Value == string.Empty ? "-1" : hidPlayerHostID.Value);
                long saved;
                saved = PlayerSave();
                SaveComp();

                if (saved != 0)
                {
                    if (playerHostId == -1)
                    {
                        lblPlayerMessage.Text = "Player Detail Saved";
                    }
                    else
                    {
                        lblPlayerMessage.Text = "Player Detail Updated";
                    }

                    lblPlayerMessage.ForeColor = Color.Green;
                }
                else
                {
                    lblPlayerMessage.ForeColor = Color.Red;
                    lblPlayerMessage.Text = "Player Detail not updated. Please try again.";
                }
            }
            else
            {
                lblPlayerMessage.ForeColor = Color.Red;
            }
        }

        protected void btnPlayerCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
        }

        protected void btnHostAdd_Click(object sender, EventArgs e)
        {
            long saved;
            string userId = _objGetSessionInfo.LoginName;
            string authorizerID = null;
            long? sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
            saved = _playerHostDAL.PlayerHostDetail_Insert(Convert.ToInt64(hidPlayerHostID.Value), Convert.ToInt64(ddlHost.SelectedValue), sourcePropertyID, userId, authorizerID);
            if (saved != 0)
            {
                lblPlayerMessage.Text = (saved == ERRORCODE_HOST_MAXIMUMPLAYERS_LIMIT_REACHED) ? MAXIMUM_PLAYERS_COUNT_REACHED_MESSAGE :
                                        (saved == ERRORCODE_HOSTTYPE_PER_PROPERTY_LIMIT_REACHED) ? HOSTS_PER_PROPERTY_COUNT_REACHED_MESSAGE :
                                        (saved == ERRORCODE_HOSTTYPE_IN_UNIVERSE_LIMIT_REACHED) ? HOSTS_UNIVERSE_COUNT_REACHED_MESSAGE :
                                                                                                  HOST_ADDED_MESSAGE;
                lblPlayerMessage.ForeColor = saved < 0 ? Color.Red : Color.Green;
                BindPlayerHostList(Convert.ToInt64(hidPlayerID.Value));
                BindUnassignedHost();

                InvalidateCache(new List<string>
                                    {
                                        lblPlayerUnvID.Text.Trim() + "-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo
                                    });
            }
        }

        protected void lnkDeleteHost_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            string userId = _objGetSessionInfo.LoginName;
            string authorizerID = null;
            long? sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
            long playerDetailtId = Convert.ToInt64(btn.CommandArgument);
            try
            {
                long deleted;
                deleted = _playerHostDAL.PlayerHostDetail_Delete(playerDetailtId, sourcePropertyID, userId, authorizerID, Convert.ToInt64(hidPlayerID.Value));
                if (deleted != 0)
                {
                    lblPlayerMessage.ForeColor = Color.Green;
                    lblPlayerMessage.Text = "Host Deleted Successfully";
                    BindPlayerHostList(Convert.ToInt64(hidPlayerID.Value));
                    BindUnassignedHost();
                }
                else
                {
                    lblPlayerMessage.ForeColor = Color.Red;
                    lblPlayerMessage.Text = "Host not Deleted. Please try again";
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkDeleteHost_Click", "ManagePlayerProgram", ex.Message);
            }

        }

        #endregion save cancel add delete

        #region Control Events

        protected void wdgPlayer_InitializeRow(object sender, RowEventArgs e)
        {
            try
            {
                if (_objGroupPermission.DELETEPLAYERHOSTDETAIL == false)
                {
                    GridRecord oRecord = e.Row;
                    LinkButton lnkButton = oRecord.Items[2].FindControl("lnkDeleteHost") as LinkButton;
                    lnkButton.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("wdgPlayer_InitializeRow", "ManageHostProgram", ex.Message);
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            PlayerRestriction hostRestricted = new PlayerRestriction();
            bool dap = false;
            string message = string.Empty;
            bool _Deceased = false;
            bool _IsMergeVictim = false;
            bool _Archived = false;
            long playerId = 0;
            long propertyId = 0;
            try
            {
                string externalPlayerID = string.Empty;
                string uvPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtPlayerId.Text.Trim(), out externalPlayerID);
                txtPlayerId.Text = Utitlity.StringModifier.DisplayPlayerID(uvPlayerID, externalPlayerID);

                DataSet ds = _playerHostDAL.GetPlayerHostInfo(uvPlayerID);
                if (ds.Tables[0].Rows.Count > 0 && ds.Tables[0].Rows[0]["PlayerID"].ToString() != string.Empty)
                {
                    hidPlayerID.Value = ds.Tables[0].Rows[0]["PlayerID"].ToString();
                    playerId = Convert.ToInt64(hidPlayerID.Value);

                    // DAP Player                    
                    if (Session[DEFAULT_PROPERTY] != null)
                    {
                        propertyId = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
                        _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                        hostRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, Restrictions.AssignHost, DateTime.Now, _objGroupPermission.DAPOVERRIDE);
                    }
                    dap = hostRestricted.IsRestricted;
                    message = hostRestricted.IsRestricted && hostRestricted.ExclusionPlan != null ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, hostRestricted.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);

                    // Deceased Player 
                    PlayerManager objPlayerManager = new PlayerManager();
                    _Deceased = objPlayerManager.PlayerDeceased(playerId);

                    // Archived Player 
                    _Archived = objPlayerManager.PlayerArchived(playerId);

                    // MergeVictim Player
                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(playerId);

                    if (dap || _Deceased || _IsMergeVictim || _Archived)
                    {
                        txtPlayerId.Text = string.Empty;
                        wdgPlayer.ClearDataSource();
                        wdgPlayer.DataSource = null;
                        wdgPlayer.DataBind();
                        string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);

                        // Need to set timeout due to base.Render(writer) rendering and startupscript is lost before that.
                        method = string.Concat("setTimeout( function() {", method, " }, 500);");
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
                        return;
                    }
                    else
                    {
                        BindPlayerType();
                        lblPlayerUnvID.Text = WebUtility.HtmlEncode(txtPlayerId.Text.Trim());
                        lblPlayerName.Text = Convert.ToString(ds.Tables[0].Rows[0]["PlayerName"]);
                        lblTier.Text = Convert.ToString(ds.Tables[0].Rows[0]["PlayerTier"]);
                        txtProperty.Text = Convert.ToString(ds.Tables[0].Rows[0]["DomProperty"]);
                        hidPlayerHostID.Value = ds.Tables[0].Rows[0]["PlayerHostID"].ToString();
                        DisplayComp(playerId);

                        if (ds.Tables[0].Rows[0]["PlayerType"].ToString() != string.Empty && ddlPlayerType.Items.FindByText(ds.Tables[0].Rows[0]["PlayerType"].ToString()) != null)
                        {
                            ddlPlayerType.Items.FindByText(ds.Tables[0].Rows[0]["PlayerType"].ToString()).Selected = true;
                        }
                        else
                        {
                            ddlPlayerType.SelectedValue = "-1";
                        }
                        lnkAdd.Visible = true;
                        BindPlayerHostList(playerId);
                        BindUnassignedHost();
                        ToggleControl(true);
                        CheckPermission();
                    }
                }
                else
                {
                    lblPlayerMessage.ForeColor = Color.Red;
                    lblPlayerMessage.Text = "Player Not Found.Please try again.";
                    ResetControl();
                    ToggleControl(false);
                    lstOtltsgranted1.Items.Clear();
                    lstOtltsNongranted1.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLocationAll", "ManageHostProgram", ex.Message);
            }
        }

        protected void lnkActive_Click(object sender, EventArgs e)
        {
            BindPlayerHostList(Convert.ToInt64(hidPlayerID.Value));
            dvHostActive.Visible = true;
            dvHostHistory.Visible = false;
        }

        protected void lnkHistory_Click(object sender, EventArgs e)
        {
            BindPlayerHostListHostory(Convert.ToInt64(hidPlayerID.Value));
            dvHostActive.Visible = false;
            dvHostHistory.Visible = true;
        }

        #endregion Control Events

        #endregion Manage Player Page Block

        #region Manage Location Page Block

        #region display

        public void GetLocationAll(string key = null)
        {
            try
            {
                DataSet ds = _hostLocDAL.GetActiveHostLocation();
                DataTable dt = ds.Tables[0];
                if (key != null)
                {
                    var query = from myRow in ds.Tables[0].AsEnumerable()
                                where myRow.Field<string>("Name").ToUpper().Contains(Convert.ToString(key).ToUpper())
                                select myRow;
                    if (query.Any())
                        dt = query.CopyToDataTable();
                    else
                        dt.Clear();
                }
                grdLocation.DataSource = dt;
                grdLocation.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLocationAll", "ManageHostProgram", ex.Message);
            }

        }

        private void SelectGridRow(long id)
        {
            grdLocation.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
            {
                if (x.RowType == DataControlRowType.DataRow)
                {
                    var hdnId = x.FindControl("hdnLocationID") as HiddenField;
                    if (hdnId != null && hdnId.Value == id.ToString())
                    {
                        x.Cells[0].ForeColor = Color.Crimson;
                    }
                    else
                    {
                        x.Cells[0].ForeColor = Color.Black;
                    }
                }
            });
        }

        private void BindProperty()
        {
            DataSet ds = _hostLocDAL.GetActiveProperties();

            if (ds != null)
            {
                ddlProperty.DataSource = ds;
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();
            }
            ddlProperty.Items.Insert(0, new ListItem("None", "-1"));
        }

        public void LoadLocationDetails(long locationId)
        {
            DataSet ds = _hostLocDAL.GetActiveHostLocation();
            DataTable dt = (from myRow in ds.Tables[0].AsEnumerable()
                            where myRow.Field<Int64>("ID").Equals(locationId)
                            select myRow).CopyToDataTable();
            txtLocation.Text = Convert.ToString(dt.Rows[0]["Name"]);
            ddlProperty.SelectedValue = Convert.ToString(dt.Rows[0]["PropertyID"]);
            hidLocationID.Value = locationId.ToString();
            ToggleControl(true);
            CheckPermission();
        }

        #endregion display

        #region save and cancel add delete

        protected void btnLocationSave_Click(object sender, EventArgs e)
        {
            if (ValidLocation())
            {
                long locationId = Convert.ToInt64(hidLocationID.Value);

                long saved;
                if (locationId == -1)
                {
                    saved = _hostLocDAL.HostLocation_Insert(txtLocation.Text.ToString(), Convert.ToInt64(ddlProperty.SelectedValue), _objGetSessionInfo.LoginName);
                }
                else
                {
                    saved = _hostLocDAL.HostLocation_Update(locationId, txtLocation.Text.ToString(), Convert.ToInt64(ddlProperty.SelectedValue), _objGetSessionInfo.LoginName);
                }

                GetLocationAll();

                if (saved != 0)
                {
                    if (locationId != -1)
                    {
                        lblLocationMessage.Text = "Host Location Detail Updated";
                    }
                    else
                    {
                        lblLocationMessage.Text = "Host Location Detail Saved";
                    }

                    lblLocationMessage.ForeColor = System.Drawing.Color.Green;
                    ResetControl();
                    ToggleControl(false);
                }
                else
                {
                    lblLocationMessage.Text = "Host Location Detail not updated. Please try again.";
                    lblLocationMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblLocationMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnLocationCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
        }

        protected void btnLocationDelete_Click(object sender, EventArgs e)
        {
            long locationId = Convert.ToInt64(hidLocationID.Value);

            long deleted = _hostLocDAL.HostLocation_Delete(locationId);

            GetLocationAll();

            if (deleted != 0)
            {

                lblLocationMessage.Text = "Host Location Detail Deleted";
                lblLocationMessage.ForeColor = System.Drawing.Color.Green;
                ResetControl();
                ToggleControl(false);
            }
            else
            {
                lblLocationMessage.ForeColor = System.Drawing.Color.Red;
                lblLocationMessage.Text = "Host Location Detail not Deleted. Please try again.";
            }
        }

        #endregion save cancel add delete

        #region Control Events
        protected void btnLocationApplyFilter_Click(object sender, EventArgs e)
        {
            GetLocationAll(txtLocationFilter.Text);
            txtLocation.Text = string.Empty;
            ddlProperty.SelectedIndex = -1;
            hidLocationID.Value = "-1";
            ToggleControl(false);
        }

        protected void grdLocation_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals(SELECTROW, StringComparison.InvariantCultureIgnoreCase))
            {
                LoadLocationDetails(Convert.ToInt64(e.CommandArgument));
                SelectGridRow(Convert.ToInt64(e.CommandArgument));
            }

        }

        protected void grdLocation_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdLocation.PageIndex = e.NewPageIndex;
            GetLocationAll();
        }

        protected void lnkAddLocation_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
            btnLocationDelete.Enabled = false;
        }

        #endregion Control Events

        #endregion Manage Location Page Block

        #region Manage Host Type Page Block

        #region display

        public void GetHostTypeAll(string key = null)
        {
            try
            {
                DataSet ds = _hostTypeDAL.GetActiveHostTypes();
                DataTable dt = ds.Tables[0];
                if (key != null)
                {
                    var query = from myRow in ds.Tables[0].AsEnumerable()
                                where myRow.Field<string>("Name").ToUpper().Contains(Convert.ToString(key).ToUpper())
                                select myRow;
                    if (query.Any())
                        dt = query.CopyToDataTable();
                    else
                        dt.Clear();
                }
                grdHostType.DataSource = dt;
                grdHostType.DataBind();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetHostTypeAll", "ManageHostProgram", ex.Message);
            }

        }

        private void SelectHostTypeGridRow(long id)
        {
            grdHostType.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
            {
                if (x.RowType == DataControlRowType.DataRow)
                {
                    var hdnId = x.FindControl("hdnHostTypeID") as HiddenField;
                    if (hdnId != null && hdnId.Value == id.ToString())
                    {
                        x.Cells[0].ForeColor = Color.Crimson;
                    }
                    else
                    {
                        x.Cells[0].ForeColor = Color.Black;
                    }
                }
            });
        }

        public void LoadHostTypeDetails(long hostTypeId)
        {
            DataSet ds = _hostTypeDAL.GetActiveHostTypes();
            DataTable dt = (from myRow in ds.Tables[0].AsEnumerable()
                            where myRow.Field<Int64>("ID").Equals(hostTypeId)
                            select myRow).CopyToDataTable();
            txtHostType.Text = Convert.ToString(dt.Rows[0]["Name"]);
            txtMaxPlayer.Text = Convert.ToString(dt.Rows[0]["MaximumPlayers"]);
            txtNoOfHostsPerProperty.Text = Convert.ToString(dt.Rows[0]["HostsPerProperty"]);
            txtNoOfHostsInTheUniverse.Text = Convert.ToString(dt.Rows[0]["HostsInTheUniverse"]);
            hidHostTypeID.Value = hostTypeId.ToString();
            ToggleControl(true);
            CheckPermission();
        }

        #endregion display

        #region save and cancel add delete

        protected void btnHostTypeSave_Click(object sender, EventArgs e)
        {
            if (ValidHostType())
            {
                long HostTypeId = Convert.ToInt64(hidHostTypeID.Value);

                long saved;
                if (HostTypeId == -1)
                {
                    saved = _hostTypeDAL.HostType_Insert(txtHostType.Text.ToString(), Convert.ToInt64(txtMaxPlayer.Text), Convert.ToInt64(txtNoOfHostsPerProperty.Text), Convert.ToInt64(txtNoOfHostsInTheUniverse.Text), _objGetSessionInfo.LoginName);
                }
                else
                {
                    saved = _hostTypeDAL.HostType_Update(HostTypeId, txtHostType.Text.ToString(), Convert.ToInt64(txtMaxPlayer.Text), Convert.ToInt64(txtNoOfHostsPerProperty.Text), Convert.ToInt64(txtNoOfHostsInTheUniverse.Text), _objGetSessionInfo.LoginName);
                }

                GetHostTypeAll();

                if (saved != 0)
                {
                    lblHostTypeMessage.ForeColor = System.Drawing.Color.Green;
                    if (HostTypeId != -1)
                    {
                        lblHostTypeMessage.Text = "Host Type Detail Updated";
                    }
                    else
                    {
                        lblHostTypeMessage.Text = "Host Type Detail Saved";
                    }
                    ResetControl();
                    ToggleControl(false);
                }
                else
                {
                    lblHostTypeMessage.Text = "Hos Type Detail not updated. Please try again.";
                    lblHostTypeMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblHostTypeMessage.ForeColor = System.Drawing.Color.Red;

            }
        }

        protected void btnHostTypeCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
        }

        protected void btnHostTypeDelete_Click(object sender, EventArgs e)
        {
            long HostTypeId = Convert.ToInt64(hidHostTypeID.Value);

            long deleted = _hostTypeDAL.HostType_Delete(HostTypeId);

            GetHostTypeAll();

            if (deleted != 0)
            {
                lblHostTypeMessage.Text = "Host Type  Detail Deleted";
                ResetControl();
                ToggleControl(false);
            }
            else
            {
                lblHostTypeMessage.Text = "Host Type Detail not Deleted. Please try again.";
            }
        }

        #endregion save cancel add delete

        #region Control Events

        protected void btnHostTypeApplyFilter_Click(object sender, EventArgs e)
        {
            GetHostTypeAll(txtHostTypeFilter.Text);
            txtHostType.Text = string.Empty;
            txtMaxPlayer.Text = "";
            txtNoOfHostsPerProperty.Text = "";
            txtNoOfHostsInTheUniverse.Text = "";
            hidHostTypeID.Value = "-1";
            ToggleControl(false);
        }

        protected void grdHostType_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals(SELECTROW, StringComparison.InvariantCultureIgnoreCase))
            {
                LoadHostTypeDetails(Convert.ToInt64(e.CommandArgument));
                SelectHostTypeGridRow(Convert.ToInt64(e.CommandArgument));
            }

        }

        protected void grdHostType_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdHostType.PageIndex = e.NewPageIndex;
            GetHostTypeAll();
        }

        protected void lnkAddHostType_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
            btnHostTypeDelete.Enabled = false;
        }

        #endregion Control Events

        #endregion Manage Host Type Page Block

        #region Manage Player Type Page Block

        #region display

        public void GetPlayerTypeAll(string key = null)
        {
            try
            {
                DataSet ds = _playerTypeDAL.GetAllPlayerTypeDefinition();
                DataTable dt = ds.Tables[0];
                if (key != null)
                {
                    var query = from myRow in ds.Tables[0].AsEnumerable()
                                where myRow.Field<string>("Name").ToUpper().Contains(Convert.ToString(key).ToUpper())
                                select myRow;
                    if (query.Any())
                        dt = query.CopyToDataTable();
                    else
                        dt.Clear();
                }
                grdPlayerType.DataSource = dt;
                grdPlayerType.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerTypeAll", "ManagePlayerProgram", ex.Message);
            }

        }

        private void SelectPlayerTypeGridRow(long id)
        {
            grdPlayerType.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
            {
                if (x.RowType == DataControlRowType.DataRow)
                {
                    var hdnId = x.FindControl("hdnPlayerTypeID") as HiddenField;
                    if (hdnId != null && hdnId.Value == id.ToString())
                    {
                        x.Cells[0].ForeColor = Color.Crimson;
                    }
                    else
                    {
                        x.Cells[0].ForeColor = Color.Black;
                    }
                }
            });
        }

        public void LoadPlayerTypeDetails(long playerTypeId)
        {
            DataSet ds = _playerTypeDAL.GetAllPlayerTypeDefinition();
            DataTable dt = (from myRow in ds.Tables[0].AsEnumerable()
                            where myRow.Field<Int64>("ID").Equals(playerTypeId)
                            select myRow).CopyToDataTable();
            txtPlayerType.Text = Convert.ToString(dt.Rows[0]["Name"]);
            hidPlayerTypeID.Value = playerTypeId.ToString();
            ToggleControl(true);
            CheckPermission();
        }

        #endregion display

        #region save and cancel add delete

        protected void btnPlayerTypeSave_Click(object sender, EventArgs e)
        {
            if (ValidPlayerType())
            {
                long PlayerTypeId = Convert.ToInt64(hidPlayerTypeID.Value);

                long saved;
                if (PlayerTypeId == -1)
                {
                    saved = _playerTypeDAL.PlayerType_Insert(txtPlayerType.Text.ToString(), _objGetSessionInfo.LoginName);
                }
                else
                {
                    saved = _playerTypeDAL.PlayerType_Update(PlayerTypeId, txtPlayerType.Text.ToString(), _objGetSessionInfo.LoginName);
                }

                GetPlayerTypeAll();

                if (saved != 0)
                {
                    if (PlayerTypeId != -1)
                    {
                        lblPlayerTypeMessage.Text = "Player Type Detail Updated";
                    }
                    else
                    {
                        lblPlayerTypeMessage.Text = "Player Type Detail Saved";
                    }
                    lblPlayerTypeMessage.ForeColor = System.Drawing.Color.Green;
                    ResetControl();
                    ToggleControl(false);
                }
                else
                {
                    lblPlayerTypeMessage.ForeColor = System.Drawing.Color.Red;
                    lblPlayerTypeMessage.Text = "Player Type Detail not updated. Please try again.";
                }
            }
            else
            {
                lblPlayerTypeMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnPlayerTypeCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
        }

        protected void btnPlayerTypeDelete_Click(object sender, EventArgs e)
        {
            long PlayerTypeId = Convert.ToInt64(hidPlayerTypeID.Value);

            long deleted = _playerTypeDAL.PlayerType_Delete(PlayerTypeId);

            GetPlayerTypeAll();

            if (deleted != 0)
            {
                lblPlayerTypeMessage.Text = "Player Type Detail Deleted";
                lblPlayerTypeMessage.ForeColor = System.Drawing.Color.Green;
                ResetControl();
                ToggleControl(false);
            }
            else
            {
                lblPlayerTypeMessage.ForeColor = System.Drawing.Color.Red;
                lblPlayerTypeMessage.Text = "Player Type Detail not Deleted. Please try again.";
            }
        }

        #endregion save cancel add delete

        #region Control Events

        protected void btnPlayerTypeApplyFilter_Click(object sender, EventArgs e)
        {
            GetPlayerTypeAll(txtPlayerTypeFilter.Text);
            txtPlayerType.Text = string.Empty;
            hidPlayerTypeID.Value = "-1";
            ToggleControl(false);
        }

        protected void grdPlayerType_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals(SELECTROW, StringComparison.InvariantCultureIgnoreCase))
            {
                LoadPlayerTypeDetails(Convert.ToInt64(e.CommandArgument));
                SelectPlayerTypeGridRow(Convert.ToInt64(e.CommandArgument));
            }

        }

        protected void grdPlayerType_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdPlayerType.PageIndex = e.NewPageIndex;
            GetPlayerTypeAll();
        }

        protected void lnkAddPlayerType_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
            btnPlayerTypeDelete.Enabled = false;
        }

        #endregion Control Events

        #endregion Manage Player Type Page Block

        #region Manage Flag Inventory Page Block

        #region display

        public void GetFlagAll(string key = null)
        {
            try
            {
                DataSet ds = _hostFlagDAL.GetAllHostFlag();
                DataTable dt = ds.Tables[0];
                if (key != null)
                {
                    var query = from myRow in ds.Tables[0].AsEnumerable()
                                where myRow.Field<string>("Name").ToUpper().Contains(Convert.ToString(key).ToUpper())
                                select myRow;
                    if (query.Any())
                        dt = query.CopyToDataTable();
                    else
                        dt.Clear();
                }
                grdFlag.DataSource = dt;
                grdFlag.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetFlagAll", "ManageHostProgram", ex.Message);
            }

        }

        private void SelectFlagGridRow(long id)
        {
            grdFlag.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
            {
                if (x.RowType == DataControlRowType.DataRow)
                {
                    var hdnId = x.FindControl("hdnFlagID") as HiddenField;
                    if (hdnId != null && hdnId.Value == id.ToString())
                    {
                        x.Cells[0].ForeColor = Color.Crimson;
                    }
                    else
                    {
                        x.Cells[0].ForeColor = Color.Black;
                    }
                }
            });
        }

        private void BindSurname()
        {

        }

        public void LoadFlagDetails(long flagId)
        {
            DataSet ds = _hostFlagDAL.GetAllHostFlag();
            DataTable dt = (from myRow in ds.Tables[0].AsEnumerable()
                            where myRow.Field<Int64>("ID").Equals(flagId)
                            select myRow).CopyToDataTable();
            txtFlag.Text = Convert.ToString(dt.Rows[0]["Name"]);
            //ddlSurname.SelectedValue = Convert.ToString(dt.Rows[0]["ID"]);
            hidFlagID.Value = flagId.ToString();
            ToggleControl(true);
            CheckPermission();
        }

        #endregion display

        #region save and cancel add delete

        protected void btnFlagSave_Click(object sender, EventArgs e)
        {
            if (ValidFlag())
            {
                long flagId = Convert.ToInt64(hidFlagID.Value);

                long saved;
                if (flagId == -1)
                {
                    saved = _hostFlagDAL.HostFlag_Insert(txtFlag.Text.ToString(), _objGetSessionInfo.LoginName);
                }
                else
                {
                    saved = _hostFlagDAL.HostFlag_Update(flagId, txtFlag.Text.ToString(), _objGetSessionInfo.LoginName);
                }

                GetFlagAll();

                if (saved != 0)
                {
                    if (flagId != -1)
                    {
                        lblFlagMessage.Text = "Host Flag Detail Updated";
                    }
                    else
                    {
                        lblFlagMessage.Text = "Host Flag Detail Saved";
                    }

                    lblFlagMessage.ForeColor = System.Drawing.Color.Green;
                    ResetControl();
                    ToggleControl(false);
                }
                else
                {
                    lblFlagMessage.Text = "Host Flag Detail not updated. Please try again.";
                    lblFlagMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblFlagMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnFlagCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
        }

        protected void btnFlagDelete_Click(object sender, EventArgs e)
        {
            long flagId = Convert.ToInt64(hidFlagID.Value);

            long deleted = _hostFlagDAL.HostFlag_Delete(flagId);

            GetFlagAll();

            if (deleted != 0)
            {

                lblFlagMessage.Text = "Host Flag Detail Deleted";
                lblFlagMessage.ForeColor = System.Drawing.Color.Green;
                ResetControl();
                ToggleControl(false);
            }
            else
            {
                lblFlagMessage.Text = "Host Flag Detail not Deleted. Please try again.";
                lblFlagMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        #endregion save cancel add delete

        #region Control Events
        protected void btnFlagApplyFilter_Click(object sender, EventArgs e)
        {
            GetFlagAll(txtFlagFilter.Text);
            txtFlag.Text = string.Empty;
            //ddlSurname.SelectedIndex = -1;
            hidFlagID.Value = "-1";
            ToggleControl(false);
        }

        protected void grdFlag_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals(SELECTROW, StringComparison.InvariantCultureIgnoreCase))
            {
                LoadFlagDetails(Convert.ToInt64(e.CommandArgument));
                SelectFlagGridRow(Convert.ToInt64(e.CommandArgument));
            }

        }

        protected void grdFlag_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdFlag.PageIndex = e.NewPageIndex;
            GetFlagAll();
        }

        protected void lnkAddFlag_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
            btnFlagDelete.Enabled = false;
        }

        #endregion Control Events

        #endregion Manage Flag Inventory Page Block

        #region Generate Host Player List Page Block

        #region display

        public void GetHostAll(string key = null)
        {
            try
            {
                List<HostEntity> list = _hostPlayerDAL.GetHostActive();
                if (key != null)
                    list = list.FindAll(x => x.HostFullName.ToLower().Contains(key.ToLower()));
                grdHostList.DataSource = list;
                grdHostList.DataBind();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetHostAll", "ManageHostProgram ", ex.Message);
            }

        }

        public void GetUploadAssignmentAll()
        {
            try
            {
                List<HostFileUploadEntity> list = _uploadAssignmentDAL.GetHostFileUpload();
                ddlPreviousAssignments.DataSource = list;
                ddlPreviousAssignments.DataTextField = "BatchName";
                ddlPreviousAssignments.DataValueField = "ID";
                ddlPreviousAssignments.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetHostAll", "ManageHostProgram ", ex.Message);
            }

        }

        public void GetUploadAssignmentById(Int64 UploadAssignmentId)
        {
            try
            {
                List<HostFileUploadEntity> list = _uploadAssignmentDAL.GetHostFileUploadById(UploadAssignmentId);
                grdUploadAssignmnetHistory.DataSource = list;
                grdUploadAssignmnetHistory.DataBind();
                grdUploadAssignmnetHistory.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetHostAll", "ManageHostProgram ", ex.Message);
            }

        }

        private void SelectHostGridRow(long id)
        {
            grdHostList.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
            {
                if (x.RowType == DataControlRowType.DataRow)
                {
                    var hdnId = x.FindControl("hdnHostID") as HiddenField;
                    if (hdnId != null && hdnId.Value == id.ToString())
                    {
                        x.Cells[0].ForeColor = Color.Crimson;
                    }
                    else
                    {
                        x.Cells[0].ForeColor = Color.Black;
                    }
                }
            });
        }

        private void BindHostList(long hostId = 0)
        {
            try
            {
                DataSet ds = _hostPlayerDAL.GetPlayerListByHost(hostId);
                wdgHostList.DataSource = ds;
                wdgHostList.DataBind();
            }


            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindHostList", "ManagePlayerProgram", ex.Message);
            }
        }

        private void LoadHostDetails(long hostId)
        {
            DataSet ds = _hostPlayerDAL.GetHostDetail(hostId);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtHostName.Text = ds.Tables[0].Rows[0]["FullName"].ToString();
            }
            BindHostList(hostId);
            SelectHostGridRow(hostId);
            ToggleControl(true);
            CheckPermission();
        }

        #endregion display

        #region EXPORT

        protected void btnExportXLS_Click(object sender, EventArgs e)
        {
            Infragistics.Documents.Excel.WorkbookFormat excelFormat = Infragistics.Documents.Excel.WorkbookFormat.Excel2007;
            Infragistics.Documents.Excel.Workbook wBook = new Infragistics.Documents.Excel.Workbook(excelFormat);

            this.WebExcelExporter.DownloadName = txtHostName.Text + "_playerListXLS";
            this.WebExcelExporter.Export(this.wdgHostList, wBook);

        }

        protected void btnExportCSV_Click(object sender, EventArgs e)
        {
            string fileName = txtHostName.Text + "_playerList"; ;

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=" + fileName + ".csv");
            Response.Charset = "";
            Response.ContentType = "application/text";

            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            for (int i = 0; i < this.wdgHostList.Columns.Count; i++)
            {
                if (i != this.wdgHostList.Columns.Count - 1)
                    sb.Append(this.wdgHostList.Columns[i].Header.Text + ",");
                else
                    sb.Append(this.wdgHostList.Columns[i].Header.Text);
            }
            sb.Append("\r\n");

            for (int i = 0; i < this.wdgHostList.Rows.Count; i++)
            {
                for (int j = 0; j < this.wdgHostList.Columns.Count; j++)
                {
                    if (j != this.wdgHostList.Columns.Count - 1)
                        sb.Append(this.wdgHostList.Rows[i].Items[j].Value.ToString() + ",");
                    else
                        sb.Append(this.wdgHostList.Rows[i].Items[j].Value.ToString());
                }
                sb.Append("\r\n");
            }
            Response.Output.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            this.exporter.DataExportMode = DataExportMode.DataInGridOnly;
            this.exporter.DownloadName = txtHostName.Text + "_playerListPDF";
            this.exporter.Format = FileFormat.PDF;
            this.exporter.Export(this.wdgHostList);
        }

        #endregion EXPORT

        #region Control Events

        protected void btnHostApplyFilter_Click(object sender, EventArgs e)
        {
            GetHostAll(txtHostFilter.Text);
            txtHostName.Text = string.Empty;
            hidHostID.Value = "-1";
            ToggleControl(false);
        }

        protected void grdHostList_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {
                LoadHostDetails(Convert.ToInt64(e.CommandArgument));
                hidHostID.Value = Convert.ToString(e.CommandArgument);
                SelectHostGridRow(Convert.ToInt64(e.CommandArgument));
            }

        }

        protected void grdHostList_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdHostList.PageIndex = e.NewPageIndex;
            GetHostAll();
        }

        protected void lnkAddHost_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
        }

        protected void btnHostCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
        }

        #endregion Control Events

        #endregion Generate Host Player List Page Block

        #region Upload Assigment List

        protected void imgUploadStart_OnClick(object sender, EventArgs e)
        {
            long UploadID = 0;
            grdUploadAssignmnetHistory.DataSource = null;
            grdUploadAssignmnetHistory.DataBind();
            grdUploadAssignmnetHistory.Visible = false;
            errorMsg.Text = string.Empty;
            List<HostFileUploadDetailEntity> hostDetailEntity = new List<HostFileUploadDetailEntity>();
            #region Fresh Upload
            if (rdbProcessNew.Checked == true)
            {
                Session["BatchUpload"] = new BatchUpload { IsReady = false };
                BatchUpload Upload = (BatchUpload)this.Session["BatchUpload"];
                //Let the webservie know that we are not yet ready
                Upload.IsReady = false;
                #region Upload CSV
                string strExtension = string.Empty;
                if (this.fileUpload.PostedFile != null && this.fileUpload.PostedFile.ContentLength > 0)
                {
                    strExtension = System.IO.Path.GetExtension(fileUpload.PostedFile.FileName);
                    string message = string.Empty;
                    //int playerIdLength = StaticGlobalInfo.objConfigInfo.NineDigitPlayerId ? 9 : 11;
                    if (strExtension == ".csv" || strExtension == ".txt")
                    {
                        //build the local path where upload all the files
                        string path = this.Server.MapPath(@"Uploads");
                        string fileName = Path.GetFileName(this.fileUpload.PostedFile.FileName);
                        int ContentLength = this.fileUpload.PostedFile.ContentLength;

                        //Build the strucutre and stuff it into session
                        Upload.ContentLength = this.fileUpload.PostedFile.ContentLength;
                        Upload.FileName = fileName;
                        Upload.UploadedLength = 0;
                        //Let the polling process know that we are done initializing ...
                        Upload.IsReady = true;

                        //set the buffer size to something larger.
                        //the smaller the buffer the longer it will take to download, 
                        //but the more precise your progress bar will be.
                        int bufferSize = 1;
                        byte[] buffer = new byte[bufferSize];

                        //Writing the byte to disk
                        using (FileStream fs = new FileStream(Path.Combine(path, fileName), FileMode.Create))
                        {
                            //Aslong was we haven't written everything ...
                            while (Upload.UploadedLength < Upload.ContentLength)
                            {
                                //Fill the buffer from the input stream
                                int bytes = this.fileUpload.PostedFile.InputStream.Read(buffer, 0, bufferSize);
                                //Writing the bytes to the file stream
                                fs.Write(buffer, 0, bytes);
                                //Update the number the webservice is polling on to the session
                                Upload.UploadedLength += bytes;
                            }
                        }
                        Upload.IsReady = false;

                        #region Validate CSV Format
                        string[] lines = File.ReadAllLines(Path.Combine(path, fileName));
                        //Number of Columns
                        if (lines[0].Split(',').Count() < 6)
                        {
                            message = "<strong>One or more columns are missing in CSV.</strong><br/>The required columns orders are like:" +
                                       "<br/>1. UniversalPlayer ID" +
                                       "<br/>2. Host ID - Should be numeric" +
                                       "<br/>3. Assignability - Either 0 or 1" +
                                       "<br/>4. PlayerType ID - Should be numeric" +
                                       "<br/>5. CorpProp - Should be 2 character long" +
                                       "<br/>6. HostStatus - Should be 1 character long";
                        }
                        if (lines[0].Split(',').Count() > 6)
                        {
                            message = "<strong>No. of Columns exceeds in CSV.</strong><br/>The required columns orders are like:" +
                                       "<br/>1. UniversalPlayer ID" +
                                       "<br/>2. Host ID - Should be numeric" +
                                       "<br/>3. Assignability - Either 0 or 1" +
                                       "<br/>4. PlayerType ID - Should be numeric" +
                                       "<br/>5. CorpProp - Should be 2 character long" +
                                       "<br/>6. HostStatus - Should be 1 character long";
                        }
                        if (message == string.Empty)
                        {

                            try
                            {
                                List<HostFileUploadDetailEntity> lstHostFileUploadDetailEntity = lines.Select(t => t.Split(',')).Select(currentLine1 => new HostFileUploadDetailEntity
                                {
                                    UniversalPlayerID = currentLine1[0],
                                    HostID = Convert.ToInt64(currentLine1[1]),
                                    DoNotReassign = Convert.ToString(currentLine1[2]) == "1",
                                    Assignability = Convert.ToInt32(currentLine1[2]),
                                    PlayerType = Convert.ToString(currentLine1[3]),
                                    CorpProp = Convert.ToString(currentLine1[4]),
                                    HostStatus = Convert.ToString(currentLine1[5])
                                }).ToList();
                                hostDetailEntity = lstHostFileUploadDetailEntity;
                                if (lstHostFileUploadDetailEntity.Count(x => x.HostID.ToString().Trim().Length == 0) > 0)
                                    message = "One or More Host ID is not in correct format.<br/>Please Verify the CSV.";
                                if (lstHostFileUploadDetailEntity.Count(x => x.Assignability > 1 || x.Assignability < 0) > 0)
                                    message = "One or More Assignability is not have valid value.<br/>Please Verify the CSV.";
                                if (lstHostFileUploadDetailEntity.Count(x => x.PlayerType.ToString().Length == 0) > 0)
                                    message = "One or More Player Type is not in correct format.<br/>Please Verify the CSV.";
                                if (lstHostFileUploadDetailEntity.Count(x => x.CorpProp.Trim().Length != 2) > 0)
                                    message = "One or More CorpProp is not in correct format.<br/>Please Verify the CSV.";
                                if (lstHostFileUploadDetailEntity.Count(x => x.HostStatus.Trim().Length != 1) > 0)
                                    message = "One or More HostStatus is not in correct format.<br/>Please Verify the CSV.";
                            }
                            catch (Exception ex)
                            {
                                message =
                                    "<strong>Data Conversion Error!</strong><br/>Please verify and validate the CSV.<br/>The required columns orders are like:" +
                                    "<br/>1. UniversalPlayer ID" +
                                    "<br/>2. Host ID - Should be numeric" +
                                    "<br/>3. Assignability - Either 0 or 1" +
                                    "<br/>4. PlayerType ID - Should be numeric" +
                                    "<br/>5. CorpProp - Should be 2 character long" +
                                    "<br/>6. HostStatus - Should be 1 character long";
                                ErrorLoggerDAL.ErrorLog("imgUploadStart_OnClick", "ManageHostProgram", ex.Message);
                            }
                        }

                        #endregion


                        if (message == string.Empty)
                        {
                            UpdateHostPlayerAssignmentMessage("Host assignment in progress.", Color.Green);
                            WCFProgressBar.Visible = true;
                            WCFProgressBar.ProgressBarGuid = Guid.NewGuid().ToString();
                            WCFProgressBar.StartProgressBar();

                            UploadID = _progressBar.StartProcess(Guid.Parse(WCFProgressBar.ProgressBarGuid),
                                 Path.Combine(path, fileName), fileName);
                            _progressBar.ProcessComplete(Guid.Parse(WCFProgressBar.ProgressBarGuid));

                            WCFProgressBar.Visible = true;
                            WCFProgressBar.ProgressBarGuid = Guid.NewGuid().ToString();
                            WCFProgressBar.StartProgressBar();

                            _progressBar.StartReProcess(Guid.Parse(WCFProgressBar.ProgressBarGuid), UploadID, StaticGlobalValues._source, Convert.ToInt64(Session["DefaultProp"]), _objGetSessionInfo.LoginName, null, _objGroupPermission.DAPOVERRIDE);

                            if (!hostDetailEntity.IsNullOrEmpty())
                            {
                                List<string> cachingKeys = hostDetailEntity
                                  .Select(row => row.UniversalPlayerID + "-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo)
                                  .ToList();

                                InvalidateCache(cachingKeys);
                            }

                        }
                        else
                        {
                            errorMsg.Text = message;
                            string method = string.Format(GlobalConstants.ERROR_MODAL, GlobalConstants.HOST_BULK_UPLOAD_HEADER, message);
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.HOST_BULK_UPLOAD_HEADER, method, true);

                        }
                    }
                    else
                    {
                        lblMessage.Text = INVALID_FILE_FORMAT;
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ErrorPopup", "ShowErrorPopup('" + GlobalConstants.HOST_BULK_UPLOAD_HEADER + "');", true);
                    }
                }
                else
                {

                    lblMessage.Text = INVALID_FILE_FORMAT;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ErrorPopup", "ShowErrorPopup('" + GlobalConstants.HOST_BULK_UPLOAD_HEADER + "');", true);


                }
                #endregion
            }
            #endregion
            #region Pre-Existed Upload
            else
            {
                UpdateHostPlayerAssignmentMessage("Host assignment in progress.", Color.Green);
                UploadID = Convert.ToInt64(ddlPreviousAssignments.SelectedValue);
                WCFProgressBar.Visible = true;
                WCFProgressBar.ProgressBarGuid = Guid.NewGuid().ToString();
                WCFProgressBar.StartProgressBar();

                _progressBar.StartReProcess(Guid.Parse(WCFProgressBar.ProgressBarGuid), UploadID, StaticGlobalValues._source, Convert.ToInt64(Session["DefaultProp"]), _objGetSessionInfo.LoginName, null, _objGroupPermission.DAPOVERRIDE);
                rdbProcessOld.Checked = true;
                imgUploadStart.Text = "Reprocess";
            }
            #endregion
            _UploadID = UploadID;
            ScriptManager.RegisterStartupScript(Page, GetType(), "",
                        "ShowHideUploadFeature('" + (rdbProcessNew.Checked ? "rdbProcessNew" : "none") + "');", true);
        }

        private void UpdateHostPlayerAssignmentMessage(string msg, Color foreColor)
        {
            lblHostUpload.Text = msg;
            lblHostUpload.ForeColor = foreColor;
            string method = string.Format(GlobalConstants.ERROR_MODAL, GlobalConstants.HOST_BULK_UPLOAD_HEADER, msg);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalConstants.HOST_BULK_UPLOAD_HEADER, method, true);
        }

        private long _UploadID
        {
            get
            {
                return (ViewState["_UploadID"] != null) ? Convert.ToInt64(ViewState["_UploadID"]) : 0;
            }
            set
            {
                ViewState["_UploadID"] = value;
            }
        }

        void WCFProgressBar_OnCompleted(ATI.Loyalty.WebApp.PBServerControl.LoyaltyProgressBar loyaltyProgressBar, Guid progressBarGuid)
        {
            if (_UploadID > 0)
            {
                UpdateHostPlayerAssignmentMessage(string.Empty, Color.Green);
                GetUploadAssignmentById(_UploadID);
                WCFProgressBar.Visible = false;
                _UploadID = 0;
                GetUploadAssignmentAll();
                ScriptManager.RegisterStartupScript(Page, GetType(), "",
                        "ShowHideUploadFeature('" + (rdbProcessNew.Checked ? "rdbProcessNew" : "none") + "');", true);
            }
        }

        protected void imgUploadReset_OnClick(object sender, EventArgs e)
        {
            rdbProcessOld.Checked = false;
            rdbProcessNew.Checked = true;
            grdUploadAssignmnetHistory.Visible = false;
            ScriptManager.RegisterStartupScript(Page, GetType(), "", "ShowHideUploadFeature('rdbProcessNew');", true);
        }
        #endregion

        #region Upload Primary Host List

        protected void btnUploadPrimary_OnClick(object sender, EventArgs e)
        {
            ResetUploadPrimaryControls();
            string strExtension = string.Empty;
            if (fileUploadPrimary.PostedFile != null && fileUploadPrimary.PostedFile.ContentLength > 0)
            {
                strExtension = Path.GetExtension(fileUploadPrimary.PostedFile.FileName);
                var message = new StringBuilder();
                if (strExtension == ".xls" || strExtension == ".xlsx")
                {
                    string path = Server.MapPath(@"Uploads");
                    string actualFileName = Path.GetFileName(fileUploadPrimary.PostedFile.FileName);
                    string saveFileName = Guid.NewGuid().ToString();
                    string completeFilePath = Path.Combine(path, saveFileName + strExtension);
                    fileUploadPrimary.SaveAs(completeFilePath);
                    DataSet dsFileContent = ExcelAsDataSet(completeFilePath);
                    File.Delete(completeFilePath);

                    #region Validate Uploaded document
                    if (dsFileContent == null || dsFileContent.Tables.Count == 0 || dsFileContent.Tables[0] == null || dsFileContent.Tables[0].Rows.Count == 0)
                    {
                        message.Append(INVALID_UPLOADED_FILE);
                    }
                    else if (dsFileContent.Tables[0].Columns.Count != 4)
                    {
                        message.Append(NUMBER_OF_COLUMNS_ARE_INVALID);
                    }
                    else if (dsFileContent.Tables[0].Columns[0].ColumnName.Trim().ToUpper() != "UNIVERSALPLAYERID")
                    {
                        message.Append(UNIVERSALPLAYERID_MISSING);
                    }
                    else if (dsFileContent.Tables[0].Columns[1].ColumnName.Trim().ToUpper() != "HOSTID")
                    {
                        message.Append(HOSTID_MISSING);
                    }
                    else if (dsFileContent.Tables[0].Columns[2].ColumnName.Trim().ToUpper() != "CORPPROP")
                    {
                        message.Append(CORPPROP_MISSING);
                    }
                    else if (dsFileContent.Tables[0].Columns[3].ColumnName.Trim().ToUpper() != "PRIMARYSTATUS")
                    {
                        message.Append(PRIMARYSTATUS_MISSING);
                    }
                    else
                    {
                        var dvFileContent = new DataView(dsFileContent.Tables[0]);
                        dvFileContent.RowFilter = "LEN(Trim(UniversalPlayerId)) > 11";
                        if (dvFileContent.Count > 0)
                        {
                            message.Append(UNIVERSALPLAYERID_NOT_IN_CORRECT_FORMAT);
                        }
                        dvFileContent.RowFilter = "LEN(CorpProp) <> 2";
                        if (dvFileContent.Count > 0)
                        {
                            message.Append(((message.Length > 0) ? "<br/>" : "") + CORPPROP_NOT_IN_CORRECT_FORMAT);
                        }
                        dvFileContent.RowFilter = "LEN(PrimaryStatus) <> 1";
                        if (dvFileContent.Count > 0)
                        {
                            message.Append(((message.Length > 0) ? "<br/>" : "") + PRIMARYSTATUS_NOT_IN_CORRECT_FORMAT);
                        }
                        dvFileContent.RowFilter = " PrimaryStatus  NOT IN ('A','R')";
                        if (dvFileContent.Count > 0)
                        {
                            message.Append(((message.Length > 0) ? "<br/>" : "") + PRIMARYSTATUS_VALIDATION_TYPE);
                        }

                        var duplicateRecords = from dr in dsFileContent.Tables[0].AsEnumerable()
                                               group dr by new
                                               {
                                                   UniversalPlayerId = dr.Field<string>("UniversalPlayerId"),
                                                   HostId = dr.Field<string>("HostId"),
                                                   CorpProp = dr.Field<string>("CorpProp")
                                               } into g
                                               where g.Count() > 1
                                               select g;
                        if (duplicateRecords.FirstOrDefault() != null)
                        {
                            message.Append(((message.Length > 0) ? "<br/>" : "") + RECORDS_WITH_SAME_DATA);
                        }
                    }

                    #endregion

                    if (message.Length == 0)
                    {
                        DataTable dtPrimaryHosts = dsFileContent.Tables[0];
                        long? sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                        bool IsDapOverride = _objGroupPermission.DAPOVERRIDE;
                        DataSet ds = _hostPlayerDAL.PlayerHostDetailBulkPrimaryUpdate(_objGetSessionInfo.LoginName, sourcePropertyID, actualFileName, IsDapOverride, dtPrimaryHosts);
                        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                        {
                            grdUploadPrimaryHostHistory.DataSource = ds.Tables[0];
                            grdUploadPrimaryHostHistory.DataBind();
                            grdUploadPrimaryHostHistory.Visible = true;
                            if (Convert.ToInt32(ds.Tables[0].Rows[0]["Failed"]) > 0)
                            {
                                lblPrimaryHostUpload.Text = string.Format(ERROR_PROCESSED_MESSAGE, ds.Tables[0].Rows[0]["Processed"].ToString());
                                lblPrimaryHostUpload.ForeColor = Color.Red;
                                DataSet dsErrors = _hostPlayerDAL.GetHostUploadErrorsByUploadId(Convert.ToInt64(ds.Tables[0].Rows[0]["ID"]));
                                if (dsErrors != null && dsErrors.Tables.Count > 0 && dsErrors.Tables[0] != null && dsErrors.Tables[0].Rows.Count > 0)
                                {
                                    grdPrimaryHostErrors.DataSource = dsErrors.Tables[0];
                                    grdPrimaryHostErrors.DataBind();
                                    divPrimaryHostErrors.Visible = true;
                                }
                            }
                            else
                            {
                                lblPrimaryHostUpload.Text = SUCCESS_PROCESSED_MESSAGE;
                                lblPrimaryHostUpload.ForeColor = Color.Green;

                                if (dtPrimaryHosts != null && dtPrimaryHosts.Rows?.Count > 0)
                                {
                                    List<string> cachingKeys = dtPrimaryHosts.AsEnumerable()
                                      .Select(row => row.Field<string>("UniversalPlayerId")+"-" + ATI.Loyalty.Models.Constants.CacheKey.PlayerInfo)
                                      .ToList();
                                    
                                    InvalidateCache(cachingKeys);
                                }
                            }
                        }
                        else
                        {
                            lblPrimaryHostUpload.Text = ERROR_FILE_UPLOAD;
                            lblPrimaryHostUpload.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        message.Append("<br/>" + VERIFY_THE_UPLOADED_FILE);
                        lblMessage.Text = message.ToString();
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ErrorPopup", "ShowErrorPopup('" + UPLOAD_PRIMARY_HOST + "');", true);
                    }
                }
                else
                {
                    lblMessage.Text = ONLY_UPLOAD_XLS_OR_XLSX_FILE;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ErrorPopup", "ShowErrorPopup('" + UPLOAD_PRIMARY_HOST + "');", true);
                }
            }
            else
            {
                lblMessage.Text = PLEASE_SELECT_FILE;
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ErrorPopup", "ShowErrorPopup('" + UPLOAD_PRIMARY_HOST + "');", true);
            }
        }

        protected void btnResetPrimary_OnClick(object sender, EventArgs e)
        {
            ResetUploadPrimaryControls();
        }

        private DataSet ExcelAsDataSet(string fileName)
        {
            Excel.IExcelDataReader excelReader = null;
            if (fileName.ToLower().EndsWith(".xls"))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (fileName.ToLower().EndsWith(".xlsx"))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            DataSet result = null;

            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
            }

            if (result != null)
            {

                foreach (DataTable table in result.Tables)
                {
                    foreach (DataRow row in table.Rows)
                    {
                        if (string.IsNullOrEmpty(row.ItemArray[0].ToString()))
                        {
                            row.Delete();
                        }
                    }
                }

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    result.Tables[i].AcceptChanges();
                }
            }
            return result;
        }

        private void ResetUploadPrimaryControls()
        {
            lblPrimaryHostUpload.Text = "";
            grdUploadPrimaryHostHistory.DataSource = null;
            grdUploadPrimaryHostHistory.DataBind();
            grdUploadPrimaryHostHistory.Visible = false;
            grdPrimaryHostErrors.DataSource = null;
            grdPrimaryHostErrors.DataBind();
            divPrimaryHostErrors.Visible = false;
        }

        #endregion

        #region Comp
        void DisplayComp(long playerid)
        {
            List<AutoAssign> lstOutlet = _playerHostDAL.getAllAutoAssign(playerid);
            List<AutoAssign> lstGrantedOutlets = lstOutlet.Where(p => p.ID1 != 0).ToList<AutoAssign>();
            List<AutoAssign> lstNotGrantedOutlets = lstOutlet.Where(p => p.ID1 == 0).ToList<AutoAssign>();

            lstOtltsgranted.DataSource = lstGrantedOutlets;
            lstOtltsgranted.DataTextField = "Name";
            lstOtltsgranted.DataValueField = "ID";
            lstOtltsgranted.DataBind();

            lstOtltsNongranted.DataSource = lstNotGrantedOutlets;
            lstOtltsNongranted.DataTextField = "Name";
            lstOtltsNongranted.DataValueField = "ID";
            lstOtltsNongranted.DataBind();

            FilterOutlets();
        }

        private void FilterOutlets()
        {
            lstOtltsNongranted1.Items.Clear();
            foreach (ListItem item in lstOtltsNongranted.Items)
            {
                if (item.Text.ToUpper().Contains(txtFilter1.Text.ToUpper()))
                    lstOtltsNongranted1.Items.Add(item);

            }
            lstOtltsgranted1.Items.Clear();
            foreach (ListItem item in lstOtltsgranted.Items)
            {
                if (item.Text.ToUpper().Contains(txtFilter2.Text.ToUpper()))
                    lstOtltsgranted1.Items.Add(item);
            }
        }
        protected void btnFilter1_Click(object sender, EventArgs e)
        {
            FilterOutlets();
        }

        protected void btnFilter2_Click(object sender, EventArgs e)
        {
            FilterOutlets();
        }
        private void SaveComp()
        {
            string strOutletsGroup = "";

            for (int i = lstOtltsgranted.Items.Count - 1; i >= 0; i--)
            {
                strOutletsGroup = strOutletsGroup + lstOtltsgranted.Items[i].Value.ToString() + ",";
            }

            if (strOutletsGroup != "")
            {
                strOutletsGroup = strOutletsGroup.Substring(0, strOutletsGroup.Length - 1);
            }
            AccessControlManager objAccessControlManager = new AccessControlManager();
            _playerHostDAL.CreateAutoAssign(Convert.ToInt64(hidPlayerID.Value), strOutletsGroup, _objGetSessionInfo.LoginName);
            //set the button visibility false
        }
        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            MoveOutlet(true);
            FilterOutlets();
        }
        protected void Btnremove_Click(object sender, EventArgs e)
        {
            MoveOutlet(false);
            FilterOutlets();
        }
        protected void BtnAddall_Click(object sender, EventArgs e)
        {
            MoveALLOutlet(true);
            FilterOutlets();
        }
        protected void BtnRemoveall_Click(object sender, EventArgs e)
        {
            MoveALLOutlet(false);
            FilterOutlets();
        }
        private void MoveOutlet(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstOtltsNongranted1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstOtltsNongranted1.Items[i].Selected)
                        {
                            lstOtltsgranted.Items.Add(lstOtltsNongranted1.Items[i]);
                            lstOtltsgranted.ClearSelection();
                            lstOtltsNongranted.Items.Remove(lstOtltsNongranted1.Items[i]);
                        }
                    }
                }

                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstOtltsgranted1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstOtltsgranted1.Items[i].Selected)
                        {
                            lstOtltsNongranted.Items.Add(lstOtltsgranted1.Items[i]);
                            lstOtltsNongranted.ClearSelection();
                            lstOtltsgranted.Items.Remove(lstOtltsgranted1.Items[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveOutlet", "CompingGroupPermission", ex.Message);

            }
            FilterOutlets();
        }
        private void MoveALLOutlet(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = lstOtltsNongranted1.Items.Count - 1; i >= 0; i--)
                    {
                        lstOtltsgranted.Items.Add(lstOtltsNongranted1.Items[i]);
                        lstOtltsgranted.ClearSelection();
                        lstOtltsNongranted.Items.Remove(lstOtltsNongranted1.Items[i]);

                    }

                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstOtltsgranted1.Items.Count - 1; i >= 0; i--)
                    {
                        lstOtltsNongranted.Items.Add(lstOtltsgranted1.Items[i]);
                        lstOtltsNongranted.ClearSelection();
                        lstOtltsgranted.Items.Remove(lstOtltsgranted1.Items[i]);
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveALLOutlet", "CompingGroupPermission", ex.Message);

            }
            FilterOutlets();
        }
        #endregion        

        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        protected void ddlPreviousAssignments_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidPrevAssignedHostUploadID.Value = ddlPreviousAssignments.SelectedValue;
        }

        private void InvalidateCache(List<string> cacheKey)
        {
            //Invalidating Cache          
            try
            {
                CachingHelper.InvalidatePlayerInfoCache(cacheKey);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog($"Invalidating cache - SyncPlayer for key {string.Join(",", cacheKey)}", GetType().Name, ex.Message);
            }
        }
    }
}