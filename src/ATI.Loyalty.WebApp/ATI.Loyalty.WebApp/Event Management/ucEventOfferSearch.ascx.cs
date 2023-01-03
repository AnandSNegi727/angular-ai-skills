using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using Entity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.EventManagement;
using System.IO;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp.Event_Management
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.UserControl" />
    public partial class ucEventOfferSearch : System.Web.UI.UserControl
    {
        /// <summary>
        /// Gets or sets the contorl.
        /// </summary>
        /// <value>
        /// The contorl.
        /// </value>
        public string Contorl { get { return (string)ViewState["Control"]; } set { ViewState["Control"] = value; } }
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
       
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GROUP_PERMISSIONS] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            }
            if (!IsPostBack)
            {
                PopulateOfferType();
                PopulateProperty();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnOfferSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOfferSearch_Click(object sender, EventArgs e)
        {
            grdCampaign.ClearDataSource();
            BindCampaignGrid();
        }
        /// <summary>
        /// Binds the campaign grid.
        /// </summary>
        private void BindCampaignGrid()
        {
            OfferSearchCriteria criteria = new OfferSearchCriteria();
            criteria.CampaignName = txtCampaignName.Text;
            if (!string.IsNullOrWhiteSpace(txtCampaignId.Text))
                criteria.CampaignCode = Convert.ToString(txtCampaignId.Text);
            criteria.OfferName = txtOfferName.Text;
            if (!string.IsNullOrWhiteSpace(txtOfferId.Text))
                criteria.OfferCode = Convert.ToString(txtOfferId.Text);
            criteria.OfferType = ddlOfferType.SelectedValue;
            criteria.OfferSubType = ddlOfferSubType.SelectedValue;

            if (ddlProperty.SelectedValue != "")
                criteria.property = Convert.ToInt32(ddlProperty.SelectedValue);

            DateTime tempStartDate;
            DateTime tempEndDate;
            DateTime tempOfferStartDate;
            DateTime tempOfferEndDate;

            criteria.StartDate = string.IsNullOrWhiteSpace(txtCampaginStartDate.Text) || !DateTime.TryParse(txtCampaginStartDate.Text.Trim(), out tempStartDate) ? DateTime.MinValue : tempStartDate;
            criteria.EndDate = string.IsNullOrWhiteSpace(txtCampaginEndDate.Text) || !DateTime.TryParse(txtCampaginEndDate.Text.Trim(), out tempEndDate) ? DateTime.MinValue : tempEndDate;
            criteria.OfferStartDate = string.IsNullOrWhiteSpace(txtOfferStartDate.Text) || !DateTime.TryParse(txtOfferStartDate.Text.Trim(), out tempOfferStartDate) ? DateTime.MinValue : tempOfferStartDate;
            criteria.OfferEndDate = string.IsNullOrWhiteSpace(txtOfferEndDate.Text) || !DateTime.TryParse(txtOfferEndDate.Text.Trim(), out tempOfferEndDate) ? DateTime.MinValue : tempOfferEndDate;

            EventManagementDal dal = new EventManagementDal();
            List<OfferSearchCriteria> offers = dal.GetOfferDetails(criteria);
            if (offers != null && offers.Count > 0)  
            {
                offers = offers.Where(x => x.OfferType != OfferTypes.Bonusing.ToString() && ! x.IsKiosk ).ToList();
                //add private offers to list only if user has MANAGEPRIVATEOFFER permission
                if (!_objGroupPermission.MANAGEPRIVATEOFFER)
                    offers = offers.Where(o => !o.IsPrivate).ToList();
            }

            grdCampaign.DataSource = offers;
            grdCampaign.DataBind();
        }

        /// <summary>
        /// Handles the Click event of the btnOfferCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOfferCancel_Click(object sender, EventArgs e)
        {

            string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
            if (currentPageFileName == "EVTManageEventsEdit.aspx")
            {
                var objMasterEvent = (EVTManageEventsEdit)this.Page;
                objMasterEvent.CloseOfferSearchPopUp();
            }
            else if (currentPageFileName == "EVTEventScheduleAdd.aspx")
            {
                var objEvent = (EVTEventScheduleAdd)this.Page;
                objEvent.CloseOfferSearchPopUp();
            }
            else if (currentPageFileName == "EVTEventScheduleSummary.aspx")
            {
                var objEvent = (EVTEventScheduleSummary)this.Page;
                objEvent.CloseOfferSearchPopup();
            }
            else if (currentPageFileName == "EVTManageOnetimeSchedule.aspx")
            {
                var objEvent = (EVTManageOnetimeSchedule)this.Page;
                objEvent.CloseOfferSearchPopUp();
            }
            else if (currentPageFileName == "EVTManageEventSchedule.aspx")
            {
                var objEvent = (EVTManageEventSchedule)this.Page;
                objEvent.CloseOfferPopUp();

            }
            else if (currentPageFileName == "EVTViewBlock.aspx")
            {
                var objEvent = (EVTViewBlock)this.Page;
                objEvent.CloseOfferSearchPopup();
            }
        }

        /// <summary>
        /// Populates the property.
        /// </summary>
        private void PopulateProperty()
        {
            EventManagementDal dal = new EventManagementDal();
            var propertyIds = Session["AssignedProperties"];
            var dsProperties = dal.GetEventGroupProperty(propertyIds.ToString());
            if (dsProperties != null && dsProperties.Tables != null && dsProperties.Tables.Count > 0)
            {
                DataTable table = dsProperties.Tables[0];
                DataRow defaultRow = table.NewRow();
                defaultRow["Name"] = "Select";
                defaultRow["PropertyID"] = -1;
                table.Rows.InsertAt(defaultRow, 0);
                ddlProperty.DataSource = dsProperties.Tables[0];
                ddlProperty.DataTextField = "Name";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();
            }
        }
        /// <summary>
        /// Populates the type of the offer.
        /// </summary>
        private void PopulateOfferType()
        {
            List<MasterOffer> offers = new EventManagementDal().GetOfferType();
            if (!offers.IsNullOrEmpty<MasterOffer>())
            {
                offers = offers.Where(x => x.OfferTypeName != OfferTypes.Bonusing.ToString() && x.OfferTypeName != OfferTypes.Kiosk.ToString()).ToList();
                offers.Insert(0, new MasterOffer() { OfferTypeName = "Select", OfferTypeId = -1 });

                ddlOfferType.DataSource = offers;
                ddlOfferType.DataTextField = "OfferTypeName";
                ddlOfferType.DataValueField = "OfferTypeId";
                ddlOfferType.DataBind();
            }
        }

        /// <summary>
        /// Populates the type of the offer sub.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void PopulateOfferSubType(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            if (Convert.ToInt32(ddlOfferType.SelectedValue) != -1)
            {
                ds = new EventManagementDal().GetOfferSubType(Convert.ToInt32(ddlOfferType.SelectedValue));
                if (ds != null && ds.Tables[0] != null)
                {
                    DataTable table = ds.Tables[0];
                    DataRow defaultRow = table.NewRow();
                    defaultRow["OfferSubTypeName"] = "Select";
                    defaultRow["ID"] = -1;
                    table.Rows.InsertAt(defaultRow, 0);

                    ddlOfferSubType.DataSource = ds.Tables[0];
                    ddlOfferSubType.DataTextField = "OfferSubTypeName";
                    ddlOfferSubType.DataValueField = "ID";
                    ddlOfferSubType.DataBind();
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnOfferAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnOfferAdd_Click(object sender, EventArgs e)
        {
            if (grdCampaign.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord objgrd = grdCampaign.Behaviors.Selection.SelectedRows[0];

                string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
                if (currentPageFileName == "EVTManageEventsEdit.aspx")
                {
                    var objMasterEvent = (EVTManageEventsEdit)this.Page;
                    if (Contorl == "ManageEvent")
                    {
                        objMasterEvent.RdMasterEvent.Text = objgrd.Items[2].Text;
                        objMasterEvent.OfferSearchId = Convert.ToInt64(objgrd.Items[3].Text != null ? objgrd.Items[3].Text : null);
                    }
                    else if (Contorl == "Block")
                    {
                        objMasterEvent.BlockControl.BlockOffer.Text = objgrd.Items[2].Text;
                        objMasterEvent.BlockControl.BlockOfferSearchId = Convert.ToInt64(objgrd.Items[3].Text != null ? objgrd.Items[3].Text : null);
                        objMasterEvent.OpenBlockPopUp();
                    }
                    objMasterEvent.CloseOfferSearchPopUp();
                }
                else if (currentPageFileName == "EVTEventScheduleAdd.aspx")
                {
                    var objEvent = (EVTEventScheduleAdd)this.Page;
                    if (Convert.ToString(Session["Tag"]) == "ScheduleAddOffer")
                    {
                        objEvent.ScheduleAddOffer.Text = objgrd.Items[2].Text;
                        objEvent.ScheduleAddOfferId = objgrd.Items[3].Text;
                    }
                    else if (Convert.ToString(Session["Tag"]) == "ScheduleIntervalOffer")
                    {
                        objEvent.ScheduleIntervalOffer.Text = objgrd.Items[2].Text;
                        objEvent.ScheduleIntervalOfferId = objgrd.Items[3].Text;
                    }
                    objEvent.CloseOfferSearchPopUp();
                }
                else if (currentPageFileName == "EVTEventScheduleSummary.aspx")
                {
                    var objEvent = (EVTEventScheduleSummary)this.Page;
                    if (Contorl == "ViewEventSchedule")
                    {
                        objEvent.OpenViewEventSchedulePopup();
                    }
                    else if (Contorl == "ScheduleBlock")
                    {
                        objEvent.EventBlock.BlockOffer.Text = objgrd.Items[2].Text;
                        objEvent.EventBlock.BlockOfferSearchId = Convert.ToInt64(objgrd.Items[3].Text != null ? objgrd.Items[3].Text : null);
                        objEvent.OpenBlockPopup();
                    }
                    objEvent.CloseOfferSearchPopup();
                }
                else if (currentPageFileName == "EVTManageOnetimeSchedule.aspx")
                {
                    var objEvent = (EVTManageOnetimeSchedule)this.Page;
                    if (Contorl == "OnetimeSchedule")
                    {
                        objEvent.ViewEventSchedule.OfferTextbox.Text = objgrd.Items[2].Text;
                        objEvent.ViewEventSchedule.OfferSearchId = Convert.ToInt64(objgrd.Items[3].Text != null ? objgrd.Items[3].Text : null);
                    }
                    else if (Contorl == "ScheduleBlock")
                    {
                        objEvent.EventBlock.BlockOffer.Text = objgrd.Items[2].Text;
                        objEvent.EventBlock.BlockOfferSearchId = Convert.ToInt64(objgrd.Items[3].Text != null ? objgrd.Items[3].Text : null);
                        objEvent.OpenBlockPopUp();
                    }
                    objEvent.CloseOfferSearchPopUp();
                }
                else if (currentPageFileName == "EVTManageEventSchedule.aspx")
                {
                    var objEvent = (EVTManageEventSchedule)this.Page;

                    if (Contorl == "ucViewEventScheduleSeries")
                    {
                        objEvent.Offer.Text = objgrd.Items[2].Text;
                        objEvent.OfferSearchId = Convert.ToInt64(objgrd.Items[3].Text);
                        objEvent.CloseOfferPopUp();
                    }
                    else
                    {

                        objEvent.BlockOfferName.Text = objgrd.Items[2].Text;
                        objEvent.BlockOfferSearchID = Convert.ToInt64(objgrd.Items[3].Text != null ? objgrd.Items[3].Text : null);
                        objEvent.CloseOfferPopUp();
                        objEvent.closeSearchPopUp();
                    }

                }
                else if (currentPageFileName == "EVTViewBlock.aspx")
                {
                    var objEvent = (EVTViewBlock)this.Page;
                    objEvent.OfferName.Text = objgrd.Items[2].Text;
                    objEvent.OfferSearchId = Convert.ToInt64(objgrd.Items[3].Text);
                    objEvent.CloseOfferSearchPopup();

                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnClear control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearControlValue();
        }

        /// <summary>
        /// Clears the control value.
        /// </summary>
        public void ClearControlValue()
        {
            txtCampaignName.Text = string.Empty;
            txtCampaignId.Text = string.Empty;
            txtOfferName.Text = string.Empty;
            txtCampaignId.Text = string.Empty;
            txtOfferId.Text = string.Empty;
            ddlOfferType.SelectedIndex = 0;
            ddlOfferSubType.SelectedIndex = 0;
            ddlProperty.SelectedIndex = 0;
            txtCampaginStartDate.Text = string.Empty;
            txtCampaginEndDate.Text = string.Empty;
            txtOfferStartDate.Text = string.Empty;
            txtOfferEndDate.Text = string.Empty;
        }
        /// <summary>
        /// Resets the control.
        /// </summary>
        public void ResetControl()
        {
            ClearControlValue();
            grdCampaign.ClearDataSource();
            grdCampaign.DataBind();
            using (var dt = new DataTable())
            {
                dt.Columns.Add("CampaignID");
                dt.Columns.Add("CampaignName");
                dt.Columns.Add("OfferName");
                dt.Columns.Add("OfferID");
                dt.Columns.Add("StartDate");
                dt.Columns.Add("EndDate");
                dt.Columns.Add("propertyName");
                grdCampaign.DataSource = dt;
            }
            grdCampaign.DataBind();
        }

        /// <summary>
        /// Handles the PageIndexChanged event of the grdCampaign control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PagingEventArgs"/> instance containing the event data.</param>
        protected void grdCampaign_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BindCampaignGrid();
        }

    }
}