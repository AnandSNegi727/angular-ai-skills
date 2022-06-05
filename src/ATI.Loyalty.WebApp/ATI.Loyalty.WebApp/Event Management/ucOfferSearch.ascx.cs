using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using System.Data;
using BUSINESS.DAL;
using Entity;
using Infragistics.Web.UI.GridControls;
using System.IO;
using BUSINESS.Manager;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class ucOfferSearch : System.Web.UI.UserControl
    {
        public string Contorl { get { return (string)ViewState["Control"]; } set { ViewState["Control"] = value; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateOfferType();
            }
            PopulateProperty();
            PopulateOfferSubTypeDropDown();
            ddlProperty.Enabled = false;
            // CampaginCalendarViewmaster.Attributes.Add("style", "display:none");
            //  CampaginCalendarViewmaster1.Attributes.Add("style", "display:none");
            //   OfferCalendarViewmaster.Attributes.Add("style", "display:none");
            //  OfferCalendarViewmaster1.Attributes.Add("style", "display:none");
        }

        protected void btnOfferSearch_Click(object sender, EventArgs e)
        {
            grdCampaign.ClearDataSource();
            BindCampaignGrid();
        }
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
            List<OfferSearchCriteria> offers = dal.GetOfferSearchDetails(criteria);
            grdCampaign.DataSource = offers;
            grdCampaign.DataBind();

        }

        protected void btnOfferCancel_Click(object sender, EventArgs e)
        {
            // ScriptManager.RegisterStartupScript(Page, this.GetType(), "Cancel", "Cancel();", true);

            string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;
            if (currentPageFileName == "OfferTerminalGroupMapping.aspx")
            {
                var objEvent = (OfferTerminalGroupMapping)this.Page;
                objEvent.CloseOfferSearchPopUp();
            }
        }

        private void PopulateProperty()
        {
            string line = Session["LoginProperties"].ToString();
            TerminalOfferManager terminalOfferManager = new TerminalOfferManager();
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
            if (Session["PropertyIdOffer"] != null)
            {
                ddlProperty.SelectedValue = Session["PropertyIdOffer"].ToString();
            }

        }
        private void PopulateOfferType()
        {
            List<MasterOffer> offers = new EventManagementDal().GetOfferType();
            if (!offers.IsNullOrEmpty<MasterOffer>())
            {
                offers.Insert(0, new MasterOffer() { OfferTypeName = "Select", OfferTypeId = -1 });

                ddlOfferType.DataSource = offers;
                ddlOfferType.DataTextField = "OfferTypeName";
                ddlOfferType.DataValueField = "OfferTypeId";
                ddlOfferType.DataBind();
            }
        }

        private void PopulateOfferSubTypeDropDown()
        {
            if (Convert.ToInt32(ddlOfferType.SelectedValue) > 0)
            {
                ddlOfferSubType.Enabled = true;

            }
            else
            {
                ddlOfferSubType.Items.Clear();
                ddlOfferSubType.Items.Add(new ListItem { Text = "Select", Value = "-1" });
                ddlOfferSubType.SelectedIndex = 0;
                ddlOfferSubType.Enabled = false;
            }
        }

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
                    ddlOfferSubType.Enabled = true;
                }
            }
        }

        protected void btnOfferAdd_Click(object sender, EventArgs e)
        {
            if (grdCampaign.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord objgrd = grdCampaign.Behaviors.Selection.SelectedRows[0];

                string currentPageFileName = new FileInfo(this.Request.Url.LocalPath).Name;

                if (currentPageFileName == "OfferTerminalGroupMapping.aspx")
                {
                    var objEvent = (OfferTerminalGroupMapping)this.Page;
                    if (Convert.ToString(Session["Tag"]) == "ScheduleAddOffer")
                    {
                        //objEvent.ddlOfferNames.Text = objgrd.Items[2].Text;
                        objEvent.ddlOfferNames.SelectedValue = objgrd.Items[3].Text;
                        objEvent.DisplayTerminals(Convert.ToInt64(objgrd.Items[3].Text));
                    }
                    objEvent.CloseOfferSearchPopUp();
                }

            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearControlValue();
            grdCampaign.ClearDataSource();
            // grdCampaign.DataBind();
        }

        public void ClearControlValue()
        {
            txtCampaignName.Text = string.Empty;
            txtCampaignId.Text = string.Empty;
            txtOfferName.Text = string.Empty;
            txtCampaignId.Text = string.Empty;
            txtOfferId.Text = string.Empty;
            ddlOfferType.SelectedIndex = 0;
            ddlOfferSubType.SelectedIndex = 0;
            ddlOfferSubType.Enabled = false;
            //ddlProperty.SelectedIndex = 0;
            txtCampaginStartDate.Text = string.Empty;
            txtCampaginEndDate.Text = string.Empty;
            txtOfferStartDate.Text = string.Empty;
            txtOfferEndDate.Text = string.Empty;
        }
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

        protected void grdCampaign_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BindCampaignGrid();
        }

        protected void grdCampaign_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindCampaignGrid();
        }
    }
}