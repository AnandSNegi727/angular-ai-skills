using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data.Prize;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Sql;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageAwardInventory : System.Web.UI.Page
    {
        //GroupPermissionInfo objGroupPermission;
        //SessionInfo objSessionInfo;
        //SqlDbConnectFactory conn;

        //#region ALL CODE
        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    string LoyaltyConnString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
        //    conn = new SqlDbConnectFactory(LoyaltyConnString);
        //    if (Session["GROUPPERMISSIONS"] != null)
        //    {
        //        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
        //        objSessionInfo = (SessionInfo)Session["UserSessionData"];
        //    }
        //    if (!Page.IsPostBack)
        //    {

        //        BindPrizeTypeANDPrizeTypeFilter();
        //        BindUntilFromANDRollingStartType();
        //        BindPrizeExpirationType();
        //        BindRollingPeriodType();
        //        BindRelativeFromANDToPeriod();
        //        SearchPrize();
        //    }
        //    lblMessage.Text = "";
        //}

        //#region Binding Data Lookup
        //private void BindPrizeTypeANDPrizeTypeFilter()
        //{
        //    PrizeDAL dal = new PrizeDAL(conn);
        //    List<PrizeType> list = dal.GetPrizeTypeList(null);
        //    ddlPrizeType.DataSource = list;
        //    ddlPrizeType.DataTextField = "Name";
        //    ddlPrizeType.DataValueField = "PrizeTypeID";
        //    ddlPrizeType.DataBind();

        //    PrizeType all = new PrizeType();
        //    all.PrizeTypeID = 0;
        //    all.Name = "";
        //    list.Insert(0, all);
        //    ddlPrizeTypeFilter.DataSource = list;
        //    ddlPrizeTypeFilter.DataTextField = "Name";
        //    ddlPrizeTypeFilter.DataValueField = "PrizeTypeID";
        //    ddlPrizeTypeFilter.DataBind();

        //}
        //private void BindUntilFromANDRollingStartType()
        //{
        //    PrizeDAL dal = new PrizeDAL(conn);
        //    List<ExpirationStartType> list = dal.GetExpirationStartTypeList();
        //    ddlUntilFrom.DataSource = list;
        //    ddlUntilFrom.DataTextField = "Name";
        //    ddlUntilFrom.DataValueField = "ID";
        //    ddlUntilFrom.DataBind();
        //    ddlRollingStartType.DataSource = list;
        //    ddlRollingStartType.DataTextField = "Name";
        //    ddlRollingStartType.DataValueField = "ID";
        //    ddlRollingStartType.DataBind();

        //}
        //private void BindPrizeExpirationType()
        //{
        //    PrizeDAL dal = new PrizeDAL(conn);
        //    List<PrizeExpirationType> list = dal.GetPrizeExpirationTypeList();
        //    ddlPrizeExpirationType.DataSource = list;
        //    ddlPrizeExpirationType.DataTextField = "Name";
        //    ddlPrizeExpirationType.DataValueField = "ID";
        //    ddlPrizeExpirationType.DataBind();
        //}
        //private void BindRollingPeriodType()
        //{
        //    PrizeDAL dal = new PrizeDAL(conn);
        //    List<RollingExpirationPeriodType> list = dal.GetRollingExpirationPeriodTypeList();
        //    ddlRollingPeriodType.DataSource = list;
        //    ddlRollingPeriodType.DataTextField = "Name";
        //    ddlRollingPeriodType.DataValueField = "ID";
        //    ddlRollingPeriodType.DataBind();
        //}
        //private void BindRelativeFromANDToPeriod()
        //{
        //    PrizeDAL dal = new PrizeDAL(conn);
        //    List<RelativeExpirationPeriodType> list = dal.GetRelativeExpirationPeriodTypeList();
        //    ddlRelativeFromPeriod.DataSource = list;
        //    ddlRelativeFromPeriod.DataTextField = "Name";
        //    ddlRelativeFromPeriod.DataValueField = "ID";
        //    ddlRelativeFromPeriod.DataBind();
        //    ddlRelativeToPeriod.DataSource = list;
        //    ddlRelativeToPeriod.DataTextField = "Name";
        //    ddlRelativeToPeriod.DataValueField = "ID";
        //    ddlRelativeToPeriod.DataBind();

        //}
        //#endregion

        //protected void ddlPrizeExpirationType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DisplayExpiration((ExpirationType)Convert.ToInt32(ddlPrizeExpirationType.SelectedValue));
        //}

        //private void DisplayTime(TextBox one)
        //{
        //    if (one.Text.ToUpper().IndexOf("PM") > 0)
        //        one.CssClass = "RevColor";
        //    else
        //        one.CssClass = "NormalColor";
        //}
        //private void DisplayExpiration(ExpirationType SelectedType)
        //{
        //    switch (SelectedType)
        //    {
        //        case ExpirationType.None:
        //            pnlNone.Visible = true;
        //            pnlRolling.Visible = false;
        //            pnlUntil.Visible = false;
        //            pnlFixed.Visible = false;
        //            pnlRelative.Visible = false;
        //            break;
        //        case ExpirationType.Fixed:
        //            pnlNone.Visible = false;
        //            pnlRolling.Visible = false;
        //            pnlUntil.Visible = false;
        //            pnlFixed.Visible = true;
        //            pnlRelative.Visible = false;
        //            DisplayTime(txtFixedFromTime);
        //            DisplayTime(txtFixedToTime);
        //            break;
        //        case ExpirationType.Rolling:
        //            pnlNone.Visible = false;
        //            pnlRolling.Visible = true;
        //            pnlUntil.Visible = false;
        //            pnlFixed.Visible = false;
        //            pnlRelative.Visible = false;
        //            DisplayTime(txtRollingEndTime);
        //            break;
        //        case ExpirationType.Until:
        //            pnlNone.Visible = false;
        //            pnlRolling.Visible = false;
        //            pnlUntil.Visible = true;
        //            pnlFixed.Visible = false;
        //            pnlRelative.Visible = false;
        //            DisplayTime(txtUntilTime);
        //            break;
        //        case ExpirationType.Relative:
        //            pnlNone.Visible = false;
        //            pnlRolling.Visible = false;
        //            pnlUntil.Visible = false;
        //            pnlFixed.Visible = false;
        //            pnlRelative.Visible = true;
        //            DisplayTime(txtRelativeFromEndTime);
        //            DisplayTime(txtRelativeToEndTime);
        //            break;
        //    }


        //}

        //private void DisplayPrize(long PrizeID)
        //{
        //    ResetPrize();

        //    PrizeDAL dal = new PrizeDAL(conn);
        //    PrizeObject one = dal.GetPrize(PrizeID);

        //    hidPrizeID.Value = PrizeID.ToString();
        //    txtPrizeName.Text = one.Name;
        //    ddlPrizeType.SelectedValue = one.PrizeTypeID == 0 ? "1" : one.PrizeTypeID.ToString();
        //    txtPrizeDescription.Text = one.Description;
        //    txtPrizeCode.Text = one.PrizeCode;
        //    txtPrizeDisclaimer.Text = one.Disclaimer;
        //    txtPrizeQuantity.Text = Convert.ToString(one.Quantity);
        //    txtPrizeValue.Text = Convert.ToString(one.Value);
        //    ddlPrizeExpirationType.SelectedValue = Convert.ToInt32(one.ExpirationTypeID).ToString();
        //    switch (one.ExpirationTypeID)
        //    {
        //        case ExpirationType.Fixed:
        //            txtFixedFromDate.Text = string.Format("{0:MM/dd/yyyy}", one.FixedExpirationDetail.From);
        //            txtFixedFromTime.Text = string.Format("{0:hh:mm tt}", one.FixedExpirationDetail.From);
        //            txtFixedToDate.Text = string.Format("{0:MM/dd/yyyy}", one.FixedExpirationDetail.To);
        //            txtFixedToTime.Text = string.Format("{0:hh:mm tt}", one.FixedExpirationDetail.To);
        //            break;
        //        case ExpirationType.Until:
        //            txtUntilDate.Text = string.Format("{0:MM/dd/yyyy}", one.UntilExpirationDetail.UntilDate);
        //            txtUntilTime.Text = string.Format("{0:hh:mm tt}", one.UntilExpirationDetail.UntilDate);
        //            ddlUntilFrom.SelectedValue = one.UntilExpirationDetail.FromStartType == 0 ? "1" : one.UntilExpirationDetail.FromStartType.ToString();
        //            break;
        //        case ExpirationType.Rolling:
        //            txtRollingValue.Text = string.Format("{0}", one.RollingExpirationDetail.RollingValue);
        //            txtRollingEndTime.Text = string.Format("{0:hh:mm tt}", one.RollingExpirationDetail.RollingEndTime);
        //            ddlRollingStartType.SelectedValue = one.RollingExpirationDetail.RollingStartType == 0 ? "1" : one.RollingExpirationDetail.RollingStartType.ToString();
        //            ddlRollingPeriodType.SelectedValue = one.RollingExpirationDetail.RollingPeriodType == 0 ? "1" : one.RollingExpirationDetail.RollingPeriodType.ToString();
        //            break;
        //        case ExpirationType.Relative:
        //            txtRelativeFromValue.Text = string.Format("{0}", one.RelativeExpirationDetail.FromValue);
        //            txtRelativeFromEndTime.Text = string.Format("{0:hh:mm tt}", one.RelativeExpirationDetail.FromEndTime);
        //            ddlRelativeFromPeriod.SelectedValue = one.RelativeExpirationDetail.FromPeriod == 0 ? "1" : one.RelativeExpirationDetail.FromPeriod.ToString();
        //            txtRelativeToValue.Text = string.Format("{0}", one.RelativeExpirationDetail.ToValue);
        //            txtRelativeToEndTime.Text = string.Format("{0:hh:mm tt}", one.RelativeExpirationDetail.ToEndTime);
        //            ddlRelativeToPeriod.SelectedValue = one.RelativeExpirationDetail.ToPeriod == 0 ? "1" : one.RelativeExpirationDetail.ToPeriod.ToString();
        //            break;
        //    }
        //    DisplayExpiration(one.ExpirationTypeID);
        //    btnDeletePrize.Enabled = true;

        //}

        //#region Saving & Validation
        //private bool IsRequired(TextBox one, string Msg)
        //{
        //    if (one.Text == "")
        //    {
        //        lblMessage.Text = Msg + " is required";
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
        //private bool IsValidInt(TextBox one, string Msg)
        //{
        //    int tmp;
        //    if (!int.TryParse(one.Text, out tmp))
        //    {
        //        lblMessage.Text = Msg + " is invalid";
        //        return true;
        //    }
        //    else
        //    {
        //        if (tmp <= 0)
        //        {
        //            lblMessage.Text = Msg + " is invalid";
        //            return true;
        //        }
        //        return false;
        //    }
        //}
        //private bool IsValidDecimal(TextBox one, string Msg)
        //{
        //    Decimal tmp;
        //    if (!Decimal.TryParse(one.Text, out tmp))
        //    {
        //        lblMessage.Text = Msg + " is invalid";
        //        return true;
        //    }
        //    else
        //    {
        //        if (tmp <= 0)
        //        {
        //            lblMessage.Text = Msg + " is invalid";
        //            return true;
        //        }
        //        return false;
        //    }
        //}
        //private bool IsValidDateTime(TextBox one, string Msg)
        //{
        //    DateTime tmp;
        //    if (!DateTime.TryParse(one.Text, out tmp))
        //    {
        //        lblMessage.Text = Msg + " is invalid";
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
        //private bool ValidPrize()
        //{
        //    if (IsRequired(txtPrizeName, "Prize Name")) return false;
        //    //if (IsRequired(txtPrizeCode, "Prize Code")) return false;
        //    if (IsRequired(txtPrizeDescription, "Prize Description")) return false;

        //    if (IsValidInt(txtPrizeQuantity, "Prize Quantity")) return false;
        //    if (IsValidDecimal(txtPrizeValue, "Prize Value")) return false;

        //    switch ((ExpirationType)Convert.ToInt64(ddlPrizeExpirationType.SelectedValue))
        //    {
        //        case ExpirationType.None:
        //            break;
        //        case ExpirationType.Fixed:
        //            if (IsValidDateTime(txtFixedFromDate, "From Date")) return false;
        //            if (IsValidDateTime(txtFixedFromTime, "From Time")) return false;
        //            if (IsValidDateTime(txtFixedToDate, "Until Date")) return false;
        //            if (IsValidDateTime(txtFixedToTime, "Until Time")) return false;
        //            if (CombineDateAndTime(txtFixedFromDate.Text, txtFixedFromTime.Text) >= CombineDateAndTime(txtFixedToDate.Text, txtFixedToTime.Text))
        //            {
        //                lblMessage.Text = "From Datetime cannot before Until Datetime!";
        //                return false;
        //            }
        //            break;
        //        case ExpirationType.Rolling:
        //            if (IsValidInt(txtRollingValue, "Expires Value")) return false;
        //            if (IsValidDateTime(txtRollingEndTime, "Expires Time")) return false;
        //            break;
        //        case ExpirationType.Until:
        //            if (IsValidDateTime(txtUntilDate, "Until Date")) return false;
        //            if (IsValidDateTime(txtUntilTime, "Until Time")) return false;
        //            break;
        //        case ExpirationType.Relative:
        //            if (IsValidInt(txtRelativeFromValue, "From Value")) return false;
        //            if (IsValidDateTime(txtRelativeFromEndTime, "From Time")) return false;
        //            if (IsValidInt(txtRelativeToValue, "To Value")) return false;
        //            if (IsValidDateTime(txtRelativeToEndTime, "To Time")) return false;
        //            break;
        //    }

        //    return true;
        //}
        //private DateTime CombineDateAndTime(string Date, string Time)
        //{
        //    DateTime date = Convert.ToDateTime(Date);
        //    DateTime time = Convert.ToDateTime(Time);
        //    return new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
        //}
        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    PrizeDAL dal = new PrizeDAL(conn);
        //    if (ValidPrize())
        //    {
        //        PrizeObject one = new PrizeObject();
        //        if (hidPrizeID.Value == "")
        //        {
        //            one.PrizeID = 0;
        //        }
        //        else
        //        {
        //            one.PrizeID = Convert.ToInt64(hidPrizeID.Value);
        //        }
        //        one.Name = txtPrizeName.Text;
        //        one.PrizeTypeID = Convert.ToInt64(ddlPrizeType.SelectedValue);
        //        one.Description = txtPrizeDescription.Text;
        //        one.PrizeCode = txtPrizeCode.Text;
        //        one.Disclaimer = txtPrizeDisclaimer.Text;
        //        one.Quantity = Convert.ToInt32(txtPrizeQuantity.Text);
        //        one.Value = Convert.ToDecimal(txtPrizeValue.Text);
        //        one.ExpirationTypeID = (ExpirationType)Convert.ToInt64(ddlPrizeExpirationType.SelectedValue);
        //        one.Active = true;
        //        one.UpdatedBy = objSessionInfo.LoginName;
        //        switch (one.ExpirationTypeID)
        //        {
        //            case ExpirationType.Fixed:
        //                if (one.FixedExpirationDetail == null) one.FixedExpirationDetail = new FixedExpirationDetail();
        //                one.FixedExpirationDetail.From = CombineDateAndTime(txtFixedFromDate.Text, txtFixedFromTime.Text);
        //                one.FixedExpirationDetail.To = CombineDateAndTime(txtFixedToDate.Text, txtFixedToTime.Text);
        //                one.FixedExpirationDetail.PrizeID = one.PrizeID;
        //                one.FixedExpirationDetail.Active = true;
        //                one.FixedExpirationDetail.UpdatedBy = one.UpdatedBy;
        //                break;
        //            case ExpirationType.Until:
        //                if (one.UntilExpirationDetail == null) one.UntilExpirationDetail = new UntilExpirationDetail();
        //                one.UntilExpirationDetail.FromStartType = Convert.ToInt64(ddlUntilFrom.SelectedValue);
        //                one.UntilExpirationDetail.UntilDate = CombineDateAndTime(txtUntilDate.Text, txtUntilTime.Text);
        //                one.UntilExpirationDetail.PrizeID = one.PrizeID;
        //                one.UntilExpirationDetail.Active = true;
        //                one.UntilExpirationDetail.UpdatedBy = one.UpdatedBy;
        //                break;
        //            case ExpirationType.Rolling:
        //                if (one.RollingExpirationDetail == null) one.RollingExpirationDetail = new RollingExpirationDetail();
        //                one.RollingExpirationDetail.RollingValue = Convert.ToInt32(txtRollingValue.Text);
        //                one.RollingExpirationDetail.RollingStartType = Convert.ToInt64(ddlRollingStartType.SelectedValue);
        //                one.RollingExpirationDetail.RollingPeriodType = Convert.ToInt64(ddlRollingPeriodType.SelectedValue);
        //                one.RollingExpirationDetail.RollingEndTime = CombineDateAndTime("01/01/2000", txtRollingEndTime.Text);
        //                one.RollingExpirationDetail.PrizeID = one.PrizeID;
        //                one.RollingExpirationDetail.Active = true;
        //                one.RollingExpirationDetail.UpdatedBy = one.UpdatedBy;
        //                break;
        //            case ExpirationType.Relative:
        //                if (one.RelativeExpirationDetail == null) one.RelativeExpirationDetail = new RelativeExpirationDetail();
        //                one.RelativeExpirationDetail.FromValue = Convert.ToInt32(txtRelativeFromValue.Text);
        //                one.RelativeExpirationDetail.FromPeriod = Convert.ToInt64(ddlRelativeFromPeriod.SelectedValue);
        //                one.RelativeExpirationDetail.FromEndTime = CombineDateAndTime("01/01/2000", txtRelativeFromEndTime.Text);
        //                one.RelativeExpirationDetail.ToValue = Convert.ToInt32(txtRelativeToValue.Text);
        //                one.RelativeExpirationDetail.ToPeriod = Convert.ToInt64(ddlRelativeToPeriod.SelectedValue);
        //                one.RelativeExpirationDetail.ToEndTime = CombineDateAndTime("01/01/2000", txtRelativeToEndTime.Text);
        //                one.RelativeExpirationDetail.PrizeID = one.PrizeID;
        //                one.RelativeExpirationDetail.Active = true;
        //                one.RelativeExpirationDetail.UpdatedBy = one.UpdatedBy;
        //                break;

        //        }
        //        dal.InsUpdPrize(one);
        //        SearchPrize();
        //        //BindManageDoorman(Convert.ToInt64(ddlLocation2.SelectedValue));
        //        ResetPrize();
        //        lblMessage.Text = "Prize Saved!";
        //    }
        //}
        //#endregion

        //private void ResetPrize()
        //{
        //    hidPrizeID.Value = "";
        //    txtPrizeName.Text = "";
        //    txtPrizeDescription.Text = "";
        //    txtPrizeCode.Text = "";
        //    txtPrizeDisclaimer.Text = "";
        //    txtPrizeQuantity.Text = "";
        //    txtPrizeValue.Text = "";
        //    txtRollingValue.Text = "";
        //    txtRollingEndTime.Text = "11:59 PM";
        //    txtUntilDate.Text = "";
        //    txtUntilTime.Text = "11:59 PM";
        //    txtFixedFromDate.Text = "";
        //    txtFixedFromTime.Text = "12:00 AM";
        //    txtFixedToDate.Text = "";
        //    txtFixedToTime.Text = "11:59 PM";
        //    txtRelativeFromValue.Text = "";
        //    txtRelativeFromEndTime.Text = "12:00 AM";
        //    txtRelativeToValue.Text = "";
        //    txtRelativeToEndTime.Text = "11:59 PM";
        //    btnDeletePrize.Enabled = false;
        //    ddlPrizeExpirationType.SelectedValue = "0";
        //    ddlPrizeType.SelectedValue = "1";
        //    DisplayExpiration(ExpirationType.None);

        //}

        //private void SearchPrize()
        //{
        //    PrizeDAL dal = new PrizeDAL(conn);
        //    long? PrizeTypeID = null;
        //    if (ddlPrizeTypeFilter.SelectedValue != "0") PrizeTypeID = Convert.ToInt64(ddlPrizeTypeFilter.SelectedValue);
        //    List<PrizeObject> list = dal.GetPrizeList(txtPrizeNameFilter.Text, txtPrizeDescriptionFilter.Text, PrizeTypeID, txtPrizeDisclaimerFilter.Text, txtPrizeCodeFilter.Text);
        //    lstPrize.DataSource = list;
        //    lstPrize.DataTextField = "Name";
        //    lstPrize.DataValueField = "PrizeID";
        //    lstPrize.DataBind();
        //    ResetPrize();
        //}

        //protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        //{
        //    SearchPrize();
        //}

        //protected void lstPrize_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DisplayPrize(Convert.ToInt64(lstPrize.SelectedValue));
        //}

        //protected void btnAddPrize_Click(object sender, ImageClickEventArgs e)
        //{
        //    lstPrize.SelectedIndex = -1;
        //    ResetPrize();
        //}

        //protected void btnCancel_Click(object sender, EventArgs e)
        //{
        //    lstPrize.SelectedIndex = -1;
        //    ResetPrize();
        //}

        //protected void btnDeletePrize_Click(object sender, ImageClickEventArgs e)
        //{
        //    PrizeDAL dal = new PrizeDAL(conn);
        //    dal.DelPrize(Convert.ToInt64(hidPrizeID.Value), objSessionInfo.LoginName);
        //    SearchPrize();
        //    ResetPrize();
        //    lblMessage.Text = "Prize Deleted!";

        //}
        //#endregion


    }
}