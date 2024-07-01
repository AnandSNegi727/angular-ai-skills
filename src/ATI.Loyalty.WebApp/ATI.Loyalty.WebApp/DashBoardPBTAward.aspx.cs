using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using Entity.Enums;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardPBTAward : BasePage
    {
        #region Private Variables

        private const string DATE_FORMAT = "dd-MM-yyyy";
        public const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";
        public const string ASSET_NUMBER = "Asset Number";
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        private SessionInfo _objSessionInfoPage = null;
        #endregion Private Variables

        #region Protected Methods

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session[GlobalConstants.PLAYERID] == null)
                {
                    Response.Redirect("Home.aspx", true);
                }
                if (this.ValidatePageOnInitialization("VIEWPROMOTRANSACTIONSTAB", "Universal Promo Transactions", ref _objSessionInfoPage, ref objGroupPermissionInfo, CommonPopup))
                {
                    if (!Page.IsPostBack)
                    {
                        Session["PlayerPromoTransactions"] = null;
                        BindMasterData();
                        BindPBTDetails();
                    }

                }

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                ErrorLoggerDAL.ErrorLog("Page_Load", "DashBoardPBTAward", ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        private void BindMasterData()
        {
            //BindStatus
            List<Status> lstStatus = new List<Status>();
            lstStatus.Add(new Status { StatusDescription = TransactionType.Adjustment.ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.Deposit.ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.Reward.ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.NCEPIn.GetDisplayName().ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.NCEPOut.GetDisplayName().ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.Void.ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.Expired.ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.Deleted.ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.Purge.ToString() });
            lstStatus.Add(new Status { StatusDescription = TransactionType.Recovered.ToString() });
            lstStatus.OrderBy(x => x.StatusDescription).ToList();
            lstStatus.Insert(0, new Status { StatusDescription = "--Select Transaction Type--" });
            ddlStatus.DataSource = lstStatus;
            ddlStatus.DataTextField = "StatusDescription";
            ddlStatus.DataBind();

            //BindProperty
            PropertyManager propertyManager = new PropertyManager();
            List<ATI.Loyalty.Common.Shared.Property> lstProperty = new List<ATI.Loyalty.Common.Shared.Property>();
            lstProperty = propertyManager.GetAllProperties(true);
            lstProperty.OrderBy(x => x.PropertyName).ToList();
            lstProperty.Insert(0, new ATI.Loyalty.Common.Shared.Property { PropertyID = -1, PropertyName = "--Select Property--" });

            ddlProperty.DataSource = lstProperty;
            ddlProperty.DataTextField = "PropertyName";
            ddlProperty.DataValueField = "PropertyID";
            ddlProperty.DataBind();

            //BindIsUniversal
            List<TypeInfo> lstSourceMasterData = new List<TypeInfo>();
            lstSourceMasterData.Add(new TypeInfo { TypeName = "Awards" });
            lstSourceMasterData.Add(new TypeInfo { TypeName = "Offers" });
            lstSourceMasterData.Add(new TypeInfo { TypeName = "Bucket" });
            lstSourceMasterData.OrderBy(x => x.TypeName).ToList();
            lstSourceMasterData.Insert(0, new TypeInfo { TypeName = "--Select Source--" });
            ddlSource.DataSource = lstSourceMasterData;
            ddlSource.DataTextField = "TypeName";
            ddlSource.DataBind();

            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
        }

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        private void BindPBTDetails(int skip = 0, bool skipDataCall = false)
        {
            List<PlayerPromoTransactions> lstPlayerTransactions = new List<PlayerPromoTransactions>();
            List<long?> adGroupList = GetAdGroupList();
            EBucketSystemSettings[] settings = new EBucketSystemSettings[1];
            bool authorized = false;
            settings[0] = EBucketSystemSettings.IsFreePlay;
            BucketStatus[] status = new BucketStatus[1];
            status[0] = BucketStatus.Active;
            List<BucketViewInfoExt> freePlayBucket = BucketViewHelper.GetBucketViewInfoExt(SessionUserId, TypeOfBucketView.OnlyDefaultBucketView, true, true, status, settings, true, adGroupList, WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])));
            if (freePlayBucket != null && freePlayBucket.Any())
            {
                foreach (var bucket in freePlayBucket)
                {
                    foreach (var associatedBUcket in bucket.AssociatedDefaultBucketViews)
                    {
                        if (associatedBUcket.Name.Equals("Universal Promo", StringComparison.InvariantCultureIgnoreCase))
                        {
                            authorized = true;
                            break;
                        }
                    }
                    if (authorized)
                    {
                        break;
                    }
                }
            }
            if (authorized)
            {
                if (Session["PlayerPromoTransactions"] != null)
                {
                    lstPlayerTransactions.AddRange((List<PlayerPromoTransactions>)Session["PlayerPromoTransactions"]);
                }
                if (!skipDataCall)
                {
                    List<PlayerPromoTransactions> playerPromoTransactions = GetPlayerTransactions(skip);
                    if (playerPromoTransactions != null && playerPromoTransactions.Any())
                    {
                        lstPlayerTransactions.AddRange(playerPromoTransactions);
                    }
                }
                TimeZoneInfo localZone = null;
                if (base.Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                }
                foreach (var transaction in lstPlayerTransactions)
                {
                    Session["DataPrecision"] = transaction.DataPrecision;
                    Session["CurrencySymbol"] = transaction.CurrencySymbol;
                    decimal step = (decimal)Math.Pow(10, Convert.ToDouble(transaction.DataPrecision));
                    transaction.Amount = (Math.Truncate(step * transaction.Amount)) / step;
                    if (localZone != null)
                    {
                        transaction.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(transaction.TransactionDTO.UtcDateTime), localZone);
                        if (transaction.ExpirationDTO != null)
                        {
                            transaction.ExpirationDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(transaction.ExpirationDTO.Value.UtcDateTime), localZone);
                        }
                        else
                        {
                            transaction.ExpirationDateTime = null;
                        }
                    }
                    if (transaction.TransactionTypeName == BucketTransactionType.NCEPOut.Description() || transaction.TransactionTypeName == BucketTransactionType.Void.Description())
                    {
                        transaction.ExpirationDateTime = null;
                    }
                    if (transaction.TransactionTypeName == BucketTransactionType.NCEPIn.Description()
                        || transaction.TransactionTypeName == BucketTransactionType.NCEPOut.Description()
                        || transaction.TransactionTypeName == BucketTransactionType.Reward.ToString()
                        || transaction.TransactionTypeName == BucketTransactionType.Void.ToString())
                    {
                        if (transaction.MachineID != null 
                            && !transaction.Property.Contains($"{ASSET_NUMBER}-{transaction.MachineID}"))
                        {
                            transaction.Property = $"{transaction.Property} {ASSET_NUMBER}-{transaction.MachineID}";
                        }

                        transaction.UserName = transaction.TransactionTypeName.IsIn(BucketTransactionType.Reward.ToString()) ? transaction.InterfaceName ?? string.Empty : transaction.UserName;
                    }
                    if (transaction.TransactionTypeName.IsIn(BucketTransactionType.NCEPIn.Description(), BucketTransactionType.NCEPOut.Description()))
                    {
                        transaction.Originator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.Slots.ToString();
                    }
                    if (transaction.TransactionTypeName == BucketTransactionType.Void.Description() && transaction.InterfaceName.IsIn(InterfacesEnum.Mobility.GetDescription()))
                    {
                        transaction.UserName = transaction.InterfaceName;
                    }
                }
            }
            Session["PlayerPromoTransactions"] = lstPlayerTransactions;
            playerPromoTransactionsGrid.DataSource = lstPlayerTransactions;
            playerPromoTransactionsGrid.DataBind();
        }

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
                        lblSearchStatus.Text = Localize("DateRangeErrorMessage");
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                lblSearchStatus.Text = Localize("InvalidDateErrorMessage");
                return false;
            }
        }

        private List<long?> GetAdGroupList()
        {
            List<long?> groupList = new List<long?>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }

        private List<PlayerPromoTransactions> GetPlayerTransactions(int skip = 0, int top = 54)
        {
            long playerID = Convert.ToInt64(Session["PlayerId"]);
            DateTime StartDate = SqlDateTime.MinValue.Value;
            DateTime EndDate = new DateTime(2079, 6, 6);
            if (!string.IsNullOrEmpty(txtStartDate.Text))
            {
                StartDate = Convert.ToDateTime(txtStartDate.Text);
            }

            if (!string.IsNullOrEmpty(txtEndDate.Text))
            {
                EndDate = Convert.ToDateTime(txtEndDate.Text);
            }

            long? SelectedPropertyID = null;
            string SelectedStatus = null;
            string SelectedSource = null;

            if (Convert.ToInt64(ddlProperty.SelectedValue) != -1)
            {
                SelectedPropertyID = Convert.ToInt64(ddlProperty.SelectedValue);
            }
            if (ddlStatus.SelectedIndex != 0)
            {
                SelectedStatus = ddlStatus.SelectedItem.Text;
            }
            if (ddlSource.SelectedItem.Text != "--Select Source--")
            {
                SelectedSource = ddlSource.SelectedItem.Text;
            }
            PlayerPromoTransactionSearchOption playerPromoTransactionSearch = new PlayerPromoTransactionSearchOption()
            {
                TransactionType = SelectedStatus,
                Source = SelectedSource,
                PropertyID = SelectedPropertyID,
                ToDate = EndDate,
                FromDate = StartDate,
                Skip = skip,
                Top = top
            };
            List<PlayerPromoTransactions> playerPromoTransactions = new List<PlayerPromoTransactions>();
            try
            {
                playerPromoTransactions = BucketApiHandler.ApiAccess.GetPlayerTransactionsPromo(playerID, playerPromoTransactionSearch);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "GetPromoTransactions", ex.Message);
            }
            return playerPromoTransactions;
        }

        #endregion Protected Methods

        protected void playerPromoTransactionsGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Session["PlayerPromoDetailTransactions"] = null;
            if (e.CommandName.Equals("view"))
            {
                long transactionID = Convert.ToInt64(e.CommandArgument);
                if (transactionID != 0)
                {
                    List<PlayerPromoTransactions> playerPromoTransactions = GetPlayerTransactions(skip : 0);
                    List<PlayerPromoTransactionDetail> playerTransactions = BucketApiHandler.ApiAccess.GetPlayerTransactionDetailPromo(transactionID);
                    TimeZoneInfo localZone = null;
                    if (base.Session["TimeZone"] != null)
                    {
                        localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                    }
                    foreach (var playerTransaction in playerTransactions)
                    {
                        NumberFormatInfo setPrecision = new NumberFormatInfo();
                        setPrecision.NumberDecimalDigits = Session["DataPrecision"] != null ? Convert.ToInt32(Session["DataPrecision"]) : 0;
                        playerTransaction.Amount = Convert.ToDecimal(Math.Abs(playerTransaction.Amount).ToString("N", setPrecision));
                        playerTransaction.CurrencySymbol = Session["CurrencySymbol"] != null ? Session["CurrencySymbol"].ToString() : string.Empty;
                        if (localZone != null)
                        {
                            playerTransaction.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(playerTransaction.TransactionDTO.UtcDateTime), localZone);
                            playerTransaction.ExpirationDateTime = playerTransaction.ExpirationDTO.HasValue ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(playerTransaction.ExpirationDTO?.UtcDateTime), localZone)
                                : (DateTime?)null;
                        }

                        if (playerTransaction.TransactionType == BucketTransactionType.NCEPIn.Description()
                        || playerTransaction.TransactionType == BucketTransactionType.NCEPOut.Description()
                        || playerTransaction.TransactionType == BucketTransactionType.Reward.ToString())
                        {
                            if (playerPromoTransactions != null && playerPromoTransactions.Any(exp => exp.TransactionID == transactionID))
                            {
                                PlayerPromoTransactions plPromoTransactions = playerPromoTransactions.FirstOrDefault(exp => exp.TransactionID == transactionID);
                                if (plPromoTransactions != null && plPromoTransactions.MachineID.HasValue && !playerTransaction.Property.Contains(ASSET_NUMBER))
                                {
                                    playerTransaction.Property = $"{playerTransaction.Property} {ASSET_NUMBER}-{plPromoTransactions.MachineID}";
                                }
                            }
                        }
                    }

                    Session["PlayerPromoDetailTransactions"] = playerTransactions;
                    promoDetailsGridView.DataSource = playerTransactions;
                    promoDetailsGridView.DataBind();
                    string header = "PROMO TRANSACTION";
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowPromoModal('" + header + "');", true);
                    upPromoModal.Update();
                }
            }
        }

        protected void btnGetResult_Click(object sender, EventArgs e)
        {
            Session["PlayerPromoTransactions"] = null;
            if (IsValidFilter())
            {
                BindPBTDetails();
            }
            else
            {
                playerPromoTransactionsGrid.DataSource = new List<PlayerPromoTransactions>();
                playerPromoTransactionsGrid.DataBind();
            }
        }

        protected void playerPromoTransactionsGrid_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            playerPromoTransactionsGrid.SelectedIndex = -1;
            if (playerPromoTransactionsGrid.PageIndex + 1 == playerPromoTransactionsGrid.PageCount)
            {
                skip = playerPromoTransactionsGrid.PageSize * playerPromoTransactionsGrid.PageCount * ((playerPromoTransactionsGrid.PageIndex + 1) / playerPromoTransactionsGrid.PageCount);
            }
            if (skip == 0)
            {
                BindPBTDetails(skip, true);
            }
            else
            {
                BindPBTDetails(skip, false);
            }
        }

        protected void playerPromoTransactionsGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            playerPromoTransactionsGrid.PageIndex = e.NewPageIndex;
        }

        protected void playerPromoTransactionsGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[7].ForeColor = Color.Red;
                }

                var playerPromoTransactionsGrid = (GridView)sender;
                var playerPromoTransactions = (PlayerPromoTransactions)e.Row.DataItem;
                string transactionTypeName = Regex.Replace(playerPromoTransactions.TransactionTypeName, @"\s", "");
                if (transactionTypeName.ToString().IsIn(BucketTransactionType.NCEPOut.ToString(),
                                                        BucketTransactionType.NCEPIn.ToString(),
                                                        BucketTransactionType.Void.ToString(),
                                                        BucketTransactionType.Expired.ToString(),
                                                        BucketTransactionType.Deleted.ToString(),
                                                        BucketTransactionType.Purge.ToString(),
                                                        BucketTransactionType.Recovered.ToString()))
                {
                    (e.Row.FindControl("lnklblTransDateTime") as LinkButton).Visible = true;
                    (e.Row.FindControl("lblTransDateTime") as Label).Visible = false;
                }
                else
                {
                    (e.Row.FindControl("lblTransDateTime") as Label).Visible = true;
                    (e.Row.FindControl("lnklblTransDateTime") as LinkButton).Visible = false;
                }

                //Universal Flag
                string universalFlag = Globalize("N");
                if (transactionTypeName.IsIn(BucketTransactionType.NCEPIn.ToString(), BucketTransactionType.Void.ToString()) ||
                    (transactionTypeName.Equals(BucketTransactionType.NCEPOut.ToString(), StringComparison.InvariantCultureIgnoreCase) && playerPromoTransactions.PropertyGroupID != 0))
                {
                    universalFlag = Globalize("NotApplicable");
                }
                else if ((transactionTypeName.Equals(BucketTransactionType.NCEPOut.ToString(), StringComparison.InvariantCultureIgnoreCase) && playerPromoTransactions.PropertyGroupID == 0)
                         || playerPromoTransactions.PropertyGroupID == 0)
                {
                    universalFlag = Globalize("Y");
                }
                Label lblIsUniversal = e.Row.FindControl("lblIsUniversal") as Label;
                if (lblIsUniversal != null)
                {
                    lblIsUniversal.Text = lblIsUniversal.ToolTip = universalFlag;
                }
            }
        }

        protected void promoDetailsGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[4].ForeColor = Color.Red;
                }

                var promoDetailsGrid = (GridView)sender;
                promoDetailsGrid.Columns[5].Visible = true;
                //string transactionType = Convert.ToString(promoDetailsGrid.DataKeys[e.Row.RowIndex].Values["TransactionType"]);
                //transactionType = Regex.Replace(transactionType, @"\s", "");
                //if (transactionType.ToUpper().Equals(BucketTransactionType.NCEPOut.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase) ||
                //    transactionType.ToUpper().Equals(BucketTransactionType.Void.ToString().ToUpper(), StringComparison.InvariantCultureIgnoreCase))
                //{
                //    promoDetailsGrid.Columns[5].Visible = true;
                //}
                //else
                //{
                //    promoDetailsGrid.Columns[5].Visible = false;
                //}
            }
        }

        protected void promoDetailsGridView_PageIndexChanged(object sender, EventArgs e)
        {
            promoDetailsGridView.SelectedIndex = -1;
            if (Session["PlayerPromoDetailTransactions"] != null)
            {
                List<PlayerPromoTransactionDetail> playerTransactions = new List<PlayerPromoTransactionDetail>();
                playerTransactions = Session["PlayerPromoDetailTransactions"] as List<PlayerPromoTransactionDetail>;
                promoDetailsGridView.DataSource = playerTransactions;
                promoDetailsGridView.DataBind();
            }
        }

        protected void promoDetailsGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            promoDetailsGridView.PageIndex = e.NewPageIndex;
        }
    }
}