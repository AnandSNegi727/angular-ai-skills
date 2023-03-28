using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Filter.Group;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_GroupSearchView : BaseUserControl
    {
        enum RowIndex 
        { 
            No = 0,
            GroupName = 1,
            GroupTypeName = 2,
            ContactName = 3,
            StartDate = 4,
            EndDate = 5,
            Active = 6,
            GroupMasterID = 7, 
            GroupTypeID = 8, 
            GroupAddress = 9, 
            GroupAttributesJson = 10, 
            GroupProperties = 11, 
            GroupHosts = 12, 
            UserID = 13, 
            MenuID = 14
        };
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                this.SetUIGroupTypes();
                this.SetGroupGrid();
                //this.LoadStatuses();
                //BindCustomGrid(DBUtil.ListToDataTable<GroupDefinition>(this.GetGroups()));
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

        }

        protected void grid_GroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;

                //row.Cells[(int)RowIndex.BucketViewID].Visible = false;
                //row.Cells[(int)RowIndex.ExpirationDays].Visible = false;
                //row.Cells[(int)RowIndex.TierBonusId].Visible = false;

                //gridView.HeaderRow.Cells[(int)RowIndex.BucketViewDisplayName].Text = Localize("BUCKET_NAME");
                //gridView.HeaderRow.Cells[(int)RowIndex.Bonus].Text = Localize("Bonus");

                //hdnRowIndex.Value = rowIndex.ToString();

                //ddlDefaultBuckets.SelectedValue = row.Cells[(int)RowIndex.BucketViewID].Text;
                //PopulateTierBonusValue();
                //TierBonusId = Convert.ToInt32(row.Cells[(int)RowIndex.TierBonusId].Text);
                //SetMessage(false, false, string.Empty);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        protected void uc_CustomGridview1_PageIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                //var row = gridView.SelectedRow;
                //var rowIndex = gridView.SelectedIndex;
                gridView.SelectedIndex = -1;
                int topRecords = this.GetTopRecordCount(gridView.PageSize, gridView.PageIndex, gridView.PageCount);
                this.SetGroupGrid(topRecords);

                //hdnRowIndex.Value = rowIndex.ToString();
                //gridView.HeaderRow.Cells[(int)RowIndex.BucketViewDisplayName].Text = Localize("BUCKET_NAME"); ;
                //gridView.HeaderRow.Cells[(int)RowIndex.Bonus].Text = Localize("Bonus");

            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void SetGroupGrid(int topRecords = 10000, int skip = 0)
        {
            var groups = this.GetUIGroups(top: topRecords, skip: skip);
            var groupDataTable = DBUtil.ListToDataTable<Group>(groups);
            groupDataTable.SetColumnsOrder
                (
                   nameof(RowIndex.No),
                   nameof(RowIndex.GroupName),
                   nameof(RowIndex.GroupTypeName),
                   nameof(RowIndex.ContactName),
                   nameof(RowIndex.StartDate),
                   nameof(RowIndex.EndDate),
                   nameof(RowIndex.Active),
                   nameof(RowIndex.GroupMasterID),
                   nameof(RowIndex.GroupTypeID),
                   nameof(RowIndex.GroupAddress),
                   nameof(RowIndex.GroupAttributesJson),
                   nameof(RowIndex.GroupProperties),
                   nameof(RowIndex.GroupHosts),
                   nameof(RowIndex.UserID),
                   nameof(RowIndex.MenuID)
                );
            grid_GroupList.DataSource = groupDataTable;
            grid_GroupList.DataKeyNames = new string[] { "GroupMasterID" };
            grid_GroupList.DataBind();
        }

        protected void grid_GroupList_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //BindCustomGrid(DBUtil.ListToDataTable<GroupDefinition>(this.GetGroups()));
            //BindTierBonus(Convert.ToInt64(lstTier.SelectedValue));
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
                //DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                //HiddenField hdnRow = (HiddenField)data.FindControl("hdnRowIndex");
                //int.TryParse(hdnRow.Value, out int rowIndex);

                //if (OverrideReason?.Any() == true)
                //{
                //    OverrideReason[rowIndex - 1].Active = !OverrideReason[rowIndex - 1].Active;
                //}
                //BindCustomGrid(ToDataTable(OverrideReason));
                //lblMessage.Text = Localize("PlsSaveChanges");
                //lblMessage.ForeColor = System.Drawing.Color.Green;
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
                        e.Row.Cells[(int)RowIndex.GroupTypeID].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupAddress].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupAttributesJson].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupProperties].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupHosts].Visible = false;
                        e.Row.Cells[(int)RowIndex.UserID].Visible = false;
                        e.Row.Cells[(int)RowIndex.MenuID].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupName].Visible = true;
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Visible = true;
                        e.Row.Cells[(int)RowIndex.ContactName].Visible = true;
                        e.Row.Cells[(int)RowIndex.StartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.EndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.Active].Visible = true;

                        e.Row.Cells[(int)RowIndex.GroupName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.GroupName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupName].Text = "Group Name";

                        e.Row.Cells[(int)RowIndex.GroupTypeName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.GroupTypeName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Text = "Group Type";

                        e.Row.Cells[(int)RowIndex.ContactName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.ContactName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.ContactName].Text = "Contact Name";

                        e.Row.Cells[(int)RowIndex.StartDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.StartDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.StartDate].Text = "Start Date";

                        e.Row.Cells[(int)RowIndex.EndDate].Width = Unit.Percentage(10);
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
                        e.Row.Cells[(int)RowIndex.GroupTypeID].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupAddress].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupAttributesJson].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupProperties].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupHosts].Visible = false;
                        e.Row.Cells[(int)RowIndex.UserID].Visible = false;
                        e.Row.Cells[(int)RowIndex.MenuID].Visible = false;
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
                        e.Row.Cells[(int)RowIndex.GroupTypeID].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupAddress].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupAttributesJson].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupProperties].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupHosts].Visible = false;
                        e.Row.Cells[(int)RowIndex.UserID].Visible = false;
                        e.Row.Cells[(int)RowIndex.MenuID].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupName].Visible = true;
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Visible = true;
                        e.Row.Cells[(int)RowIndex.ContactName].Visible = true;
                        e.Row.Cells[(int)RowIndex.StartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.EndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.Active].Visible = true;

                        e.Row.Cells[(int)RowIndex.GroupName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.GroupTypeName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.ContactName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.StartDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.EndDate].Width = Unit.Percentage(10);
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


        private List<Group> GetUIGroups(int top = 10000, int skip = 0)
        {
            List<Group> groups = new List<Group>();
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
            groups = ApiHelper.RestApiAccess.GetGroups(groupFilter).ToList<Group>();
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