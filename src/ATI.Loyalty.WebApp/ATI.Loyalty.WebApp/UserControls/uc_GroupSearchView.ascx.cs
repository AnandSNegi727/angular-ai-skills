using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Filter.Group;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Groups = ATI.Loyalty.WebApp.Entity;


namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_GroupSearchView : BaseUserControl
    {
        #region Events & Delegates
        public delegate void OnSelectedIndexChangedEventHandler(object sender, EventArgs e);
        public event OnSelectedIndexChangedEventHandler SelectedIndexChanged;
        #endregion

        enum RowIndex
        {
            No = 0,
            GroupMasterID = 1,
            GroupName = 2,
            GroupTypeName = 3,
            ContactName = 4,
            StartDate = 5,
            EndDate = 6,
            Status = 7,
            Active = 8,
            GroupBenefitID = 9
        };

        public List<Groups.GroupModel> Groups
        {
            get => (ViewState["Groups"] != null) ? (List<Groups.GroupModel>)ViewState["Groups"] : new List<Groups.GroupModel>();
            set
            {
                ViewState["Groups"] = value;
            }
        }
        public List<Groups.GroupModel> SelectedGroups
        {
            get => (ViewState["SelectedGroups"] != null) ? (List<Groups.GroupModel>)ViewState["SelectedGroups"] : new List<Groups.GroupModel>();
            set
            {
                ViewState["SelectedGroups"] = value;
            }
        }

        public List<GroupCopyModel> CopiedGroups
        {
            get => (Session["CopiedGroups"] != null) ? (List<GroupCopyModel>)Session["CopiedGroups"] : new List<GroupCopyModel>();
            set
            {
                Session["CopiedGroups"] = value;
            }
        }
        public bool DisableStartDate { get; set; } = false;
        public bool DisableEndDate { get; set; } = false;
        public string GroupName { get => txtGroupName.Text; set => txtGroupName.Text = value; }
        public string ContactName { get => txtContactName.Text; set => txtContactName.Text = value; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool CheckBoxVisible { get; set; } = true;
        public bool StatusVisible { get; set; } = true;
        public bool PositiveActionVisible { get; set; } = true;
        public bool StatusEnabled { get; set; } = true;
        public bool StatusDataColumnVisible { get; set; } = true;
        public bool ActionVisible { get; set; } = true;
        public bool ActionHeaderVisible { get; set; } = true;
        public bool IsLandingPage { get; set; } = true;
        public List<int> GroupMasterIds
        {
            get => (ViewState["GroupMasterIds"] != null) ? (List<int>)ViewState["GroupMasterIds"] : new List<int>();
            set { ViewState["GroupMasterIds"] = value; }
        }
        public int SelectedGroupMasterId
        {
            get => (ViewState["SelectedGroupMasterId"] != null) ? (int)ViewState["SelectedGroupMasterId"] : 0;
            set { ViewState["SelectedGroupMasterId"] = value; }
        }
        public DateTime SelectedStartDate
        {
            get => (ViewState["SelectedStartDate"] != null) ? (DateTime)ViewState["SelectedStartDate"] : DateTime.MinValue;
            set { ViewState["SelectedStartDate"] = value; }
        }
        public bool IncludeExpiredGroups
        {
            get => (ViewState["IncludeExpiredGroups"] != null) ? (bool)ViewState["IncludeExpiredGroups"] : true;
            set { ViewState["IncludeExpiredGroups"] = value; }
        }
        public int SkipRecords
        {
            get => (ViewState["SkipRecords"] != null) ? (int)ViewState["SkipRecords"] : 0;
            set { ViewState["SkipRecords"] = value; }
        }
        public bool DownloadVisible { get; set; } = true;
        public int PageSize { get; set; } = 10;

        private const int PageVisible = 5;

        protected void Page_Load(object sender, EventArgs e)
        {
            LoadGroupSearch();
            if (!this.IsPostBack)
            {
                this.SetActiveUIStatus();
                this.SetUIGroupTypes();
                btnSearchResult_Click(sender, e);
                CopiedGroups = null;
                SelectedGroups = null;
            }
            else
            {
                BindCustomGrid(DBUtil.ListToDataTable<Groups.GroupModel>(Groups));
            }
        }
        public void ResetGroupSearch()
        {
            this.SetActiveUIStatus();
            this.SetUIGroupTypes();
            GroupName = string.Empty;
            ContactName = string.Empty;
            txtContactName.Text = string.Empty;
            txtGroupName.Text = string.Empty;
            txtStartDateGroup.Text = string.Empty;
            txtEndDateGroup.Text = string.Empty;
        }

        private void LoadGroupSearch()
        {
            LoggingManager.WriteDebug($"LoadGroupSearch :: uc_GroupSearchView :: Loading search criteria pagesize {PageSize} startdate {StartDate} end date {EndDate} groupmasterid " +
                $"{string.Join(",", this.GroupMasterIds)}");
            grid_GroupList.CheckBoxVisible = CheckBoxVisible;
            grid_GroupList.PageSize = PageSize;
            if (DisableStartDate)
            {
                spnPickerStartDate.Controls.Clear();
                spnPickerStartDate.Attributes.Add("class", "input-group-addon");
                txtStartDateGroup.Enabled = false;
            }
            if (DisableEndDate)
            {
                spnPickerEndDate.Controls.Clear();
                spnPickerEndDate.Attributes.Add("class", "input-group-addon");
                txtEndDateGroup.Enabled = false;
            }
            if (!string.IsNullOrEmpty(StartDate))
            {
                txtStartDateGroup.Text = StartDate;
            }
            if (!string.IsNullOrEmpty(EndDate))
            {
                txtEndDateGroup.Text = EndDate;
            }
            lblStatus.Visible = StatusVisible;
            ddlStatuses.Visible = StatusVisible;
            grid_GroupList.PositiveActionVisible = PositiveActionVisible;
            lblStatus.Enabled = StatusEnabled;
            ddlStatuses.Enabled = StatusEnabled;
            grid_GroupList.DownloadVisible = DownloadVisible;
            grid_GroupList.ActionHeaderVisible = ActionHeaderVisible;
        }


        public void btnSearchResult_Click(object sender, EventArgs e)
        {
            LoadGroupSearch();
            lblErrorMessage.Text = string.Empty;
            grid_GroupList.ClearDataSource();
            grid_GroupList.ResetPageIndex();
            SelectedGroupMasterId = 0;
            var startDate = this.GetUIDate(txtStartDateGroup);
            var endDate = this.GetUIDate(txtEndDateGroup);
            if (startDate > endDate)
            {
                lblErrorMessage.Text = Localize("EndDateValidation"); ;
            }
            else
            {
                Groups = new List<Groups.GroupModel>();
                this.BindGroups((PageVisible * grid_GroupList.PageSize) + 1, 0, GroupMasterIds);
            }
        }

        protected void grid_GroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow; 
                var rowIndex = gridView.SelectedIndex;
                BindCustomGrid(DBUtil.ListToDataTable<Groups.GroupModel>(Groups));
                SelectedGroupMasterId = Convert.ToInt32(gridView.SelectedRow.Cells[(int)RowIndex.GroupMasterID].Text);
                SelectedStartDate = Convert.ToDateTime(gridView.SelectedRow.Cells[(int)RowIndex.StartDate].Text);
                SelectedIndexChanged?.Invoke(sender, e);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occurred while selecting row in Groups' grid : {ex}");
            }
        }
        protected void grid_GroupList_ViewClicking(object sender, EventArgs e)
        {
            try
            {
                LinkButton viewGroupButttom = (LinkButton)sender;
                GridViewRow group = (GridViewRow)viewGroupButttom.NamingContainer;
                var id = group.Cells[(int)RowIndex.GroupMasterID].Text;
                CopiedGroups = null;
                Session["GroupMasterId"] = id;
                Response.Redirect($"ManageGroupDefinition.aspx?tab=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occurred while viewing row in Groups' grid : {ex}");
            }
        }

        protected void grid_GroupList_OnPageIndexChanging(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                gridView.SelectedIndex = -1;
                SelectedGroupMasterId = 0;
                int topRecords = this.GetTopRecordCount(gridView.PageSize, gridView.PageIndex, gridView.PagerSettings.PageButtonCount);
                int skip = Groups.Count;
                if (skip >= topRecords)
                {
                    BindCustomGrid(DBUtil.ListToDataTable<Groups.GroupModel>(Groups));
                }
                else
                {
                    this.BindGroups(PageVisible * gridView.PageSize, skip);
                }

            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindGroups(int topRecords, int skip = 0, List<int> groupMasterIds = null)
        {
            var groups = this.GetUIGroups(top: topRecords, skip: skip, groupMasterIds: groupMasterIds);
            if (groupMasterIds != null && groupMasterIds.Count > 0)
            {
                if (SelectedGroups == null || SelectedGroups.Count == 0)
                    SelectedGroups = groups.Where(x => groupMasterIds.Any(y => y == x.GroupMasterID)).ToList();
                else
                {
                    SelectedGroups.AddRange(groups.Where(x => groupMasterIds.Any(y => y == x.GroupMasterID)).ToList());
                }
            }
            SelectedGroups = SelectedGroups.DistinctBy(x => x.GroupMasterID).ToList();
            List<Groups.GroupModel> availableGroups = new List<Groups.GroupModel>();
            availableGroups.AddRange(Groups);
            availableGroups.AddRange(groups);
            Groups = availableGroups;
            BindCustomGrid(DBUtil.ListToDataTable<Groups.GroupModel>(Groups));
        }

        public void BindCustomGrid(DataTable data)
        {
            grid_GroupList.DownloadEnabled = data != null && data.Rows.Count > 0;
            grid_GroupList.DataSource = data;
            grid_GroupList.DataKeyNames = new string[] { "GroupMasterID" };
            grid_GroupList.DataBind();
        }

        protected void grid_GroupList_CheckBoxClick(object sender, GridViewPageEventArgs e)
        {

        }


        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRow = (HiddenField)data.FindControl("hdnRowIndex");
                CheckBox chkActive = (CheckBox)data.FindControl("chkActive");
                int.TryParse(hdnRow.Value, out int rowIndex);
                if (CopiedGroups == null)
                {
                    CopiedGroups = new List<GroupCopyModel>();
                }
                if (Groups?.Any() == true)
                {
                    Groups[rowIndex - 1].Active = !Groups[rowIndex - 1].Active;
                    var copiedGroups = (List<GroupCopyModel>)CopiedGroups;
                    copiedGroups.Add(new GroupCopyModel
                    {
                        GroupMasterID = Groups[rowIndex - 1].GroupMasterID,
                        GroupName = Groups[rowIndex - 1].GroupName,
                    });
                    CopiedGroups = copiedGroups.DistinctBy(x => x.GroupMasterID).ToList();
                    if (!Groups[rowIndex - 1].Active)
                    {
                        SelectedGroups.RemoveAll(x => x.GroupMasterID == Groups[rowIndex - 1].GroupMasterID);
                        CopiedGroups.RemoveAll(x => x.GroupMasterID == Groups[rowIndex - 1].GroupMasterID);
                    }
                    else
                    {
                        if (SelectedGroups == null || SelectedGroups.Count == 0)
                            SelectedGroups = Groups.Where(x => x.GroupMasterID == Groups[rowIndex - 1].GroupMasterID).ToList();
                        else
                            SelectedGroups.AddRange(Groups.Where(x => x.GroupMasterID == Groups[rowIndex - 1].GroupMasterID).ToList());
                    }
                }
                BindCustomGrid(DBUtil.ListToDataTable<Groups.GroupModel>(Groups));
                SelectedGroups = SelectedGroups.DistinctBy(x => x.GroupMasterID).ToList();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        protected void grid_GroupList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            switch (e.Row.RowType)
            {
                case DataControlRowType.Header:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupName].Visible = true;
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Visible = true;
                        e.Row.Cells[(int)RowIndex.ContactName].Visible = true;
                        e.Row.Cells[(int)RowIndex.StartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.EndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.Status].Visible = StatusDataColumnVisible;
                        e.Row.Cells[(int)RowIndex.GroupBenefitID].Visible = false;
                        e.Row.Cells[(int)RowIndex.Active].Visible = false;

                        e.Row.Cells[(int)RowIndex.GroupName].Width = Unit.Percentage(20);
                        e.Row.Cells[(int)RowIndex.GroupName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupName].Text = Localize("GroupName");

                        e.Row.Cells[(int)RowIndex.GroupTypeName].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.GroupTypeName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Text = Localize("GroupType");

                        e.Row.Cells[(int)RowIndex.ContactName].Width = Unit.Percentage(20);
                        e.Row.Cells[(int)RowIndex.ContactName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.ContactName].Text = Localize("ContactName");

                        e.Row.Cells[(int)RowIndex.StartDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.StartDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.StartDate].Text = Localize("StartDate");

                        e.Row.Cells[(int)RowIndex.EndDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.EndDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.EndDate].Text = Localize("EndDate");

                        e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.Status].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Status].Text = Localize("Status");
                    }
                    break;
                case DataControlRowType.Footer:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupName].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Visible = false;
                        e.Row.Cells[(int)RowIndex.ContactName].Visible = false;
                        e.Row.Cells[(int)RowIndex.StartDate].Visible = false;
                        e.Row.Cells[(int)RowIndex.EndDate].Visible = false;
                        e.Row.Cells[(int)RowIndex.Status].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupBenefitID].Visible = false;
                        e.Row.Cells[(int)RowIndex.Active].Visible = false;
                    }
                    break;
                case DataControlRowType.DataRow:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupMasterID].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupName].Visible = true;
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Visible = true;
                        e.Row.Cells[(int)RowIndex.ContactName].Visible = true;
                        e.Row.Cells[(int)RowIndex.StartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.EndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.Status].Visible = StatusDataColumnVisible;
                        e.Row.Cells[(int)RowIndex.GroupBenefitID].Visible = false;
                        e.Row.Cells[(int)RowIndex.Active].Visible = false;

                        e.Row.Cells[(int)RowIndex.GroupName].Width = Unit.Percentage(20);
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.ContactName].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.StartDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.EndDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);

                        e.Row.Cells[(int)RowIndex.GroupName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupTypeName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.ContactName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.StartDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.EndDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Status].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.GroupName].ToolTip = HttpUtility.HtmlDecode(e.Row.Cells[(int)RowIndex.GroupName].Text);
                        e.Row.Cells[(int)RowIndex.GroupTypeName].ToolTip = e.Row.Cells[(int)RowIndex.GroupTypeName].Text;
                        e.Row.Cells[(int)RowIndex.ContactName].ToolTip = string.IsNullOrWhiteSpace(e.Row.Cells[(int)RowIndex.ContactName].Text) ? string.Empty : e.Row.Cells[(int)RowIndex.ContactName].Text;
                        e.Row.Cells[(int)RowIndex.Status].Text = e.Row.Cells[(int)RowIndex.Status].Text.Equals("true", StringComparison.InvariantCultureIgnoreCase) ? Globalize("Active") : Globalize("Inactive");
                        if (e.Row.Cells[(int)RowIndex.GroupName].Text.Length > 22)
                        {
                            e.Row.Cells[(int)RowIndex.GroupName].Text = $@"{e.Row.Cells[(int)RowIndex.GroupName].Text.Substring(0, 20)}..";
                        }

                        if (e.Row.Cells[(int)RowIndex.GroupTypeName].Text.Length > 22)
                        {
                            e.Row.Cells[(int)RowIndex.GroupTypeName].Text = $@"{e.Row.Cells[(int)RowIndex.GroupTypeName].Text.Substring(0, 20)}..";
                        }

                        if (e.Row.Cells[(int)RowIndex.ContactName].Text.Length > 22)
                        {
                            e.Row.Cells[(int)RowIndex.ContactName].Text = $@"{e.Row.Cells[(int)RowIndex.ContactName].Text.Substring(0, 20)}..";
                        }
                        if (CheckBoxVisible)
                        {
                            CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                            chkActive.Checked = Groups.FirstOrDefault(x => x.GroupMasterID.ToString().Equals(e.Row.Cells[(int)RowIndex.GroupMasterID].Text)).Active;
                            chkActive.AddCssClass("ml-3");
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        public void ResetGridPageIndex()
        {
            grid_GroupList.ResetPageIndex();
        }

        private string GetUIGroupName()
        {
            return (txtGroupName.Text?.Trim().Equals(string.Empty) == true ? null : txtGroupName.Text?.Trim());
        }

        private string GetUIContactName()
        {
            return (txtContactName.Text?.Trim().Equals(string.Empty) == true ? null : txtContactName.Text?.Trim());
        }

        private void SetUIGroupTypes()
        {
            lstGroupTypeSearch.Items.Clear();
            try
            {
                IEnumerable<GroupType> groupTypes = ApiHelper.RestApiAccess.GetGroupTypes(new Models.BO.Filter.Group.GroupTypeFilter() { Active = true });
                foreach (var groupTypeItem in groupTypes)
                {
                    ListItem lsItem = new ListItem
                    {
                        Text = groupTypeItem.GroupTypeName,
                        Value = groupTypeItem.GroupTypeId.ToString(),
                        Selected = true
                    };
                    lstGroupTypeSearch.Items.Add(lsItem);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occured while fetching Group Types : {ex}");
            }
        }

        private List<int> GetUIGroupTypes()
        {
            List<int> groupTypeIds = new List<int>();
            var groupTypeSelectionCount = lstGroupTypeSearch.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            if (groupTypeSelectionCount > 0)
            {
                foreach (ListItem item in lstGroupTypeSearch.Items)
                {
                    if (item.Selected)
                    {
                        groupTypeIds.Add(Convert.ToInt32(item.Value));
                    }
                }
            }
            else
            {
                foreach (ListItem item in lstGroupTypeSearch.Items)
                {
                    groupTypeIds.Add(Convert.ToInt32(item.Value));
                }
            }
            return groupTypeIds;
        }


        private List<Groups.GroupModel> GetUIGroups(int top = 10000, int skip = 0, List<int> groupMasterIds = null)
        {
            if (SkipRecords > 0)
            {
                top = top + SkipRecords;
            }
            List<Groups.GroupModel> groups = new List<Groups.GroupModel>();
            GroupFilter groupFilter = new GroupFilter()
            {
                Active = this.GetUIStatuses(),
                ContactName = this.GetUIContactName(),
                EndDate = txtEndDateGroup.Text,
                GroupName = this.GetUIGroupName(),
                IncludeExpiredGroups = this.GetIncludeExpiredGroups(),
                StartDate = txtStartDateGroup.Text,
                Skip = skip,
                Top = top,
                GroupTypeIDs = this.GetUIGroupTypes(),
                GroupMasterIDs = groupMasterIds?.Count > 1 ? groupMasterIds?.Distinct().ToList() : groupMasterIds,
                IsLandingPage = IsLandingPage
            };
            LoggingManager.WriteDebug($"GetUIGroups :: uc_GroupSearchView :: Get Groups for filter start date {txtStartDateGroup.Text} end date {txtEndDateGroup.Text} groupmasterid {groupMasterIds} top {top} skip {skip}");
            var groupsData = ApiHelper.RestApiAccess.GetGroups(groupFilter).ToList<Group>();
            if(SkipRecords > 0 && groupsData !=  null && groupMasterIds != null)
            {
                groupsData.RemoveAll((x) => groupMasterIds.Contains(x.GroupMasterID));
            }
            groups = groupsData.Select(x => new Groups.GroupModel
            {
                GroupMasterID = x.GroupMasterID,
                Status = x.Active.GetValueOrDefault().ToString(),
                ContactName = x.ContactName,
                EndDate = x.EndDate.GetValueOrDefault().ToString("d", CultureInfo.InvariantCulture),
                StartDate = x.StartDate.GetValueOrDefault().ToString("d", CultureInfo.InvariantCulture),
                GroupName = x.GroupName,
                GroupTypeName = x.GroupTypeName,
                Active = (x.IsGroupAdded.HasValue) ? x.IsGroupAdded.Value : false,
            }).ToList();
            return groups;
        }

        private bool GetIncludeExpiredGroups()
        {
            return this.IsPostBack && IncludeExpiredGroups;
        }

        private bool? GetUIStatuses()
        {
            bool? status = null;
            switch (ddlStatuses.SelectedValue)
            {
                case "-1":
                    {
                        status = null;
                    }
                    break;
                case "1":
                    {
                        status = true;
                    }
                    break;
                case "0":
                    {
                        status = false;
                    }
                    break;
            }
            return status;
        }

        private void SetActiveUIStatus()
        {
            ddlStatuses.SelectedValue = "1";
        }

        private DateTime? GetUIDate(TextBox txtDate)
        {
            return (string.IsNullOrWhiteSpace(txtDate.Text)
                || !DateTime.TryParseExact(txtDate.Text, ATI.Loyalty.Models.Constants.DateTimeFormats.MM_dd_yyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime resolvedDate)) ?
                default(Nullable<DateTime>)
                : resolvedDate;
        }

        protected void grid_GroupList_lnkDownloadClick(object sender, EventArgs e)
        {
            List<Groups.GroupModel> groupModels = this.GetUIGroups(top: Int32.MaxValue);

            if (groupModels != null && groupModels.Any())
            {
                foreach (Groups.GroupModel item in groupModels)
                {
                    item.Status = item.Status.Equals("true", StringComparison.InvariantCultureIgnoreCase) ? Globalize("Active") : Globalize("Inactive");
                }

                grid_GroupList.DownloadGridData = DBUtil.ListToDataTable<Groups.GroupModel>(groupModels);

                //Removing unnecessary column
                grid_GroupList.DownloadGridData.Columns.Remove(RowIndex.GroupMasterID.GetDisplayName());
                grid_GroupList.DownloadGridData.Columns.Remove(RowIndex.Active.GetDisplayName());
                grid_GroupList.DownloadGridData.Columns.Remove(RowIndex.GroupBenefitID.GetDisplayName());

                //Renaming column
                grid_GroupList.DownloadGridData.Columns[RowIndex.GroupName.GetDisplayName()].ColumnName = Localize("GroupName");
                grid_GroupList.DownloadGridData.Columns[RowIndex.GroupTypeName.GetDisplayName()].ColumnName = Localize("GroupType");
                grid_GroupList.DownloadGridData.Columns[RowIndex.ContactName.GetDisplayName()].ColumnName = Localize("ContactName");
                grid_GroupList.DownloadGridData.Columns[RowIndex.StartDate.GetDisplayName()].ColumnName = Localize("StartDate");
                grid_GroupList.DownloadGridData.Columns[RowIndex.EndDate.GetDisplayName()].ColumnName = Localize("EndDate");
                grid_GroupList.DownloadGridData.Columns[RowIndex.Status.GetDisplayName()].ColumnName = Localize("Status");
            }
        }
    }
}