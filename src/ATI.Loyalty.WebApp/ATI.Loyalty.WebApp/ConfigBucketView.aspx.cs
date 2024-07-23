using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Manager;
using BUSINESS.Utility;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using EBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using Label = System.Web.UI.WebControls.Label;
using TextBox = System.Web.UI.WebControls.TextBox;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigBucketView : BasePage
    {
        #region " Variable ,Properties and View State"

        private const string ExtLBL_TIERID = "lblExtTierID";
        private const string ExtLBL_TIERName = "lblExtTierName";
        private const string ExtTXT_BASIS = "txtExtBasis";
        private const string ExtTXT_MINREDEMPRIONTRANSVALUE = "txtExtMinRedemptionTransValue";
        private const string ExtTXT_MAXREDEMPTIONTRANSVALUE = "txtExtMaxRedemptionTransValue";
        private const string ExtTXT_MAXDAILYREDEMPTIONVALUE = "txtExtMaxDailyRedemptionValue";
        private const string NEG_ONE = "-1";
        private SessionInfo objSessionInfo;
        private GroupPermissionInfo objGroupPermission;
        private TierConfigManager tierMgr = new TierConfigManager();
        private DataSet dsTier = null;
        private const string EXTENDEDBUCKETVIEW = "EXTENDEDBUCKETVIEW";
        private const string ACTIVE = "Active";
        private const string INACTIVE = "InActive";
        private const string CREATE_EB = "Create_ExtendedBucketView";
        private const string UPDATE_EB = "Create_ExtendedBucketView";
        private const string Id = "Id";
        private const string Name = "Name";
        private const string DisplayName = "DisplayName";
        private const string XmlName = "XmlName";
        private const string Downloadable = "Downloadable";
        private const string Cashable = "Cashable";
        private const string CompOnOasis = "CompOnOasis";

        private EBucketViewInfo _eBucketViewInfo
        {
            get => (EBucketViewInfo)ViewState["BucketViewInfo"];
            set => ViewState["BucketViewInfo"] = value;
        }

        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        private List<EBucketViewInfo> BucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();

        #endregion " Variable ,Properties and View State"

        #region " Set BucketView Permissions "

        private void SetEBPermissions()
        {
            try
            {
                if (!objGroupPermission.ADDEDITBUCKETVIEW)
                {
                    pnlExtBucketViewDetail.Enabled = false;
                    pnlExtTier.Enabled = false;
                    btnAddBucketView.Visible = false;
                    btnExtCancel.Visible = false;

                    btnExtUp.AddCssClass("disabled");
                    btnExtDown.AddCssClass("disabled");
                    btExtRght.AddCssClass("disabled btn h-auto w-auto");
                    btnExtLeft.AddCssClass("disabled btn h-auto w-auto");

                    btnExtSave.Visible = false;
                    btnExtDeleteBucketView.Visible = false;
                    if (_eBucketViewInfo == null)
                    {
                        btnExtNxtBck.Visible = false;
                    }
                }
                else if (objGroupPermission.ADDEDITBUCKETVIEW)
                {
                    btnAddBucketView.Visible = true;

                    // For edit active bucket view
                    if (_eBucketViewInfo != null && _eBucketViewInfo.IsActive && pnlExtTier.Visible)
                    {
                        pnlExtBucketView.Enabled = true;
                        pnlExtBucketViewDetail.Enabled = true;
                        btnAddBucketView.Visible = true;
                        pnlExtTier.Enabled = true;
                        btnExtSave.Visible = true;
                        btnExtCancel.Visible = true;
                        btnExtDeleteBucketView.Visible = !_eBucketViewInfo.IsDefaultBucketView;
                    }
                    else if (_eBucketViewInfo != null && !_eBucketViewInfo.IsActive)
                    {
                        pnlExtBucketViewDetail.Enabled = false;
                        pnlExtTier.Enabled = false;
                        btnExtSave.Visible = false;
                        btnExtCancel.Visible = false;
                        btnExtDeleteBucketView.Visible = false;
                    }

                    // for new bucket view
                    if (_eBucketViewInfo == null)
                    {
                        pnlExtBucketView.Enabled = true;
                        pnlExtBucketViewDetail.Enabled = true;
                        btnAddBucketView.Visible = true;
                        btnExtDeleteBucketView.Visible = false;
                        pnlExtTier.Enabled = true;
                        btnExtCancel.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion " Set BucketView Permissions "

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("VIEWBUCKETVIEW", "Configure Bucket View", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {

                    btnExtSave.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnExtSave, null) + ";");

                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        ddlExtStatus.SelectedValue = ACTIVE;
                        SearchBucketView(ACTIVE, true);
                        AddExtendedBucketsListBox();
                        ResetExtendedBucketViewTier();
                        EnableDisableSettings();

                        if (Request["bid"] != null && int.TryParse(Request["bid"].ToString(), out int bucketViewId))
                        {
                            if (bucketViewId > 0)
                            {
                                DisplayExtendedBucketView(bucketViewId);
                                lstBucketView.SelectedValue = bucketViewId.ToString();
                            }
                        }
                        HideAndDisplayBucketPanel(EXTENDEDBUCKETVIEW);
                        Session["isNextTraversed"] = null;
                    }
                    SetEBPermissions();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void btnAddBucketView_Click(object sender, EventArgs e)
        {
            ResetBucketView();
        }

        private void ResetBucketView()
        {
            try
            {
                //View state make null
                if (_eBucketViewInfo != null || BucketViewCollection != null)
                {
                    _eBucketViewInfo = null;
                }

                ResetExtendedBucketView();
                HideAndDisplayBucketPanel(EXTENDEDBUCKETVIEW);
                ddlExtStatus.SelectedValue = ACTIVE;
                SearchBucketView();
                AddExtendedBucketsListBox();
                ResetExtendedBucketViewTier();
                EnableDisableForSeedeBucketView(true, false);
                EnableDisableSettings();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void lstBucketView_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (btnExtNxtBck.Text == "Back" || (lstExtScndBuckt.Items.Count >= 1 && _eBucketViewInfo == null))
                {
                    if (_eBucketViewInfo != null && !_eBucketViewInfo.Id.Equals(0) && !_eBucketViewInfo.IsActive)
                    {
                        wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    }
                    else
                    {
                        if (pnlExtTier.Enabled || pnlExtBucketViewDetail.Enabled)
                        {
                            if (Session["isNextTraversed"] != null)
                            {
                                if (isChangedOnNext.Value != null && isChangedOnNext.Value.ToString() == "changed")
                                {
                                    wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                                    return;
                                }
                                else
                                {
                                    wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                                }
                            }
                            else
                            {
                                wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                                return;
                            }
                        }
                    }
                }
                int bucketViewId;
                var selectedID = lstBucketView.SelectedValue;
                int.TryParse(selectedID, out bucketViewId);
                DisplayExtendedBucketView(bucketViewId);
                HideAndDisplayBucketPanel(EXTENDEDBUCKETVIEW);
                SetEBPermissions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected string EvalTierName(string TierID)
        {
            if (dsTier == null) dsTier = tierMgr.GetTierConfigSliceDetals();
            return dsTier.Tables[0].Select("TierID=" + TierID).Count() > 0 ? dsTier.Tables[0].Select("TierID=" + TierID)[0]["TierName"].ToString() : string.Empty;
        }


        private void SearchBucketView(string status = ACTIVE, bool forceReload = false, string filterType = "")
        {
            List<BucketViewData> displayList = new List<BucketViewData>();

            List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews(forceReload);
            int.TryParse(Convert.ToString(extendedBucketViewList?.FirstOrDefault()?.Id), out int bucketViewId);
            BucketApiHandler.ApiAccess.GetBucketViewById(bucketViewId, forceReload);

            if (status.Equals(ACTIVE, StringComparison.InvariantCultureIgnoreCase))
            {
                extendedBucketViewList = extendedBucketViewList.FindAll(x => x.IsActive);
            }
            else if (status.Equals(INACTIVE, StringComparison.InvariantCultureIgnoreCase))
            {
                extendedBucketViewList = extendedBucketViewList.FindAll(x => !x.IsActive);
            }

            if (filterType.IsIn(Name))
            {
                lstBucketView.DataSource = extendedBucketViewList.OrderBy(x => x.Name);
                lstBucketView.DataTextField = Name;
            }
            else if (filterType.IsIn(DisplayName))
            {
                lstBucketView.DataSource = extendedBucketViewList.OrderBy(x => x.DisplayName);
                lstBucketView.DataTextField = DisplayName;
            }
            else if (filterType.IsIn(XmlName))
            {
                lstBucketView.DataSource = extendedBucketViewList.OrderBy(x => x.XmlName);
                lstBucketView.DataTextField = XmlName;
            }
            else if (filterType.IsIn(Downloadable))
            {
                lstBucketView.DataSource = extendedBucketViewList.Where(x => x.IsDownloadable).OrderBy(x => x.IsDownloadable);
                lstBucketView.DataTextField = Name;
            }
            else if (filterType.IsIn(Cashable))
            {
                lstBucketView.DataSource = extendedBucketViewList.Where(x => x.IsCashable).OrderBy(x => x.Name);
                lstBucketView.DataTextField = Name;
            }
            else if (filterType.IsIn(CompOnOasis))
            {
                lstBucketView.DataSource = extendedBucketViewList.Where(x => x.IsComp).OrderBy(x => x.Name);
                lstBucketView.DataTextField = Name;
            }
            else
            {
                lstBucketView.DataSource = extendedBucketViewList.OrderBy(x => x.Name);
                lstBucketView.DataTextField = Name;
            }

            lstBucketView.DataValueField = Id;
            lstBucketView.DataBind();

            //Tooltip for all items of listbox
            foreach (ListItem lst in lstBucketView.Items)
            {
                lst.Attributes.Add("title", lst.Text);
            }
        }

        #endregion "Page Events"

        #region " Button Left Right Up and Down Events"

        protected void btnExtUp_Click(object sender, EventArgs e)
        {
            try
            {
                MoveUp();
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = Localize("MSG_ERROR"); ;
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveUp()
        {
            if (lstExtScndBuckt.Items.Count == 1)
            {
                return;
            }

            if (lstExtScndBuckt.SelectedIndex != -1)
            {
                lblExtMessage.Text = string.Empty;
                int selectedItemIndex = lstExtScndBuckt.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;

                foreach (ListItem item in lstExtScndBuckt.Items)
                {
                    if (item.Selected)
                    {
                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex - 1;
                foreach (ListItem item in selectedItems)
                {
                    lstExtScndBuckt.Items.Remove(item);
                    if (selectedItemIndex != 0)
                        lstExtScndBuckt.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }

                if (selectedItemIndex == 0)
                {
                    repositionIndex = lstExtScndBuckt.Items.Count;
                    foreach (ListItem item in selectedItems)
                    {
                        lstExtScndBuckt.Items.Insert(repositionIndex, item);
                        repositionIndex++;
                    }
                }
            }
        }

        protected void btnExtDown_Click(object sender, EventArgs e)
        {
            try
            {
                MoveDown();
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = Localize("MSG_ERROR");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveDown()
        {
            if (lstExtScndBuckt.Items.Count == 1)
            {
                return;
            }

            if (lstExtScndBuckt.SelectedIndex != -1)
            {
                lblExtMessage.Text = string.Empty;
                int selectedItemIndex = lstExtScndBuckt.SelectedIndex;
                List<ListItem> selectedItems = new List<ListItem>();
                int repositionIndex = 0;
                bool isContainLastElement = false;
                foreach (ListItem item in lstExtScndBuckt.Items)
                {
                    if (item.Selected)
                    {
                        if (lstExtScndBuckt.Items.IndexOf(item) == lstExtScndBuckt.Items.Count - 1)
                        {
                            isContainLastElement = true;
                        }

                        selectedItems.Add(item);
                    }
                }

                repositionIndex = selectedItemIndex + 1;
                foreach (ListItem item in selectedItems)
                {
                    lstExtScndBuckt.Items.Remove(item);
                }

                repositionIndex = isContainLastElement ? 0 : repositionIndex;
                foreach (ListItem item in selectedItems)
                {
                    lstExtScndBuckt.Items.Insert(repositionIndex, item);
                    repositionIndex++;
                }
            }
        }

        protected void btnExtRght_Click(object sender, EventArgs e)
        {
            try
            {
                LeftToRight();
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = Localize("MSG_ERROR");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void LeftToRight()
        {
            if (lstExtFrstBuckt.SelectedIndex < 0)
            {
                return;
            }
            txtFilter.Text = string.Empty;

            if (!chkExtCmbndBcktVw.Checked && lstExtScndBuckt.Items.Count == 1)
            {
                lblExtMessage.Text = Localize("MSG_SEL_COMBINED_BUCKET");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (lstExtScndBuckt.Items.Count > 1)
            {
                btnExtUp.RemoveCssClass("disabled");
                btnExtDown.RemoveCssClass("disabled");
            }

            //transfer the Items to Destination ListBox.
            ListItem slctdItem = lstExtFrstBuckt.SelectedItem;

            //Add item to selected list box
            slctdItem.Selected = false;

            //Remove Validation css and error message
            lstExtScndBuckt.RemoveCssClass("highlight");
            lblExtMessage.Text = string.Empty;

            //Update bucket with rules
            if (chkExtCmbndBcktVw.Checked)
            {
                BucketViewConfigurationRules(slctdItem, true, false);
            }
            else
            {
                lstExtScndBuckt.Items.Add(slctdItem);
                lstExtFrstBuckt.Items.Remove(slctdItem);
                slctdItem.Attributes.Add("title", slctdItem.Text);
            }
            //Add Items to primary dropdown list
            ddlExtBucketType.Items.Add(new ListItem(slctdItem.Text, slctdItem.Value));
            ddlExtBucketType.DataBind();

            if (chkExtCmbndBcktVw.Checked && lstExtScndBuckt.Items.Count >= 3 && _eBucketViewInfo != null && !_eBucketViewInfo.IsTransactionExists)
            {
                btnExtLeft.Enabled = true;
                btnExtLeft.RemoveCssClass("disabled");
            }
            SetToolTipToListItems();
            EnableDisableSettings(0, Convert.ToInt32(slctdItem.Value), true);
        }



        private void EnableDisableSettings(int bucketViewId = 0, int bucketId = 0, bool isLeftToRight = true)
        {
            // Get All bucket views
            List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews(true);
            bool isDownloadable = extendedBucketViewList.Any(x => x.IsActive && x.IsDownloadable);
            bool isCashable = extendedBucketViewList.Any(x => x.IsActive && x.IsCashable);
            bool isCompOnOasis = extendedBucketViewList.Any(x => x.IsActive && x.IsComp);

            bool isEGMRedeemableBucket = false;
            bool isCompAllow = false;
            if (bucketId == 0 && bucketViewId == 0)
            {
                // Insert                
                SetSettingVisiblity(!isDownloadable, !isCashable, !isCompOnOasis);
                return;
            }
            else if (bucketId != 0 && bucketViewId == 0)
            {
                // Insert 
                isEGMRedeemableBucket = CheckBucketIsEGMRedeemable(bucketId);
                isCompAllow = CheckIsCompBucket(bucketId);
                if (isLeftToRight)
                {
                    SetSettingVisiblity(!isDownloadable, !isCashable, !isCompOnOasis, isEGMRedeemableBucket, isCompAllow);
                }
                else
                {
                    SetSettingVisiblity(!isDownloadable, !isCashable, !isCompOnOasis, isEGMRedeemableBucket, isCompAllow);
                }
                return;
            }
            else if (bucketViewId != 0 && bucketId == 0)
            {
                isEGMRedeemableBucket = IsEGMRedeemableByBVId(bucketViewId);
                isCompAllow = IsCompAllowed(bucketViewId);

                if (isCompAllow)
                {
                    // If bucket is comp 
                    if (extendedBucketViewList.Any(x => x.IsActive && x.Id == bucketViewId && x.IsComp))
                    {
                        chkComps.Enabled = true;
                    }
                    else if (extendedBucketViewList.Any(x => x.IsActive && x.IsComp))
                    {
                        chkComps.Enabled = false;
                    }
                    chkCashable.Enabled = false;
                    chkDownloadable.Enabled = false;
                }
                else if (isEGMRedeemableBucket)
                {
                    chkComps.Enabled = false;
                    // if bucket is not comp
                    if (extendedBucketViewList.Any(x => x.IsActive && x.Id == bucketViewId && x.IsCashable))
                    {
                        chkCashable.Enabled = true;
                    }
                    else if (extendedBucketViewList.Any(x => x.IsActive && x.IsCashable))
                    {
                        chkCashable.Enabled = false;
                    }
                    else if (extendedBucketViewList.Any(x => x.IsActive && x.Id == bucketViewId && x.IsAllowGroupRewards))
                    {
                        chkCashable.Enabled = false;
                    }
                    else
                    {
                        chkCashable.Enabled = true;
                    }

                    if (extendedBucketViewList.Any(x => x.IsActive && x.Id == bucketViewId && x.IsDownloadable))
                    {
                        chkDownloadable.Enabled = true;
                    }
                    else if (extendedBucketViewList.Any(x => x.IsActive && x.IsDownloadable))
                    {
                        chkDownloadable.Enabled = false;
                    }
                    else if (extendedBucketViewList.Any(x => x.IsActive && x.Id == bucketViewId && x.IsAllowGroupRewards))
                    {

                        chkDownloadable.Enabled = false;
                    }
                    else
                    {
                        chkDownloadable.Enabled = true;
                    }
                }
                else
                {
                    SetSettingVisiblity(false, false, false);
                }
            }
        }

        private void SetSettingVisiblity(bool isDownloadable, bool isCashable, bool isCompOnOasis)
        {
            chkComps.Enabled = isCompOnOasis;
            chkDownloadable.Enabled = isDownloadable;
            chkCashable.Enabled = isCashable;
        }

        private void SetSettingVisiblity(bool isDownloadable, bool isCashable, bool isCompOnOasis, bool isRedeemable, bool isCompAllow)
        {
            chkComps.Enabled = isCompOnOasis && isCompAllow;
            chkDownloadable.Enabled = isRedeemable && isDownloadable;
            chkCashable.Enabled = isRedeemable && isCashable;
            if (!chkComps.Enabled)
            {
                chkComps.Checked = false;
            }

            if (!chkDownloadable.Enabled)
            {
                chkDownloadable.Checked = false;
            }
            if (!chkCashable.Enabled)
            {
                chkCashable.Checked = false;
            }
        }

        private bool CheckBucketIsEGMRedeemable(int bucketId)
        {
            var bucketViews = BucketApiHandler.ApiAccess.GetAllExtendedBuckets(true);
            return bucketViews.Any(x => x.ID == bucketId && x.IsRedeemableAtEGM);
        }

        /// <summary>
        ///  Check bucket is comp bucket or not
        /// </summary>
        /// <param name="bucketId"></param>
        /// <returns></returns>
        private bool CheckIsCompBucket(int bucketId)
        {
            return BucketInfoCollection.Any(x => x.ID == Convert.ToInt32(bucketId) && x.IsCompBucket);
        }

        protected void btnExtLeft_Click(object sender, EventArgs e)
        {
            try
            {
                RightToLeft();
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = Localize("MSG_ERROR");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void RightToLeft()
        {
            if (lstExtScndBuckt.Items.Count == 0)
            {
                return;
            }

            if (lstExtScndBuckt.SelectedIndex >= 0)
            {
                txtExtSlctdBcktFilter.Text = string.Empty;
                ListItem slctdItem = lstExtScndBuckt.SelectedItem;

                slctdItem.Selected = false;

                lblExtMessage.Text = string.Empty;
                BucketViewConfigurationRules(slctdItem, false, true);

                //remove Items from primary dropdown list
                ddlExtBucketType.Items.Remove(ddlExtBucketType.Items.FindByValue(slctdItem.Value));

                if (_eBucketViewInfo != null)
                {
                    if ((!_eBucketViewInfo.Id.Equals(0)
                        //&& lstExtScndBuckt.Items.Count <= 2
                        && _eBucketViewInfo.IsConsolidatedBucketView)
                        && _eBucketViewInfo.IsTransactionExists)
                    {
                        btnExtLeft.Enabled = false;
                        btnExtLeft.AddCssClass("disabled btn h-auto w-auto");
                    }
                }
                EnableDisableSettings(0, 0, false);
            }
            SetToolTipToListItems();
        }

        private void BucketViewConfigurationRules(ListItem selectedBucketItem, bool isLeftToRight = false,
            bool isRightToLeft = false)
        {
            if (isRightToLeft && lstExtScndBuckt.Items.Count == 1)
            {
                if (chkExtCmbndBcktVw.Checked)
                {
                    AddExtendedBucketsListBox();
                    lstExtScndBuckt.Items.Remove(selectedBucketItem);
                }
                else if (!chkExtCmbndBcktVw.Checked)
                {
                    lstExtFrstBuckt.Items.Add(selectedBucketItem);
                    lstExtScndBuckt.Items.Remove(selectedBucketItem);
                }
            }
            else
            {
                int.TryParse(selectedBucketItem.Value, out var bucketId);

                if (lstExtScndBuckt.Items.Count < 1)
                {
                    IEnumerable<BucketInfo> bucketInfo = ApplyBucketViewConfigurationRules(bucketId);
                    if (bucketInfo == null || !bucketInfo.Any())
                    {
                        lstExtFrstBuckt.Items.Clear();
                    }

                    //Remove selected list of item from lstBuckets
                    foreach (ListItem sItem in lstExtScndBuckt.Items)
                    {
                        int.TryParse(sItem.Value, out var sBucketId);
                        bucketInfo = bucketInfo.Where(sb => sb.ID != sBucketId).ToList();
                    }

                    if (BucketViewCollection != null && chkExtCmbndBcktVw.Checked)
                    {
                        // removing current selected bucketView
                        List<BucketViewInfo> existingBucketView = (_eBucketViewInfo != null && _eBucketViewInfo.Id > 0)
                            ? BucketViewCollection.Where(bv => bv.Id != _eBucketViewInfo.Id).ToList()
                            : BucketViewCollection;
                        //filter out all consolidated buckets from bucketview list
                        var exisistingBuckets = existingBucketView
                            .Where(ebv => ebv.IsConsolidatedBucketView && ebv.BucketInfo.Any())
                            .SelectMany(ebv => ebv.BucketInfo).ToList();

                        //Bind those buckets only which not belongs to consolidated bucketview
                        if (exisistingBuckets.Count > 0)
                        {
                            bucketInfo = bucketInfo.Where(bi => exisistingBuckets.All(b => b.Id != bi.ID));
                        }
                    }

                    //Clear old list data and update new Items according to bucket type

                    var listBuckets = bucketInfo
                        .Where(x => x.IsActive && (x.RedeemEndDateTime == null || x.RedeemEndDateTime >= DateTime.Now))
                        .OrderBy(b => b.Name).ToList();

                    lstExtFrstBuckt.Items.Clear();
                    lstExtFrstBuckt.DataSource = listBuckets;
                    lstExtFrstBuckt.DataTextField = "Name";
                    lstExtFrstBuckt.DataValueField = "ID";
                    lstExtFrstBuckt.DataBind();

                    if (isLeftToRight)
                    {
                        lstExtFrstBuckt.Items.Remove(selectedBucketItem);
                        lstExtScndBuckt.Items.Add(selectedBucketItem);
                    }
                    else if (isRightToLeft)
                    {
                        lstExtFrstBuckt.Items.Add(selectedBucketItem);
                        lstExtScndBuckt.Items.Remove(selectedBucketItem);
                    }
                }
                else if (lstExtScndBuckt.Items.Count >= 1)
                {
                    if (isLeftToRight)
                    {
                        lstExtFrstBuckt.Items.Remove(selectedBucketItem);
                        lstExtScndBuckt.Items.Add(selectedBucketItem);
                        return;
                    }

                    if (isRightToLeft)
                    {
                        lstExtFrstBuckt.Items.Add(selectedBucketItem);
                        lstExtScndBuckt.Items.Remove(selectedBucketItem);

                        System.Collections.SortedList sorted = new System.Collections.SortedList();

                        foreach (ListItem ll in lstExtFrstBuckt.Items)
                        {
                            sorted.Add(ll.Value, ll.Text);
                        }

                        lstExtFrstBuckt.Items.Clear();

                        foreach (string key in sorted.Keys)
                        {
                            lstExtFrstBuckt.Items.Add(new ListItem(sorted[key].ToString(), key));
                        }
                        return;
                    }
                }
            }
        }

        private void SetToolTipToListItems()
        {
            foreach (ListItem list in lstExtFrstBuckt.Items)
            {
                list.Attributes.Add("title", list.Text);
            }
            foreach (ListItem list in lstExtScndBuckt.Items)
            {
                list.Attributes.Add("title", list.Text);
            }
        }

        private IEnumerable<BucketInfo> ApplyBucketViewConfigurationRules(int bucketId)
        {
            var bucketInfoCollection = BucketInfoCollection;

            //Find selected list item value and text from bucket view
            var baseBucketInfo = bucketInfoCollection.Find(xc => xc.ID.Equals(bucketId));
            if (chkExtCmbndBcktVw.Checked)
            {
                bucketInfoCollection = bucketInfoCollection.Where(cb => cb.IsConsolidatedBucket).ToList();
            }

            var bucketInfos = bucketInfoCollection?.Where(x =>
                x.CurrencyID == baseBucketInfo.CurrencyID
                && x.TypeID == baseBucketInfo.TypeID
                && x.IsRedeemableAtEGM == baseBucketInfo.IsRedeemableAtEGM
                && x.IsCompBucket == baseBucketInfo.IsCompBucket
                && (string.Equals(x.BalanceUsage, baseBucketInfo.BalanceUsage, StringComparison.InvariantCultureIgnoreCase))
                && x.ConversionCurrencyId.Equals(baseBucketInfo.ConversionCurrencyId)
            );
            return bucketInfos;
        }

        #endregion " Button Left Right Up and Down Events"

        #region " Check Box Events"

        protected void chkExtAllowExceptionView_CheckedChanged(object sender, EventArgs e)
        {
            btnExtException.Visible = chkExtAllowExceptionView.Checked;
            if (chkExtAllowExceptionView.Checked)
            {
                if (_eBucketViewInfo != null && _eBucketViewInfo.IsAllowExceptionViews)
                {
                    btnExtException.Enabled = _eBucketViewInfo.IsAllowExceptionViews;
                    lblExtMessage.Text = string.Empty;
                }
                else
                {
                    lblExtMessage.Text = Localize("SAVE_CHANGES");
                    lblExtMessage.ForeColor = System.Drawing.Color.Red;
                    btnExtException.Enabled = false;
                }
            }
        }

        protected void chkExtCmbndBcktVw_CheckedChanged(object sender, EventArgs e)
        {
            lstExtScndBuckt.Items.Clear();
            ddlExtBucketType.Items.Clear();
            lblExtMessage.Text = "";
            AddExtendedBucketsListBox();
            if (!chkExtCmbndBcktVw.Checked)
            {
                ResetExtendedBucketViewTier();
            }
        }

        protected void chkDownloadable_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDownloadable.Checked && chkCashable.Checked)
            {
                chkCashable.Checked = false;
            }
            if (chkDownloadable.Checked && chkAllowGroupReward.Checked)
            {
                chkAllowGroupReward.Checked = false;
                chkAllowGroupReward.Enabled = false;
            }
            if (chkDownloadable.Checked)
            {
                chkAllowGroupReward.Enabled = false;
            }
            if (!chkDownloadable.Checked)
            {
                chkAllowGroupReward.Enabled = true;
            }

        }
        protected void chkAllowGroupRewards_CheckedChanged(object sender, EventArgs e)
        {
            int bucketViewId;
            var selectedID = lstBucketView.SelectedValue;
            int.TryParse(selectedID, out bucketViewId);

            if ((chkDownloadable.Checked || chkCashable.Checked) && chkAllowGroupReward.Checked)
            {
                if (chkDownloadable.Checked)
                {
                    chkDownloadable.Checked = false;
                    chkDownloadable.Enabled = false;
                }
                else
                {
                    chkCashable.Checked = false;
                    chkCashable.Enabled = false;
                }
            }
            if (!chkAllowGroupReward.Checked)
            {
                if (!BucketViewCollection.Any(x => x.IsActive && x.IsDownloadable))
                {
                    chkDownloadable.Enabled = true;
                }
                if (BucketViewCollection.Any(x => x.IsActive && x.Id == bucketViewId && x.IsDownloadable))
                {
                    chkDownloadable.Enabled = true;
                }
                if (!BucketViewCollection.Any(x => x.IsActive && x.IsCashable))
                {
                    chkCashable.Enabled = true;
                }
                if (BucketViewCollection.Any(x => x.IsActive && x.Id == bucketViewId && x.IsCashable))
                {
                    chkCashable.Enabled = true;
                }
            }
            if (bucketViewId > 0)
            {
                bool isCompAllow = IsCompAllowed(bucketViewId);

                if (isCompAllow)
                {
                    // If bucket is comp 
                    if (BucketViewCollection.Any(x => x.IsActive && x.Id == bucketViewId && x.IsComp))
                    {
                        chkComps.Enabled = true;
                    }
                    else if (BucketViewCollection.Any(x => x.IsActive && x.IsComp))
                    {
                        chkComps.Enabled = false;
                    }
                    chkCashable.Enabled = false;
                    chkDownloadable.Enabled = false;
                }
            }
            if (chkAllowGroupReward.Checked)
            {
                chkDownloadable.Enabled = false;
                chkCashable.Enabled = false;
            }

        }

        protected void chkCashable_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCashable.Checked && (chkDownloadable.Checked || chkAllowGroupReward.Checked))
            {
                if (chkDownloadable.Checked)
                {
                    chkDownloadable.Checked = false;
                    chkAllowGroupReward.Enabled = true;
                }
                else
                {
                    chkAllowGroupReward.Checked = false;
                    chkAllowGroupReward.Enabled = true;
                }
            }
            if (chkCashable.Checked)
            {
                chkAllowGroupReward.Enabled = false;
            }
            else
            {
                chkAllowGroupReward.Enabled = true;
            }
        }

        #endregion " Check Box Events"

        #region " Drop Down Event"

        protected void ddlExtStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lstBucketView.SelectedIndex = -1;
                txtFilter.Text = string.Empty;
                ResetExtendedBucketView();
                ResetExtendedBucketViewTier();
                HideAndDisplayBucketPanel("SAVE");
                SearchBucketView(ddlExtStatus.SelectedItem.Text, false, ddlFilterType.SelectedItem.Text);
                AddExtendedBucketsListBox();
                hidBucketViewID.Value = NEG_ONE;
                btnExtSave.Visible = false;
                pnlExtTier.Visible = false;
                pnlExtSelectBuckt.Visible = true;
                SetEBPermissions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion " Drop Down Event"

        #region " Button Copy, Next, Save and Cancel"

        protected void btnCopy_Click(object sender, EventArgs e)
        {
            if (_eBucketViewInfo != null && (!_eBucketViewInfo.PrimaryBucketViewId.HasValue || _eBucketViewInfo.PrimaryBucketViewId == 0))
            {
                BucketViewInfo bucketView = SetBucketViewModel();
                bucketView.PrimaryBucketViewId = bucketView.Id;
                bucketView.Id = -1;
                bucketView.Name += "_copy";
                bucketView.DisplayName += "_copy";
                bucketView.XmlName += "_copy";
                bucketView.IsDownloadable = false;
                bucketView.IsCashable = false;
                bucketView.IsComp = false;
                lstBucketView.ClearSelection();
                ResetExtendedBucketView();
                WhenItsCustomizedBucketView(bucketView);
                EnableDisableSecondaryBucketView(false);
                EnableDisableSettings();
                txtExtName.Enabled = true;
                txtExtName.RemoveCssClass("disabled");
                lnkBcktVw.Visible = false;
            }
        }

        private void EnableDisableSecondaryBucketView(bool isEnable)
        {
            txtExtName.Enabled = isEnable;
            btnCopy.Visible = isEnable;
            btExtRght.AddCssClass("disabled btn h-auto w-auto");
            btnExtLeft.AddCssClass("disabled btn h-auto w-auto");
            spnExtEBStatus.Visible = lblExtEBStatus.Visible = lblIsPrimary.Visible = isEnable;

            imgExtEBStatus.Visible = imgIsPrimary.Visible = isEnable;
            if (_eBucketViewInfo != null && (_eBucketViewInfo.PrimaryBucketViewId.HasValue || _eBucketViewInfo.PrimaryBucketViewId > 0))
            {
                lnkBcktVw.Visible = false;
                lnkScdryBcktVw.Visible = true;
            }
        }

        protected void btnExtNxtBck_Click(object sender, EventArgs e)
        {
            if (btnExtNxtBck.Text.ToUpper() == "NEXT")
            {
                Session["isNextTraversed"] = true;
                if (!ValidateBucketView(out string result))
                {
                    lblExtMessage.Text = result;
                    lblExtMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                //Primary Consolidated Bucket View will have the multiplier of 1 and not editable
                if ((chkExtCmbndBcktVw.Checked && _eBucketViewInfo == null)
                    || (_eBucketViewInfo != null && (_eBucketViewInfo.IsConsolidatedBucketView || !_eBucketViewInfo.IsDefaultBucketView) && !_eBucketViewInfo.PrimaryBucketViewId.HasValue && _eBucketViewInfo.PrimaryBucketViewId != 0))
                {
                    foreach (ListViewDataItem x in LVExtTier.Items)
                    {
                        ((Label)x.FindControl(ExtLBL_TIERName)).ToolTip = ((Label)x.FindControl(ExtLBL_TIERName)).ToolTip;
                        if (((Label)x.FindControl(ExtLBL_TIERName)).Text.Length >= 20)
                        {
                            ((Label)x.FindControl(ExtLBL_TIERName)).Text = ((Label)x.FindControl(ExtLBL_TIERName)).Text.Substring(0, 20) + "...";
                        }
                        //Multiplier making disabled on default case;

                        ((TextBox)x.FindControl(ExtTXT_BASIS)).Enabled = false;
                        ((TextBox)x.FindControl(ExtTXT_BASIS)).AddCssClass("disabled");
                        ((TextBox)x.FindControl(ExtTXT_BASIS)).Style["text-align"] = "center";
                        ((TextBox)x.FindControl(ExtTXT_BASIS)).ToolTip = Localize("CAN_NOT_UPDATE_BUCKETVIEW");
                    }
                }

                lstExtScndBuckt.RemoveCssClass("highlight");
                txtExtName.RemoveCssClass("highlight");
                txtExtDisplayViewName.RemoveCssClass("highlight");
                txtExtXmlRtrnName.RemoveCssClass("highlight");
                pnlExtInnerBucketView.Visible = false;
                pnlExtTier.Visible = true;
                btnExtSave.Visible = true;
                btnCopy.Visible = false;
                btnExtNxtBck.Text = "Back";
                pnlExtTier.Visible = true;
                txtFilter.Text = string.Empty;
                if (_eBucketViewInfo != null && !_eBucketViewInfo.IsActive)
                {
                    btnExtSave.Visible = false;
                }
            }
            else
            {
                Session["isNextTraversed"] = null;
                btnExtNxtBck.Text = "Next";
                txtFilter.Text = string.Empty;
                lblExtMessage.Text = string.Empty;
                pnlExtTier.Visible = false;
                pnlExtInnerBucketView.Visible = true;
                pnlExtTier.Visible = false;
                btnExtSave.Visible = false;
                if ((_eBucketViewInfo != null && !_eBucketViewInfo.PrimaryBucketViewId.HasValue && !_eBucketViewInfo.PrimaryBucketViewId.Equals(0) && _eBucketViewInfo.IsConsolidatedBucketView))
                {
                    btnCopy.Visible = true;
                }
            }
            SetEBPermissions();
        }

        private bool ValidateBucketView(out string validateMsg)
        {
            bool isValidated = true;
            validateMsg = string.Empty;
            if (string.IsNullOrEmpty(txtExtName.Text.Trim()))
            {
                validateMsg = Localize("MSG_NAME_REQUIRED");
                lstExtScndBuckt.RemoveCssClass("highlight");
                txtExtDisplayViewName.RemoveCssClass("highlight");
                txtExtXmlRtrnName.RemoveCssClass("highlight");
                txtExtName.AddCssClass("highlight");
                return isValidated = false;
            }
            if (BucketViewCollection != null && BucketViewCollection.Any(x => x.Name.ToUpper().Equals(txtExtName.Text.Trim().ToUpper())) &&
                !string.IsNullOrEmpty(txtExtName.Text.Trim()))
            {
                if (_eBucketViewInfo == null)
                {
                    validateMsg = Localize("BV_EXISTS");
                    lstExtScndBuckt.RemoveCssClass("highlight");
                    txtExtDisplayViewName.RemoveCssClass("highlight");
                    txtExtXmlRtrnName.RemoveCssClass("highlight");
                    txtExtName.AddCssClass("highlight");
                    return isValidated = false;
                }
                else //When Bucket View in Edit case validate that time
                {
                    if ((_eBucketViewInfo.Name.Equals(txtExtName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase) && _eBucketViewInfo.Id > 0) ||
                        (_eBucketViewInfo.Id > 0 && !_eBucketViewInfo.IsActive))
                    {

                        isValidated = true;
                    }
                    else
                    {
                        validateMsg = Localize("BV_EXISTS");
                        lstExtScndBuckt.RemoveCssClass("highlight");
                        txtExtDisplayViewName.RemoveCssClass("highlight");
                        txtExtXmlRtrnName.RemoveCssClass("highlight");
                        txtExtName.AddCssClass("highlight");
                        return isValidated = false;
                    }
                }
            }
            if (string.IsNullOrEmpty(txtExtDisplayViewName.Text.Trim()))
            {
                validateMsg = Localize("DISPLAY_NAME_REQUIRED");
                txtExtName.RemoveCssClass("highlight");
                txtExtDisplayViewName.AddCssClass("highlight");
                return isValidated = false;
            }
            if (BucketViewCollection != null && BucketViewCollection.Any(x => x.DisplayName.ToUpper().Equals(txtExtDisplayViewName.Text.Trim().ToUpper())) &&
                !string.IsNullOrEmpty(txtExtDisplayViewName.Text.Trim()))
            {
                if (_eBucketViewInfo == null)
                {
                    validateMsg = Localize("DISPLAY_NAME_EXISTS");
                    txtExtName.RemoveCssClass("highlight");
                    txtExtDisplayViewName.AddCssClass("highlight");
                    return isValidated = false;
                }
                else //When Bucket View in Edit case validate that time
                {
                    if ((_eBucketViewInfo.DisplayName.Equals(txtExtDisplayViewName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase) && _eBucketViewInfo.Id > 0) ||
                    (_eBucketViewInfo.Id > 0 && !_eBucketViewInfo.IsActive))
                    {
                        isValidated = true;
                    }
                    else
                    {
                        validateMsg = Localize("DISPLAY_NAME_EXISTS");
                        txtExtName.RemoveCssClass("highlight");
                        txtExtDisplayViewName.AddCssClass("highlight");
                        return isValidated = false;
                    }
                }
            }
            if (string.IsNullOrEmpty(txtExtXmlRtrnName.Text.Trim()) || string.IsNullOrWhiteSpace(txtExtXmlRtrnName.Text.Trim()))
            {
                validateMsg = Localize("XML_NAME_REQUIRED");
                txtExtName.RemoveCssClass("highlight");
                txtExtDisplayViewName.RemoveCssClass("highlight");
                txtExtXmlRtrnName.AddCssClass("highlight");
                return isValidated = false;
            }
            if (BucketViewCollection != null && BucketViewCollection.Any(x => x.XmlName.ToUpper().Equals(txtExtXmlRtrnName.Text.Trim().ToUpper())) &&
               !string.IsNullOrEmpty(txtExtXmlRtrnName.Text.Trim()))
            {
                if (_eBucketViewInfo == null)
                {
                    validateMsg = Localize("XML_NAME_EXISTS");
                    txtExtName.RemoveCssClass("highlight");
                    txtExtDisplayViewName.RemoveCssClass("highlight");
                    txtExtXmlRtrnName.AddCssClass("highlight");
                    return isValidated = false;
                }
                else //When Bucket View in Edit case validate that time
                {
                    if ((_eBucketViewInfo.XmlName.Equals(txtExtXmlRtrnName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase) && _eBucketViewInfo.Id > 0) ||
                    (_eBucketViewInfo.Id > 0 && !_eBucketViewInfo.IsActive))
                    {
                        isValidated = true;
                    }
                    else
                    {
                        validateMsg = Localize("XML_NAME_EXISTS");
                        txtExtName.RemoveCssClass("highlight");
                        txtExtDisplayViewName.RemoveCssClass("highlight");
                        txtExtXmlRtrnName.AddCssClass("highlight");
                        return isValidated = false;
                    }
                }
            }
            if (lstExtScndBuckt.Items.Count <= 0)
            {
                validateMsg = Localize("SELECT_BUCKET");
                txtExtName.RemoveCssClass("highlight");
                txtExtDisplayViewName.RemoveCssClass("highlight");
                txtExtXmlRtrnName.RemoveCssClass("highlight");
                lstExtScndBuckt.AddCssClass("highlight");
                return isValidated = false;
            }

            return isValidated;
        }

        protected void btnExtSave_Click(object sender, EventArgs e)
        {
            string result = string.Empty;
            foreach (ListViewDataItem x in LVExtTier.Items)
            {
                ((TextBox)x.FindControl(ExtTXT_MINREDEMPRIONTRANSVALUE)).RemoveCssClass("highlight");
                ((TextBox)x.FindControl(ExtTXT_MAXREDEMPTIONTRANSVALUE)).RemoveCssClass("highlight");
                ((TextBox)x.FindControl(ExtTXT_MAXDAILYREDEMPTIONVALUE)).RemoveCssClass("highlight");
                if (Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MINREDEMPRIONTRANSVALUE)).Text) == 0)
                {
                    ((TextBox)x.FindControl(ExtTXT_MINREDEMPRIONTRANSVALUE)).AddCssClass("highlight");
                    lblExtMessage2.Text = Localize("VALUENOTZERO");
                    lblExtMessage2.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else if (Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MAXREDEMPTIONTRANSVALUE)).Text) == 0)
                {
                    ((TextBox)x.FindControl(ExtTXT_MAXREDEMPTIONTRANSVALUE)).AddCssClass("highlight");
                    lblExtMessage2.Text = Localize("VALUENOTZERO");
                    lblExtMessage2.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else if (Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MAXDAILYREDEMPTIONVALUE)).Text) == 0)
                {
                    ((TextBox)x.FindControl(ExtTXT_MAXDAILYREDEMPTIONVALUE)).AddCssClass("highlight");
                    lblExtMessage2.Text = Localize("VALUENOTZERO");
                    lblExtMessage2.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else if (Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MINREDEMPRIONTRANSVALUE)).Text) > Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MAXREDEMPTIONTRANSVALUE)).Text))
                {
                    ((TextBox)x.FindControl(ExtTXT_MINREDEMPRIONTRANSVALUE)).AddCssClass("highlight");
                    lblExtMessage2.Text = Localize("INCORRECTTRANSACTIONVALUE");
                    lblExtMessage2.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                else if (Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MAXREDEMPTIONTRANSVALUE)).Text) > Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MAXDAILYREDEMPTIONVALUE)).Text))
                {
                    ((TextBox)x.FindControl(ExtTXT_MAXREDEMPTIONTRANSVALUE)).AddCssClass("highlight");
                    lblExtMessage2.Text = Localize("INCORRECTMAXTRANSACTIONVALUE");
                    lblExtMessage2.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }
            if (!ValidateBucketView(out result))
            {
                lblExtMessage.Text = result;
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                HideAndDisplayBucketPanel(EXTENDEDBUCKETVIEW);
                return;
            }

            if (_eBucketViewInfo == null || _eBucketViewInfo.BucketInfo == null)
            {
                _eBucketViewInfo = new EBucketViewInfo();
            }

            if (_eBucketViewInfo.BucketInfo == null)
            {
                _eBucketViewInfo.BucketInfo = new List<BucketViewBucketInfo>();
            }

            if (_eBucketViewInfo.TierInfo == null)
            {
                _eBucketViewInfo.TierInfo = new List<BucketViewTierInfo>();
            }

            var ebucketView = SetBucketViewModel();
            AddOrUpdateExtendedBucketView(ebucketView);
        }

        protected void btnExtCancel_Click(object sender, EventArgs e)
        {
            if (_eBucketViewInfo != null)
                ResetBucketView();
        }

        protected void lnkBcktVw_Click(object sender, EventArgs e)
        {
            if (_eBucketViewInfo != null)
            {
                var listOfSecondaryBucketView = BucketViewCollection.Where(sc => sc.PrimaryBucketViewId.Equals(_eBucketViewInfo.Id)).ToList();

                List<SecondaryBucketView> lstscndryBucketView = (from item in listOfSecondaryBucketView
                                                                 let secondaryBucket = new SecondaryBucketView() { BucketViewId = item.Id, BucketViewName = item.DisplayName }
                                                                 select secondaryBucket).ToList();
                grdSecondry.DataSource = lstscndryBucketView;
                grdSecondry.DataBind();

                btnOk.Enabled = !lstscndryBucketView.Count.Equals(0);

                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup();", true);
                pnlmanageSecondaryModalPopup.Update();
            }
        }

        protected void lnkScdryBcktVw_Click(object sender, EventArgs e)
        {
            if (_eBucketViewInfo != null && (_eBucketViewInfo.PrimaryBucketViewId.HasValue || _eBucketViewInfo.PrimaryBucketViewId > 0))
            {
                ResetExtendedBucketView();
                lstBucketView.ClearSelection();
                ddlExtStatus.SelectedValue = "All";
                lstBucketView.SelectedValue = Convert.ToString(_eBucketViewInfo.PrimaryBucketViewId);
                lstBucketView_SelectedIndexChanged(null, null);
            }
        }

        protected void btnExtDeleteBucketView_Click(object sender, EventArgs e)
        {
            lblEBDeleteMessage.Text = Localize("MSG_DEL_BUCKETVIEW");
            wdgConfirmDelete.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        private void DeleteBucketView()
        {
            try
            {
                string ActiveBucketName = string.Empty;
                if (_eBucketViewInfo != null && !_eBucketViewInfo.Id.Equals(0) && _eBucketViewInfo.IsTransactionExists)
                {
                    lblExtMessage.Text = Localize("MSG_BV_CANT_DEL");
                    lblExtMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                bool IsDeletable = ValidateBucketsBeforeDeleting(out ActiveBucketName);
                if (!_eBucketViewInfo.Id.Equals(0) && IsDeletable && !_eBucketViewInfo.IsTransactionExists)
                {
                    bool result = BucketApiHandler.ApiAccess.DeleteBucketView(_eBucketViewInfo.Id);
                    if (result)
                    {
                        ResetExtendedBucketView();
                        ResetExtendedBucketViewTier();
                        ddlExtStatus.SelectedValue = "All";
                        txtFilter.Text = string.Empty;
                        SearchBucketView("All", false, ddlFilterType.SelectedItem.Text);
                        HideAndDisplayBucketPanel(EXTENDEDBUCKETVIEW);
                        DisplayExtendedBucketView(_eBucketViewInfo.Id);
                        AddExtendedBucketsListBox();
                        lblExtMessage.Text = Localize("MSG_DEL_SUCCESS");
                        lblExtMessage.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    lblExtMessage.Text = $"{ActiveBucketName} {Localize("DEL_BV_NOT_ALLOWED")}";
                    lblExtMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = Localize("MSG_ERROR");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnEBDeleteCancel_click(object sender, EventArgs e)
        {
            wdgConfirmDelete.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnEBDeleteOk_click(object sender, EventArgs e)
        {
            wdgConfirmDelete.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            DeleteBucketView();
        }

        private bool ValidateBucketsBeforeDeleting(out string bucketName)
        {
            bool IsValid = true;
            bucketName = string.Empty;
            var buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            try
            {
                if (_eBucketViewInfo.BucketInfo != null)
                {
                    foreach (var item in _eBucketViewInfo.BucketInfo)
                    {
                        if (buckets.Any(b => b.ID == item.Id && b.IsActive))
                        {
                            bucketName = item.Name;
                            IsValid = false;
                            break;
                        }
                    }
                }
                return IsValid;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnExtException_Click(object sender, EventArgs e)
        {
            if (_eBucketViewInfo.Id == -1)
            {

                lblExtMessage.Text = Localize("SAVE_CHANGES");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                btnExtException.Enabled = false;
            }
            else
            {
                Response.Redirect("ConfigEBucketViewException.aspx?ID=" + _eBucketViewInfo.Id);
            }

        }

        protected void btnEBTierCancel_Yes_Click(object sender, EventArgs e)
        {
            wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            ResetExtendedBucketView();
            ResetExtendedBucketViewTier();
            AddExtendedBucketsListBox();
            HideAndDisplayBucketPanel("SAVE");
            hidBucketViewID.Value = NEG_ONE;
            btnExtSave.Visible = false;
            pnlExtTier.Visible = false;
            pnlExtSelectBuckt.Visible = true;
            if (_eBucketViewInfo != null)
            {
                lstBucketView_SelectedIndexChanged(null, null);
            }
        }

        protected void btnEBTierCancel_No_Click(object sender, EventArgs e)
        {
            wdgConfirmTierCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            if (grdSecondry.Rows.Count > 0)
            {
                bool isChecked = false;
                int newPrimaryBucketViewId = 0;
                foreach (GridViewRow secRow in grdSecondry.Rows)
                {
                    isChecked = (secRow.FindControl("rbtPrimary") as RadioButton).Checked;
                    if (isChecked)
                    {
                        newPrimaryBucketViewId = Convert.ToInt32(grdSecondry.DataKeys[secRow.RowIndex].Values[0]);
                        break;
                    }
                }
                if (isChecked && !_eBucketViewInfo.IsTransactionExists)
                {
                    UpdateSecondaryToPrimary(newPrimaryBucketViewId);
                }
                else if (!isChecked)
                {
                    lblExtMessage.Text = string.Empty;
                    HideModelPopup();
                }
                else if (isChecked && _eBucketViewInfo.IsTransactionExists)
                {
                    lblExtMessage.Text = Localize("PRIMARY_BV_CANT_CHANGED");
                    lblExtMessage.ForeColor = System.Drawing.Color.Red;
                    HideModelPopup();
                }

            }
        }

        private void UpdateSecondaryToPrimary(int newPrimaryBucketViewId)
        {
            var bucketViewDal = new ConfigBucketViewDal();
            long result = bucketViewDal.UpdatePrimaryBucketView(_eBucketViewInfo.Id, newPrimaryBucketViewId, BucketApiHandler.SessionUserId);
            if (result.Equals(-1))
            {
                ResetExtendedBucketView();
                ResetExtendedBucketViewTier();
                lstBucketView.ClearSelection();
                ddlExtStatus.SelectedValue = "All";
                lstBucketView.SelectedValue = Convert.ToString(newPrimaryBucketViewId);
                DisplayExtendedBucketView(newPrimaryBucketViewId, true);
                HideAndDisplayBucketPanel("EXTENDEDBUCKETVIEW");
            }

            //reset collection
            BucketApiHandler.ApiAccess.GetAllBucketViews(true);
            HideModelPopup();
        }

        protected void lnkBcktVwNme_Click(object sender, EventArgs e)
        {
            GridViewRow clickedRow = ((LinkButton)sender).NamingContainer as GridViewRow;
            int bucketViewId = Convert.ToInt32(grdSecondry.DataKeys[clickedRow.RowIndex].Values[0]);
            ResetExtendedBucketView();
            lstBucketView.ClearSelection();
            ddlExtStatus.SelectedValue = "All";
            lstBucketView.SelectedValue = Convert.ToString(bucketViewId);
            lstBucketView_SelectedIndexChanged(null, null);
            HideModelPopup();
        }

        private void HideModelPopup()
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "$('#manageSecondaryModalPopup').modal('hide');", true);
        }

        #endregion " Button Copy, Next, Save and Cancel"

        #region " Private and Page level setting Methods"

        private void ResetExtendedBucketView()
        {
            //Panel
            pnlExtBucketView.Enabled = true;
            pnlExtBucketViewDetail.Enabled = true;
            pnlExtBucketViewDetail.RemoveCssClass("disabled");
            pnlExtTier.Enabled = true;
            pnlExtTier.RemoveCssClass("disabled");

            //TextBox
            txtExtName.Text = string.Empty;
            txtExtDisplayViewName.Text = string.Empty;
            txtExtXmlRtrnName.Text = string.Empty;
            txtExtName.Enabled = true;
            txtExtDisplayViewName.Enabled = true;
            txtExtXmlRtrnName.Enabled = true;
            txtExtName.RemoveCssClass("highlight");
            txtExtDisplayViewName.RemoveCssClass("highlight");
            txtExtXmlRtrnName.RemoveCssClass("highlight");
            txtExtName.RemoveCssClass("disabled");
            txtExtDisplayViewName.RemoveCssClass("disabled");
            txtExtXmlRtrnName.RemoveCssClass("disabled");
            txtFilter.Text = string.Empty;
            txtExtBcktFltr.Text = string.Empty;
            txtExtSlctdBcktFilter.Text = string.Empty;

            //Label for Active,Inactive and Error Message
            lblExtEBStatus.Visible = false;
            imgExtEBStatus.Visible = false;
            lblIsPrimary.Visible = false;
            imgIsPrimary.Visible = false;
            lnkBcktVw.Visible = false;
            lnkScdryBcktVw.Visible = false;
            lblExtMessage.Text = string.Empty;
            lblExtMessage2.Text = string.Empty;

            //Checkbox
            chkExtCmbndBcktVw.Checked = false;
            chkExtAllowExceptionView.Checked = false;
            chkExtAllowAward.Checked = false;
            chkAllowGroupReward.Checked = false;
            chkDownloadable.Checked = false;
            chkCashable.Checked = false;
            chkComps.Checked = false;
            chkExtCmbndBcktVw.Enabled = true;
            chkExtAllowExceptionView.Enabled = true;
            chkExtAllowAward.Enabled = true;
            chkAllowGroupReward.Enabled = true;
            chkDownloadable.Enabled = true;
            chkCashable.Enabled = true;
            chkComps.Enabled = true;
            chkExtCmbndBcktVw.Attributes.Remove("disabled");
            chkExtCmbndBcktVw.RemoveCssClass("disabled");
            chkExtAllowExceptionView.RemoveCssClass("disabled");
            chkExtAllowAward.RemoveCssClass("disabled");
            chkDownloadable.RemoveCssClass("disabled");
            chkCashable.RemoveCssClass("disabled");
            chkComps.RemoveCssClass("disabled");
            chkAllowGroupReward.RemoveCssClass("disabled");

            //Dropdown
            ddlExtBucketType.ClearSelection();
            ddlExtBucketType.Items.Clear();
            ddlExtBucketType.Enabled = true;
            ddlExtBucketType.RemoveCssClass("disabled");

            //ListBox Bucket Panel
            pnlExtSelectBuckt.Enabled = true;
            pnlExtSelectBuckt.RemoveCssClass("disabled");
            lstExtFrstBuckt.Items.Clear();
            btnExtLeft.Enabled = true;
            btExtRght.Enabled = true;
            btnExtUp.Enabled = true;
            btnExtDown.Enabled = true;
            btnExtUp.RemoveCssClass("disabled");
            btnExtDown.RemoveCssClass("disabled");
            btExtRght.RemoveCssClass("disabled");
            btnExtLeft.RemoveCssClass("disabled");
            lstExtScndBuckt.RemoveCssClass("highlight");
            lstExtScndBuckt.Items.Clear();

            //Next and Back Button
            if (btnExtNxtBck.Text == "Back")
            {
                btnExtSave.Visible = true;
                btnExtSave.Enabled = true;
            }
            else
            {
                btnExtSave.Visible = false;
                btnExtSave.Enabled = true;
                btnExtCancel.Visible = true;
                btnExtCancel.Enabled = true;
                btnCopy.Visible = false;
            }

            //Buttons
            btnExtNxtBck.Visible = true;
            btnExtException.Visible = false;
            //Delete Button Visibility condition
            btnExtDeleteBucketView.Visible = false;
        }

        private void ResetExtendedBucketViewTier()
        {
            try
            {
                long id = -1;

                decimal basis = 1.0m;
                int minRedemptionTransValue = 0;
                int maxRedemptionTransValue = 0;
                int maxDailyRedemptionValue = 0;

                TierConfigManager tierConfigManager = new TierConfigManager();
                DataSet ds = tierConfigManager.GetTierConfigSliceDetals();

                if (ds.Tables.Count == 0) { return; }

                List<TierConfigInfo> tierConfigList = new List<TierConfigInfo>();
                foreach (DataRow tier in ds.Tables[0].Rows)
                {
                    var tierConfig = new TierConfigInfo
                    {
                        TierID = Convert.ToInt64(tier["TierID"]),
                        TierName = Convert.ToString(tier["TierName"]),
                        SortOrder = Convert.ToInt32(tier["SortOrder"])
                    };
                    tierConfigList.Add(tierConfig);
                }

                tierConfigList.Sort((x, y) =>
                {
                    if (x.SortOrder < y.SortOrder) return -1;
                    if (x.SortOrder > y.SortOrder) return 1;

                    return 0;
                });

                List<BucketViewTier> bvtList = new List<BucketViewTier>();
                foreach (var tierConfig in tierConfigList)
                {
                    BucketViewTier bvt = new BucketViewTier
                    {
                        ID = id,
                        TierID = tierConfig.TierID,
                        TierName = tierConfig.TierName,
                        Basis = basis,
                        MinRedemptionTransValue = minRedemptionTransValue,
                        MaxRedemptionTransValue = maxRedemptionTransValue,
                        MaxDailyRedemptionValue = maxDailyRedemptionValue
                    };

                    bvtList.Add(bvt);
                }

                LVExtTier.DataSource = bvtList;
                LVExtTier.DataBind();

                foreach (ListViewDataItem x in LVExtTier.Items)
                {
                    ((Label)x.FindControl(ExtLBL_TIERName)).ToolTip = ((Label)x.FindControl(ExtLBL_TIERName)).Text;
                    if (((Label)x.FindControl(ExtLBL_TIERName)).Text.Length >= 20)
                    {
                        ((Label)x.FindControl(ExtLBL_TIERName)).Text = ((Label)x.FindControl(ExtLBL_TIERName)).Text.Substring(0, 20) + "...";
                    }
                }
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = Localize("MSG_ERROR");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void HideAndDisplayBucketPanel(string panelName = "default")
        {
            if (panelName == EXTENDEDBUCKETVIEW)
            {
                dvExtendedBucketView.Visible = true;
                pnlExtBucketView.Visible = true;
                btnExtNxtBck.Visible = true;
                btnExtSave.Visible = false;
                if (btnExtNxtBck.Text == "Back")
                {
                    pnlExtTier.Visible = false;
                    pnlExtInnerBucketView.Visible = true;
                }
                btnExtNxtBck.Text = "Next";
            }
            else if (panelName == "SAVE")
            {
                btnExtNxtBck.Text = "Next";
                pnlExtInnerBucketView.Visible = true;
                pnlExtTier.Visible = false;
                btnExtSave.Visible = false;
                _eBucketViewInfo = null;
            }
            else
            {
                dvExtendedBucketView.Visible = false;
                btnExtNxtBck.Visible = false;
            }
        }

        #endregion " Private and Page level setting Methods"

        #region " Bind Bucket and BucketView"

        private void AddExtendedBucketsListBox()
        {
            try
            {
                //fetching IsActive=true, exclude those for where RedeemEndDateTime < SYSDATETIMEOFFSET().
                //We will have only Active and Not Started buckets while creating new bucket views.
                if (BucketInfoCollection == null || !BucketInfoCollection.Any())
                {
                    return;
                }
                var lstBucketItems = BucketInfoCollection.Where(x =>
                    !x.IsTierPoints && !x.IsFreeplay && x.IsActive &&
                    (x.RedeemEndDateTime == null || x.RedeemEndDateTime >= DateTime.Now));

                // While selcting bucketView, bucketlist should appear according to associated bucket
                if (_eBucketViewInfo != null
                    && _eBucketViewInfo.IsConsolidatedBucketView
                    && _eBucketViewInfo.IsActive && _eBucketViewInfo.Id > 0
                    && _eBucketViewInfo.BucketInfo != null)
                {
                    var bucketId = _eBucketViewInfo?.BucketInfo?.FirstOrDefault()?.Id;
                    var associatedBuckets = ApplyBucketViewConfigurationRules(bucketId.Value);
                    if (associatedBuckets != null && associatedBuckets.Any())
                    {
                        lstBucketItems = lstBucketItems.Where(cb => associatedBuckets.Any(b => b.ID == cb.ID))
                            .ToList();
                    }

                    // removing associated buckets from main bucket list(left bucket list box)
                    lstBucketItems = lstBucketItems.Where(cb => _eBucketViewInfo.BucketInfo.Any(b => !b.Id.Equals(cb.ID))).ToList();
                }

                if (chkExtCmbndBcktVw.Checked)//Consolidated checkbox checked
                {
                    // Get consolidated buckets
                    var consolidatedBuckets = BucketInfoCollection.Where(bck => bck.IsConsolidatedBucket).ToList();

                    if (consolidatedBuckets.Any())
                    {
                        lstBucketItems = lstBucketItems.Where(cb => consolidatedBuckets.Any(b => b.ID == cb.ID));
                    }

                    //Meshing of buckets in a bucketview is not allowed
                    //filter out all consolidated buckets from bucketview list

                    var bucketInfo = BucketViewCollection
                        .Where(ebv => ebv.IsConsolidatedBucketView && ebv.BucketInfo.Any())
                        .SelectMany(ebv => ebv.BucketInfo).ToList();

                    //Bind those buckets only which not belongs to consolidated bucketview
                    if (bucketInfo.Count > 0)
                    {
                        lstBucketItems = lstBucketItems.Where(bi => bucketInfo.All(b => b.Id != bi.ID));
                    }
                }
                var orderedEnumerable = lstBucketItems?.ToList().OrderBy(b => b.Name);

                lstExtFrstBuckt.Items.Clear();
                lstExtFrstBuckt.DataSource = orderedEnumerable;
                lstExtFrstBuckt.DataTextField = "Name";
                lstExtFrstBuckt.DataValueField = "ID";
                lstExtFrstBuckt.DataBind();

                SetToolTipToListItems();
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = "Error, see log for more details";
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void DisplayExtendedBucketView(int bucketViewId, bool isForceReload = false)
        {
            try
            {
                ResetExtendedBucketView();
                var bucketViewInfo = _eBucketViewInfo = BucketApiHandler.ApiAccess.GetBucketViewById(bucketViewId, isForceReload);

                if (bucketViewInfo.IsDefaultBucketView)
                {
                    WhenItsDefaultBucketView(bucketViewInfo);
                }
                else
                {
                    WhenItsCustomizedBucketView(bucketViewInfo);
                }

                EnableDisableSettings(bucketViewId);
                //Seeded Bucket Tier or Univarsal Promo Cases
                if (_eBucketViewInfo.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCultureIgnoreCase) ||
                   _eBucketViewInfo.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCultureIgnoreCase))
                {
                    EnableDisableForSeedeBucketView(false, true);
                }
                else
                {
                    EnableDisableForSeedeBucketView(true, false);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void EnableDisableForSeedeBucketView(bool IsEnable, bool IsSeeded)
        {
            txtExtXmlRtrnName.Enabled = txtExtXmlRtrnName.Enabled;
            if (IsSeeded)
            {
                txtExtXmlRtrnName.Enabled = false;
                chkExtCmbndBcktVw.Enabled = IsEnable;
                chkExtAllowExceptionView.Enabled = IsEnable;
                chkExtAllowAward.Enabled = IsEnable;
                chkAllowGroupReward.Enabled = IsEnable;
                btnExtDeleteBucketView.Visible = IsEnable;
            }
            else
            {
                chkExtAllowExceptionView.Enabled = IsEnable;
                chkExtAllowAward.Enabled = IsEnable;
                if (chkDownloadable.Checked)
                {
                    chkAllowGroupReward.Enabled = false;
                }
                if (chkCashable.Checked)
                {
                    chkAllowGroupReward.Enabled = false;
                }
                chkExtCmbndBcktVw.Enabled = chkExtCmbndBcktVw.Enabled;
                btnExtDeleteBucketView.Visible = btnExtDeleteBucketView.Visible;
            }
        }

        private void WhenItsDefaultBucketView(Ati.Buckets.Models.BO.BucketView.BucketViewInfo bucketViewInfo)
        {
            try
            {
                if (bucketViewInfo != null)
                {
                    //labels
                    lblExtEBStatus.Text = Localize("ACTIVE");
                    lblExtEBStatus.CssClass = "badge badge-success";
                    spnExtEBStatus.Attributes.Add("class", "badge-success");
                    //lblExtEBStatus.ForeColor = Color.Green;
                    imgExtEBStatus.ForeColor = Color.Green;

                    //TextBoxes
                    txtExtXmlRtrnName.Enabled = (bucketViewInfo.IsDefaultBucketView) ? true : false;
                    txtExtName.Enabled = false;
                    txtExtName.AddCssClass("disabled");

                    //Check Box
                    chkExtCmbndBcktVw.Enabled = (bucketViewInfo.IsDefaultBucketView) ? false : true;

                    //DropDown
                    ddlExtBucketType.RemoveCssClass("disabled");

                    //Panel ListBoxes
                    pnlExtSelectBuckt.Enabled = (bucketViewInfo.IsDefaultBucketView) ? false : true;
                    pnlExtBucketViewDetail.Enabled = true;

                    //Buttons
                    btnExtDeleteBucketView.Visible = (bucketViewInfo.IsDefaultBucketView) ? false : true;
                    btnExtUp.RemoveCssClass("disabled");
                    btnExtDown.RemoveCssClass("disabled");
                    btExtRght.RemoveCssClass("disabled");
                    btnExtLeft.RemoveCssClass("disabled");
                    btnExtCancel.Visible = true;

                    if (!bucketViewInfo.IsActive)
                    {
                        //label
                        lblExtEBStatus.Text = INACTIVE;
                        lblExtEBStatus.CssClass = "badge badge-danger";
                        //lblExtEBStatus.ForeColor = Color.Red;
                        imgExtEBStatus.ForeColor = Color.Red;

                        //Panel
                        pnlExtBucketViewDetail.Enabled = false;

                        //Button
                        btnExtUp.AddCssClass("disabled");
                        btnExtDown.AddCssClass("disabled");
                        btExtRght.AddCssClass("disabled");
                        btnExtLeft.AddCssClass("disabled");
                        btnExtCancel.Visible = false;
                        btnExtSave.Visible = false;
                        btnEBTierCancel_Yes.Enabled = true;
                        btnEBTierCancel_No.Enabled = true;

                        //dropdown
                        ddlExtBucketType.AddCssClass("disabled");
                    }
                    // when default bucket view
                    if (bucketViewInfo.IsDefaultBucketView)
                    {
                        btnExtUp.AddCssClass("disabled");
                        btnExtDown.AddCssClass("disabled");
                        btExtRght.AddCssClass("disabled btn h-auto w-auto");
                        btnExtLeft.AddCssClass("disabled btn h-auto w-auto");
                        ddlExtBucketType.AddCssClass("disabled");

                        lstExtFrstBuckt.Items.Clear();

                        if (bucketViewInfo.BucketInfo != null)
                        {
                            var lstbucketViewBucketInfos = bucketViewInfo.BucketInfo;
                            lstExtScndBuckt.Items.Clear();
                            lstExtScndBuckt.DataSource = lstbucketViewBucketInfos;
                            lstExtScndBuckt.DataTextField = "Name";
                            lstExtScndBuckt.DataValueField = "Id";
                            lstExtScndBuckt.DataBind();

                            //Tooltip for all items of listbox
                            foreach (ListItem list in lstExtScndBuckt.Items)
                            {
                                list.Attributes.Add("title", list.Text);
                            }

                            //Add Items to primary dropdown list
                            ddlExtBucketType.Items
                               .AddRange(bucketViewInfo.BucketInfo
                                .Select(p => new ListItem()
                                {
                                    Text = p.Name,
                                    Value = p.Id.ToString(),
                                    Selected = p.IsPrimaryBucket
                                }).ToArray());
                            ddlExtBucketType.ToolTip = ddlExtBucketType.SelectedItem.Text;
                            ddlExtBucketType.Enabled = false;
                        }
                    }
                    else
                    {
                        ddlExtBucketType.RemoveCssClass("disabled");
                        txtExtXmlRtrnName.Enabled = true;
                        AddExtendedBucketsListBox();
                    }
                    lblExtEBStatus.Visible = true;
                    imgExtEBStatus.Visible = true;
                    SetExtendedBucketViewPageLevelData(bucketViewInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void WhenItsCustomizedBucketView(Ati.Buckets.Models.BO.BucketView.BucketViewInfo bucketViewInfo)
        {
            try
            {
                if (bucketViewInfo != null)
                {
                    if (!bucketViewInfo.IsActive)
                    {
                        //Panel
                        pnlExtBucketView.Enabled = false;
                        pnlExtBucketViewDetail.Enabled = false;
                        pnlExtTier.Enabled = false;
                        pnlExtTier.AddCssClass("disabled");

                        //label Active or Inactive
                        lblExtEBStatus.Text = Localize("INACTIVE");
                        lblExtEBStatus.CssClass = "badge badge-danger";
                        //lblExtEBStatus.ForeColor = Color.Red;
                        imgExtEBStatus.ForeColor = Color.Red;

                        //Button
                        btnExtUp.AddCssClass("disabled");
                        btnExtDown.AddCssClass("disabled");
                        btExtRght.AddCssClass("disabled btn h-auto w-auto");
                        btnExtLeft.AddCssClass("disabled btn h-auto w-auto");
                        btnExtCancel.Enabled = false;
                        btnExtSave.Enabled = false;
                        btnExtException.Enabled = false;
                    }
                    else
                    {
                        //Delete Button Visibility condition
                        btnExtDeleteBucketView.Visible = true;
                        //labels
                        lblExtEBStatus.Text = ACTIVE;
                        lblExtEBStatus.CssClass = "badge badge-success";
                        //lblExtEBStatus.ForeColor = Color.Green;
                        imgExtEBStatus.ForeColor = Color.Green;

                        //TextBoxes
                        txtExtName.Enabled = false;
                        txtExtName.AddCssClass("disabled");

                        //CheckBox Condition for consolidated
                        if (bucketViewInfo.IsConsolidatedBucketView)
                        {
                            lblIsPrimary.Visible = btnCopy.Visible = imgIsPrimary.Visible = lnkBcktVw.Visible =
                                (!bucketViewInfo.PrimaryBucketViewId.HasValue ||
                                 bucketViewInfo.PrimaryBucketViewId != 0);

                            chkExtCmbndBcktVw.Checked = bucketViewInfo.IsConsolidatedBucketView;
                            //Bind Consolidated Data only to listbox bucket
                            AddExtendedBucketsListBox();

                            //Consolidated checkox disable
                            chkExtCmbndBcktVw.Enabled = false;
                            chkExtCmbndBcktVw.AddCssClass("disabled");

                            //DropDown
                            ddlExtBucketType.RemoveCssClass("disabled");
                            ddlExtBucketType.Enabled = true;

                            //Panel ListBoxes
                            pnlExtBucketView.Enabled = true;
                            pnlExtBucketViewDetail.Enabled = true;

                            //Buttons
                            btnExtUp.RemoveCssClass("disabled");
                            btnExtDown.RemoveCssClass("disabled");
                            btExtRght.RemoveCssClass("disabled");
                            btnExtLeft.RemoveCssClass("disabled");
                            btnExtCancel.Visible = true;
                        }
                        else
                        {
                            chkExtCmbndBcktVw.Enabled = false;
                            chkExtCmbndBcktVw.AddCssClass("disabled");
                            chkExtCmbndBcktVw.Checked = bucketViewInfo.IsConsolidatedBucketView;

                            if (bucketViewInfo.IsTransactionExists)
                            {
                                //dropdown
                                ddlExtBucketType.Enabled = false;
                                ddlExtBucketType.AddCssClass("disabled");
                                btExtRght.AddCssClass("disabled btn h-auto w-auto");
                                btnExtLeft.AddCssClass("disabled btn h-auto w-auto");
                            }

                            //Button
                            btnExtUp.AddCssClass("disabled");
                            btnExtDown.AddCssClass("disabled");

                            //Bind ListBox of all Buckets
                            AddExtendedBucketsListBox();
                        }
                    }
                    //Bind Selected List box of buckets
                    if (bucketViewInfo.BucketInfo != null)
                    {
                        var lstbucketViewBucketInfos = bucketViewInfo.BucketInfo;
                        lstExtScndBuckt.Items.Clear();
                        lstExtScndBuckt.DataSource = lstbucketViewBucketInfos.OrderBy(x => x.ConsumptionOrder);
                        lstExtScndBuckt.DataTextField = "Name";
                        lstExtScndBuckt.DataValueField = "Id";
                        lstExtScndBuckt.DataBind();

                        //Tooltip for all items of listbox
                        foreach (ListItem list in lstExtScndBuckt.Items)
                        {
                            list.Attributes.Add("title", list.Text);
                        }

                        if (chkExtCmbndBcktVw.Checked && bucketViewInfo.IsTransactionExists)
                        {
                            btnExtLeft.Enabled = false;
                            btnExtLeft.AddCssClass("disabled btn h-auto w-auto");
                        }

                        //Add Items to primary dropdown list
                        ddlExtBucketType.Items
                           .AddRange(bucketViewInfo.BucketInfo
                            .Select(p => new ListItem()
                            {
                                Text = p.Name,
                                Value = p.Id.ToString(),
                                Selected = p.IsPrimaryBucket
                            }).ToArray());
                    }

                    if (bucketViewInfo.PrimaryBucketViewId.HasValue && bucketViewInfo.PrimaryBucketViewId > 0)
                    {
                        EnableDisableSecondaryBucketView(false);
                    }
                }
                lblExtEBStatus.Visible = true;
                imgExtEBStatus.Visible = true;
                SetExtendedBucketViewPageLevelData(bucketViewInfo);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void SetExtendedBucketViewPageLevelData(Ati.Buckets.Models.BO.BucketView.BucketViewInfo bucketView)
        {
            try
            {
                hidBucketViewID.Value = bucketView.Id.ToString();
                chkExtCmbndBcktVw.Checked = bucketView.IsConsolidatedBucketView;
                txtExtName.Text = bucketView.Name;
                txtExtName.ToolTip = bucketView.Name;

                txtExtDisplayViewName.Text = bucketView.DisplayName;
                txtExtXmlRtrnName.Text = bucketView.XmlName;

                if (bucketView.Id == -1)
                {
                    txtExtXmlRtrnName.Enabled = true;
                }
                else
                {
                    txtExtXmlRtrnName.Enabled = bucketView.IsTransactionExists ? false : true;

                }

                chkExtAllowExceptionView.Checked = bucketView.IsAllowExceptionViews;
                btnExtException.Visible = btnExtException.Enabled = chkExtAllowExceptionView.Checked;
                chkExtAllowAward.Checked = bucketView.IsAllowAwards;
                chkAllowGroupReward.Checked = bucketView.IsAllowGroupRewards;
                chkCashable.Checked = bucketView.IsCashable;
                chkComps.Checked = bucketView.IsComp;
                chkDownloadable.Checked = bucketView.IsDownloadable;

                TierConfigManager tierConfigManager = new TierConfigManager();
                DataSet ds = tierConfigManager.GetTierConfigSliceDetals();
                List<BucketViewTierInfo> tierConfigList = new List<BucketViewTierInfo>();
                if (ds != null)
                {
                    foreach (DataRow tier in ds.Tables[0].Rows)
                    {
                        BucketViewTierInfo tierconfig = new BucketViewTierInfo();
                        tierconfig.Id = Convert.ToInt64(tier["TierID"]);
                        tierConfigList.Add(tierconfig);
                    }
                }
                EBucketViewInfo bv = bucketView ?? new EBucketViewInfo();
                List<BucketViewTierInfo> tierinfo = new List<BucketViewTierInfo>();
                bv.TierInfo.ToList().ForEach(tier =>
                {
                    if (tierConfigList.Exists(x => x.Id == tier.Id))
                    {
                        tierinfo.Add(tier);
                    }
                });
                tierConfigList.ForEach(tierConfig =>
                {
                    if (bv.TierInfo.ToList().Where(x => x.Id == tierConfig.Id).FirstOrDefault() == null)
                    {
                        tierinfo.Add(new BucketViewTierInfo
                        {
                            Id = tierConfig.Id,
                            MaxDailyRedemptionLimit = 0,
                            MaxRedemptionTransactionLimit = 0,
                            MinRedemptionTransactionLimit = 0,
                            Multiplier = 1.0M
                        });
                    }
                });
                bv.TierInfo = tierinfo;

                var list = bv.TierInfo?.Select(r => new BucketViewTier()
                {
                    BucketViewID = bucketView.Id,
                    TierID = r.Id,
                    Basis = r.Multiplier,
                    MinRedemptionTransValue = Convert.ToDecimal(r.MinRedemptionTransactionLimit),
                    MaxDailyRedemptionValue = Convert.ToDecimal(r.MaxDailyRedemptionLimit),
                    MaxRedemptionTransValue = Convert.ToDecimal(r.MaxRedemptionTransactionLimit),
                }).ToList();

                if (list == null)
                {
                    ResetExtendedBucketViewTier();
                }
                else
                {
                    LVExtTier.DataSource = list;
                    LVExtTier.DataBind();
                    foreach (ListViewDataItem x in LVExtTier.Items)
                    {
                        ((Label)x.FindControl(ExtLBL_TIERName)).ToolTip = ((Label)x.FindControl(ExtLBL_TIERName)).Text;
                        if (((Label)x.FindControl(ExtLBL_TIERName)).Text.Length >= 20)
                        {
                            ((Label)x.FindControl(ExtLBL_TIERName)).Text = ((Label)x.FindControl(ExtLBL_TIERName)).Text.Substring(0, 20) + "...";
                        }
                        //Multiplier making disabled on default case;
                        if (bucketView.IsDefaultBucketView)
                        {
                            ((TextBox)x.FindControl(ExtTXT_BASIS)).Enabled = false;
                            ((TextBox)x.FindControl(ExtTXT_BASIS)).AddCssClass("disabled");
                            ((TextBox)x.FindControl(ExtTXT_BASIS)).Style["text-align"] = "center";
                            ((TextBox)x.FindControl(ExtTXT_BASIS)).ToolTip = Localize("MSG_DEFAULT_BV_NOT_UPDATE");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = Localize("MSG_ERROR");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private bool IsCompAllowed(int bucketViewId)
        {
            bool isActive = false;
            if (BucketInfoCollection != null)
            {
                isActive = BucketInfoCollection.Where(x => x.BucketViewInfos.Where(y => y.BucketViewId == bucketViewId).Any()).Select(y => y.IsCompBucket).FirstOrDefault();
                chkComps.Enabled = isActive;
            }
            return isActive;
        }

        private bool IsEGMRedeemableByBVId(int bucketViewId)
        {
            bool isActive = false;
            if (BucketInfoCollection != null)
            {
                isActive = BucketInfoCollection.Where(x => x.BucketViewInfos.Where(y => y.BucketViewId == bucketViewId).Any()).Select(y => y.IsRedeemableAtEGM).FirstOrDefault();
                chkComps.Enabled = isActive;
            }
            return isActive;
        }
        #endregion " Bind Bucket and BucketView"

        #region " Save and Update Bucket View"

        private EBucketViewInfo SetBucketViewModel()
        {
            try
            {
                _eBucketViewInfo.Name = txtExtName.Text.Trim();
                _eBucketViewInfo.XmlName = txtExtXmlRtrnName.Text.Trim();
                _eBucketViewInfo.DisplayName = txtExtDisplayViewName.Text.Trim();
                _eBucketViewInfo.IsConsolidatedBucketView = chkExtCmbndBcktVw.Checked;

                // Getting setting info
                _eBucketViewInfo.IsAllowAwards = chkExtAllowAward.Checked;
                _eBucketViewInfo.IsAllowGroupRewards = chkAllowGroupReward.Checked;
                _eBucketViewInfo.IsAllowExceptionViews = chkExtAllowExceptionView.Checked;
                _eBucketViewInfo.IsDownloadable = chkDownloadable.Checked;
                _eBucketViewInfo.IsCashable = chkCashable.Checked;
                _eBucketViewInfo.IsComp = chkComps.Checked;

                // Getting bucket info

                var buckets = new List<BucketViewBucketInfo>();
                var index = 1;

                foreach (ListItem b in lstExtScndBuckt.Items)
                {
                    var bucketInfo = new BucketViewBucketInfo
                    {
                        IsPrimaryBucket = (b.Value.Equals(ddlExtBucketType.SelectedValue)),
                        Id = Convert.ToInt32(b.Value),
                        Name = b.Text,
                        ConsumptionOrder = index
                    };
                    buckets.Add(bucketInfo);
                    index++;
                }

                _eBucketViewInfo.BucketInfo = buckets;

                // Getting tier info
                var tierInfos = new List<BucketViewTierInfo>();
                foreach (ListViewDataItem x in LVExtTier.Items)
                {
                    long.TryParse(((Label)x.FindControl(ExtLBL_TIERID)).Text, out var tierId);
                    var tInfo = _eBucketViewInfo.TierInfo.Where(t => t.Id.Equals(tierId))?.FirstOrDefault();

                    // new object of BucketViewTierInfo while creating new BucketView
                    tInfo = tInfo ?? new BucketViewTierInfo();

                    tInfo.Id = tierId;
                    tInfo.Multiplier = Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_BASIS)).Text);
                    tInfo.MinRedemptionTransactionLimit = Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MINREDEMPRIONTRANSVALUE)).Text);
                    tInfo.MaxRedemptionTransactionLimit = Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MAXREDEMPTIONTRANSVALUE)).Text);
                    tInfo.MaxDailyRedemptionLimit = Convert.ToDecimal(((TextBox)x.FindControl(ExtTXT_MAXDAILYREDEMPTIONVALUE)).Text);
                    tierInfos.Add(tInfo);
                }
                _eBucketViewInfo.TierInfo = tierInfos;
            }
            catch (Exception ex)
            {
                lblExtMessage.Text = Localize("MSG_ERROR");
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return _eBucketViewInfo;
        }

        private void AddOrUpdateExtendedBucketView(EBucketViewInfo ebucketViewInfo)
        {
            string errorTitle = string.Empty;
            long newBucketId = 0;

            try
            {
                if (ebucketViewInfo.Id <= 0)
                {
                    errorTitle = CREATE_EB;
                    ebucketViewInfo.InsertedBy = (int)BucketApiHandler.SessionUserId;
                    ebucketViewInfo.IsActive = true;
                    newBucketId = BucketApiHandler.ApiAccess.CreateBucketView(ebucketViewInfo);
                }
                else
                {
                    errorTitle = UPDATE_EB;
                    ebucketViewInfo.InsertedBy = (int)BucketApiHandler.SessionUserId;
                    var affectedRow = BucketApiHandler.ApiAccess.UpdateBucketView(ebucketViewInfo);
                    newBucketId = ebucketViewInfo.Id;
                }
                if (!newBucketId.Equals(0))
                {
                    HideAndDisplayBucketPanel("SAVE");
                    txtFilter.Text = string.Empty;
                    ddlExtStatus.SelectedValue = "All";
                    ddlExtStatus_SelectedIndexChanged(null, null);
                    lstBucketView.SelectedValue = newBucketId.ToString();
                    int.TryParse(newBucketId.ToString(), out int bucketId);
                    if (!string.IsNullOrEmpty(lstBucketView.SelectedValue))
                        DisplayExtendedBucketView(bucketId);
                    lblExtMessage.Text = Localize("BV_SAVE_SUCCESS");
                    lblExtMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                if (newBucketId.Equals(0) && _eBucketViewInfo.Id.Equals(0)) { _eBucketViewInfo = null; }
                if (ex.InnerException != null && ex.InnerException.Message.Contains(Localize("PRIMSECONDARYNOTMATCHING")))
                {
                    lblExtMessage.Text = Localize("PRIMSECONDARYNOTMATCHING");
                }
                else
                {
                    lblExtMessage.Text = Localize("MSG_ERROR");
                }
                lblExtMessage.ForeColor = System.Drawing.Color.Red;
                HideAndDisplayBucketPanel(EXTENDEDBUCKETVIEW);
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion " Save and Update Bucket View"

        protected void ddlFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lstBucketView.SelectedIndex = -1;
                txtFilter.Text = string.Empty;
                ResetExtendedBucketView();
                ResetExtendedBucketViewTier();
                HideAndDisplayBucketPanel("SAVE");

                SearchBucketView(ddlExtStatus.SelectedItem.Text, false, ddlFilterType.SelectedItem.Value);

                AddExtendedBucketsListBox();
                hidBucketViewID.Value = NEG_ONE;
                btnExtSave.Visible = false;
                pnlExtTier.Visible = false;
                pnlExtSelectBuckt.Visible = true;
                SetEBPermissions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
    }
}
