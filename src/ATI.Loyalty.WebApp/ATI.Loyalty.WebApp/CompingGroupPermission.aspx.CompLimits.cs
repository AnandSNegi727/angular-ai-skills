using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Utitlity;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.BO.Comp;
using BUSINESS.ExtendedBucketModels;
using System.IO;
using System.Web.UI;
using System.Drawing;
using ATI.Loyalty.WebApp.Business;
using System.Reflection;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using static ATI.Loyalty.WebApp.Resources.Resource;
using ATI.Loyalty.WebApp.CommonHelper;
using OutletStatusEnum = ATI.Loyalty.Common.Shared.BucketApiEnums.OutletStatus;
using ATI.Loyalty.WebApp.Common;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Comp Limits User Interface Logic.
    /// </summary>
    /// <seealso cref="BasePage" />
    public partial class CompingGroupPermission : BasePage
    {
        public List<CompLimitsLookup> AllCompLimits
        {
            get
            {
                return (ViewState["AllCompLimits"] != null) ? (List<CompLimitsLookup>)ViewState["AllCompLimits"] : new List<CompLimitsLookup>();
            }
            set
            {
                ViewState["AllCompLimits"] = value;
            }
        }

        public List<Outlet> AllOutlets
        {
            get
            {
                return (ViewState["AllOutlets"] != null) ? (List<Outlet>)ViewState["AllOutlets"] : new List<Outlet>();
            }
            set
            {
                ViewState["AllOutlets"] = value;
            }
        }

        public ADCompLimitsList BulkCompLimits
        {
            get
            {
                return (ViewState["BulkCompLimits"] != null) ? (ADCompLimitsList)ViewState["BulkCompLimits"] : new ADCompLimitsList();
            }
            set
            {
                ViewState["BulkCompLimits"] = value;
            }
        }

        public ADCompLimits ADCompLimitsCopy
        {
            get
            {
                return (ViewState["ADCompLimitsCopy"] != null) ? (ADCompLimits)ViewState["ADCompLimitsCopy"] : null;
            }
            set
            {
                ViewState["ADCompLimitsCopy"] = value;
            }
        }

        public string ErrorList
        {
            get
            {
                return (ViewState["ErrorList"] != null) ? (string)ViewState["ErrorList"] : null;
            }
            set
            {
                ViewState["ErrorList"] = value;
            }
        }

        #region protected

        /// <summary>
        /// Handles the Click event of the btnFilter1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnFilter1_Click(object sender, EventArgs e)
        {
            FilterOutlets();
        }

        /// <summary>
        /// Handles the Click event of the btnFilter2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnFilter2_Click(object sender, EventArgs e)
        {
            FilterOutlets();
        }

        /// <summary>
        /// Handles the Click event of the BtnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            txtFilter1.Text = "";
            MoveOutlet(true);
            FilterOutlets();
            hidCompLimitsPristine.Value = "false";
        }

        /// <summary>
        /// Handles the Click event of the Btnremove control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Btnremove_Click(object sender, EventArgs e)
        {
            MoveOutlet(false);
            FilterOutlets();
            hidCompLimitsPristine.Value = "false";
        }

        /// <summary>
        /// Handles the Click event of the BtnAddall control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnAddall_Click(object sender, EventArgs e)
        {
            MoveALLOutlet(true);
            FilterOutlets();
            hidCompLimitsPristine.Value = "false";
        }

        /// <summary>
        /// Handles the Click event of the BtnRemoveall control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnRemoveall_Click(object sender, EventArgs e)
        {
            MoveALLOutlet(false);
            FilterOutlets();
            hidCompLimitsPristine.Value = "false";
        }

        /// <summary>
        /// Handles the Click event of the btnCompLimitSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCompLimitSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidCompLimits())
                {
                    if (Convert.ToBoolean(hidCompLimitsPristine.Value))
                    {
                        lblCompLimitMsg.Text = (string)GetLocalResourceObject("NO_CHANGE");
                        lblCompLimitMsg.ForeColor = Color.Red;
                        return;
                    }
                    ADCompLimitsList compLimitsList = GetCompLimitsEntity();
                    if (compLimitsList != null)
                    {
                        var result = ApiHelper.RestApiAccess.AddOrUpdateCompLimits(compLimitsList);
                        int bucketViewId = Convert.ToInt32(rblBucketView.SelectedValue);
                        DisplayComp(Convert.ToInt64(ddlUsergrp.SelectedValue));
                        DisplayCompBucketLimits(bucketViewId);
                        lblCompLimitMsg.Text = (string)GetLocalResourceObject("SAVE_MESSAGE");
                        lblCompLimitMsg.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblCompLimitMsg.Text = (string)GetLocalResourceObject("ERROR_MESSAGE");
                        lblCompLimitMsg.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblCompLimitMsg.Text = (string)GetLocalResourceObject("ERROR_MESSAGE");
                lblCompLimitMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCompLimitCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCompLimitCancel_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(hidCompLimitsPristine.Value) == true)
            {
                Response.Redirect(Request.Url.ToString(), true);
            }
            else
            {
                hidNextTabName.Value = COMP_LIMITS_TAB_NAME;
                wdwConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                hidTabName.Value = hidNextTabName.Value;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnUploadCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUploadCancel_Click(object sender, EventArgs e)
        {
            return;
        }

        /// <summary>
        /// Handles the Click event of the btnUploadExcel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUploadExcel_Click(object sender, EventArgs e)
        {
            if (fileUploadxls.PostedFile != null && fileUploadxls.PostedFile.ContentLength > 0)
            {
                var response = ValidateExcel();
                var message = response.Item1;
                if (message.Length == 0)
                {
                    var dsFileContent = response.Item2;
                    DataTable dtPrimaryHosts = dsFileContent.Tables.Count > 0 ? dsFileContent.Tables[0] : null;
                    if (dtPrimaryHosts != null && dtPrimaryHosts.Rows.Count > 0)
                    {
                        ADCompLimitsList bulkCompLimits = new ADCompLimitsList();
                        bulkCompLimits.ADGroupID = Convert.ToInt64(ddlUsergrp.SelectedValue);
                        var compLimitsList = ReadExcelData(dtPrimaryHosts);
                        int totalRows = dtPrimaryHosts.Rows.Count;
                        if (compLimitsList != null && compLimitsList.Count() > 0)
                        {
                            bulkCompLimits.CompLimitsList = compLimitsList;
                            bulkCompLimits.UserID = SessionUserId;
                            BulkCompLimits = bulkCompLimits;
                            lblCancelMessage.Text = string.Format("{0} {1} {2} {3}{4}", compLimitsList.Count(), (string)GetLocalResourceObject("RECORD_OUT_OF"), totalRows, (string)GetLocalResourceObject("SUCCESS_PROCESSED_MESSAGE"), (string)GetLocalResourceObject("SAVE_UPLOAD_MESSAGE"));
                            wdgCompLimitsConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                        }
                    }
                    else
                    {
                        lblCompLimitMsg.Text = (string)GetLocalResourceObject("ERROR_FILE_UPLOAD");
                        lblCompLimitMsg.ForeColor = Color.Red;
                    }
                }
                else
                {
                    message.Append((string)GetLocalResourceObject("VERIFY_THE_UPLOADED_FILE"));
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Add3", "PumaMessage('" + message + "','" + (string)GetLocalResourceObject("UPLOAD_PRIMARY_HOST") + "',200,380);", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Add2", "PumaMessage('" + (string)GetLocalResourceObject("PLEASE_SELECT_FILE") + "','" + (string)GetLocalResourceObject("UPLOAD_PRIMARY_HOST") + "');", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the lbDownloadSampleXls control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            try
            {
                Response.ContentType = "application/vnd.ms-excel";
                Response.AppendHeader("Content-Disposition", "attachment; filename=Sample_CompLimits.xlsx");
                Response.TransmitFile(Server.MapPath("~/SampleDownloads/Limits/Sample_CompLimits.xlsx"));
                Response.End();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbDownloadSampleXls_Click", "CompingGroupPermission", ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlBucketView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstBucketView_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayCompBucketLimits(Convert.ToInt32(rblBucketView.SelectedValue));
        }

        /// <summary>
        /// Handles the RowCommand event of the gvCompLimits control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewCommandEventArgs"/> instance containing the event data.</param>
        protected void gvCompLimits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Sorting")
            {
                BindCompLimitsGridView(e.CommandArgument.ToString());
                return;
            }
            else if (e.CommandName == "Select")
            {
                Int32 selectedIndex;
                Int32.TryParse(e.CommandArgument.ToString(), out selectedIndex);
                SelectCompLimits(selectedIndex);
                return;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCompLimitCopy control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCompLimitCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hdTargetBuckets.Value))
            {
                WebDlogCopyMsgPop.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                lblCompLimitMsg.Text = (string)GetLocalResourceObject("COPY_ERROR");
                return;
            }
            else
            {
                if (ValidCompLimits())
                {
                    lblCancelMessage.Text = (string)GetLocalResourceObject("SAVE_COPY_MESSAGE");
                    wdgCompLimitsConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel_Yes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Yes_Click(object sender, EventArgs e)
        {
            try
            {
                wdgCompLimitsConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                pnlExcelError.Visible = false;
                if (BulkCompLimits != null && BulkCompLimits.CompLimitsList != null && BulkCompLimits.CompLimitsList.Any())
                {
                    SaveBulkCompLimits();
                }
                else
                {
                    ADCompLimitsList compLimitsList;
                    if (ADCompLimitsCopy != null)
                    {
                        compLimitsList = new ADCompLimitsList
                        {
                            ADGroupID = ADCompLimitsCopy.ADGroupID,
                            CompLimitsList = new List<CompLimits> { ADCompLimitsCopy.CompLimits },
                            UserID = Convert.ToInt64(SessionUserId)
                        };
                    }
                    else
                    {
                        lblCompLimitMsg.Text = (string)GetLocalResourceObject("Copy_Saved_Limits_Error");
                        lblCompLimitMsg.ForeColor = Color.Red;
                        return;
                    }
                    ADCompLimitsList copyList = new ADCompLimitsList();
                    if (compLimitsList != null)
                    {

                        var bucketsArray = hdTargetBuckets.Value.Split(',');

                        var tupleList = ActiveCompBucketViews.Get(SessionUserId, Convert.ToInt64(ddlUsergrp.SelectedValue));
                        List<CompLimits> compLimits = new List<CompLimits>();
                        foreach (var bucketId in bucketsArray)
                        {


                            CompLimits newCompLimits = new CompLimits();
                            newCompLimits = compLimitsList.CompLimitsList[0];
                            bool allowNegative = tupleList.Find(x => x.Item1.Id == Convert.ToInt32(bucketId)).Item2;
                            newCompLimits.BucketViewID = Convert.ToInt32(bucketId);
                            if (!allowNegative)
                            {
                                newCompLimits.MaxNegativeLimits = 0;
                            }
                            List<ADGroupOutlet> authorizedOutlets = new List<ADGroupOutlet>();
                            if (newCompLimits.AuthorizedOutlets != null && newCompLimits.AuthorizedOutlets.Any())
                            {
                                newCompLimits.AuthorizedOutlets.ForEach(outlet =>
                                {
                                    authorizedOutlets.Add(new ADGroupOutlet
                                    {
                                        BucketViewID = Convert.ToInt32(bucketId),
                                        OutletID = outlet.OutletID,
                                        OutletName = outlet.OutletName
                                    });
                                });
                            }
                            compLimits.Add(new CompLimits
                            {
                                BucketViewID = newCompLimits.BucketViewID,
                                LimitsPerTransaction = newCompLimits.LimitsPerTransaction,
                                LimitsPerUser = newCompLimits.LimitsPerUser,
                                LimitsPerGuest = newCompLimits.LimitsPerGuest,
                                MaxNegativeLimits = newCompLimits.MaxNegativeLimits,
                                OverrideLimitsPerTransaction = newCompLimits.OverrideLimitsPerTransaction,
                                OverrideLimitsPerUser = newCompLimits.OverrideLimitsPerUser,
                                OverrideLimitsPerGuest = newCompLimits.OverrideLimitsPerGuest,
                                OverrideMaxNegativeLimits = newCompLimits.OverrideMaxNegativeLimits,
                                AuthorizedOutlets = new List<ADGroupOutlet>(authorizedOutlets)
                            });
                        }
                        copyList.CompLimitsList = compLimits;
                        copyList.UserID = SessionUserId;
                        copyList.ADGroupID = Convert.ToInt64(ddlUsergrp.SelectedValue);
                        var result = ApiHelper.RestApiAccess.AddOrUpdateCompLimits(copyList);
                        ResetCompLimits();
                        DisplayComp(Convert.ToInt64(ddlUsergrp.SelectedValue));
                        lblCompLimitMsg.Text = (string)GetLocalResourceObject("SAVE_MESSAGE");
                        lblCompLimitMsg.ForeColor = Color.Green;
                        cblTargetBucketView.ClearSelection();
                    }
                    else
                    {
                        lblCompLimitMsg.Text = (string)GetLocalResourceObject("ERROR_MESSAGE");
                        lblCompLimitMsg.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                lblCompLimitMsg.Text = (string)GetLocalResourceObject("ERROR_MESSAGE");
                lblCompLimitMsg.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel_No control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_No_Click(object sender, EventArgs e)
        {
            wdgCompLimitsConfirm.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            BulkCompLimits = null;
        }

        protected void lnkExcelError_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ErrorList))
            {
                File.WriteAllText(Server.MapPath("~/SampleDownloads/Limits/CompLimits_Error.txt"), ErrorList);
                Response.ContentType = "application/text";
                Response.AppendHeader("Content-Disposition", "attachment; filename=CompLimits_Error.txt");
                Response.TransmitFile(Server.MapPath("~/SampleDownloads/Limits/CompLimits_Error.txt"));
                Response.End();
            }
        }

        #endregion protected

        #region private

        private void ResetCompLimits()
        {
            ClearValidations(new List<Control> { txtMaxLimitPerTrans, txtMaxLimitPerUser, txtMaxLimitPerGuest, txtMaxNegativeLimit, rblBucketView });
            txtMaxLimitPerTrans.Text = "0";
            txtMaxLimitPerUser.Text = "0";
            txtMaxLimitPerGuest.Text = "0";
            txtMaxNegativeLimit.Text = "0";
            chkGuestOverride.Checked = false;
            chkNegativeOverride.Checked = false;
            chkTransactionOverride.Checked = false;
            chkUserOverride.Checked = false;
            lblCompLimitMsg.Text = "";
            cblTargetBucketView.ClearSelection();
            rblBucketView.ClearSelection();
            rblBucketView.SelectedIndex = -1;
            hidCompLimitsPristine.Value = "true";
            lstOtltsNongranted1.Items.Clear();
            lstOtltsgranted1.Items.Clear();
            lstOtltsNongranted.Items.Clear();
            lstOtltsgranted.Items.Clear();
            BulkCompLimits = null;
            BindOutlets(null, AllOutlets);
            ADCompLimitsCopy = null;
            pnlExcelError.Visible = false;
        }

        private void BindCompBucketViews()
        {
            try
            {
                List<BucketViewInfo> list = new List<BucketViewInfo>();
                var response = ActiveCompBucketViews.Get(SessionUserId, Convert.ToInt64(ddlUsergrp.SelectedValue));
                response.ForEach(item =>
                {
                    list.Add(item.Item1);
                });
                list = list.OrderBy(x => x.DisplayName).ToList();
                if (list != null)
                {
                    list.Insert(0, new BucketViewInfo { DisplayName = " --Select--", Id = -1 });

                    rblBucketView.DataSource = list;
                    rblBucketView.DataTextField = "DisplayName";
                    rblBucketView.DataValueField = "Id";
                    rblBucketView.DataBind();
                    rblBucketView.SelectedIndex = -1;

                    cblTargetBucketView.DataSource = list;
                    cblTargetBucketView.DataTextField = "DisplayName";
                    cblTargetBucketView.DataValueField = "Id";
                    cblTargetBucketView.DataBind();
                    cblTargetBucketView.Items[0].Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindBucketList", "CompingGroupPermission", ex.Message);
            }
        }

        private void DisplayCompBucketLimits(int bucketViewID)
        {
            ResetCompLimits();
            if (bucketViewID < 0)
            {
                return;
            }
            rblBucketView.SelectedValue = bucketViewID.ToString();
            CompLimitsLookup compLimits = AllCompLimits.Find(x => x.BucketViewID == bucketViewID);
            if (compLimits != null)
            {
                ADCompLimits adComp = new ADCompLimits();
                adComp.ADGroupID = Convert.ToInt64(ddlUsergrp.SelectedValue);
                adComp.CompLimits = new CompLimits
                {
                    BucketViewID = bucketViewID,
                    LimitsPerTransaction = compLimits.LimitsPerTransaction,
                    LimitsPerUser = compLimits.LimitsPerUser,
                    LimitsPerGuest = compLimits.LimitsPerGuest,
                    MaxNegativeLimits = compLimits.MaxNegativeLimits,
                    OverrideLimitsPerTransaction = compLimits.OverrideLimitsPerTransaction,
                    OverrideLimitsPerUser = compLimits.OverrideLimitsPerUser,
                    OverrideLimitsPerGuest = compLimits.OverrideLimitsPerGuest,
                    OverrideMaxNegativeLimits = compLimits.OverrideMaxNegativeLimits,
                    AuthorizedOutlets = compLimits.AuthorizedOutlets
                };
                ADCompLimitsCopy = adComp;
                txtMaxLimitPerTrans.Text = compLimits.LimitsPerTransaction.ToString();
                txtMaxLimitPerUser.Text = compLimits.LimitsPerUser.ToString();
                txtMaxLimitPerGuest.Text = compLimits.LimitsPerGuest.ToString();
                txtMaxNegativeLimit.Text = compLimits.MaxNegativeLimits.ToString();
                txtMaxNegativeLimit.Enabled = compLimits.isNegativeAllowed;
                chkTransactionOverride.Checked = compLimits.OverrideLimitsPerTransaction;
                chkUserOverride.Checked = compLimits.OverrideLimitsPerUser;
                chkGuestOverride.Checked = compLimits.OverrideLimitsPerGuest;
                chkNegativeOverride.Checked = compLimits.OverrideMaxNegativeLimits;
                List<Outlet> lstGrantedOutlets = new List<Outlet>();
                List<Outlet> lstNotGrantedOutlets = new List<Outlet>();

                if (AllOutlets.Count() > 0)
                {
                    if (compLimits.AuthorizedOutlets != null && compLimits.AuthorizedOutlets.Count() > 0)
                    {
                        AllOutlets.ForEach(outlet =>
                        {
                            if (compLimits.AuthorizedOutlets.Exists(x => x.OutletID == outlet.ID))
                            {
                                lstGrantedOutlets.Add(outlet);
                            }
                            else
                            {
                                lstNotGrantedOutlets.Add(outlet);
                            }
                        });
                    }
                    else
                    {
                        lstNotGrantedOutlets.AddRange(AllOutlets);
                    }
                }
                BindOutlets(lstGrantedOutlets, lstNotGrantedOutlets);
            }
            else
            {
                var tupleList = ActiveCompBucketViews.Get(SessionUserId, Convert.ToInt64(ddlUsergrp.SelectedValue));
                txtMaxNegativeLimit.Enabled = tupleList.Find(x => x.Item1.DisplayName == rblBucketView.SelectedItem.Text).Item2;
            }
            hidCompLimitsPristine.Value = "true";
        }

        private void BindOutlets(List<Outlet> lstAuthorizedOutlets, List<Outlet> lstNotAuthorizedOutlets)
        {
            lstOtltsgranted.DataSource = lstAuthorizedOutlets;
            lstOtltsgranted.DataTextField = "Name";
            lstOtltsgranted.DataValueField = "ID";
            lstOtltsgranted.DataBind();

            lstOtltsNongranted.DataSource = lstNotAuthorizedOutlets;
            lstOtltsNongranted.DataTextField = "Name";
            lstOtltsNongranted.DataValueField = "ID";
            lstOtltsNongranted.DataBind();
            FilterOutlets();
        }

        /// <summary>
        /// Displays the comp.
        /// </summary>
        /// <param name="groupid">The groupid.</param>
        private void DisplayComp(long adGroupID)
        {
            try
            {
                ResetCompLimits();
                AllCompLimits = new List<CompLimitsLookup>();
                BindCompBucketViews();
                AllOutlets = BucketApiHandler.ApiAccess.GetOutletsByFilter(new Ati.Buckets.Models.Messages.Request.GetOutletByFiltersRequestMessage() { Status =(char?)OutletStatusEnum.Active });                
                BindOutlets(null, AllOutlets);
                var compLimitsList = ApiHelper.RestApiAccess.GetCompLimits(adGroupID);
                var tupleList = ActiveCompBucketViews.Get(SessionUserId, Convert.ToInt64(ddlUsergrp.SelectedValue));
                List<BucketViewInfo> bucketViews = new List<BucketViewInfo>();
                if (tupleList != null)
                {
                    tupleList.ForEach(item =>
                    {
                        bucketViews.Add(item.Item1);
                    });
                }
                List<CompLimitsLookup> list = new List<CompLimitsLookup>();
                if (compLimitsList != null && compLimitsList.CompLimitsList.Count() > 0)
                {
                    compLimitsList.CompLimitsList.ForEach(limit =>
                    {
                        if (bucketViews.Exists(x => x.Id == limit.BucketViewID))
                        {
                            string bucketName = rblBucketView.Items.FindByValue(limit.BucketViewID.ToString()).Text;
                            string outlets = "";
                            int counter = 0;
                            bool allowNegative = false;
                            allowNegative = tupleList.Find(x => x.Item1.DisplayName == bucketName).Item2;
                            if (limit.AuthorizedOutlets != null && limit.AuthorizedOutlets.Count() > 0)
                            {
                                limit.AuthorizedOutlets.ForEach(outlet =>
                                {
                                    if (counter > 0)
                                        outlets += ", ";
                                    outlets += outlet.OutletName;
                                    counter++;
                                });
                            }
                            list.Add(new CompLimitsLookup
                            {
                                BucketViewID = limit.BucketViewID,
                                BucketViewName = bucketName,
                                LimitsPerTransaction = limit.LimitsPerTransaction,
                                LimitsPerUser = limit.LimitsPerUser,
                                LimitsPerGuest = limit.LimitsPerGuest,
                                MaxNegativeLimits = limit.MaxNegativeLimits,
                                OverrideLimitsPerTransaction = limit.OverrideLimitsPerTransaction,
                                OverrideLimitsPerUser = limit.OverrideLimitsPerUser,
                                OverrideLimitsPerGuest = limit.OverrideLimitsPerGuest,
                                OverrideMaxNegativeLimits = limit.OverrideMaxNegativeLimits,
                                AuthorizedOutlets = limit.AuthorizedOutlets,
                                DisplayAuthorizedOutlets = outlets,
                                isNegativeAllowed = allowNegative
                            });
                        }
                    });
                }
                AllCompLimits = list;
                BindCompLimitsGridView();
            }
            catch (Exception)
            {
                BindCompLimitsGridView();
            }
        }

        /// <summary>
        /// Filters the outlets.
        /// </summary>
        private void FilterOutlets()
        {
            lstOtltsNongranted1.Items.Clear();
            foreach (ListItem item in lstOtltsNongranted.Items)
            {
                if (item.Text.ToUpper().Contains(txtFilter1.Text.ToUpper()))
                    lstOtltsNongranted1.Items.Add(item);
            }
            lstOtltsgranted1.Items.Clear();
            foreach (ListItem item in lstOtltsgranted.Items)
            {
                if (item.Text.ToUpper().Contains(txtFilter2.Text.ToUpper()))
                    lstOtltsgranted1.Items.Add(item);
            }
        }

        /// <summary>
        /// Saves the comp.
        /// </summary>
        private ADCompLimitsList GetCompLimitsEntity()
        {
            try
            {
                ADCompLimitsList compLimitsList = new ADCompLimitsList();
                compLimitsList.ADGroupID = Convert.ToInt64(ddlUsergrp.SelectedValue);
                compLimitsList.UserID = SessionUserId;
                CompLimits compLimits = new CompLimits();
                compLimits.BucketViewID = Convert.ToInt32(rblBucketView.SelectedValue);
                compLimits.LimitsPerTransaction = Convert.ToInt32(txtMaxLimitPerTrans.Text);
                compLimits.LimitsPerUser = Convert.ToInt32(txtMaxLimitPerUser.Text);
                compLimits.LimitsPerGuest = Convert.ToInt32(txtMaxLimitPerGuest.Text);
                compLimits.MaxNegativeLimits = Convert.ToInt32(txtMaxNegativeLimit.Text);
                compLimits.OverrideLimitsPerTransaction = chkTransactionOverride.Checked;
                compLimits.OverrideLimitsPerUser = chkUserOverride.Checked;
                compLimits.OverrideLimitsPerGuest = chkGuestOverride.Checked;
                compLimits.OverrideMaxNegativeLimits = chkNegativeOverride.Checked;
                List<ADGroupOutlet> outlets_list = new List<ADGroupOutlet>();
                if (lstOtltsgranted != null && lstOtltsgranted.Items.Count > 0)
                {
                    foreach (ListItem item in lstOtltsgranted.Items)
                    {
                        ADGroupOutlet outlet = new ADGroupOutlet();
                        outlet.BucketViewID = compLimits.BucketViewID;
                        outlet.OutletID = Convert.ToInt64(item.Value);
                        outlet.OutletName = item.Text;
                        outlets_list.Add(outlet);
                    }
                }
                compLimits.AuthorizedOutlets = outlets_list;
                compLimitsList.CompLimitsList = new List<CompLimits> { compLimits };
                return compLimitsList;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveOutlet", "GetCompLimitsEntity", ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Moves the outlet.
        /// </summary>
        /// <param name="isAdd">if set to <c>true</c> [is add].</param>
        private void MoveOutlet(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstOtltsNongranted1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstOtltsNongranted1.Items[i].Selected)
                        {
                            lstOtltsgranted.Items.Add(lstOtltsNongranted1.Items[i]);
                            lstOtltsgranted.ClearSelection();
                            lstOtltsNongranted.Items.Remove(lstOtltsNongranted1.Items[i]);
                        }
                    }
                }
                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstOtltsgranted1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstOtltsgranted1.Items[i].Selected)
                        {
                            lstOtltsNongranted.Items.Add(lstOtltsgranted1.Items[i]);
                            lstOtltsNongranted.ClearSelection();
                            lstOtltsgranted.Items.Remove(lstOtltsgranted1.Items[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveOutlet", "CompingGroupPermission", ex.Message);
            }
            FilterOutlets();
        }

        /// <summary>
        /// Moves all outlet.
        /// </summary>
        /// <param name="isAddAll">if set to <c>true</c> [is add all].</param>
        private void MoveALLOutlet(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = lstOtltsNongranted1.Items.Count - 1; i >= 0; i--)
                    {
                        lstOtltsgranted.Items.Add(lstOtltsNongranted1.Items[i]);
                        lstOtltsgranted.ClearSelection();
                        lstOtltsNongranted.Items.Remove(lstOtltsNongranted1.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstOtltsgranted1.Items.Count - 1; i >= 0; i--)
                    {
                        lstOtltsNongranted.Items.Add(lstOtltsgranted1.Items[i]);
                        lstOtltsNongranted.ClearSelection();
                        lstOtltsgranted.Items.Remove(lstOtltsgranted1.Items[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveALLOutlet", "CompingGroupPermission", ex.Message);
            }
            FilterOutlets();
        }

        /// <summary>
        /// Clear Validations.
        /// </summary>
        /// <param name="tb_list">List of text boxes control</param>
        private void ClearValidations(List<Control> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                if (tb is TextBox)
                    ((TextBox)tb).RemoveCssClass("error-box");

                if (tb is DropDownList)
                    ((DropDownList)tb).RemoveCssClass("error-box");

            });
        }


        /// <summary>
        /// Is Required Field.
        /// </summary>
        /// <param name="tb">Text box control</param>
        /// <param name="Msg">Message</param>
        /// <returns>bool</returns>
        private bool IsRequiredField(TextBox tb, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lblCompLimitMsg.Text = string.Format("{0} {1}", Msg, (string)GetLocalResourceObject("IS_REQUIRED"));
                lblCompLimitMsg.ForeColor = System.Drawing.Color.Red;
                tb.AddCssClass("error-box");
                return true;
            }
            tb.RemoveCssClass("error-box");
            return false;
        }

        /// <summary>
        /// Is Required Field.
        /// </summary>
        /// <param name="tb">Text box control</param>
        /// <param name="Msg">Message</param>
        /// <returns>bool</returns>
        private bool IsRequiredField(DropDownList tb, string Msg)
        {
            if (Convert.ToInt32(tb.SelectedItem.Value) <= 0)
            {
                lblCompLimitMsg.Text = string.Format("{0} {1}", Msg, (string)GetLocalResourceObject("IS_REQUIRED"));
                lblCompLimitMsg.ForeColor = System.Drawing.Color.Red;
                tb.AddCssClass("error-box");
                tb.CssClass = "error-box";
                return true;
            }
            tb.RemoveCssClass("error-box");
            return false;
        }

        /// <summary>
        /// Is Required Field.
        /// </summary>
        /// <param name="tb">DropDownList control</param>
        /// <param name="Msg">Message</param>
        /// <returns>bool</returns>
        private bool IsRequiredField(RadioButtonList tb, string Msg)
        {
            if (string.IsNullOrEmpty(tb.SelectedValue) || Convert.ToInt32(tb.SelectedValue) < 0)
            {
                lblCompLimitMsg.Text = string.Format("{0} {1}", Msg, (string)GetLocalResourceObject("IS_REQUIRED"));
                lblCompLimitMsg.ForeColor = System.Drawing.Color.Red;
                tb.AddCssClass("error-box");
                return true;
            }
            tb.RemoveCssClass("error-box");
            return false;
        }

        /// <summary>
        /// Valid Comp Limits.
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidCompLimits()
        {
            pnlExcelError.Visible = false;
            ClearValidations(new List<Control> { txtMaxLimitPerTrans, txtMaxLimitPerUser, txtMaxLimitPerGuest, txtMaxNegativeLimit, cblTargetBucketView, rblBucketView });
            if (IsRequiredField(rblBucketView, (string)GetLocalResourceObject("GridBucketColumn"))) return false;
            if (IsRequiredField(txtMaxLimitPerTrans, (string)GetLocalResourceObject("MaxLimitPerTransLabel"))) return false;
            if (IsRequiredField(txtMaxLimitPerUser, (string)GetLocalResourceObject("MaxLimitPerUserLabel"))) return false;
            if (IsRequiredField(txtMaxLimitPerGuest, (string)GetLocalResourceObject("MaxLimitPerGuestLabel"))) return false;
            if (IsRequiredField(txtMaxNegativeLimit, (string)GetLocalResourceObject("MaxNegativeLimitLabel"))) return false;
            return true;
        }

        /// <summary>
        /// Converts Excel To DataSet.
        /// </summary>
        /// <param name="fileName">Excel File Name</param>
        /// <returns>DataSet</returns>
        private DataSet ExcelAsDataSet(string fileName)
        {
            Excel.IExcelDataReader excelReader = null;
            if (fileName.ToLower().EndsWith(".xls"))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (fileName.ToLower().EndsWith(".xlsx"))
            {
                FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);
                excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            DataSet result = null;

            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
            }

            if (result != null)
            {
                foreach (DataTable table in result.Tables)
                {
                    foreach (DataRow row in table.Rows)
                    {
                        if (string.IsNullOrEmpty(row.ItemArray[0].ToString()))
                        {
                            row.Delete();
                        }
                    }
                }

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    result.Tables[i].AcceptChanges();
                }
            }
            return result;
        }

        /// <summary>
        /// Validate Excel File.
        /// </summary>
        /// <returns>Tuple</returns>
        private Tuple<StringBuilder, DataSet> ValidateExcel()
        {
            string strExtension = string.Empty;
            StringBuilder message = new StringBuilder();
            DataSet dsFileContent = new DataSet();
            strExtension = Path.GetExtension(fileUploadxls.PostedFile.FileName);
            if (strExtension == ".xls" || strExtension == ".xlsx")
            {
                string path = Server.MapPath(@"Uploads");
                string actualFileName = Path.GetFileName(fileUploadxls.PostedFile.FileName);
                string saveFileName = Guid.NewGuid().ToString();
                string completeFilePath = Path.Combine(path, saveFileName + strExtension);
                fileUploadxls.SaveAs(completeFilePath);
                dsFileContent = ExcelAsDataSet(completeFilePath);
                File.Delete(completeFilePath);
                if (dsFileContent == null || dsFileContent.Tables.Count == 0 || dsFileContent.Tables[0] == null || dsFileContent.Tables[0].Rows.Count == 0)
                {
                    message.Append((string)GetLocalResourceObject("INVALID_UPLOADED_FILE"));
                }
                else if (dsFileContent.Tables[0].Columns.Count != 10)
                {
                    message.Append((string)GetLocalResourceObject("NUMBER_OF_COLUMNS_ARE_INVALID"));
                }
                else if (dsFileContent.Tables[0].Columns[0].ColumnName.Trim() != "Bucket")
                {
                    message.Append((string)GetLocalResourceObject("BUCKET_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[1].ColumnName.Trim() != "Maximum Limit Per Transaction")
                {
                    message.Append((string)GetLocalResourceObject("MAX_LIMIT_PER_TRANS_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[2].ColumnName.Trim() != "Maximum Limit Per User Per Gaming Day")
                {
                    message.Append((string)GetLocalResourceObject("MAX_LIMIT_PER_USER_PER_GAMING_DAY_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[3].ColumnName.Trim() != "Maximum Limit For Negative Comp Issuance")
                {
                    message.Append((string)GetLocalResourceObject("MAX_LIMIT_FOR_NEGATIVE_COMP_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[4].ColumnName.Trim() != "Maximum Limit Per Guest Per Gaming Day")
                {
                    message.Append((string)GetLocalResourceObject("MAX_LIMIT_PER_GUEST_PER_GAMING_DAY_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[5].ColumnName.Trim() != "Per Transaction Override")
                {
                    message.Append((string)GetLocalResourceObject("PER_TRANSACTION_OVERRIDE_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[6].ColumnName.Trim() != "Per User Per Gaming Day Override")
                {
                    message.Append((string)GetLocalResourceObject("PER_USER_PER_GAMING_DAY_OVERRIDE_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[7].ColumnName.Trim() != "Per Guest Per Gaming Day Override")
                {
                    message.Append((string)GetLocalResourceObject("PER_GUEST_PER_GAMING_DAY_OVERRIDE_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[8].ColumnName.Trim() != "Maximum Negative Comp Balance Override")
                {
                    message.Append((string)GetLocalResourceObject("MAX_NEGATIVE_COMP_BALANCE_OVERRIDE_MISSING"));
                }
                else if (dsFileContent.Tables[0].Columns[9].ColumnName.Trim() != "Authorized Comp Outlets")
                {
                    message.Append((string)GetLocalResourceObject("AUTHORIZED_COMP_OUTLETS_MISSING"));
                }
                else
                {
                    var duplicateRecords = from dr in dsFileContent.Tables[0].AsEnumerable()
                                           group dr by new
                                           {
                                               Bucket = dr.Field<string>("Bucket"),
                                           } into g
                                           where g.Count() > 1
                                           select g;
                    if (duplicateRecords.FirstOrDefault() != null)
                    {
                        message.Append(((message.Length > 0) ? " " : "") + (string)GetLocalResourceObject("RECORDS_WITH_SAME_BUCKET"));
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Add", "PumaMessage('" + (string)GetLocalResourceObject("ONLY_UPLOAD_XLS_OR_XLSX_FILE") + "','" + (string)GetLocalResourceObject("UPLOAD_PRIMARY_HOST") + "');", true);
            }
            return Tuple.Create(message, dsFileContent);
        }

        /// <summary>
        /// Read Excel Data Rows
        /// </summary>
        /// <param name="dtPrimaryHosts">Excel Data Table</param>
        /// <returns>List of Comp Limits</returns>
        private List<CompLimits> ReadExcelData(DataTable dtPrimaryHosts)
        {
            List<CompLimits> compLimitsList = new List<CompLimits>();
            StringBuilder errorList = new StringBuilder();
            var tupleList = ActiveCompBucketViews.Get(SessionUserId, Convert.ToInt64(ddlUsergrp.SelectedValue));
            int count = 0;
            bool valid = true;
            foreach (DataColumn c in dtPrimaryHosts.Columns)
            {
                c.ColumnName = c.ColumnName.Trim();
            }
            foreach (DataRow row in dtPrimaryHosts.Rows)
            {
                count += 1;
                valid = true;
                CompLimits compLimits = new CompLimits();
                try
                {
                    string bucketName = Convert.ToString(row["Bucket"]).Trim();
                    compLimits.BucketViewID = Convert.ToInt32(rblBucketView.Items.FindByText(bucketName).Value);
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("BUCKET_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    compLimits.LimitsPerTransaction = Convert.ToInt32(row["Maximum Limit Per Transaction"]);
                    if (compLimits.LimitsPerTransaction < 0)
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_LIMIT_PER_TRANS_GREATER_THAN_OR_EQUAL_ZERO")));
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_LIMIT_PER_TRANS_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    compLimits.LimitsPerUser = Convert.ToInt32(row["Maximum Limit Per User Per Gaming Day"]);
                    if (compLimits.LimitsPerUser < 0)
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_LIMIT_PER_USER_GREATER_THAN_OR_EQUAL_ZERO")));
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_LIMIT_PER_USER_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    compLimits.MaxNegativeLimits = Convert.ToInt32(row["Maximum Limit For Negative Comp Issuance"]);
                    bool allowNegative = tupleList.Find(x => x.Item1.Id == compLimits.BucketViewID).Item2;
                    if (compLimits.MaxNegativeLimits < 0)
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_LIMIT_NEG_GREATER_THAN_OR_EQUAL_ZERO")));
                    }
                    if (!allowNegative && compLimits.MaxNegativeLimits != 0)
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_NEG_LIMIT_NOT_ALLOWED")));
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_LIMIT_NEG_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    compLimits.LimitsPerGuest = Convert.ToInt32(row["Maximum Limit Per Guest Per Gaming Day"]);
                    if (compLimits.LimitsPerGuest < 0)
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_LIMIT_PER_GUEST_GREATER_THAN_OR_EQUAL_ZERO")));
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("MAX_LIMIT_PER_GUEST_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    string overrideLimitsPerTrans = Convert.ToString(row["Per Transaction Override"]).Trim();
                    if (overrideLimitsPerTrans.ToLower() == "true" || overrideLimitsPerTrans.ToLower() == "false")
                    {
                        compLimits.OverrideLimitsPerTransaction = Convert.ToBoolean(overrideLimitsPerTrans);
                    }
                    else
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("PER_TRANS_OVERRIDE_PARSE_ERROR")));
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("PER_TRANS_OVERRIDE_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    string overrideLimitsPerUser = Convert.ToString(row["Per User Per Gaming Day Override"]).Trim();
                    if (overrideLimitsPerUser.ToLower() == "true" || overrideLimitsPerUser.ToLower() == "false")
                    {
                        compLimits.OverrideLimitsPerUser = Convert.ToBoolean(overrideLimitsPerUser);
                    }
                    else
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("PER_USER_OVERRIDE_PARSE_ERROR")));
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("PER_USER_OVERRIDE_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    string overrideLimitsPerGuest = Convert.ToString(row["Per Guest Per Gaming Day Override"]).Trim();
                    if (overrideLimitsPerGuest.ToLower() == "true" || overrideLimitsPerGuest.ToLower() == "false")
                    {
                        compLimits.OverrideLimitsPerGuest = Convert.ToBoolean(overrideLimitsPerGuest);
                    }
                    else
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("PER_GUEST_OVERRIDE_PARSE_ERROR")));
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("PER_GUEST_OVERRIDE_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    string overrideMaxNegativeLimits = Convert.ToString(row["Maximum Negative Comp Balance Override"]).Trim();
                    if (overrideMaxNegativeLimits.ToLower() == "true" || overrideMaxNegativeLimits.ToLower() == "false")
                    {
                        compLimits.OverrideMaxNegativeLimits = Convert.ToBoolean(overrideMaxNegativeLimits);
                    }
                    else
                    {
                        valid = false;
                        errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("NEG_OVERRIDE_PARSE_ERROR")));
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("NEG_OVERRIDE_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
                try
                {
                    string[] outletNames = Convert.ToString(row["Authorized Comp Outlets"]).Split(',');
                    if (outletNames.Any())
                    {
                        List<ADGroupOutlet> adGroupOutlets = new List<ADGroupOutlet>();
                        foreach (string item in outletNames)
                        {
                            if (!string.IsNullOrEmpty(item.Trim()))
                            {
                                adGroupOutlets.Add(new ADGroupOutlet
                                {
                                    OutletID = AllOutlets.Find(x => x.Name == item.Trim()).ID,
                                    OutletName = item.Trim(),
                                    BucketViewID = compLimits.BucketViewID
                                });
                            }
                        }
                        compLimits.AuthorizedOutlets = new List<ADGroupOutlet>(adGroupOutlets);
                    }
                    else
                    {
                        compLimits.AuthorizedOutlets = null;
                    }
                }
                catch (Exception ex)
                {
                    valid = false;
                    errorList.AppendLine(string.Format("{1} {0}", count, GetLocalResourceObject("AUTHORIZED_COMP_OUTLETS_PARSE_ERROR")));
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }

                if (valid)
                {
                    compLimitsList.Add(new CompLimits
                    {
                        BucketViewID = compLimits.BucketViewID,
                        LimitsPerTransaction = compLimits.LimitsPerTransaction,
                        LimitsPerUser = compLimits.LimitsPerUser,
                        LimitsPerGuest = compLimits.LimitsPerGuest,
                        MaxNegativeLimits = compLimits.MaxNegativeLimits,
                        OverrideLimitsPerTransaction = compLimits.OverrideLimitsPerTransaction,
                        OverrideLimitsPerUser = compLimits.OverrideLimitsPerUser,
                        OverrideLimitsPerGuest = compLimits.OverrideLimitsPerGuest,
                        OverrideMaxNegativeLimits = compLimits.OverrideMaxNegativeLimits,
                        AuthorizedOutlets = new List<ADGroupOutlet>(compLimits.AuthorizedOutlets)
                    });
                }
            }
            if (!string.IsNullOrEmpty(errorList.ToString()))
            {
                ErrorList = errorList.ToString();
                pnlExcelError.Visible = true;
            }
            else
            {
                pnlExcelError.Visible = false;
                ErrorList = null;
            }
            return compLimitsList;
        }

        /// <summary>
        /// Select Comp Limits based on Index from Grid
        /// </summary>
        /// <param name="index">Index</param>
        private void SelectCompLimits(int index)
        {
            try
            {
                GridViewRow row = gvCompLimits.Rows[index];
                int bucketID = Convert.ToInt32(gvCompLimits.DataKeys[index].Value);
                DisplayCompBucketLimits(bucketID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Bind Comp Limits Grid View
        /// </summary>
        /// <param name="sortOrder">sorting</param>
        private void BindCompLimitsGridView(string sortOrder = "Asc")
        {
            try
            {
                List<CompLimitsLookup> compLimitsList = AllCompLimits == null ? new List<CompLimitsLookup>() : AllCompLimits;
                if (sortOrder == "Asc")
                {
                    compLimitsList = compLimitsList.OrderBy(x => x.BucketViewName).ToList();
                }
                else
                {
                    compLimitsList = compLimitsList.OrderByDescending(x => x.BucketViewName).ToList();
                }
                int remainingRows = 6 - compLimitsList.Count;
                for (int i = 0; i < remainingRows; i++)
                {
                    CompLimitsLookup dr = new CompLimitsLookup();
                    dr.BucketViewID = -1;
                    dr.BucketViewName = "";
                    compLimitsList.Add(dr);
                }
                gvCompLimits.DataSource = compLimitsList;
                gvCompLimits.DataBind();
                if (sortOrder == "Asc")
                {
                    gvCompLimits.HeaderRow.FindControl("lnkSortBucketAsc").Visible = true;
                    gvCompLimits.HeaderRow.FindControl("lnkSortBucketDesc").Visible = false;
                }
                else
                {
                    gvCompLimits.HeaderRow.FindControl("lnkSortBucketAsc").Visible = false;
                    gvCompLimits.HeaderRow.FindControl("lnkSortBucketDesc").Visible = true;
                }
                gvCompLimits.Columns[0].ItemStyle.HorizontalAlign = HorizontalAlign.Left;
                gvCompLimits.Columns[10].ItemStyle.HorizontalAlign = HorizontalAlign.Left;
                foreach (GridViewRow row in gvCompLimits.Rows)
                {
                    if (row.Cells[0].Text == "&nbsp;")
                    {
                        foreach (TableCell cell in row.Cells)
                        {
                            cell.Text = string.Empty;
                        }
                    }
                    else
                    {
                        foreach (TableCell cell in row.Cells)
                        {
                            if (cell.Text != "")
                            {
                                cell.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvCompLimits, "Select$" + row.RowIndex);
                            }
                        }
                        row.ToolTip = (string)GetLocalResourceObject("RowTooltip");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Save Bulk Comp Limits
        /// </summary>
        private void SaveBulkCompLimits()
        {
            var bulkCompLimits = BulkCompLimits;
            BulkCompLimits = null;
            var result = ApiHelper.RestApiAccess.AddOrUpdateCompLimits(bulkCompLimits);
            ResetCompLimits();
            DisplayComp(Convert.ToInt64(ddlUsergrp.SelectedValue));
            if (!string.IsNullOrEmpty(ErrorList))
            {
                pnlExcelError.Visible = true;
            }
            else
            {
                lblCompLimitMsg.Text = (string)GetLocalResourceObject("SAVE_MESSAGE");
                lblCompLimitMsg.ForeColor = Color.Green;
            }
        }

        #endregion private
    }
}