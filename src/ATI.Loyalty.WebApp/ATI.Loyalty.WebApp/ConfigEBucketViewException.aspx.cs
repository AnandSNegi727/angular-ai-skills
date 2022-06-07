using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.Messages.Request;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using OutletStatusEnum = ATI.Loyalty.Common.Shared.BucketApiEnums.OutletStatus;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigEBucketViewException : BasePage
    {
        #region " Varible, Properties and ViewState "

        private int _bucketViewID;

        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo;

        private const string LBL_TIERID = "lblTierID";
        private const string LBL_TIERName = "lblTierName";
        private const string TXT_MULTIPLIER = "txtMultiplier";
        private const string TXT_MINREDEMPRIONTRANSVALUE = "txtMinRedemptionTransValue";
        private const string TXT_MAXREDEMPTIONTRANSVALUE = "txtMaxRedemptionTransValue";
        private const string TXT_MAXDAILYREDEMPTIONVALUE = "txtMaxDailyRedemptionValue";
        private const string CONFIG_BUCKET_VIEW_EXCEPTION = "ConfigEBucketViewException";
        private const string SCHEDULE_TYPE_FIXED = "Fixed";
        private const string SCHEDULE_TYPE_REPEATING = "Repeating";
        private const string DateFormat = "MM/dd/yyyy";
        private const string TimeFormat = "hh:mm tt";
        private const string MenuName = "CONFIGBUCKETVIEW";

        private BucketLookup LookupsData
        {
            get => (BucketLookup)ViewState["LookupsData"];
            set => ViewState["LookupsData"] = value;
        }

        private long SessionUserId => Convert.ToInt64(Session["LoginUserId"]);
        private string ConnectionString { get; } =
            ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
        private BucketApiAccessLayer PostAccessLayer => new BucketApiAccessLayer(ConnectionString, SessionUserId, Convert.ToInt64(hidMenuID.Value));

        private List<Outlet> AllOutlets
        {
            get => (ViewState["AllOutlets"] != null) ? (List<Outlet>)ViewState["AllOutlets"] : new List<Outlet>();
            set => ViewState["AllOutlets"] = value;
        }

        private List<TypeInfo> AllProperties
        {
            get
            {
                return (ViewState["AllProperties"] != null) ? (List<TypeInfo>)ViewState["AllProperties"] : new List<TypeInfo>();
            }
            set
            {
                ViewState["AllProperties"] = value;
            }
        }

        private List<BucketViewException> AllExceptions
        {
            get
            {
                return (ViewState["AllExceptions"] != null) ? (List<BucketViewException>)ViewState["AllExceptions"] : new List<BucketViewException>();
            }
            set
            {
                ViewState["AllExceptions"] = value;
            }
        }

        private List<EBTier> AllTiers
        {
            get
            {
                return (ViewState["AllTiers"] != null) ? (List<EBTier>)ViewState["AllTiers"] : new List<EBTier>();
            }
            set
            {
                ViewState["AllTiers"] = value;
            }
        }

        private List<BucketViewTierInfo> AllBucketViewTiers
        {
            get
            {
                return (ViewState["AllBucketViewTiers"] != null) ? (List<BucketViewTierInfo>)ViewState["AllBucketViewTiers"] : new List<BucketViewTierInfo>();
            }
            set
            {
                ViewState["AllBucketViewTiers"] = value;
            }
        }

        private string ViewException_Action
        {
            get
            {
                return (ViewState["ViewException_Action"] != null) ? (string)ViewState["ViewException_Action"] : null;
            }
            set
            {
                ViewState["ViewException_Action"] = value;
            }
        }

        private BucketViewException SelectedException
        {
            get
            {
                return (ViewState["SelectedException"] != null) ? (BucketViewException)ViewState["SelectedException"] : null;
            }
            set
            {
                ViewState["SelectedException"] = value;
            }
        }

        private AddScheduleExceptionRequestMessage SelectedSchedule
        {
            get
            {
                return (ViewState["SelectedSchedule"] != null) ? (AddScheduleExceptionRequestMessage)ViewState["SelectedSchedule"] : null;
            }
            set
            {
                ViewState["SelectedSchedule"] = value;
            }
        }

        private BucketViewExceptionProperty SelectedProperty
        {
            get
            {
                return (ViewState["SelectedProperty"] != null) ? (BucketViewExceptionProperty)ViewState["SelectedProperty"] : null;
            }
            set
            {
                ViewState["SelectedProperty"] = value;
            }
        }

        private BucketViewExceptionRedemption SelectedRedemption
        {
            get
            {
                return (ViewState["SelectedRedemption"] != null) ? (BucketViewExceptionRedemption)ViewState["SelectedRedemption"] : null;
            }
            set
            {
                ViewState["SelectedRedemption"] = value;
            }
        }

        private BucketViewExceptionOutlet SelectedOutlet
        {
            get
            {
                return (ViewState["SelectedOutlet"] != null) ? (BucketViewExceptionOutlet)ViewState["SelectedOutlet"] : null;
            }
            set
            {
                ViewState["SelectedOutlet"] = value;
            }
        }

        #endregion 

        #region " Page level Common Function's "

        /// <summary>
        /// Handles the Load event of the Page control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objSessionInfo = (SessionInfo)Session["UserSessionData"];
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    else
                    {
                        objGroupPermission = new GroupPermissionInfo();
                        objSessionInfo = new SessionInfo();
                        objSessionInfo.LoginName = "TEST";
                    }
                    if (Session["PlayerId"] != null)
                    {
                        Session["PlayerId"] = null;
                    }
                    if (string.IsNullOrEmpty(Request["ID"]))
                    {
                        Response.Redirect("ConfigBucketView.aspx");
                    }
                    else
                    {
                        if (!Int32.TryParse(Request["ID"], out _bucketViewID))
                        {
                            Response.Redirect("ConfigBucketView.aspx");
                        }
                        hidBucketViewID.Value = Request["ID"];
                    }
                    ResetTabs();
                    btnException.AddCssClass("active");
                    pnlManageExceptionTab.Visible = true;
                    pnlExceptionCmd.Visible = true;
                    EnableDisableEarningSource(chkEarningSource.Checked);
                    BindEarningSourceRatingType();
                    BindException();
                    SetAccessMenuID();
                    SetEBPermissions();
                    ResetExceptionTier();
                    SelectedException = GetBucketViewExceptionModel();
                }

                ResetFilters();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnReturnToBucketView control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnReturnToBucketView_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Return";
            Response.Redirect("ConfigBucketView.aspx?Child=51&bid=" + hidBucketViewID.Value);

        }

        /// <summary>
        /// Handles the Click event of the btnCancel_Yes control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnCancel_Yes_Click(object sender, EventArgs e)
        {
            try
            {
                switch (ViewException_Action)
                {
                    case "Exception":
                        ResetTabs();
                        pnlManageExceptionTab.Visible = true;
                        pnlExceptionCmd.Visible = true;
                        btnException.AddCssClass("active");
                        if (lstBucketViewException != null && !string.IsNullOrEmpty(lstBucketViewException.SelectedValue))
                        {
                            DisplayException(Convert.ToInt32(lstBucketViewException.SelectedValue));
                        }
                        else
                        {
                            ResetException();
                        }
                        break;

                    case "Schedule":
                        if (lstBucketViewException != null && !string.IsNullOrEmpty(lstBucketViewException.SelectedValue) && Convert.ToInt32(lstBucketViewException.SelectedValue) > 0)
                        {
                            ResetTabs();
                            pnlManageScheduleTab.Visible = true;
                            pnlManageScheduleCommand.Visible = true;
                            btnSchedule.AddCssClass("active");
                            DisplaySchedule(Convert.ToInt32(lstBucketViewException.SelectedValue));
                        }
                        else
                        {
                            lblExceptionMsg.Text = (string)GetLocalResourceObject("NoExceptionSelectMessage");
                            lblExceptionMsg.ForeColor = Color.Red;
                        }
                        break;

                    case "Property":
                        if (lstBucketViewException != null && !string.IsNullOrEmpty(lstBucketViewException.SelectedValue) && Convert.ToInt32(lstBucketViewException.SelectedValue) > 0)
                        {
                            ResetTabs();
                            pnlManagePropertyTab.Visible = true;
                            pnlManagePropertyCommand.Visible = true;
                            btnProperty.AddCssClass("active");
                            DisplayProperty(Convert.ToInt32(lstBucketViewException.SelectedValue));
                        }
                        else
                        {
                            lblExceptionMsg.Text = (string)GetLocalResourceObject("NoExceptionSelectMessage");
                            lblExceptionMsg.ForeColor = Color.Red;
                        }
                        break;

                    case "Outlet":
                        if (lstBucketViewException != null && !string.IsNullOrEmpty(lstBucketViewException.SelectedValue) && Convert.ToInt32(lstBucketViewException.SelectedValue) > 0)
                        {
                            ResetTabs();
                            pnlManageOutletTab.Visible = true;
                            pnlManageOutletCommand.Visible = true;
                            btnOutlet.AddCssClass("active");
                            DisplayOutlet(Convert.ToInt32(lstBucketViewException.SelectedValue));
                        }
                        else
                        {
                            lblExceptionMsg.Text = (string)GetLocalResourceObject("NoExceptionSelectMessage");
                            lblExceptionMsg.ForeColor = Color.Red;
                        }
                        break;

                    case "Redemption":
                        if (lstBucketViewException != null && !string.IsNullOrEmpty(lstBucketViewException.SelectedValue) && Convert.ToInt32(lstBucketViewException.SelectedValue) > 0)
                        {
                            ResetTabs();
                            pnlManageRedemption.Visible = true;
                            pnlRdmpCmd.Visible = true;
                            btnRedemption.AddCssClass("active");
                            DisplayRedemption(Convert.ToInt32(lstBucketViewException.SelectedValue));
                        }
                        else
                        {
                            lblExceptionMsg.Text = (string)GetLocalResourceObject("NoExceptionSelectMessage");
                            lblExceptionMsg.ForeColor = Color.Red;
                        }
                        break;

                    case "Add":
                        ResetTabs();
                        ResetException();
                        pnlManageExceptionTab.Visible = true;
                        pnlExceptionCmd.Visible = true;
                        btnException.AddCssClass("active");
                        lstBucketViewException.ClearSelection();
                        break;

                    case "Select":
                        ResetTabs();
                        pnlManageExceptionTab.Visible = true;
                        pnlExceptionCmd.Visible = true;
                        btnException.AddCssClass("active");
                        DisplayException(Convert.ToInt32(lstBucketViewException.SelectedValue));
                        break;

                    case "Return":
                        Response.Redirect("ConfigBucketView.aspx");
                        break;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel_No control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnCancel_No_Click(object sender, EventArgs e)
        {
            if (SelectedException == null || SelectedException.BucketViewExceptionID == 0)
            {
                lstBucketViewException.ClearSelection();
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlStatus control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetTabs();
            btnException.AddCssClass("active");
            pnlManageExceptionTab.Visible = true;
            pnlExceptionCmd.Visible = true;

            var list = new List<BucketViewException>();
            list.AddRange(AllExceptions);
            if (list != null)
            {
                if (ddlStatus.SelectedValue == "Active")
                {
                    list = list.FindAll(x => x.IsActive == true);
                }
                else if (ddlStatus.SelectedValue == "Inactive")
                {
                    list = list.FindAll(x => x.IsActive == false);
                }
                list = list?.OrderBy(x => x.ExceptionName).ToList();
                lstBucketViewException.DataSource = list;
                lstBucketViewException.DataTextField = "ExceptionName";
                lstBucketViewException.DataValueField = "BucketViewExceptionID";
                lstBucketViewException.DataBind();
                lstBucketViewException.ClearSelection();
            }
            SetEBPermissions();
            ResetException();
        }

        protected void btnAddException_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Add";
            ResetTabs();
            ResetException();
            ResetProperty();
            ResetOutlet();
            ResetRedemption();
            pnlManageExceptionTab.Visible = true;
            pnlExceptionCmd.Visible = true;
            btnException.AddCssClass("active");
            lstBucketViewException.ClearSelection();
            BindEarningSourceRatingType();
        }

        protected void lstBucketViewException_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ViewException_Action = "Select";
                ResetTabs();
                pnlManageExceptionTab.Visible = true;
                pnlExceptionCmd.Visible = true;
                btnException.AddCssClass("active");
                DisplayException(Convert.ToInt32(lstBucketViewException.SelectedValue));

            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #region ' private '

        /// <summary>
        /// Sets the bucket view exception permission.
        /// </summary>
        private void SetEBPermissions()
        {
            try
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                if (!objGroupPermission.ADDEDITBUCKETVIEW)
                {
                    if (!objGroupPermission.ADDEDITBUCKETVIEW)
                    {
                        pnlSheduleDetails.Enabled = false;
                        pnlPropertyDetails.Enabled = false;
                        pnlOutletDetails.Enabled = false;
                        btnExeptionSave.Visible = false;
                        btnExeptionCancel.Visible = false;
                        btnScheduleSave.Visible = false;
                        btnScheduleCancel.Visible = false;
                        btnPropSave.Visible = false;
                        btnPropCancel.Visible = false;
                        btnOutletSave.Visible = false;
                        btnOutletCancel.Visible = false;
                        btnAddException.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Reset all tabs.
        /// </summary>
        private void ResetTabs()
        {
            btnException.RemoveCssClass("active");
            btnSchedule.RemoveCssClass("active");
            btnProperty.RemoveCssClass("active");
            btnOutlet.RemoveCssClass("active");
            btnRedemption.RemoveCssClass("active");
            pnlManageExceptionTab.Visible = false;
            pnlManageScheduleTab.Visible = false;
            pnlManagePropertyTab.Visible = false;
            pnlManageOutletTab.Visible = false;
            pnlManageRedemption.Visible = false;
            pnlExceptionCmd.Visible = false;
            pnlManageScheduleCommand.Visible = false;
            pnlManagePropertyCommand.Visible = false;
            pnlManageOutletCommand.Visible = false;
            pnlRdmpCmd.Visible = false;

        }

        /// <summary>
        /// Reset all filters.
        /// </summary>
        private void ResetFilters()
        {
            if (pnlManagePropertyTab.Visible)
            {
                txtFilter1_Prop.Text = string.Empty;
                txtFilter2_Prop.Text = string.Empty;
            }
            else if (pnlManageOutletTab.Visible)
            {
                txtFilter1_Outlet.Text = string.Empty;
                txtFilter2_Outlet.Text = string.Empty;
            }
            else if (pnlRatingTypeSource.Visible)
            {
                txtRtTypeSelectedFilter.Text = string.Empty;
                txtRtTypeUnSelectedFilter.Text = string.Empty;
            }
            else if (pnlManageRedemption.Visible)
            {
                txtSelectedFilter.Text = string.Empty;
                txtUnSelectedFilter.Text = string.Empty;
            }
            else if (pnlManageScheduleTab.Visible)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetReadOnlyDays", "SetReadOnlyDays();", true);
            }
        }

        /// <summary>
        /// Bind the dropdowns and list.
        /// </summary>
        private void BindException()
        {
            try
            {
                var bucketViewInfo = BucketApiHandler.ApiAccess.GetBucketViewById(Convert.ToInt32(hidBucketViewID.Value));
                AllBucketViewTiers = bucketViewInfo?.TierInfo?.ToList() ?? new List<BucketViewTierInfo>();

                AllOutlets = BucketApiHandler.ApiAccess.GetOutletsByFilter(new Ati.Buckets.Models.Messages.Request.GetOutletByFiltersRequestMessage() { Status = (char?)OutletStatusEnum.Active });                
                AllOutlets = AllOutlets?.OrderBy(x => x.Name).ToList();
                BindOutlets(null, AllOutlets);

                ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
                List<TypeInfo> prop_list = new List<TypeInfo>();
                DataSet dsProperty = objConfigurationPropertyManager.getConfigurationProperty("", true);
                foreach (DataRow dr in dsProperty.Tables[0].Rows)
                {
                    if (!string.IsNullOrEmpty(dr["Active"].ToString()) && Convert.ToBoolean(dr["Active"]) == true)
                    {
                        TypeInfo data = new TypeInfo();
                        data.TypeID = Convert.ToInt64(dr["PropertyID"]);
                        data.TypeName = Convert.ToString(dr["PropertyName"]);
                        data.Active = true;
                        if (data.TypeID != 21)
                        {
                            prop_list.Add(data);
                        }
                    }
                }
                AllProperties = prop_list.OrderBy(x => x.TypeName).ToList();
                BindProperties(null, AllProperties);

                var propList = new List<TypeInfo>();
                propList.AddRange(AllProperties);
                propList.Insert(0, new TypeInfo() { TypeID = -1, TypeName = "All" });

                ddlFilterByProp.DataSource = propList;
                ddlFilterByProp.DataTextField = "TypeName";
                ddlFilterByProp.DataValueField = "TypeID";
                ddlFilterByProp.DataBind();
                ddlFilterByProp.SelectedValue = "-1";

                ddlFilterByProp2.DataSource = propList;
                ddlFilterByProp2.DataTextField = "TypeName";
                ddlFilterByProp2.DataValueField = "TypeID";
                ddlFilterByProp2.DataBind();
                ddlFilterByProp2.SelectedValue = "-1";

                lstOutletNotAppliedFiltered.DataSource = AllOutlets;
                lstOutletNotAppliedFiltered.DataTextField = "Name";
                lstOutletNotAppliedFiltered.DataValueField = "ID";
                lstOutletNotAppliedFiltered.DataBind();

                TierConfigManager _tierConfigDAL = new TierConfigManager();
                DataSet dsTier = _tierConfigDAL.GetAllUC_X_Tiers();
                List<EBTier> tiers = new List<EBTier>();
                if (dsTier != null)
                {
                    foreach (DataRow row in dsTier.Tables[0].Rows)
                    {
                        if (Convert.ToBoolean(row["Active"]))
                        {
                            tiers.Add(new EBTier()
                            {
                                TierID = Convert.ToInt64(row["TierID"]),
                                TierName = row["TierName"].ToString()
                            });
                        }
                    }
                }
                AllTiers = tiers;

                List<BucketViewException> list = BucketApiHandler.ApiAccess.GetAllBucketViewException(Convert.ToInt32(hidBucketViewID.Value));
                AllExceptions = list;
                if (list != null)
                {
                    lstBucketViewException.DataSource = list?.OrderBy(x => x.ExceptionName).ToList();
                    lstBucketViewException.DataTextField = "ExceptionName";
                    lstBucketViewException.DataValueField = "BucketViewExceptionID";
                    lstBucketViewException.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Sets Access Menu ID.
        /// </summary>
        private void SetAccessMenuID()
        {
            try
            {
                List<MenuDetailsInfo> menuList = MenuDAL.getAccessMenu(Session["ADGroupList"] as string, false);
                hidMenuID.Value = menuList?.Find(x => x.MenuName.ToUpper() == MenuName)?.AccessMenuId.ToString();
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion private

        #endregion 

        #region " Exception Tab "

        protected void btnException_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Exception";

            ResetTabs();
            pnlManageExceptionTab.Visible = true;
            pnlExceptionCmd.Visible = true;
            btnException.AddCssClass("active");
            if (lstBucketViewException != null && !string.IsNullOrEmpty(lstBucketViewException.SelectedValue) && Convert.ToInt32(lstBucketViewException.SelectedValue) > 0)
            {
                DisplayException(Convert.ToInt32(lstBucketViewException.SelectedValue));
            }

        }
        protected void btnExeptionCancel_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Exception";

            if (lstBucketViewException != null && !string.IsNullOrEmpty(lstBucketViewException.SelectedValue))
            {
                DisplayException(Convert.ToInt32(lstBucketViewException.SelectedValue));
            }
            else
            {
                ResetException();
            }

        }
        protected void btnExeptionSave_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (ListViewDataItem x in lvTierLimit.Items)
                {
                    ((TextBox)x.FindControl(TXT_MINREDEMPRIONTRANSVALUE)).BorderColor = Color.Black;
                    ((TextBox)x.FindControl(TXT_MAXREDEMPTIONTRANSVALUE)).BorderColor = Color.Black ;
                    ((TextBox)x.FindControl(TXT_MAXDAILYREDEMPTIONVALUE)).BorderColor = Color.Black;
                    if (Convert.ToDecimal(((TextBox)x.FindControl(TXT_MINREDEMPRIONTRANSVALUE)).Text) == 0)
                    {
                        ((TextBox)x.FindControl(TXT_MINREDEMPRIONTRANSVALUE)).AddCssClass("highlight");
                        lblExceptionMsg.Text = Localize("VALUENOTZERO");
                        lblExceptionMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    else if (Convert.ToDecimal(((TextBox)x.FindControl(TXT_MAXREDEMPTIONTRANSVALUE)).Text) == 0)
                    {
                        ((TextBox)x.FindControl(TXT_MAXREDEMPTIONTRANSVALUE)).AddCssClass("highlight");
                        lblExceptionMsg.Text = Localize("VALUENOTZERO");
                        lblExceptionMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    else if (Convert.ToDecimal(((TextBox)x.FindControl(TXT_MAXDAILYREDEMPTIONVALUE)).Text) == 0)
                    {
                        ((TextBox)x.FindControl(TXT_MAXDAILYREDEMPTIONVALUE)).AddCssClass("highlight");
                        lblExceptionMsg.Text = Localize("VALUENOTZERO");
                        lblExceptionMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    else if (Convert.ToDecimal(((TextBox)x.FindControl(TXT_MINREDEMPRIONTRANSVALUE)).Text) > Convert.ToDecimal(((TextBox)x.FindControl(TXT_MAXREDEMPTIONTRANSVALUE)).Text))
                    {
                        ((TextBox)x.FindControl(TXT_MINREDEMPRIONTRANSVALUE)).BorderColor = Color.Red;
                        lblExceptionMsg.Text = Localize("INCORRECTTRANSACTIONVALUE");
                        lblExceptionMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    else if (Convert.ToDecimal(((TextBox)x.FindControl(TXT_MAXREDEMPTIONTRANSVALUE)).Text) > Convert.ToDecimal(((TextBox)x.FindControl(TXT_MAXDAILYREDEMPTIONVALUE)).Text))
                    {
                        ((TextBox)x.FindControl(TXT_MAXREDEMPTIONTRANSVALUE)).BorderColor = Color.Red;
                        lblExceptionMsg.Text = Localize("INCORRECTMAXTRANSACTIONVALUE");
                        lblExceptionMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                }
                if (ValidBucketViewException())
                {
                    if (IsExceptionPristine())
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("NoChangeMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                        return;
                    }
                    BucketViewException bucketViewException = GetBucketViewExceptionModel();
                    long bucketViewExceptionID;
                    if (bucketViewException != null)
                    {
                        if (bucketViewException.BucketViewExceptionID > 0)
                        {
                            bucketViewExceptionID = PostAccessLayer.UpdateBucketViewException(bucketViewException);
                        }
                        else
                        {
                            bucketViewExceptionID = PostAccessLayer.AddBucketViewException(bucketViewException);
                        }
                        BindException();
                        ddlStatus.SelectedValue = "All";
                        ddlStatus_SelectedIndexChanged(null, null);
                        lstBucketViewException.SelectedValue = bucketViewExceptionID.ToString();
                        DisplayException(Convert.ToInt32(bucketViewExceptionID));
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("ExceptionSuccessMessage");
                        lblExceptionMsg.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        protected void chkEarningSource_CheckedChanged(object sender, EventArgs e)
        {
            EnableDisableEarningSource(chkEarningSource.Checked);
        }
        //protected void btnCllpseTier_Click(object sender, ImageClickEventArgs e)
        //{
        //    pnlTierLimit.Visible = !pnlTierLimit.Visible;
        //    if (pnlTierLimit.Visible)
        //    {
        //        pnlRatingTypeSource.Visible = false;
        //        btnCllpseRtng.ToolTip = "Expand Rating Type";
        //        btnCllpseRtng.ImageUrl = "Images/icon-expand.png";

        //        btnCllpseTier.ToolTip = "Collpase Tier Limit";
        //        btnCllpseTier.ImageUrl = "Images/icon-collapse.png";
        //    }
        //    else
        //    {
        //        btnCllpseTier.ToolTip = "Expand Tier Limit";
        //        btnCllpseTier.ImageUrl = "Images/icon-expand.png";
        //    }
        //}
        //protected void btnCllpseRtng_Click(object sender, ImageClickEventArgs e)
        //{
        //    pnlRatingTypeSource.Visible = !pnlRatingTypeSource.Visible;
        //    if (pnlRatingTypeSource.Visible)
        //    {
        //        pnlTierLimit.Visible = false;
        //        btnCllpseTier.ToolTip = "Expand Tier Limit";
        //        btnCllpseTier.ImageUrl = "Images/icon-expand.png";

        //        btnCllpseRtng.ToolTip = "Collpase Rating Type";
        //        btnCllpseRtng.ImageUrl = "Images/icon-collapse.png";

        //    }
        //    else
        //    {
        //        btnCllpseRtng.ToolTip = "Expand Rating Type";
        //        btnCllpseRtng.ImageUrl = "Images/icon-expand.png";
        //    }
        //}

        #region ' RatingType List box with Select/Deselect All '
        protected void btnRtTypeSelect_Click(object sender, EventArgs e)
        {
            if (lstRtTypeUnselected.SelectedIndex >= 0)
            {
                //List will hold items to be removed.
                List<ListItem> removedItems = new List<ListItem>();

                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstRtTypeUnselected.Items)
                {
                    if (item.Selected)
                    {
                        item.Selected = false;
                        lstRtTypeSelected.Items.Add(item);
                        removedItems.Add(item);
                    }
                }

                //Loop and remove the Items from the Source ListBox.
                foreach (ListItem item in removedItems)
                {
                    lstRtTypeUnselected.Items.Remove(item);
                }
            }
        }

        protected void btnRtTypeSelectAll_Click(object sender, EventArgs e)
        {
            if (lstRtTypeUnselected.Items.Count != 0)
            {
                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstRtTypeUnselected.Items)
                {
                    lstRtTypeSelected.Items.Add(item);
                }
                lstRtTypeUnselected.Items.Clear();
            }
        }

        protected void btnRtTypeDeselectAll_Click(object sender, EventArgs e)
        {
            if (lstRtTypeSelected.Items.Count != 0)
            {
                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstRtTypeSelected.Items)
                {
                    lstRtTypeUnselected.Items.Add(item);
                }
                lstRtTypeSelected.Items.Clear();
            }
        }

        protected void btnRtTypeDeselect_Click(object sender, EventArgs e)
        {
            if (lstRtTypeSelected.SelectedIndex >= 0)
            {
                //List will hold items to be removed.
                List<ListItem> removedItems = new List<ListItem>();

                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstRtTypeSelected.Items)
                {
                    if (item.Selected)
                    {
                        item.Selected = false;
                        lstRtTypeUnselected.Items.Add(item);
                        removedItems.Add(item);
                    }
                }

                //Loop and remove the Items from the Source ListBox.
                foreach (ListItem item in removedItems)
                {
                    lstRtTypeSelected.Items.Remove(item);
                }
            }
        }

        #endregion

        #region ' Exception private funtions '

        private void BindEarningSourceRatingType()
        {
            if (LookupsData == null)
            {
                LookupsData = BucketApiHandler.ApiAccess.GetBucketLookUps();
            }
            lstRtTypeUnselected.Items.Clear();
            lstRtTypeUnselected.DataSource = LookupsData.TransactionInitiators.Where(x => x.IsVisible).OrderBy(x => x.Name).ToList();
            lstRtTypeUnselected.DataTextField = "Name";
            lstRtTypeUnselected.DataValueField = "TransactionInitiatorID";
            lstRtTypeUnselected.DataBind();
        }
        private void EnableDisableEarningSource(bool isChecked)
        {
            pnlRatingType.Enabled = isChecked;

            if (!isChecked)
            {
                lstRtTypeSelected.Items.Clear();
                BindEarningSourceRatingType();
            }

        }

        private void ResetExceptionTier()
        {
            try
            {
                List<BucketViewExceptionTierInfo> tierLimitsList = new List<BucketViewExceptionTierInfo>();

                if (AllTiers.Any())
                {
                    AllTiers.ForEach(tier =>
                    {
                        if (AllBucketViewTiers.Exists(x => x.Id == tier.TierID))
                        {
                            var tier1 = AllBucketViewTiers.Find(x => x.Id == tier.TierID);
                            tierLimitsList.Add(new BucketViewExceptionTierInfo()
                            {
                                TierId = tier.TierID,
                                MaxDailyRedemptionLimit = Convert.ToInt32(tier1.MaxDailyRedemptionLimit),
                                MaxRedemptionTransactionLimit = Convert.ToInt32(tier1.MaxRedemptionTransactionLimit),
                                MinRedemptionTransactionLimit = Convert.ToInt32(tier1.MinRedemptionTransactionLimit),
                                Multiplier = tier1.Multiplier
                            });
                        }
                        else
                        {
                            tierLimitsList.Add(new BucketViewExceptionTierInfo()
                            {
                                TierId = tier.TierID,
                                MaxDailyRedemptionLimit = 0,
                                MaxRedemptionTransactionLimit = 0,
                                MinRedemptionTransactionLimit = 0,
                                Multiplier = 1.0m
                            });
                        }
                    });
                }

                lvTierLimit.DataSource = tierLimitsList;
                lvTierLimit.DataBind();
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Evaluates tier name.
        /// <param name="tierId">Tier Id object</param>
        /// <returns>tier name</returns>
        /// </summary>
        public string EvalTierName(object tierId)
        {
            string tierName = AllTiers.Find(x => x.TierID == Convert.ToInt64(tierId))?.TierName ?? string.Empty;
            return tierName.Length < 10 ? tierName : (tierName.Substring(0, 10) + "...");
        }

        /// <summary>
        /// Reset exception fields.
        /// </summary>
        private void ResetException()
        {
            ClearValidations(new List<TextBox> { txtExceptionName });
            txtExceptionName.Text = string.Empty;
            txtExceptionDesc.Text = string.Empty;
            chkException.Checked = true;
            lblExceptionMsg.Text = string.Empty;
            chkEarningSource.Checked = false;
            EnableDisableEarningSource(false);
            ResetExceptionTier();
            SelectedException = GetBucketViewExceptionModel();
        }

        /// <summary>
        /// Display exception based on bucketViewExceptionID.
        /// <param name="bucketViewExceptionID">Bucket View Exception ID</param>
        /// </summary>
        private void DisplayException(int bucketViewExceptionID)
        {
            try
            {
                ResetException();
                BucketViewException bucketViewException = AllExceptions.Find(x => x.BucketViewExceptionID == bucketViewExceptionID);
                if (bucketViewException != null)
                {
                    SelectedException = bucketViewException;
                    txtExceptionName.Text = bucketViewException.ExceptionName;
                    txtExceptionDesc.Text = bucketViewException.ExceptionDescription;
                    chkException.Checked = bucketViewException.IsActive;
                    chkEarningSource.Checked = bucketViewException.IsSourceInitiatorException;

                    //Rating type data bind
                    var SourceInitiatorsInfo = bucketViewException.SourceInitiatorsInfo.ToList();

                    List<RatingTypeInfo> lstGrantedRatingType = new List<RatingTypeInfo>();
                    List<RatingTypeInfo> lstNotGrantedRatingType = new List<RatingTypeInfo>();


                    if (LookupsData.TransactionInitiators.Count() > 0 && SourceInitiatorsInfo.Count > 0)
                    {
                        if (SourceInitiatorsInfo != null && SourceInitiatorsInfo.Count() > 0)
                        {
                            LookupsData.TransactionInitiators.Where(x => x.IsVisible).ToList().ForEach(prop =>
                            {
                                RatingTypeInfo ratingType = new RatingTypeInfo() { Id = prop.TransactionInitiatorID, Name = prop.Name };

                                if (SourceInitiatorsInfo.Exists(x => x.SourceInitiatorID == prop.TransactionInitiatorID))
                                {
                                    lstGrantedRatingType.Add(ratingType);
                                }
                                else
                                {
                                    lstNotGrantedRatingType.Add(ratingType);
                                }
                            });
                        }
                        BindRatingSource(lstGrantedRatingType, lstNotGrantedRatingType);
                    }
                    else
                    {
                        BindEarningSourceRatingType();
                    }

                    //Tier Limit Data bind
                    var tierInfo = bucketViewException.TierInfo.ToList();

                    List<BucketViewExceptionTierInfo> tierLimitsList = new List<BucketViewExceptionTierInfo>();
                    if (AllTiers.Any())
                    {
                        AllTiers.ForEach(tier =>
                        {
                            if (tierInfo.Exists(x => x.TierId == tier.TierID))
                            {
                                var newTier = tierInfo.Find(x => x.TierId == tier.TierID);
                                tierLimitsList.Add(new BucketViewExceptionTierInfo()
                                {
                                    TierId = tier.TierID,
                                    MaxDailyRedemptionLimit = Convert.ToInt32(newTier.MaxDailyRedemptionLimit),
                                    MaxRedemptionTransactionLimit = Convert.ToInt32(newTier.MaxRedemptionTransactionLimit),
                                    MinRedemptionTransactionLimit = Convert.ToInt32(newTier.MinRedemptionTransactionLimit),
                                    Multiplier = newTier.Multiplier
                                });
                            }
                            else
                            {
                                tierLimitsList.Add(new BucketViewExceptionTierInfo()
                                {
                                    TierId = tier.TierID,
                                    MaxDailyRedemptionLimit = 0,
                                    MaxRedemptionTransactionLimit = 0,
                                    MinRedemptionTransactionLimit = 0,
                                    Multiplier = 1.0m
                                });
                            }
                        });
                    }

                    lvTierLimit.DataSource = tierLimitsList;
                    lvTierLimit.DataBind();

                    EnableDisableEarningSource(chkEarningSource.Checked);
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindRatingSource(List<RatingTypeInfo> lstGrantedRatingType, List<RatingTypeInfo> lstNotGrantedRatingType)
        {
            lstRtTypeUnselected.DataSource = lstNotGrantedRatingType.OrderBy(x => x.Name).ToList();
            lstRtTypeUnselected.DataTextField = "Name";
            lstRtTypeUnselected.DataValueField = "Id";
            lstRtTypeUnselected.DataBind();

            lstRtTypeSelected.DataSource = lstGrantedRatingType.OrderBy(x => x.Name).ToList();
            lstRtTypeSelected.DataTextField = "Name";
            lstRtTypeSelected.DataValueField = "Id";
            lstRtTypeSelected.DataBind();
        }

        /// <summary>
        /// Clears the validations.
        /// <param name="tb_list">TextBox control list</param>
        /// </summary>
        private void ClearValidations(List<TextBox> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                tb.RemoveCssClass("error-box");
            });
        }

        /// <summary>
        /// Is Required Field.
        /// <param name="tb">DropDownList control</param>
        /// <param name="lbl">Label control</param>
        /// <param name="Msg">Message</param>
        /// <returns>bool</returns>
        /// </summary>
        private bool IsRequiredField(TextBox tb, Label lbl, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lbl.Text = Msg + " is required.";
                lbl.ForeColor = Color.Red;
                tb.AddCssClass("error-box");
                return true;
            }
            tb.RemoveCssClass("error-box");
            return false;
        }

        /// <summary>
        /// Checks whether bucket view exception is valid.
        /// <returns>bool</returns>
        /// </summary>
        private bool ValidBucketViewException()
        {
            ClearValidations(new List<TextBox> { txtExceptionName });
            if (IsRequiredField(txtExceptionName, lblExceptionMsg, (string)GetLocalResourceObject("ExceptionNameLabel"))) return false;
            if (chkEarningSource.Checked && lstRtTypeSelected.Items.Count == 0)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("RatingSourceWarningMsg");
                lblExceptionMsg.ForeColor = Color.Red;
                return false;
            }
            if (lstBucketViewException.SelectedItem == null || (lstBucketViewException.SelectedItem != null && lstBucketViewException.SelectedItem.Text != txtExceptionName.Text))
            {
                if (AllExceptions.Exists(x => x.ExceptionName == txtExceptionName.Text))
                {
                    lblExceptionMsg.Text = (string)GetLocalResourceObject("DuplicateExceptionMessage");
                    lblExceptionMsg.ForeColor = Color.Red;
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Is Exception Pristine.
        /// <returns>bool</returns>
        /// </summary>
        private bool IsExceptionPristine()
        {
            bool isPristine = false;
            BucketViewException bucketViewException1 = SelectedException;
            BucketViewException bucketViewException2 = GetBucketViewExceptionModel();
            if (bucketViewException1 != null && bucketViewException2 != null)
            {
                isPristine = (bucketViewException1.ExceptionName == bucketViewException2.ExceptionName) &&
                    (bucketViewException1.ExceptionDescription == bucketViewException2.ExceptionDescription) &&
                    (bucketViewException1.IsActive == bucketViewException2.IsActive) &&
                    (bucketViewException1.IsSourceInitiatorException == bucketViewException2.IsSourceInitiatorException) &&
                    (bucketViewException1.SourceInitiatorsInfo.Count() == bucketViewException2.SourceInitiatorsInfo.Count()); ;
                if (isPristine && bucketViewException1.TierInfo.Any() && bucketViewException2.TierInfo.Any())
                {
                    bucketViewException1.TierInfo?.ToList().ForEach(item =>
                    {
                        if (bucketViewException2.TierInfo.ToList().Exists(x => x.TierId == item.TierId))
                        {
                            var tier = bucketViewException2.TierInfo.ToList().Find(x => x.TierId == item.TierId);
                            if (isPristine)
                            {
                                isPristine = (tier.MaxDailyRedemptionLimit == item.MaxDailyRedemptionLimit) && (tier.MaxRedemptionTransactionLimit == item.MaxRedemptionTransactionLimit)
                                && (tier.MinRedemptionTransactionLimit == item.MinRedemptionTransactionLimit) && (tier.Multiplier == item.Multiplier);
                            }
                        }
                        else
                        {
                            isPristine = false;
                        }
                    });
                }
                if (isPristine && bucketViewException1.SourceInitiatorsInfo.Any() && bucketViewException2.SourceInitiatorsInfo.Any())
                {
                    bucketViewException1.SourceInitiatorsInfo?.ToList().ForEach(item =>
                    {
                        if (isPristine && !bucketViewException2.SourceInitiatorsInfo.ToList().Exists(x => x.SourceInitiatorID == item.SourceInitiatorID))
                        {
                            isPristine = false;
                        }
                    });
                }
            }
            else
            {
                isPristine = false;
            }
            return isPristine;
        }

        /// <summary>
        /// Gets bucket view exception model.
        /// <returns>BucketViewException</returns>
        /// </summary>
        private BucketViewException GetBucketViewExceptionModel()
        {
            try
            {
                BucketViewException bucketViewException = new BucketViewException
                {
                    BucketViewExceptionID = string.IsNullOrEmpty(lstBucketViewException.SelectedValue) ? 0 : Convert.ToInt32(lstBucketViewException.SelectedValue),
                    ExceptionName = txtExceptionName.Text,
                    ExceptionDescription = txtExceptionDesc.Text,
                    BucketViewID = Convert.ToInt32(hidBucketViewID.Value),
                    IsActive = chkException.Checked,

                    //Rating Type info
                    IsSourceInitiatorException = chkEarningSource.Checked
                };

                var listOfSelectedRatingType = new List<SourceInitiators>();

                if (lstRtTypeSelected.Items.Count > 0)
                {
                    foreach (ListItem item in lstRtTypeSelected.Items)
                    {
                        SourceInitiators source = new SourceInitiators() { SourceInitiatorID = Convert.ToInt64(item.Value) };
                        listOfSelectedRatingType.Add(source);
                    }
                }

                //Rating Type info
                bucketViewException.SourceInitiatorsInfo = listOfSelectedRatingType;


                List<BucketViewExceptionTierInfo> tierInfos = new List<BucketViewExceptionTierInfo>();
                bucketViewException.TierInfo = tierInfos;
                foreach (ListViewDataItem item in lvTierLimit.Items)
                {
                    tierInfos.Add(new BucketViewExceptionTierInfo()
                    {
                        TierId = Convert.ToInt64(((Label)item.FindControl(LBL_TIERID)).Text),
                        MaxDailyRedemptionLimit = Convert.ToDecimal(((TextBox)item.FindControl(TXT_MAXDAILYREDEMPTIONVALUE)).Text),
                        MaxRedemptionTransactionLimit = Convert.ToDecimal(((TextBox)item.FindControl(TXT_MAXREDEMPTIONTRANSVALUE)).Text),
                        MinRedemptionTransactionLimit = Convert.ToDecimal(((TextBox)item.FindControl(TXT_MINREDEMPRIONTRANSVALUE)).Text),
                        Multiplier = Convert.ToDecimal(((TextBox)item.FindControl(TXT_MULTIPLIER)).Text)
                    });
                }

                return bucketViewException;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }

        #endregion private

        #endregion

        #region " Schedule Tab "

        #region  ' protected funtions '

        /// <summary>
        /// Handles the Click event of the btnSchedule control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnSchedule_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Schedule";

            if (lstBucketViewException != null && lstBucketViewException.SelectedIndex >= 0)
            {
                ResetTabs();
                pnlManageScheduleTab.Visible = true;
                pnlManageScheduleCommand.Visible = true;
                btnSchedule.AddCssClass("active");
                DisplaySchedule(Convert.ToInt32(lstBucketViewException.SelectedValue));
            }
            else
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("NoExceptionSelectMessage");
                lblExceptionMsg.ForeColor = Color.Red;
            }

        }

        /// <summary>
        /// Handles the Click event of the btnScheduleCancel control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnScheduleCancel_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Schedule";

            DisplaySchedule(Convert.ToInt32(lstBucketViewException.SelectedValue));
        }

        /// <summary>
        /// Handles the Click event of the btnScheduleSave control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnScheduleSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidScheduleException())
                {
                    if (IsSchedulePristine())
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("NoChangeMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                        return;
                    }
                    AddScheduleExceptionRequestMessage scheduleException = GetScheduleExceptionModel();
                    long bucketViewExceptionID;
                    if (scheduleException != null)
                    {
                        bucketViewExceptionID = PostAccessLayer.AddScheduleException(scheduleException);
                        DisplaySchedule(Convert.ToInt32(bucketViewExceptionID));
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("ScheduleExceptionSuccessMessage");
                        lblExceptionMsg.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlScheduleType control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void ddlScheduleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetDateTime();
            DisplayScheduleType();
        }

        #endregion protected

        #region ' private functions '

        /// <summary>
        /// Displays Schedule Type.
        /// </summary>
        private void DisplayScheduleType()
        {
            try
            {
                switch (ddlScheduleType.SelectedItem.Text)
                {
                    case SCHEDULE_TYPE_FIXED:
                        pnlDateTime.Visible = true;
                        pnlDays.Visible = false;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetReadOnlyDays", "SetReadOnlyDays();", true);
                        break;

                    case SCHEDULE_TYPE_REPEATING:
                        pnlDateTime.Visible = false;
                        pnlDays.Visible = true;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetReadOnlyDays", "SetReadOnlyDays();", true);
                        break;
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Reset schedule fields.
        /// </summary>
        private void ResetSchedule()
        {
            ddlScheduleType.SelectedValue = "1";
            pnlDateTime.Visible = true;
            pnlDays.Visible = false;
            ResetDateTime();
            SelectedSchedule = GetScheduleExceptionModel();
        }

        /// <summary>
        /// Reset date time control.
        /// </summary>
        private void ResetDateTime()
        {
            lblExceptionMsg.Text = string.Empty;
            ClearValidationsSchedule(new List<TextBox> { txtStartDate, txtStartTime, txtEndDate, txtEndTime, txtStartTime1, txtEndTime1, txtStartTime2, txtEndTime2,
                txtStartTime3, txtEndTime3, txtStartTime4, txtEndTime4, txtStartTime5, txtEndTime5, txtStartTime6, txtEndTime6, txtStartTime7, txtEndTime7});

            txtStartDate.Text = string.Empty;
            txtStartTime.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtEndTime.Text = string.Empty;

            chk1.Checked = false;
            txtStartTime1.Text = string.Empty;
            txtEndTime1.Text = string.Empty;
            chkMondayAllDay.Checked = false;

            chk2.Checked = false;
            txtStartTime2.Text = string.Empty;
            txtEndTime2.Text = string.Empty;
            chkTuesdayAllDay.Checked = false;

            chk3.Checked = false;
            txtStartTime3.Text = string.Empty;
            txtEndTime3.Text = string.Empty;
            chkWednesdayAllDay.Checked = false;

            chk4.Checked = false;
            txtStartTime4.Text = string.Empty;
            txtEndTime4.Text = string.Empty;
            chkThursdayAllDay.Checked = false;

            chk5.Checked = false;
            txtStartTime5.Text = string.Empty;
            txtEndTime5.Text = string.Empty;
            chkFridayAllDay.Checked = false;

            chk6.Checked = false;
            txtStartTime6.Text = string.Empty;
            txtEndTime6.Text = string.Empty;
            chkSaturdayAllDay.Checked = false;

            chk7.Checked = false;
            txtStartTime7.Text = string.Empty;
            txtEndTime7.Text = string.Empty;
            chkSundayAllDay.Checked = false;
        }

        /// <summary>
        /// Displays schedule based on bucket view exception id.
        /// <param name="bucketViewExceptionID">Bucket View Exception ID</param>
        /// </summary>
        private void DisplaySchedule(int bucketViewExceptionID)
        {
            try
            {
                ResetSchedule();
                BucketViewExceptionSchedule scheduleException = BucketApiHandler.ApiAccess.GetScheduleExceptionByID(bucketViewExceptionID);
                if (scheduleException != null)
                {
                    ddlScheduleType.SelectedValue = scheduleException.IsFixed ? "1" : "2";
                    chkScheduleBased.Checked = scheduleException.IsActive;
                    if (scheduleException.IsFixed)
                    {
                        pnlDateTime.Visible = true;
                        pnlDays.Visible = false;
                        if (scheduleException.BeginDate != null)
                        {
                            txtStartDate.Text = scheduleException.BeginDate?.ToString(DateFormat);
                            txtStartTime.Text = scheduleException.BeginDate?.ToString(TimeFormat);
                        }
                        if (scheduleException.EndDate != null)
                        {
                            txtEndDate.Text = scheduleException.EndDate?.ToString(DateFormat);
                            txtEndTime.Text = scheduleException.EndDate?.ToString(TimeFormat);
                        }
                    }
                    else
                    {
                        pnlDateTime.Visible = false;
                        pnlDays.Visible = true;
                        if (scheduleException.RepeatingDays.Any())
                        {
                            scheduleException.RepeatingDays.ToList().ForEach(day =>
                            {
                                switch (day.WeekDay.ToUpper())
                                {
                                    case "MONDAY":
                                        {
                                            chk1.Checked = true;
                                            txtStartTime1.Text = Convert.ToDateTime(day.BeginTime.ToString()).ToShortTimeString();
                                            txtEndTime1.Text = Convert.ToDateTime(day.EndTime.ToString()).ToShortTimeString();
                                            if (txtStartTime1.Text == "12:00 AM" && txtEndTime1.Text == "11:59 PM")
                                            {
                                                chkMondayAllDay.Checked = true;
                                            }
                                            break;
                                        }
                                    case "TUESDAY":
                                        {
                                            chk2.Checked = true;
                                            txtStartTime2.Text = Convert.ToDateTime(day.BeginTime.ToString()).ToShortTimeString();
                                            txtEndTime2.Text = Convert.ToDateTime(day.EndTime.ToString()).ToShortTimeString();
                                            if (txtStartTime2.Text == "12:00 AM" && txtEndTime2.Text == "11:59 PM")
                                            {
                                                chkTuesdayAllDay.Checked = true;
                                            }
                                            break;
                                        }
                                    case "WEDNESDAY":
                                        {
                                            chk3.Checked = true;
                                            txtStartTime3.Text = Convert.ToDateTime(day.BeginTime.ToString()).ToShortTimeString();
                                            txtEndTime3.Text = Convert.ToDateTime(day.EndTime.ToString()).ToShortTimeString();
                                            if (txtStartTime3.Text == "12:00 AM" && txtEndTime3.Text == "11:59 PM")
                                            {
                                                chkWednesdayAllDay.Checked = true;
                                            }
                                            break;
                                        }
                                    case "THURSDAY":
                                        {
                                            chk4.Checked = true;
                                            txtStartTime4.Text = Convert.ToDateTime(day.BeginTime.ToString()).ToShortTimeString();
                                            txtEndTime4.Text = Convert.ToDateTime(day.EndTime.ToString()).ToShortTimeString();
                                            if (txtStartTime4.Text == "12:00 AM" && txtEndTime4.Text == "11:59 PM")
                                            {
                                                chkThursdayAllDay.Checked = true;
                                            }
                                            break;
                                        }
                                    case "FRIDAY":
                                        {
                                            chk5.Checked = true;
                                            txtStartTime5.Text = Convert.ToDateTime(day.BeginTime.ToString()).ToShortTimeString();
                                            txtEndTime5.Text = Convert.ToDateTime(day.EndTime.ToString()).ToShortTimeString();
                                            if (txtStartTime5.Text == "12:00 AM" && txtEndTime5.Text == "11:59 PM")
                                            {
                                                chkFridayAllDay.Checked = true;
                                            }
                                            break;
                                        }
                                    case "SATURDAY":
                                        {
                                            chk6.Checked = true;
                                            txtStartTime6.Text = Convert.ToDateTime(day.BeginTime.ToString()).ToShortTimeString();
                                            txtEndTime6.Text = Convert.ToDateTime(day.EndTime.ToString()).ToShortTimeString();
                                            if (txtStartTime6.Text == "12:00 AM" && txtEndTime6.Text == "11:59 PM")
                                            {
                                                chkSaturdayAllDay.Checked = true;
                                            }
                                            break;
                                        }
                                    case "SUNDAY":
                                        {
                                            chk7.Checked = true;
                                            txtStartTime7.Text = Convert.ToDateTime(day.BeginTime.ToString()).ToShortTimeString();
                                            txtEndTime7.Text = Convert.ToDateTime(day.EndTime.ToString()).ToShortTimeString();
                                            if (txtStartTime7.Text == "12:00 AM" && txtEndTime7.Text == "11:59 PM")
                                            {
                                                chkSundayAllDay.Checked = true;
                                            }
                                            break;
                                        }
                                }
                            });
                        }
                    }
                    SelectedSchedule = GetScheduleExceptionModel();
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetReadOnlyDays", "SetReadOnlyDays();", true);
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Clears the validations.
        /// <param name="tb_list">TextBox control list</param>
        /// </summary>
        private void ClearValidationsSchedule(List<TextBox> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                tb.Attributes.CssStyle.Remove("border-color");
            });
        }

        /// <summary>
        /// Is Required.
        /// <param name="tb">DropDownList control</param>
        /// <param name="lbl">Label control</param>
        /// <param name="Msg">Message</param>
        /// <returns>bool</returns>
        /// </summary>
        private bool IsRequiredSchedule(TextBox tb, Label lbl, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lbl.Text = Msg + " is required.";
                lbl.ForeColor = Color.Red;
                tb.Attributes.CssStyle.Add("border-color", "red");
                return true;
            }
            tb.Attributes.CssStyle.Remove("border-color");
            return false;
        }

        /// <summary>
        /// Is invalid time.
        /// <param name="tb1">Start Time</param>
        /// <param name="tb2">End Time</param>
        /// <param name="day">Week Day</param>
        /// <returns>bool</returns>
        /// </summary>
        private bool IsInvalidTime(TextBox tb1, TextBox tb2, string day)
        {
            try
            {
                var startTime = Convert.ToDateTime(tb1.Text).TimeOfDay;
                var endTime = Convert.ToDateTime(tb2.Text).TimeOfDay;
                if (startTime >= endTime)
                {
                    lblExceptionMsg.Text = string.Format("{0}: {1}", day, (string)GetLocalResourceObject("EndTimeCompareErrorMessage"));
                    lblExceptionMsg.ForeColor = Color.Red;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = string.Format("{0} {1}", day, (string)GetLocalResourceObject("TimeInvalidMessage"));
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog("IsValidTime", CONFIG_BUCKET_VIEW_EXCEPTION, ex.Message);
                return true;
            }
        }

        /// <summary>
        /// Checks whether schedule exception is valid.
        /// <returns>bool</returns>
        /// </summary>
        private bool ValidScheduleException()
        {
            ClearValidationsSchedule(new List<TextBox> { txtStartDate, txtStartTime, txtEndDate, txtEndTime, txtStartTime1, txtEndTime1, txtStartTime2, txtEndTime2,
                txtStartTime3, txtEndTime3, txtStartTime4, txtEndTime4, txtStartTime5, txtEndTime5, txtStartTime6, txtEndTime6, txtStartTime7, txtEndTime7});

            if (ddlScheduleType.SelectedValue == "1")
            {
                if (IsRequiredSchedule(txtStartDate, lblExceptionMsg, (string)GetLocalResourceObject("StartDateTimeLabel"))) return false;
                if (IsRequiredSchedule(txtStartTime, lblExceptionMsg, (string)GetLocalResourceObject("StartDateTimeLabel"))) return false;
                if (IsRequiredSchedule(txtEndDate, lblExceptionMsg, (string)GetLocalResourceObject("EndDateTimeLabel"))) return false;
                if (IsRequiredSchedule(txtEndTime, lblExceptionMsg, (string)GetLocalResourceObject("EndDateTimeLabel"))) return false;
                try
                {
                    var beginDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtStartDate.Text, txtStartTime.Text);
                    var endDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtEndDate.Text, txtEndTime.Text);
                    if (beginDate >= endDate)
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("EndDateTimeLesserMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    lblExceptionMsg.Text = (string)GetLocalResourceObject("DateTimeInvalidMessage");
                    lblExceptionMsg.ForeColor = Color.Red;
                    ErrorLoggerDAL.ErrorLog("ValidScheduleException", CONFIG_BUCKET_VIEW_EXCEPTION, ex.Message);
                    return false;
                }
            }
            else
            {
                if (!chk1.Checked && !chk2.Checked && !chk3.Checked && !chk4.Checked && !chk5.Checked && !chk6.Checked && !chk7.Checked)
                {
                    lblExceptionMsg.Text = (string)GetLocalResourceObject("NoWeekDaySelectMessage");
                    lblExceptionMsg.ForeColor = Color.Red;
                }
                if (chk1.Checked)
                {
                    if (IsRequiredSchedule(txtStartTime1, lblExceptionMsg, "Monday Start Time")) return false;
                    if (IsRequiredSchedule(txtEndTime1, lblExceptionMsg, "Monday End Time")) return false;
                    if (IsInvalidTime(txtStartTime1, txtEndTime1, (string)GetLocalResourceObject("MondayLabel"))) return false;
                }
                if (chk2.Checked)
                {
                    if (IsRequiredSchedule(txtStartTime2, lblExceptionMsg, "Tuesday Start Time")) return false;
                    if (IsRequiredSchedule(txtEndTime2, lblExceptionMsg, "Tuesday End Time")) return false;
                    if (IsInvalidTime(txtStartTime2, txtEndTime2, (string)GetLocalResourceObject("TuesdayLabel"))) return false;
                }
                if (chk3.Checked)
                {
                    if (IsRequiredSchedule(txtStartTime3, lblExceptionMsg, "Wednesday Start Time")) return false;
                    if (IsRequiredSchedule(txtEndTime3, lblExceptionMsg, "Wednesday End Time")) return false;
                    if (IsInvalidTime(txtStartTime3, txtEndTime3, (string)GetLocalResourceObject("WednesdayLabel"))) return false;
                }
                if (chk4.Checked)
                {
                    if (IsRequiredSchedule(txtStartTime4, lblExceptionMsg, "Thursday Start Time")) return false;
                    if (IsRequiredSchedule(txtEndTime4, lblExceptionMsg, "Thursday End Time")) return false;
                    if (IsInvalidTime(txtStartTime4, txtEndTime4, (string)GetLocalResourceObject("ThursdayLabel"))) return false;
                }
                if (chk5.Checked)
                {
                    if (IsRequiredSchedule(txtStartTime5, lblExceptionMsg, "Friday Start Time")) return false;
                    if (IsRequiredSchedule(txtEndTime5, lblExceptionMsg, "Friday End Time")) return false;
                    if (IsInvalidTime(txtStartTime5, txtEndTime5, (string)GetLocalResourceObject("FridayLabel"))) return false;
                }
                if (chk6.Checked)
                {
                    if (IsRequiredSchedule(txtStartTime6, lblExceptionMsg, "Saturday Start Time")) return false;
                    if (IsRequiredSchedule(txtEndTime6, lblExceptionMsg, "Saturday End Time")) return false;
                    if (IsInvalidTime(txtStartTime6, txtEndTime6, (string)GetLocalResourceObject("SaturdayLabel"))) return false;
                }
                if (chk7.Checked)
                {
                    if (IsRequiredSchedule(txtStartTime7, lblExceptionMsg, "Sunday Start Time")) return false;
                    if (IsRequiredSchedule(txtEndTime7, lblExceptionMsg, "Sunday End Time")) return false;
                    if (IsInvalidTime(txtStartTime7, txtEndTime7, (string)GetLocalResourceObject("SundayLabel"))) return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Is Schedule Pristine.
        /// <returns>bool</returns>
        /// </summary>
        private bool IsSchedulePristine()
        {
            bool isPristine = false;
            AddScheduleExceptionRequestMessage scheduleException1 = SelectedSchedule;
            AddScheduleExceptionRequestMessage scheduleException2 = GetScheduleExceptionModel();
            if (scheduleException1 != null && scheduleException2 != null)
            {
                isPristine = (scheduleException1.IsActive == scheduleException2.IsActive) &&
                    (scheduleException1.IsFixed == scheduleException2.IsFixed);
                if (isPristine && scheduleException1.IsFixed)
                {
                    isPristine = (scheduleException1.BeginDate == scheduleException2.BeginDate) &&
                    (scheduleException1.EndDate == scheduleException2.EndDate);
                }
                else if (isPristine && !scheduleException1.IsFixed && scheduleException1.RepeatingTime.Any() && scheduleException2.RepeatingTime.Any())
                {
                    isPristine = (scheduleException1.RepeatingTime.Count() == scheduleException2.RepeatingTime.Count());
                    scheduleException1.RepeatingTime?.ToList().ForEach(item =>
                    {
                        if (scheduleException2.RepeatingTime.ToList().Exists(x => x.WeekDay.ToUpper() == item.WeekDay.ToUpper()))
                        {
                            var repeatingTime = scheduleException2.RepeatingTime.ToList().Find(x => x.WeekDay.ToUpper() == item.WeekDay.ToUpper());
                            if (isPristine)
                            {
                                isPristine = (repeatingTime.BeginTime == Convert.ToDateTime(item.BeginTime).ToShortTimeString()) && (repeatingTime.EndTime == Convert.ToDateTime(item.EndTime).ToShortTimeString());
                            }
                        }
                        else
                        {
                            isPristine = false;
                        }
                    });
                }
            }
            else
            {
                isPristine = false;
            }
            return isPristine;
        }

        /// <summary>
        /// Gets the schedule Exception Model.
        /// <returns>AddScheduleExceptionRequestMessage</returns>
        /// </summary>
        private AddScheduleExceptionRequestMessage GetScheduleExceptionModel()
        {
            try
            {
                AddScheduleExceptionRequestMessage scheduleException = new AddScheduleExceptionRequestMessage();
                scheduleException.BucketViewExceptionID = Convert.ToInt32(lstBucketViewException.SelectedValue);
                scheduleException.IsActive = chkScheduleBased.Checked;

                if (ddlScheduleType.SelectedValue == "1")
                {
                    scheduleException.IsFixed = true;
                    if (!string.IsNullOrEmpty(txtStartDate.Text) || !string.IsNullOrEmpty(txtStartTime.Text))
                    {
                        scheduleException.BeginDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtStartDate.Text, txtStartTime.Text);
                    }
                    if (!string.IsNullOrEmpty(txtStartDate.Text) || !string.IsNullOrEmpty(txtStartTime.Text))
                    {
                        scheduleException.EndDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtEndDate.Text, txtEndTime.Text);
                    }
                    scheduleException.RepeatingTime = null;
                }
                else
                {
                    scheduleException.IsFixed = false;
                    scheduleException.BeginDate = null;
                    scheduleException.EndDate = null;

                    List<RepeatingTime> repeatingTime = new List<RepeatingTime>();
                    if (chk1.Checked)
                    {
                        repeatingTime.Add(new RepeatingTime()
                        {
                            WeekDay = "Monday",
                            BeginTime = txtStartTime1.Text,
                            EndTime = txtEndTime1.Text
                        });
                    }
                    if (chk2.Checked)
                    {
                        repeatingTime.Add(new RepeatingTime()
                        {
                            WeekDay = "Tuesday",
                            BeginTime = txtStartTime2.Text,
                            EndTime = txtEndTime2.Text
                        });
                    }
                    if (chk3.Checked)
                    {
                        repeatingTime.Add(new RepeatingTime()
                        {
                            WeekDay = "Wednesday",
                            BeginTime = txtStartTime3.Text,
                            EndTime = txtEndTime3.Text
                        });
                    }
                    if (chk4.Checked)
                    {
                        repeatingTime.Add(new RepeatingTime()
                        {
                            WeekDay = "Thursday",
                            BeginTime = txtStartTime4.Text,
                            EndTime = txtEndTime4.Text
                        });
                    }
                    if (chk5.Checked)
                    {
                        repeatingTime.Add(new RepeatingTime()
                        {
                            WeekDay = "Friday",
                            BeginTime = txtStartTime5.Text,
                            EndTime = txtEndTime5.Text
                        });
                    }
                    if (chk6.Checked)
                    {
                        repeatingTime.Add(new RepeatingTime()
                        {
                            WeekDay = "Saturday",
                            BeginTime = txtStartTime6.Text,
                            EndTime = txtEndTime6.Text
                        });
                    }
                    if (chk7.Checked)
                    {
                        repeatingTime.Add(new RepeatingTime()
                        {
                            WeekDay = "Sunday",
                            BeginTime = txtStartTime7.Text,
                            EndTime = txtEndTime7.Text
                        });
                    }
                    scheduleException.RepeatingTime = repeatingTime;
                }

                return scheduleException;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }

        #endregion private

        #endregion schedule

        #region " Property Panel "

        #region ' protected functions '

        /// <summary>
        /// Handles the Click event of the btnProperty control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnProperty_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Property";

            if (lstBucketViewException != null && lstBucketViewException.SelectedIndex >= 0)
            {
                ResetTabs();
                pnlManagePropertyTab.Visible = true;
                pnlManagePropertyCommand.Visible = true;
                btnProperty.AddCssClass("active");
                DisplayProperty(Convert.ToInt32(lstBucketViewException.SelectedValue));
            }
            else
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("NoExceptionSelectMessage");
                lblExceptionMsg.ForeColor = Color.Red;
            }

        }

        /// <summary>
        /// Handles the Click event of the btnAddOneProp control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnAddOneProp_Click(object sender, EventArgs e)
        {
            MoveProperty(true);
        }

        /// <summary>
        /// Handles the Click event of the btnAddAllProp control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnAddAllProp_Click(object sender, EventArgs e)
        {
            MoveALLProperty(true);
        }

        /// <summary>
        /// Handles the Click event of the btnRemoveAllProp control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnRemoveAllProp_Click(object sender, EventArgs e)
        {
            MoveALLProperty(false);
        }

        /// <summary>
        /// Handles the Click event of the btnRemoveOneProp control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnRemoveOneProp_Click(object sender, EventArgs e)
        {
            MoveProperty(false);
        }

        /// <summary>
        /// Handles the Click event of the btnPropCancel control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnPropCancel_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Property";

            DisplayProperty(Convert.ToInt32(lstBucketViewException.SelectedValue));

        }

        /// <summary>
        /// Handles the Click event of the btnPropSave control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnPropSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidPropertyException())
                {
                    if (IsPropertyPristine())
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("NoChangeMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                        return;
                    }
                    BucketViewExceptionProperty propertyException = GetPropertyExceptionModel();
                    long bucketViewExceptionID;
                    if (propertyException != null)
                    {
                        propertyException.BucketViewExceptionID = Convert.ToInt32(lstBucketViewException.SelectedValue);
                        bucketViewExceptionID = PostAccessLayer.AddPropertyException(propertyException);
                        DisplayProperty(Convert.ToInt32(bucketViewExceptionID));
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("PropertyExceptionSuccessMessage");
                        lblExceptionMsg.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void chkPropertyBased_CheckedChanged(object sender, EventArgs e)
        {
            EnableDisableProperty(chkPropertyBased.Checked);
        }

        #endregion protected

        #region ' private functions '

        private void EnableDisableProperty(bool isChecked)
        {
            pnlPropertyDetails.Enabled = isChecked;
            if (!isChecked)
            {
                lstPropertyApplied.Items.Clear();
                AllProperties = AllProperties.OrderBy(x => x.TypeName).ToList();
                BindProperties(null, AllProperties);
            }
        }

        /// <summary>
        /// Binds applied and not applied properties.
        /// <param name="propertyApplied">List of properties</param>
        /// <param name="propertyNotApplied">List of properties</param>
        /// </summary>
        private void BindProperties(List<TypeInfo> propertyApplied, List<TypeInfo> propertyNotApplied)
        {
            try
            {
                lstPropertyApplied.Items.Clear();
                lstPropertyApplied.DataSource = propertyApplied;
                lstPropertyApplied.DataTextField = "TypeName";
                lstPropertyApplied.DataValueField = "TypeID";
                lstPropertyApplied.DataBind();

                lstPropertyNotApplied.Items.Clear();
                lstPropertyNotApplied.DataSource = propertyNotApplied;
                lstPropertyNotApplied.DataTextField = "TypeName";
                lstPropertyNotApplied.DataValueField = "TypeID";
                lstPropertyNotApplied.DataBind();
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Moves all property.
        /// <param name="isAddAll">if set to <c>true</c> [is add all].</param>
        /// </summary>
        private void MoveALLProperty(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    ListBox lstPropertyNotApplied1 = lstPropertyNotApplied;
                    for (int i = lstPropertyNotApplied1.Items.Count - 1; i >= 0; i--)
                    {
                        lstPropertyApplied.Items.Add(lstPropertyNotApplied1.Items[i]);
                        lstPropertyApplied.ClearSelection();
                        lstPropertyNotApplied.Items.Remove(lstPropertyNotApplied1.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    ListBox lstPropertyApplied1 = lstPropertyApplied;
                    for (int i = lstPropertyApplied1.Items.Count - 1; i >= 0; i--)
                    {
                        lstPropertyNotApplied.Items.Add(lstPropertyApplied1.Items[i]);
                        lstPropertyNotApplied.ClearSelection();
                        lstPropertyApplied.Items.Remove(lstPropertyApplied1.Items[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Moves the property.
        /// <param name="isAdd">if set to <c>true</c> [is add].</param>
        /// </summary>
        private void MoveProperty(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    ListBox lstPropertyNotApplied1 = lstPropertyNotApplied;
                    for (int i = lstPropertyNotApplied1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstPropertyNotApplied1.Items[i].Selected)
                        {
                            lstPropertyApplied.Items.Add(lstPropertyNotApplied1.Items[i]);
                            lstPropertyApplied.ClearSelection();
                            lstPropertyNotApplied.Items.Remove(lstPropertyNotApplied1.Items[i]);
                        }
                    }
                }
                else // means if you remove items from the right box and add it back to the left box
                {
                    ListBox lstPropertyApplied1 = lstPropertyApplied;
                    for (int i = lstPropertyApplied1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstPropertyApplied1.Items[i].Selected)
                        {
                            lstPropertyNotApplied.Items.Add(lstPropertyApplied1.Items[i]);
                            lstPropertyNotApplied.ClearSelection();
                            lstPropertyApplied.Items.Remove(lstPropertyApplied1.Items[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Reset property fields.
        /// </summary>
        private void ResetProperty()
        {
            chkPropertyBased.Checked = true;
            BindProperties(null, AllProperties);
            lblExceptionMsg.Text = string.Empty;
            SelectedProperty = GetPropertyExceptionModel();
        }


        /// <summary>
        /// Displays property based on bucket view exception id.
        /// <param name="bucketViewExceptionID">Bucket View Exception ID</param>
        /// </summary>
        private void DisplayProperty(int bucketViewExceptionID)
        {
            try
            {
                ResetProperty();
                BucketViewExceptionProperty propertyException = BucketApiHandler.ApiAccess.GetPropertyExceptionByID(bucketViewExceptionID);
                if (propertyException != null)
                {
                    SelectedProperty = propertyException;
                    chkPropertyBased.Checked = propertyException.IsActive;
                    List<TypeInfo> lstGrantedProperties = new List<TypeInfo>();
                    List<TypeInfo> lstNotGrantedProperties = new List<TypeInfo>();

                    if (AllProperties.Count() > 0)
                    {
                        if (propertyException.ExceptionProperties != null && propertyException.ExceptionProperties.Count() > 0)
                        {
                            AllProperties.ForEach(prop =>
                            {
                                if (propertyException.ExceptionProperties.ToList().Exists(x => x.PropertyID == prop.TypeID))
                                {
                                    lstGrantedProperties.Add(prop);
                                }
                                else
                                {
                                    lstNotGrantedProperties.Add(prop);
                                }
                            });
                        }
                    }
                    BindProperties(lstGrantedProperties, lstNotGrantedProperties);
                }
                else
                {
                    chkPropertyBased.Checked = false;
                }
                EnableDisableProperty(chkPropertyBased.Checked);

            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Checks whether property exception is valid.
        /// <returns>bool</returns>
        /// </summary>
        private bool ValidPropertyException()
        {
            if (chkPropertyBased.Checked && lstPropertyApplied.Items.Count == 0)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("NoPropertyChosenMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                return false;
            }
            return true;
        }


        /// <summary>
        /// Is Property Pristine.
        /// <returns>bool</returns>
        /// </summary>
        private bool IsPropertyPristine()
        {
            bool isPristine = false;
            BucketViewExceptionProperty propertyException1 = SelectedProperty;
            BucketViewExceptionProperty propertyException2 = GetPropertyExceptionModel();
            if (propertyException1 != null && propertyException2 != null)
            {
                isPristine = (propertyException1.IsActive == propertyException2.IsActive) &&
                    (propertyException1.ExceptionProperties.Count() == propertyException2.ExceptionProperties.Count());
                if (isPristine && propertyException1.ExceptionProperties.Any() && propertyException2.ExceptionProperties.Any())
                {
                    propertyException1.ExceptionProperties?.ToList().ForEach(item =>
                    {
                        if (isPristine && !propertyException2.ExceptionProperties.ToList().Exists(x => x.PropertyID == item.PropertyID))
                        {
                            isPristine = false;
                        }
                    });
                }
            }
            else
            {
                isPristine = false;
            }
            return isPristine;
        }

        /// <summary>
        /// Gets the property exception model.
        /// <returns>BucketViewExceptionProperty</returns>
        /// </summary>
        private BucketViewExceptionProperty GetPropertyExceptionModel()
        {
            try
            {
                BucketViewExceptionProperty propertyException = new BucketViewExceptionProperty();
                propertyException.BucketViewExceptionID = Convert.ToInt32(lstBucketViewException.SelectedValue);
                propertyException.IsActive = chkPropertyBased.Checked;

                List<ExceptionProperties> exceptionProperties = new List<ExceptionProperties>();
                if (lstPropertyApplied != null && lstPropertyApplied.Items.Count > 0)
                {
                    foreach (ListItem item in lstPropertyApplied.Items)
                    {
                        ExceptionProperties prop = new ExceptionProperties();
                        prop.PropertyID = Convert.ToInt64(item.Value);
                        exceptionProperties.Add(prop);
                    }
                }
                propertyException.ExceptionProperties = exceptionProperties;

                return propertyException;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }

        #endregion private

        #endregion

        #region " Outlet Panel "

        #region ' protected '

        /// <summary>
        /// Handles the Click event of the btnOutlet control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnOutlet_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Outlet";

            if (lstBucketViewException != null && lstBucketViewException.SelectedIndex >= 0)
            {
                ResetTabs();
                pnlManageOutletTab.Visible = true;
                pnlManageOutletCommand.Visible = true;
                btnOutlet.AddCssClass("active");
                DisplayOutlet(Convert.ToInt32(lstBucketViewException.SelectedValue));
            }
            else
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("NoExceptionSelectMessage");
                lblExceptionMsg.ForeColor = Color.Red;
            }

        }

        /// <summary>
        /// Handles the Click event of the btnAddOneOutlet control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnAddOneOutlet_Click(object sender, EventArgs e)
        {
            MoveOutlet(true);
            ddlFilterByProp.SelectedValue = "-1";
            ddlFilterByProp2.SelectedValue = "-1";
        }

        /// <summary>
        /// Handles the Click event of the btnAddAllOutlet control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnAddAllOutlet_Click(object sender, EventArgs e)
        {
            MoveALLOutlet(true);
            ddlFilterByProp.SelectedValue = "-1";
            ddlFilterByProp2.SelectedValue = "-1";
        }

        /// <summary>
        /// Handles the Click event of the btnRemoveAllOutlet control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnRemoveAllOutlet_Click(object sender, EventArgs e)
        {
            MoveALLOutlet(false);
            ddlFilterByProp.SelectedValue = "-1";
            ddlFilterByProp2.SelectedValue = "-1";
        }

        /// <summary>
        /// Handles the Click event of the btnRemoveOneOutlet control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnRemoveOneOutlet_Click(object sender, EventArgs e)
        {
            MoveOutlet(false);
            ddlFilterByProp.SelectedValue = "-1";
            ddlFilterByProp2.SelectedValue = "-1";
        }

        /// <summary>
        /// Handles the Click event of the btnOutletCancel control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnOutletCancel_Click(object sender, EventArgs e)
        {
            ddlFilterByProp.SelectedValue = "-1";
            ddlFilterByProp2.SelectedValue = "-1";
            ViewException_Action = "Outlet";

            DisplayOutlet(Convert.ToInt32(lstBucketViewException.SelectedValue));

        }

        /// <summary>
        /// Handles the Click event of the btnOutletSave control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void btnOutletSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidOutletException())
                {
                    if (IsOutletPristine())
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("NoChangeMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                        return;
                    }
                    BucketViewExceptionOutlet outletException = GetOutletExceptionModel();
                    long bucketViewExceptionID;
                    if (outletException != null)
                    {
                        outletException.BucketViewExceptionID = Convert.ToInt32(lstBucketViewException.SelectedValue);
                        bucketViewExceptionID = PostAccessLayer.AddOutletException(outletException);
                        DisplayOutlet(Convert.ToInt32(bucketViewExceptionID));
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("OutletExceptionSuccessMessage");
                        lblExceptionMsg.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlFilterByProp control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void ddlFilterByProp_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter1_Outlet.Text = string.Empty;
            List<Outlet> filteredOutlets1 = new List<Outlet>();
            List<Outlet> filteredOutlets2 = new List<Outlet>();
            List<Outlet> list1 = new List<Outlet>();
            List<Outlet> list2 = new List<Outlet>();
            if (Convert.ToInt64(ddlFilterByProp.SelectedValue) == -1)
            {
                filteredOutlets1 = AllOutlets;
            }
            else
            {
                filteredOutlets1 = AllOutlets.FindAll(x => x.PropertyID == Convert.ToInt64(ddlFilterByProp.SelectedValue));
            }

            if (Convert.ToInt64(ddlFilterByProp2.SelectedValue) == -1)
            {
                filteredOutlets2 = AllOutlets;
            }
            else
            {
                filteredOutlets2 = AllOutlets.FindAll(x => x.PropertyID == Convert.ToInt64(ddlFilterByProp2.SelectedValue));
            }

            foreach (ListItem item in lstOutletApplied.Items)
            {
                if (filteredOutlets2.Exists(x => x.ID == Convert.ToInt64(item.Value)))
                {
                    list1.Add(AllOutlets.Find(x => x.ID == Convert.ToInt64(item.Value)));
                }
            }

            foreach (ListItem item in lstOutletNotApplied.Items)
            {
                if (filteredOutlets1.Exists(x => x.ID == Convert.ToInt64(item.Value)))
                {
                    list2.Add(filteredOutlets1.Find(x => x.ID == Convert.ToInt64(item.Value)));
                }
            }

            lstOutletAppliedFiltered.DataSource = list1;
            lstOutletAppliedFiltered.DataTextField = "Name";
            lstOutletAppliedFiltered.DataValueField = "ID";
            lstOutletAppliedFiltered.DataBind();

            lstOutletNotAppliedFiltered.DataSource = list2;
            lstOutletNotAppliedFiltered.DataTextField = "Name";
            lstOutletNotAppliedFiltered.DataValueField = "ID";
            lstOutletNotAppliedFiltered.DataBind();

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetAppliedOutletFilter", "SetAppliedOutletFilter();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetNotAppliedOutletFilter", "SetNotAppliedOutletFilter();", true);
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlFilterByProp2 control.
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        /// </summary>
        protected void ddlFilterByProp2_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter2_Outlet.Text = string.Empty;
            List<Outlet> filteredOutlets1 = new List<Outlet>();
            List<Outlet> filteredOutlets2 = new List<Outlet>();
            List<Outlet> list1 = new List<Outlet>();
            List<Outlet> list2 = new List<Outlet>();
            if (Convert.ToInt64(ddlFilterByProp2.SelectedValue) == -1)
            {
                filteredOutlets2 = AllOutlets;
            }
            else
            {
                filteredOutlets2 = AllOutlets.FindAll(x => x.PropertyID == Convert.ToInt64(ddlFilterByProp2.SelectedValue));
            }

            if (Convert.ToInt64(ddlFilterByProp.SelectedValue) == -1)
            {
                filteredOutlets1 = AllOutlets;
            }
            else
            {
                filteredOutlets1 = AllOutlets.FindAll(x => x.PropertyID == Convert.ToInt64(ddlFilterByProp.SelectedValue));
            }

            foreach (ListItem item in lstOutletApplied.Items)
            {
                if (filteredOutlets2.Exists(x => x.ID == Convert.ToInt64(item.Value)))
                {
                    list1.Add(filteredOutlets2.Find(x => x.ID == Convert.ToInt64(item.Value)));
                }
            }

            foreach (ListItem item in lstOutletNotApplied.Items)
            {
                if (filteredOutlets1.Exists(x => x.ID == Convert.ToInt64(item.Value)))
                {
                    list2.Add(AllOutlets.Find(x => x.ID == Convert.ToInt64(item.Value)));
                }
            }

            lstOutletAppliedFiltered.DataSource = list1;
            lstOutletAppliedFiltered.DataTextField = "Name";
            lstOutletAppliedFiltered.DataValueField = "ID";
            lstOutletAppliedFiltered.DataBind();

            lstOutletNotAppliedFiltered.DataSource = list2;
            lstOutletNotAppliedFiltered.DataTextField = "Name";
            lstOutletNotAppliedFiltered.DataValueField = "ID";
            lstOutletNotAppliedFiltered.DataBind();

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetAppliedOutletFilter", "SetAppliedOutletFilter();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetNotAppliedOutletFilter", "SetNotAppliedOutletFilter();", true);
        }

        #endregion protected

        #region ' private '

        private void BindOutlets(List<Outlet> outletApplied, List<Outlet> outletNotApplied)
        {
            try
            {
                lstOutletApplied.Items.Clear();
                lstOutletApplied.DataSource = outletApplied;
                lstOutletApplied.DataTextField = "Name";
                lstOutletApplied.DataValueField = "ID";
                lstOutletApplied.DataBind();

                lstOutletNotApplied.Items.Clear();
                lstOutletNotApplied.DataSource = outletNotApplied;
                lstOutletNotApplied.DataTextField = "Name";
                lstOutletNotApplied.DataValueField = "ID";
                lstOutletNotApplied.DataBind();
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Moves all outlet.
        /// <param name="isAddAll">if set to <c>true</c> [is add all].</param>
        /// </summary>
        private void MoveALLOutlet(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    ListBox lstOutletNotApplied1 = lstOutletNotApplied;
                    for (int i = lstOutletNotApplied1.Items.Count - 1; i >= 0; i--)
                    {
                        lstOutletApplied.Items.Add(lstOutletNotApplied1.Items[i]);
                        lstOutletApplied.ClearSelection();
                        lstOutletNotApplied.Items.Remove(lstOutletNotApplied1.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    ListBox lstOutletApplied1 = lstOutletApplied;
                    for (int i = lstOutletApplied1.Items.Count - 1; i >= 0; i--)
                    {
                        lstOutletNotApplied.Items.Add(lstOutletApplied1.Items[i]);
                        lstOutletNotApplied.ClearSelection();
                        lstOutletApplied.Items.Remove(lstOutletApplied1.Items[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Moves the outlet.
        /// <param name="isAdd">if set to <c>true</c> [is add].</param>
        /// </summary>
        private void MoveOutlet(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    ListBox lstOutletNotApplied1 = lstOutletNotApplied;
                    for (int i = lstOutletNotApplied1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstOutletNotApplied1.Items[i].Selected)
                        {
                            lstOutletApplied.Items.Add(lstOutletNotApplied1.Items[i]);
                            lstOutletApplied.ClearSelection();
                            lstOutletNotApplied.Items.Remove(lstOutletNotApplied1.Items[i]);
                        }
                    }
                }
                else // means if you remove items from the right box and add it back to the left box
                {
                    ListBox lstOutletApplied1 = lstOutletApplied;
                    for (int i = lstOutletApplied1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstOutletApplied1.Items[i].Selected)
                        {
                            lstOutletNotApplied.Items.Add(lstOutletApplied1.Items[i]);
                            lstOutletNotApplied.ClearSelection();
                            lstOutletApplied.Items.Remove(lstOutletApplied1.Items[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Gets the outlet exception model.
        /// <returns>BucketViewExceptionOutlet</returns>
        /// </summary>
        private BucketViewExceptionOutlet GetOutletExceptionModel()
        {
            try
            {
                BucketViewExceptionOutlet outletException = new BucketViewExceptionOutlet();
                outletException.BucketViewExceptionID = Convert.ToInt32(lstBucketViewException.SelectedValue);
                outletException.IsActive = chkOutletBased.Checked;

                List<ExceptionOutlets> exceptionOutlets = new List<ExceptionOutlets>();
                if (lstOutletApplied != null && lstOutletApplied.Items.Count > 0)
                {
                    foreach (ListItem item in lstOutletApplied.Items)
                    {
                        ExceptionOutlets outlet = new ExceptionOutlets();
                        outlet.OutletID = Convert.ToInt64(item.Value);
                        exceptionOutlets.Add(outlet);
                    }
                }
                outletException.ExceptionOutlets = exceptionOutlets;

                return outletException;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Reset outlet fields.
        /// </summary>
        private void ResetOutlet()
        {
            chkOutletBased.Checked = true;
            BindOutlets(null, AllOutlets);
            lblExceptionMsg.Text = string.Empty;
            ddlFilterByProp.SelectedValue = "-1";
            ddlFilterByProp2.SelectedValue = "-1";
            SelectedOutlet = GetOutletExceptionModel();
        }

        /// <summary>
        /// Displays outlet based on bucket view exception id.
        /// <param name="bucketViewExceptionID">Bucket View Exception ID</param>
        /// </summary>
        private void DisplayOutlet(int bucketViewExceptionID)
        {
            try
            {
                ResetOutlet();
                BucketViewExceptionOutlet outletException = BucketApiHandler.ApiAccess.GetOutletExceptionByID(bucketViewExceptionID);
                if (outletException != null)
                {
                    SelectedOutlet = outletException;
                    chkOutletBased.Checked = outletException.IsActive;
                    List<Outlet> lstGrantedOutlets = new List<Outlet>();
                    List<Outlet> lstNotGrantedOutlets = new List<Outlet>();

                    if (AllOutlets.Count() > 0)
                    {
                        if (outletException.ExceptionOutlets != null && outletException.ExceptionOutlets.Count() > 0)
                        {
                            AllOutlets.ForEach(outlet =>
                            {
                                if (outletException.ExceptionOutlets.ToList().Exists(x => x.OutletID == outlet.ID))
                                {
                                    lstGrantedOutlets.Add(outlet);
                                }
                                else
                                {
                                    lstNotGrantedOutlets.Add(outlet);
                                }
                            });
                        }
                    }
                    BindOutlets(lstGrantedOutlets, lstNotGrantedOutlets);
                }
                else
                {
                    chkOutletBased.Checked = false;
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Checks whether outlet exception is valid.
        /// <returns>bool</returns>
        /// </summary>
        private bool ValidOutletException()
        {
            ddlFilterByProp.SelectedValue = "-1";
            ddlFilterByProp2.SelectedValue = "-1";
            if (chkOutletBased.Checked && lstOutletApplied.Items.Count == 0)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("NoOutletChosenMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                return false;
            }
            return true;
        }

        /// <summary>
        /// Is Outlet Pristine.
        /// <returns>bool</returns>
        /// </summary>
        private bool IsOutletPristine()
        {
            bool isPristine = false;
            BucketViewExceptionOutlet outletException1 = SelectedOutlet;
            BucketViewExceptionOutlet outletException2 = GetOutletExceptionModel();
            if (outletException1 != null && outletException2 != null)
            {
                isPristine = (outletException1.IsActive == outletException2.IsActive) &&
                    (outletException1.ExceptionOutlets.Count() == outletException2.ExceptionOutlets.Count());
                if (isPristine && outletException1.ExceptionOutlets.Any() && outletException2.ExceptionOutlets.Any())
                {
                    outletException1.ExceptionOutlets?.ToList().ForEach(item =>
                    {
                        if (isPristine && !outletException2.ExceptionOutlets.ToList().Exists(x => x.OutletID == item.OutletID))
                        {
                            isPristine = false;
                        }
                    });
                }
            }
            else
            {
                isPristine = false;
            }
            return isPristine;
        }

        #endregion private

        #endregion

        #region " Manage Redemption Panel "

        #region ' Redemption List box with Select/Deselect All '

        protected void btnSelect_Click(object sender, EventArgs e)
        {
            if (lstUnselected.SelectedIndex >= 0)
            {
                //List will hold items to be removed.
                List<ListItem> removedItems = new List<ListItem>();

                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstUnselected.Items)
                {
                    if (item.Selected)
                    {
                        item.Selected = false;
                        lstSelected.Items.Add(item);
                        removedItems.Add(item);
                    }
                }

                //Loop and remove the Items from the Source ListBox.
                foreach (ListItem item in removedItems)
                {
                    lstUnselected.Items.Remove(item);
                }
            }
        }

        protected void btnDeselect_Click(object sender, EventArgs e)
        {
            if (lstSelected.SelectedIndex >= 0)
            {
                //List will hold items to be removed.
                List<ListItem> removedItems = new List<ListItem>();

                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstSelected.Items)
                {
                    if (item.Selected)
                    {
                        item.Selected = false;
                        lstUnselected.Items.Add(item);
                        removedItems.Add(item);
                    }
                }

                //Loop and remove the Items from the Source ListBox.
                foreach (ListItem item in removedItems)
                {
                    lstSelected.Items.Remove(item);
                }
            }
        }

        protected void btnSelectAll_Click(object sender, EventArgs e)
        {
            if (lstUnselected.Items.Count != 0)
            {
                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstUnselected.Items)
                {
                    lstSelected.Items.Add(item);
                }
                lstUnselected.Items.Clear();
            }
        }

        protected void btnDeselectAll_Click(object sender, EventArgs e)
        {
            if (lstSelected.Items.Count != 0)
            {
                //Loop and transfer the Items to Destination ListBox.
                foreach (ListItem item in lstSelected.Items)
                {
                    lstUnselected.Items.Add(item);
                }
                lstSelected.Items.Clear();
            }
        }

        #endregion

        #region ' Protected funtions'


        protected void btnRedemption_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Redemption";

            if (lstBucketViewException != null && lstBucketViewException.SelectedIndex >= 0)
            {
                ResetTabs();
                pnlManageRedemption.Visible = true;
                pnlRdmpCmd.Visible = true;
                btnRedemption.AddCssClass("active");
                ResetRedemption();
                BindRedemptionSources();
                DisplayRedemption(Convert.ToInt32(lstBucketViewException.SelectedValue));
            }
            else
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("NoExceptionSelectMessage");
                lblExceptionMsg.ForeColor = Color.Red;
            }

        }
        protected void btnRdmpSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidRedemptionException())
                {
                    if (IsRedemptionPristine())
                    {
                        lblExceptionMsg.Text = "No Changes to save...";
                        lblExceptionMsg.ForeColor = Color.Red;
                        return;
                    }
                    BucketViewExceptionRedemption redemptionException = GetRedemptionExceptionModel();
                    long bucketViewExceptionID;
                    if (redemptionException != null)
                    {
                        redemptionException.BucketViewExceptionID = Convert.ToInt32(lstBucketViewException.SelectedValue);
                        bucketViewExceptionID = PostAccessLayer.AddOrUpdateRedemptionException(redemptionException);
                        DisplayRedemption(Convert.ToInt32(bucketViewExceptionID));
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("RedemptionSuccessMsg");
                        lblExceptionMsg.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                        lblExceptionMsg.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        protected void btnRdmpCancel_Click(object sender, EventArgs e)
        {
            ViewException_Action = "Cancel";
            if (!IsExceptionPristine())
            {
                //wdgConfirmCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            else
            {
                if (lstBucketViewException != null && !string.IsNullOrEmpty(lstBucketViewException.SelectedValue))
                {
                    DisplayRedemption(Convert.ToInt32(lstBucketViewException.SelectedValue));
                }
                else
                {
                    ResetRedemption();
                }
            }
        }
        protected void chkRedemptionSource_CheckedChanged(object sender, EventArgs e)
        {
            EnableDisableRedemptionPanel(chkRedemptionSource.Checked);
        }

        #endregion

        #region ' Private functions'

        private void ResetRedemption()
        {
            chkRedemptionSource.Checked = true;
            BindRedemptionSources();
            lblExceptionMsg.Text = string.Empty;
            SelectedRedemption = GetRedemptionExceptionModel();
        }
        private void EnableDisableRedemptionPanel(bool isChecked)
        {
            pnlRdmption.Enabled = isChecked;
            if (!isChecked)
            {
                lstSelected.Items.Clear();
                BindRedemptionSources();
            }
        }
        private void BindRedemptionSources()
        {
            if (LookupsData == null)
            {
                LookupsData = BucketApiHandler.ApiAccess.GetBucketLookUps();
            }
            lstUnselected.DataSource = LookupsData.EBInterfaces.
                Where(xc => xc.AllowVisibility)
                .GroupBy(p => p.DisplayName)
                .Select(g => g.First()).
                OrderBy(x => x.DisplayName).
                ToList();

            lstUnselected.DataTextField = "DisplayName";
            lstUnselected.DataValueField = "InterfaceID";
            lstUnselected.DataBind();
        }
        private void BindRedemptionSource(List<RedemptionTypeInfo> redemptionsApplied, List<RedemptionTypeInfo> redemptionsNotApplied)
        {
            lstUnselected.DataSource = redemptionsNotApplied.GroupBy(x => x.DisplayName).Select(y => y.First()).OrderBy(o => o.DisplayName).ToList();
            lstUnselected.DataTextField = "DisplayName";
            lstUnselected.DataValueField = "InterfaceID";
            lstUnselected.DataBind();

            lstSelected.DataSource = redemptionsApplied.GroupBy(x => x.DisplayName).Select(y => y.First()).OrderBy(o => o.DisplayName).ToList();
            lstSelected.DataTextField = "DisplayName";
            lstSelected.DataValueField = "InterfaceID";
            lstSelected.DataBind();
        }
        private bool ValidRedemptionException()
        {
            if (chkRedemptionSource.Checked && lstSelected.Items.Count == 0)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("RedemptionWarningMsg");
                lblExceptionMsg.ForeColor = Color.Red;
                return false;
            }
            return true;
        }
        private bool IsRedemptionPristine()
        {
            bool isPristine = false;
            BucketViewExceptionRedemption redemptionException1 = SelectedRedemption;
            BucketViewExceptionRedemption redemptionException2 = GetRedemptionExceptionModel();
            if (redemptionException1 != null && redemptionException2 != null)
            {
                isPristine = (redemptionException1.IsActive == redemptionException2.IsActive) &&
                    (redemptionException1.RedemptionInterfaceInfo.Count() == redemptionException2.RedemptionInterfaceInfo.Count());
                if (isPristine && redemptionException1.RedemptionInterfaceInfo.Any() && redemptionException2.RedemptionInterfaceInfo.Any())
                {
                    redemptionException1.RedemptionInterfaceInfo?.ToList().ForEach(item =>
                    {
                        if (isPristine && !redemptionException2.RedemptionInterfaceInfo.ToList().Exists(x => x.InterfaceID == item.InterfaceID))
                        {
                            isPristine = false;
                        }
                    });
                }
            }
            else
            {
                isPristine = false;
            }
            return isPristine;
        }
        private BucketViewExceptionRedemption GetRedemptionExceptionModel()
        {

            try
            {
                BucketViewExceptionRedemption redemptionException = new BucketViewExceptionRedemption
                {
                    BucketViewExceptionID = Convert.ToInt32(lstBucketViewException.SelectedValue),
                    IsActive = chkRedemptionSource.Checked
                };

                List<EBInterfaces> selectedEBInterfaces = new List<EBInterfaces>();
                if (lstSelected != null && lstSelected.Items.Count > 0)
                {
                    foreach (ListItem item in lstSelected.Items)
                    {
                        IEnumerable<EBInterfaces> interfaces = LookupsData.EBInterfaces.Where(x => x.DisplayName.Equals(item.Text));
                        selectedEBInterfaces.AddRange(interfaces);
                    }
                }

                redemptionException.RedemptionInterfaceInfo = selectedEBInterfaces.Distinct().Select(x =>
                    new RedemptionInterfaces()
                    {
                        InterfaceID = x.InterfaceID
                    }).ToList();

                return redemptionException;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }
        private void DisplayRedemption(int bucketViewExceptionID)
        {
            try
            {
                ResetRedemption();
                BucketViewExceptionRedemption redemptionException = BucketApiHandler.ApiAccess.GetRedemptionExceptionByID(bucketViewExceptionID);
                if (redemptionException != null)
                {
                    SelectedRedemption = redemptionException;
                    chkRedemptionSource.Checked = redemptionException.IsActive;
                    List<RedemptionTypeInfo> lstGrantedRedemption = new List<RedemptionTypeInfo>();
                    List<RedemptionTypeInfo> lstNotGrantedRedemption = new List<RedemptionTypeInfo>();

                    if (LookupsData.EBInterfaces.Count() > 0 && redemptionException.RedemptionInterfaceInfo != null && redemptionException.RedemptionInterfaceInfo.Count() > 0)
                    {
                        LookupsData.EBInterfaces.Where(xc => xc.AllowVisibility).ToList().ForEach(prop =>
                        {
                            RedemptionTypeInfo redemptionType = new RedemptionTypeInfo() { InterfaceID = prop.InterfaceID, InterfaceName = prop.InterfaceName, DisplayName = prop.DisplayName };

                            if (redemptionException.RedemptionInterfaceInfo.ToList().Exists(x => x.InterfaceID == prop.InterfaceID))
                            {
                                lstGrantedRedemption.Add(redemptionType);
                            }
                            else
                            {
                                lstNotGrantedRedemption.Add(redemptionType);
                            }
                        });

                        BindRedemptionSource(lstGrantedRedemption, lstNotGrantedRedemption);
                    }
                    else
                    {
                        BindRedemptionSources();
                    }
                }
                else
                {
                    chkRedemptionSource.Checked = false;
                }
                EnableDisableRedemptionPanel(chkRedemptionSource.Checked);
            }
            catch (Exception ex)
            {
                lblExceptionMsg.Text = (string)GetLocalResourceObject("ErrorMessage");
                lblExceptionMsg.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #endregion

    }
}