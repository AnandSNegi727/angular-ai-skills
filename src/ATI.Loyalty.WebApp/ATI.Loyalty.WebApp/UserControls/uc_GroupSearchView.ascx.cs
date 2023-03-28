using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Filter.Group;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI.WebControls;
using Groups = ATI.Loyalty.WebApp.Entity;
namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_GroupSearchView : BaseUserControl
    {
        enum RowIndex
        {
            No = 0,
            GroupMasterID = 1,
            GroupName = 2,
            GroupTypeName = 3,
            ContactName = 4,
            StartDate = 5,
            EndDate = 6,
            Active = 7,
        };

        private List<Groups.GroupManagement> Groups
        {
            get => (ViewState["Groups"] != null) ? (List<Groups.GroupManagement>)ViewState["Groups"] : new List<Groups.GroupManagement>();
            set => ViewState["Groups"] = value;
        }
        private const int PageVisible = 5;        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                this.SetUIGroupTypes();
                btnSearchResult_Click(sender, e);
            }
            else
            {
                BindCustomGrid(ToDataTable(Groups));
            }
        }

        protected void groupsTab_OnClick(object sender, EventArgs e)
        {

        }

        protected void masterOptionTab_OnClick(object sender, EventArgs e)
        {

        }


        protected void btnAddGroup_Click(object sender, EventArgs e)
        {

        }


        protected void txtStartDate_OnTextChanged(object sender, EventArgs e)
        {

        }


        protected void btnSearchResult_Click(object sender, EventArgs e)
        {
            Groups = new List<Groups.GroupManagement>();
            grid_GroupList.ClearDataSource();
            grid_GroupList.ResetPageIndex();
            this.BindGroups((PageVisible * grid_GroupList.PageSize) + 1);
        }

        protected void grid_GroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;
                BindCustomGrid(ToDataTable(Groups));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void grid_GroupList_OnPageIndexChanging(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                gridView.SelectedIndex = -1;
                int topRecords = this.GetTopRecordCount(gridView.PageSize, gridView.PageIndex, gridView.PagerSettings.PageButtonCount);
                int skip = Groups.Count;
                if (skip >= topRecords)
                {
                    BindCustomGrid(ToDataTable(Groups));
                }
                else
                {                    
                    this.BindGroups(topRecords, skip);
                }

            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindGroups(int topRecords, int skip = 0)
        {
            var groups = this.GetUIGroups(top: topRecords, skip: skip);
            List<Groups.GroupManagement> availableGroups = new List<Groups.GroupManagement>();
            availableGroups.AddRange(Groups);
            availableGroups.AddRange(groups);
            Groups = availableGroups;
            BindCustomGrid(ToDataTable(Groups));
        }

        private DataTable ReorderTable(DataTable table, params String[] columns)
        {
            if (columns.Length != table.Columns.Count)
                ErrorLoggerDAL.ErrorLog("ReorderTable", this.GetType().Name, Localize("COLUMN_COUNT"));

            for (int i = 0; i < columns.Length; i++)
            {
                table.Columns[columns[i]].SetOrdinal(i);
            }
            return table;
        }

        private void BindCustomGrid(DataTable data)
        {
            String[] columns = { RowIndex.GroupMasterID.GetDisplayName(), RowIndex.GroupName.GetDisplayName(), RowIndex.GroupTypeName.GetDisplayName(), RowIndex.ContactName.GetDisplayName(), RowIndex.StartDate.GetDisplayName(), RowIndex.EndDate.GetDisplayName(), RowIndex.Active.GetDisplayName() };
            var formattedData = ReorderTable(data, columns);
            grid_GroupList.DataSource = formattedData;
            grid_GroupList.DataKeyNames = new string[] { "GroupMasterID" };
            grid_GroupList.DataBind();
        }

        private DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        protected void grid_GroupList_CheckBoxClick(object sender, GridViewPageEventArgs e)
        {
            //BindCustomGrid(DBUtil.ListToDataTable<GroupDefinition>(this.GetGroups()));
            //BindTierBonus(Convert.ToInt64(lstTier.SelectedValue));
        }


        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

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
                        e.Row.Cells[(int)RowIndex.Active].Visible = true;

                        e.Row.Cells[(int)RowIndex.GroupName].Width = Unit.Percentage(20);
                        e.Row.Cells[(int)RowIndex.GroupName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupName].Text = "Group Name";

                        e.Row.Cells[(int)RowIndex.GroupTypeName].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.GroupTypeName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Text = "Group Type";

                        e.Row.Cells[(int)RowIndex.ContactName].Width = Unit.Percentage(20);
                        e.Row.Cells[(int)RowIndex.ContactName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.ContactName].Text = "Contact Name";

                        e.Row.Cells[(int)RowIndex.StartDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.StartDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.StartDate].Text = "Start Date";

                        e.Row.Cells[(int)RowIndex.EndDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.EndDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.EndDate].Text = "End Date";

                        e.Row.Cells[(int)RowIndex.Active].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.Active].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Active].Text = "Status";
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
                        e.Row.Cells[(int)RowIndex.Active].Visible = true;

                        e.Row.Cells[(int)RowIndex.GroupName].Width = Unit.Percentage(20);
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.ContactName].Width = Unit.Percentage(20);
                        e.Row.Cells[(int)RowIndex.StartDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.EndDate].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.Active].Width = Unit.Percentage(10);

                        e.Row.Cells[(int)RowIndex.GroupName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupTypeName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.ContactName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.StartDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.EndDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Active].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.GroupName].ToolTip = e.Row.Cells[(int)RowIndex.GroupName].Text;
                        e.Row.Cells[(int)RowIndex.GroupTypeName].ToolTip = e.Row.Cells[(int)RowIndex.GroupTypeName].Text;
                        e.Row.Cells[(int)RowIndex.ContactName].ToolTip = e.Row.Cells[(int)RowIndex.ContactName].Text;
                        e.Row.Cells[(int)RowIndex.StartDate].Text = string.Format("{0:d}", e.Row.Cells[(int)RowIndex.StartDate].Text);
                        e.Row.Cells[(int)RowIndex.StartDate].Text = string.Format("{0:d}", e.Row.Cells[(int)RowIndex.StartDate].Text);
                        e.Row.Cells[(int)RowIndex.Active].Text = e.Row.Cells[(int)RowIndex.Active].Text.Equals("true", StringComparison.InvariantCultureIgnoreCase) ? "Active" : "Inactive";
                        if (e.Row.Cells[(int)RowIndex.GroupName].Text.Length > 115)
                        {
                            e.Row.Cells[(int)RowIndex.GroupName].Text = $@"{e.Row.Cells[(int)RowIndex.GroupName].Text.Substring(0, 113)}..";
                        }

                        if (e.Row.Cells[(int)RowIndex.GroupTypeName].Text.Length > 115)
                        {
                            e.Row.Cells[(int)RowIndex.GroupTypeName].Text = $@"{e.Row.Cells[(int)RowIndex.GroupTypeName].Text.Substring(0, 113)}..";
                        }

                        if (e.Row.Cells[(int)RowIndex.ContactName].Text.Length > 115)
                        {
                            e.Row.Cells[(int)RowIndex.ContactName].Text = $@"{e.Row.Cells[(int)RowIndex.ContactName].Text.Substring(0, 113)}..";
                        }
                    }
                    break;
                default:
                    break;
            }
        }



        private string GetUIGroupName()
        {
            return (txtGroupName.Text?.Trim().Equals(string.Empty) == true ? null : txtGroupName.Text?.Trim());
        }

        private void SetUIGroupName(string groupName = null)
        {
            txtGroupName.Text = groupName;
        }

        private string GetUIContactName()
        {
            return (txtContactName.Text?.Trim().Equals(string.Empty) == true ? null : txtContactName.Text?.Trim());
        }

        private void SetUIContactName(string contactName = null)
        {
            txtContactName.Text = contactName;
        }

        private void SetUIGroupTypes()
        {
            lstGroupTypeSearch.Items.Clear();
            try
            {
                IEnumerable<GroupType> groupTypes = ApiHelper.RestApiAccess.GetGroupTypes(new Models.BO.Filter.Group.GroupTypeFilter());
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

        private List<short> GetUIGroupTypes()
        {
            List<short> groupTypeIds = new List<short>();
            var groupTypeSelectionCount = lstGroupTypeSearch.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            if (groupTypeSelectionCount > 0)
            {
                foreach (ListItem item in lstGroupTypeSearch.Items)
                {
                    if (item.Selected)
                    {
                        groupTypeIds.Add(Convert.ToInt16(item.Value));
                    }
                }
            }
            else
            {
                foreach (ListItem item in lstGroupTypeSearch.Items)
                {
                    groupTypeIds.Add(Convert.ToInt16(item.Value));
                }
            }
            return groupTypeIds;
        }


        private List<Groups.GroupManagement> GetUIGroups(int top = 10000, int skip = 0)
        {
            List<Groups.GroupManagement> groups = new List<Groups.GroupManagement>();
            GroupFilter groupFilter = new GroupFilter()
            {
                Active = this.GetUIStatuses(),
                ContactName = this.GetUIContactName(),
                EndDate = this.GetUIDate(txtEndDate),
                GroupName = this.GetUIGroupName(),
                IncludeExpiredGroups = this.GetIncludeExpiredGroups(),
                StartDate = this.GetUIDate(txtStartDate),
                Skip = skip,
                Top = top,
                GroupTypeIDs = this.GetUIGroupTypes()
            };
            var groupsData = ApiHelper.RestApiAccess.GetGroups(groupFilter).ToList<Group>();
            groups = groupsData.Select(x => new Groups.GroupManagement
            {
                GroupMasterID = x.GroupMasterID,
                Active = x.Active,
                ContactName = x.ContactName,
                EndDate = x.EndDate.Value.Date,
                StartDate = x.StartDate.Value.Date,
                GroupName = x.GroupName,
                GroupTypeName = x.GroupTypeName
            }).ToList();
            return groups;
        }

        private bool GetIncludeExpiredGroups()
        {
            return this.IsPostBack;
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

        private DateTimeOffset? GetUIDate(TextBox txtDate)
        {
            return (string.IsNullOrWhiteSpace(txtDate.Text)
                || !DateTimeOffset.TryParse(txtDate.Text, out DateTimeOffset resolvedDate)) ?
                default(Nullable<DateTimeOffset>)
                : resolvedDate;
        }

        private void NullifyUIDate(TextBox txtDate)
        {
            txtDate.Text = null;
        }


    }
}