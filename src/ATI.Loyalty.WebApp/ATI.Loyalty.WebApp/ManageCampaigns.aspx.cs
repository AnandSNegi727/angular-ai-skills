using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using DAL = BUSINESS.DAL;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageCampaigns : BasePage
    {
        #region Members
        readonly CampaignManagementManager _manager = new CampaignManagementManager();
        private SessionInfo objSessionInfo = new SessionInfo();
        GroupPermissionInfo _objGroupPermission;

        private const string NAME = "Name";
        private const string IDName = "ID";
        private const string CAMPAIGN_ID = "CampaignId";
        private const string MANAGE_CAMPAIGNS = "Manage Campaigns";
        private const string CAMPAIGN = "Campaign";


        long CampaignId
        {
            get { return (long)ViewState[CAMPAIGN_ID]; }
            set { ViewState[CAMPAIGN_ID] = value; }
        }
        #endregion

        #region Page Load Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            CommonPopup.ShowProceedButton = false;
            if (this.ValidatePageOnInitialization("MANAGECAMPAIGN", "MANAGE CAMPAIGN", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
            {


                if (!_objGroupPermission.UPDATECAMPAIGN)
                {
                    lnkAdd.Enabled = false;
                }

                if (_objGroupPermission.EDITCAMPAIGNSTATUS && _objGroupPermission.MODIFYOFFERS)
                {
                    btnModifyOffers.Enabled = true;
                }
                else
                    btnModifyOffers.Enabled = false;


                dvPrivate.Visible = _objGroupPermission.MANAGEPRIVATEOFFER;

                if (!Page.IsPostBack)
                {
                    BindStatus();
                    LoadPropertyData();
                    List<Campaign> campaignList = LoadCampaignData();
                    wdgCompaigns.DataSource = campaignList;
                    wdgCompaigns.DataBind();
                }

                if (!_objGroupPermission.COPYEXISTINGCAMPAIGN && !_objGroupPermission.COPYNEWCAMPAIGN)
                {
                    btnCopy.Visible = false;
                }
                else if (!_objGroupPermission.COPYNEWCAMPAIGN)
                {
                    rdNewCampaign.Visible = false;
                }
                else if (!_objGroupPermission.COPYEXISTINGCAMPAIGN)
                {
                    rdCopyCampaign.Visible = false;
                }
                else if (!_objGroupPermission.VIEWCAMPAIGN)
                {
                    btnView.Enabled = false;
                }
                else if (!_objGroupPermission.VIEWCAMPAIGNSEGMENT)
                {
                    btnViewCampaignSegment.Enabled = false;
                }
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region Methods
        private void LoadPropertyData()
        {
            chklstProperties.DataSource = _manager.GetAllUserAssociatedProperties(null, Session["AssignedProperties"].ToString());
            chklstProperties.DataValueField = GlobalConstants.PROPERTY_Id;
            chklstProperties.DataTextField = GlobalConstants.PROPERTY_NAME;
            chklstProperties.DataBind();
        }

        private List<Campaign> LoadCampaignData()
        {
            DAL.TransactionTypeDal dal = new DAL.TransactionTypeDal();
            string dateTimeOffeset = dal.GetDateTimeOffSet();

            var objCampaignSearch = new Campaign
            {
                CampaignCode = txtCampaignCodeFilter.Text,
                CampaignName = txtCampaignNameFilter.Text,
                OfferName = txtOfferNameFilter.Text,
                StartDate =
                    txtStartDateFilter.Text == string.Empty
                        ? (DateTime?)null
                        : Convert.ToDateTime(txtStartDateFilter.Text + " 00:00:00 "),
                EndDate =
                    txtEndDateFilter.Text == string.Empty ? (DateTime?)null : Convert.ToDateTime(txtEndDateFilter.Text + " 23:59:59 "),
                Status = string.Join(",", wddStatus.SelectedItems.Select(x => x.Value)),
                AdGroups = objSessionInfo.ADGroups
            };

            var chklist = string.Join(", ", chklstProperties.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
            objCampaignSearch.ProperityList = chklist == string.Empty ? null : chklist;

            if (dvPrivate.Visible)
            {
                if (ddlIsPrivate.SelectedIndex > 0)
                    objCampaignSearch.IsPrivate = ddlIsPrivate.SelectedValue == GlobalConstants.Yes ? true : false;
                else
                    objCampaignSearch.IsPrivate = null;
            }
            else
            {
                objCampaignSearch.IsPrivate = null;
            }

            List<Campaign> campaignList;
            campaignList = _manager.GetCampaignsFilterSearch(objCampaignSearch);
            if (objCampaignSearch.ProperityList != null)
                campaignList = campaignList.Where(x => x.ProperityList != string.Empty).ToList();
            return campaignList;
        }

        private void ResetAllFilters()
        {
            txtCampaignCodeFilter.Text = string.Empty;
            txtCampaignNameFilter.Text = string.Empty;
            txtOfferNameFilter.Text = string.Empty;
            txtStartDateFilter.Text = string.Empty;
            txtEndDateFilter.Text = string.Empty;
            ddlIsPrivate.SelectedIndex = 0;
            ClearStatus();
            int count = chklstProperties.Items.Count;
            for (var i = 0; i < count; i++)
            {
                chklstProperties.Items[i].Selected = false;
            }
        }

        private void ClearStatus()
        {
            wddStatus.ClearSelection();
            wddStatus.SelectedItemIndex = 0;
            wddStatus.SelectedItems.Clear();
            for (int i = 0; i < wddStatus.Items.Count; i++)
            {
                if (wddStatus.Items[i].Text.ToUpper() == "ACTIVE" || wddStatus.Items[i].Text.ToUpper() == "NEW")
                {
                    wddStatus.Items[i].Selected = true;
                }
            }
        }

        private void BindStatus()
        {
            wddStatus.DataSource = _manager.GetCampaignStatus(null);
            wddStatus.TextField = NAME;
            wddStatus.ValueField = IDName;
            wddStatus.DataBind();
            ClearStatus();
        }
        #endregion

        #region Buttons Events

        protected void linkbtnSearch_Click(object sender, EventArgs e)
        {
            List<Campaign> campaignList = LoadCampaignData();
            wdgCompaigns.ClearDataSource();
            wdgCompaigns.DataSource = campaignList;
            wdgCompaigns.DataBind();
        }

        protected void lnkAdd_OnClick(object sender, EventArgs e)
        {
            Response.Redirect("ManageCampaignEdit.aspx", false);
        }

        protected void LinkbtnClearFilters_Click(object sender, EventArgs e)
        {
            ResetAllFilters();
            List<Campaign> campaignList = LoadCampaignData();
            wdgCompaigns.DataSource = campaignList;
            wdgCompaigns.DataBind();
        }

        protected void lnkRefresh_Click(object sender, EventArgs e)
        {
            List<Campaign> campaignList = LoadCampaignData();
            wdgCompaigns.DataSource = campaignList;
            wdgCompaigns.DataBind();
        }

        static long campaignId = -1;
        protected void btnCopy_Click(object sender, EventArgs e)
        {
            if (wdgCompaigns.Behaviors.Selection.SelectedRows.Count == 0)
                return;

            //Clear off the grid.
            grdCampaign.DataSource = new DataTable();
            grdCampaign.DataBind();
            updatePanelCampaignGrid.Update();

            if ((rdNewCampaign.Visible) || (rdNewCampaign.Visible && rdCopyCampaign.Visible))
            {
                rdCopyCampaign.Checked = false;
                rdNewCampaign.Checked = true;
                ddlCampaign.Enabled = false;
                btnCopyCampaign.Text = GlobalConstants.OK_BUTTON_TEXT;

                if (!rdCopyCampaign.Visible)
                {
                    ddlCampaign.Visible = false;
                }

                UpdateDdlCampaign.Update();
            }
            else
            {
                rdCopyCampaign.Checked = true;
                rdNewCampaign.Checked = false;
                ddlCampaign.Enabled = true;
                btnCopyCampaign.Text = GlobalConstants.COPY_BUTTON_TEXT;
                UpdateDdlCampaign.Update();
            }
            string headerText = string.Empty;

            if (wdgCompaigns.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord record = wdgCompaigns.Behaviors.Selection.SelectedRows[0];
                var recordKey = record.DataKey;
                campaignId = Convert.ToInt64(recordKey[0]);
                headerText = $"{GlobalConstants.COPY_BUTTON_TEXT} {CAMPAIGN} - {record.Items[1].Text}";
            }
            else
            {
                headerText = $"{GlobalConstants.COPY_BUTTON_TEXT} {CAMPAIGN}";
            }

            PopulateCampaignDropdown();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), MANAGE_CAMPAIGNS, "showModalPopup( '" + headerText + "');", true);
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            if (wdgCompaigns.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgCompaigns.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                long campaignId = Convert.ToInt64(onekey[0]);
                Response.Redirect("ManageCampaignEdit.aspx?Campid=" + campaignId + "&mode=View", false);
            }
        }

        protected void btnViewCampaignSegment_Click(object sender, EventArgs e)
        {
            if (wdgCompaigns.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgCompaigns.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                long campaignId = Convert.ToInt64(onekey[0]);
                Response.Redirect("ManageSegment.aspx?cid=" + campaignId, false);
            }
        }

        #endregion

        #region Grid Events
        protected void wdgCompaigns_PageIndexChanged(object sender, PagingEventArgs e)
        {
            List<Campaign> campaignList = LoadCampaignData();
            wdgCompaigns.DataSource = campaignList;
            wdgCompaigns.DataBind();
        }

        protected void wdgCompaigns_OnDataFiltering(object sender, FilteringEventArgs e)
        {
            List<Campaign> campaignList = LoadCampaignData();
            wdgCompaigns.DataSource = campaignList;
            wdgCompaigns.DataBind();
        }
        #endregion

        protected void btnCopyCampaign_Click(object sender, EventArgs e)
        {
            if (btnCopyCampaign.Text.Equals(GlobalConstants.OK_BUTTON_TEXT, StringComparison.InvariantCultureIgnoreCase))
            {
                if (wdgCompaigns.Behaviors.Selection.SelectedRows.Count > 0)
                {
                    string CopyType = string.Empty;
                    if (rdNewCampaign.Checked)
                        CopyType = "NewCampaign";
                    else
                        CopyType = "ExistingCampaign";

                    Response.Redirect("ManageCampaignEdit.aspx?Campid=" + campaignId + "&mode=Copy&CopyType=" + CopyType + "", false);
                }
            }
            if (btnCopyCampaign.Text.Equals(GlobalConstants.COPY_BUTTON_TEXT, StringComparison.InvariantCultureIgnoreCase))
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
                if (grdCampaign.Rows.Count > 0)
                {
                    foreach (GridViewRow row in grdCampaign.Rows)
                    {
                        if (SegmentDictionary[row.Cells[0].Text.Trim()].ToSegmentID != null)
                        {
                            _manager.CopyOffersBySegmentId(campaignId, Convert.ToInt64(ddlCampaign.SelectedValue), SegmentDictionary[row.Cells[0].Text.Trim()].SegmentID, SegmentDictionary[row.Cells[0].Text.Trim()].ToSegmentID, objSessionInfo.LoginName, Session["AssignedProperties"].ToString());
                        }
                        else if (((CheckBox)row.FindControl("chkInclude")).Checked)
                        {
                            _manager.CopyOffersBySegmentId(campaignId, Convert.ToInt64(ddlCampaign.SelectedValue), SegmentDictionary[row.Cells[0].Text.Trim()].SegmentID, SegmentDictionary[row.Cells[0].Text.Trim()].ToSegmentID, objSessionInfo.LoginName, Session["AssignedProperties"].ToString());
                        }
                    }
                    // Inserting valuein BCO Package 
                    _manager.CopyBcoPackage(campaignId, Convert.ToInt64(ddlCampaign.SelectedValue));

                    Response.Redirect("ManageSegment.aspx?cid=" + Convert.ToInt64(ddlCampaign.SelectedValue), false);
                }
            }
        }

        protected void bntCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), MANAGE_CAMPAIGNS, "hideModalPopup();", true);
        }

        protected void rdNewCampaign_CheckedChanged(object sender, EventArgs e)
        {
            btnCopyCampaign.Text = GlobalConstants.OK_BUTTON_TEXT;
            btnCopyCampaign.Visible = true;

            if (rdNewCampaign.Checked)
            {
                ddlCampaign.Enabled = false;
                UpdateDdlCampaign.Update();

                grdCampaign.DataSource = new DataTable();
                grdCampaign.DataBind();
                updatePanelCampaignGrid.Update();
            }
        }

        protected void rdCopyCampaign_CheckedChanged(object sender, EventArgs e)
        {
            btnCopyCampaign.Text = GlobalConstants.COPY_BUTTON_TEXT;

            if (rdCopyCampaign.Checked)
            {
                ddlCampaign.Enabled = true;
                UpdateDdlCampaign.Update();
            }

            PopulateCampaignGrid();
        }

        protected void grdCampaign_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnStatus = (HiddenField)e.Row.FindControl("hdnStatus");
                Image imgStatus = (Image)e.Row.FindControl("imgStatus");
                CheckBox chkInclude = (CheckBox)e.Row.FindControl("chkInclude");
                chkInclude.Visible = false;
                if (hdnStatus != null)
                {
                    string strStatus = hdnStatus.Value.ToString();
                    if (strStatus.ToLower() == "true" || strStatus.ToLower() == "1")
                    {
                        imgStatus.ImageUrl = "~/Images/tick.png";
                    }
                    else
                    {
                        imgStatus.ImageUrl = "~/Images/cross1.png";
                        chkInclude.Visible = true;
                    }
                }
            }
        }
        private static Dictionary<string, SegmentCompare> SegmentDictionary = null;
        private void PopulateCampaignGrid()
        {
            long campaignValue = -1;

            grdCampaign.DataSource = new DataTable();
            grdCampaign.DataBind();

            if (Int64.TryParse(ddlCampaign.SelectedValue, out campaignValue))
            {
                List<SegmentCompare> segmentComparisonList = _manager.GetSegmentComparisons(campaignId, campaignValue);
                if (segmentComparisonList != null)
                {
                    SegmentDictionary = new Dictionary<string, SegmentCompare>();
                    foreach (var compare in segmentComparisonList)
                    {
                        if (!SegmentDictionary.ContainsKey(compare.SegmentName))
                            SegmentDictionary.Add(compare.SegmentName, compare);
                    }
                }
                grdCampaign.DataSource = segmentComparisonList;
                grdCampaign.DataBind();

                if (segmentComparisonList == null || !segmentComparisonList.Any())
                {
                    btnCopyCampaign.Visible = false;
                }
            }

            updatePanelCampaignGrid.Update();
        }

        private void PopulateCampaignDropdown()
        {
            ddlCampaign.DataSource = _manager.GetAllActiveCampaigns().Where(x => x.CampaignID != campaignId);
            ddlCampaign.DataValueField = "CampaignID";
            ddlCampaign.DataTextField = "CampaignName";
            ddlCampaign.DataBind();
            ddlCampaign.Items.Insert(0, "Select Campaign");
        }

        protected void ddlCampaign_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateCampaignGrid();
        }

        protected void wdgCompaigns_InitializeRow(object sender, RowEventArgs e)
        {
            if (Convert.ToString(e.Row.Items[wdgCompaigns.Columns.FromKey("Status").Index].Value) == "Suspended")
            {
                e.Row.Items[wdgCompaigns.Columns.FromKey("Status").Index].CssClass = "ChangeStatueColorRed";
            }
            else
            {
                e.Row.Items[wdgCompaigns.Columns.FromKey("Status").Index].CssClass = "ChangeStatueColorBlack";
            }

            if ((Convert.ToString(e.Row.Items[wdgCompaigns.Columns.FromKey("Status").Index].Value) == "Suspended") || (Convert.ToString(e.Row.Items[wdgCompaigns.Columns.FromKey("Status").Index].Value) == "Expired") || (Convert.ToString(e.Row.Items[wdgCompaigns.Columns.FromKey("Status").Index].Value) == "Inactive"))
            {
                btnModifyOffers.Enabled = false;
            }
            else
            {
                if (_objGroupPermission.MODIFYOFFERS)
                    btnModifyOffers.Enabled = true;
                else
                    btnModifyOffers.Enabled = false;
            }
        }

        protected void btnModifyOffers_Click(object sender, EventArgs e)
        {
            if (wdgCompaigns.Behaviors.Selection.SelectedRows.Count > 0)
            {
                GridRecord one = wdgCompaigns.Behaviors.Selection.SelectedRows[0];
                var onekey = one.DataKey;
                long campaignId = Convert.ToInt64(onekey[0]);
                var status = wdgCompaigns.Behaviors.Selection.SelectedRows[0].Items[7].Text;
                if ((status == "Suspended") || (status == "Expired") || (status == "Inactive"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Please select another campaign.',0);", true);
                }
                else
                {
                    Response.Redirect("ManageCampaignMasterOfferEdit.aspx?cid=" + campaignId, false);
                }
            }

        }

    }
}
