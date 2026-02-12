using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.DAL;
using Entity;
using Infragistics.Web.UI.GridControls;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.CommonBase;
using System.Net;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class EVTManageEventsEdit : BasePage
    {
        #region " Private Variables"
        private GroupPermissionInfo _groupPermission = null;
        private SessionInfo _objSessionInfo;
        readonly EventManagementDal _objDal = new EventManagementDal();
        readonly NewMasterEvent _objEntity = new NewMasterEvent();

        #endregion

        #region " Public Variables"
        public TextBox RdMasterEvent { get { return txtRdMasterEvent; } }
        public ucEventBlock BlockControl { get { return ucEventBlock; } }
        public long MasterEventId
        {
            get { return (long)ViewState["MasterEventId"]; }
            set { ViewState["MasterEventId"] = value; }
        }
        public long EventBlockID
        {
            get { return (long)ViewState["EventBlockID"]; }
            set { ViewState["EventBlockID"] = value; }
        }

        public long OfferSearchId
        {
            get
            {
                if (ViewState["OfferSearchID"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["OfferSearchID"])))
                    return (long)ViewState["OfferSearchID"];
                else
                    return 0;
            }
            set { ViewState["OfferSearchID"] = value; }
        }

        public DataSet DsEventSchedule
        {
            get { return ViewState["dsEventSchedule"] != null ? (DataSet)ViewState["dsEventSchedule"] : new DataSet(); }
            set { ViewState["dsEventSchedule"] = value; }
        }

        public byte[] ImgPhoto
        {
            get { return (byte[])ViewState["ImgPhoto"]; }
            set { ViewState["ImgPhoto"] = value; }
        }
        #endregion

        #region " Page Load"
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] != null)
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (Session["GROUPPERMISSIONS"] != null)
                    _groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                if (_groupPermission == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                btnSave.Enabled = _groupPermission.EBM_MASTEREVENTEDIT;

                if (!IsPostBack)
                {
                    MasterEventId = 0;
                    btnEventPhotos.Enabled = false;
                    btnAddSchedule.Enabled = false;
                    divHiraricalGrid.Visible = false;
                    PopulateEventStatus();
                    if (Request.QueryString["MasterEventId"] != null)
                    {
                        MasterEventId = Convert.ToInt64(Request.QueryString["MasterEventId"]);
                        divHiraricalGrid.Visible = true;
                        btnEventPhotos.Enabled = _groupPermission.EBM_EVENTPHOTOSTABVIEW;
                        btnAddSchedule.Enabled = _groupPermission.EBM_EVENTSCHEDULEEDIT;
                        lblHeader.Text = Localize("lblHeaderTxt");
                    }
                    hdnActiveFilter.Value = ActiveFilter.Active.ToString();
                    ApplyListBoxFilter();
                    BindData();
                }
                if (IsPostBack)
                {
                    BindEventScheduleDataGrid(DsEventSchedule);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "EVTManageEventsEdit", ex.ToString());
            }
        }

        private void ClearControls()
        {
            txtName.Text = "";
            chkActive.Checked = false;
            txtDescription.Text = "";
            flUpload.Attributes.Clear();
            ImagePreview.ImageUrl = "";
        }

        #region Custom Methods
        private void BindData()
        {
            try
            {
                if (MasterEventId > 0)
                {
                    var dsMasterEventDetails = _objDal.GetMasterEventDetailsByMasterEventId(MasterEventId, 0);
                    if (dsMasterEventDetails != null && dsMasterEventDetails.Tables[0].Rows.Count > 0)
                    {
                        txtEventName.Text =
                            Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventName"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventName"]
                                : string.Empty);
                        OfferSearchId =
                            Convert.ToInt64(dsMasterEventDetails.Tables[0].Rows[0]["OfferID"] != DBNull.Value
                            ? dsMasterEventDetails.Tables[0].Rows[0]["OfferID"]
                            : 0);

                        txtMasterEventStartDate.Text = dsMasterEventDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : DateTime.ParseExact(
                                String.Format("{0:MM-dd-yyyy}", dsMasterEventDetails.Tables[0].Rows[0]["StartDate"]),
                                "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");

                        txtMasterEventEndDate.Text = dsMasterEventDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value
                            ? string.Empty
                            : DateTime.ParseExact(
                                String.Format("{0:MM-dd-yyyy}", dsMasterEventDetails.Tables[0].Rows[0]["EndDate"]),
                                "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");
                        txtEventDesc.Text =
                            Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventDesc"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventDesc"]
                                : string.Empty);
                        txtMasterEventCode.Text =
                            Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventCode"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventCode"]
                                : string.Empty);

                        var EventStatusID = Convert.ToInt32(dsMasterEventDetails.Tables[0].Rows[0]["EventStatusID"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["EventStatusID"]
                                : 0);

                        if (EventStatusID == 4)
                            PopulateEventStatus(false);

                        ddlStatus.SelectedValue = EventStatusID.ToString();


                        txtRdMasterEvent.Text =
                                Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferName"] != DBNull.Value
                                    ? dsMasterEventDetails.Tables[0].Rows[0]["OfferName"]
                                    : string.Empty);

                        string offerLevelId =
                            Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferLevelID"] != DBNull.Value
                                ? dsMasterEventDetails.Tables[0].Rows[0]["OfferLevelID"]
                                : 0);
                        if (offerLevelId == "1")
                        {
                            rdMasterEvent.Checked = true;
                            rdNone.Checked = false;
                            btnAddOffer.Enabled = true;
                        }
                        if (offerLevelId == "2")
                        {
                            rdEventSchedule.Checked = true;
                            rdNone.Checked = false;
                        }
                        if (offerLevelId == "3")
                        {
                            rdBlock.Checked = true;
                            rdNone.Checked = false;
                        }
                        if (EventStatusID == 2)
                        {
                            btnAddOffer.Enabled = false;
                        }
                    }
                    if (dsMasterEventDetails != null)
                    {
                        var ds1 = new DataSet();
                        DataTable dt1 = dsMasterEventDetails.Tables[1].Copy();
                        DataTable dt2 = dsMasterEventDetails.Tables[2].Copy();
                        ds1.Tables.Add(dt1);
                        ds1.Tables.Add(dt2);
                        BindEventScheduleDataGrid(ds1);
                    }
                }
                else
                    txtMasterEventCode.Text = DateTime.Now.ToString().GetHashCode().ToString("x").ToUpper();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "EVTManageEventsEdit", ex.ToString());
            }
        }

        private void BindEventScheduleDataGrid(DataSet ds)
        {
            try
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    DsEventSchedule = ds.Copy();
                    var dRelation = new DataRelation("ParentChild", ds.Tables[0].Columns["EventScheduleID"],
                        ds.Tables[1].Columns["EventScheduleID"]);
                    ds.Relations.Add(dRelation);
                    ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["EventScheduleID"] };

                    if (ds.Tables[0] != null)
                    {
                        ds.Tables[0].Columns.Add(new DataColumn("FieldVisibility", typeof(bool)));
                        ds.Tables[0].Columns.Add(new DataColumn("FieldVisibilityLabel", typeof(bool)));
                        if (!_groupPermission.EBM_EVENTSCHEDULEVIEW)
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                row["FieldVisibility"] = "false";
                                row["FieldVisibilityLabel"] = "true";
                            }
                        }
                        else
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                row["FieldVisibility"] = "true";
                                row["FieldVisibilityLabel"] = "false";
                            }
                        }
                    }
                    if (ds.Tables[1] != null)
                    {
                        ds.Tables[1].Columns.Add(new DataColumn("FieldVisibilityEvent", typeof(bool)));
                        if (!_groupPermission.EBM_DELETEBLOCK)
                        {
                            foreach (DataRow row in ds.Tables[1].Rows)
                            {
                                row["FieldVisibilityEvent"] = "false";
                            }
                        }
                        else
                        {
                            foreach (DataRow row in ds.Tables[1].Rows)
                            {
                                row["FieldVisibilityEvent"] = "true";
                            }
                        }
                    }
                    whdgEventScheduleGrid.DataSource = ds;
                    whdgEventScheduleGrid.DataBind();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindEventScheduleDataGrid", "EVTManageEventsEdit", ex.ToString());
            }
        }

        private void PopulateEventStatus(bool removeExpired = true)
        {
            var ds = _objDal.GetStatus();
            ddlStatus.DataSource = ds.Tables[0];
            ddlStatus.DataTextField = "EventStatus";
            ddlStatus.DataValueField = "EventStatusID";
            ddlStatus.DataBind();
            if (removeExpired)
            {
                ListItem itemToRemove = ddlStatus.Items.FindByText("Expired");
                ddlStatus.Items.Remove(itemToRemove);
            }
        }

        private bool Validation()
        {
            if (FormValidator.IsRequired(txtEventName, lblMessage, Localize("MasterNameReqMsg"))) return false;
            if (FormValidator.IsRequired(txtMasterEventStartDate, lblMessage, Localize("StartDateReqMsg"))) return false;
            if (FormValidator.IsRequired(txtMasterEventEndDate, lblMessage, Localize("EndDateReqMsg"))) return false;
            if (FormValidator.IsDropdownSelected(ddlStatus, lblMessage, Localize("StatusReqMsg"))) return false;
            if (FormValidator.IsValidDateTime(txtMasterEventStartDate.Text, lblMessage, Localize("StartDateReqMsg"))) return false;
            if (FormValidator.IsValidDateTime(txtMasterEventEndDate.Text, lblMessage, Localize("EndDateReqMsg"))) return false;
            if (!FormValidator.ValidToFromDateValidate(txtMasterEventEndDate.Text, txtMasterEventStartDate.Text, lblMessage, Localize("EndDateReqMsg"))) return false;
            if (rdMasterEvent.Checked && OfferSearchId == 0)
            {
                lblMessage.Text = Localize("OfferReqTxt");
                return false;
            }
            return true;
        }
        #endregion
        #endregion

        #region " Control Events"
        public void btnAddOffer_Click(object sender, EventArgs e)
        {
            try
            {
                if (sender == null)
                {
                    ucEventOfferSearch.Contorl = Localize("UcBlock");
                }
                else
                {
                    ucEventOfferSearch.Contorl = Localize("UcManageEvent");
                }

                lblMessage.Text = "";
                ucEventOfferSearch.ResetControl();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "OfferSearchPopUp", "OfferSearchPopUp('Update Status');", true);
                updPnlOfferSearch.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddOffer_Click", "EVTManageEventsEdit", ex.ToString());
            }
        }

        protected void imgbtnAddEventBlock_OnCommand(object sender, CommandEventArgs e)
        {
            try
            {
                string[] args = e.CommandArgument.ToString().Split('|');
                int eventId = int.Parse(args[0]);
                int eventScheduleId = int.Parse(args[1]);
                if (_groupPermission.EBM_EVENTBLOCKEDIT)
                {
                    ucEventBlock.EventScheduleId = eventScheduleId;
                    ucEventBlock.EventId = eventId;
                    ucEventBlock.BlockMasterEventID = MasterEventId;
                    ucEventBlock.ResetControlls();
                    ucEventBlock.BindEventScheduleByEventID();
                    ucEventBlock.BindBucketToCharge();
                    string header = "Event Block - New";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchEventManagePopUp", "LaunchEventManagePopUp('" + header + "');", true);
                    pnlManageCompRedeemModalPopup.Update();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("imgbtnAddEventBlock_OnCommand", "EVTManageEventsEdit", ex.ToString());
            }


        }

        protected void btnEventPhotos_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("EVTManageEventsPhoto.aspx?MasterEventId=" + Convert.ToString(MasterEventId), false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEventPhotos_Click", "EVTManageEventsEdit", ex.ToString());
            }
        }

        protected void btnAddSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("EVTEventScheduleAdd.aspx?MasterEventId=" + Convert.ToString(MasterEventId), false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddSchedule_Click", "EVTManageEventsEdit", ex.ToString());
            }
        }

        protected void btnPhotoCancel_Click(object sender, EventArgs e)
        {
            try
            {
                ClearControls();
                EnableDisableControls(false);
                wdwEventPhotos.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPhotoCancel_Click", "EVTManageEventsEdit", ex.ToString());
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Validation())
                {
                    if (rdMasterEvent.Checked != true)
                    {
                        RdMasterEvent.Text = "";
                        if (ViewState["OfferSearchID"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(ViewState["OfferSearchID"])))
                        {
                            ViewState["OfferSearchID"] = "";
                        }
                    }
                    var dt = new DataTable();
                    var ds1 = _objDal.GetOfferlevel();
                    if (ds1 != null && ds1.Tables[0] != null)
                        dt = ds1.Tables[0];
                    _objEntity.MasterEventName = txtEventName.Text;
                    _objEntity.MasterEventCode = txtMasterEventCode.Text;
                    _objEntity.EventStatusID = Convert.ToInt32(ddlStatus.SelectedValue);
                    _objEntity.MasterEventDesc = txtEventDesc.Text;
                    _objEntity.StartDate = Convert.ToDateTime(txtMasterEventStartDate.Text);
                    _objEntity.EndDate = Convert.ToDateTime(txtMasterEventEndDate.Text).AddHours(23).AddMinutes(59).AddSeconds(59);
                    _objEntity.CreatedBy = _objSessionInfo.LoginName;
                    _objEntity.UpdatedBy = _objSessionInfo.LoginName;
                    _objEntity.Active = true;

                    if (OfferSearchId > 0 && rdMasterEvent.Checked)
                        _objEntity.OfferID = OfferSearchId;

                    #region Get Offer Level ID
                    if (rdMasterEvent.Checked)
                    {
                        foreach (DataRow row in dt.Rows.Cast<DataRow>().Where(row => row["OfferLevel"].ToString().Equals(Localize("OfferlevelMasterEvent"), StringComparison.InvariantCultureIgnoreCase)))
                        {
                            _objEntity.OfferLevelID = int.Parse(row["OfferLevelID"].ToString());
                        }
                    }
                    else if (rdEventSchedule.Checked)
                    {
                        foreach (DataRow row in dt.Rows.Cast<DataRow>().Where(row => row["OfferLevel"].ToString().Equals(Localize("OfferlevelEventSchedule"), StringComparison.InvariantCultureIgnoreCase)))
                        {
                            _objEntity.OfferLevelID = int.Parse(row["OfferLevelID"].ToString());
                        }
                    }
                    else if (rdBlock.Checked)
                    {
                        foreach (DataRow row in dt.Rows.Cast<DataRow>().Where(row => row["OfferLevel"].ToString().Equals(Localize("OfferlevelBlock"), StringComparison.InvariantCultureIgnoreCase)))
                        {
                            _objEntity.OfferLevelID = int.Parse(row["OfferLevelID"].ToString());
                        }
                    }
                    #endregion

                    _objEntity.MasterEventID = MasterEventId;
                    if (MasterEventId > 0)
                    {
                        MasterEventId = _objDal.UpdateMasterEventDetails(_objEntity);
                        if (MasterEventId == -1)
                        {
                            lblMessage.Text = Localize("EventNameExistMsg");
                            MasterEventId = _objEntity.MasterEventID;
                        }
                        else
                        {
                            lblMessage.Text = Localize("MasterEventSuccessMsg");
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                            btnEventPhotos.Enabled = _groupPermission.EBM_EVENTPHOTOSTABVIEW;
                            btnAddSchedule.Enabled = _groupPermission.EBM_EVENTSCHEDULEEDIT;
                        }
                    }
                    else
                    {
                        MasterEventId = _objDal.InsertMasterEventDetails(_objEntity);
                        lblMessage.Text = Localize("MasterEventSuccessMsg");
                        if (MasterEventId > 0) { lblMessage.ForeColor = System.Drawing.Color.Green; }

                        if (MasterEventId == -1)
                        {
                            lblMessage.Text = Localize("EventNameExistMsg");
                        }
                        else
                        {
                            btnEventPhotos.Enabled = _groupPermission.EBM_EVENTPHOTOSTABVIEW;
                            btnAddSchedule.Enabled = _groupPermission.EBM_EVENTSCHEDULEEDIT;
                            divHiraricalGrid.Visible = true;
                            BindData();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "EVTManageEventsEdit", ex.ToString());
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnRedirectionEnabled.Value == "1")
                    Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + MasterEventId, false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "ManageCampaignEdit", ex.ToString());
            }
        }

        protected void lnkBlockName_Command(object sender, CommandEventArgs e)
        {
            try
            {
                if (!_groupPermission.EBM_EVENTBLOCKVIEW)
                {
                    string Msg = Localize("UserPermissionMsg");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("MasterEventPopUpText"), "alert('" + Msg + "','" + Localize("MasterEventPopUpText") + "' );", true);
                    return;
                }
                Response.Redirect("EVTViewBlock.aspx?EventScheduleBlockID=" + e.CommandArgument.ToString() + "&MasterEventId=" + MasterEventId, false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkBlockName_Command", "ManageCampaignEdit", ex.ToString());
            }
        }

        protected void lnkEventName_Command(object sender, CommandEventArgs e)
        {
            try
            {
                var vals = e.CommandArgument.ToString().Split(';');
                if (vals != null)
                {
                    if (vals[1] == Localize("YesText"))
                    {
                        Response.Redirect("EVTManageEventSchedule.aspx?EventScheduleID=" + vals[0] + "&EventID=" + vals[2] + "&MasterEventID=" + MasterEventId, false);
                    }
                    else
                    {
                        Response.Redirect("EVTManageOnetimeSchedule.aspx?EventScheduleID=" + vals[0] + "&EventID=" + vals[2] + "&MasterEventID=" + MasterEventId, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkEventName_Command", "ManageCampaignEdit", ex.ToString());
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("EVTManageEvents.aspx", false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "ManageCampaignEdit", ex.ToString());
            }
        }

        protected void btnOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                wdwOpenFile.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

                imgOpenFile.ImageUrl = Localize("ImageUrlPath") + Convert.ToBase64String(ImgPhoto, 0, ImgPhoto.Length);


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOpenFile_Click", "EVTManageEventsEdit", ex.ToString());
            }
        }

        protected void whdgEventScheduleGrid_CellSelectionChanged(object sender, Infragistics.Web.UI.GridControls.SelectedCellEventArgs e)
        {
            try
            {
                if ((e.CurrentSelectedCells.Count > 0) && (e.CurrentSelectedCells[0].Column.Key == Localize("ColumnNameEditItem")) && (_groupPermission.EBM_EVENTBLOCKEDIT))
                {
                    HiddenField hdnEvenID = e.CurrentSelectedCells[0].Row.Items[8].FindControl("hdnEvenID") as HiddenField;
                    ucEventBlock.EventScheduleId = 0;
                    ucEventBlock.EventId = Convert.ToInt64(hdnEvenID.Value);
                    ucEventBlock.BlockMasterEventID = MasterEventId;
                    ucEventBlock.ResetControlls();
                    ucEventBlock.BindEventScheduleByEventID();
                }
                else if (_groupPermission.EBM_DELETEBLOCK)
                {
                    if (e.CurrentSelectedCells.Count > 0)
                    {
                        if (e.CurrentSelectedCells[0].Column.Key == Localize("ColumnNameEventName"))
                        {
                            HiddenField hdnRecur = e.CurrentSelectedCells[0].Row.Items[8].FindControl("hdnRecur") as HiddenField;
                            HiddenField hdnEventScheduleID = e.CurrentSelectedCells[0].Row.Items[8].FindControl("hdnEventScheduleID") as HiddenField;
                            HiddenField hdnEvenID = e.CurrentSelectedCells[0].Row.Items[8].FindControl("hdnEvenID") as HiddenField;
                            if ((hdnRecur.Value != "") && (hdnRecur.Value == Localize("YesText")))
                            {
                                Response.Redirect("EVTManageEventSchedule.aspx?EventScheduleID=" + hdnEventScheduleID.Value + "&EventID=" + hdnEvenID.Value + "&MasterEventID=" + MasterEventId, false);
                            }
                            else
                            {
                                Response.Redirect("EVTManageOnetimeSchedule.aspx?EventScheduleID=" + hdnEventScheduleID.Value + "&EventID=" + hdnEvenID.Value + "&MasterEventID=" + MasterEventId, false);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lnkEventName_Command", "ManageCampaignEdit", ex.ToString());
            }
        }

        protected void whdgEventScheduleGrid_InitializeRow(object sender, Infragistics.Web.UI.GridControls.RowEventArgs e)
        {
            e.Row.Items[1].Column.CssClass = Localize("Cssclasslinkcolor");

        }

        #endregion

        #region " Master Event Photo"
        #region Custom Methods
        public bool ValidatePhotosControls()
        {
            bool res = false;
            string message = string.Empty;
            lblPhotoErrorMsg.Text = "";
            if (string.IsNullOrEmpty(txtName.Text))
            {
                message = Localize("ValidatePhotoNameMsg");
                res = true;
            }
            if (!flUpload.HasFile && ImagePreview.ImageUrl == "")
            {
                if (message.Length > 0)
                {
                    message = message.Replace(Localize("ValidatePhotoNameMsg"), Localize("ValidatePhotoNameAndMsg"));
                }
                message += Localize("ValidatePhotoImageMsg");
                res = true;
            }
            lblPhotoErrorMsg.Text = message + Localize("RequiredMsg");
            lblPhotoErrorMsg.Visible = true;
            return res;
        }
        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            txtDescription.Enabled = isControlEnabled;
            flUpload.Enabled = isControlEnabled;
            btnOpenFile.Enabled = isControlEnabled;
            btnPhotoCancel.Enabled = isControlEnabled;
            ImagePreview.Enabled = isControlEnabled;
            if (_groupPermission.EBM_EVENTPHOTOSTABEDIT)
            {
                btnPhotoSave.Enabled = isControlEnabled;
            }
            else
            {
                btnPhotoSave.Enabled = false;
            }
        }

        private void PopulateEventPhotoDetails(EVTEventPhoto eventPhoto)
        {
            txtName.Text = eventPhoto.PhotoName;
            txtDescription.Text = eventPhoto.PhotoDescription;
            string base64String = Convert.ToBase64String(eventPhoto.PhotoImage, 0, eventPhoto.PhotoImage.Length);
            ImagePreview.ImageUrl = Localize("ImageUrlPath") + base64String;
            ImagePreview.Visible = true;
            chkActive.Checked = eventPhoto.Active;
            hdnPhotoId.Value = eventPhoto.EventPhotoId.ToString();
            hdnFileName.Value = eventPhoto.FileName.ToString();
            ImgPhoto = eventPhoto.PhotoImage;
            lblfileName.Text = WebUtility.HtmlEncode(txtName.Text);

        }
        #endregion

        #region Filter Criteria
        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        protected void btnActive_Click(object sender, EventArgs e)
        {
            hdnActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hdnActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hdnActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            try
            {
                lblPhotoErrorMsg.Text = "";
                bool? active = null;
                if (hdnActiveFilter.Value == ActiveFilter.Active.ToString())
                {
                    active = true;
                    btnActive.CssClass = Localize("CssclassLinkOn");
                    btnInactive.CssClass = btnAll.CssClass = Localize("CssclassLinkOff");
                }
                else if (hdnActiveFilter.Value == ActiveFilter.Inactive.ToString())
                {
                    active = false;
                    btnInactive.CssClass = Localize("CssclassLinkOn");
                    btnActive.CssClass = btnAll.CssClass = Localize("CssclassLinkOff");
                }
                else if (hdnActiveFilter.Value == ActiveFilter.All.ToString())
                {
                    active = null;
                    btnAll.CssClass = Localize("CssclassLinkOn");
                    btnActive.CssClass = btnInactive.CssClass = Localize("CssclassLinkOff");
                }
                var objPhotoList = _objDal.GetEventPhoto(eventMasterId: MasterEventId, active: active, eventPhotoId: null);
                lstType.DataSource = objPhotoList;
                lstType.DataTextField = "PhotoName";
                lstType.DataValueField = "EventPhotoID";
                lstType.DataBind();
                ClearControls();
                EnableDisableControls(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ApplyListBoxFilter", "ManageCampaignEdit", ex.ToString());
            }
        }

        #endregion

        #region Control Events
        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var photos = _objDal.GetEventPhoto(eventMasterId: MasterEventId, active: null, eventPhotoId: Convert.ToInt64(lstType.SelectedValue));
                if (photos.Count > 0)
                    PopulateEventPhotoDetails(photos.First());
                EnableDisableControls(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstType_SelectedIndexChanged", "ManageCampaignEdit", ex.ToString());
            }
        }

        protected void btnAddPhoto_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ClearControls();
                EnableDisableControls(true);
                chkActive.Checked = true;
                lstType.SelectedIndex = -1;
                if (string.IsNullOrEmpty(txtName.Text))
                {
                    hdnPhotoId.Value = "0";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddPhoto_Click", "ManageCampaignEdit", ex.ToString());
            }
        }

        protected void btnPhotoSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidatePhotosControls())
                {
                    lblPhotoErrorMsg.Visible = false;
                    var photo = new EVTEventPhoto
                    {
                        PhotoName = txtName.Text,
                        PhotoDescription = txtDescription.Text,
                        Active = chkActive.Checked
                    };

                    // Create a byte array to hold the contents of the file.
                    byte[] input = flUpload.FileBytes;
                    photo.PhotoImage = input;
                    photo.FileName = flUpload.PostedFile.FileName;
                    photo.MasterEventId = MasterEventId;
                    photo.UpdatedBy = photo.CreatedBy = _objSessionInfo.LoginName;
                    photo.CreatedDate = photo.UpdatedDate = DateTime.Now;
                    if (!string.IsNullOrEmpty(hdnPhotoId.Value))
                    {
                        photo.EventPhotoId = Convert.ToInt64(hdnPhotoId.Value);
                    }
                    if (!flUpload.HasFile && ImgPhoto != null)
                        photo.PhotoImage = ImgPhoto;

                    if (!flUpload.HasFile && hdnFileName.Value != null)
                        photo.FileName = hdnFileName.Value;


                    bool result = _objDal.InsertEventPhoto(photo);
                    if (result)
                        ScriptManager.RegisterStartupScript(this, GetType(), Localize("ScriptManagerSuccessMsg"), Localize("PhotoSavedSuccessMsg"), true);
                    else
                        ScriptManager.RegisterStartupScript(this, GetType(), Localize("ScriptManagerSuccessMsg"), Localize("PhotoSavedtryAgainMsg"), true);

                    ApplyListBoxFilter();
                    lblPhotoErrorMsg.Text = Localize("PhotosSuccessMsg");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPhotoSave_Click", "ManageCampaignEdit", ex.ToString());
            }
        }

        #endregion

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            try
            {
                new EventManagementDal().DeleteEventBlock(new EventSheduleBlock { EventScheduleBlockID = Convert.ToInt64(e.CommandArgument), Active = false });
                var dsMasterEventDetails = _objDal.GetMasterEventDetailsByMasterEventId(MasterEventId, 0);
                if (dsMasterEventDetails.Tables.Count > 2)
                {
                    Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + MasterEventId, false);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ImageButton1_Command", "ManageCampaignEdit", ex.ToString());
            }
        }
        #endregion

        #region " PopUp Methods
        public void CloseOfferSearchPopUp()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divOfferSearchPopup');", true);
        }
        public void OpenBlockPopUp()
        {
            string header = Localize("ManageEventPopUpheader");
            ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("LaunchEventManagePopUpText"), "LaunchEventManagePopUp('" + header + "');", true);
            pnlManageCompRedeemModalPopup.Update();
        }

        #endregion

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            var btn = (ImageButton)sender;
            string header = Globalize("CONFIRMATION");
            EventBlockID = Convert.ToInt64(btn.CommandArgument);
            lblConfirmMessage.Text = Globalize("CONFIRM_DELETE");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowConfirmPopup", "ShowConfirmPopup('" + header.ToUpper() + "');", true);
        }
        protected void btnOk_OnClick(object sender, EventArgs e)
        {
            try
            {
                if (DsEventSchedule != null && DsEventSchedule.Tables[1].Rows.Count > 0)
                {
                    int? pickedUp = DsEventSchedule.Tables[1]
                         .AsEnumerable()
                         .Where(r => r.Field<long>("EventBlockID") == EventBlockID)
                         .Select(r => r.Field<int?>("PickedUp"))
                         .FirstOrDefault();

                    if (pickedUp != null && pickedUp > 0)
                    {
                        //do not allow to delete
                        string message = Globalize("PickedUpAlert");
                        string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, GlobalResourceKeys.ALERT_KEY, message);

                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);

                    }
                    else
                    {
                        new EventManagementDal().DeleteEventBlock(new EventSheduleBlock { EventScheduleBlockID = EventBlockID, Active = false }); // if this returns -1 that means there are picked up tickets  

                        var dsMasterEventDetails = _objDal.GetMasterEventDetailsByMasterEventId(MasterEventId, 0);
                        if (dsMasterEventDetails.Tables.Count > 2)
                        {
                            Response.Redirect("EVTManageEventsEdit.aspx?MasterEventId=" + MasterEventId, false);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOk_OnClick", "ManageCampaignEdit", ex.ToString());
            }
        }
    }
}
