using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_GroupSearchView : BaseUserControl
    {
        enum RowIndex { No = 0, GroupMasterId = 1, GroupName = 2, GroupType = 3, ContactName = 4, StartDate = 5, EndDate = 6, IsSelected = 7, Status = 8 };
        protected void Page_Load(object sender, EventArgs e)
        {
            this.LoadGroupTypes();
            this.LoadStatuses();
            BindCustomGrid(DBUtil.ListToDataTable<GroupDefinition>(this.GetGroups()));
        }

        private void LoadGroupTypes()
        {
            List<string> groupTypeNames = new List<string>()
            {
                "Corporate Reward",
                "Point Multiplier",
                "Offer Benifits",
            };
            lstGroupTypeSearch.DataSource = groupTypeNames;
            lstGroupTypeSearch.DataBind();
        }

        private void LoadStatuses()
        {
            List<string> statuses = new List<string>()
            {
                "Active",
                "Inactive"
            };

            lstStatuses.DataSource = statuses;
            lstStatuses.DataBind();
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
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;

                //hdnRowIndex.Value = rowIndex.ToString();
                //gridView.HeaderRow.Cells[(int)RowIndex.BucketViewDisplayName].Text = Localize("BUCKET_NAME"); ;
                //gridView.HeaderRow.Cells[(int)RowIndex.Bonus].Text = Localize("Bonus");

            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        protected void grid_GroupList_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindCustomGrid(DBUtil.ListToDataTable<GroupDefinition>(this.GetGroups()));
            //BindTierBonus(Convert.ToInt64(lstTier.SelectedValue));
        }

        protected void grid_GroupList_CheckBoxClick(object sender, GridViewPageEventArgs e)
        {
            BindCustomGrid(DBUtil.ListToDataTable<GroupDefinition>(this.GetGroups()));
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
                        e.Row.Cells[(int)RowIndex.GroupMasterId].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupName].Visible = true;
                        e.Row.Cells[(int)RowIndex.GroupType].Visible = true;
                        e.Row.Cells[(int)RowIndex.ContactName].Visible = true;
                        e.Row.Cells[(int)RowIndex.StartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.EndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.Status].Visible = true;
                        e.Row.Cells[(int)RowIndex.IsSelected].Visible = true;

                        e.Row.Cells[(int)RowIndex.GroupName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.GroupName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupName].Text = "Group Name";

                        e.Row.Cells[(int)RowIndex.GroupType].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.GroupType].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.GroupType].Text = "Group Type";

                        e.Row.Cells[(int)RowIndex.ContactName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.ContactName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.ContactName].Text = "Contact Name";

                        e.Row.Cells[(int)RowIndex.StartDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.StartDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.StartDate].Text = "Start Date";

                        e.Row.Cells[(int)RowIndex.EndDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.EndDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.EndDate].Text = "End Date";

                        e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.Status].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Status].Text = "Status";
                    }
                    break;
                case DataControlRowType.Footer:
                    {
                        e.Row.Cells[(int)RowIndex.GroupMasterId].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupName].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupType].Visible = false;
                        e.Row.Cells[(int)RowIndex.ContactName].Visible = false;
                        e.Row.Cells[(int)RowIndex.StartDate].Visible = false;
                        e.Row.Cells[(int)RowIndex.EndDate].Visible = false;
                        e.Row.Cells[(int)RowIndex.Status].Visible = false;
                        e.Row.Cells[(int)RowIndex.IsSelected].Visible = false;
                    }
                    break;
                case DataControlRowType.DataRow:
                    {
                        e.Row.Cells[(int)RowIndex.GroupMasterId].Visible = false;
                        e.Row.Cells[(int)RowIndex.GroupName].Visible = true;
                        e.Row.Cells[(int)RowIndex.GroupType].Visible = true;
                        e.Row.Cells[(int)RowIndex.ContactName].Visible = true;
                        e.Row.Cells[(int)RowIndex.StartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.EndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.Status].Visible = true;
                        e.Row.Cells[(int)RowIndex.IsSelected].Visible = true;

                        e.Row.Cells[(int)RowIndex.GroupName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.GroupName].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.IsSelected].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.IsSelected].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.GroupType].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.GroupType].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.ContactName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.ContactName].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.StartDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.StartDate].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.EndDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.EndDate].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.Status].CssClass = "text-left";


                        e.Row.Cells[(int)RowIndex.GroupName].ToolTip = e.Row.Cells[(int)RowIndex.GroupName].Text;
                        e.Row.Cells[(int)RowIndex.GroupType].ToolTip = e.Row.Cells[(int)RowIndex.GroupType].Text;
                        e.Row.Cells[(int)RowIndex.ContactName].ToolTip = e.Row.Cells[(int)RowIndex.ContactName].Text;

                        if (e.Row.Cells[(int)RowIndex.GroupName].Text.Length > 115)
                        {
                            e.Row.Cells[(int)RowIndex.GroupName].Text = $@"{e.Row.Cells[(int)RowIndex.GroupName].Text.Substring(0, 113)}..";
                        }

                        if (e.Row.Cells[(int)RowIndex.GroupType].Text.Length > 115)
                        {
                            e.Row.Cells[(int)RowIndex.GroupType].Text = $@"{e.Row.Cells[(int)RowIndex.GroupType].Text.Substring(0, 113)}..";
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

        private void BindCustomGrid(DataTable data)
        {
            grid_GroupList.DataSource = data;
            grid_GroupList.DataKeyNames = new string[] { "GroupMasterId" };
            grid_GroupList.DataBind();
        }

        private List<GroupDefinition> GetGroups()
        {
            List<GroupDefinition> groupDefinitions = new List<GroupDefinition>()
            {
                new GroupDefinition(){ GroupMasterId=1, ContactName = "Shivangi", EndDate=DateTime.Now.AddDays(20).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-20).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Loyalty", GroupType = "Doorman", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=2, ContactName = "Gaurav", EndDate=DateTime.Now.AddDays(30).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-30).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Onlink", GroupType = "Corporate Reward", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=3, ContactName = "Mayank", EndDate=DateTime.Now.AddDays(40).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-40).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Gamer", GroupType = "Doorman", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=4, ContactName = "Himanshu4", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=5, ContactName = "Himanshu5", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=6, ContactName = "Himanshu6", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=7, ContactName = "Himanshu7", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=8, ContactName = "Himanshu8", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=9, ContactName = "Himanshu9", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=10, ContactName = "Himanshu10", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=11, ContactName = "Himanshu11", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=12, ContactName = "Himanshu12", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=13, ContactName = "Himanshu13", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=14, ContactName = "Himanshu14", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
                new GroupDefinition(){ GroupMasterId=15, ContactName = "Himanshu15", EndDate=DateTime.Now.AddDays(50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), StartDate = DateTime.Now.AddDays(-50).ToString(GlobalConstants.dd_MM_yyyy_DateFormat), GroupName = "Aristocrat Incredible", GroupType = "Point Multiplier", Status = "Active" },
            };

            return groupDefinitions;
        }
    }

    public class GroupDefinition
    {
        public int GroupMasterId { get; set; }
        public string GroupName { get; set; }
        public string GroupType { get; set; }
        public string ContactName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool IsSelected { get; set; }
        public string Status { get; set; }
    }
}