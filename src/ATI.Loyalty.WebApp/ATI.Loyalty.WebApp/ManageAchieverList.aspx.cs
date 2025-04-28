using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data.Achiever;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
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
        //        objGroupPermission.MANAGEACHIEVER = false;
        //        objSessionInfo = new SessionInfo();
        //        objSessionInfo.LoginName = "TEST";
        //    }
        //    if (!Page.IsPostBack)
        //    {
        //        if (Session["PlayerId"] != null)
        //            Session["PlayerId"] = null;

        //        btnActive_Click(null, null);
        //    }
        //    DisplayGrid();
        //}

        //private void DisplayGrid()
        //{
        //    Status one = (Status)Convert.ToInt64(hidStatus.Value);
        //    BindGrid(one);
        //    if (btnActive.CssClass.Contains("bg-color"))
        //        btnActive.RemoveCssClass("bg-color");
        //    if (btnPendingApproval.CssClass.Contains("bg-color"))
        //        btnPendingApproval.RemoveCssClass("bg-color");
        //    if (btnInDevelopment.CssClass.Contains("bg-color"))
        //        btnInDevelopment.RemoveCssClass("bg-color");
        //    if (btnInactive.CssClass.Contains("bg-color"))
        //        btnInactive.RemoveCssClass("bg-color");

        //    switch (one)
        //    {
        //        case Status.Active:
        //            btnActive.AddCssClass("bg-color");
        //            break;
        //        case Status.InDevelopment:
        //            btnInDevelopment.AddCssClass("bg-color");
        //            break;
        //        case Status.PendingApproval:
        //            btnPendingApproval.AddCssClass("bg-color");
        //            break;
        //        case Status.Inactive:
        //            btnInactive.AddCssClass("bg-color");
        //            break;
        //    }

        //}

        //private void BindGrid(Status one)
        //{
        //    wdgList.ClearDataSource();
        //    wdgList.DataSource = dal.ListAchievers(Convert.ToInt64(one));
        //    wdgList.DataBind();
        //}

        //protected void btnAchieverEdit_Click(object sender, ImageClickEventArgs e)
        //{
        //    ImageButton btnEdit = sender as ImageButton;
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
        //    BindGrid((Status)Convert.ToInt64(hidStatus.Value));
        //}

        //protected void btnAddAchiever_Click(object sender, ImageClickEventArgs e)
        //{
        //    Response.Redirect(string.Format("ManageAchiever.aspx?ID=0"));
        //}

        //#region Switching Tab
        //protected void btnActive_Click(object sender, EventArgs e)
        //{
        //    hidStatus.Value = Convert.ToInt64(Status.Active).ToString();
        //    DisplayGrid();

        //}
        //protected void btnPendingApproval_Click(object sender, EventArgs e)
        //{
        //    hidStatus.Value = Convert.ToInt64(Status.PendingApproval).ToString();
        //    DisplayGrid();
        //}
        //protected void btnInDevelopment_Click(object sender, EventArgs e)
        //{
        //    hidStatus.Value = Convert.ToInt64(Status.InDevelopment).ToString();
        //    DisplayGrid();

        //}
        //protected void btnInactive_Click(object sender, EventArgs e)
        //{
        //    hidStatus.Value = Convert.ToInt64(Status.Inactive).ToString();
        //    DisplayGrid();

        //}
        //#endregion
        //#region Edit/Delete Button Visibility
        //protected bool NotActive()
        //{
        //    return (hidStatus.Value != Convert.ToInt64(Status.Active).ToString());
        //}
        //protected bool NotInactive()
        //{
        //    return (hidStatus.Value != Convert.ToInt64(Status.Inactive).ToString()) && objGroupPermission.MANAGEACHIEVER;
        //}
        //protected string EditIcon()
        //{
        //    if (hidStatus.Value != Convert.ToInt64(Status.Active).ToString())
        //        return "~/Images/buttonEdit.png";
        //    else
        //        return "~/Images/buttonView.png";
        //}        
        //#endregion


    }

}