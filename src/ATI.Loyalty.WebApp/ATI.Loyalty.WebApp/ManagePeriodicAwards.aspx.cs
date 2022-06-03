using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp
{
    public partial class ManagePeriodicAwards : BasePage
    {
        #region Variables, Properties & Objects

        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;
        private readonly PropertyManager _objPropertyManager = new PropertyManager();
        private readonly PeriodicAwardsManager _objPeriodicAwardsManager = new PeriodicAwardsManager();
        PeriodicAwardBlackout objEntity;

        private PeriodicAward SelectedPeriodicAward
        {
            get => (ViewState["SelectedPeriodicAward"] != null) ? (PeriodicAward)ViewState["SelectedPeriodicAward"] : new PeriodicAward();
            set => ViewState["SelectedPeriodicAward"] = value;
        }

        private string PeriodicAwardAction
        {
            get => (ViewState["PeriodicAwardAction"] != null) ? (string)ViewState["PeriodicAwardAction"] : null;
            set => ViewState["PeriodicAwardAction"] = value;
        }

        #endregion Variables, Properties & Objects

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            #region Permissions
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];

            if (!_objGroupPermission.VIEWPERIODICAWARD)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "ManagePeriodicAwards", "PumaMessage('" + msg + "', 'Manage Periodic Awards');", true);
                return;
            }
            btnAddAwards.Enabled = _objGroupPermission.EDITPERIODICAWARD;
            btnSave.Enabled = _objGroupPermission.EDITPERIODICAWARD;
            btnBlackoutSave.Enabled = _objGroupPermission.EDITPERIODICAWARD;
            #endregion
            lblAwardErrorMsg.Text = "";
            if (!IsPostBack)
            {
                BindPeriodicTimeframe();
                BindPeriodicAwardType();
                BindBucket();
                BindSideList(true);
                DisplayScheduleType();
                BindProperties();
                hidTabName.Value = "PeriodicAward";
                DisplayTab();
                hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
                ResetPeriodicAward();
            }

            if (pnlPeriodicAwardDetail.Visible)
            {
                txtMaxCount.Enabled = (ddlPeriodicType.SelectedValue == "1");
                txtMaxCountPerPromotion.Enabled = txtMaxCount.Enabled;
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "InitializeDatePair", "InitializeDatePair();", true);
        }

        /// <summary>
        /// Displays the tab.
        /// </summary>
        private void DisplayTab()
        {
            if (btnPeriodicAward.CssClass.Contains("bg-color"))
                btnPeriodicAward.RemoveCssClass("bg-color");
            if (btnMultiplier.CssClass.Contains("bg-color"))
                btnMultiplier.RemoveCssClass("bg-color");
            if (btnReprocessMultiplier.CssClass.Contains("bg-color"))
                btnReprocessMultiplier.RemoveCssClass("bg-color");

            switch (hidTabName.Value)
            {
                case "PeriodicAward":
                    btnPeriodicAward.AddCssClass("bg-color");
                    break;
                case "PointMultiplier":
                    btnMultiplier.AddCssClass("bg-color");
                    break;
                case "ReprocessPointMultiplier":
                    btnReprocessMultiplier.AddCssClass("bg-color");
                    break;
            }

            //Hide the button If user do not have permission 
            btnMultiplier.Visible = _objGroupPermission.VIEWPOINTMULTIPLIER;
            btnReprocessMultiplier.Visible = _objGroupPermission.REPROCESSPOINTMULTIPLIER;

        }


        #endregion

        #region Custom Methods
        private void ResetPeriodicAward()
        {
            ClearValidations(new List<TextBox> { txtName, txtDescription, txtAmount, txtThreshold, txtStartDate, txtEndDate, txtMaxCount, txtMaxCountPerPromotion });
            ClearValidations(new List<DropDownList> { ddlBucket, ddlPeriodicTimeFrame, ddlPeriodicType });
            hidID.Value = "0";
            txtName.Text = string.Empty;
            txtDescription.Text = string.Empty;
            chkActive.Checked = true;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtAmount.Text = string.Empty;
            ddlProperty.ClearSelection();
            hdnSelectedProps.Value = string.Empty;
            ddlPeriodicTimeFrame.ClearSelection();
            ddlPeriodicType.ClearSelection();
            ddlBucket.ClearSelection();
            txtThreshold.Text = string.Empty;
            txtMaxCount.Text = string.Empty;
            txtMaxCountPerPromotion.Text = string.Empty;
            txtMaxCount.Enabled = false;
            txtMaxCountPerPromotion.Enabled = false;
            lblAwardErrorMsg.Text = string.Empty;
            btnBlackout.Enabled = false;
            hdnSelectedProperty.Value = string.Empty;
            SelectedPeriodicAward = GetPeriodicAwardModel();
        }

        private void ClearValidations(List<TextBox> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                tb.Attributes.CssStyle.Remove("border-color");
            });
        }

        private void ClearValidations(List<DropDownList> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                tb.Attributes.CssStyle.Remove("border-color");
            });
        }

        private bool IsRequiredField(TextBox tb, Label lbl, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lbl.Text = $"{Msg} {Localize("RequiredMessage")}";
                lbl.ForeColor = Color.Red;
                tb.Attributes.CssStyle.Add("border-color", "red");
                return true;
            }
            tb.Attributes.CssStyle.Remove("border-color");
            return false;
        }

        private bool IsRequiredField(DropDownList ddl, Label lbl, string Msg)
        {
            if (ddl.SelectedIndex < 0 || Convert.ToInt64(ddl.SelectedValue) <= 0)
            {
                lbl.Text = $"{Msg} {Localize("RequiredMessage")}";
                lbl.ForeColor = Color.Red;
                ddl.Attributes.CssStyle.Add("border-color", "red");
                return true;
            }
            ddl.Attributes.CssStyle.Remove("border-color");
            return false;
        }

        private bool IsValidPeriodicAward()
        {
            try
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                ClearValidations(new List<TextBox> { txtName, txtDescription, txtAmount, txtThreshold, txtStartDate, txtEndDate, txtMaxCount, txtMaxCountPerPromotion });
                ClearValidations(new List<DropDownList> { ddlBucket, ddlPeriodicTimeFrame, ddlPeriodicType });

                if (IsRequiredField(txtName, lblAwardErrorMsg, Localize("NameLabel"))) return false;
                if (lstPeriodicAwards.SelectedItem == null || (lstPeriodicAwards.SelectedItem != null && lstPeriodicAwards.SelectedItem.Text != txtName.Text))
                {
                    if (lstPeriodicAwards?.Items != null && lstPeriodicAwards.Items.FindByText(txtName.Text) != null)
                    {
                        lblAwardErrorMsg.Text = Localize("PeriodicAwardExistsErrorMessage");
                        return false;
                    }
                }
                if (IsRequiredField(txtDescription, lblAwardErrorMsg, Localize("DescriptionLabel"))) return false;
                if (IsRequiredField(ddlBucket, lblAwardErrorMsg, Localize("BucketLabel"))) return false;
                if (IsRequiredField(txtAmount, lblAwardErrorMsg, Localize("AmountLabel"))) return false;
                if (string.IsNullOrEmpty(hdnSelectedProperty.Value))
                {
                    lblAwardErrorMsg.Text = $"{Localize("PropertyLabel")} {Localize("RequiredMessage")}";
                    lblAwardErrorMsg.ForeColor = Color.Red;
                    lblAwardErrorMsg.Attributes.CssStyle.Add("border-color", "red");
                    return false;
                }                
                if (IsRequiredField(ddlPeriodicType, lblAwardErrorMsg, Localize("TypeLabel"))) return false;
                if (IsRequiredField(ddlPeriodicTimeFrame, lblAwardErrorMsg, Localize("TimeframeLabel"))) return false;
                if (IsRequiredField(txtThreshold, lblAwardErrorMsg, Localize("ThresholdLabel"))) return false;
                if (IsRequiredField(txtStartDate, lblAwardErrorMsg, Localize("StartDateLabel"))) return false;
                if (IsRequiredField(txtEndDate, lblAwardErrorMsg, Localize("EndDateLabel"))) return false;
                DateTime StartDate = Convert.ToDateTime(txtStartDate.Text);
                DateTime EndDate = Convert.ToDateTime(txtEndDate.Text);
                if (StartDate >= EndDate)
                {
                    lblAwardErrorMsg.Text = Localize("EndDateLessErrorMessage");
                    return false;
                }

                if (ddlPeriodicType.SelectedValue == "1")
                {
                    if (IsRequiredField(txtMaxCount, lblAwardErrorMsg, Localize("MaxCountPerPeriodLabel"))) return false;
                    if (IsRequiredField(txtMaxCountPerPromotion, lblAwardErrorMsg, Localize("MaxCountPerPromotionLabel"))) return false;

                    if (Convert.ToInt64(txtMaxCount.Text.Trim()) > Convert.ToInt64(txtMaxCountPerPromotion.Text.Trim()))
                    {
                        lblAwardErrorMsg.Text = Localize("MaxCountPerPeriodGreaterErrorMessage");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return false;
            }
            return true;
        }
        #endregion

        #region Get / Display
        private void BindProperties()
        {
            try
            {
                DataSet ds = _objPropertyManager.GetAllProperty(0);
                if (ds != null && ds.Tables[0] != null)
                {
                    DataTable table = ds.Tables[0];
                    ddlProperty.DataSource = ds;
                    ddlProperty.DataTextField = "PropertyName";
                    ddlProperty.DataValueField = "PropertyId";
                    ddlProperty.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindPeriodicTimeframe()
        {
            try
            {
                var li = new ListItem { Text = "-Select-", Value = "-1" };
                ddlPeriodicTimeFrame.DataSource = _objPeriodicAwardsManager.GetPeriodicAwardTimeframe();
                ddlPeriodicTimeFrame.DataValueField = "ID";
                ddlPeriodicTimeFrame.DataTextField = "Name";
                ddlPeriodicTimeFrame.DataBind();
                ddlPeriodicTimeFrame.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        private void BindPeriodicAwardType()
        {
            try
            {
                var li = new ListItem { Text = "-Select-", Value = "-1" };
                ddlPeriodicType.DataSource = _objPeriodicAwardsManager.GetPeriodicAwardType();
                ddlPeriodicType.DataValueField = "ID";
                ddlPeriodicType.DataTextField = "Name";
                ddlPeriodicType.DataBind();
                ddlPeriodicType.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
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

        private void BindBucket()
        {
            try
            {
                //Base Bucket
                var bucketCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                var bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()
                    ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0))?.ToList();

                var defaultBucketViews = bucketViewCollection?.FindAll(x => x.IsDefaultBucketView);
                defaultBucketViews = defaultBucketViews != null ? BucketViewHelper.FilterOutPointInTimeBucketViews(defaultBucketViews) : defaultBucketViews;

                List<long> adGroupList = GetAdGroupList();
                
                defaultBucketViews = bucketViewCollection.CheckBucketViewPermission(defaultBucketViews, adGroupList);
                
                //exclude Freeplay bucket and inactive
                List<BucketViewInfo> bucketViewList = new List<BucketViewInfo>();
                defaultBucketViews.ForEach(x =>
                {
                    bool isActiveBucketView = false;
                    if (x.BucketInfo != null)
                    {
                        List<BucketViewBucketInfo> bucketInfos = x.BucketInfo.ToList();
                        bucketInfos.ForEach(item =>
                        {
                            isActiveBucketView = isActiveBucketView || (bucketCollection?.Find(k => k.ID == item.Id).IsActive ?? false);
                        });
                        var info = bucketCollection?.FirstOrDefault(y => y.ID == bucketInfos.FirstOrDefault().Id);
                        if (info != null && !info.IsFreeplay && isActiveBucketView)
                        {
                            bucketViewList.Add(x);
                        }
                    }
                });

                if (bucketViewList != null && bucketViewList.Count > 0)
                {
                    ddlBucket.DataSource = bucketViewList.OrderBy(x => x.DisplayName);
                    ddlBucket.DataTextField = "DisplayName";
                    ddlBucket.DataValueField = "Id";
                    ddlBucket.DataBind();
                    ddlBucket.Items.Insert(0, new ListItem { Text = "-Select-", Value = "-1" });
                }
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindSideList(bool? isActive = null)
        {
            try
            {
                lstPeriodicAwards?.Items.Clear();
                List<PeriodicAward> periodicAwards = _objPeriodicAwardsManager.GetPeriodicGroups();

                if (isActive == true)
                {
                    periodicAwards = periodicAwards?.FindAll(x => x.Active);
                }
                else if (isActive == false)
                {
                    periodicAwards = periodicAwards?.FindAll(x => !x.Active);
                }

                if (periodicAwards != null)
                {
                    lstPeriodicAwards.DataSource = periodicAwards.OrderBy(x => x.Name);
                    lstPeriodicAwards.DataTextField = "Name";
                    lstPeriodicAwards.DataValueField = "ID";
                    lstPeriodicAwards.DataBind();
                }

                //Tooltip for all items of listbox
                foreach (ListItem lst in lstPeriodicAwards?.Items)
                {
                    lst.Attributes.Add("title", lst.Text);
                }
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }


        private void SetPeriodicAward(PeriodicAward periodicAward)
        {
            try
            {
                txtName.Text = periodicAward.Name;
                txtDescription.Text = periodicAward.Description;
                txtStartDate.Text = Convert.ToDateTime(periodicAward.StartDate).ToString("d", new CultureInfo(hidDateFormat.Value));
                txtEndDate.Text = Convert.ToDateTime(periodicAward.EndDate).ToString("d", new CultureInfo(hidDateFormat.Value));
                txtAmount.Text = Convert.ToInt64(periodicAward.Amount).ToString();
                txtThreshold.Text = periodicAward.Threshold.ToString();
                chkActive.Checked = periodicAward.Active;
                ddlPeriodicTimeFrame.SelectedValue = periodicAward.PeriodicTimeframeID.ToString();
                ddlPeriodicType.SelectedValue = periodicAward.PeriodicAwardTypeID.ToString();
                ddlBucket.SelectedValue = periodicAward.BucketViewID.ToString();
                if (periodicAward.PeriodicAwardTypeID != 1)
                {
                    txtMaxCountPerPromotion.Enabled = false;
                    txtMaxCount.Enabled = false;
                    txtMaxCountPerPromotion.Text = string.Empty;
                    txtMaxCount.Text = string.Empty;
                }
                else
                {
                    txtMaxCount.Enabled = true;
                    txtMaxCountPerPromotion.Enabled = true;
                    txtMaxCountPerPromotion.Text = periodicAward.MaxCountPerPromotion.ToString();
                    txtMaxCount.Text = periodicAward.MaxCountPerPeriod.ToString();
                }
                var properties = _objPropertyManager.GetAllProperty(0);

                hdnSelectedProperty.Value = periodicAward.PropertyID;
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void DisplayPeriodicAward(long id)
        {
            try
            {
                ResetPeriodicAward();
                btnBlackout.Enabled = true;
                hidID.Value = Convert.ToString(id);
                var periodicAward = _objPeriodicAwardsManager.GetPeriodicGroups(id);

                if (periodicAward != null)
                {
                    SetPeriodicAward(periodicAward[0]);
                    SelectedPeriodicAward = GetPeriodicAwardModel();
                    SelectedPeriodicAward.ID = periodicAward[0].ID;
                }
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        #endregion

        #region Save / Updated        

        private PeriodicAward GetPeriodicAwardModel()
        {
            try
            {
                var periodicAward = new PeriodicAward
                {
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text
                };

                if (!string.IsNullOrEmpty(ddlBucket.SelectedValue))
                {
                    periodicAward.BucketViewID = Convert.ToInt32(ddlBucket.SelectedValue);
                }

                periodicAward.PropertyID = hdnSelectedProperty.Value;

                if (!string.IsNullOrEmpty(txtThreshold.Text))
                {
                    periodicAward.Threshold = Convert.ToInt64(txtThreshold.Text);
                }

                if (!string.IsNullOrEmpty(txtAmount.Text))
                {
                    periodicAward.Amount = Convert.ToDecimal(txtAmount.Text);
                }

                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    periodicAward.StartDate = Convert.ToDateTime(Convert.ToDateTime(txtStartDate.Text)
                         .ToString("d", new CultureInfo(hidDateFormat.Value)));
                }

                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    periodicAward.EndDate = Convert.ToDateTime(Convert.ToDateTime(txtEndDate.Text)
                         .ToString("d", new CultureInfo(hidDateFormat.Value)));
                }

                periodicAward.Active = chkActive.Checked;

                if (!string.IsNullOrEmpty(ddlPeriodicTimeFrame.SelectedValue))
                {
                    periodicAward.PeriodicTimeframeID = Convert.ToInt64(ddlPeriodicTimeFrame.SelectedValue);
                }

                if (!string.IsNullOrEmpty(ddlPeriodicType.SelectedValue))
                {
                    periodicAward.PeriodicAwardTypeID = Convert.ToInt64(ddlPeriodicType.SelectedValue);
                }

                if (ddlPeriodicType.SelectedValue == "1")
                {
                    periodicAward.MaxCountPerPeriod = Convert.ToInt64(txtMaxCount.Text ?? "0");
                    periodicAward.MaxCountPerPromotion = Convert.ToInt64(txtMaxCountPerPromotion.Text ?? "0");
                }
                else
                {
                    periodicAward.MaxCountPerPeriod = null;
                    periodicAward.MaxCountPerPromotion = null;
                }
                periodicAward.UserID = Convert.ToInt32(Session["LoginUserId"]);

                return periodicAward;
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }

        private bool IsPeriodicAwardPristine()
        {
            bool isPristine = false;
            PeriodicAward periodicAward1 = SelectedPeriodicAward;
            PeriodicAward periodicAward2 = GetPeriodicAwardModel();

            if (periodicAward1 != null && periodicAward2 != null)
            {
                isPristine = (periodicAward1.Name == periodicAward2.Name) &&
                    (periodicAward1.Description == periodicAward2.Description) &&
                    (periodicAward1.BucketViewID == periodicAward2.BucketViewID) &&
                    (periodicAward1.PropertyID == periodicAward2.PropertyID) &&
                    (periodicAward1.Threshold == periodicAward2.Threshold) &&
                    (periodicAward1.Amount == periodicAward2.Amount) &&
                    (periodicAward1.PeriodicTimeframeID == periodicAward2.PeriodicTimeframeID) &&
                    (periodicAward1.PeriodicAwardTypeID == periodicAward2.PeriodicAwardTypeID) &&
                    (periodicAward1.StartDate == periodicAward2.StartDate) &&
                    (periodicAward1.EndDate == periodicAward2.EndDate) &&
                    (periodicAward1.MaxCountPerPeriod == periodicAward2.MaxCountPerPeriod) &&
                    (periodicAward1.MaxCountPerPromotion == periodicAward2.MaxCountPerPromotion) &&
                    (periodicAward1.Active == periodicAward2.Active);
            }

            return isPristine;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidPeriodicAward())
                {
                    //if (IsPeriodicAwardPristine())
                    //{
                    //    lblAwardErrorMsg.ForeColor = Color.Red;
                    //    lblAwardErrorMsg.Text = Localize("NoChangesMessage");
                    //    return;
                    //}

                    PeriodicAward periodicAward = GetPeriodicAwardModel();
                    long result = 0;
                    if (Convert.ToInt64(hidID.Value) > 0)
                    {
                        periodicAward.ID = Convert.ToInt64(hidID.Value);
                        result = _objPeriodicAwardsManager.UpdatePeriodicAward(periodicAward);
                    }
                    else
                    {
                        result = _objPeriodicAwardsManager.InsertPeriodicAward(periodicAward);
                    }
                    if (result > 0)
                    {
                        BindSideList();
                        ddlStatus.SelectedValue = "All";
                        ddlStatus_SelectedIndexChanged(null, null);
                        lstPeriodicAwards.SelectedValue = result.ToString();
                        DisplayPeriodicAward(result);
                        lblAwardErrorMsg.ForeColor = Color.Green;
                        lblAwardErrorMsg.Text = Localize("PeriodicAwardSavedMessage");

                    }
                    else if (result == -1)
                    {
                        lblAwardErrorMsg.ForeColor = Color.Red;
                        lblAwardErrorMsg.Text = Localize("PeriodicAwardExistsErrorMessage");
                    }
                    else
                    {
                        lblAwardErrorMsg.ForeColor = Color.Red;
                        lblAwardErrorMsg.Text = Localize("PeriodicAwardNotSavedMessage");
                    }
                }

            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            PeriodicAwardAction = "Cancel";
            if (!IsPeriodicAwardPristine())
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                if (lstPeriodicAwards != null && !string.IsNullOrEmpty(lstPeriodicAwards.SelectedValue))
                {
                    DisplayPeriodicAward(Convert.ToInt64(lstPeriodicAwards.SelectedValue));
                }
                else
                {
                    ResetPeriodicAward();
                }
            }
        }
        #endregion

        #region Filter Criteria

        protected void lstPeriodicAwards_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                PeriodicAwardAction = "Select";
                //if (!IsPeriodicAwardPristine())
                //{
                //    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
                //}
                //else
                //{
                ID = hidID.Value = lstPeriodicAwards.SelectedValue;
                btnBlackout.Enabled = false;
                if (lstPeriodicAwards != null && lstPeriodicAwards.SelectedIndex >= 0)
                {
                    DisplayPeriodicAward(Convert.ToInt64(lstPeriodicAwards.SelectedValue));
                }
                //}
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void ApplyListBoxFilter()
        {
            try
            {
                lstPeriodicAwards.ClearSelection();
                ResetPeriodicAward();
                switch (ddlStatus.SelectedValue)
                {
                    case "Active":
                        BindSideList(true);
                        break;

                    case "Inactive":
                        BindSideList(false);
                        break;

                    case "All":
                        BindSideList();
                        break;
                }
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        #endregion


        //protected void btnAddAwards_Click(object sender, ImageClickEventArgs e)
        //{

        //}

        protected void btnBlackout_Click(object sender, EventArgs e)
        {
            try
            {
                pnlBlackout.Visible = true;
                pnlPeriodicAwardDetail.Visible = false;
                objEntity = new PeriodicAwardBlackout { PeriodicAwardID = Convert.ToInt64(hidID.Value), Active = true };
                LoadBlackOutDates(objEntity);
                ResetAllFilters();
                EnableDisableBlackoutControls(false);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "eqHeight", "eqHeight();", true);
            }
            catch (Exception ex)
            {
                lblBlackoutErrorMessage.Text = Localize("ErrorMessage");
                lblBlackoutErrorMessage.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        protected void lnkAddNewBlackout_Click(object sender, EventArgs e)
        {
            ResetAll();
            rblistBlackouts.ClearSelection();
            ResetAllFilters();
            EnableDisableBlackoutControls(true);
            txtBlackOutName.Focus();
            DisplayScheduleType();
            chkBlackoutActive.Checked = true;
        }
        protected void ddlScheduleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayScheduleType();
            lblBlackoutErrorMessage.Text = string.Empty;
            ResetAllBlackoutControls();
        }

        private void DisplayScheduleType()
        {
            switch (ddlScheduleType.SelectedItem.Text)
            {
                case "Select":
                    pnlDateTime.Visible = false;
                    pnlDays.Visible = false;
                    break;
                case "Fixed":
                    pnlDateTime.Visible = true;
                    pnlDays.Visible = false;
                    break;
                case "Repeating":
                    pnlDateTime.Visible = false;
                    pnlDays.Visible = true;
                    break;
            }
        }
        protected void linkButtonFilters_Click(object sender, EventArgs e)
        {
            ResetAllFilters();
            ResetAll();
            rblistBlackouts.ClearSelection();

        }
        public void ResetAllFilters()
        {
            txtBlackoutfilter.Text = string.Empty;
            txtStartDateFilter.Text = string.Empty;
            txtEndDateFilter.Text = string.Empty;
            hdnPeriodicAwardBlackOutID.Value = string.Empty;
            txtBlackOutName.Text = string.Empty;
            chkBlackoutStatusActive.Checked = false;
            chkBlackoutStatusInactive.Checked = false;
        }
        public void ResetAll(bool forSchedule = true)
        {

            txtBlackOutName.Text = string.Empty;
            lblBlackoutErrorMessage.Text = string.Empty;
            ddlScheduleType.SelectedValue = "0";
            pnlDays.Visible = false;
            pnlDateTime.Visible = false;
            txtBlackoutStartDate.Text = string.Empty;
            txtStarttime.Text = string.Empty;
            txtBlackoutEndDate.Text = string.Empty;
            txtEndTime.Text = string.Empty;
            if (forSchedule)
            {
                hdnPeriodicAwardBlackOutID.Value = string.Empty;
                rblistBlackouts.ClearSelection();
            }

            chk1.Checked = false;
            txtStartTime1.Text = string.Empty;
            txtEndTime1.Text = string.Empty;
            chk2.Checked = false;
            txtStartTime2.Text = string.Empty;
            txtEndTime2.Text = string.Empty;
            chk3.Checked = false;
            txtStartTime3.Text = string.Empty;
            txtEndTime3.Text = string.Empty;
            chk4.Checked = false;
            txtStartTime4.Text = string.Empty;
            txtEndTime4.Text = string.Empty;
            chk5.Checked = false;
            txtStartTime5.Text = string.Empty;
            txtEndTime5.Text = string.Empty;
            chk6.Checked = false;
            txtStartTime6.Text = string.Empty;
            txtEndTime6.Text = string.Empty;
            chk7.Checked = false;
            txtStartTime7.Text = string.Empty;
            txtEndTime7.Text = string.Empty;
            chkMondayAllDay.Checked = false;
            chkTuesdayAllDay.Checked = false;
            chkWednesdayAllDay.Checked = false;
            chkThursdayAllDay.Checked = false;
            chkFridayAllDay.Checked = false;
            chkSaturdayAllDay.Checked = false;
            chkSundayAllDay.Checked = false;
        }

        protected void ResetAllBlackoutControls()
        {
            txtBlackoutStartDate.Text = string.Empty;
            txtStarttime.Text = string.Empty;
            txtBlackoutEndDate.Text = string.Empty;
            txtEndTime.Text = string.Empty;
            chk1.Checked = false;
            txtStartTime1.Text = string.Empty;
            txtEndTime1.Text = string.Empty;
            chk2.Checked = false;
            txtStartTime2.Text = string.Empty;
            txtEndTime2.Text = string.Empty;
            chk3.Checked = false;
            txtStartTime3.Text = string.Empty;
            txtEndTime3.Text = string.Empty;
            chk4.Checked = false;
            txtStartTime4.Text = string.Empty;
            txtEndTime4.Text = string.Empty;
            chk5.Checked = false;
            txtStartTime5.Text = string.Empty;
            txtEndTime5.Text = string.Empty;
            chk6.Checked = false;
            txtStartTime6.Text = string.Empty;
            txtEndTime6.Text = string.Empty;
            chk7.Checked = false;
            txtStartTime7.Text = string.Empty;
            txtEndTime7.Text = string.Empty;
            chkMondayAllDay.Checked = false;
            chkTuesdayAllDay.Checked = false;
            chkWednesdayAllDay.Checked = false;
            chkThursdayAllDay.Checked = false;
            chkFridayAllDay.Checked = false;
            chkSaturdayAllDay.Checked = false;
            chkSundayAllDay.Checked = false;
        }

        protected void btnBlackoutCancel_Click(object sender, EventArgs e)
        {
            pnlBlackout.Visible = false;
            pnlPeriodicAwardDetail.Visible = true;
            ResetAll();
            EnableDisableBlackoutControls(false);
        }
        protected void btnBlackoutSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Validation())
                {
                    PeriodicAwardBlackout objBlackoutDetails = new PeriodicAwardBlackout();
                    switch (ddlScheduleType.SelectedItem.Text)
                    {
                        case "Fixed":
                            objBlackoutDetails.PeriodicAwardID = Convert.ToInt64(hidID.Value);

                            string dte = txtBlackoutStartDate.Text;
                            string tme = txtStarttime.Text;
                            objBlackoutDetails.StartDate = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            string dtend = txtBlackoutEndDate.Text;
                            string tmeend = txtEndTime.Text;
                            objBlackoutDetails.EndDate = DateTime.Parse(dtend + ' ' + tmeend, CultureInfo.InvariantCulture, DateTimeStyles.None);
                            objBlackoutDetails.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
                            objBlackoutDetails.BlackOutName = txtBlackOutName.Text;
                            objBlackoutDetails.CreatedBy = _objSessionInfo.LoginName;
                            objBlackoutDetails.Active = chkBlackoutActive.Checked;
                            if ((hdnPeriodicAwardBlackOutID.Value != "") && (hdnPeriodicAwardBlackOutID.Value != "0"))
                            {
                                objBlackoutDetails.PeriodicAwardBlackOutID = Convert.ToInt64(hdnPeriodicAwardBlackOutID.Value);
                                objBlackoutDetails.UpdatedBy = _objSessionInfo.LoginName;
                                long result = _objPeriodicAwardsManager.InsertUpdatePeriodicAwardblackout(objBlackoutDetails);
                                if (result > 0)
                                {
                                    objEntity = new PeriodicAwardBlackout { PeriodicAwardID = Convert.ToInt64(hidID.Value), Active = true };
                                    LoadBlackOutDates(objEntity);
                                    ResetAll();
                                    EnableDisableBlackoutControls(false);
                                    lblBlackoutErrorMessage.Text = Localize("BlackoutUpdatedMessage");
                                    lblBlackoutErrorMessage.ForeColor = Color.Green;
                                }
                                else if (result == -1)
                                {
                                    lblBlackoutErrorMessage.Text = Localize("BlackoutExistsErrorMessage");
                                }

                            }
                            else
                            {
                                objBlackoutDetails.CreatedBy = _objSessionInfo.LoginName;
                                long result = _objPeriodicAwardsManager.InsertUpdatePeriodicAwardblackout(objBlackoutDetails);
                                if (result > 0)
                                {
                                    objEntity = new PeriodicAwardBlackout { PeriodicAwardID = Convert.ToInt64(hidID.Value), Active = true };
                                    LoadBlackOutDates(objEntity);
                                    ResetAll();
                                    EnableDisableBlackoutControls(false);
                                    lblBlackoutErrorMessage.Text = Localize("BlackoutSavedMessage");
                                    lblBlackoutErrorMessage.ForeColor = Color.Green;
                                }
                                else if (result == -1)
                                {
                                    lblBlackoutErrorMessage.Text = Localize("BlackoutExistsErrorMessage");
                                }

                            }
                            break;
                        case "Repeating":

                            objBlackoutDetails.PeriodicAwardID = Convert.ToInt64(hidID.Value);
                            objBlackoutDetails.BlackOutName = txtBlackOutName.Text;
                            objBlackoutDetails.Active = chkBlackoutActive.Checked;

                            if ((hdnPeriodicAwardBlackOutID.Value != "") && (hdnPeriodicAwardBlackOutID.Value != "0"))
                            {
                                objBlackoutDetails.PeriodicAwardBlackOutID = Convert.ToInt64(hdnPeriodicAwardBlackOutID.Value);
                                objBlackoutDetails.UpdatedBy = _objSessionInfo.LoginName;
                                objBlackoutDetails.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
                                if (txtStartTime1.Text != "")
                                    objBlackoutDetails.MondayStart = Convert.ToDateTime(txtStartTime1.Text);
                                if (txtEndTime1.Text != "")
                                    objBlackoutDetails.MondayEnd = Convert.ToDateTime(txtEndTime1.Text);
                                if (txtStartTime2.Text != "")
                                    objBlackoutDetails.TuesdayStart = Convert.ToDateTime(txtStartTime2.Text);
                                if (txtEndTime2.Text != "")
                                    objBlackoutDetails.TuesdayEnd = Convert.ToDateTime(txtEndTime2.Text);
                                if (txtStartTime3.Text != "")
                                    objBlackoutDetails.WednesdayStart = Convert.ToDateTime(txtStartTime3.Text);
                                if (txtEndTime3.Text != "")
                                    objBlackoutDetails.WednesdayEnd = Convert.ToDateTime(txtEndTime3.Text);
                                if (txtStartTime4.Text != "")
                                    objBlackoutDetails.ThursdayStart = Convert.ToDateTime(txtStartTime4.Text);
                                if (txtEndTime4.Text != "")
                                    objBlackoutDetails.ThursdayEnd = Convert.ToDateTime(txtEndTime4.Text);
                                if (txtStartTime5.Text != "")
                                    objBlackoutDetails.FridayStart = Convert.ToDateTime(txtStartTime5.Text);
                                if (txtEndTime5.Text != "")
                                    objBlackoutDetails.FridayEnd = Convert.ToDateTime(txtEndTime5.Text);
                                if (txtStartTime6.Text != "")
                                    objBlackoutDetails.SaturdayStart = Convert.ToDateTime(txtStartTime6.Text);
                                if (txtEndTime6.Text != "")
                                    objBlackoutDetails.SaturdayEnd = Convert.ToDateTime(txtEndTime6.Text);
                                if (txtStartTime7.Text != "")
                                    objBlackoutDetails.SundayStart = Convert.ToDateTime(txtStartTime7.Text);
                                if (txtEndTime7.Text != "")
                                    objBlackoutDetails.SundayEnd = Convert.ToDateTime(txtEndTime7.Text);

                                objBlackoutDetails.MondayEnabled = chk1.Checked;
                                objBlackoutDetails.TuesdayEnabled = chk2.Checked;
                                objBlackoutDetails.WednesdayEnabled = chk3.Checked;
                                objBlackoutDetails.ThursdayEnabled = chk4.Checked;
                                objBlackoutDetails.FridayEnabled = chk5.Checked;
                                objBlackoutDetails.SaturdayEnabled = chk6.Checked;
                                objBlackoutDetails.SundayEnabled = chk7.Checked;
                                objBlackoutDetails.MondayAllday = chkMondayAllDay.Checked;
                                objBlackoutDetails.TuesdayAllDay = chkTuesdayAllDay.Checked;
                                objBlackoutDetails.WednesdayAllDay = chkWednesdayAllDay.Checked;
                                objBlackoutDetails.ThursdayAllDay = chkThursdayAllDay.Checked;
                                objBlackoutDetails.FridayAllDay = chkFridayAllDay.Checked;
                                objBlackoutDetails.SaturdayAllDay = chkSaturdayAllDay.Checked;
                                objBlackoutDetails.SundayAllDay = chkSundayAllDay.Checked;
                                long result = _objPeriodicAwardsManager.InsertUpdatePeriodicAwardblackout(objBlackoutDetails);
                                if (result > 0)
                                {
                                    objEntity = new PeriodicAwardBlackout { PeriodicAwardID = Convert.ToInt64(hidID.Value), Active = true };
                                    LoadBlackOutDates(objEntity);
                                    ResetAll();
                                    EnableDisableBlackoutControls(false);
                                    lblBlackoutErrorMessage.Text = Localize("BlackoutUpdatedMessage");
                                    lblBlackoutErrorMessage.ForeColor = Color.Green;
                                }
                                else if (result == -1)
                                {
                                    lblBlackoutErrorMessage.Text = Localize("BlackoutExistsErrorMessage");
                                }
                            }
                            else
                            {
                                objBlackoutDetails.CreatedBy = _objSessionInfo.LoginName;
                                objBlackoutDetails.ScheduleType = Convert.ToInt64(ddlScheduleType.SelectedValue);
                                if (txtStartTime1.Text != "")
                                    objBlackoutDetails.MondayStart = Convert.ToDateTime(txtStartTime1.Text);
                                if (txtEndTime1.Text != "")
                                    objBlackoutDetails.MondayEnd = Convert.ToDateTime(txtEndTime1.Text);
                                if (txtStartTime2.Text != "")
                                    objBlackoutDetails.TuesdayStart = Convert.ToDateTime(txtStartTime2.Text);
                                if (txtEndTime2.Text != "")
                                    objBlackoutDetails.TuesdayEnd = Convert.ToDateTime(txtEndTime2.Text);
                                if (txtStartTime3.Text != "")
                                    objBlackoutDetails.WednesdayStart = Convert.ToDateTime(txtStartTime3.Text);
                                if (txtEndTime3.Text != "")
                                    objBlackoutDetails.WednesdayEnd = Convert.ToDateTime(txtEndTime3.Text);
                                if (txtStartTime4.Text != "")
                                    objBlackoutDetails.ThursdayStart = Convert.ToDateTime(txtStartTime4.Text);
                                if (txtEndTime4.Text != "")
                                    objBlackoutDetails.ThursdayEnd = Convert.ToDateTime(txtEndTime4.Text);
                                if (txtStartTime5.Text != "")
                                    objBlackoutDetails.FridayStart = Convert.ToDateTime(txtStartTime5.Text);
                                if (txtEndTime5.Text != "")
                                    objBlackoutDetails.FridayEnd = Convert.ToDateTime(txtEndTime5.Text);
                                if (txtStartTime6.Text != "")
                                    objBlackoutDetails.SaturdayStart = Convert.ToDateTime(txtStartTime6.Text);
                                if (txtEndTime6.Text != "")
                                    objBlackoutDetails.SaturdayEnd = Convert.ToDateTime(txtEndTime6.Text);
                                if (txtStartTime7.Text != "")
                                    objBlackoutDetails.SundayStart = Convert.ToDateTime(txtStartTime7.Text);
                                if (txtEndTime7.Text != "")
                                    objBlackoutDetails.SundayEnd = Convert.ToDateTime(txtEndTime7.Text);
                                objBlackoutDetails.MondayEnabled = chk1.Checked;
                                objBlackoutDetails.TuesdayEnabled = chk2.Checked;
                                objBlackoutDetails.WednesdayEnabled = chk3.Checked;
                                objBlackoutDetails.ThursdayEnabled = chk4.Checked;
                                objBlackoutDetails.FridayEnabled = chk5.Checked;
                                objBlackoutDetails.SaturdayEnabled = chk6.Checked;
                                objBlackoutDetails.SundayEnabled = chk7.Checked;
                                objBlackoutDetails.MondayAllday = chkMondayAllDay.Checked;
                                objBlackoutDetails.TuesdayAllDay = chkTuesdayAllDay.Checked;
                                objBlackoutDetails.WednesdayAllDay = chkWednesdayAllDay.Checked;
                                objBlackoutDetails.ThursdayAllDay = chkThursdayAllDay.Checked;
                                objBlackoutDetails.FridayAllDay = chkFridayAllDay.Checked;
                                objBlackoutDetails.SaturdayAllDay = chkSaturdayAllDay.Checked;
                                objBlackoutDetails.SundayAllDay = chkSundayAllDay.Checked;
                                long result = _objPeriodicAwardsManager.InsertUpdatePeriodicAwardblackout(objBlackoutDetails);
                                if (result > 0)
                                {
                                    objEntity = new PeriodicAwardBlackout { PeriodicAwardID = Convert.ToInt64(hidID.Value), Active = true };
                                    LoadBlackOutDates(objEntity);
                                    ResetAll();
                                    EnableDisableBlackoutControls(false);
                                    lblBlackoutErrorMessage.Text = Localize("BlackoutSavedMessage");
                                    lblBlackoutErrorMessage.ForeColor = Color.Green;
                                }
                                else if (result == -1)
                                {
                                    lblBlackoutErrorMessage.Text = Localize("BlackoutExistsErrorMessage");
                                }
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                lblBlackoutErrorMessage.Text = Localize("ErrorMessage");
            }

        }
        private bool Validation()
        {
            if (FormValidator.IsRequired(txtBlackOutName, lblBlackoutErrorMessage, Localize("BlackoutNameLabel")))
                return false;

            if (ddlScheduleType.SelectedValue == "0")
            {
                lblBlackoutErrorMessage.Text = Localize("BlackoutTypeRequiredMessage");
                return false;
            }
            switch (ddlScheduleType.SelectedItem.Text)
            {
                case "Fixed":
                    if (FormValidator.IsRequired(txtBlackoutStartDate, lblBlackoutErrorMessage, Localize("StartDateLabel"))) return false;
                    if (FormValidator.IsRequired(txtStarttime, lblBlackoutErrorMessage, Localize("StartTimeLabel"))) return false;
                    if (FormValidator.IsRequired(txtBlackoutEndDate, lblBlackoutErrorMessage, Localize("EndDateLabel"))) return false;
                    if (FormValidator.IsRequired(txtEndTime, lblBlackoutErrorMessage, Localize("EndTimeLabel"))) return false;

                    if (FormValidator.IsValidDateTime(txtStarttime, Localize("StartTimeLabel"), lblBlackoutErrorMessage)) return false;
                    if (FormValidator.IsValidDateTime(txtEndTime, Localize("EndTimeLabel"), lblBlackoutErrorMessage)) return false;

                    string dte = txtBlackoutStartDate.Text;
                    string tme = txtStarttime.Text;
                    DateTime StartDate = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    string dtend = txtBlackoutEndDate.Text;
                    string tmeend = txtEndTime.Text;
                    DateTime EndDate = DateTime.Parse(dtend + ' ' + tmeend, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    if (StartDate < Convert.ToDateTime(txtStartDate.Text))
                    {
                        lblBlackoutErrorMessage.Text = Localize("BlackoutStartDateGreaterErrorMessage");
                        return false;
                    }
                    if (EndDate > Convert.ToDateTime(txtEndDate.Text))
                    {
                        lblBlackoutErrorMessage.Text = Localize("BlackoutEndDateLessErrorMessage");
                        return false;
                    }
                    if (StartDate >= EndDate)
                    {
                        lblBlackoutErrorMessage.Text = Localize("BlackoutEndDateGreaterErrorMessage");
                        return false;
                    }

                    break;
                case "Repeating":
                    if (chk1.Checked)
                    {
                        if (txtStartTime1.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("MondayStartTimeErrorMessage");
                            return false;
                        }
                        if (txtEndTime1.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("MondayEndTimeErrorMessage");
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime1.Text != "") || (txtEndTime1.Text != ""))
                        {
                            lblBlackoutErrorMessage.Text = Localize("MondayCheckboxErrorMessage");
                            return false;
                        }
                    }
                    if (chk2.Checked)
                    {
                        if (txtStartTime2.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("TuesdayStartTimeErrorMessage");
                            return false;
                        }
                        if (txtEndTime2.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("TuesdayEndTimeErrorMessage");
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime2.Text != "") || (txtEndTime2.Text != ""))
                        {
                            lblBlackoutErrorMessage.Text = Localize("TuesdayCheckboxErrorMessage");
                            return false;
                        }
                    }

                    if (chk3.Checked)
                    {
                        if (txtStartTime3.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("WednesdayStartTimeErrorMessage");
                            return false;
                        }
                        if (txtEndTime3.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("WednesdayEndTimeErrorMessage");
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime3.Text != "") || (txtEndTime3.Text != ""))
                        {
                            lblBlackoutErrorMessage.Text = Localize("WednesdayCheckboxErrorMessage");
                            return false;
                        }
                    }
                    if (chk4.Checked)
                    {
                        if (txtStartTime4.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("ThursdayStartTimeErrorMessage");
                            return false;
                        }
                        if (txtEndTime4.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("ThursdayEndTimeErrorMessage");
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime4.Text != "") || (txtEndTime4.Text != ""))
                        {
                            lblBlackoutErrorMessage.Text = Localize("ThursdayCheckboxErrorMessage");
                            return false;
                        }
                    }
                    if (chk5.Checked)
                    {
                        if (txtStartTime5.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("FridayStartTimeErrorMessage");
                            return false;
                        }
                        if (txtEndTime5.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("FridayEndTimeErrorMessage");
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime5.Text != "") || (txtEndTime5.Text != ""))
                        {
                            lblBlackoutErrorMessage.Text = Localize("FridayCheckboxErrorMessage");
                            return false;
                        }
                    }
                    if (chk6.Checked)
                    {
                        if (txtStartTime6.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("SaturdayStartTimeErrorMessage");
                            return false;
                        }
                        if (txtEndTime6.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("SaturdayEndTimeErrorMessage");
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime6.Text != "") || (txtEndTime6.Text != ""))
                        {
                            lblBlackoutErrorMessage.Text = Localize("SaturdayCheckboxErrorMessage");
                            return false;
                        }
                    }
                    if (chk7.Checked)
                    {
                        if (txtStartTime7.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("SundayStartTimeErrorMessage");
                            return false;
                        }
                        if (txtEndTime7.Text == "")
                        {
                            lblBlackoutErrorMessage.Text = Localize("SundayEndTimeErrorMessage");
                            return false;
                        }
                    }
                    else
                    {
                        if ((txtStartTime7.Text != "") || (txtEndTime7.Text != ""))
                        {
                            lblBlackoutErrorMessage.Text = Localize("SundayCheckboxErrorMessage");
                            return false;
                        }
                    }

                    if (!(chk1.Checked || chk2.Checked || chk3.Checked || chk4.Checked || chk5.Checked || chk6.Checked || chk7.Checked))
                    {
                        lblBlackoutErrorMessage.Text = Localize("NoDayErrorMessage");
                        return false;
                    }
                    if (chk1.Checked && FormValidator.IsValidFromTo(txtStartTime1, txtEndTime1, "Monday Time", lblBlackoutErrorMessage)) return false;
                    if (chk2.Checked && FormValidator.IsValidFromTo(txtStartTime2, txtEndTime2, "Tuesday Time", lblBlackoutErrorMessage)) return false;
                    if (chk3.Checked && FormValidator.IsValidFromTo(txtStartTime3, txtEndTime3, "Wednesday Time", lblBlackoutErrorMessage)) return false;
                    if (chk4.Checked && FormValidator.IsValidFromTo(txtStartTime4, txtEndTime4, "Thursday Time", lblBlackoutErrorMessage)) return false;
                    if (chk5.Checked && FormValidator.IsValidFromTo(txtStartTime5, txtEndTime5, "Friday Time", lblBlackoutErrorMessage)) return false;
                    if (chk6.Checked && FormValidator.IsValidFromTo(txtStartTime6, txtEndTime6, "Saturday Time", lblBlackoutErrorMessage)) return false;
                    if (chk7.Checked && FormValidator.IsValidFromTo(txtStartTime7, txtEndTime7, "Sunday Time", lblBlackoutErrorMessage)) return false;
                    break;
            }
            return true;
        }
        protected void rblistBlackouts_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                long BlackOutID = 0;
                EnableDisableBlackoutControls(true);
                BlackOutID = Convert.ToInt64(rblistBlackouts.SelectedValue);
                if (BlackOutID > 0)
                {
                    ResetAll(false);
                    ResetAllFilters();
                    DataSet dsBlackOutOfferDetails = new DataSet();
                    hdnPeriodicAwardBlackOutID.Value = Convert.ToString(BlackOutID);
                    objEntity = new PeriodicAwardBlackout { PeriodicAwardID = Convert.ToInt64(hidID.Value), PeriodicAwardBlackOutID = Convert.ToInt64(hdnPeriodicAwardBlackOutID.Value) };

                    dsBlackOutOfferDetails = _objPeriodicAwardsManager.GetPeriodicAwardBlackout(objEntity);
                    if (dsBlackOutOfferDetails != null && dsBlackOutOfferDetails.Tables.Count > 0)
                    {
                        ddlScheduleType.SelectedValue = dsBlackOutOfferDetails.Tables[0].Rows[0]["ScheduleType"].ToString();
                        txtBlackOutName.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["BlackoutName"].ToString();
                        chkBlackoutActive.Checked = Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["Active"]) == true ? true : false;
                        if (dsBlackOutOfferDetails.Tables[0].Rows[0]["ScheduleType"].ToString() == "1")
                        {
                            pnlDateTime.Visible = true;
                            pnlDays.Visible = false;
                            txtBlackoutStartDate.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["StartDate"]).ToString("d", new CultureInfo(hidDateFormat.Value));
                            txtStarttime.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["StartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["StartDate"]).ToShortTimeString();
                            txtBlackoutEndDate.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["EndDate"]).ToString("d", new CultureInfo(hidDateFormat.Value));
                            txtEndTime.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["EndDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["EndDate"]).ToShortTimeString();
                        }
                        else
                        {
                            pnlDateTime.Visible = false;
                            pnlDays.Visible = true;

                            chk1.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayEnabled"]);
                            txtStartTime1.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayStart"].ToString()).ToShortTimeString();
                            txtEndTime1.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayEnd"].ToString()).ToShortTimeString();

                            chk2.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayEnabled"]);
                            txtStartTime2.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayStart"].ToString()).ToShortTimeString();
                            txtEndTime2.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayEnd"].ToString()).ToShortTimeString();

                            chk3.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayEnabled"]);
                            txtStartTime3.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayStart"].ToString()).ToShortTimeString();
                            txtEndTime3.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayEnd"].ToString()).ToShortTimeString();

                            chk4.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayEnabled"]);
                            txtStartTime4.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayStart"].ToString()).ToShortTimeString();
                            txtEndTime4.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayEnd"].ToString()).ToShortTimeString();

                            chk5.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayEnabled"]);
                            txtStartTime5.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayStart"].ToString()).ToShortTimeString();
                            txtEndTime5.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayEnd"].ToString()).ToShortTimeString();

                            chk6.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayEnabled"]);
                            txtStartTime6.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayStart"].ToString()).ToShortTimeString();
                            txtEndTime6.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayEnd"].ToString()).ToShortTimeString();

                            chk7.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayEnabled"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayEnabled"]);
                            txtStartTime7.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayStart"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayStart"].ToString()).ToShortTimeString();
                            txtEndTime7.Text = dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayEnd"] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayEnd"].ToString()).ToShortTimeString();

                            chkMondayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["MondayAllDay"]);
                            chkTuesdayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["TuesdayAllDay"]);
                            chkWednesdayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["WednesdayAllDay"]);
                            chkThursdayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["ThursdayAllDay"]);
                            chkFridayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["FridayAllDay"]);
                            chkSaturdayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["SaturdayAllDay"]);
                            chkSundayAllDay.Checked = dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayAllDay"] != DBNull.Value && Convert.ToBoolean(dsBlackOutOfferDetails.Tables[0].Rows[0]["SundayAllDay"]);
                        }
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "OfferBlackOut", "disableTexboxes();", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("rblistSegment_SelectedIndexChanged", "ManageMasterOfferBlackouts", ex.Message);

            }

        }
        private void LoadBlackOutDates(PeriodicAwardBlackout objPeriodicDetails)
        {
            try
            {
                DataSet dsBlackOutPeriodicAwards = _objPeriodicAwardsManager.GetPeriodicAwardBlackout(objPeriodicDetails);
                if (dsBlackOutPeriodicAwards != null && dsBlackOutPeriodicAwards.Tables[0].Rows.Count > 0)
                {
                    rblistBlackouts.DataSource = dsBlackOutPeriodicAwards;
                    rblistBlackouts.DataValueField = "BlackOutDateID";
                    rblistBlackouts.DataTextField = "BlackoutName";
                    rblistBlackouts.DataBind();
                }
                else
                {

                    rblistBlackouts.DataSource = null;
                    rblistBlackouts.DataBind();
                    rblistBlackouts.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadBlackOutDates", "ManagePeriodicAwards", ex.Message);
            }
        }

        protected void linkbtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                PeriodicAwardBlackout objPeriodicDetails = new PeriodicAwardBlackout();
                objPeriodicDetails.PeriodicAwardID = Convert.ToInt64(hidID.Value);
                objPeriodicDetails.BlackOutName = txtBlackoutfilter.Text == string.Empty ? "" : txtBlackoutfilter.Text;
                objPeriodicDetails.StartDate = txtStartDateFilter.Text == string.Empty ? (DateTime?)null : Convert.ToDateTime(txtStartDateFilter.Text);
                objPeriodicDetails.EndDate = txtEndDateFilter.Text == string.Empty ? (DateTime?)null : Convert.ToDateTime(txtEndDateFilter.Text);
                if (chkBlackoutStatusInactive.Checked && chkBlackoutStatusActive.Checked)
                    objPeriodicDetails.Active = null;
                else if (chkBlackoutStatusActive.Checked)
                    objPeriodicDetails.Active = true;
                else if (chkBlackoutStatusInactive.Checked)
                    objPeriodicDetails.Active = false;

                LoadBlackOutDates(objPeriodicDetails);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("linkbtnSearch_Click", "ManagePeriodicAwards", ex.Message);

            }
        }

        private void EnableDisableBlackoutControls(bool isControlEnabled)
        {
            pnlPeriodicBlackout.Enabled = isControlEnabled;
            btnCancel.Enabled = true;
            btnBlackoutSave.Enabled = isControlEnabled;
        }

        protected void btnDialogCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
            if (SelectedPeriodicAward == null || SelectedPeriodicAward.ID <= 0)
            {
                lstPeriodicAwards.ClearSelection();
            }
            else
            {
                lstPeriodicAwards.SelectedValue = SelectedPeriodicAward.ID.ToString();
            }
            upnlPeriodicAward.Update();
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
                switch (PeriodicAwardAction)
                {
                    case "Add":
                        ResetPeriodicAward();
                        lstPeriodicAwards.ClearSelection();
                        break;

                    case "Select":
                        ID = hidID.Value = lstPeriodicAwards.SelectedValue;
                        btnBlackout.Enabled = false;
                        if (lstPeriodicAwards != null && lstPeriodicAwards.SelectedIndex >= 0)
                        {
                            DisplayPeriodicAward(Convert.ToInt64(lstPeriodicAwards.SelectedValue));
                        }
                        break;

                    case "Cancel":
                        if (lstPeriodicAwards != null && !string.IsNullOrEmpty(lstPeriodicAwards.SelectedValue))
                        {
                            DisplayPeriodicAward(Convert.ToInt64(lstPeriodicAwards.SelectedValue));
                        }
                        else
                        {
                            ResetPeriodicAward();
                        }
                        break;

                    case "PeriodicAward":
                        Response.Redirect("ManagePeriodicAwards.aspx");
                        break;

                    case "Multiplier":
                        Response.Redirect("ManageMultiplier.aspx");
                        break;

                    case "ReprocessMultiplier":
                        Response.Redirect("ReprocessPointMultiplier.aspx");
                        break;
                }
                upnlPeriodicAward.Update();
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void btnPeriodicAward_Click(object sender, EventArgs e)
        {
            PeriodicAwardAction = "PeriodicAward";
            if (!IsPeriodicAwardPristine())
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                Response.Redirect("ManagePeriodicAwards.aspx");
            }
        }

        protected void btnMultiplier_Click(object sender, EventArgs e)
        {
            PeriodicAwardAction = "Multiplier";
            //if (!IsPeriodicAwardPristine())
            //{
            //    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            //}
            //else
            //{
                Response.Redirect("ManageMultiplier.aspx");
            //}
        }

        protected void btnReprocessMultiplier_Click(object sender, EventArgs e)
        {
            PeriodicAwardAction = "ReprocessMultiplier";
            if (!IsPeriodicAwardPristine())
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                Response.Redirect("ReprocessPointMultiplier.aspx");
            }
        }

        protected void btnAddAwards_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_objGroupPermission.EDITPERIODICAWARD)
                {
                    ScriptManager.RegisterStartupScript(Page, GetType(), "ManagePeriodicAward", "PumaMessage('" + "User does not have permissions to add Periodic Award" + "', 'Manage Periodic Award');", true);
                    return;
                }
                PeriodicAwardAction = "Add";
                if (!IsPeriodicAwardPristine())
                {
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
                }
                else
                {
                    ResetPeriodicAward();
                    lstPeriodicAwards.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                lblAwardErrorMsg.ForeColor = Color.Red;
                lblAwardErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
    }
}