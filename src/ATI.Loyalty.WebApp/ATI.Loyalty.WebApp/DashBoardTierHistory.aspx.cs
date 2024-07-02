using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using DAL = BUSINESS.DAL;
using BUSINESS.ExtendedBucketModels;
using ATI.Loyalty.WebApp.Business;
using System.Collections.Generic;
using System.Linq;
using ATI.Loyalty.Rewards.DAL;
using System.Web.UI.WebControls;
using System.Reflection;
using System.Drawing;
using System.Web;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardTierHistory : BasePage
    {
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        private SessionInfo _objSessionInfoPage = null;
        private const string PLAYERTIERHISTORYCOMMENT = "Player Tier History Comment";
        DashBoardTierHistoryManager objTierHist = new DashBoardTierHistoryManager();
        PlayerManager objPlayerManager = new PlayerManager();
        long playerId = 0;

        public List<TierHistory> GetTierHistories
        {
            get
            {
                return (ViewState["GetTierHistories"] != null) ? (List<TierHistory>)ViewState["GetTierHistories"] : null;
            }
            set
            {
                ViewState["GetTierHistories"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.PLAYERID] == null)
            {
                Response.Redirect("Home.aspx", true);
            }
            if (this.ValidatePageOnInitialization("VIEWTIERHISTORYTAB", "TIER HISTORY", ref _objSessionInfoPage, ref objGroupPermissionInfo, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                    {
                        playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                        BindGrid(playerId);
                        BindFilterData();
                    }
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #region BindGrid

        private bool IsValidFilter()
        {
            lblSearchStatus.Text = string.Empty;
            DateTime? startDate = null;
            DateTime? endDate = null;

            try
            {
                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    startDate = Convert.ToDateTime(txtStartDate.Text);
                }
                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    endDate = Convert.ToDateTime(txtEndDate.Text);
                }
                if (startDate != null && endDate != null)
                {
                    if (startDate > endDate)
                    {
                        lblSearchStatus.Text = "From Date should not be greater than To Date.";
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                lblSearchStatus.Text = "Invalid Date.";
                return false;
            }
        }

        private void BindGrid(long playerId)
        {
            try
            {
                List<TierHistory> tierHistories = GetTierHistories = objTierHist.GetTierHistory(playerId);
                if (tierHistories != null && tierHistories.Count > 0)
                {
                    tierHistories = tierHistories.OrderByDescending(x => x.PlayerTierHistID).ToList();

                    CultureInfo CultureInfo = new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);

                    var dtFormat = CultureInfo?.DateTimeFormat?.ShortDatePattern;

                    tierHistories.ForEach(f =>
                    {
                        if (!string.IsNullOrEmpty(f.LockUntil) && !f.LockUntil.Equals("NA"))
                        {
                            DateTime.TryParseExact(f.LockUntil, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lckDate);
                            f.LockUntil = lckDate.ToString(dtFormat);
                        }
                        DateTime.TryParseExact(f.DATE, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime transactionDate);
                        f.DATE = transactionDate.ToString(dtFormat);
                    });


                    grdVwTierHistory.DataSource = tierHistories;
                    grdVwTierHistory.DataBind();
                    lblSearchStatus.Visible = false;
                    lblSearchStatus.Text = string.Empty;
                }
                else
                {
                    lblSearchStatus.Visible = true;
                    lblSearchStatus.Text = "No Data Found!!!";
                }
            }
            catch (Exception ex)
            {
                lblSearchStatus.Visible = true;
                lblSearchStatus.Text = "Error,see log for more details.";
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindFilterData()
        {
            List<TransactionTypes> lstTransTypes = new List<TransactionTypes>();
            lstTransTypes.Insert(0, new TransactionTypes { TransactionTypeID = -1, Name = "--Select Transaction Type--" });
            lstTransTypes.Insert(1, new TransactionTypes { TransactionTypeID = 1, Name = "Gifted" });
            lstTransTypes.Insert(2, new TransactionTypes { TransactionTypeID = 2, Name = "Merge" });
            lstTransTypes.Insert(3, new TransactionTypes { TransactionTypeID = 3, Name = "Ranking" });

            ddlTransactionType.DataSource = lstTransTypes;
            ddlTransactionType.DataTextField = "Name";
            ddlTransactionType.DataValueField = "TransactionTypeID";
            ddlTransactionType.DataBind();

            //Tier Lock Type
            DataSet dsTier = objPlayerManager.GetTierLockTypeLookup();
            ddlLockType.AppendDataBoundItems = true;
            ddlLockType.Items.Add(new ListItem("--Select Lock Type--", "-1"));
            ddlLockType.DataSource = dsTier;
            ddlLockType.DataTextField = "TierLockType";
            ddlLockType.DataValueField = "ID";
            ddlLockType.DataBind();

            //From Tier
            List<LookupInfo> tierList = OutletDAL.USP_UC_X_ADGroupMaxTierAdjustment_GetAvailableTiers(Session["ADGroupList"] as string);
            var tier = new LookupInfo { Name = "--Select Tier--", ID = -1 };
            tierList.Insert(0, tier);
            ddlFromTier.DataSource = tierList;
            ddlFromTier.DataTextField = "Name";
            ddlFromTier.DataValueField = "ID";
            ddlFromTier.DataBind();

        }

        #endregion

        protected void btnGetResult_Click(object sender, EventArgs e)
        {
            if (IsValidFilter())
            {
                BindOuterGrid();
            }
        }

        private void BindOuterGrid()
        {
            try
            {
                string selectedTranType = string.Empty;
                string selectedLockType = string.Empty;
                string selectedTier = string.Empty;
                string fromDate = null;
                string toDate = null;
                btnViewComment.Enabled = false;

                List<TierHistory> filteredResult = new List<TierHistory>();

                if (GetTierHistories == null && GetTierHistories.Count == 0)
                {
                    long playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                    GetTierHistories = objTierHist.GetTierHistory(playerId);
                }
                filteredResult = GetTierHistories;

                if (ddlTransactionType?.SelectedValue != null && Convert.ToInt32(ddlTransactionType.SelectedValue) > 0)
                {
                    selectedTranType = ddlTransactionType.SelectedItem.Text;
                    if (filteredResult != null && filteredResult.Count > 0)
                    {
                        filteredResult = filteredResult.Where(x => !string.IsNullOrEmpty(x.TransactionType) && x.TransactionType.ToUpper().Contains(selectedTranType.ToUpper())).ToList();
                    }
                }

                if (ddlLockType?.SelectedValue != null && Convert.ToInt64(ddlLockType.SelectedValue) > 0)
                {
                    selectedLockType = ddlLockType.SelectedItem.Text;
                    if (filteredResult != null && filteredResult.Count > 0)
                    {
                        filteredResult = filteredResult.Where(x => !string.IsNullOrEmpty(x.TierLockType) && x.TierLockType.ToUpper().Contains(selectedLockType.ToUpper())).ToList();
                    }
                }

                if (ddlFromTier?.SelectedValue != null && Convert.ToInt64(ddlFromTier.SelectedValue) > 0)
                {
                    selectedTier = ddlFromTier.SelectedItem.Text;
                    if (filteredResult != null && filteredResult.Count > 0)
                    {
                        filteredResult = filteredResult.Where(x => !string.IsNullOrEmpty(x.FromTier) && x.FromTier.ToUpper().Contains(selectedTier.ToUpper())
                                                                && !string.IsNullOrEmpty(x.ToTier) || x.ToTier.ToUpper().Contains(selectedTier.ToUpper())).ToList();
                    }
                }
                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    fromDate = Convert.ToDateTime(txtStartDate.Text).ToString();
                }

                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    toDate = Convert.ToDateTime(txtEndDate.Text).ToString();
                }

                if (filteredResult != null && filteredResult.Count > 0 && !string.IsNullOrEmpty(fromDate)
                     && !string.IsNullOrEmpty(toDate))
                {
                    filteredResult = filteredResult.Where(i => Convert.ToDateTime(i.DATE) >= Convert.ToDateTime(fromDate) && Convert.ToDateTime(i.DATE) <= Convert.ToDateTime(toDate)).ToList();
                }
                if (filteredResult != null && filteredResult.Count > 0)
                {
                    filteredResult = filteredResult.OrderByDescending(x => x.PlayerTierHistID).ToList();
                }
                grdVwTierHistory.DataSource = filteredResult;
                grdVwTierHistory.DataBind();

            }
            catch (Exception ex)
            {
                lblSearchStatus.Text = "Error, See log for more details.";
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void grdVwTierHistory_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            btnViewComment.Enabled = false;
            grdVwTierHistory.PageIndex = e.NewPageIndex;
            playerId = Convert.ToInt64(Session["PlayerId"].ToString());
            BindGrid(playerId);
        }

        protected void grdVwTierHistory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(grdVwTierHistory, "Select$" + e.Row.RowIndex);
            }
        }

        protected void grdVwTierHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in grdVwTierHistory.Rows)
            {
                if (row.RowIndex == grdVwTierHistory.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                    btnViewComment.Enabled = true;
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
            }
        }
        /// <summary>
        /// Handles the Click event of the btnViewComment_Click control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnViewComment_Click(object sender, EventArgs e)
        {
            GridViewRow viewRow = grdVwTierHistory.SelectedRow;
            if (viewRow != null)
            {
                var lblComments = viewRow.FindControl("lblComments") as Label;
                if (lblComments != null)
                {
                    txtComments.Text = lblComments.Text;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "CommentPopup", "ShowCommentModal('" + PLAYERTIERHISTORYCOMMENT + "');", true);
                }
            }

        }
    }
}
