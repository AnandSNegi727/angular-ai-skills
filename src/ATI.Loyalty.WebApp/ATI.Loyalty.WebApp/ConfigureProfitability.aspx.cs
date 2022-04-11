using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.Common.Shared.Entity;
using BUSINESS.Manager;
using BUSINESS.Utility;
using BUSINESS.Utitlity;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using HA.HALo.WebApp.App_Constants;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.CommonBase;
using HA.HALo.WebApp.CommonHelper;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utils;

namespace HA.HALo.WebApp
{
    public partial class ConfigureProfitability : BasePage
    {
        #region Constants
        private const string CONFIGURE_PROFITABILITY = "CONFIGURE_PROFITABILITY";
        private const string DefaultDropDownItem = "- Select -";
        private const string BUCKETVIEW_MASTERLIST = "BucketViewMasterList";
        private const string FREEPLAY_BUCKETVIEW = "FreePlayBucketViews";
        private const string BUCKETVIEW_FILTERED_LIST = "BucketViewFilteredList";
        private const string PROFITABILITY_DATABASE_SAVED_VERSION = "ProfitabilityDatabaseSavedVersion";
        private const string PROFITABILITY_USER_CHANGED_VERSION = "ProfitabilityUserChangedVersion";
        private const string REVENUE_DATAPOINT_TYPE = "R";
        private const string EXPENSE_DATAPOINT_TYPE = "E";
        private const string ExpenseKey = "Expense";
        private const string BucketsMappedKey = "BucketsMapped";
        private const string BucketsNotSelectedKey = "BucketsNotSelected";
        private const string CurrencyRequiredKey = "CurrencyRequired";
        private const string IncorrectPrecisionKey = "IncorrectPrecision";
        private const string DIRTY_MAPPING_ALERT_KEY = "DirtyMappingAlertError";
        private const string MESSAGE_BOX_ORIGINATOR = "ORIGINATOR";
        private const string IGNORE_DIRTY_MAPPING = "IgnoreDirtyMapping";
        private const string SUCCESSFULLY_SAVED_MESSAGE_KEY = "SucessfullySavedMessage";
        private const string CANCEL_CONFIRMATION_KEY = "CancelConfirmation";
        private const string INVALID_MAPPING_ALERT = "InvalidExpenseBucketConfigurationAlert";

        #endregion

        #region Field and Properties
        private enum RowIndex { No = 0, ExpenseName = 1, BucketsIncluded = 2, Action = 3 };
        private GroupPermissionInfo groupPermission = null;
        private SessionInfo _sessionInfo;
        private static BucketLookup _bucketLookUps;
        private IBucketPermissionDal _bucketPermissionDal;
        public BucketLookup BucketLookUps
        {
            get
            {
                if (_bucketLookUps == null)
                {
                    _bucketLookUps = BucketApiHandler.ApiAccess.GetBucketLookUps();
                }

                return _bucketLookUps;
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

        private Dictionary<int, bool> FreePlayBucketViewList
        {
            get { return (Dictionary<int, bool>)ViewState[FREEPLAY_BUCKETVIEW]; }
            set { ViewState[FREEPLAY_BUCKETVIEW] = value; }
        }

        private Dictionary<string, List<BucketViewInfo>> ExpenseAndCurrencySpecificBucketViewList
        {
            get { return (Dictionary<string, List<BucketViewInfo>>)ViewState[BUCKETVIEW_FILTERED_LIST]; }
            set { ViewState[BUCKETVIEW_FILTERED_LIST] = value; }
        }

        private ProfitabilityConfigurationData ProfitabilityConfigurationData_UserVersion
        {
            get { return (ProfitabilityConfigurationData)ViewState[PROFITABILITY_USER_CHANGED_VERSION]; }
            set { ViewState[PROFITABILITY_USER_CHANGED_VERSION] = value; }
        }

        private ProfitabilityConfigurationData ProfitabilityConfigurationData_DatabaseVersion
        {
            get { return (ProfitabilityConfigurationData)ViewState[PROFITABILITY_DATABASE_SAVED_VERSION]; }
            set { ViewState[PROFITABILITY_DATABASE_SAVED_VERSION] = value; }
        }
        #endregion

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization(nameof(groupPermission.CONFIGUREPROFITABILITY), Localize(CONFIGURE_PROFITABILITY), ref _sessionInfo, ref groupPermission, ucMessage))
                {
                    this.ShowHideErrorMessage(false);
                    if (!IsPostBack)
                    {
                        this.RefreshCompletePage();                        
                    }

                    this.BindExpenseBucketConfigurationSummary(ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping);
                }
                else
                {
                    this.OnErrorWhileLoadingPage();
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
            try
            {
                ExpenseRevenueManager expenseMgr = new ExpenseRevenueManager();
                if (this.ValidateProfitabilityConfiguration())
                {
                    this.PrepareDataForUpdate();
                    bool success = expenseMgr.UpdateProfitabilityConfiguration(ProfitabilityConfigurationData_UserVersion);
                    if (success)
                    {
                        this.ShowHideErrorMessage(true, Localize(SUCCESSFULLY_SAVED_MESSAGE_KEY), isError: false);
                        this.BindExistingConfiguration();
                    }
                    else
                    {
                        this.ShowHideErrorMessage(true, Globalize(GlobalResourceKeys.CONTACT_ADMIN_ON_ERROR_KEY));
                    }
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }

            btnSave.Enabled = true;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            btnCancel.Enabled = false;
            try
            {
                if (byte.TryParse(txtEBucketPrecision.Text, out byte precision))
                {
                    ProfitabilityConfigurationData_UserVersion.Precision = precision;
                }

                if (ProfitabilityConfigurationData_DatabaseVersion.Equals(ProfitabilityConfigurationData_UserVersion))
                {
                    this.ShowHideErrorMessage(false);
                }
                else
                {
                    this.ViewState[MESSAGE_BOX_ORIGINATOR] = nameof(this.btnCancel_Click);
                    this.InvokeMessagePopup(ucMessage, true, true, Globalize(GlobalResourceKeys.NO_KEY), Globalize(GlobalResourceKeys.YES_KEY), Localize(CANCEL_CONFIRMATION_KEY), Localize(CONFIGURE_PROFITABILITY), Enums.ModalType.Warning, isOnMasterPage: false);
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }

            btnCancel.Enabled = true;
        }

        protected void customViewExpenseBucketMapping_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    e.Row.Cells[(int)RowIndex.ExpenseName].Visible = true;
                    e.Row.Cells[(int)RowIndex.BucketsIncluded].Visible = true;
                    e.Row.Cells[(int)RowIndex.Action].Visible = false;
                    e.Row.Cells[(int)RowIndex.ExpenseName].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)RowIndex.BucketsIncluded].Width = Unit.Percentage(5);
                }
                else if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Cells[(int)RowIndex.ExpenseName].Attributes.Add("style", "text-align:left;");
                    e.Row.Cells[(int)RowIndex.BucketsIncluded].Attributes.Add("style", "text-align:left;");
                    e.Row.Cells[(int)RowIndex.ExpenseName].Visible = true;
                    e.Row.Cells[(int)RowIndex.BucketsIncluded].Visible = true;
                    e.Row.Cells[(int)RowIndex.Action].Visible = false;
                    e.Row.Cells[(int)RowIndex.ExpenseName].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)RowIndex.BucketsIncluded].Width = Unit.Percentage(5);
                    e.Row.Cells[(int)RowIndex.ExpenseName].ToolTip = e.Row.Cells[(int)RowIndex.ExpenseName].Text;
                    e.Row.Cells[(int)RowIndex.BucketsIncluded].ToolTip = e.Row.Cells[(int)RowIndex.BucketsIncluded].Text;
                    if (e.Row.Cells[(int)RowIndex.BucketsIncluded].Text.Length > 80)
                    {
                        e.Row.Cells[(int)RowIndex.BucketsIncluded].Text = $@"{e.Row.Cells[(int)RowIndex.BucketsIncluded].Text.Substring(0, 80)}...";
                    }
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        #region Include/Exclude Data-Points events
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            this.IncludeExcludeDataPoint(lstEventsNotIncluded, false, false, false, true);
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            this.IncludeExcludeDataPoint(lstEventsNotIncluded, true, true, false, true);
        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            this.IncludeExcludeDataPoint(lstEventsIncluded, false, false, true, true);
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            this.IncludeExcludeDataPoint(lstEventsIncluded, true, false, true, true);
        }

        protected void btnAddOneExpense_Click(object sender, EventArgs e)
        {
            try
            {
                this.IncludeExcludeDataPoint(lstNotIncludedExpense, false, false, false, false);
                lstIncludedExpense_SelectedIndexChanged(lstIncludedExpense, null);
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        protected void btnAddAllExpense_Click(object sender, EventArgs e)
        {
            try
            {
                this.IncludeExcludeDataPoint(lstNotIncludedExpense, true, true, false, false);
                lstIncludedExpense_SelectedIndexChanged(lstIncludedExpense, null);
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        protected void btnRemoveOneExpense_Click(object sender, EventArgs e)
        {
            try
            {
                List<byte> excludedExpenses = this.IncludeExcludeDataPoint(lstIncludedExpense, false, false, true, false);
                lstIncludedExpense_SelectedIndexChanged(lstIncludedExpense, null);
                this.ResetExpensesAndBucketMappings(excludedExpenses);
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        protected void btnRemoveAllExpense_Click(object sender, EventArgs e)
        {
            try
            {
                this.IncludeExcludeDataPoint(lstIncludedExpense, true, false, true, false);
                lstIncludedExpense_SelectedIndexChanged(lstIncludedExpense, null);
                this.ResetExpensesAndBucketMappings();
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        #endregion

        protected void MessagePopUp_Cancel(object sender, EventArgs e)
        {
            try
            {
                if (this.ViewState[MESSAGE_BOX_ORIGINATOR] != null)
                {
                    switch (this.ViewState[MESSAGE_BOX_ORIGINATOR].ToString())
                    {
                        case nameof(this.HasExpenseBucketMappingGoneDirtyOnUI):
                            {
                                this.ViewState[IGNORE_DIRTY_MAPPING] = false;
                            }
                            break;
                        default:
                            break;
                    }

                    this.ViewState[MESSAGE_BOX_ORIGINATOR] = null;
                }
                else
                {
                    Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        protected void ucMessage_Proceed(object sender, EventArgs e)
        {
            try
            {
                if (this.ViewState[MESSAGE_BOX_ORIGINATOR] != null)
                {
                    switch (this.ViewState[MESSAGE_BOX_ORIGINATOR].ToString())
                    {
                        case nameof(this.HasExpenseBucketMappingGoneDirtyOnUI):
                            {
                                this.ViewState[IGNORE_DIRTY_MAPPING] = true;
                                this.btnSave_Click(null, null);
                            }
                            break;
                        case nameof(this.btnCancel_Click):
                            {
                                this.RefreshCompletePage();
                                this.BindExpenseBucketConfigurationSummary(ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping);
                            }
                            break;
                        default:
                            break;
                    }

                    this.ViewState[MESSAGE_BOX_ORIGINATOR] = null;
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        protected void ddlEBucketCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (short.TryParse(ddlEBucketCurrency.SelectedValue, out short currencyId))
                {
                    this.ProfitabilityConfigurationData_UserVersion.CurrencyId = currencyId;
                    if (sender != null)// Reset included expenses and mappngs only when it is user trigerred event, on page refresh, no need to do as database version will be reflected on UI
                    {
                        this.btnRemoveAllExpense_Click(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        protected void btnAddUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                btnAddUpdate.Enabled = false;
                int[] selectedBucketIndexesOnUI = ddlBucketType.GetSelectedIndices();
                int[] selectedExpenseIndexOnUI = lstIncludedExpense.GetSelectedIndices();
                if (lstIncludedExpense.Items[selectedExpenseIndexOnUI[0]].Text.IsIn(
                    GlobalConstants.KIOSK_OFFER_REDEEMED_EXPENSE,
                    GlobalConstants.OFFER_REDEEMED_EXPENSE,
                    GlobalConstants.TRANSPORT_MANAGEMENT_OFFERS_REDEEMED_EXPENSE))
                {
                    if (selectedBucketIndexesOnUI.Length > 0)
                    {
                        this.AddExpenseAndBucketMappingToUserVersion(selectedBucketIndexesOnUI);
                    }
                }
                else
                {
                    if (selectedBucketIndexesOnUI.Length == 0)
                    {
                        this.ShowHideErrorMessage(true, Localize(BucketsNotSelectedKey));
                    }
                    else
                    {
                        this.AddExpenseAndBucketMappingToUserVersion(selectedBucketIndexesOnUI);
                    }
                }

                btnAddUpdate.Enabled = true;
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        protected void lstIncludedExpense_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var lstBox = sender as ListBox;
                this.UpdateBucketSelectionAndState(lstBox);
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        #endregion

        #region Private Methods
        private void AddExpenseAndBucketMappingToUserVersion(int[] selectedBucketIndexesOnUI)
        {
            try
            {
                this.AddOrUpdateExpenseBucketsMappings(selectedBucketIndexesOnUI);
                this.BindExpenseBucketConfigurationSummary(ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping);
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }


        private void AddOrUpdateExpenseBucketsMappings(int[] selectedBucketIndexesOnUI)
        {
            try
            {
                List<byte> selectedDataPointIdsOnUI = new List<byte>();
                List<short> selectedBucketViewIdsOnUI = new List<short>();
                selectedDataPointIdsOnUI.AddRange(this.GetIncludedExpensesOnUI());
                selectedBucketViewIdsOnUI.AddRange(this.GetSelectedBucketsOnUI(selectedBucketIndexesOnUI));
                selectedDataPointIdsOnUI.ForEach(x =>
                {
                    var mapItem = ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.FirstOrDefault(y => x.Equals(y.DataPointID));
                    if (mapItem == null)
                    {
                        mapItem = new ProfitabilityDataPointBucketViewMap() { DataPointID = x };
                    }
                    else
                    {
                        mapItem.BucketViewIDCollection.Clear();
                    }

                    mapItem.BucketViewIDCollection.AddRange(selectedBucketViewIdsOnUI);
                    ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.RemoveAll(y => y.DataPointID.Equals(x));
                    ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.Add(mapItem);
                });
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }
        private bool HasExpenseBucketMappingGoneDirtyOnUI()
        {
            bool havePendingChanges = false;
            try
            {
                int[] selectedBucketIndices = null;
                List<byte> selectedDataPointIdsOnUI = new List<byte>();
                List<short> selectedBucketViewIdsOnUI = new List<short>();
                selectedDataPointIdsOnUI.AddRange(this.GetIncludedExpensesOnUI());
                selectedBucketViewIdsOnUI.AddRange(this.GetSelectedBucketsOnUI(selectedBucketIndices, recalculateSelection: true));
                foreach (var x in selectedDataPointIdsOnUI)
                {
                    string expenseName = this.ProfitabilityConfigurationData_UserVersion.DataPoints.FirstOrDefault(d => d.ID.Equals(x)).Name;
                    bool isOfferExpense = !string.IsNullOrWhiteSpace(expenseName) 
                        && expenseName.IsIn(GlobalConstants.KIOSK_OFFER_REDEEMED_EXPENSE,
                        GlobalConstants.OFFER_REDEEMED_EXPENSE,
                        GlobalConstants.TRANSPORT_MANAGEMENT_OFFERS_REDEEMED_EXPENSE);
                    var mapItem = ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.FirstOrDefault(y => x.Equals(y.DataPointID));
                    havePendingChanges = !isOfferExpense && ((mapItem == null)
                        || (selectedBucketViewIdsOnUI.IsNullOrEmpty()
                        || !selectedBucketViewIdsOnUI.Count.Equals(mapItem.BucketViewIDCollection.Count)
                        || !selectedBucketViewIdsOnUI.All(y => y.IsIn<short>(mapItem.BucketViewIDCollection.ToArray()))));
                    if (havePendingChanges)
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }

            return havePendingChanges;
        }
        private List<short> GetSelectedBucketsOnUI(int[] selectedBucketIndexes, bool recalculateSelection = false)
        {
            List<short> selectedBucketViewIds = new List<short>();
            try
            {
                if (recalculateSelection)
                {
                    selectedBucketIndexes = ddlBucketType.GetSelectedIndices();
                }

                for (int i = 0; i < selectedBucketIndexes.Length; i++)
                {
                    if (short.TryParse(ddlBucketType.Items[selectedBucketIndexes[i]].Value, out short bucketViewId))
                    {
                        selectedBucketViewIds.Add(bucketViewId);
                    }
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }

            return selectedBucketViewIds;
        }

        private void OnErrorWhileLoadingPage()
        {
            dvConfigureProfitability.Visible = false;
        }

        private void BindExistingConfiguration()
        {
            try
            {
                ExpenseRevenueManager expenseRevenueMgr = new ExpenseRevenueManager();
                ProfitabilityConfigurationData profitabilityConfigurationData = expenseRevenueMgr.GetProfitabilityConfigurationData();
                this.ProfitabilityConfigurationData_DatabaseVersion = profitabilityConfigurationData;
                this.ProfitabilityConfigurationData_UserVersion = profitabilityConfigurationData.Clone();
                txtEBucketPrecision.Text = profitabilityConfigurationData?.Precision.ToString();
                this.SetupDataPointsOnUI(profitabilityConfigurationData.DataPoints);
                ddlEBucketCurrency.SelectedValue = profitabilityConfigurationData.CurrencyId.ToString();
                this.ddlEBucketCurrency_SelectedIndexChanged(null, null);
                ddlBucketType.ClearSelection();
                ddlBucketType.Enabled = btnAddUpdate.Enabled = false;
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        private void SetupDataPointsOnUI(List<ExpenseRevenue> lstRevenueExpense, bool? isRevenue = null)
        {
            try
            {
                List<ExpenseRevenue> lstRevenu = lstRevenueExpense.Where(x => x.ProfitabilityType == REVENUE_DATAPOINT_TYPE).OrderBy(y => y.Name).ToList();
                List<ExpenseRevenue> lstExpense = lstRevenueExpense.Where(x => x.ProfitabilityType == EXPENSE_DATAPOINT_TYPE).OrderBy(y => y.Name).ToList();
                if (!isRevenue.HasValue || isRevenue.GetValueOrDefault())
                {
                    lstEventsIncluded.DataSource = lstRevenu.Where(x => x.Active).ToList();
                    lstEventsIncluded.DataTextField = "Name";
                    lstEventsIncluded.DataValueField = "ID";
                    lstEventsIncluded.DataBind();

                    lstEventsNotIncluded.DataSource = lstRevenu.Where(x => !x.Active).ToList();
                    lstEventsNotIncluded.DataTextField = "Name";
                    lstEventsNotIncluded.DataValueField = "ID";
                    lstEventsNotIncluded.DataBind();
                }

                if (!isRevenue.HasValue || !isRevenue.GetValueOrDefault())
                {
                    lstIncludedExpense.DataSource = lstExpense.Where(x => x.Active).ToList();
                    lstIncludedExpense.DataTextField = "Name";
                    lstIncludedExpense.DataValueField = "ID";
                    lstIncludedExpense.DataBind();

                    lstNotIncludedExpense.DataSource = lstExpense.Where(x => !x.Active).ToList();
                    lstNotIncludedExpense.DataTextField = "Name";
                    lstNotIncludedExpense.DataValueField = "ID";
                    lstNotIncludedExpense.DataBind();
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }
        private List<byte> IncludeExcludeDataPoint(ListBox lstBox, bool isAll, bool allActive, bool isItIncludedBox, bool isRevenue)
        {
            List<byte> selectedDataPoints = new List<byte>();
            try
            {
                foreach (ListItem dataPoint in lstBox.Items)
                {
                    if (byte.TryParse(dataPoint.Value, out byte dataPointId))
                    {
                        if (isAll || dataPoint.Selected)
                        {
                            selectedDataPoints.Add(dataPointId);
                        }

                        this.UpdateStateOfDataPoint(dataPointId, active: isAll ? allActive : (isItIncludedBox ? !dataPoint.Selected : dataPoint.Selected));
                    }
                }

                lstBox.ClearSelection();
                this.SetupDataPointsOnUI(ProfitabilityConfigurationData_UserVersion.DataPoints, isRevenue: isRevenue);
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
            return selectedDataPoints;
        }

        private void UpdateStateOfDataPoint(byte dataPointId, bool active = true, bool userVersion = true)
        {
            try
            {
                if (userVersion)
                {
                    ProfitabilityConfigurationData_UserVersion.DataPoints.FirstOrDefault(x => x.ID.Equals(dataPointId)).Active = active;
                }
                else
                {
                    ProfitabilityConfigurationData_DatabaseVersion.DataPoints.FirstOrDefault(x => x.ID.Equals(dataPointId)).Active = active;
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        private void BindBucketDropDown(List<byte> selectedExpenseIds)
        {
            try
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
                            ExcludeDComp = false,
                            ExcludeFreePlayBuckets= false,
                            ExcludeTierPoint = false,
                            ExcludePromo = false
                        };

                        var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
                        this.CompleteBucketViewList = response.ValidBucketViews;
                        this.FreePlayBucketViewList = response.BucketViewFreePlayStatus;
                    }
                }

                if (!selectedExpenseIds.IsNullOrEmpty())
                {
                    string expenseName = string.Empty;
                    foreach (var expenseId in selectedExpenseIds)
                    {
                        expenseName = this.ProfitabilityConfigurationData_UserVersion.DataPoints.FirstOrDefault(d => d.ID.Equals(expenseId)).Name;
                        this.ExpenseAndCurrencySpecificBucketViewList[expenseName] = this.ResolveBucketViewsForSelectedExpense(expenseName, this.BucketInfoCollection, this.FreePlayBucketViewList);
                        this.ExpenseAndCurrencySpecificBucketViewList[expenseName] = this.ExpenseAndCurrencySpecificBucketViewList[expenseName].Where(x => this.ProfitabilityConfigurationData_UserVersion.CurrencyId.Equals(x.BucketInfo.FirstOrDefault(y => y.IsPrimaryBucket)?.CurrencyId)).ToList<BucketViewInfo>();
                    }

                    if (selectedExpenseIds.Count.Equals(1))
                    {
                        ddlBucketType.DataSource = this.ExpenseAndCurrencySpecificBucketViewList[expenseName];
                        ddlBucketType.DataTextField = "DisplayName";
                        ddlBucketType.DataValueField = "Id";
                        ddlBucketType.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        private Dictionary<string, List<BucketViewInfo>> GetEmptyMap()
        {
            Dictionary<string, List<BucketViewInfo>> expenseBucketViewsMap = new Dictionary<string, List<BucketViewInfo>>();
            try
            {
                expenseBucketViewsMap.Add(GlobalConstants.AWARD_REDEEMED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.DOWNLOADED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.EVENT_MANAGEMENT_REDEEMED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.KIOSK_OFFER_REDEEMED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.OFFER_REDEEMED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.PRIZES_REDEEMED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.REDEEMED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.TRANSPORT_MANAGEMENT_AWARD_REDEEMED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.TRANSPORT_MANAGEMENT_OFFERS_REDEEMED_EXPENSE, new List<BucketViewInfo>());
                expenseBucketViewsMap.Add(GlobalConstants.TRANSPORT_MANAGEMENT_REDEEMED_EXPENSE, new List<BucketViewInfo>());
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }

            return expenseBucketViewsMap;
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

        private List<BucketViewInfo> ResolveBucketViewsForSelectedExpense(string selectedExpense, List<BucketInfo> allBuckets, Dictionary<int, bool> freePlayBuckets)
        {
            List<BucketViewInfo> filteredBucketViewInfos = new List<BucketViewInfo>();
            List<BucketViewInfo> localCompleteBucketViewInfos = new List<BucketViewInfo>();
            localCompleteBucketViewInfos.AddRange(this.CompleteBucketViewList);
            try
            {
                if (!string.IsNullOrWhiteSpace(selectedExpense)
                        && !localCompleteBucketViewInfos.IsNullOrEmpty()
                        && this.ExpenseAndCurrencySpecificBucketViewList.ContainsKey(selectedExpense))
                {
                    switch (selectedExpense)
                    {
                        case GlobalConstants.REDEEMED_EXPENSE:
                            {
                                localCompleteBucketViewInfos.RemoveAll(x => x.Name.IsIn(AppConstants.SeededBucket_TierPoints, AppConstants.SeededBucket_UniversalPoints));
                                filteredBucketViewInfos = localCompleteBucketViewInfos;
                            }
                            break;
                        case GlobalConstants.DOWNLOADED_EXPENSE:
                            {
                                var egmDownloadableBuckets = allBuckets.Where(x => x.IsActive && x.IsRedeemableAtEGM).Select(y => y.ID);
                                if (!egmDownloadableBuckets.IsNullOrEmpty())
                                {									
                                    filteredBucketViewInfos = localCompleteBucketViewInfos.Where(x => egmDownloadableBuckets.Any(z => z == (x.BucketInfo.FirstOrDefault(y => y.IsPrimaryBucket)?.Id??0))).ToList(); 
                                }

                                if (!filteredBucketViewInfos.Any(y => y.Name.Equals(AppConstants.SeededBucket_UniversalPoints)))
                                {
                                    filteredBucketViewInfos.Add(localCompleteBucketViewInfos.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)));
                                }
                            }
                            break;
                        case GlobalConstants.AWARD_REDEEMED_EXPENSE:
                        case GlobalConstants.TRANSPORT_MANAGEMENT_AWARD_REDEEMED_EXPENSE:
                            {
                                DashBoardBucketAwardManager bucketAwardManager = new DashBoardBucketAwardManager();
                                var bucketAwardsList = bucketAwardManager.GetNotAssignedBucketAward(0, "A", 0, int.MaxValue,null);
                                var awardBucketViewIds = bucketAwardsList.Select(y => y.BucketViewId).Distinct();
                                filteredBucketViewInfos = localCompleteBucketViewInfos.Where(x => x.Id.IsIn(awardBucketViewIds.ToArray())).ToList();
                            }
                            break;
                        case GlobalConstants.OFFER_REDEEMED_EXPENSE:
                        case GlobalConstants.KIOSK_OFFER_REDEEMED_EXPENSE:
                        case GlobalConstants.TRANSPORT_MANAGEMENT_OFFERS_REDEEMED_EXPENSE:
                            {
                                filteredBucketViewInfos.Add(localCompleteBucketViewInfos.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)));
                            }
                            break;
                        case GlobalConstants.TRANSPORT_MANAGEMENT_REDEEMED_EXPENSE:
                            {
                                if (int.TryParse(Session["LoginUserId"]?.ToString(), out var userId))
                                {
                                    var compBucketViews = ActiveCompBucketViews.Get(userId);
                                    filteredBucketViewInfos.AddRange(compBucketViews?.Select(x => x.Item1).Distinct());
                                    filteredBucketViewInfos = BucketViewsHelper.Instance().FilterOutPointInTimeBucketViews(filteredBucketViewInfos, allBuckets);
                                    filteredBucketViewInfos.Add(localCompleteBucketViewInfos.FirstOrDefault(x => x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)));
                                }
                            }
                            break;
                        case GlobalConstants.EVENT_MANAGEMENT_REDEEMED_EXPENSE:
                            {
                                localCompleteBucketViewInfos.RemoveAll(x => x.Name.IsIn(AppConstants.SeededBucket_TierPoints, AppConstants.SeededBucket_UniversalPoints));
                                filteredBucketViewInfos = BucketViewHelper.FilterOutPointInTimeBucketViews(localCompleteBucketViewInfos);
                            }
                            break;
                        case GlobalConstants.PRIZES_REDEEMED_EXPENSE:
                            {

                                localCompleteBucketViewInfos.RemoveAll(x => x.Name.IsIn(AppConstants.SeededBucket_TierPoints, AppConstants.SeededBucket_UniversalPoints));
                                localCompleteBucketViewInfos = BucketViewHelper.FilterOutPointInTimeBucketViews(localCompleteBucketViewInfos);
                                localCompleteBucketViewInfos.RemoveAll(x => freePlayBuckets.ContainsKey(x.Id) && freePlayBuckets[x.Id]);
                                filteredBucketViewInfos = localCompleteBucketViewInfos;
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }

            return filteredBucketViewInfos;
        }

        private void ResetExpensesAndBucketMappings(List<byte> excludedExpenseIds = null)
        {
            try
            {
                if (excludedExpenseIds.IsNullOrEmpty())
                {
                    ProfitabilityConfigurationData_UserVersion?.DataPointBucketViewMapping?.Clear();
                }
                else
                {
                    ProfitabilityConfigurationData_UserVersion?.DataPointBucketViewMapping.RemoveAll(x => excludedExpenseIds.Contains(x.DataPointID));
                }

                this.BindExpenseBucketConfigurationSummary(ProfitabilityConfigurationData_UserVersion?.DataPointBucketViewMapping);
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        private void BindCurrency(BucketLookup bucketLookUps)
        {
            try
            {
                if (bucketLookUps != null)
                {
                    var currencyList = new List<Currencies>() { new Currencies { CurrencyID = 0, CurrencyName = DefaultDropDownItem } };
                    var settingCurrencyList = bucketLookUps.Currencies.ToList().OrderBy(x => x.CurrencyName).ToList();
                    currencyList.AddRange(settingCurrencyList);
                    ddlEBucketCurrency.Items.Clear();
                    ddlEBucketCurrency.DataSource = currencyList;
                    ddlEBucketCurrency.DataTextField = "CurrencyName";
                    ddlEBucketCurrency.DataValueField = "CurrencyID";
                    ddlEBucketCurrency.DataBind();
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        private void BindExpenseBucketConfigurationSummary(List<ProfitabilityDataPointBucketViewMap> expenseBucketViewsMappings)
        {
            try
            {
                DataTable summaryTable = new DataTable();
                summaryTable.Columns.Add(Localize(ExpenseKey));
                summaryTable.Columns.Add(Localize(BucketsMappedKey));
                DataView summaryView = null;
                if (!expenseBucketViewsMappings.IsNullOrEmpty())
                {
                    foreach (ProfitabilityDataPointBucketViewMap mapItem in expenseBucketViewsMappings)
                    {
                        List<string> bucketViewNames = new List<string>();
                        mapItem.BucketViewIDCollection.ForEach(x =>
                        {
                            bucketViewNames.Add(this.CompleteBucketViewList.FirstOrDefault(bv => bv.Id.Equals(x))?.DisplayName);
                        });

                        var row = summaryTable.NewRow();
                        row[Localize(ExpenseKey)] = ProfitabilityConfigurationData_UserVersion.DataPoints.FirstOrDefault(x => x.ID.Equals(mapItem.DataPointID)).Name;
                        row[Localize(BucketsMappedKey)] = string.Join(", ", bucketViewNames);
                        summaryTable.Rows.Add(row);
                    }
                    summaryView = summaryTable.DefaultView;
                    summaryView.Sort = Localize(ExpenseKey);
                }

                customViewExpenseBucketMapping.ClearDataSource();
                customViewExpenseBucketMapping.DataSource = summaryView;
                customViewExpenseBucketMapping.DataKeyNames = new string[] { Localize(ExpenseKey) };
                customViewExpenseBucketMapping.DataBind();
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        private void RefreshCompletePage()
        {
            try
            {
                this.ShowHideErrorMessage(false);
                this.BindCurrency(BucketLookUps);
                this.ExpenseAndCurrencySpecificBucketViewList = this.GetEmptyMap();
                this.BindExistingConfiguration();
                this.BindBucketDropDown(this.ProfitabilityConfigurationData_UserVersion.DataPoints.Where(x => x.ProfitabilityType.Equals(EXPENSE_DATAPOINT_TYPE) && x.Active)?.Select(y => y.ID)?.ToList());
                this.ClearExistingInvalidMappings();
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        private bool ValidateProfitabilityConfiguration()
        {
            bool isError = true, show = true;
            try
            {
                string message = string.Empty;
                byte precision = 0;
                List<byte> includedExpenses = ProfitabilityConfigurationData_UserVersion.DataPoints.Where(x => x.ProfitabilityType.Equals(EXPENSE_DATAPOINT_TYPE) && x.Active).Select(y => y.ID).ToList<byte>();
                List<byte> offerExpenses = ProfitabilityConfigurationData_UserVersion.DataPoints.Where(x =>
                x.ProfitabilityType.Equals(EXPENSE_DATAPOINT_TYPE)
                && x.Active
                && x.Name.IsIn(GlobalConstants.KIOSK_OFFER_REDEEMED_EXPENSE,
                GlobalConstants.OFFER_REDEEMED_EXPENSE,
                GlobalConstants.TRANSPORT_MANAGEMENT_OFFERS_REDEEMED_EXPENSE)
                ).Select(y => y.ID).ToList<byte>();

                if (ProfitabilityConfigurationData_UserVersion.CurrencyId < 1)
                {
                    message = Localize(CurrencyRequiredKey);
                }
                else if (!includedExpenses.IsNullOrEmpty()
                    && !includedExpenses.Where(e => !offerExpenses.Contains(e)).All(x => ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.Any(y => y.DataPointID.Equals(x))))
                {
                    message = Localize(BucketsNotSelectedKey);
                }
                else if (!(byte.TryParse(txtEBucketPrecision.Text, out precision) && precision > 0 && precision < 6))
                {
                    message = Localize(IncorrectPrecisionKey);
                }
                else
                {
                    isError = false;
                    show = false;
                    ProfitabilityConfigurationData_UserVersion.Precision = precision;
                }

                if (!isError)
                {
                    bool dirtyMappingNotFound = (this.ViewState[IGNORE_DIRTY_MAPPING] != null
                           && bool.TryParse(this.ViewState[IGNORE_DIRTY_MAPPING].ToString(), out bool ignoreDirtyMapping)
                           && ignoreDirtyMapping)
                           || !this.HasExpenseBucketMappingGoneDirtyOnUI();

                    if (!dirtyMappingNotFound)
                    {
                        show = false;
                        isError = true;
                        this.ViewState[MESSAGE_BOX_ORIGINATOR] = nameof(this.HasExpenseBucketMappingGoneDirtyOnUI);
                        this.InvokeMessagePopup(ucMessage, true, true, Globalize(GlobalResourceKeys.CANCEL_KEY), Globalize(GlobalResourceKeys.IGNORE_AND_SAVE), Localize(DIRTY_MAPPING_ALERT_KEY), Localize(CONFIGURE_PROFITABILITY), Enums.ModalType.Warning, isOnMasterPage: false);
                    }
                    else if (ProfitabilityConfigurationData_DatabaseVersion.Equals(ProfitabilityConfigurationData_UserVersion))
                    {
                        this.RefreshCompletePage();
                        isError = false;
                        show = true;
                        message = Localize(SUCCESSFULLY_SAVED_MESSAGE_KEY);
                    }
                }

                this.ShowHideErrorMessage(show, message, isError);
            }
            catch (Exception ex)
            {
                isError = true;
                this.LogErrorAndReportIssueOnUI(ex);
            }

            return !isError && !show; // When we don't have any error and we don't like to show any message (error or info), then go for DB call.
        }

        private void PrepareDataForUpdate()
        {
            try
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                if (long.TryParse(querystringMenuId, out var menuIdValue))
                {
                    ProfitabilityConfigurationData_UserVersion.MenuId = menuIdValue;
                }

                if (int.TryParse(Session["LoginUserId"]?.ToString(), out var userId))
                {
                    ProfitabilityConfigurationData_UserVersion.UserId = userId;
                }

                foreach (var db in ProfitabilityConfigurationData_DatabaseVersion.DataPointBucketViewMapping)
                {
                    var mapItem = ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.FirstOrDefault(uc => uc.DataPointID.Equals(db.DataPointID));
                    if (mapItem == null)
                    {
                        mapItem = db;
                        ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.Add(mapItem);
                    }
                    else
                    {
                        var deletedBucketViewIds = db.BucketViewIDCollection.Where(x => !mapItem.BucketViewIDCollection.Contains(x)).ToList();
                        mapItem.BucketViewIDCollection.RemoveAll(uc => db.BucketViewIDCollection.Contains(uc));
                        mapItem.BucketViewIDCollection.AddRange(deletedBucketViewIds);
                    }
                }

                ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.RemoveAll(x => x.BucketViewIDCollection.IsNullOrEmpty());
                ProfitabilityConfigurationData_UserVersion.DataPoints.RemoveAll(u => ProfitabilityConfigurationData_DatabaseVersion.DataPoints.Any(db => db.ID.Equals(u.ID) && db.Active.Equals(u.Active)));
                if (ProfitabilityConfigurationData_DatabaseVersion.CurrencyId.Equals(ProfitabilityConfigurationData_UserVersion.CurrencyId))
                {
                    ProfitabilityConfigurationData_UserVersion.CurrencyId = 0;
                }

                if (ProfitabilityConfigurationData_DatabaseVersion.Precision.Equals(ProfitabilityConfigurationData_UserVersion.Precision))
                {
                    ProfitabilityConfigurationData_UserVersion.Precision = 0;
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }
        private List<byte> GetIncludedExpensesOnUI()
        {
            List<byte> selectedDataPointIds = new List<byte>();
            try
            {
                int[] selectedExpenseIndexes = lstIncludedExpense.GetSelectedIndices();
                for (int i = 0; i < selectedExpenseIndexes.Length; i++)
                {
                    if (byte.TryParse(lstIncludedExpense.Items[selectedExpenseIndexes[i]].Value, out byte dataPointId))
                    {
                        selectedDataPointIds.Add(dataPointId);
                    }
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }

            return selectedDataPointIds;
        }

        private void UpdateBucketSelectionAndState(ListBox lstBox)
        {
            try
            {
                if (lstBox != null && lstBox.ID.Equals(lstIncludedExpense.ID))
                {
                    byte numberOfSelection = 0;
                    string currentlySelectedExpenseId = string.Empty;
                    foreach (ListItem includedExpenseItem in lstIncludedExpense.Items)
                    {
                        if (includedExpenseItem.Selected)
                        {
                            ++numberOfSelection;
                            currentlySelectedExpenseId = includedExpenseItem.Value;
                        }

                        if (numberOfSelection > 1)
                        {
                            break;
                        }
                    }

                    if (numberOfSelection == 1 && byte.TryParse(currentlySelectedExpenseId, out byte dataPointId))
                    {
                        this.BindBucketDropDown(new List<byte>() { dataPointId });
                        ProfitabilityDataPointBucketViewMap selectedDataPointBucketViewMap = ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping?.FirstOrDefault(x => dataPointId.Equals(x.DataPointID));
                        foreach (ListItem bucketViewItem in ddlBucketType.Items)
                        {
                            bucketViewItem.Selected = selectedDataPointBucketViewMap != null && short.TryParse(bucketViewItem.Value, out short bucketViewId)
                                && selectedDataPointBucketViewMap.BucketViewIDCollection.Any(x => x.Equals(bucketViewId));
                        }
                    }

                    if (numberOfSelection != 1)
                    {
                        ddlBucketType.ClearSelection();
                    }

                    ddlBucketType.Enabled = btnAddUpdate.Enabled = numberOfSelection.Equals(1);
                }
                else
                {
                    ddlBucketType.Enabled = btnAddUpdate.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

        private void ShowHideErrorMessage(bool show, string message = null, bool isError = true)
        {
            lblEBMessage.Visible = show;
            if (show)
            {
                lblEBMessage.Text = message;
                lblEBMessage.ForeColor = isError ? Color.Red : Color.Green;
            }
            else
            {
                lblEBMessage.Text = string.Empty;
            }
        }

        private void LogErrorAndReportIssueOnUI(Exception ex, [CallerMemberName] string memberName = "", bool reportOnUI = true)
        {
            ErrorLoggerDAL.ErrorLog(memberName, this.GetType().Name, ex.ToString());
            this.ShowHideErrorMessage(reportOnUI, Globalize(GlobalResourceKeys.CONTACT_ADMIN_ON_ERROR_KEY));
        }

        private void ClearExistingInvalidMappings()
        {
            try
            {
                foreach (var includedExpense in ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping)
                {
                    string expenseName = this.ProfitabilityConfigurationData_UserVersion.DataPoints.FirstOrDefault(d => d.ID.Equals(includedExpense.DataPointID)).Name;
                    includedExpense.BucketViewIDCollection.RemoveAll(y => !this.ExpenseAndCurrencySpecificBucketViewList[expenseName].Any(z => z.Id.Equals(y)));
                }

                ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping.RemoveAll(x => x.BucketViewIDCollection.IsNullOrEmpty());
                if (!ProfitabilityConfigurationData_DatabaseVersion.Equals(ProfitabilityConfigurationData_UserVersion))
                {
                    this.ShowHideErrorMessage(true, Localize(INVALID_MAPPING_ALERT));
                }
            }
            catch (Exception ex)
            {
                this.LogErrorAndReportIssueOnUI(ex);
            }
        }

		#endregion
		protected void customViewExpenseBucketMapping_PageIndexChanged(object sender, EventArgs e)
		{
            this.BindExpenseBucketConfigurationSummary(ProfitabilityConfigurationData_UserVersion.DataPointBucketViewMapping);
        }

		protected void customViewExpenseBucketMapping_PageIndexChanging(object sender, GridViewPageEventArgs e)
		{
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;
                
                gridView.HeaderRow.Cells[(int)RowIndex.ExpenseName].Text = Localize("Expense"); 
                gridView.HeaderRow.Cells[(int)RowIndex.BucketsIncluded].Text = Localize("BucketsMapped");

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
	}
}
