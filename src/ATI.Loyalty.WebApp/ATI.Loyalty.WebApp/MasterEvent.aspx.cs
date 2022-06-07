using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Infragistics.Web.UI.GridControls;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.DAL;
using Entity;
using System.IO;
using System.Globalization;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp.EventManagement
{
    public partial class MasterEvent : System.Web.UI.Page
    {
        #region Constant
        private const double Future_Date = 14.5;
        #endregion

        #region Private Variables

        private GroupPermissionInfo groupPermission = null;
        private SessionInfo _objSessionInfo;
        NewMasterEvent _master = new NewMasterEvent();
        #endregion

        public string OfferSearchID
        {
            get { return (string)ViewState["OfferSearchID"]; }
            set { ViewState["OfferSearchID"] = value; }
        }

        public TextBox RdMasterEvent { get{ return txtRdMasterEvent;}  }

        protected override void OnInit(EventArgs e)
        {
            
            base.OnInit(e);
            whdgEventScheduleGrid.Bands[0].RowUpdating += new RowUpdatingHandler(whdgEventScheduleGrid_RowUpdating);
            whdgEventScheduleGrid.Bands[0].RowAdding += new RowAddingHandler(whdgEventScheduleGrid_RowAdding);
            whdgEventScheduleGrid.Bands[0].RowsDeleting += new RowDeletingHandler(whdgEventScheduleGrid_RowDeleting);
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
                        Response.Redirect("EVTManageEvents.aspx");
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
            _master.StartDate = Convert.ToDateTime(txtStartDate.Text);
            _master.EndDate = Convert.ToDateTime(txtEndDate.Text);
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
            if (FormValidator.IsRequired(txtStartDate, lblMessage, "Start Date")) return false;
            if (FormValidator.IsRequired(txtEndDate, lblMessage, "End Date")) return false;
            if (FormValidator.IsDropdownSelected(ddlStatus, lblMessage, "Status")) return false;
            if (whdgEventScheduleGrid.Rows.Count < 1)
            {
                return false;
        }
            return true;
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            _objSessionInfo = new SessionInfo();
            wdwMasterEvent.Attributes.Add("style", "width:100% !important");
            wdwEventPhotos.Attributes.Add("style", "width:85% !important");
            wdwOfferSearch.Attributes.Add("style", "width:90% !important");
            
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null) // && groupPermission.TM_VIEWSCHEDULE
            {
                BindGrid();
                BindDataGrid();
                
                if (!IsPostBack)
                {
                    PopulateEventStatus();
                 }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            else
            {
                Response.Redirect("Error.aspx");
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

        private void PopulateEventStatus()
        {
            DataSet ds = new DataSet();
            ds = new EventManagementDal().GetStatus();
            ddlStatus.DataSource = ds.Tables[0];
            ddlStatus.DataTextField = "EventStatus";
            ddlStatus.DataValueField = "EventStatusID";
            ddlStatus.DataBind();
        }

        protected void btnSearchEvent_Click(object sender, EventArgs e)
        {
            Session["ToPage"] = "ViewTour";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('SEARCHMASTEREVENT');", true);
        }
        protected void bgtnAdd_Click(object sender, EventArgs e)
        {
            wdwMasterEvent.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            try
            {
            if (MasterEventGrid.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = MasterEventGrid.Behaviors.Selection.SelectedRows[0];
                var onekey = ((DataRowView)one.DataItem).Row.ItemArray[0];
                    hdnMasterEventId.Value = onekey.ToString();
                    //TODO Populate the Fields in this PopUp based on the selected row.

                    var dsMasterEventDetails = new EventManagementDal().GetMasterEventDetailsByMasterEventId(Convert.ToInt64(onekey.ToString()),0);
                    if (dsMasterEventDetails != null && dsMasterEventDetails.Tables[0].Rows.Count > 0)
                    {
                        txtEventName.Text = Convert.ToString(dsMasterEventDetails.Tables[0].Rows[0]["MasterEventName"] != DBNull.Value ? dsMasterEventDetails.Tables[0].Rows[0]["MasterEventName"] : string.Empty);
                        txtStartDate.Text = dsMasterEventDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", dsMasterEventDetails.Tables[0].Rows[0]["StartDate"]), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");
                        txtEndDate.Text = dsMasterEventDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value ? string.Empty : DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", dsMasterEventDetails.Tables[0].Rows[0]["EndDate"]), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");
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
                        if (OfferLevelID == "4")
                            //rdPatron.Checked = true;

                //Opening the PopUp.
                wdwMasterEvent.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
        }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnView_Click", "MasterEvent", ex.Message);
            }
        }

        #region Private Methods
        /// <summary>
        /// Binds the grid.
        /// </summary>
        private void BindGrid(string value = null)
        {
            //Here we will be calling Data Layer to fetch the Data           
            //DateTime startDate = DateTime.Today;
            //DateTime endDate = DateTime.Today.AddDays(Future_Date);
            //DataTable dt = new ScheduledTourDAL().GeScheduledTourSummary(new TourSearchCriteria() { StartDate = startDate, EndDate = endDate });
            DataTable dt = new EventManagementDal().GetMasterEventDetails(value);
            MasterEventGrid.DataSource = dt;
            MasterEventGrid.DataBind();
        }
        #endregion

        protected void MasterEventGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(MasterEventGrid, "Select$" + e.Row.RowIndex);
                e.Row.ToolTip = "Click to select this row.";
            }
        }

        protected void MasterEventGrid_Sorting(object sender, GridViewSortEventArgs e)
        {
            DataTable dt = MasterEventGrid.DataSource as DataTable;

            if (dt != null)
            {
                //Sort the data.
                dt.DefaultView.Sort = e.SortExpression + " " + GetSortDirection(e.SortExpression);
                MasterEventGrid.DataSource = dt;
                MasterEventGrid.DataBind();
            }
        }

        private string GetSortDirection(string column)
        {
            // By default, set the sort direction to ascending.
            string sortDirection = "ASC";

            // Retrieve the last column that was sorted.
            string sortExpression = ViewState["SortExpression"] as string;

            if (sortExpression != null)
            {
                // Check if the same column is being sorted.
                // Otherwise, the default value can be returned.
                if (sortExpression == column)
                {
                    string lastDirection = ViewState["SortDirection"] as string;
                    if ((lastDirection != null) && (lastDirection == "ASC"))
                    {
                        sortDirection = "DESC";
                    }
                }
            }

            // Save new values in ViewState.
            ViewState["SortDirection"] = sortDirection;
            ViewState["SortExpression"] = column;

            return sortDirection;
        }

        #region Events

        protected void whdgEventScheduleGrid_RowUpdating(object sender, RowUpdatingEventArgs e)
        {
            try
            {
                string strUserName = Session["Parent"].ToString();

                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    //  Call Convert.ToInt64(e.Values["BucketID"]
                    BindDataGrid();

                }
                if (cgContainer.Level == 1)
                {
                    BindDataGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgEventScheduleGrid_RowUpdating", "MasterEvent", ex.Message);

            }
        }

        protected void whdgEventScheduleGrid_RowAdding(object sender, RowAddingEventArgs e)
        {
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);

                var container = (ContainerGrid)sender;

                switch (container.Level)
                {
                    case 1: e.Values["TopID"] = container.ParentRow.DataKey[0];
                        break;
                    case 2:
                        e.Values["MiddleID"] = container.ParentRow.DataKey[0];
                        break;

                }
                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    BindDataGrid();

                }
                if (cgContainer.Level == 1)
                {

                    BindDataGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgEventScheduleGrid_RowAdding", "MasterEvent", ex.Message);
            }
        }

        protected void whdgEventScheduleGrid_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            try
            {

                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    //ContainerGridRecord pcgRow = cgContainer.Rows[e.Row.Index];
                    //HiddenField hdnDummy = pcgRow.Items[8].FindControl("hdnParent") as HiddenField;
                    ////call Delete Method from DB
                    //BindDataGrid();
                    wdwEventBlock.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                if (cgContainer.Level == 1)
                {
                    ContainerGridRecord pcgRow = cgContainer.Rows[e.Row.Index];
                    HiddenField hdnDummyChild = pcgRow.Items[5].FindControl("hdnChild") as HiddenField;
                    //call Delete Method from DB
                    BindDataGrid();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgEventScheduleGrid_RowDeleting", "MasterEvent", ex.Message);
            }
        }

        #endregion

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



        public void BindDataGrid()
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



        protected void whdgEventScheduleGrid_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BindDataGrid();
        }

        protected void btnAddChange_Click(object sender, EventArgs e)
        {
            ucEventOfferSearch.ResetControl();
            wdwOfferSearch.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
          //  ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('OFFERSEARCH');", true);
        }

        


        protected void btnEventPhotos_Click(object sender, EventArgs e)
        {
            wdwEventPhotos.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            PopulateEventPhotos();
        }

        protected void btnCancelAddSchedule_Click(object sender, EventArgs e)
        {
            wdwAddSchedule.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// Handles the Click event of the btnAddSchedule control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddSchedule_Click(object sender, EventArgs e)
        {
            wdwAddSchedule.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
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
       
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            wdwMasterEvent.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }




        #region Event Photos
        public bool ValidatePhotosControls()
        {
            bool res = false;
            string message = string.Empty;
            if(string.IsNullOrEmpty(txtName.Text))
            {
                message = "Name,";
                res = true;
            }
            if(!flUpload.HasFile)
            {
                message +=  " Image File";
                res = true;
            }
            message = message.TrimEnd(',');
            lblErrorMsg.Text = message +"  Required";
            lblErrorMsg.Visible =true;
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
                    photo.EventPhotoId = Convert.ToInt64( hdnPhotoId.Value);
                }
                manageEventDAL.InsertEventPhoto(photo);
                PopulateEventPhotos();
                ClearPhotoControls();
            }
            
        }
        #endregion



        #region Offer Search
        protected void btnOfferCancel_Click(object sender, EventArgs e)
        {
            wdwOfferSearch.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

       
        #endregion

        public void ClosePopUp()
        {
            wdwOfferSearch.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }
    }
}