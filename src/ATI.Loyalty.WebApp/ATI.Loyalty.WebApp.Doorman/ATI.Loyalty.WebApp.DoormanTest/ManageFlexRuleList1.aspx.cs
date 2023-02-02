using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data.Rules;
using Infragistics.Web.UI.GridControls;

namespace DoormanTest
{
    public partial class ManageRewardsRuleList1 : System.Web.UI.Page
    {
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        //enum RuleStatus { Active, PendingApproval, InDevelopment, Inactive }
        //RulesDAL rulesDAL = new RulesDAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
            }
            else
            {
                objGroupPermission = new GroupPermissionInfo();
                objGroupPermission.MANAGEACHIEVER = true;
                objSessionInfo = new SessionInfo();
                objSessionInfo.LoginName = "TEST";
            }
            //if (!Page.IsPostBack)
            //{
            //    btnActive_Click(null, null);
            //}
            //DisplayGrid();
        }


        private void BindGrid(RuleStatus one)
        {
            Session["RuleStatus"] = Convert.ToInt64(one);
            this.wdgList.DataSourceID = "odsRule";
            //this.wdgList.DataBind();
        }

        protected void btnActive_Click(object sender, ImageClickEventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.Active).ToString();
            DisplayGrid();

        }

        private void DisplayGrid()
        {
            RuleStatus one = (RuleStatus)Convert.ToInt64(hidStatus.Value);
            BindGrid(one);
            btnActive.ImageUrl = "~/Images/buttonActive.png";
            btnPendingApproval.ImageUrl = "~/Images/buttonAwaitingApproval.png";
            btnInDevelopment.ImageUrl = "~/Images/buttonInDevelopment.png";
            btnInactive.ImageUrl = "~/Images/buttonInactive.png";
            switch (one)
            {
                case RuleStatus.Active:
                    btnActive.ImageUrl = "~/Images/buttonActive_ON.png";
                    break;
                case RuleStatus.InDevelopment:
                    btnInDevelopment.ImageUrl = "~/Images/buttonInDevelopment_ON.png";
                    break;
                case RuleStatus.PendingApproval:
                    btnPendingApproval.ImageUrl = "~/Images/buttonAwaitingApproval_ON.png";
                    break;
                case RuleStatus.Inactive:
                    btnInactive.ImageUrl = "~/Images/buttonInactive_ON.png";
                    break;
            }

        }

        protected void btnbtnRewardsRuleEdit_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton btnEdit = sender as ImageButton;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID={0}", one.RuleID));

        }

        protected void btnbtnRewardsRuleDelete_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton btnEdit = sender as ImageButton;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            RulesDAL rulesDal = new RulesDAL();
            rulesDal.DeleteRule(one.RuleID, objSessionInfo.LoginName, false);
            BindGrid((RuleStatus)Convert.ToInt64(hidStatus.Value));
        }

        protected void btnAddRewardsRule_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID=0"));
        }

        protected void btnPendingApproval_Click(object sender, ImageClickEventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.PendingApproval).ToString();
            DisplayGrid();
        }

        protected void btnInDevelopment_Click(object sender, ImageClickEventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.InDevelopment).ToString();
            DisplayGrid();

        }

        protected void btnInactive_Click(object sender, ImageClickEventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.Inactive).ToString();
            DisplayGrid();

        }

        protected bool NotActive()
        {
            return (hidStatus.Value != Convert.ToInt64(RuleStatus.Active).ToString());
        }
        protected bool NotInactive()
        {
            return (hidStatus.Value != Convert.ToInt64(RuleStatus.Inactive).ToString());
        }

        protected void btnDD_Click(object sender, EventArgs e)
        {
            RulesDAL rulesDal = new RulesDAL();
            rulesDal.UpdateRuleSortOrder(Convert.ToInt64(hidTargetID.Value), Convert.ToInt64(this.hidSourceID.Value), true);
            this.wdgList.DataSourceID = "odsRule";

        }

        protected void btnRewardsRuleEdit_Click(object sender, EventArgs e)
        {
            Button btnEdit = sender as Button;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID={0}", one.RuleID));
        }

        protected void btnRewardsRuleDelete_Click(object sender, EventArgs e)
        {
            Button btnEdit = sender as Button;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            RulesDAL rulesDal = new RulesDAL();
            rulesDal.DeleteRule(one.RuleID, objSessionInfo.LoginName, false);
            BindGrid((RuleStatus)Convert.ToInt64(hidStatus.Value));
        }



    }
}