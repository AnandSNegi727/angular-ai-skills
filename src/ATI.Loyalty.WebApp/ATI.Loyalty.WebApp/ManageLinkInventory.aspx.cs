using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using TextBox = System.Web.UI.WebControls.TextBox;
using ATI.Loyalty.WebApp.Utitlity;
using System.Reflection;
using EBBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using BUSINESS.Utitlity;
using ATI.Loyalty.WebApp.App_Constants;
using BUSINESS.Enums;
using BUSINESS.ExtendedBucketModels;
using BUSINESS.Utility;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Utils;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageLinkInventory : BasePage
    {
        #region " Variable, Properties, ViewState "

        private SessionInfo _objGetSessionInfo;

        private GroupPermissionInfo _objGroupPermission;

        private const string MenuName = "MANAGELINKINVENTORY";

        private readonly PlayerLinkTypeDAL _dal = new PlayerLinkTypeDAL();

        private const string MaxCount = "255";

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        private List<EBBucketViewInfo> _bucketViewCollection
        {
            get
            {
                return (ViewState["MaintainBucketsView"] != null) ? (List<EBBucketViewInfo>)ViewState["MaintainBucketsView"] : null;
            }
            set
            {
                ViewState["MaintainBucketsView"] = value;
            }
        }

        private List<EBBucketViewInfo> _AllBucketViewCollection
        {
            get
            {
                return (ViewState["MaintainAllBuckets"] != null) ? (List<EBBucketViewInfo>)ViewState["MaintainAllBuckets"] : null;
            }
            set
            {
                ViewState["MaintainAllBuckets"] = value;
            }
        }

        private Dictionary<int, string> dicListOfInactiveBuckets
        {
            get
            {
                return (ViewState["MaintainInactiveBckts"] != null) ? (Dictionary<int, string>)ViewState["MaintainInactiveBckts"] : null;
            }
            set
            {
                ViewState["MaintainInactiveBckts"] = value;
            }
        }

        private DataSet _playerLinkDetailsAndCount
        {
            get
            {
                return (ViewState["MaintainManageLinkObj"] != null) ? (DataSet)ViewState["MaintainManageLinkObj"] : null;
            }
            set
            {
                ViewState["MaintainManageLinkObj"] = value;
            }
        }

        public static int ExistingMaxCount;

        public bool IsMaxCountReady = true;

        #endregion " Variable, Properties, ViewState "

        #region "Enums"

        private enum ActiveFilter
        { Active, Inactive, All }

        #endregion "Enums"

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objGetSessionInfo = new SessionInfo();
                if (this.ValidatePageOnInitialization("MANAGEPLAYERLINKTYPE", "Manage Link Inventory", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
                {

                    if (!_objGroupPermission.MANAGEPLAYERLINKTYPE)
                    {
                        string Msg = Localize("WarningMsg");
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Manage Link Inventory", "PumaMessage('" + Msg + "', 'Manage Link Inventory');", true);
                        return;
                    }
                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        SetAccessMenuID();
                        GetPlayerLinkTypeAll(ddlStatus.SelectedItem.Text);
                        ShareBucketIsChecked();
                        hidID.Value = string.Empty;
                        hidSelectedListName.Value = string.Empty;
                        EnableDisabeControl(false);
                        //btnManageLinkType.CssClass = "btn large bg-color";
                    }
                    txtMaxCount.Enabled = ChkMaxCount.Checked;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        /// <summary>
        /// Handles the Click event of the btnAddLink control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddLink_Click(object sender, EventArgs e)
        {
            ResetControl();
            EnableDisabeControl(true);

            lnkManageLinkType.CssClass = "nav-link active";
            lnkManageLinkTypeMax.CssClass = "nav-link";
            pnlLinkTypeMax.Visible = false;
            pnlLinkTypeDetail.Visible = true;
            pnlLinkTypeMax.RemoveCssClass("active");
            pnlLinkTypeDetail.AddCssClass("active");
            pnlCommand1.Visible = false;
            pnlCommand.Visible = true;
            lstLinkInvntry.SelectedIndex = -1;
            ddlStatus.SelectedValue = "All";
            GetPlayerLinkTypeAll();

            lstBucketTypeNotShared.DataSource = GetAllBukcetViews();
            lstBucketTypeNotShared.DataTextField = "BucketViewName";
            lstBucketTypeNotShared.DataValueField = "BucketViewId";
            lstBucketTypeNotShared.DataBind();

            SharePromoAward_Visibilty();
            //Tooltip for all items of listbox
            foreach (ListItem list in lstBucketTypeNotShared.Items)
            {
                list.Attributes.Add("title", list.Text);
            }
        }

        protected void lstLinkInvntry_SelectedIndexChanged(object sender, EventArgs e)
        {
            lnkManageLinkType.CssClass = "nav-link active";
            lnkManageLinkTypeMax.CssClass = "nav-link";
            pnlLinkTypeMax.RemoveCssClass("active");
            pnlLinkTypeDetail.AddCssClass("active");
            pnlCommand1.Visible = false;
            pnlCommand.Visible = true;

            LoadPlayerLinkTypeDetails(Convert.ToInt64(lstLinkInvntry.SelectedValue));
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetControl();
            chkActive.Enabled = false;
            EnableDisabeControl(false);
            GetPlayerLinkTypeAll(ddlStatus.SelectedItem.Text);
        }

        protected void chkShareBuckets_OnCheckedChanged(object sender, EventArgs e)
        {
            if (!chkShareBuckets.Checked && lstBucketTypeShared.Items.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowConfirmShareBckts", "ShowConfirmShareBckts()", true);              
            }
            else
            {
                ShareBucketIsChecked();
            }
        }

        protected void LnkBtn_OnClick(object sender, EventArgs e)
        {
            var lnkBtn = (LinkButton)sender;
            switch (lnkBtn.ID)
            {
                case "lnkManageLinkType":
                    lnkManageLinkType.CssClass = "nav-link active";
                    lnkManageLinkTypeMax.CssClass = "nav-link";
                    pnlLinkTypeMax.Visible = false;
                    pnlLinkTypeDetail.Visible = true;
                    pnlLinkTypeMax.RemoveCssClass("active");
                    pnlLinkTypeDetail.AddCssClass("active");
                    pnlCommand1.Visible = false;
                    pnlCommand.Visible = true;
                    lblMessage.Text = string.Empty;
                    GetPlayerLinkTypeAll();
                    if (!string.IsNullOrEmpty(hidID.Value))
                    {
                        LoadPlayerLinkTypeDetails(Convert.ToInt64(hidID.Value));
                    }
                    break;

                case "lnkManageLinkTypeMax":
                    if (!string.IsNullOrEmpty(hidID.Value))
                    {
                        lnkManageLinkType.CssClass = "nav-link";
                        lnkManageLinkTypeMax.CssClass = "nav-link active";
                        pnlLinkTypeMax.Visible = true;
                        pnlLinkTypeMax.AddCssClass("active");
                        pnlLinkTypeDetail.RemoveCssClass("active");
                        pnlCommand1.Visible = true;
                        pnlCommand.Visible = false;

                        pnlLinkTypeDetail.Visible = false;
                        lblUpdateMessage.Text = string.Empty;
                        LoadPlayerLinkTypeCount(Convert.ToInt64(hidID.Value));
                    }
                    break;
            }
        }

        protected void ChkMaxCount_CheckedChanged(object sender, EventArgs e)
        {
            txtMaxCount.Enabled = ChkMaxCount.Checked;
            txtMaxCount.Text = !ChkMaxCount.Checked ? string.Empty : txtMaxCount.Text;
            if (!string.IsNullOrEmpty(hidID.Value) && !ChkMaxCount.Checked && (chkShareHighestTier.Checked || chkShareBuckets.Checked))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowMaxCountPopup", "ShowMaxCountPopup()", true);               
                IsMaxCountReady = false;
            }
        }

        #endregion " Page Events "

        #region " BucketView  Selection/De-Selection "

        private void MoveBucketTypeItems(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstBucketTypeNotShared.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstBucketTypeNotShared.Items[i].Selected)
                        {
                            lstBucketTypeShared.Items.Add(lstBucketTypeNotShared.Items[i]);
                            lstBucketTypeShared.ClearSelection();
                            lstBucketTypeNotShared.Items.Remove(lstBucketTypeNotShared.Items[i]);
                        }
                    }
                }
                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstBucketTypeShared.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstBucketTypeShared.Items[i].Selected)
                        {
                            lstBucketTypeNotShared.Items.Add(lstBucketTypeShared.Items[i]);
                            lstBucketTypeNotShared.ClearSelection();
                            lstBucketTypeShared.Items.Remove(lstBucketTypeShared.Items[i]);
                        }
                    }
                }

                SharePromoAward_Visibilty();
                //Tooltip for all items of listbox
                foreach (ListItem list in lstBucketTypeShared.Items)
                {
                    list.Attributes.Add("title", list.Text);
                    if (dicListOfInactiveBuckets != null && dicListOfInactiveBuckets.ContainsKey(Convert.ToInt32(list.Value)))
                    {
                        list.Attributes["style"] = "color:red;";
                    }
                }

                //Tooltip for all items of listbox
                foreach (ListItem list in lstBucketTypeNotShared.Items)
                {
                    list.Attributes.Add("title", list.Text);
                    if (dicListOfInactiveBuckets != null && dicListOfInactiveBuckets.ContainsKey(Convert.ToInt32(list.Value)))
                    {
                        list.Attributes["style"] = "color:red;";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveAllBucketTypeItems(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = lstBucketTypeNotShared.Items.Count - 1; i >= 0; i--)
                    {
                        lstBucketTypeShared.Items.Add(lstBucketTypeNotShared.Items[i]);
                        lstBucketTypeShared.ClearSelection();
                        lstBucketTypeNotShared.Items.Remove(lstBucketTypeNotShared.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstBucketTypeShared.Items.Count - 1; i >= 0; i--)
                    {
                        lstBucketTypeNotShared.Items.Add(lstBucketTypeShared.Items[i]);
                        lstBucketTypeNotShared.ClearSelection();
                        lstBucketTypeShared.Items.Remove(lstBucketTypeShared.Items[i]);
                    }
                }
                SharePromoAward_Visibilty();
                //Tooltip for all items of listbox
                foreach (ListItem list in lstBucketTypeShared.Items)
                {
                    list.Attributes.Add("title", list.Text);
                    if (dicListOfInactiveBuckets.ContainsKey(Convert.ToInt32(list.Value)))
                    {
                        list.Attributes["style"] = "color:red;";
                    }
                }
                //Tooltip for all items of listbox
                foreach (ListItem list in lstBucketTypeNotShared.Items)
                {
                    list.Attributes.Add("title", list.Text);
                    if (dicListOfInactiveBuckets.ContainsKey(Convert.ToInt32(list.Value)))
                    {
                        list.Attributes["style"] = "color:red;";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Enabled only if Universal Promo is shared between the linked players.
        /// </summary>
        private void SharePromoAward_Visibilty()
        {

            foreach (ListItem list in lstBucketTypeNotShared.Items)
            {
                if (list.Text.Equals(GlobalConstants.UNIVERSAL_PROMO, StringComparison.InvariantCultureIgnoreCase))
                {
                    chkSharePromoOffer.Checked = chkSharePromoOffer.Enabled = false;
                    break;
                }
            }

            foreach (ListItem list in lstBucketTypeShared.Items)
            {
                if (list.Text.Equals(GlobalConstants.UNIVERSAL_PROMO, StringComparison.InvariantCultureIgnoreCase))
                {
                    chkSharePromoOffer.Enabled = true;
                    break;
                }
            }

        }
        protected void btnAssignBucketType_Click(object sender, EventArgs e)
        {
            MoveBucketTypeItems(true);
        }

        protected void btnAssignAllBucketType_Click(object sender, EventArgs e)
        {
            MoveAllBucketTypeItems(true);
        }

        protected void btnDeAssignBucketType_Click(object sender, EventArgs e)
        {
            MoveBucketTypeItems(false);
        }

        protected void btnDeAssignAllBucketType_Click(object sender, EventArgs e)
        {
            MoveAllBucketTypeItems(false);
        }

        #endregion " BucketView  Selection/De-Selection "

        #region " Save/Cancel/ Player Link Type "

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidLinkCategory())
                {
                    IsMaxCountReadyToChange();
                    if (!IsMaxCountReady)
                        return;
                    SaveAndUpdateManagePlayerLink();
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            chkActive.Enabled = false;
            ResetControl();
            EnableDisabeControl(false);
            lnkManageLinkType.CssClass = "nav-link active";
            lnkManageLinkTypeMax.CssClass = "nav-link";
            pnlLinkTypeMax.Visible = false;
            pnlLinkTypeDetail.Visible = true;
            pnlLinkTypeMax.RemoveCssClass("active");
            pnlLinkTypeDetail.AddCssClass("active");
            pnlCommand1.Visible = false;
            pnlCommand.Visible = true;
            lblMessage.Text = string.Empty;
            GetPlayerLinkTypeAll();
        }

        #endregion " Save/Cancel/ Player Link Type "

        #region " Update - Player Link Type Counts "

        protected void btnUpdatePlayerLinkMaximum_Click(object sender, EventArgs e)
        {
            try
            {
                long linkId = Convert.ToInt64(hidID.Value);

                var playerLinkType = new PlayerLinkType
                {
                    ID = linkId,
                    ShareBuckets = chkShareBuckets.Checked,
                    ShareHighestTierCount = (dvShareHighestTierCount.Visible ? (string.IsNullOrEmpty(txtShareHighestTierCount.Text.Trim()) ? 0 : Convert.ToInt32(txtShareHighestTierCount.Text.Trim())) : 0),
                    ShareBucketAwardCount = (dvShareBucketAwardCount.Visible ? (string.IsNullOrEmpty(txtShareBucketAwardCount.Text.Trim()) ? 0 : Convert.ToInt32(txtShareBucketAwardCount.Text.Trim())) : 0),
                    SharePromoOfferCount = (dvSharePromoOfferCount.Visible ? (string.IsNullOrEmpty(txtSharePromoOfferCount.Text.Trim()) ? 0 : Convert.ToInt32(txtSharePromoOfferCount.Text.Trim())) : 0)
                };

                #region Update: BucketType Count in mapping table

                List<PlayerBucketViews> lstBcktsCnt = new List<PlayerBucketViews>();

                foreach (GridViewRow gridViewRow in grdBusinessRuleBucket.Rows)
                {
                    if (gridViewRow.RowType == DataControlRowType.DataRow)
                    {
                        var hdnId = (HiddenField)gridViewRow.FindControl("hdnId");
                        var txtBucketTypeCount = (TextBox)gridViewRow.FindControl("txtBucketTypeCount");
                        var playerLinkTypeBucket = new PlayerBucketViews
                        {
                            BucketViewID = Convert.ToInt32(hdnId.Value),
                            Count = String.IsNullOrEmpty(txtBucketTypeCount.Text.Trim()) ? 0 : Convert.ToInt32(txtBucketTypeCount.Text.Trim()),
                        };
                        lstBcktsCnt.Add(playerLinkTypeBucket);
                    }
                }

                DataTable bucketViewList = ConversionHelper.ToDataTable(lstBcktsCnt);
                DataColumnCollection columnCollection = bucketViewList.Columns;
                if (columnCollection.Contains("BucketViewName") || columnCollection.Contains("MaxCount"))
                {
                    columnCollection.Remove("BucketViewName");
                    columnCollection.Remove("MaxCount");
                }

                #endregion Update: BucketType Count in mapping table

                long result = _dal.PlayerLinkTypeCount_InsAndUpdate(playerLinkType, bucketViewList, SessionUserId, Convert.ToInt32(hidMenuID.Value));

                if (result.Equals(-1))
                {
                    LoadPlayerLinkTypeCount(Convert.ToInt64(linkId));
                    lblUpdateMessage.Text = Localize("MaxTab_SuccessMsg");
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Green;
                    hidID.Value = linkId.ToString();
                }
                else
                {
                    lblUpdateMessage.Text = Localize("MaxTab_ErrorMsg");
                    lblUpdateMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion " Update - Player Link Type Counts "

        #region " All Private Functions "

        private void SetAccessMenuID()
        {
            try
            {
                List<MenuDetailsInfo> menuList = MenuDAL.getAccessMenu(Session["ADGroupList"] as string, false);
                hidMenuID.Value = menuList?.Find(x => x.MenuName.ToUpper() == MenuName)?.AccessMenuId.ToString();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)Localize("ErrorMsg1");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void GetPlayerLinkTypeAll(string SelectedItem = "All")
        {
            try
            {

                List<PlayerLinkType> playerLinkTypes = new List<PlayerLinkType>();
                DataSet dataSet = _dal.GetAllPlayerLinkType();
                if (dataSet != null && dataSet.Tables.Count >= 1)
                {
                    playerLinkTypes = ConversionHelper.ConvertDataTableToList<PlayerLinkType>(dataSet.Tables[0]);
                }
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), SelectedItem))
                {
                    case ActiveFilter.Active:
                        playerLinkTypes = playerLinkTypes.Where(x => x.Active).ToList();
                        break;

                    case ActiveFilter.Inactive:
                        playerLinkTypes = playerLinkTypes.Where(x => !x.Active).ToList();
                        break;
                }
                lstLinkInvntry.DataSource = playerLinkTypes.OrderBy(od => od.Name).ToList();
                lstLinkInvntry.DataTextField = "Name";
                lstLinkInvntry.DataValueField = "ID";
                lstLinkInvntry.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem list in lstLinkInvntry.Items)
                {
                    list.Attributes.Add("title", list.Text);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Loads the player link type details.
        /// </summary>
        /// <param name="linkId">The link identifier.</param>
        /// <param name="linkId">The link identifier.</param>
        /// <param name="linkId">The link identifier.</param>
        private void LoadPlayerLinkTypeDetails(long linkId)
        {
            try
            {
                ResetControl();
                EnableDisabeControl(true);
                if (dicListOfInactiveBuckets != null)
                {
                    dicListOfInactiveBuckets.Clear();
                }
                DataSet ds = _playerLinkDetailsAndCount = _dal.GetAllPlayerLinkType(linkId);
                txtLinkTypeName.Text = hidSelectedListName.Value = Convert.ToString(ds.Tables[0].Rows[0]["Name"].ToString());
                txtLinkTypeDescription.Text = Convert.ToString(ds.Tables[0].Rows[0]["Description"].ToString());
                chkShareHighestTier.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["ShareHighestTier"]);
                chkShareBuckets.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["ShareBuckets"]);
                chkShareBucketAward.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["ShareBucketAward"]);
                chkSharePromoOffer.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["SharePromoOffer"]);
                chkActive.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["Active"]);
                chkActive.Enabled = true;
                hidID.Value = Convert.ToString(linkId);

                lstLinkInvntry.SelectedValue = hidID.Value;

                if (string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaxCount"])))
                {
                    ChkMaxCount.Checked = false;
                    txtMaxCount.Text = string.Empty;
                    ExistingMaxCount = 0;
                    txtMaxCount.Enabled = false;
                }
                else
                {
                    if (!(Convert.ToString(ds.Tables[0].Rows[0]["MaxCount"]).Equals("0")))
                    {
                        ChkMaxCount.Checked = true;
                        txtMaxCount.Text = Convert.ToString(ds.Tables[0].Rows[0]["MaxCount"]);
                        ExistingMaxCount = Convert.ToInt32(txtMaxCount.Text);
                        txtMaxCount.Enabled = true;
                    }
                }

                pnlLinkTypeDetail.Visible = true;
                pnlLinkTypeDetail.AddCssClass("active");
                pnlLinkTypeMax.Visible = false;
                pnlLinkTypeMax.RemoveCssClass("active");

                if (chkShareBuckets.Checked)
                {
                    ShareBucketIsChecked();
                    //Get Previous Assigned BucketType With Current LinkID
                    List<PlayerBucketViews> lstShrdBucket = ConversionHelper.ConvertDataTableToList<PlayerBucketViews>(ds.Tables[1]);
                    if (_bucketViewCollection == null)
                    {
                        GetAllBukcetViews();
                    }
                    if (_bucketViewCollection != null && _bucketViewCollection.Count > 0)
                    {
                        lstShrdBucket.ForEach(b =>
                        {
                            // ?. will prevent the code from throwing a null-reference exception and will return null when a point with Id  does not exist
                            b.BucketViewName = string.IsNullOrEmpty(_bucketViewCollection.SingleOrDefault(obj => obj.Id == b.BucketViewID)?.DisplayName) ? GetInactiveBucketName(b.BucketViewID) :
                                                _bucketViewCollection.SingleOrDefault(obj => obj.Id == b.BucketViewID)?.DisplayName;
                        });
                    }

                    lstBucketTypeShared.DataSource = lstShrdBucket;
                    lstBucketTypeShared.DataTextField = "BucketViewName";
                    lstBucketTypeShared.DataValueField = "BucketViewID";
                    lstBucketTypeShared.DataBind();

                    SharePromoAward_Visibilty();

                    //Tooltip for all items of listbox
                    foreach (ListItem list in lstBucketTypeShared.Items)
                    {
                        list.Attributes.Add("title", list.Text);
                        if (dicListOfInactiveBuckets != null && dicListOfInactiveBuckets.ContainsKey(Convert.ToInt32(list.Value)))
                        {
                            list.Attributes["style"] = "color:red;";
                        }
                    }
                }
                //Get Un-Assigned BucketType With Current LinkID

                lstBucketTypeNotShared.DataSource = GetAllBukcetViews();
                lstBucketTypeNotShared.DataTextField = "BucketViewName";
                lstBucketTypeNotShared.DataValueField = "BucketViewId";
                lstBucketTypeNotShared.DataBind();

                SharePromoAward_Visibilty();

                //Tooltip for all items of listbox
                foreach (ListItem list in lstBucketTypeNotShared.Items)
                {
                    list.Attributes.Add("title", list.Text);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private string GetInactiveBucketName(int bucketViewID)
        {
            if (dicListOfInactiveBuckets == null)
            {
                dicListOfInactiveBuckets = new Dictionary<int, string>();
            }
            string bucketName = string.Empty;
            if (_AllBucketViewCollection == null || _AllBucketViewCollection.Count.Equals(0))
            {
                _AllBucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews();
            }
            bucketName = _AllBucketViewCollection.SingleOrDefault(obj => obj.Id == bucketViewID)?.DisplayName;
            dicListOfInactiveBuckets.Add(bucketViewID, bucketName);
            return bucketName;
        }

        private void LoadPlayerLinkTypeCount(long linkId)
        {
            try
            {
                bool showbuttons = false;
                dvShareHighestTierCount.Visible = false;
                dvShareBucketAwardCount.Visible = false;
                dvSharePromoOfferCount.Visible = false;
                if (dicListOfInactiveBuckets != null)
                {
                    dicListOfInactiveBuckets.Clear();
                }
                EnableDisabeControl(true);
                DataSet ds = _playerLinkDetailsAndCount = _dal.GetAllPlayerLinkType(linkId);
                PlayerLinkType playerLinkType = ConversionHelper.ConvertDataTableToList<PlayerLinkType>(ds.Tables[0]).SingleOrDefault();

                if (!playerLinkType.ShareDiscretionaryComp && !playerLinkType.ShareHighestTier && !playerLinkType.ShareBucketAward && !playerLinkType.SharePromoOffer)
                    dvBusinessRule.Visible = false;

                if (playerLinkType.ShareHighestTier)
                {
                    //  rngTierMaxVlue.MaximumValue = (ChkMaxCount.Checked) ? txtMaxCount.Text : MaxCount;
                    // rngTierMaxVlue.ErrorMessage = Localize("ValidateMsg_Count") + rngTierMaxVlue.MaximumValue;
                    dvShareHighestTierCount.Visible = true;
                    txtShareHighestTierCount.Attributes["max"] = (ChkMaxCount.Checked) ? txtMaxCount.Text : MaxCount;
                    txtShareHighestTierCount.Text = playerLinkType.ShareHighestTierCount.ToString();
                    showbuttons = true;
                    dvBusinessRule.Visible = true;
                }
                if (playerLinkType.ShareBucketAward)
                {
                    //rngBucketAwardMaxValue.MaximumValue = (ChkMaxCount.Checked) ? txtMaxCount.Text : MaxCount;
                    //rngBucketAwardMaxValue.ErrorMessage = Localize("ValidateMsg_Count") + rngBucketAwardMaxValue.MaximumValue;
                    dvShareBucketAwardCount.Visible = true;
                    txtShareBucketAwardCount.Attributes["max"] = (ChkMaxCount.Checked) ? txtMaxCount.Text : MaxCount;
                    txtShareBucketAwardCount.Text = playerLinkType.ShareBucketAwardCount.ToString();
                    showbuttons = true;
                    dvBusinessRule.Visible = true;
                }
                if (playerLinkType.SharePromoOffer)
                {
                    //rngPromoOfferMaxValue.MaximumValue = (ChkMaxCount.Checked) ? txtMaxCount.Text : MaxCount;
                    //rngPromoOfferMaxValue.ErrorMessage = Localize("ValidateMsg_Count") + rngPromoOfferMaxValue.MaximumValue;
                    dvSharePromoOfferCount.Visible = true;
                    txtSharePromoOfferCount.Attributes["max"] = (ChkMaxCount.Checked) ? txtMaxCount.Text : MaxCount;
                    txtSharePromoOfferCount.Text = playerLinkType.SharePromoOfferCount.ToString();
                    showbuttons = true;
                    dvBusinessRule.Visible = true;
                }

                List<PlayerBucketViews> lstShrdBucket = new List<PlayerBucketViews>();

                if (ds.Tables[1].Rows.Count > 0)
                {
                    showbuttons = true;

                    lstShrdBucket = ConversionHelper.ConvertDataTableToList<PlayerBucketViews>(ds.Tables[1]);

                    if (_bucketViewCollection == null)
                    {
                        GetAllBukcetViews();
                    }
                    if (_bucketViewCollection != null && _bucketViewCollection.Count > 0)
                    {
                        lstShrdBucket.ForEach(bv =>
                        {
                            // ?. will prevent the code from throwing a null-reference exception and will return null when a point with Id  does not exist
                            bv.BucketViewName = string.IsNullOrEmpty(_bucketViewCollection.SingleOrDefault(obj => obj.Id == bv.BucketViewID)?.DisplayName) ? GetInactiveBucketName(bv.BucketViewID) :
                                                _bucketViewCollection.SingleOrDefault(obj => obj.Id == bv.BucketViewID)?.DisplayName;
                            bv.MaxCount = (ChkMaxCount.Checked) ? Convert.ToInt32(txtMaxCount.Text) : 255;
                        });
                    }
                }
                grdBusinessRuleBucket.DataSource = lstShrdBucket.OrderBy(x => x.BucketViewName).ToList();
                grdBusinessRuleBucket.DataBind();

                if (lstBucketTypeShared.Items.Count > 0)
                    dvRuleBucket.Attributes.Add("class", "form-group scroll-y");

                if (lstBucketTypeShared.Items.Count <= 0)
                    dvRuleBucket.Attributes.Remove("class");

                //To make inactive bucket red and disable textbox for them.
                foreach (GridViewRow gridViewRow in grdBusinessRuleBucket.Rows)
                {
                    if (gridViewRow.RowType == DataControlRowType.DataRow)
                    {
                        var hdnId = (HiddenField)gridViewRow.FindControl("hdnId");

                        if (dicListOfInactiveBuckets != null && dicListOfInactiveBuckets.ContainsKey(Convert.ToInt32(hdnId.Value)))
                        {
                            gridViewRow.Attributes["style"] = "color:red;";
                            (gridViewRow.FindControl("txtBucketTypeCount") as TextBox).Enabled = false;
                        }
                    }
                }

                btnUpdatePlayerLinkMaximum.Visible = showbuttons;
                lblUpdateMessage.Text = !showbuttons ? Localize("ErrorMsgNextTab") : "";
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void SaveAndUpdateManagePlayerLink()
        {
            try
            {
                var playerLinkType = new PlayerLinkType
                {
                    Name = txtLinkTypeName.Text.Trim(),
                    Description = txtLinkTypeDescription.Text.Trim(),
                    Active = chkActive.Checked,
                    ShareHighestTier = chkShareHighestTier.Checked,
                    ShareBuckets = chkShareBuckets.Checked,
                    ShareBucketAward = chkShareBucketAward.Checked,
                    SharePromoOffer = chkSharePromoOffer.Checked
                };

                if (ChkMaxCount.Checked)
                    playerLinkType.MaxCount = Convert.ToInt32(txtMaxCount.Text);

                if (!string.IsNullOrEmpty(hidID.Value))
                {
                    playerLinkType.ID = Convert.ToInt64(hidID.Value);

                    if (_playerLinkDetailsAndCount == null || !_playerLinkDetailsAndCount.Tables[0].Rows[0]["ID"].Equals(playerLinkType.ID))
                    {
                        _playerLinkDetailsAndCount = _dal.GetAllPlayerLinkType(playerLinkType.ID);
                    }

                    PlayerLinkType playerLinkTypeDetail = ConversionHelper.ConvertDataTableToList<PlayerLinkType>(_playerLinkDetailsAndCount.Tables[0]).SingleOrDefault();

                    #region " Update/- Max count , Share Highestier, share DiscretionaryComp checked condition "

                    //Update case with max count checked others not
                    if (ChkMaxCount.Checked && (!chkShareHighestTier.Checked || !chkShareBucketAward.Checked || !chkSharePromoOffer.Checked))
                    {
                        if (!chkShareHighestTier.Checked)
                        {
                            playerLinkType.ShareHighestTierCount = 0;
                        }
                        if (!chkShareBucketAward.Checked)
                        {
                            playerLinkType.ShareBucketAwardCount = 0;
                        }
                        if (!chkSharePromoOffer.Checked)
                        {
                            playerLinkType.SharePromoOfferCount = 0;
                        }
                    }
                    //Update case with max count not checked
                    if (!ChkMaxCount.Checked && (chkShareHighestTier.Checked || chkShareBucketAward.Checked || chkSharePromoOffer.Checked))
                    {
                        if (!playerLinkType.MaxCount.Equals(ExistingMaxCount))
                        {
                            if (chkShareHighestTier.Checked)
                            {
                                playerLinkType.ShareHighestTierCount = playerLinkType.MaxCount;
                            }

                            if (chkShareBucketAward.Checked)
                            {
                                playerLinkType.ShareBucketAwardCount = playerLinkType.MaxCount;
                            }
                            if (chkSharePromoOffer.Checked)
                            {
                                playerLinkType.SharePromoOfferCount = playerLinkType.MaxCount;
                            }
                        }
                        else if (playerLinkType.MaxCount.Equals(ExistingMaxCount))
                        {
                            if (chkShareHighestTier.Checked && playerLinkTypeDetail.ShareHighestTier)
                            {
                                playerLinkType.ShareHighestTierCount = playerLinkTypeDetail.ShareHighestTierCount;
                            }

                            if (chkShareBucketAward.Checked && playerLinkTypeDetail.ShareBucketAward)
                            {
                                playerLinkType.ShareBucketAwardCount = playerLinkTypeDetail.ShareBucketAwardCount;
                            }

                            if (chkSharePromoOffer.Checked && playerLinkTypeDetail.SharePromoOffer)
                            {
                                playerLinkType.ShareBucketAwardCount = playerLinkTypeDetail.SharePromoOfferCount;
                            }
                        }
                    }
                    //Update case when all checked
                    if (ChkMaxCount.Checked && (chkShareHighestTier.Checked || chkShareBucketAward.Checked || chkSharePromoOffer.Checked))
                    {
                        if (!playerLinkType.MaxCount.Equals(ExistingMaxCount))
                        {
                            if (chkShareHighestTier.Checked && playerLinkTypeDetail.ShareHighestTier)
                            {
                                if (playerLinkTypeDetail.ShareHighestTierCount >= playerLinkType.MaxCount || playerLinkTypeDetail.ShareHighestTierCount.Equals(0))
                                {
                                    playerLinkType.ShareHighestTierCount = playerLinkType.MaxCount;
                                }
                                else
                                {
                                    playerLinkType.ShareHighestTierCount = playerLinkTypeDetail.ShareHighestTierCount;
                                }
                            }
                            if (chkShareBucketAward.Checked && playerLinkTypeDetail.ShareBucketAward)
                            {
                                if (playerLinkTypeDetail.ShareBucketAwardCount >= playerLinkType.MaxCount || playerLinkTypeDetail.ShareBucketAwardCount.Equals(0))
                                {
                                    playerLinkType.ShareBucketAwardCount = playerLinkType.MaxCount;
                                }
                                else
                                {
                                    playerLinkType.ShareBucketAwardCount = playerLinkTypeDetail.ShareBucketAwardCount;
                                }
                            }
                            if (chkSharePromoOffer.Checked && playerLinkTypeDetail.SharePromoOffer)
                            {
                                if (playerLinkTypeDetail.SharePromoOfferCount >= playerLinkType.MaxCount || playerLinkTypeDetail.SharePromoOfferCount.Equals(0))
                                {
                                    playerLinkType.SharePromoOfferCount = playerLinkType.MaxCount;
                                }
                                else
                                {
                                    playerLinkType.SharePromoOfferCount = playerLinkTypeDetail.SharePromoOfferCount;
                                }
                            }
                        }
                        else if (playerLinkType.MaxCount.Equals(ExistingMaxCount))
                        {
                            if (chkShareHighestTier.Checked && playerLinkTypeDetail.ShareHighestTier)
                            {
                                playerLinkType.ShareHighestTierCount = playerLinkTypeDetail.ShareHighestTierCount;
                            }
                            else
                            {
                                playerLinkType.ShareHighestTierCount = playerLinkType.MaxCount;
                            }

                            if (chkShareBucketAward.Checked && playerLinkTypeDetail.ShareBucketAward)
                            {
                                playerLinkType.ShareBucketAwardCount = playerLinkTypeDetail.ShareBucketAwardCount;
                            }
                            else
                            {
                                playerLinkType.ShareBucketAwardCount = playerLinkType.MaxCount;
                            }

                            if (chkSharePromoOffer.Checked && playerLinkTypeDetail.SharePromoOffer)
                            {
                                playerLinkType.SharePromoOfferCount = playerLinkTypeDetail.SharePromoOfferCount;
                            }
                            else if(chkSharePromoOffer.Checked)
                            {
                                playerLinkType.SharePromoOfferCount = playerLinkType.MaxCount;
                            }
                        }
                    }

                    #endregion " Update/- Max count , Share Highestier, share DiscretionaryComp checked condition "
                }
                else if (string.IsNullOrEmpty(hidID.Value))
                {
                    playerLinkType.ID = -1;
                    if (ChkMaxCount.Checked)
                        ExistingMaxCount = Convert.ToInt32(txtMaxCount.Text);

                    #region " Insert/- Max count , Share Highestier, share DiscretionaryComp checked condition "

                    //Insert when max count not checked others checked
                    if (!ChkMaxCount.Checked && (chkShareHighestTier.Checked || chkShareBucketAward.Checked || chkSharePromoOffer.Checked))
                    {
                        if (chkShareHighestTier.Checked)
                        {
                            playerLinkType.ShareHighestTierCount = 0;
                        }

                        if (chkShareBucketAward.Checked)
                        {
                            playerLinkType.ShareBucketAwardCount = 0;
                        }

                        if (chkSharePromoOffer.Checked)
                        {
                            playerLinkType.SharePromoOfferCount = 0;
                        }
                    }

                    //Insert when max count checked others checked
                    if (ChkMaxCount.Checked && (chkShareHighestTier.Checked || chkShareBucketAward.Checked || chkSharePromoOffer.Checked))
                    {
                        if (chkShareHighestTier.Checked)
                        {
                            playerLinkType.ShareHighestTierCount = playerLinkType.MaxCount;
                        }

                        if (chkShareBucketAward.Checked)
                        {
                            playerLinkType.ShareBucketAwardCount = playerLinkType.MaxCount;
                        }
                        if (chkSharePromoOffer.Checked)
                        {
                            playerLinkType.SharePromoOfferCount = playerLinkType.MaxCount;
                        }
                    }

                    #endregion " Insert/- Max count , Share Highestier, share DiscretionaryComp checked condition "
                }

                DataTable bucketViewList = new DataTable();
                List<PlayerBucketViews> lstBckts = new List<PlayerBucketViews>();
                if (chkShareBuckets.Checked)
                {
                    List<PlayerBucketViews> lstShrdBucket = new List<PlayerBucketViews>();
                    if (_playerLinkDetailsAndCount == null || !_playerLinkDetailsAndCount.Tables[0].Rows[0]["ID"].Equals(playerLinkType.ID))
                    {
                        _playerLinkDetailsAndCount = _dal.GetAllPlayerLinkType(playerLinkType.ID);
                    }
                    if (lstShrdBucket == null || lstShrdBucket.Count == 0)
                    {
                        //Get Previous Assigned BucketType With Current LinkID
                        lstShrdBucket = ConversionHelper.ConvertDataTableToList<PlayerBucketViews>(_playerLinkDetailsAndCount.Tables[1]);
                    }

                    foreach (ListItem item in lstBucketTypeShared.Items)
                    {
                        PlayerBucketViews bucketViews = new PlayerBucketViews
                        {
                            BucketViewID = Convert.ToInt32(item.Value)
                        };

                        if (ChkMaxCount.Checked)
                        {
                            if (!playerLinkType.MaxCount.Equals(ExistingMaxCount))
                            {
                                int existCntVl = lstShrdBucket.Exists(x => x.BucketViewID == Convert.ToInt32(item.Value)) ?
                                                    lstShrdBucket.SingleOrDefault(x => x.BucketViewID == Convert.ToInt32(item.Value)).Count : playerLinkType.MaxCount;
                                if (existCntVl >= playerLinkType.MaxCount)
                                {
                                    bucketViews.Count = playerLinkType.MaxCount;
                                }
                                else
                                {
                                    bucketViews.Count = lstShrdBucket.Exists(x => x.BucketViewID == Convert.ToInt32(item.Value)) ?
                                                    lstShrdBucket.SingleOrDefault(x => x.BucketViewID == Convert.ToInt32(item.Value)).Count : playerLinkType.MaxCount;
                                }
                            }
                            if (playerLinkType.MaxCount.Equals(ExistingMaxCount))
                            {
                                bucketViews.Count = lstShrdBucket.Exists(x => x.BucketViewID == Convert.ToInt32(item.Value)) ?
                                                    lstShrdBucket.SingleOrDefault(x => x.BucketViewID == Convert.ToInt32(item.Value)).Count : playerLinkType.MaxCount;
                            }
                        }
                        else
                        {
                            if (playerLinkType.ID.Equals(-1))
                            {
                                bucketViews.Count = 0;
                            }
                            else
                            {
                                if (!playerLinkType.MaxCount.Equals(ExistingMaxCount))
                                {
                                    bucketViews.Count = 0;
                                }
                                else
                                {
                                    bucketViews.Count = lstShrdBucket.Exists(x => x.BucketViewID == Convert.ToInt32(item.Value)) ?
                                                        lstShrdBucket.SingleOrDefault(x => x.BucketViewID == Convert.ToInt32(item.Value)).Count : 0;
                                }
                            }
                        }
                        lstBckts.Add(bucketViews);
                    }
                    bucketViewList = ConversionHelper.ToDataTable(lstBckts);
                    DataColumnCollection columnCollection = bucketViewList.Columns;
                    if (columnCollection.Contains("BucketViewName") || columnCollection.Contains("MaxCount"))
                    {
                        columnCollection.Remove("BucketViewName");
                        columnCollection.Remove("MaxCount");
                    }
                }
                else
                {
                    bucketViewList = ConversionHelper.ToDataTable(lstBckts);
                    DataColumnCollection columnCollection = bucketViewList.Columns;
                    if (columnCollection.Contains("BucketViewName") || columnCollection.Contains("MaxCount"))
                    {
                        columnCollection.Remove("BucketViewName");
                        columnCollection.Remove("MaxCount");
                    }
                }

                string linkTypeId;
                long result = _dal.PlayerLinkTypeBucket_InsAndUpdate(playerLinkType, bucketViewList, SessionUserId, Convert.ToInt32(hidMenuID.Value), out linkTypeId);

                if (result.Equals(-1))
                {
                    GetPlayerLinkTypeAll();
                    LoadPlayerLinkTypeDetails(Convert.ToInt32(linkTypeId));
                    hidID.Value = linkTypeId;
                    ddlStatus.SelectedValue = "All";
                    lstLinkInvntry.SelectedValue = linkTypeId;
                    lblMessage.Text = Localize("SuccessMsg");
                    lblMessage.ForeColor = System.Drawing.Color.Green;

                    //Open Next Tab To Define Max Count
                    if ((chkShareHighestTier.Checked || chkShareBuckets.Checked) && chkActive.Checked)
                    {
                        lnkManageLinkType.CssClass = "nav-link";
                        lnkManageLinkTypeMax.CssClass = "nav-link active";
                        pnlLinkTypeMax.Visible = true;
                        pnlLinkTypeMax.AddCssClass("active");
                        pnlLinkTypeDetail.Visible = false;
                        pnlLinkTypeDetail.RemoveCssClass("active");
                        pnlCommand.Visible = false;
                        pnlCommand1.Visible = true;
                        LoadPlayerLinkTypeCount(Convert.ToInt64(linkTypeId));
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(linkTypeId))
                        lblMessage.Text = linkTypeId;
                    else
                        lblMessage.Text = Localize("ErrorMsg");

                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private bool ValidLinkCategory()
        {
            if (FormValidator.IsRequired(txtLinkTypeName, lblMessage, Localize("ValidateLinkName")))
                return false;

            if (ChkMaxCount.Checked)
            {
                if (FormValidator.IsRequired(txtMaxCount, lblMessage, Localize("ValidateMaxCount")))
                    return false;
            }
            if (chkShareBuckets.Checked && lstBucketTypeShared.Items.Count == 0)
            {
                lblMessage.Text = Localize("ValidateMsg_Bucket");
                return false;
            }
            if (!ValidateDuplicateLinkTypeName())
            {
                lblMessage.Text = Localize("DuplicateLinkTypeName");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Clear Controls after save or pressing cancel button
        /// </summary>
        private void ResetControl()
        {
            chkActive.Checked = true;
            chkActive.Enabled = false;
            txtShareHighestTierCount.Text = string.Empty;
            txtShareBucketAwardCount.Text = string.Empty;
            txtSharePromoOfferCount.Text = string.Empty;
            txtLinkTypeName.Text = string.Empty;
            txtLinkTypeDescription.Text = string.Empty;
            txtFilter.Text = string.Empty;
            txtFilterBucketTypeNotShared.Text = string.Empty;
            txtFilterBucketTypeShared.Text = string.Empty;
            chkShareBuckets.Checked = false;
            chkShareHighestTier.Checked = false;
            lstBucketTypeShared.Items.Clear();
            lstBucketTypeNotShared.Items.Clear();
            lblMessage.Text = string.Empty;
            lblUpdateMessage.Text = string.Empty;
            ChkMaxCount.Checked = false;
            txtMaxCount.Enabled = ChkMaxCount.Checked;
            txtMaxCount.Text = string.Empty;
            hidID.Value = string.Empty;
            hidSelectedListName.Value = string.Empty;
            chkSharePromoOffer.Checked = false;
            chkShareBucketAward.Checked = false;
            chkShareBucketAward.Enabled = false;
        }

        /// <summary>
        /// Enable / Disable Controls
        /// </summary>
        /// <param name="value"></param>
        private void EnableDisabeControl(bool value)
        {
            btnSave.Visible = value;
            btnCancel.Visible = value;
            txtLinkTypeName.Enabled = value;
            txtLinkTypeDescription.Enabled = value;
            chkShareBuckets.Enabled = value;
            chkShareHighestTier.Enabled = value;
            txtFilterBucketTypeNotShared.Enabled = value;
            txtFilterBucketTypeShared.Enabled = value;
            lstBucketTypeShared.Enabled = value;
            lstBucketTypeNotShared.Enabled = value;
            ChkMaxCount.Enabled = value;
            chkShareBucketAward.Enabled = value;
            ShareBucketIsChecked();
        }

        private List<BucketViewPermission> GetAllBukcetViews()
        {
            var bucketViews = new List<BucketViewPermission>();
            try
            {
                if (_bucketViewCollection == null)
                {
                    var bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()?.Where(b =>
                        b.IsActive && (!b.PrimaryBucketViewId.HasValue || b.PrimaryBucketViewId == 0)).ToList();

                    //Remove seeded buckets from buckets
                    bucketViewCollection?.RemoveAll(x => x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture));

                    // getting consolidate and default bucket view, bucket having active and not started
                    if (bucketViewCollection != null)
                    {
                        bucketViewCollection = _bucketViewCollection = ValidateBucketViews(bucketViewCollection);
                    }
                }

                List<EBBucketViewInfo> bucketViewList = _bucketViewCollection;

                if (bucketViewList != null && bucketViewList.Count > 0)
                {
                    bucketViewList.ForEach(b =>
                    {
                        bucketViews.Add(new BucketViewPermission()
                        {
                            BucketViewId = b.Id,
                            BucketViewName = b.DisplayName
                        });
                    });
                }
                //Remove Items from first list
                if (chkShareBuckets.Checked && lstBucketTypeShared.Items.Count > 0)
                {
                    foreach (ListItem item in lstBucketTypeShared.Items)
                    {
                        bucketViews.RemoveAll(x => x.BucketViewId == Convert.ToInt32(item.Value));
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = Localize("BucketNotFound");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return bucketViews.OrderBy(x => x.BucketViewName).ToList();
        }

        private void ShareBucketIsChecked()
        {
            btnAssignBucketType.Enabled = chkShareBuckets.Checked;
            btnDeAssignBucketType.Enabled = chkShareBuckets.Checked;
            btnAssignAllBucketType.Enabled = chkShareBuckets.Checked;
            btnDeAssignAllBucketType.Enabled = chkShareBuckets.Checked;
            if (chkShareBuckets.Checked)
            {
                btnAssignBucketType.RemoveCssClass("disabled");
                btnDeAssignBucketType.RemoveCssClass("disabled");
                btnAssignAllBucketType.RemoveCssClass("disabled");
                btnDeAssignAllBucketType.RemoveCssClass("disabled");
            }
            else
            {
                btnAssignBucketType.AddCssClass("disabled btn h-auto w-auto");
                btnDeAssignBucketType.AddCssClass("disabled btn h-auto w-auto");
                btnAssignAllBucketType.AddCssClass("disabled btn h-auto w-auto");
                btnDeAssignAllBucketType.AddCssClass("disabled btn h-auto w-auto");
                if (lstBucketTypeShared.Items.Count > 0)
                {
                    lstBucketTypeShared.Items.Clear();
                    lstBucketTypeNotShared.DataSource = GetAllBukcetViews();
                    lstBucketTypeNotShared.DataTextField = "BucketViewName";
                    lstBucketTypeNotShared.DataValueField = "BucketViewId";
                    lstBucketTypeNotShared.DataBind();

                    //Tooltip for all items of listbox
                    foreach (ListItem list in lstBucketTypeNotShared.Items)
                    {
                        list.Attributes.Add("title", list.Text);
                    }
                }
            }
        }

        private bool ValidateDuplicateLinkTypeName()
        {
            bool result = true;
            try
            {
                List<PlayerLinkType> playerLinkTypes = new List<PlayerLinkType>();
                DataSet dataSet = _dal.GetAllPlayerLinkType();
                if (dataSet != null && dataSet.Tables.Count >= 1)
                {
                    playerLinkTypes = ConversionHelper.ConvertDataTableToList<PlayerLinkType>(dataSet.Tables[0]);
                }
                playerLinkTypes = playerLinkTypes.Where(x => x.Active && x.Name.Equals(txtLinkTypeName.Text.Trim())).ToList();

                if (!string.IsNullOrEmpty(hidID.Value))
                {
                    playerLinkTypes = playerLinkTypes.Where(x => x.ID != Convert.ToInt64(hidID.Value)).ToList();
                }

                if (playerLinkTypes.Count > 0)
                {
                    result = false;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return result;
        }

        #endregion " All Private Functions "

        #region " Get Bucket View With Condition "

        private List<EBBucketViewInfo> ValidateBucketViews(List<EBBucketViewInfo> bucketViewsList)
        {
            // Get all consolidatedbucketviews
            // Get all Defaultbucketviews who not part of any consolidated bucket view
            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            List<EBBucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            Dictionary<int, bool> dictBucketSettingExclusive = new Dictionary<int, bool>(); // bucket and isExlusiveBucket
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            buckets.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
                if (!dictBucketSettingExclusive.ContainsKey(bkt.ID))
                {
                    dictBucketSettingExclusive.Add(bkt.ID, bkt.IsExclusiveBucket);
                }
            });

            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            //Remove Exclusive Buckets from bucket view
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketSettingExclusive[y.Id])).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }

            var bucketStatuses = new[] { BucketStatus.NotStarted, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        #endregion " Get Bucket View With Condition "

        #region " Warning Popup "

        private void IsMaxCountReadyToChange()
        {
            if (!string.IsNullOrEmpty(hidID.Value) && ChkMaxCount.Checked && (chkShareHighestTier.Checked || chkShareBuckets.Checked))
            {
                if (!ExistingMaxCount.Equals(Convert.ToInt32(txtMaxCount.Text)))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowMaxCountPopup", "ShowMaxCountPopup()", true);                   
                    IsMaxCountReady = false;
                }
            }
        }

        protected void btnCancelYes_Click(object sender, EventArgs e)
        {
            IsMaxCountReady = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HideMaxCountPopup", "HideMaxCountPopup()", true);            
            SaveAndUpdateManagePlayerLink();
        }

        protected void btnCancelNo_Click(object sender, EventArgs e)
        {
            IsMaxCountReady = true;
            ChkMaxCount.Checked = true;
            txtMaxCount.Text = ExistingMaxCount.ToString();
            txtMaxCount.Enabled = ChkMaxCount.Checked;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HideMaxCountPopup", "HideMaxCountPopup()", true);            
        }

        protected void btnDlgCanclYs_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HideConfirmShareBckts", "HideConfirmShareBckts()", true);            
            ShareBucketIsChecked();
        }

        protected void btnDlgCanclNo_Click(object sender, EventArgs e)
        {
            chkShareBuckets.Checked = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HideConfirmShareBckts", "HideConfirmShareBckts()", true);
        }

        #endregion " Warning Popup "
    }
}