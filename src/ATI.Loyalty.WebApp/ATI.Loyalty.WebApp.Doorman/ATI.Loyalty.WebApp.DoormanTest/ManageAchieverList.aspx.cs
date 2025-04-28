using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Rewards.Data.Rules;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Rewards.Data.Achiever;
using ATI.Loyalty.WebApp.Entity;

namespace DoormanTest
{
    public partial class ManageAchieverList : System.Web.UI.Page
    {
        //GroupPermissionInfo objGroupPermission;
        //SessionInfo objSessionInfo;

        //enum Status { Active = 4, PendingApproval = 3, InDevelopment = 2, Inactive = 1 }
        //private AchieverDAL dal = new AchieverDAL();

        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (Session["GROUPPERMISSIONS"] != null)
        //    {
        //        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
        //        objSessionInfo = (SessionInfo)Session["UserSessionData"];
        //    }
        //    else
        //    {
        //        objGroupPermission = new GroupPermissionInfo();
        //        objGroupPermission.MANAGEACHIEVER = true;
        //        objSessionInfo = new SessionInfo();
        //        objSessionInfo.LoginName = "TEST";
        //        Session["GROUPPERMISSIONS"] = objGroupPermission;
        //        Session["UserSessionData"] = objSessionInfo;
        //    }
        //    if (!Page.IsPostBack)
        //    {
        //        btnActive_Click(null, null);
        //    }
        //}

        //private void DisplayGrid()
        //{
        //    Status one = (Status)Convert.ToInt32(Session["AchieverStatus"]);
        //    btnActive.ImageUrl = "~/Images/buttonActive.png";
        //    btnPendingApproval.ImageUrl = "~/Images/buttonAwaitingApproval.png";
        //    btnInDevelopment.ImageUrl = "~/Images/buttonInDevelopment.png";
        //    btnInactive.ImageUrl = "~/Images/buttonInactive.png";
        //    switch (one)
        //    {
        //        case Status.Active:
        //            btnActive.ImageUrl = "~/Images/buttonActive_ON.png";
        //            break;
        //        case Status.InDevelopment:
        //            btnInDevelopment.ImageUrl = "~/Images/buttonInDevelopment_ON.png";
        //            break;
        //        case Status.PendingApproval:
        //            btnPendingApproval.ImageUrl = "~/Images/buttonAwaitingApproval_ON.png";
        //            break;
        //        case Status.Inactive:
        //            btnInactive.ImageUrl = "~/Images/buttonInactive_ON.png";
        //            break;
        //    }

        //}

        //protected void btnAchieverEdit_Click(object sender, ImageClickEventArgs e)
        //{
        //    ImageButton btnEdit = sender as ImageButton;
        //    int RuleID = Convert.ToInt16(btnEdit.CommandArgument);

        //    Achiever two = (Achiever)((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).DataItem;

        //    GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
        //    Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
        //    Achiever one = (Achiever)gridRecord.DataItem;
        //    Response.Redirect(string.Format("ManageAchiever.aspx?ID={0}", one.ID));

        //}

        //protected void btnAchieverDelete_Click(object sender, ImageClickEventArgs e)
        //{
        //    ImageButton btnEdit = sender as ImageButton;
        //    GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
        //    Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
        //    Achiever one = (Achiever)gridRecord.DataItem;
        //    one.Status = 1;
        //    one.update = true;
        //    one.UpdatedBy = objSessionInfo.LoginName;
        //    dal.SaveAchiever(one);
        //    //BindGrid((Status)Convert.ToInt64(hidStatus.Value));
        //}

        //protected void btnAddAchiever_Click(object sender, ImageClickEventArgs e)
        //{
        //    Response.Redirect(string.Format("ManageAchiever.aspx?ID=0"));
        //}

        //#region Switching Tab
        //protected void btnActive_Click(object sender, ImageClickEventArgs e)
        //{
        //    Session["AchieverStatus"] = Convert.ToInt64(Status.Active);
        //    wdgList.ClearDataSource();
        //    wdgList.DataSourceID = "odsAchievers";
        //    wdgList.DataBind();
        //    DisplayGrid();

        //}
        //protected void btnPendingApproval_Click(object sender, ImageClickEventArgs e)
        //{
        //    Session["AchieverStatus"] = Convert.ToInt64(Status.PendingApproval);
        //    wdgList.ClearDataSource();
        //    wdgList.DataSourceID = "odsAchievers";
        //    wdgList.DataBind();
        //    DisplayGrid();
        //}
        //protected void btnInDevelopment_Click(object sender, ImageClickEventArgs e)
        //{
        //    Session["AchieverStatus"] = Convert.ToInt64(Status.InDevelopment);
        //    wdgList.ClearDataSource();
        //    wdgList.DataSourceID = "odsAchievers";
        //    wdgList.DataBind();
        //    DisplayGrid();

        //}
        //protected void btnInactive_Click(object sender, ImageClickEventArgs e)
        //{
        //    Session["AchieverStatus"] = Convert.ToInt64(Status.Inactive);
        //    wdgList.DataSourceID = "odsAchievers";
        //    wdgList.ClearDataSource();
        //    wdgList.DataBind();
        //    DisplayGrid();

        //}
        //#endregion
        //#region Edit/Delete Button Visibility
        //protected bool NotActive()
        //{
        //    return (Session["AchieverStatus"].ToString() != Convert.ToInt64(Status.Active).ToString());
        //}
        //protected bool NotInactive()
        //{
        //    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
        //    return (Session["AchieverStatus"].ToString() != Convert.ToInt64(Status.Inactive).ToString()) && objGroupPermission.MANAGEACHIEVER;
        //}
        //#endregion

        //protected void wdgList_InitializeRow(object sender, RowEventArgs e)
        //{
        //    ImageButton btnEdit = (ImageButton)e.Row.Items[3].FindControl("btnAchieverEdit");
        //    btnEdit.CommandArgument = e.Row.Items[0].Text;
        //}

    }
}