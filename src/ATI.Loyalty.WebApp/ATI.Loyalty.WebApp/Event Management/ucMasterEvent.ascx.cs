using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class ucMasterEvent : System.Web.UI.UserControl
    {
        #region Private Variables

        private GroupPermissionInfo groupPermission = null;
        private SessionInfo _objSessionInfo;
        NewMasterEvent _master = new NewMasterEvent();

        #endregion

        public long MasterEventId
        {
            get { return (long)ViewState["MasterEventId"]; }
            set { ViewState["MasterEventId"] = value; }
        }

        public string OfferSearchId
        {
            get { return (string)ViewState["OfferSearchID"]; }
            set { ViewState["OfferSearchID"] = value; }
        }

        public TextBox RdMasterEvent { get { return txtRdMasterEvent; } }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null) // && groupPermission.TM_VIEWSCHEDULE
            {
                BindEventScheduleDataGrid();

                if (!IsPostBack)
                {
                    PopulateEventStatus();
                }
            }
            if (!IsPostBack)
            {
                //if(!groupPermission.EBM_EVENTBLOCKEDIT)
                //{
                //    btnAddEventBlockSave.Enabled = false;
                //    btnAddEventBlockSave.CssClass = "btn btnBlack disableButton";
                //}
                EnableDisableControls(false);
            }
        }

        protected void btnAddOffer_Click(object sender, EventArgs e)
        {
            var awardManageEvents = (EVTManageEvents)this.Page;
            //awardManageEvents.ShowOfferPopup();            
        }

        private static List<EVTEventPhoto> cachedphotoList = null;
        private void PopulateEventPhotos()
        {
            EventManagementDal manageEventDAL = new EventManagementDal();
            //cachedphotoList = manageEventDAL.GetAllPhotos();
            BindPhotoList(cachedphotoList);
        }

        private void BindPhotoList(List<EVTEventPhoto> photoList)
        {
            lstType.DataSource = photoList;
            lstType.DataTextField = "PhotoName";
            lstType.DataValueField = "EventPhotoID";
            lstType.DataBind();
        }

        #region BindDataGrid


        private DataSet GetData()
        {
            DataSet ds = new DataSet();


            DataTable MasterEventTable = new DataTable();
            MasterEventTable.Columns.Add("MasterEventId", typeof(long));
            MasterEventTable.Columns.Add("EventName", typeof(string));
            MasterEventTable.Columns.Add("EventType", typeof(string));
            MasterEventTable.Columns.Add("Property", typeof(string));
            MasterEventTable.Columns.Add("StartDateTime", typeof(DateTime));
            MasterEventTable.Columns.Add("EndDateTime", typeof(DateTime));
            MasterEventTable.Columns.Add("Recur", typeof(string));
            MasterEventTable.Columns.Add("Status", typeof(string));
            MasterEventTable.Columns.Add("BlockID", typeof(long));
            // Here we add five DataRows.
            MasterEventTable.Rows.Add(1, "Event Name 1", "Main", "Property1", DateTime.Now, DateTime.Now, "recur1", "Active", 1);
            MasterEventTable.Rows.Add(2, "Event Name 2", "Sub", "Property2", DateTime.Now, DateTime.Now, "recur2", "Active", 2);

            DataTable BlockTable = new DataTable();
            BlockTable.Columns.Add("BlockID", typeof(long));
            BlockTable.Columns.Add("BlockName", typeof(string));
            BlockTable.Columns.Add("BlockCount", typeof(string));
            BlockTable.Columns.Add("BlockOverage", typeof(string));
            BlockTable.Columns.Add("Offer", typeof(string));

            BlockTable.Rows.Add(1, "Block 1", "1", "BlockOverage 1", "Offer 1");
            BlockTable.Rows.Add(1, "Block 2", "2", "BlockOverage 2", "Offer 2");
            BlockTable.Rows.Add(2, "Block 3", "12", "BlockOverage 2", "Offer 3");

            MasterEventTable.TableName = "MasterEventTable";
            BlockTable.TableName = "BlockTable";

            ds.Tables.Add(MasterEventTable);
            ds.Tables.Add(BlockTable);
            return ds;
        }

        protected void btnEventPhotos_Click(object sender, EventArgs e)
        {
            wdwEventPhotos.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            PopulateEventPhotos();
        }

        public void BindEventScheduleDataGrid()
        {
            DataSet ds = GetData();
            try
            {
                DataRelation dRelation = new DataRelation("ParentChild", ds.Tables[0].Columns["BlockID"], ds.Tables[1].Columns["BlockID"]);
                ds.Relations.Add(dRelation);
                ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["BlockID"] };
                if (ds.Tables[0].Rows.Count > 0)
                {
                    whdgEventScheduleGrid.DataSource = ds;
                    whdgEventScheduleGrid.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "MasterEvent", ex.Message);

            }
            finally
            {
                ds = null;
            }
        }
        #endregion


        #region Event Photos
        public bool ValidatePhotosControls()
        {
            bool res = false;
            string message = string.Empty;
            if (string.IsNullOrEmpty(txtName.Text))
            {
                message = "Name,";
                res = true;
            }
            if (!flUpload.HasFile)
            {
                message += " Image File";
                res = true;
            }
             message = message.TrimEnd(',');
            lblErrorMsg.Text = message + "  Required";
            lblErrorMsg.Visible = true;
            return res;
        }
        public void ClearPhotoControls()
        {
            txtName.Text = "";
            txtDescription.Text = "";
            ImagePreview.ImageUrl = "";
            chkActive.Checked = false;
            EnableDisableControls(false);
        }
        protected void btnAddPhoto_Click(object sender, ImageClickEventArgs e)
        {
            EnableDisableControls(true);
            chkActive.Checked = true;
            if (string.IsNullOrEmpty(txtName.Text))
            {
                hdnPhotoId.Value = "";
            }

        }

        private void PopulateEventStatus()
        {
            DataSet ds = new DataSet();
            ds = new EventManagementDal().GetStatus();
            ddlStatus.DataSource = ds.Tables[0];
            ddlStatus.DataTextField = "EventStatus";
            ddlStatus.DataValueField = "EventStatusID";
            ddlStatus.DataBind();
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            try
            {

                var dsMasterEventDetails = new EventManagementDal().GetMasterEventDetailsByMasterEventId(Convert.ToInt64(1),0);
                if (dsMasterEventDetails != null && dsMasterEventDetails.Tables[0].Rows.Count > 0)
                {
                    txtEventName.Text = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventName"] != DBNull.Value ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventName"] : string.Empty);
                    txtMasterEventStartDate.Text = dsMasterEventDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", dsMasterEventDetails.Tables[0].Rows[0]["StartDate"]), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");
                    txtMasterEventEndDate.Text = dsMasterEventDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value ? string.Empty : DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", dsMasterEventDetails.Tables[0].Rows[0]["EndDate"]), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");
                    txtEventDesc.Text = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventDesc"] != DBNull.Value ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventDesc"] : string.Empty);
                    txtMasterEventCode.Text = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventCode"] != DBNull.Value ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventCode"] : string.Empty);
                    ddlStatus.SelectedValue = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["EventStatusID"] != DBNull.Value ? dsMasterEventDetails.Tables[0].Rows[0]["EventStatusID"] : string.Empty);
                    txtRdMasterEvent.Text = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferID"] != DBNull.Value ? dsMasterEventDetails.Tables[0].Rows[0]["OfferID"] : string.Empty);
                    string OfferLevelID = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["OfferLevelID"] != DBNull.Value ? dsMasterEventDetails.Tables[0].Rows[0]["OfferLevelID"] : string.Empty);
                    if (OfferLevelID == "1")
                        rdMasterEvent.Checked = true;
                    if (OfferLevelID == "2")
                        rdEventSchedule.Checked = true;
                    if (OfferLevelID == "3")
                        rdBlock.Checked = true;
                    //if (OfferLevelID == "4")
                    //    rdPatron.Checked = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnView_Click", "MasterEvent", ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Validation())
                {
                    long returnMasterEventId = 0;
                    PopulateMasterEventDetails();
                    EventManagementDal amdal = new EventManagementDal();
                    if (hdnMasterEventId.Value != null || hdnMasterEventId.Value != "")
                    {
                        returnMasterEventId = amdal.UpdateMasterEventDetails(_master);
                    }
                    else
                    {
                        returnMasterEventId = amdal.InsertMasterEventDetails(_master);
                    }

                    if (returnMasterEventId > 0)
                    {
                        Response.Redirect("EVTManageEvents.aspx", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "MasterEvent", ex.Message);
                // ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes has not been saved.',0);", true);
            }
        }

        private void PopulateMasterEventDetails()
        {
            _objSessionInfo = (SessionInfo)Session["UserSessionData"];
            DataSet ds1 = new DataSet();
            DataTable dt = new DataTable();
            ds1 = new EventManagementDal().GetOfferlevel();
            if (ds1 != null && ds1.Tables[0] != null)
                dt = ds1.Tables[0];
            _master.MasterEventName = txtEventName.Text;
            _master.MasterEventCode = txtMasterEventCode.Text;
            _master.EventStatusID = Convert.ToInt32(ddlStatus.SelectedValue);
            _master.MasterEventDesc = txtEventDesc.Text;
            _master.StartDate = Convert.ToDateTime(txtMasterEventStartDate.Text);
            _master.EndDate = Convert.ToDateTime(txtMasterEventEndDate.Text);
            _master.CreatedBy = _objSessionInfo.LoginName;
            _master.UpdatedBy = _objSessionInfo.LoginName;
            _master.Active = true;


            if (rdMasterEvent.Checked)
            {
                _master.OfferID = 1;//hardcode to 1 as of now need to change as per the pop up

                foreach (DataRow row in dt.Rows)
                {
                    if (row["OfferLevel"].ToString() == "Master Event")
                    {
                        _master.OfferLevelID = int.Parse(row["OfferLevelID"].ToString());
                    }
                }


            }

            else if (rdEventSchedule.Checked)
            {
                _master.OfferID = 1;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["OfferLevel"].ToString() == "Event Schedule")
                    {
                        _master.OfferLevelID = int.Parse(row["OfferLevelID"].ToString());
                    }
                }

            }


            else if (rdBlock.Checked)
            {
                _master.OfferID = 1;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["OfferLevel"].ToString() == "Patron")
                    {
                        _master.OfferLevelID = int.Parse(row["OfferLevelID"].ToString());
                    }
                }
            }
        }

        private bool Validation()
        {
            if (FormValidator.IsRequired(txtEventName, lblMessage, "Master Event Name")) return false;
            if (FormValidator.IsRequired(txtMasterEventStartDate, lblMessage, "Start Date")) return false;
            if (FormValidator.IsRequired(txtMasterEventEndDate, lblMessage, "End Date")) return false;
            if (FormValidator.IsDropdownSelected(ddlStatus, lblMessage, "Status")) return false;
            if (whdgEventScheduleGrid.Rows.Count < 1)
            {
                return false;
            }
            return true;
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            txtDescription.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            btnPhotosSave.Enabled = isControlEnabled;
            ImagePreview.Enabled = isControlEnabled;
            flUpload.Enabled = isControlEnabled;

        }

        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            EventManagementDal dal = new EventManagementDal();
            //PopulateEventPhotoDetails(dal.GetPhotoByEventPhotoId(Convert.ToInt64(lstType.SelectedValue), 1));
        }

        private void PopulateEventPhotoDetails(EVTEventPhoto eventPhoto)
        {
            txtName.Text = eventPhoto.PhotoName;
            txtDescription.Text = eventPhoto.PhotoDescription;
            string base64String = Convert.ToBase64String(eventPhoto.PhotoImage, 0, eventPhoto.PhotoImage.Length);
            ImagePreview.ImageUrl = "data:image/png;base64," + base64String;
            ImagePreview.Visible = true;
            chkActive.Checked = eventPhoto.Active;
            hdnPhotoId.Value = eventPhoto.EventPhotoId.ToString();
        }
        #region Filter Criteria

        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter(ActiveFilter.Active);
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter(ActiveFilter.Inactive);
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter(ActiveFilter.All);
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            List<EVTEventPhoto> photoList = null;
            if (string.IsNullOrWhiteSpace(txtFilter.Text))
            {
                photoList = cachedphotoList;
            }
            else
            {
                photoList = cachedphotoList.Where(x => x.PhotoName.Contains(txtFilter.Text)).ToList();
            }
            BindPhotoList(photoList);
        }

        private void ApplyListBoxFilter(ActiveFilter filter)
        {
            lblErrorMsg.Text = "";
            List<EVTEventPhoto> photoList;
            bool? active;
            if (filter == ActiveFilter.Active)
            {
                active = true;
            }
            else if (filter == ActiveFilter.Inactive)
            {
                active = false;
            }
            else
            {
                active = null;
            }
            if (active != null)
            {
                photoList = cachedphotoList.Where(x => x.Active == active).ToList();

            }
            else
            {
                photoList = cachedphotoList;
            }

            BindPhotoList(photoList);
            //var objEntity = new LetterTemplate
            //{
            //    Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null
            //};

            // if (hidActiveFilter.Value == ActiveFilter.Active.ToString())
            //{
            //    objEntity.Active = true;
            //    btnActive.CssClass = "LINKON";
            //    btnInactive.CssClass = btnAll.CssClass = "LINKOFF";
            //}
            //else if (hidActiveFilter.Value == ActiveFilter.Inactive.ToString())
            //{
            //    objEntity.Active = false;
            //    btnInactive.CssClass = "LINKON";
            //    btnActive.CssClass = btnAll.CssClass = "LINKOFF";
            //}
            //else if (hidActiveFilter.Value == ActiveFilter.All.ToString())
            //{
            //    objEntity.Active = null;
            //    btnAll.CssClass = "LINKON";
            //    btnActive.CssClass = btnInactive.CssClass = "LINKOFF";
            //}
            EnableDisableControls(false);
        }

        #endregion

        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        protected void btnPhotosCancel_Click(object sender, EventArgs e)
        {
            EnableDisableControls(false);
            wdwEventPhotos.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnPhotosSave_Click(object sender, EventArgs e)
        {

            ValidatePhotosControls();
            if (!ValidatePhotosControls())
            {
                lblErrorMsg.Visible = false;
                EventManagementDal manageEventDAL = new EventManagementDal();
                EVTEventPhoto photo = new EVTEventPhoto();
                photo.PhotoName = txtName.Text;
                photo.PhotoDescription = txtDescription.Text;
                photo.Active = true;

                // Get the length of the file.
                int fileLen = flUpload.PostedFile.ContentLength;
                // Create a byte array to hold the contents of the file.
                byte[] input = new byte[fileLen - 1];
                input = flUpload.FileBytes;
                photo.PhotoImage = input;
                photo.FileName = flUpload.PostedFile.FileName;// lblfileName.Text;
                photo.MasterEventId = 1;//to do:
                photo.UpdatedBy = photo.CreatedBy = _objSessionInfo.LoginName;
                photo.CreatedDate = photo.UpdatedDate = DateTime.Now;
                if (!string.IsNullOrEmpty(hdnPhotoId.Value))
                {
                    photo.EventPhotoId = Convert.ToInt64(hdnPhotoId.Value);
                }
                manageEventDAL.InsertEventPhoto(photo);
                PopulateEventPhotos();
                ClearPhotoControls();
            }

        }
        #endregion

        protected void imgbtnAddSchedule_Click(object sender, ImageClickEventArgs e)
        {
            var award = (EVTManageEvents)this.Page;
            //award.ShowBlockPopup();
        }

        protected void btnAddSchedule_Click(object sender, EventArgs e)
        {
            var award = (EVTManageEvents)this.Page;
            //award.ShowSchedulePopup();
        }
    }
}