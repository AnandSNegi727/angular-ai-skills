using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Doorman.Common;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageCountDown : BasePage
    {
        private const string BUCKETVIEW_MASTERLIST = "BucketViewMasterList";
        private const string FREEPLAY_BUCKETVIEW = "FreePlayBucketViews";
        private const string COUNTDOWNCONFIG = "CountDownConfig";
        private const string PropertyInfo = "PropertyInfo";

        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        CountDownDAL dal;
        private IBucketPermissionDal _bucketPermissionDal;
        enum RowIndex
        {
            No = 0,
            ID = 1,
            PropertyName = 2,
            TierName = 3,
            GameType = 4,
            SubGameType = 5,
            Denom = 6,
            SubGameDenom = 7,
            Bucket = 8,
            CoinCount = 9,
            PointAward = 10,
            TierID = 11,
            PropertyID = 12,
            BucketID = 13,
            SortOrder = 14,
            Active = 15,
            Action = 16
        };
        private DataTable CountDownTable
        {
            get
            {

                if (ViewState["CountDownDataTable"] != null)
                {
                    return (DataTable)ViewState["CountDownDataTable"];
                }
                else
                    return null;
            }
            set
            {
                ViewState["CountDownDataTable"] = value;
            }
        }

        private List<BucketInfo> BucketInfoCollection
        {
            get => (List<BucketInfo>)ViewState["BucketInfo"];
            set => ViewState["BucketInfo"] = value;
        }

        private List<BucketViewInfo> CompleteBucketViewList
        {
            get { return (List<BucketViewInfo>)ViewState[BUCKETVIEW_MASTERLIST]; }
            set { ViewState[BUCKETVIEW_MASTERLIST] = value; }
        }

        private Dictionary<long, bool> FreePlayBucketViewList
        {
            get { return (Dictionary<long, bool>)ViewState[FREEPLAY_BUCKETVIEW]; }
            set { ViewState[FREEPLAY_BUCKETVIEW] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            dal = new CountDownDAL();
      

            if (this.ValidatePageOnInitialization("MANAGECOUNTDOWN", "MANAGE COUNT DOWN", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {

                if (!Page.IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                    GetAllBucketViews();
                    BindProperty();
                    BindTier();
                    BindChkAllowCountdown();
                    BindStatus();
                    if (ViewState["CountDownDictionary"] == null)
                    {
                        ViewState["CountDownDictionary"] = new Dictionary<short, long>();
                    }
                }
                BindCountDownGrid(GetDataTable());
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        private void BindStatus()
        {
            ddlStatus.Items.Add(new ListItem(Localize("Active"), "1"));
            ddlStatus.Items.Add(new ListItem(Localize("InActive"), "0"));
        }

        private void BindChkAllowCountdown()
        {
            DataSet ds = ConfigDetailsDAL.GetConfigInfoByCode("AllowCountdown");
            if (ds != null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    hidConfigID.Value = ds.Tables[0].Rows[0]["ConfigID"].ToString();
                    chkAllowCountdown.Checked = ds.Tables[0].Rows[0]["ConfigValue1"].ToString() == "Y";
                    chkAllowCountdown.Enabled = true;
                    return;
                }
            }
            chkAllowCountdown.Checked = false;
            chkAllowCountdown.Enabled = false;
        }
        private void BindProperty()
        {
            ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
            StringBuilder SbPropertyList = (StringBuilder)Session["LoginProperties"];
            ddlProperty.DataSource = objConfigurationPropertyManager.getConfigurationProperty(SbPropertyList.ToString(), false);
            ddlProperty.DataTextField = "PropertyName";
            ddlProperty.DataValueField = "PropertyID";
            ddlProperty.DataBind();
            ddlProperty.Items.Insert(0, new ListItem { Text = "All", Value = "0" });
        }
        private void BindTier()
        {
            ddlTier.DataSource = dal.GetTierList();
            ddlTier.DataTextField = "TierName";
            ddlTier.DataValueField = "TierID";
            ddlTier.DataBind();
            ddlTier.Items.Insert(0, new ListItem { Text = "All", Value = "0" });
        }
        protected void ucCustomGrid_OnPageIndexChanged(object sender, EventArgs e)
        {
            BindCountDownGrid(GetDataTable());
        }
        protected void ucCustomGrid_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)RowIndex.ID].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.PropertyName].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.TierName].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.GameType].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.SubGameType].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.Denom].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.SubGameDenom].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.Bucket].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.CoinCount].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.PointAward].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.Action].Width = Unit.Percentage(5);

                e.Row.Cells[(int)RowIndex.ID].Visible = true;
                e.Row.Cells[(int)RowIndex.PropertyName].Visible = true;
                e.Row.Cells[(int)RowIndex.TierName].Visible = true;
                e.Row.Cells[(int)RowIndex.GameType].Visible = true;
                e.Row.Cells[(int)RowIndex.SubGameType].Visible = true;
                e.Row.Cells[(int)RowIndex.Denom].Visible = true;
                e.Row.Cells[(int)RowIndex.SubGameDenom].Visible = true;
                e.Row.Cells[(int)RowIndex.Bucket].Visible = true;
                e.Row.Cells[(int)RowIndex.CoinCount].Visible = true;
                e.Row.Cells[(int)RowIndex.PointAward].Visible = true;
                e.Row.Cells[(int)RowIndex.Action].Visible = true;

                e.Row.Cells[(int)RowIndex.PropertyID].Visible = false;
                e.Row.Cells[(int)RowIndex.TierID].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.SortOrder].Visible = false;
                e.Row.Cells[(int)RowIndex.BucketID].Visible = false;

                e.Row.Cells[(int)RowIndex.ID].Text = Localize("ID");
                e.Row.Cells[(int)RowIndex.PropertyName].Text = Localize("PropertyName");
                e.Row.Cells[(int)RowIndex.TierName].Text = Localize("TierName");
                e.Row.Cells[(int)RowIndex.GameType].Text = Localize("GameType");
                e.Row.Cells[(int)RowIndex.SubGameType].Text = Localize("SubGameType");
                e.Row.Cells[(int)RowIndex.Denom].Text = Localize("MeterDenomination");
                e.Row.Cells[(int)RowIndex.SubGameDenom].Text = Localize("SubGameDenomination");
                e.Row.Cells[(int)RowIndex.Bucket].Text = Globalize("Bucket");
                e.Row.Cells[(int)RowIndex.CoinCount].Text = Localize("CoinCount");
                e.Row.Cells[(int)RowIndex.PointAward].Text = Localize("BalanceEarned");
                e.Row.Cells[(int)RowIndex.Action].Text = Localize("Action");
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)RowIndex.ID].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.PropertyName].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.TierName].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.GameType].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.SubGameType].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.Denom].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.SubGameDenom].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.Bucket].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.CoinCount].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.PointAward].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.Action].Width = Unit.Percentage(5);

                e.Row.Cells[(int)RowIndex.ID].Visible = true;
                e.Row.Cells[(int)RowIndex.PropertyName].Visible = true;
                e.Row.Cells[(int)RowIndex.TierName].Visible = true;
                e.Row.Cells[(int)RowIndex.GameType].Visible = true;
                e.Row.Cells[(int)RowIndex.SubGameType].Visible = true;
                e.Row.Cells[(int)RowIndex.Denom].Visible = true;
                e.Row.Cells[(int)RowIndex.SubGameDenom].Visible = true;
                e.Row.Cells[(int)RowIndex.Bucket].Visible = true;
                e.Row.Cells[(int)RowIndex.CoinCount].Visible = true;
                e.Row.Cells[(int)RowIndex.PointAward].Visible = true;
                e.Row.Cells[(int)RowIndex.Action].Visible = true;

                e.Row.Cells[(int)RowIndex.PropertyID].Visible = false;
                e.Row.Cells[(int)RowIndex.TierID].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.SortOrder].Visible = false;
                e.Row.Cells[(int)RowIndex.BucketID].Visible = false;

                CheckBox chk = (CheckBox)e.Row.Cells[(int)RowIndex.Active].Controls[0];
                chk.Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Text = chk.Checked.ToString();

                LinkButton linkRedeem = (e.Row.FindControl("btnPositive") as LinkButton);
                LinkButton linkVoid = (e.Row.FindControl("btnNegetive") as LinkButton);

                linkRedeem.Text = "Edit";
                linkVoid.Visible = false;

                e.Row.Cells[(int)RowIndex.ID].ToolTip = e.Row.Cells[(int)RowIndex.ID].Text;
                e.Row.Cells[(int)RowIndex.SortOrder].ToolTip = e.Row.Cells[(int)RowIndex.SortOrder].Text;

                e.Row.Cells[(int)RowIndex.PropertyName].ToolTip = e.Row.Cells[(int)RowIndex.PropertyName].Text;
                e.Row.Cells[(int)RowIndex.TierName].ToolTip = e.Row.Cells[(int)RowIndex.TierName].Text;
                e.Row.Cells[(int)RowIndex.GameType].ToolTip = e.Row.Cells[(int)RowIndex.GameType].Text;
                e.Row.Cells[(int)RowIndex.SubGameType].ToolTip = e.Row.Cells[(int)RowIndex.SubGameType].Text;
                e.Row.Cells[(int)RowIndex.Bucket].ToolTip = e.Row.Cells[(int)RowIndex.Bucket].Text;
                e.Row.Cells[(int)RowIndex.Denom].Text = e.Row.Cells[(int)RowIndex.Denom].Text.Replace("&nbsp;", "");
                string denom = string.IsNullOrWhiteSpace(e.Row.Cells[(int)RowIndex.Denom].Text) ? string.Empty : string.Format("{0:F2}", Convert.ToDecimal(e.Row.Cells[(int)RowIndex.Denom].Text));
                e.Row.Cells[(int)RowIndex.Denom].ToolTip = e.Row.Cells[(int)RowIndex.Denom].Text = denom;

                e.Row.Cells[(int)RowIndex.SubGameDenom].Text = e.Row.Cells[(int)RowIndex.SubGameDenom].Text.Replace("&nbsp;", "");
                string subGameDenom = string.IsNullOrWhiteSpace(e.Row.Cells[(int)RowIndex.SubGameDenom].Text) ? string.Empty : string.Format("{0:F2}", Convert.ToDecimal(e.Row.Cells[(int)RowIndex.SubGameDenom].Text));
                e.Row.Cells[(int)RowIndex.SubGameDenom].ToolTip = e.Row.Cells[(int)RowIndex.SubGameDenom].Text = subGameDenom;

                e.Row.Cells[(int)RowIndex.CoinCount].Text = e.Row.Cells[(int)RowIndex.CoinCount].Text.Replace("&nbsp;", "");
                string countCount = string.IsNullOrWhiteSpace(e.Row.Cells[(int)RowIndex.CoinCount].Text) ? string.Empty : string.Format("{0:F2}", Convert.ToDecimal(e.Row.Cells[(int)RowIndex.CoinCount].Text));
                e.Row.Cells[(int)RowIndex.CoinCount].ToolTip = e.Row.Cells[(int)RowIndex.CoinCount].Text = countCount;


                e.Row.Cells[(int)RowIndex.PointAward].Text = e.Row.Cells[(int)RowIndex.PointAward].Text.Replace("&nbsp;", "");
                string pointAward = string.IsNullOrWhiteSpace(e.Row.Cells[(int)RowIndex.PointAward].Text) ? string.Empty : string.Format("{0:F2}", Convert.ToDecimal(e.Row.Cells[(int)RowIndex.PointAward].Text));
                e.Row.Cells[(int)RowIndex.PointAward].ToolTip = e.Row.Cells[(int)RowIndex.PointAward].Text = pointAward;

                e.Row.Cells[(int)RowIndex.PropertyID].ToolTip = e.Row.Cells[(int)RowIndex.PropertyID].Text;
                e.Row.Cells[(int)RowIndex.TierID].ToolTip = e.Row.Cells[(int)RowIndex.TierID].Text;
                e.Row.Cells[(int)RowIndex.Active].ToolTip = e.Row.Cells[(int)RowIndex.Active].Text;
                e.Row.Cells[(int)RowIndex.BucketID].ToolTip = e.Row.Cells[(int)RowIndex.BucketID].Text;

            }
        }
        protected void OutletBtn_Click(object sender, EventArgs e)
        {
            long sourceCountDownId;
            long.TryParse(hidCountDownId.Value, out sourceCountDownId);
            short targetRowIndex = -1;
            short.TryParse(hidTargetID.Value, out targetRowIndex);

            if (sourceCountDownId > 0 && targetRowIndex > -1 && CountDownTable.Rows.Count > 0)
            {
                long targetCountDownId;
                long.TryParse(CountDownTable.Rows[targetRowIndex]["ID"].ToString(), out targetCountDownId);
                if (targetCountDownId > 0)
                {
                    if (dal.UpdateSortOrder(targetCountDownId, sourceCountDownId, objSessionInfo.LoginName))
                    {
                        ucCustomGrid.ClearDataSource();
                        BindCountDownGrid(GetDataTable());
                    }
                }
            }
        }
        protected void ucCustomGrid_EditClicking(object sender, EventArgs e)
        {
            try
            {
                LinkButton EditButton = (LinkButton)sender;
                GridViewRow dcompTransaction = (GridViewRow)EditButton.NamingContainer;

                Session["ID"] = dcompTransaction.Cells[(int)RowIndex.ID].ToolTip;
                ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlProperty, dcompTransaction.Cells[(int)RowIndex.PropertyID].ToolTip);
                ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlTier, dcompTransaction.Cells[(int)RowIndex.TierID].ToolTip);
                txtGameType.Text = dcompTransaction.Cells[(int)RowIndex.GameType].ToolTip.Replace("&nbsp;", "");
                txtSubGameType.Text = dcompTransaction.Cells[(int)RowIndex.SubGameType].ToolTip.Replace("&nbsp;", "");
                ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlStatus, (dcompTransaction.Cells[(int)RowIndex.Active].ToolTip == "True" ? "1" : "0"));
                txtCoinIn.Text = dcompTransaction.Cells[(int)RowIndex.CoinCount].ToolTip.Replace("&nbsp;", "");
                txtDenom.Text = dcompTransaction.Cells[(int)RowIndex.Denom].ToolTip.Replace("&nbsp;", "");
                txtSubGameDenomination.Text = dcompTransaction.Cells[(int)RowIndex.SubGameDenom].ToolTip.Replace("&nbsp;", "");
                ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlBucket, dcompTransaction.Cells[(int)RowIndex.BucketID].ToolTip);
                txtPointsEarned.Text = dcompTransaction.Cells[(int)RowIndex.PointAward].ToolTip.Replace("&nbsp;", "");
                Session["sortOrder"] = dcompTransaction.Cells[(int)RowIndex.SortOrder].ToolTip.Replace("&nbsp;", "");
                lblMessage.Text = "";

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchCountDownPopUp", "LaunchCountDownPopUp('Add/Edit CountDown');", true);
                updPnlAddEdit.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session["ID"] = "0";
            ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlProperty, "All");
            ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlTier, "All");
            txtGameType.Text = "";
            txtSubGameType.Text = "";
            txtSubGameDenomination.Text = "";
            ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlStatus, "1");
            txtCoinIn.Text = "";
            txtDenom.Text = "";
            txtPointsEarned.Text = "";
            Session["sortOrder"] = "100000";
            lblMessage.Text = "";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchCountDownPopUp", "LaunchCountDownPopUp('Add/Edit CountDown');", true);
            updPnlAddEdit.Update();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAddEditCountDonePopup');", true);
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (validCountdown())
            {

                CountDown one = new CountDown();
                one.PropertyID = Convert.ToInt64(ddlProperty.SelectedValue);
                one.TierID = Convert.ToInt64(ddlTier.SelectedValue);
                if (txtDenom.Text != "") one.Denom = Convert.ToDecimal(txtDenom.Text);
                if (txtSubGameDenomination.Text != "") one.SubGameDenom = Convert.ToDecimal(txtSubGameDenomination.Text);
                one.CoinCount = Convert.ToDecimal(txtCoinIn.Text);
                one.PointAward = Convert.ToDecimal(txtPointsEarned.Text);
                one.SortOrder = Convert.ToInt64(Session["sortOrder"].ToString() == string.Empty ? "0" : Session["sortOrder"].ToString());
                one.ID = Convert.ToInt64(Session["ID"].ToString() == string.Empty ? "0" : Session["ID"].ToString());
                if (txtGameType.Text != "") one.GameType = txtGameType.Text;
                if (txtSubGameType.Text != "") one.SubGameType = txtSubGameType.Text;
                one.Active = ddlStatus.SelectedValue == "1";
                one.UpdatedBy = objSessionInfo.LoginName;
                long bucketViewId = 0;
                long.TryParse(ddlBucket.SelectedValue, out bucketViewId);
                if (bucketViewId > 0)
                    one.BucketViewId = bucketViewId;
                dal.CountDown_Save(one);
                InvalidateCountDownConfigCache();
                BindCountDownGrid(GetDataTable());
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAddEditCountDonePopup');", true);
            }
        }
        private bool validCountdown()
        {
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtCoinIn, Localize("CoinIn"), lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtPointsEarned, Localize("BalanceEarned"), lblMessage)) return false;
            if (txtDenom.Text != "" && ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtDenom, Localize("MeterDenom"), lblMessage)) return false;
            if (txtSubGameDenomination.Text != "" && ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtSubGameDenomination, Localize("SubGameDenom"), lblMessage)) return false;
            return true;
        }
        protected void chkAllowCountdown_CheckedChanged(object sender, EventArgs e)
        {
            ConfigDetailsManager dal = new ConfigDetailsManager();
            dal.UpdateConfig(Convert.ToInt64(hidConfigID.Value), "", "", chkAllowCountdown.Checked ? "Y" : "N", "", false, "", objSessionInfo.LoginName);
        }
        private void GetAllBucketViews()
        {

            if (this.BucketInfoCollection.IsNullOrEmpty())
            {
                this.BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            }

            if (this.CompleteBucketViewList.IsNullOrEmpty() || this.FreePlayBucketViewList.IsNullOrEmpty())
            {
                List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                if (extendedBucketViewList != null)
                {
                    extendedBucketViewList = extendedBucketViewList.Where(x =>
                        x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                    List<long> adGroupIds = this.GetAdGroupIds();
                    _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.PennDB);
                    var bucketViewAdGroups = _bucketPermissionDal.GetAllBucketViewAdGroup(adGroupIds);
                    ValidateBucketViewRequest request = new ValidateBucketViewRequest()
                    {
                        BucketViewsToValidate = extendedBucketViewList,
                        Buckets = this.BucketInfoCollection,
                        BucketViewAdGroups = bucketViewAdGroups,
                        BucketStatuses = new[] { BucketStatus.Active },
                        CurrentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])),
                        ExcludeDComp = true,
                        ExcludeFreePlayBuckets = true,
                        ExcludeTierPoint = false,
                        ExcludePromo = true
                    };
                    var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
                    this.CompleteBucketViewList = response.ValidBucketViews;
                }
            }

            ddlBucket.DataSource = CompleteBucketViewList;
            ddlBucket.DataTextField = "DisplayName";
            ddlBucket.DataValueField = "Id";
            ddlBucket.DataBind();

            ddlCountDownBucket.DataSource = CompleteBucketViewList;
            ddlCountDownBucket.DataTextField = "DisplayName";
            ddlCountDownBucket.DataValueField = "Id";
            ddlCountDownBucket.DataBind();


        }
        private void InvalidateCountDownConfigCache()
        {

            List<string> cacheKeys = new List<string>();
            cacheKeys.Add(COUNTDOWNCONFIG);
            try
            {
                ApiHelper.RestApiAccess.InvalidateCache(cacheKeys, PropertyInfo);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }
        private List<long> GetAdGroupIds()
        {
            List<long> adGroupIds = null;
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (objSessionInfo != null)
                {
                    AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                    adGroupIds = objaccesscontrolmanager.GetAdGroupList(objSessionInfo.lstActiveDirGrpInfo, objSessionInfo.ADGroups.ToString().Split(',').ToList(), objSessionInfo.GlobalPrivilege);
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }

            return adGroupIds;
        }
        private void LogErrorAndReportIssueOnUI(Exception ex, [CallerMemberName] string memberName = "", bool reportOnUI = true)
        {
            ErrorLoggerDAL.ErrorLog(memberName, this.GetType().Name, ex.ToString());
            this.ShowHideErrorMessage(reportOnUI, Globalize(GlobalResourceKeys.CONTACT_ADMIN_ON_ERROR_KEY));
        }
        private void ShowHideErrorMessage(bool show, string message = null, bool isError = true)
        {
            lblMessage.Visible = show;
            if (show)
            {
                lblMessage.Text = message;
                lblMessage.ForeColor = isError ? Color.Red : Color.Green;
            }
            else
            {
                lblMessage.Text = string.Empty;
            }
        }

        private void BindCountDownGrid(DataTable data)
        {
            string[] columnsToBeDeleted = { "Name", "Description", "CreatedBy", "CreatedDate", "UpdatedBy", "UpdatedDate" };
            String[] columns = { "ID", "PropertyName", "TierName", "GameType", "SubGameType", "Denom", "SubGameDenom", "Bucket", "CoinCount", "PointAward" };
            foreach (string ColName in columnsToBeDeleted)
            {
                if (data.Columns.Contains(ColName))
                    data.Columns.Remove(ColName);
            }
            ucCustomGrid.ClearDataSource();

            ucCustomGrid.DataSource = ReorderTable(data, columns);
            ucCustomGrid.DataKeyNames = new string[] { "ID" };
            ucCustomGrid.DataBind();
        }
        private DataTable ReorderTable(DataTable table, params String[] columns)
        {
            for (int i = 0; i < columns.Length; i++)
            {
                table.Columns[columns[i]].SetOrdinal(i);
            }
            return table;
        }
        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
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
        private DataTable GetDataTable()
        {
            DataSet ds = dal.GetCountDownList(ddlActive.SelectedValue, string.Empty, Convert.ToInt16(ddlCountDownBucket.SelectedValue));
            DataTable datatable = ds.Tables[0];
            CountDownTable = ds.Tables[0];
            return datatable;
        }
    }
}