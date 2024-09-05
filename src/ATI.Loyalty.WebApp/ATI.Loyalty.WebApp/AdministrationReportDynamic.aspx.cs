using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.ReportFilterHelper;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls.Filters;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.WebApp.UserControls.Filters.Validator;

namespace ATI.Loyalty.WebApp
{

    public partial class AdministrationReportDynamic : BasePage
    {
        int filterFlag = 0;
        int filterReportFlag = 0;
        #region Constants
        /// <summary>
        /// The application version
        /// </summary>
        private const string APP_VERSION = "AppVersion";
        private bool? IsRestrictedPermission = null;
        private const string alphaNumeric = @"^[a-zA-Z0-9,]*$";
        private const string BaseurlUC = "~/UserControls/Filters/";
        private const string parameterName = "ParameterName";
        private const string datatype = "DataType";
        private const string AttributeName = "AttributeName";
        private const string AttributeValue = "AttributeValue";
        private const string TransactionType = "TransactionIDs";
        private const string Buckets = "BucketViewIDs";
        private const string BucketIDs = "BucketIDs";
        private const string BucketViewIDSel = "BucketViewIDSel";
        private const string properties = "PropertyID";
        private const string CreatedBy = "CreatedBy";
        private const string user = "User";
        private const string UserID = "UserID";
        private const string UserName = "UserName";
        private const string PropertyID = "PropertyID";
        private const string PropertyName = "PropertyName";
        private const string Id = "Id";
        private const string DisplayName = "DisplayName";
        private const string TransactionTypeID = "TransactionTypeID";
        private const string Name = "Name";
        private const string EndDate = "End Date";
        private const string UcData = "UcData";
        private const string ErrorName = "error";
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        #endregion             

        protected void Page_Load(object sender, EventArgs e)
        {
            BtnNext.Visible = false;
            btnCancel.Visible = false;
            Page.Validate();
            if (this.ValidatePageOnInitialization("VIEWREPORTS", "VIEW REPORTS", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {

                if (Session["IsRestrictedPermission"] != null)
                {
                    IsRestrictedPermission = Convert.ToBoolean(Session["IsRestrictedPermission"].ToString());
                }
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                    DataSet dsReportType = AdministrationReportDAL.GetReportType();
                    if (dsReportType != null && dsReportType.Tables.Count > 0)
                    {
                        if (dsReportType.Tables[0].Rows.Count > 0)
                        {
                            ddlReportType.DataSource = dsReportType.Tables[0];
                            ddlReportType.DataTextField = "ReportType";
                            ddlReportType.DataValueField = "ReportTypeID";
                            ddlReportType.DataBind();
                            ddlReportType.Items.Insert(0, new ListItem("All", "0"));
                            ddlReportType_SelectedIndexChanged(null, null);
                        }
                    }
                    BindReports();
                    ddlReportType.SelectedValue = "0";
                    hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
                }
                if (filterFlag == 0)
                {
                    if (hdnSelectedProps.Value != "")
                    {
                        ReportFilter(Convert.ToInt64(hdnSelectedProps.Value));
                    }
                }
                ReportDataNotAvailable.InnerText = String.Empty;
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #region[ReportFilter]
        /// <summary>
        /// Get ReportFilter by report id
        /// </summary>
        /// <param name="reportid"></param>
        private void ReportFilter(long reportid)
        {
            ReportFilterManager objReportFilterManager = new ReportFilterManager();
            List<ReportFilter> reportFilters = objReportFilterManager.GetReportFilterByReportID(reportid);

            if (reportFilters.Count > 0)
            {

                LoadUserControls(reportFilters);
                pnlDynamicFilters.Visible = true;
                BtnNext.Visible = true;
                btnCancel.Visible = true;
            }
            else
            {
                BtnNext.Visible = false;
                btnCancel.Visible = false;
                pnlDynamicFilters.Controls.Clear();
            }
        }
        #endregion


        #region[Load User Controls]
        /// <summary>
        /// method to load  user control dynamically
        /// </summary>
        /// <param name="items"></param>
        private void LoadUserControls(IEnumerable<ReportFilter> reportFilters)
        {
            try
            {
                bool isValidatorControlPresent=false;
                Dictionary<string, IReportUserControl> controlsToAdd = new Dictionary<string, IReportUserControl>();
                pnlDynamicFilters.Controls.Clear();
                foreach (var reportFilter in reportFilters)
                {
                    string userControlurl = string.Empty;

                    if (reportFilter.Attributes.Count != 0)
                    {
                        string txt = string.Empty;
                        string val = string.Empty;
                        object datasource = string.Empty;
                        object dsReturn = null;
                        var controlName = (ReportControlType)Enum.Parse(typeof(ReportControlType),
                            reportFilter.Attributes[ReportAttribute.ControlType].ToString());
                        if (controlName == ReportControlType.Validator)
                        {
                            isValidatorControlPresent = true;
                            continue;

                        }
                        var controlPath = ReportControls.Controls[controlName].ToString();
                      
                        if (controlPath != "")
                        {                            
                            //Load the control   
                            Control userControl = (Control)Page.LoadControl(BaseurlUC + controlPath);
                            ReportCommandJsonModel commandJsonModel = new ReportCommandJsonModel();
                            IReportUserControl ucontrol = userControl as IReportUserControl;                            
                            SessionInfo objSessionInfo = new SessionInfo();

                            if (ucontrol != null)
                            {
                                ucontrol.FilterInfo = reportFilter;

                                if (!String.IsNullOrEmpty(reportFilter.Command))
                                {
                                    commandJsonModel = ReportFilterCommandFactory.JsonDeserialize<ReportCommandJsonModel>(reportFilter.Command);
                                }

                                if (commandJsonModel.Type != null)
                                {
                                    if (Session["UserSessionData"] != null)
                                    {
                                        objSessionInfo = (SessionInfo)Session["UserSessionData"];
                                    }
                                    if (Session["LoginProperties"] != null)
                                    {
                                        objSessionInfo.LoginProperties = (StringBuilder)Session["LoginProperties"];
                                    }
                                    dsReturn = ReportFilterCommandFactory.GetInstance(commandJsonModel, objSessionInfo).Execute(WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])));
                                    txt = commandJsonModel.NameColumn;
                                    val = commandJsonModel.IDColumn;
                                    datasource = dsReturn;
                                }

                                if (txt != "")
                                {
                                    ucontrol.Bind(datasource, txt, val);
                                }

                                controlsToAdd.Add(reportFilter.ParameterName, ucontrol);
                            }
                            // Add the control to the panel  
                            pnlDynamicFilters.Controls.Add(userControl);
                            userControl.EnableViewState = true;
                            this.Page.Master.EnableViewState = true;
                        }
                    }
                    else
                    {
                        BtnNext.Visible = false;
                        btnCancel.Visible = false;
                    }
                }

                if(isValidatorControlPresent)
                {
                    var validatorFilter = reportFilters.Where(x => x.Attributes.ContainsKey(ReportAttribute.ControlType) && 
                                                                    x.Attributes[ReportAttribute.ControlType]==ReportControlType.Validator.ToString()).FirstOrDefault();
                    var reportValidatorJsonModelString = validatorFilter.Attributes[ReportAttribute.Validator].ToString();
                    ReportCommandJsonModel reportValidatorJsonModel = ReportFilterCommandFactory.JsonDeserialize<ReportCommandJsonModel>(reportValidatorJsonModelString);
                    ReportCustomValidator reportCustomValidator = new ReportCustomValidator();                                                                                
                    reportCustomValidator.CustomErrorMessage = Globalize("ReportDataNotAvailable");
                    reportCustomValidator.CommandJsonModel = reportValidatorJsonModel;
                    reportCustomValidator.DefaultPropertyId = Convert.ToInt64(Session["DefaultProp"]);
                    reportCustomValidator.ID = "reportCustomValidatorId";
                    
                    foreach (var keyvaluepair in reportValidatorJsonModel.Param)
                    {
                        reportCustomValidator.ControlsListToValidate.Add(keyvaluepair.Value.ToString(), controlsToAdd[keyvaluepair.Key]);
                    }
                    pnlDynamicFilters.Controls.Add(reportCustomValidator);

                }
            }
            catch (Exception ex)
            {
                lblrptDesc.Text = "Unexpected Error. Contact Admin.";
                BtnNext.Enabled = false;
                btnCancel.Enabled = false;
                ErrorLoggerDAL.ErrorLog("LoadUserControls", "AdministrationReportDynamic", ex.ToString());
            }

        }
        #endregion

        private void BindReports()
        {
            try
            {
                string ADGroup = string.Empty;
                try
                {
                    SessionInfo objSessionInfo = new SessionInfo();
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    ADGroup = objSessionInfo.ADGroups;
                }
                catch { }
                txtReportName.Text = "";
                lblrptDesc.Text = "";
                DataSet dsReport = new DataSet();
                if (ViewState["dsReports"] == null)
                {
                    dsReport = AdministrationReportDAL.GetReport(ADGroup, Convert.ToInt64(ddlReportType.SelectedValue), null, IsRestrictedPermission);
                    ViewState["dsReports"] = dsReport.Tables[0];
                }


                if (dsReport.Tables.Count > 0)
                {
                    lstReports.DataSource = ViewState["dsReports"];
                    lstReports.DataValueField = "ReportID";
                    lstReports.DataTextField = "ReportDesc";
                    lstReports.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlReportType_SelectedIndexChanged", "AdministrationReport", ex.ToString());
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }
        /// <summary>
        /// Convert the Time zone standard name to the abbreviation
        /// </summary>
        /// <param name="timeZoneStandardName"></param>
        /// <returns></returns>
        private string GetShortTimeZoneFormat(string timeZoneStandardName)
        {
            string[] TimeZoneElements = timeZoneStandardName.Split(' ');
            string shortTimeZone = String.Empty;
            foreach (string element in TimeZoneElements)
            {
                //copies the first element of each word
                shortTimeZone += element[0];
            }
            return shortTimeZone;
        }

        private string queryStringBuilder(string reportID)
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);

            string timeZone = ATI.Loyalty.Common.Data.Helper.TimeZoneHelper.GetTimeZoneAbbreviationByPropertyId(propID);
            string WebAppVersion = ConfigurationManager.AppSettings[APP_VERSION];
            string culture = CultureInfo.CurrentCulture.Name;
            LoggingManager.WriteInfo("CultureBrowser:" + culture);
            StringBuilder queryStringBuilder = new StringBuilder();
            queryStringBuilder.Append("ReportName=" + reportID + "&");
            queryStringBuilder.Append("WebAppVersion=" + WebAppVersion + "&");
            queryStringBuilder.Append("TZ=" + timeZone + "&");
            queryStringBuilder.Append("CUL=" + culture);
            string queryString = queryStringBuilder.ToString();
            return queryString;
        }

        protected void BtnNext_Click(object sender, EventArgs e)
        {            
            string reportID = lstReports.SelectedValue;
            txtReportName.Text = string.Empty;
            Session[UcData] = Convert.ToString(hdnTransactionType.Value);
            bool IsValid = true;
            if (!string.IsNullOrEmpty(Convert.ToString(Session[UcData])))
            {
                var objUserControlJson = Newtonsoft.Json.JsonConvert.DeserializeObject<List<UserControlJSON>>(Convert.ToString(Session[UcData])).Distinct().ToList();
                if (objUserControlJson.Count > 0)
                {
                    if (objUserControlJson.Where(a => a.Key.ToLower() == ErrorName).Count() > 0)
                    {
                        IsValid = false;
                    }
                }
            }
            string queryString = queryStringBuilder(reportID);
            foreach (Control item in pnlDynamicFilters.Controls)
            {
                try
                {
                    queryString += ((IReportUserControl)item).GetQueryString();                   
                }
                catch(Exception ex)
                {
                    IsValid = false;
                    lblrptDesc.Text = "Unexpected Error. Contact Admin.";
                    BtnNext.Enabled = false;
                    btnCancel.Enabled = false;
                    ErrorLoggerDAL.ErrorLog("BtnNext_Click", "AdministrationReport", ex.ToString());
                }
            }
            
            Page.Validate();
            if (!Page.IsValid)
            {
                var control = pnlDynamicFilters.FindControl("reportCustomValidatorId");
                if (control != null && control is ReportCustomValidator)
                {
                    var customValidator = (ReportCustomValidator)control;
                    if (customValidator.ValidationResult)
                    {
                        LoggingManager.WriteError("ETL jobs for requested properties are either not executed yet or errored out. usp_rpt_UniversalWinLossAnnualActivityValidations_sel in Reporting DB has returned error status. Please contact IT support");
                        ReportDataNotAvailable.InnerText = customValidator.CustomErrorMessage;
                    }
                }
            }
            
            if (IsValid && Page.IsValid)
            {

                if (filterReportFlag == 0)
                {
                    if (!string.IsNullOrEmpty(reportID))
                    {
                        LoggingManager.WriteInfo("QueryString:" + queryString);
                        string url = "ReportViewer.aspx?" + queryString + "";
                        string script = "window.open('" + url + "','')";
                        if (!ClientScript.IsClientScriptBlockRegistered("NewWindow"))
                        {
                            ClientScript.RegisterClientScriptBlock(this.GetType(), "NewWindow", script, true);
                        }
                    }
                    Session[UcData] = null;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "InitializeDatePair", "InitializeDatePair();", true);
                    filterFlag = 1;
                }
                hdnTransactionType.Value = "";
                ReportDataNotAvailable.InnerText = String.Empty;
            }
            else
            {
                hdnTransactionType.Value = Session[UcData].ToString();
            }
        }

        protected void ddlReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string ADGroup = string.Empty;
                try
                {
                    SessionInfo objSessionInfo = new SessionInfo();
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    ADGroup = objSessionInfo.ADGroups;
                }
                catch { }
                txtReportName.Text = "";
                lblrptDesc.Text = "";
                ReportDataNotAvailable.InnerText = String.Empty;
                DataSet dsReport = new DataSet();
                dsReport = AdministrationReportDAL.GetReport(ADGroup, Convert.ToInt64(ddlReportType.SelectedValue), null, IsRestrictedPermission);

                if (dsReport.Tables.Count > 0)
                {
                    lstReports.DataSource = dsReport;
                    lstReports.DataValueField = "ReportID";
                    lstReports.DataTextField = "ReportDesc";
                    lstReports.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlReportType_SelectedIndexChanged", "AdministrationReport", ex.ToString());
            }
        }

        protected void lstReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session[UcData] = null;
            hdnPropStr.Value = string.Empty;
            hdnSelectedProps.Value = "";
            ReportFilter(Convert.ToInt64(lstReports.SelectedItem.Value));
            hdnSelectedProps.Value = lstReports.SelectedItem.Value.ToString();
            txtReportName.Text = "";
            ReportDataNotAvailable.InnerText = String.Empty;
            Session["lstReports"] = lstReports.SelectedItem.Value.ToString();
            hdnTransactionType.Value = string.Empty;
            ReportSelectError.Visible = false;            
        }

        protected void btnAC_Click(object sender, EventArgs e)
        {
            try
            {

                string ADGroup = string.Empty;
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                ADGroup = objSessionInfo.ADGroups;
                if (!string.IsNullOrWhiteSpace(txtReportName.Text))
                {
                    DataSet dsReport = AdministrationReportDAL.GetReport(ADGroup, Convert.ToInt64(ddlReportType.SelectedValue), txtReportName.Text.Trim(), IsRestrictedPermission);
                    if (dsReport.Tables.Count > 0)
                    {
                        lstReports.Items.Clear();
                        lstReports.DataSource = dsReport.Tables[0];
                        lstReports.DataValueField = "ReportID";
                        lstReports.DataTextField = "ReportDesc";
                        lstReports.DataBind();
                    }
                }
                else
                {
                    DataSet dsReport = AdministrationReportDAL.GetReport(ADGroup, Convert.ToInt64(ddlReportType.SelectedValue), null, IsRestrictedPermission);
                    if (dsReport.Tables.Count > 0)
                    {
                        lstReports.Items.Clear();
                        lstReports.DataSource = dsReport.Tables[0];
                        lstReports.DataValueField = "ReportID";
                        lstReports.DataTextField = "ReportDesc";
                        lstReports.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlReportType_SelectedIndexChanged", "AdministrationReport", ex.ToString());
            }
        }

        protected void ImgSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string ADGroup = string.Empty;
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                ADGroup = objSessionInfo.ADGroups;
                if (!string.IsNullOrWhiteSpace(txtReportName.Text))
                {
                    DataSet dsReport = AdministrationReportDAL.GetReport(ADGroup, Convert.ToInt64(ddlReportType.SelectedValue), txtReportName.Text.Trim(), IsRestrictedPermission);
                    if (dsReport.Tables.Count > 0)
                    {
                        lstReports.Items.Clear();
                        lstReports.DataSource = dsReport.Tables[0];
                        lstReports.DataValueField = "ReportID";
                        lstReports.DataTextField = "ReportDesc";
                        lstReports.DataBind();
                    }
                }
                else
                {
                    DataSet dsReport = AdministrationReportDAL.GetReport(ADGroup, Convert.ToInt64(ddlReportType.SelectedValue), null, IsRestrictedPermission);
                    if (dsReport.Tables.Count > 0)
                    {
                        lstReports.Items.Clear();
                        lstReports.DataSource = dsReport.Tables[0];
                        lstReports.DataValueField = "ReportID";
                        lstReports.DataTextField = "ReportDesc";
                        lstReports.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlReportType_SelectedIndexChanged", "AdministrationReport", ex.Message);
            }
        }

        private void BindProperties()
        {
            PropertyManager objPropertyManager = new PropertyManager();
            try
            {
                DataSet ds = objPropertyManager.GetAllProperty(0);
                if (ds != null && ds.Tables[0] != null)
                {
                    DataTable table = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperties", "AdministrationReport", ex.Message);
            }
        }

        private string TrimTrailingChars(string value)
        {
            int removeLength = 0;
            for (int i = value.Length - 1; i >= 0; i--)
            {
                char let = value[i];
                if (let == ',')
                {
                    removeLength++;
                }
                else
                {
                    break;
                }
            }
            if (removeLength > 0)
            {
                return value.Substring(0, value.Length - removeLength);
            }
            return value;
        }

        #region " Bind/Validate BucketView Status & Permission "
        public List<BucketViewInfo> BindBuckets()
        {
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;
            List<BucketViewInfo> lstValidBucketViews = new List<BucketViewInfo>();
            //if (bucketViewInfo == null)
            //{
            List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
            if (extendedBucketViewList != null)
            {
                extendedBucketViewList = extendedBucketViewList.Where(x =>
                    x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                lstValidBucketViews = bucketViewInfo = ValidateBucketViews(extendedBucketViewList);
            }
            // }
            //else
            //{
            //    lstValidBucketViews = bucketViewInfo;
            //}
            return lstValidBucketViews;
        }

        private List<BucketViewInfo> ValidateBucketViews(List<BucketViewInfo> bucketViewsList)
        {
            List<BucketInfo> BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>();
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));
            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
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

            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
            });

            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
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

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }


    }
}

#endregion