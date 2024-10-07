using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardEventPrizeRedemptionHistoryPopup : BasePage
    {
        #region Variables, Properties & Objects
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        readonly AwardsReportDAL _dal = new AwardsReportDAL();
        readonly AwardPrizeReturnDAL _awardPrizeReturn = new AwardPrizeReturnDAL();
        private const string DATE_FORMAT = "MM/dd/yyyy";
        private const string DS_EVENTS = "dsEvents";
        private enum RedeemedPrizeStatus { Redeemed, Returned }
        enum RowIndex { No = 0, ID = 1, RedeemedDate = 2, EventName = 3, EventPrizeName = 4, Status = 5, User = 6, Delete = 7 }
        protected long PlayerId
        {
            get
            {
                return (Session["PlayerId"] != null) ? Convert.ToInt64(Session["PlayerId"]) : 0;
            }
            set
            {
                Session["PlayerId"] = value;
            }
        }

        private List<PrizeRedemption> prizeRedeemHistoryStore
        {
            get => (ViewState["prizeRedeemHistoryStore"] != null) ? (List<PrizeRedemption>)ViewState["prizeRedeemHistoryStore"] : new List<PrizeRedemption>();
            set => ViewState["prizeRedeemHistoryStore"] = value;
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("AWA_EVENTPRIZEREDEMPTION", "EVENT PRIZE REDEMPTION HISTORY", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {

                    objGetSessionInfo = new SessionInfo();

                    if (Session["UserSessionData"] != null)
                    {
                        objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                    }

                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }

                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                        {
                            PlayerId = Convert.ToInt64(Session["PlayerId"]);
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                            GetPlayerEvent();
                            BindStatus();
                            BindDateRange();
                        }

                    }
                    BindPrizeRedepmtion();
                    ShowToolTip(ddlEvent);
                    ShowToolTip(ddlStatus);
                    ShowToolTip(ddlDateRange);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #region Page Events
        protected void btnGetResult_Click(object sender, EventArgs e)
        {
            prizeRedeemHistoryStore = null;
            uc_CustomGridview1.ClearDataSource();
            dvFromDate.Visible = dvToDate.Visible = ddlDateRange.SelectedItem.Text.Trim().Equals(DateFilter.Custom.ToString(), StringComparison.InvariantCultureIgnoreCase);
            BindPrizeRedepmtion();
        }

        protected void btnClearFilter_Click(object sender, EventArgs e)
        {
            ddlEvent.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            ddlDateRange.SelectedValue = Convert.ToString((int)DateFilter.LTD);
            prizeRedeemHistoryStore = null;
            uc_CustomGridview1.ClearDataSource();
            dvFromDate.Visible = dvToDate.Visible = ddlDateRange.SelectedItem.Text.Trim().Equals(DateFilter.Custom.ToString(), StringComparison.InvariantCultureIgnoreCase);
            BindPrizeRedepmtion();

        }

        #endregion

        #region Gridview Event
        protected void uc_CustomGridview1_PageIndexChanged(object sender, EventArgs e)
        {
            var gridview = (GridView)sender;
            int skip = 0;
            if (gridview.PageIndex + 1 == gridview.PageCount)
            {
                skip = gridview.PageSize * gridview.PageCount * ((gridview.PageIndex + 1) / gridview.PageCount);
            }
            BindPrizeRedepmtion(skip);
        }

        protected void uc_CustomGridview1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;
                gridView.HeaderRow.Cells[(int)RowIndex.ID].Visible = false;

                if (!row.Cells[(int)RowIndex.Status].Text.Equals(RedeemedPrizeStatus.Redeemed.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    row.Cells[(int)RowIndex.Delete].Text = string.Empty;
                }

                gridView.HeaderRow.Cells[(int)RowIndex.RedeemedDate].Text = Localize("DATE_TIME");
                gridView.HeaderRow.Cells[(int)RowIndex.EventName].Text = Localize("EVENT_NAME");
                gridView.HeaderRow.Cells[(int)RowIndex.EventPrizeName].Text = Localize("EVENT_PRIZE");
                gridView.HeaderRow.Cells[(int)RowIndex.Status].Text = Localize("STATUS");
                gridView.HeaderRow.Cells[(int)RowIndex.User].Text = Localize("USER");
                gridView.HeaderRow.Cells[(int)RowIndex.Delete].Text = Localize("IS_RETURN");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void uc_CustomGridview1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.ID].Visible = false;
                e.Row.Cells[(int)RowIndex.RedeemedDate].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.EventName].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.EventPrizeName].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.User].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.Delete].Width = Unit.Percentage(20);
                // Set Header text 
                e.Row.Cells[(int)RowIndex.RedeemedDate].Text = Localize("DATE_TIME");
                e.Row.Cells[(int)RowIndex.EventName].Text = Localize("EVENT_NAME");
                e.Row.Cells[(int)RowIndex.EventPrizeName].Text = Localize("EVENT_PRIZE");
                e.Row.Cells[(int)RowIndex.Status].Text = Localize("STATUS");
                e.Row.Cells[(int)RowIndex.User].Text = Localize("USER");
                e.Row.Cells[(int)RowIndex.Delete].Text = Localize("IS_RETURN");
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //Hiding redemption Id and 
                e.Row.Cells[(int)RowIndex.ID].Visible = false;
                e.Row.Cells[(int)RowIndex.Delete].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.RedeemedDate].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.EventName].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.EventPrizeName].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.User].Width = Unit.Percentage(20);


                DateTime date = Convert.ToDateTime(e.Row.Cells[(int)RowIndex.RedeemedDate].Text);
                e.Row.Cells[(int)RowIndex.RedeemedDate].ToolTip = date.ToString(DATE_FORMAT);
                e.Row.Cells[(int)RowIndex.EventName].ToolTip = e.Row.Cells[(int)RowIndex.EventName].Text;
                e.Row.Cells[(int)RowIndex.EventPrizeName].ToolTip = e.Row.Cells[(int)RowIndex.EventPrizeName].Text;
                e.Row.Cells[(int)RowIndex.Status].ToolTip = e.Row.Cells[(int)RowIndex.Status].Text;
                e.Row.Cells[(int)RowIndex.User].ToolTip = e.Row.Cells[(int)RowIndex.User].Text;
                e.Row.Cells[(int)RowIndex.Delete].ToolTip = e.Row.Cells[(int)RowIndex.Delete].Text;

                LinkButton linkDelete = (e.Row.FindControl("btnDelete") as LinkButton);
                linkDelete?.RemoveCssClass("btn-default");
                linkDelete?.AddCssClass("btn-info");

                if (!e.Row.Cells[(int)RowIndex.Status].Text.Equals(RedeemedPrizeStatus.Redeemed.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    e.Row.Cells[(int)RowIndex.Delete].Text = string.Empty;
                }

                e.Row.Cells[(int)RowIndex.RedeemedDate].Text = date.ToString(DATE_FORMAT);
                if (e.Row.Cells[(int)RowIndex.EventName].Text.Length > 20)
                {
                    e.Row.Cells[(int)RowIndex.EventName].Text = $@"{e.Row.Cells[(int)RowIndex.EventName].Text.Substring(0, 17)}..";
                }
                if (e.Row.Cells[(int)RowIndex.EventPrizeName].Text.Length > 20)
                {
                    e.Row.Cells[(int)RowIndex.EventPrizeName].Text = $@"{e.Row.Cells[(int)RowIndex.EventPrizeName].Text.Substring(0, 17)}..";
                }
            }
        }


        #endregion

        #region custom methods

        /// <summary>
        /// Bind Event list which is associated to player
        /// </summary>
        private void GetPlayerEvent()
        {
            try
            {
                DataSet ds = _awardPrizeReturn.GetPlayerRedeemedEvents(PlayerId);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ViewState[DS_EVENTS] = ds;
                    ddlEvent.DataSource = ds.Tables[0];
                    ddlEvent.DataTextField = "Name";
                    ddlEvent.DataValueField = "ID";
                    ddlEvent.DataBind();
                    ddlEvent.Items.Insert(0, new ListItem(Localize("SELECT_EVENT"), "0"));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindStatus()
        {
            ddlStatus.DataSource = Enum.GetNames(typeof(RedeemedPrizeStatus));
            ddlStatus.DataBind();
            ddlStatus.Items.Insert(0, new ListItem(Localize("SELECT_STATUS"), "0"));
        }

        private void ShowToolTip(DropDownList ddl)
        {
            if (ddl.ID.Equals("ddlEvent", StringComparison.InvariantCultureIgnoreCase))
            {
                if (ViewState[DS_EVENTS] != null)
                {
                    DataSet dsEvents = (DataSet)ViewState[DS_EVENTS];
                    var rowColl = dsEvents.Tables[0].AsEnumerable();

                    foreach (ListItem li in ddl.Items)
                    {
                        string name = (from r in rowColl
                                       where r.Field<Int64>("ID") == Convert.ToInt64(li.Value)
                                       select r.Field<string>("NAME")).FirstOrDefault<string>();

                        if (!string.IsNullOrEmpty(name))
                        {
                            li.Attributes["title"] = name;
                            if (name.Length > 20)
                            {
                                li.Text = name.Substring(0, 19) + "...";
                            }
                        }
                        else
                        {
                            li.Attributes["title"] = name;
                        }

                    }
                }
            }
            else
            {
                foreach (ListItem li in ddl.Items)
                {
                    li.Attributes["title"] = li.Text;
                    if (li.Text.Length > 20)
                    {
                        li.Text = li.Text.Substring(0, 19) + "...";
                    }
                }
            }
        }

        private List<PrizeRedemption> BindEventPrizeRedemptionHistory(int skip = 0, int top = 100)
        {
            List<PrizeRedemption> prizeRedemptions = new List<PrizeRedemption>();
            try
            {

                string errorString = string.Empty;
                bool? isReturned = null;
                if (ddlStatus.SelectedIndex > 0)
                {
                    isReturned = !ddlStatus.SelectedValue.Equals(RedeemedPrizeStatus.Redeemed.ToString(), StringComparison.CurrentCultureIgnoreCase);
                }
                long eventDefinitionID = 0;
                if (ddlEvent.SelectedIndex > 0)
                {
                    Int64.TryParse(ddlEvent.SelectedValue, out eventDefinitionID);
                }
                TimeZoneInfo localZone = null;
                if (base.Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                }

                DateTime startDateTime = SqlDateTime.MinValue.Value;
                DateTime endDateTime = new DateTime(2079, 6, 6);
                getGraphDates(out startDateTime, out endDateTime, out errorString);
                if (!string.IsNullOrEmpty(errorString))
                {
                    lblSearchStatus.Text = errorString;
                    return prizeRedemptions;
                }
                else
                {
                    lblSearchStatus.Text = string.Empty;
                    prizeRedemptions = _dal.GetPlayerEventRedemptionHistory(PlayerId, isReturned, eventDefinitionID, startDateTime, endDateTime, top, skip);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return prizeRedemptions;
        }

        private void BindPrizeRedepmtion(int skip = 0)
        {
            try
            {
                List<PrizeRedemption> lstPrizeRedemptionHistory = new List<PrizeRedemption>();
                lstPrizeRedemptionHistory = prizeRedeemHistoryStore;

                if (skip != 0 || !prizeRedeemHistoryStore.Any())
                {
                    var lstprizeDetail = BindEventPrizeRedemptionHistory(skip);
                    if (lstprizeDetail != null)
                    {
                        lstPrizeRedemptionHistory.AddRange(new List<PrizeRedemption>(lstprizeDetail));
                        prizeRedeemHistoryStore = lstPrizeRedemptionHistory;
                    }
                }

                uc_CustomGridview1.DataSource = null;                
                uc_CustomGridview1.DataSource = lstPrizeRedemptionHistory.Select(x => new { x.ID, x.RedemptionDate, x.EventName, x.EventPrizeName, x.Status, x.User }).ToList();
                uc_CustomGridview1.DataKeyNames = new string[] { "ID" };
                uc_CustomGridview1.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        private void BindDateRange()
        {
            ddlDateRange.DataSource = Enum.GetValues(typeof(DateFilter))
                                                    .Cast<DateFilter>()
                                                    .ToDictionary(i => (int)i, i => string.Concat(i.ToString().Select(x => Char.IsUpper(x) ? " " + x : x.ToString())));
            ddlDateRange.DataTextField = "Value";
            ddlDateRange.DataValueField = "Key";
            ddlDateRange.DataBind();
            var li = new ListItem { Text = Localize("SELECT_DATE"), Value = "-1" };
            ddlDateRange.Items.Insert(0, li);
            ddlDateRange.SelectedValue = Convert.ToString((int)DateFilter.LTD);
        }

        private bool getGraphDates(out DateTime startDate, out DateTime endDate, out string errorString)
        {
            bool goodDates = true;
            string selValue = ddlDateRange.SelectedValue;
            errorString = string.Empty;

            startDate = new DateTime(1900, 1, 1);
            endDate = DateTime.Now.AddDays(1);
            switch (Convert.ToInt32(ddlDateRange.SelectedValue))
            {
                case (int)DateFilter.PastMonth:
                    startDate = DateTime.Today.AddMonths(-1).Date;
                    break;

                case (int)DateFilter.PastTwoMonths:
                    startDate = DateTime.Today.AddMonths(-2).Date;
                    break;

                case (int)DateFilter.PastThreeMonths:
                    startDate = DateTime.Today.AddMonths(-3).Date;
                    break;

                case (int)DateFilter.PastSixMonths:
                    startDate = DateTime.Today.AddMonths(-6).Date;
                    break;

                case (int)DateFilter.PastYear:
                    startDate = DateTime.Today.AddYears(-1).Date;
                    break;

                case (int)DateFilter.PastTwoYear:
                    startDate = DateTime.Today.AddYears(-2).Date;
                    break;

                case (int)DateFilter.YTD:
                    int year = DateTime.Now.Year;
                    startDate = new DateTime(year, 1, 1).Date;
                    break;

                case (int)DateFilter.Custom:

                    if (goodDates && !string.IsNullOrEmpty(txtStartDate.Text) && !DateTime.TryParseExact(txtStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    {
                        goodDates = false;
                        errorString = Localize("INVALID_START_DATE");
                    }
                    else
                    {
                        startDate = startDate.Date;
                    }
                    if (goodDates && !string.IsNullOrEmpty(txtEndDate.Text) && !DateTime.TryParseExact(txtEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
                    {
                        goodDates = false;
                        errorString = Localize("INVALID_END_DATE");
                    }
                    else
                    {
                        endDate = endDate.AddDays(1);
                    }
                    if (goodDates && startDate > endDate)
                    {
                        goodDates = false;
                        errorString = Localize("START_GREATER_THAN_END_DATE");
                    }
                    break;
                case (int)DateFilter.MTD:
                    var now = DateTime.Now;
                    startDate = new DateTime(now.Year, now.Month, 1);
                    break;

                default:
                    endDate = DateTime.Now.AddDays(1);
                    break;
            }
            return goodDates;
        }
        #endregion

        protected void ddlDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            dvFromDate.Visible = dvToDate.Visible = ddlDateRange.SelectedItem.Text.Trim().Equals(DateFilter.Custom.ToString(), StringComparison.InvariantCultureIgnoreCase);
            BindPrizeRedepmtion();
        }

        protected void uc_CustomGridview1_Deleting(object sender, EventArgs e)
        {
            if (PlayerId > 0)
            {
                // Transafer Retrun page
                string url = $"AwardReturnPrizes.aspx?Child=67&PlayerID={PlayerId}";
                Response.Redirect(url);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

    }
}