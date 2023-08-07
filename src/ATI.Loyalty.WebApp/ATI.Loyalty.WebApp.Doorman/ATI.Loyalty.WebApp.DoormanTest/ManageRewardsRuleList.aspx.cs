using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Rewards.Data.Rules;
using ATI.Loyalty.WebApp.Entity;

namespace DoormanTest
{
    public partial class ManageRewardsRuleList : System.Web.UI.Page
    {
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        enum RuleStatus { Active, PendingApproval, InDevelopment, Inactive }
        RulesDAL rulesDAL = new RulesDAL();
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
                objGroupPermission.MANAGEACHIEVER = false;
                objSessionInfo = new SessionInfo();
                objSessionInfo.LoginName = "TEST";
            } 
            if (!Page.IsPostBack)
            {
                btnActive_Click(null, null);
            }
            DisplayGrid();
        }


        private void BindGrid(RuleStatus one)
        {

            bool? activeFlag = false;
            bool? viewableFlag = false;
            bool? editableFlag = false;

            switch (one)
            {
                case RuleStatus.Active:
                    activeFlag = true;
                    viewableFlag = true;
                    break;
                case RuleStatus.PendingApproval:
                    viewableFlag = true;
                    break;
                case RuleStatus.InDevelopment:
                    editableFlag = true;
                    viewableFlag = true;
                    break;
                case RuleStatus.Inactive:
                    break;
            }
            wdgList.ClearDataSource();
            wdgList.DataSource = rulesDAL.GetRules(activeFlag, editableFlag, viewableFlag, 200, 1);
            wdgList.DataBind();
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

        protected void btnRewardsRuleEdit_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton btnEdit = sender as ImageButton;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID={0}", one.RuleID));

        }

        protected void btnRewardsRuleDelete_Click(object sender, ImageClickEventArgs e)
        {
            ImageButton btnEdit = sender as ImageButton;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            Rule one = (Rule)gridRecord.DataItem;
            rulesDAL.DeleteRule(one.RuleID, objSessionInfo.LoginName, false);
            BindGrid((RuleStatus)Convert.ToInt64(hidStatus.Value));
        }

        protected void btnAddRewardsRule_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect(string.Format("ManageRewardsRule.aspx?ID=0"));
        }

        #region Switching Tab
        protected void btnActive_Click(object sender, ImageClickEventArgs e)
        {
            hidStatus.Value = Convert.ToInt64(RuleStatus.Active).ToString();
            DisplayGrid();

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
        #endregion
        #region Edit/Delete Button Visibility
        protected bool NotActive()
        {
            return (hidStatus.Value != Convert.ToInt64(RuleStatus.Active).ToString());
        }
        protected bool NotInactive()
        {
            return (hidStatus.Value != Convert.ToInt64(RuleStatus.Inactive).ToString());
        }
        #endregion


        protected void person_Drag(object sender, EventArgs e)
        {
           // int redord_id = 0;
            //if (int.TryParse(this.personId.Value, out redord_id))
            //{

            //    int j = Convert.ToInt16(Hidden3.Value);

            //    Person1 record = null;

            //    bool found = false;
            //    if (redord_id > 0)
            //    {

            //        foreach (Person1 myperson in _source)
            //        {

            //            if (myperson.Id == redord_id)
            //            {
            //                record = myperson;
            //                found = true;
            //                break;
            //            }

            //        }
            //        if (found)
            //        {
            //            this._source.Remove(record);
            //            this._source.Insert(j, record);
            //            this.wdgSource.DataSource = _source;
            //            //  this.wdgSource.DataBind();
            //        }
            //    }
            //}
        }


    }
}