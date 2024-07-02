using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardPrizeDetail : BasePage
    {
        #region Variables, Properties & Objects
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        readonly AwardsPrizeDetailDAL _dal = new AwardsPrizeDetailDAL();
        private const string MUST_DROP_SHIP = "Must Drop Ship";
        public long PrizeID
        {
            get { return (ViewState["PrizeID"] != null) ? Convert.ToInt64(ViewState["PrizeID"]) : 0; }
            set { ViewState["PrizeID"] = value; }
        }

        private List<EbBucketViewInfo> _bucketViewCollection
        {
            get
            {
                return (ViewState["BucketsViews"] != null)
                    ? (List<EbBucketViewInfo>)ViewState["BucketsViews"]
                    : null;
            }
            set
            {
                ViewState["BucketsViews"] = value;
            }
        }
        private List<PrizeDetailEntity> prizeDetailStore
        {
            get => (ViewState["PrizeDetailStore"] != null) ? (List<PrizeDetailEntity>)ViewState["PrizeDetailStore"] : new List<PrizeDetailEntity>();
            set => ViewState["PrizeDetailStore"] = value;
        }
        private const int Skip = 0;
        private long OnHandInventory
        {
            get => (ViewState["OnHandInventory"] != null) ? (long)ViewState["OnHandInventory"] : 0;
            set => ViewState["OnHandInventory"] = value;
        }

        private bool OnHand
        {
            get => (ViewState["OnHand"] != null) ? (bool)ViewState["OnHand"] : false;
            set => ViewState["OnHand"] = value;
        }

        #endregion

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                objGetSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                    objGetSessionInfo = (SessionInfo)Session["UserSessionData"];

                if (Session["GROUPPERMISSIONS"] != null)
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                if (objGroupPermission.MANAGEPRIZES == false)
                {
                    string Msg = Localize("NOT_AUTHORIZED");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("AWARD_PRIZE_DETAIL"), "PumaMessage('" + Msg + "', '" + Localize("AWARD_PRIZE_DETAIL") + "');", true);
                    return;
                }


                if (this.ValidatePageOnInitialization("MANAGEPRIZES", "MANAGE PRIZES", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {


                    if (objGroupPermission.PRIZEDETAILDEFINITION == false)
                    {
                        btnDefinePrize.Visible = false;
                        pnlDefinition.Visible = false;
                        pnlUpload.Visible = true;
                    }

                    if (objGroupPermission.AWA_PRIZEDETAILIMPORT == false)
                        btnUploadCSV.Visible = false;

                    PreventDoubleClick();
                    if (!IsPostBack)
                    {

                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        SetFirstActiveTab();
                        ResetControls(true, true);
                        SearchPrizeDetails();
                        BindBucketView();
                        BindFulfillmentType();
                        BindPrizeType();
                        Session["UploadDetail"] = new UploadDetail { IsReady = false };
                    }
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


        #endregion Page Events



        private void ResetControls(bool isEnable, bool isNew = false)
        {
            if (isNew)
            {
                txtFilter.Text = string.Empty;
                txtPrizeName.Text = string.Empty;
                txtPrizeDesc.Text = string.Empty;
                txtInventory.Text = string.Empty;
                chkNoLimit.Checked = !isEnable;

                ddlPrizeType.SelectedIndex = -1;
                ddlFullfilmentType.SelectedIndex = -1;
                txtDropShipInventory.Text = string.Empty;
                chkDropShipNoLimit.Checked = !isEnable;

                txtMaxRedeemPerEvent.Text = string.Empty;
                txtPrizeValue.Text = string.Empty;
                txtMaxSplit.Text = string.Empty;
                chkMaySplit.Checked = !isEnable;

                txtExternalItemId.Text = string.Empty;
                txtRequiredCost.Text = string.Empty;
                ddlBucketType.SelectedIndex = -1;
                chkMayReturn.Checked = !isEnable;

                txtActualCost.Text = string.Empty;
                ddlFrmBucketType.SelectedIndex = -1;
                chkPinValidate.Checked = !isEnable;

                lblMessage.Text = string.Empty;
                hidID.Value = "-1";
                btnSave.Enabled = isEnable;
                btnCancel.Enabled = isEnable;
                pnlDefinition.Enabled = isEnable;
                pnlUpload.Enabled = isEnable;
               
            }
            else
            {
                lblMessage.Text = string.Empty;
                pnlDefinition.Enabled = isEnable;
                pnlUpload.Enabled = isEnable;
                btnSave.Enabled = isEnable;
                btnCancel.Enabled = isEnable;
                
            }
            btnPrintPdf.Enabled = true;
            PrizeID = 0;
        }
        /// <summary>
        /// Method can prevent double click of save & update
        /// </summary>
        private void PreventDoubleClick()
        {
            btnSave.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        }

        private void ShowAlertMessage(string msg, string header)
        {
            lblAlertMessage.Text = msg;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertPopup", "ShowDelAlert('" + header + "')", true);
            UpdateAlertModelPopup.Update();
        }

        private void ShowConfirmationPopup(string msg, string header)
        {
            lblConfirmation.Text = msg;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertPopup", "ShowConfirmDelete('" + header + "')", true);
            updPrizeDel.Update();
        }




        #region Upload Engine - WebService
        [System.Web.Services.WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static object GetUploadStatus()
        {
            //Get the length of the file on disk and divide that by the length of the stream
            UploadDetail info = (UploadDetail)HttpContext.Current.Session["UploadDetail"];
            if (info != null && info.IsReady)
            {
                int soFar = info.UploadedLength;
                int total = info.ContentLength;
                int percentComplete = (int)Math.Ceiling((double)soFar / (double)total * 100);
                string message = "Uploading.....";
                string fileName = string.Format("{0}", info.FileName);
                string downloadBytes = string.Format("{0} of {1} Bytes", soFar, total);
                return new
                {
                    percentComplete = percentComplete,
                    message = message,
                    fileName = fileName,
                    downloadBytes = downloadBytes
                };
            }
            //Not ready yet
            return null;
        }
        #endregion

        #region Private Methods        

        private void BindBucketView()
        {
            List<EbBucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();
            _bucketViewCollection = extendedBucketViewList;

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);

                ddlBucketType.DataSource = lstValidBucketViews?.OrderBy(l => l.DisplayName);
                ddlBucketType.DataTextField = "DisplayName";
                ddlBucketType.DataValueField = "Id";
                ddlBucketType.SelectedIndex = -1;
                ddlBucketType.DataBind();
                ddlBucketType.Items.Insert(0, new ListItem("Select", "0"));

                ddlFrmBucketType.DataSource = lstValidBucketViews?.OrderBy(l => l.DisplayName);
                ddlFrmBucketType.DataTextField = "DisplayName";
                ddlFrmBucketType.DataValueField = "Id";
                ddlFrmBucketType.SelectedIndex = -1;
                ddlFrmBucketType.DataBind();
                ddlFrmBucketType.Items.Insert(0, new ListItem("Select", "0"));

            }
        }

        private List<EbBucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<EbBucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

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

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            //exclude Freeplay bucket
            List<int> FreePlaybucketViewList = new List<int>();
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsFreeplay)
                    {
                        FreePlaybucketViewList.Add(x.Id);
                    }
                }
            });

            foreach (int ID in FreePlaybucketViewList)
            {
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != ID).ToList();
            }
            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            Session["DefaultBucketView"] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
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
        private void SearchPrizeDetails()
        {
            try
            {
                List<PrizeDetailEntity> lstprizeDetails = new List<PrizeDetailEntity>();
                lstprizeDetails = prizeDetailStore;
                if (!prizeDetailStore.Any())
                {
                    var lstprizeDetail = GetPrizeDetails(0).Where(x => x.Active).OrderBy(x => x.Name).ToList();
                    if (lstprizeDetail != null && lstprizeDetail.Any())
                    {
                        lstprizeDetails.AddRange(new List<PrizeDetailEntity>(lstprizeDetail));
                        prizeDetailStore = lstprizeDetails;
                    }
                }

                lstOfPrizes.DataSource = lstprizeDetails.OrderBy(od => od.Name).ToList();
                lstOfPrizes.DataTextField = "Name";
                lstOfPrizes.DataValueField = "ID";
                lstOfPrizes.DataBind();

                //Tooltip for all items of listbox
                foreach (ListItem list in lstOfPrizes.Items)
                {
                    list.Attributes.Add("title", list.Text);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchPrizeDetails", "AwardPrizeDetail", ex.Message);
            }
        }

        private List<PrizeDetailEntity> GetPrizeDetails(int skip, int top = 500000)
        {

            List<PrizeDetailEntity> lstprizeDetail = new List<PrizeDetailEntity>();
            string NameFilter = string.Empty;
            if (!string.IsNullOrEmpty(txtFilter.Text))
            {
                NameFilter = txtFilter.Text;
            }

            lstprizeDetail = _dal.GetPrizeDetailList(NameFilter, skip, top, isActive: true).Where(x => x.Active).OrderBy(x => x.Name).ToList();
            return lstprizeDetail;
        }

        private void ResetPrizeDetail(Control mainControl)
        {
            foreach (Control control in mainControl.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Text = string.Empty;
                }
                if (control is CheckBox)
                {
                    ((CheckBox)control).Checked = false;
                }
                if (control is ListControl)
                {
                    ((ListControl)control).ClearSelection();
                }
            }
            hidID.Value = "-1";
            txtFilter.Text = string.Empty;
            PrizeID = 0;
            ddlBucketType.SelectedIndex = -1;
            ddlFrmBucketType.SelectedIndex = -1;
        }

        private void ToggleControlsEnabling(Control mainControl, bool status)
        {
            foreach (Control control in mainControl.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Enabled = status;
                }
                if (control is CheckBox)
                {
                    ((CheckBox)control).Enabled = status;
                }
                if (control is ListControl)
                {
                    ((ListControl)control).Enabled = status;
                }
            }
            btnPrintPdf.Enabled = true;
        }

        private void DisplayPrizeDetail(long prizeDetailId)
        {
            int skip = 0;
            int top = 100;
            
            PrizeDetailEntity prizeDetail = _dal.GetPrizeDetailList(null, skip, top, prizeDetailId)[0];
            hidID.Value = prizeDetailId.ToString();
            txtActualCost.Text = prizeDetail.ActualCost.ToString("F2");
            txtDropShipInventory.Text = (prizeDetail.DropShipNoLimit)
                ? string.Empty
                : prizeDetail.DropShipCount.ToString();
            txtExternalItemId.Text = prizeDetail.ExternalItemID;
            OnHandInventory = prizeDetail.OnHandCount;
            OnHand = prizeDetail.OnHandNoLimit;
            txtInventory.Text = (prizeDetail.OnHandNoLimit) ? string.Empty : prizeDetail.OnHandCount.ToString();
            txtMaxRedeemPerEvent.Text = prizeDetail.MaxRedeemPerEvent.ToString();
            txtMaxSplit.Text = (prizeDetail.CanSplit) ? prizeDetail.SplitCount.ToString() : string.Empty;
            txtPrizeDesc.Text = prizeDetail.Description;
            txtPrizeName.Text = prizeDetail.Name;
            txtPrizeValue.Text = prizeDetail.Value.ToString("F2");
            txtRequiredCost.Text = prizeDetail.RequiredCost.ToString("F2");

            if (ddlPrizeType.Items.FindByValue(prizeDetail.PrizeType.ToString()) != null)
            {
                ddlPrizeType.SelectedValue = prizeDetail.PrizeType.ToString();
            }
            if (ddlFullfilmentType.Items.FindByValue(prizeDetail.FulfillmentType.ToString()) != null)
            {
                ddlFullfilmentType.SelectedValue = prizeDetail.FulfillmentType.ToString();
                hideControls(ddlFullfilmentType.SelectedValue);
            }

            chkNoLimit.Checked = prizeDetail.OnHandNoLimit;
            if (prizeDetail.OnHandNoLimit)
                txtInventory.Attributes.Add("disabled", "true");
            else
                txtInventory.Attributes.Remove("disabled");

            chkDropShipNoLimit.Checked = prizeDetail.DropShipNoLimit;
            if (prizeDetail.DropShipNoLimit)
                txtDropShipInventory.Attributes.Add("disabled", "true");
            else
                txtDropShipInventory.Attributes.Remove("disabled");

            chkMaySplit.Checked = prizeDetail.CanSplit;
            if (prizeDetail.CanSplit)
                txtMaxSplit.Attributes.Remove("disabled");
            else
                txtMaxSplit.Attributes.Add("disabled", "true");

            chkMayReturn.Checked = prizeDetail.CanReturn;
            chkPinValidate.Checked = prizeDetail.PinValidate;
            ddlBucketType.SelectedValue = prizeDetail.RequiredBucketViewId.ToString();
            ddlFrmBucketType.SelectedValue = prizeDetail.ActualBucketViewId.ToString();
            lblMessage.Text = string.Empty;


        }

        private bool DisplayDMLControl()
        {
            bool isDisplay = false;
            if (objGroupPermission.PRIZEDETAILDEFINITION)
            {               
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                isDisplay = true;
            }
            else
            {
                ShowAlertMessage(Localize("NOT_AUTHORIZED_VIEW_PRIZE"), Localize("ERROR"));
            }
            return isDisplay;
        }

        private void SetFirstActiveTab()
        {
            LinkButton imgBtn;
            if (objGroupPermission.PRIZEDETAILDEFINITION)
            {
                imgBtn = btnDefinePrize;
            }
            else if (objGroupPermission.AWA_PRIZEDETAILIMPORT)
            {
                imgBtn = btnUploadCSV;
            }
            else
            {
                Response.Redirect("Error.aspx");
                return;
            }
            imgBtn.AddCssClass(" active");
        }

        private void BindPrizeType()
        {
            var source = _dal.GetPrizeTypeInfo();
            if (source != null && source.Tables.Count > 0)
            {
                ddlPrizeType.DataSource =
                    source.Tables[0].AsEnumerable().OrderBy(x => x.Field<string>("Name")).AsDataView();
                ddlPrizeType.DataTextField = "Name";
                ddlPrizeType.DataValueField = "ID";
                ddlPrizeType.DataBind();
            }
            Session["PrizeType"] = source;
        }

        private void BindFulfillmentType()
        {
            var source = _dal.GetFulfillmentTypeInfo();
            if (source != null && source.Tables.Count > 0)
            {
                ddlFullfilmentType.DataSource =
                    source.Tables[0].AsEnumerable().OrderBy(x => x.Field<string>("Name")).AsDataView();
                ddlFullfilmentType.DataTextField = "Name";
                ddlFullfilmentType.DataValueField = "ID";
                ddlFullfilmentType.DataBind();
            }
            Session["FulFillmentType"] = source;
        }

        #endregion display

        #region validation
        private bool IsRequired(TextBox textBox, string msg)
        {
            if (string.IsNullOrEmpty(textBox.Text.Trim()))
            {
                textBox.Focus();
                textBox.AddCssClass("error");
                lblMessage.Text = msg + Localize("REQUIRED");
                return true;
            }
            else
            {
                textBox.RemoveCssClass("error");
            }
            return false;
        }

        private bool IsValidLong(TextBox textBox, string msg)
        {
            long value;
            if (!Int64.TryParse(textBox.Text.Trim(), out value))
            {
                lblMessage.Text = Localize("VALUE_IN_MSG") + " " + msg + " " + Localize("IS_INVALID");
                return true;
            }
            return false;
        }

        private bool IsValidDecimal(TextBox textBox, string msg)
        {
            decimal value;
            if (!Decimal.TryParse(textBox.Text.Trim(), out value))
            {
                lblMessage.Text = Localize("VALUE_IN_MSG") + " " + msg + " " + Localize("IS_INVALID");
                return true;
            }
            return false;
        }

        private bool ValidPrizeDetail()
        {
            if (chkMaySplit.Checked)
            {
                txtMaxSplit.Attributes.Remove("disabled");
            }
            else
            {
                txtMaxSplit.Attributes.Add("disabled", "true");
            }
            if (chkNoLimit.Checked)
            {
                txtInventory.Attributes.Add("disabled", "true");
            }
            else
            {
                txtInventory.Attributes.Remove("disabled");
            }
            if (chkDropShipNoLimit.Checked)
            {
                txtDropShipInventory.Attributes.Add("disabled", "true");
            }
            else
            {
                txtDropShipInventory.Attributes.Remove("disabled");
            }
            if (IsRequired(txtPrizeName, Localize("PRIZE_NAME"))) return false;
            if (IsRequired(txtPrizeDesc, Localize("PRIZE_DES"))) return false;
            if (!chkNoLimit.Checked && txtInventory.Enabled)
            {
                if (IsRequired(txtInventory, Localize("ON_HAND_INVENTORY"))) return false;
                if (IsValidLong(txtInventory, Localize("ON_HAND_INVENTORY"))) return false;
            }
            if (!chkDropShipNoLimit.Checked && ddlFullfilmentType.SelectedItem.Value.ToString() != "2")
            {
                if (IsRequired(txtDropShipInventory, Localize("DROP_SHIP_INVENTORY"))) return false;
                if (IsValidLong(txtDropShipInventory, Localize("DROP_SHIP_INVENTORY"))) return false;
            }
            if (IsRequired(txtMaxRedeemPerEvent, Localize("MAX_REDEEM_PER_EVENT"))) return false;
            if (IsValidLong(txtMaxRedeemPerEvent, Localize("MAX_REDEEM_PER_EVENT"))) return false;
            if (Convert.ToInt64(txtMaxRedeemPerEvent.Text) <= 0)
            {
                lblMessage.Text = Localize("MAX_REDEEM_COUNT");
                return false;
            }

            if (IsRequired(txtPrizeValue, Localize("PRIZE_VALUE")) && ddlFullfilmentType.SelectedItem.Text != "O") return false;
            if (IsValidDecimal(txtPrizeValue, Localize("PRIZE_VALUE")) && !string.IsNullOrEmpty(txtPrizeValue.Text)) return false;

            if (chkMaySplit.Checked)
            {
                if (IsRequired(txtMaxSplit, Localize("MAX_SPLIT"))) return false;
                if (IsValidLong(txtMaxSplit, Localize("MAX_SPLIT"))) return false;
                if (Convert.ToInt64(txtMaxSplit.Text) <= 1)
                {
                    lblMessage.Text = Localize("MAX_SPLIT_COUNT");
                    return false;
                }
            }

            if (IsRequired(txtRequiredCost, Localize("REQ_COST"))) return false;
            if (IsValidDecimal(txtRequiredCost, Localize("REQ_COST"))) return false;
            if (IsRequired(txtActualCost, Localize("ACTUAL_COST"))) return false;
            if (IsValidDecimal(txtActualCost, Localize("ACTUAL_COST"))) return false;

            if (ddlBucketType.SelectedIndex == 0)
            {
                lblMessage.Text = Localize("SEL_REQ_COST_FRM_BUCKET");
                return false;
            }

            if (ddlFrmBucketType.SelectedIndex == 0)
            {
                lblMessage.Text = Localize("SEL_ACT_COST_FRM_BUCKET");
                return false;
            }

            return true;
        }

        #endregion validation


        #region save cancel add delete

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidPrizeDetail())
            {
                long prizeInventoryId = Convert.ToInt64(hidID.Value);
                long value;
                if (String.IsNullOrEmpty(txtPrizeValue.Text))
                    txtPrizeValue.Text = "0.00";
                var prizeInventory = new PrizeDetailEntity
                {
                    Active = true,
                    ActualBucketViewId = Convert.ToInt16(ddlFrmBucketType.SelectedValue),
                    ActualCost = Convert.ToDecimal(txtActualCost.Text),
                    CanReturn = chkMayReturn.Checked,
                    PinValidate = chkPinValidate.Checked,
                    CanSplit = chkMaySplit.Checked,
                    CreatedBy = objGetSessionInfo.LoginName,
                    CreatedDate = DateTime.Now,
                    Description = txtPrizeDesc.Text,
                    DropShipCount =
                        (!chkDropShipNoLimit.Checked && Int64.TryParse(txtDropShipInventory.Text, out value))
                            ? value
                            : 0,
                    DropShipNoLimit = chkDropShipNoLimit.Checked,
                    ExternalItemID = txtExternalItemId.Text,
                    FulfillmentType = Convert.ToInt64(ddlFullfilmentType.SelectedValue),
                    MaxRedeemPerEvent = Convert.ToInt64(txtMaxRedeemPerEvent.Text),
                    Name = txtPrizeName.Text,
                    OnHandCount = (!chkNoLimit.Checked && Int64.TryParse(txtInventory.Text, out value)) ? value : 0,
                    OnHandNoLimit = chkNoLimit.Checked,
                    PrizeType = Convert.ToInt64(ddlPrizeType.SelectedValue),
                    RequiredBucketViewId = Convert.ToInt16(ddlBucketType.SelectedValue),
                    RequiredCost = Convert.ToDecimal(txtRequiredCost.Text),
                    SplitCount = (chkMaySplit.Checked && Int64.TryParse(txtMaxSplit.Text, out value)) ? value : 0,
                    Value = Convert.ToDecimal(txtPrizeValue.Text)
                };

                long saved;
                if (prizeInventoryId == -1)
                {
                    prizeInventory.CreatedBy = objGetSessionInfo.LoginName;
                    prizeInventory.CreatedDate = DateTime.Now;
                }
                else
                {
                    prizeInventory.ID = prizeInventoryId;
                    prizeInventory.UpdatedBy = objGetSessionInfo.LoginName;
                    prizeInventory.UpdatedDate = DateTime.Now;
                }

                saved = _dal.InsertUpdatePrizeDetail(prizeInventory);

                if (saved != 0)
                {
                    if (prizeInventoryId != -1)
                    {
                        ResetControls(true, false);
                        ShowAlertMessage(Localize("PRIZE_UPDATE_MSG"), Localize("SUCCESS"));

                    }
                    else
                    {
                        ResetControls(true, false);
                        ShowAlertMessage(Localize("PRIZE_SAVE_MSG"), Localize("SUCCESS"));
                    }
                    lblMessage.ForeColor = Color.Green;
                    prizeDetailStore = null;
                    SearchPrizeDetails();
                }
                else
                {
                    ResetControls(true, false);
                    ShowAlertMessage(Localize("PRIZE_NOT_UPDATE_MSG"), Localize("ERROR"));

                }

            }
            else
            {
                lblMessage.ForeColor = Color.Red;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls(false, true);
        }

        protected void btnDeletePrizeDetail_Click(object sender, EventArgs e)
        {
            
        }

        protected void btnDeletePrize_Click(object sender, EventArgs e)
        {
            int skip = 0;
            int top = 100;
            long id;
            Int64.TryParse(hidID.Value, out id);
            if (id > 0)
            {
                PrizeDetailEntity one = _dal.GetPrizeDetailList(null, skip, top, id)[0];
                if (one == null)
                {
                    lblMessage.Text = Localize("DELETE_PRIZE_DETAIL_MSG");
                }
                else
                {
                    one.Active = false;
                    one.UpdatedBy = objGetSessionInfo.LoginName;
                    one.UpdatedDate = DateTime.Now;

                    long saved = _dal.InsertUpdatePrizeDetail(one);

                    if (saved != 0)
                    {
                        lblConfirmation.Text = string.Empty;
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ConfirmPopup", "HideConfirmDelete();", true);

                        if (saved == -1)
                        {
                            ResetControls(false, true);
                            ShowAlertMessage(Localize("PRIZE_DELETED_MSG"), Localize("SUCCESS"));
                        }
                        else
                        {
                            ResetControls(false, true);
                            ShowAlertMessage(Localize("PRIZE_NOT_DELETED_MSG"), Localize("ERROR"));
                        }
                        lblMessage.ForeColor = Color.Green;
                        prizeDetailStore = null;
                        SearchPrizeDetails();
                    }
                    else
                    {
                        ResetControls(false, true);
                        ShowAlertMessage(Localize("DELETE_PRIZE_DETAIL_MSG"), Localize("ERROR"));
                    }

                }
            }
            else
            {
                lblMessage.Text = Localize("DELETE_PRIZE_DETAIL_MSG");
            }

        }

        #endregion save cancel add delete

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            switch (imgBtn.ID)
            {
                case "btnDefinePrize":
                    pnlDefinition.Visible = true;
                    btnDefinePrize.AddCssClass("active");
                    pnlUpload.Visible = false;
                    btnUploadCSV.RemoveCssClass("active");
                    prizeDetailStore = null;
                    LinkButton1.Visible = true;                    
                    break;
                case "btnUploadCSV":
                    if (objGroupPermission.AWA_PRIZEDETAILIMPORT == false)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("AWARD_PRIZE_DETAIL"), "PumaMessage('" + Localize("NOT_AUTHORIZED") + "', '" + Localize("AWARD_PRIZE_DETAIL") + "');", true);
                        return;
                    }
                    LinkButton1.Visible = false;
                    pnlDefinition.Visible = false;
                    btnUploadCSV.AddCssClass("active");
                    pnlUpload.Visible = true;
                    ResetControls(true, true);
                    btnDefinePrize.RemoveCssClass("active");
                    break;
            }
        }
        private void hideControls(string objddlValue)
        {
            if (objddlValue == "2")
            {
                chkDropShipNoLimit.Checked = false;
                chkDropShipNoLimit.Enabled = false;
                txtDropShipInventory.Text = string.Empty;
                txtDropShipInventory.Enabled = false;
            }
            else
            {
                chkDropShipNoLimit.Enabled = true;
                txtDropShipInventory.Enabled = true;
            }

            if (chkMaySplit.Checked)
                txtMaxSplit.Attributes.Remove("disabled");
            else
                txtMaxSplit.Attributes.Add("disabled", "true");
        }

        protected void ddlFullfilmentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlFullfilmentType.SelectedItem.Text.Equals(MUST_DROP_SHIP, StringComparison.InvariantCultureIgnoreCase))
            {
                chkNoLimit.Checked = false;
                chkNoLimit.Enabled = false;
                txtInventory.Enabled = false;
                txtInventory.Text = string.Empty;
            }
            else
            {                
                chkNoLimit.Enabled = true;
                txtInventory.Enabled = true;
                chkNoLimit.Checked = OnHand;
                if (!string.IsNullOrEmpty(hidID.Value) )
                {                    
                    txtInventory.Text = OnHandInventory.ToString();
                }
                else
                {
                    chkNoLimit.Checked = false;
                    txtInventory.Text = string.Empty;
                }
            }
            hideControls(ddlFullfilmentType.SelectedItem.Value);
        }       

        protected void lstOfPrizes_SelectedIndexChanged(object sender, EventArgs e)
        {
              try
                {
                    if (objGroupPermission.PRIZEDETAILDEFINITION)
                    {

                        if (DisplayDMLControl())
                        {
                            ResetControls(true);
                            DisplayPrizeDetail(Convert.ToInt64(lstOfPrizes.SelectedValue));
                        }
                    }
                    else
                    {
                        lblMessage.Text = Localize("NOT_AUTHORIZED_VIEW_PRIZE");
                        lblMessage.ForeColor = Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
            }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            long id;
            Int64.TryParse(hidID.Value, out id);
            if (id == 0 || id < 1)
            {
                ShowAlertMessage(Localize("SELECT_PRIZE"), Localize("WARNING"));
            }
            else
            {
                ShowConfirmationPopup(Localize("CONFIRM_PRIZE_DELETE"), Localize("CONFIRMATION"));
            }
        }

        protected void btnAddPrizeDetail_Click1(object sender, EventArgs e)
        {
            if (objGroupPermission.PRIZEDETAILDEFINITION)
            {
                ResetControls(true, true);
                pnlDefinition.Visible = true;
                pnlUpload.Visible = false;
                hidID.Value = "-1";
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                txtInventory.Attributes.Remove("disabled");
                txtMaxSplit.Attributes.Add("disabled", "true");
                txtDropShipInventory.Attributes.Remove("disabled");
                lblMessage.Text = string.Empty;
                btnDefinePrize.AddCssClass("active");
                btnUploadCSV.RemoveCssClass("active");
            }
            else
            {
                lblErrMsg.Text = Localize("NOT_AUTHORIZED_VIEW_PRIZE");
            }
        }

        protected void lnkRefresh_Click(object sender, EventArgs e)
        {
            prizeDetailStore = null;
            SearchPrizeDetails();
        }
    }
}