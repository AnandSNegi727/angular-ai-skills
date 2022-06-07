using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BusinessTransactionType = BUSINESS.ExtendedBucketModels;
using DAL = BUSINESS.DAL;

namespace ATI.Loyalty.WebApp
{
    public partial class AdministrationReport : System.Web.UI.Page
    {
        private readonly PropertyManager _objPropertyManager = new PropertyManager();
        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                
        private static List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;

        #region Constants
        /// <summary>
        /// The application version
        /// </summary>
        private const string APP_VERSION = "AppVersion";
        private bool? IsRestrictedPermission = null;
        private const string alphaNumeric = @"^[a-zA-Z0-9,]*$";
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsRestrictedPermission"] != null)
            {
                IsRestrictedPermission = Convert.ToBoolean(Session["IsRestrictedPermission"].ToString());
            }
            if (!IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    Session["PlayerId"] = null;

                DataSet dsProperty = AdministrationReportDAL.GetProperty();
                if (dsProperty.Tables.Count > 0)
                {
                    if (dsProperty.Tables[0].Rows.Count > 0)
                    {
                        lstproperty.DataSource = dsProperty.Tables[0];
                        lstproperty.DataValueField = "PropertyID";
                        lstproperty.DataTextField = "PropertyName";
                        lstproperty.DataBind();
                    }
                }
                DataSet dsReportType = AdministrationReportDAL.GetReportType();
                if (dsReportType != null && dsReportType.Tables.Count > 0)
                {
                    if (dsReportType.Tables[0].Rows.Count > 0)
                    {
                        ddlReportType.DataSource = dsReportType.Tables[0];
                        ddlReportType.DataTextField = "ReportType";
                        ddlReportType.DataValueField = "ReportTypeID";
                        ddlReportType.DataBind();
                        ddlReportType_SelectedIndexChanged(null, null);
                    }
                }
                ddlReportType.SelectedValue = "0";
                BindProperties();
                BindTransactionTypes();
                BindBuckets();
                hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
            }
        }



        private void Add_Or_Remove_ListItem(ListBox lstFrmItems, ListBox lstToItems)
        {
            try
            {
                for (int i = lstFrmItems.Items.Count - 1; i >= 0; i--)
                {
                    if (lstFrmItems.Items[i].Selected)
                    {
                        lstToItems.Items.Add(lstFrmItems.Items[i]);
                        lstFrmItems.Items.Remove(lstFrmItems.Items[i]);
                    }
                }
                lstToItems.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Add_Or_Remove_ListItem", "AdministrationReport", ex.Message);
            }
        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            Add_Or_Remove_ListItem(lstproperty, lstselectedproperty);
        }

        protected void Btnremove_Click(object sender, EventArgs e)
        {
            Add_Or_Remove_ListItem(lstselectedproperty, lstproperty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }

        protected void btnCriteriaAdd_Click(object sender, EventArgs e)
        {

        }

        protected void btnCriteriaRemove_Click(object sender, EventArgs e)
        {

        }

        public static bool IsValidDateTime(string txtDate)
        {
            DateTime tmp;
            if (!DateTime.TryParse(txtDate, out tmp))
            {
                return true;
            }
            else if (tmp < new DateTime(1900, 1, 1) || tmp > new DateTime(2900, 1, 1))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        protected void BtnNext_Click(object sender, EventArgs e)
        {
            string FromDate = string.Empty;
            string ToDate = string.Empty;
            string FromDatePatron = string.Empty;
            string ToDatePatron = string.Empty;
            string UniversalPlayerID = string.Empty;
            string PropertyIds = string.Empty;
            string BucketViewIds = string.Empty;
            string TransactionIds = string.Empty;


            DAL.TransactionTypeDal dal = new DAL.TransactionTypeDal();
            string dateTimeOffeset = dal.GetDateTimeOffSet();

            FromDate = txtfrmDate.Text;
            ToDate = txtToDate.Text;
            UniversalPlayerID = txtUnivPlayerId.Text.ToString();
            string ReportID = lstReports.SelectedValue.ToString();
            string WebAppVersion = ConfigurationManager.AppSettings[APP_VERSION];
            string QueryString = "ReportName=" + ReportID.ToString();

            if (!string.IsNullOrEmpty(ReportID))
            {
                for (int i = 0; i < lstselectedproperty.Items.Count; ++i)
                {
                    PropertyIds += lstselectedproperty.Items[i].Value.ToString() + ",";
                }

                if (lstReports.SelectedItem.Text.Equals("Patron Balance Details", StringComparison.InvariantCultureIgnoreCase))
                {
                    BucketViewIds = GetBucketViewsIds();
                    TransactionIds = GetTransactionTypeIds();
                    if (string.IsNullOrEmpty(txtStartDate.Text) && string.IsNullOrEmpty(txtStartTime.Text))
                    {
                        FromDatePatron = DateTime.Now.AddDays(-1).ToString("yyyy/MM/dd") + " 00:00:00 " + dateTimeOffeset;
                    }
                    else if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtStartTime.Text))
                    {
                        FromDatePatron = txtStartDate.Text + " " + txtStartTime.Text;
                        FromDatePatron = Convert.ToDateTime(FromDatePatron).ToString("yyyy/MM/dd HH:mm:ss") + " " + dateTimeOffeset;
                    }
                    if (string.IsNullOrEmpty(txtEndDate.Text) && string.IsNullOrEmpty(txtEndTime.Text))
                    {
                        ToDatePatron = DateTime.Now.AddDays(-1).ToString("yyyy/MM/dd") + " 23:59:59 " + dateTimeOffeset;
                    }
                    else if (!string.IsNullOrEmpty(txtEndDate.Text) && !string.IsNullOrEmpty(txtEndTime.Text))
                    {
                        ToDatePatron = txtEndDate.Text + " " + txtEndTime.Text;
                        ToDatePatron = Convert.ToDateTime(ToDatePatron).ToString("yyyy/MM/dd HH:mm:ss") + " " + dateTimeOffeset;
                    }

                    UniversalPlayerID = TrimTrailingChars(txtPatronsUniversalIds.Text);
                    PropertyIds = hdnPropertySelectedValues.Value;
                }

                //long rId = -1;
                //List<HReportParameter> rpList = new List<HReportParameter>();

                //if (Int64.TryParse(ReportID, out rId))
                //{
                //    rpList = AdministrationReportDAL.GetReportParameterById(rId);
                //}

                string paramFeedbackMessage = string.Empty;

                //foreach (HReportParameter rp in rpList)
                //{
                //    bool mandatory = rp.Mandatory;
                //    bool notRequired = rp.NotRequired;
                //    switch ((ReportCriteria)rp.ReportCriteriaId)
                //    {
                //        case ReportCriteria.FromDate:
                //            bool fdNullEmpty = string.IsNullOrEmpty(FromDate.Trim());
                //            if (mandatory && fdNullEmpty)
                //            {
                //                paramFeedbackMessage += "From Date required. ";
                //            }
                //            else if (notRequired && !fdNullEmpty)
                //            {
                //                paramFeedbackMessage += "From Date is an invalid filter. ";
                //            }
                //            break;
                //        case ReportCriteria.ToDate:
                //            bool tdNullEmpty = string.IsNullOrEmpty(ToDate.Trim());
                //            if (mandatory && tdNullEmpty)
                //            {
                //                paramFeedbackMessage += "To Date required. ";
                //            }
                //            else if (notRequired && !tdNullEmpty)
                //            {
                //                paramFeedbackMessage += "To Date is an invalid filter. ";
                //            }
                //            break;
                //        case ReportCriteria.PlayerId:
                //            bool upidNullEmpty = string.IsNullOrEmpty(UniversalPlayerID.Trim());
                //            if (mandatory && upidNullEmpty)
                //            {
                //                paramFeedbackMessage += "Player ID required. ";
                //            }
                //            else if (notRequired && !upidNullEmpty)
                //            {
                //                paramFeedbackMessage += "Player ID is an invalid filter. ";
                //            }
                //            break;
                //        case ReportCriteria.PropertyId:
                //            bool pidNullEmpty = string.IsNullOrEmpty(PropertyIds.Trim());
                //            if (mandatory && pidNullEmpty)
                //            {
                //                paramFeedbackMessage += "Property Id required. ";
                //            }
                //            else if (notRequired && !pidNullEmpty)
                //            {
                //                paramFeedbackMessage += "Property Id is an invalid filter. ";
                //            }
                //            break;
                //        case ReportCriteria.Region:
                //            //reports not using region yet
                //            break;
                //        case ReportCriteria.CoinIn:
                //            //reports not using coinin yet
                //            break;
                //        default:
                //            //report criteria does not exist
                //            break;
                //    }
                //}
                if (!string.IsNullOrEmpty(FromDate.Trim()))
                {
                    if (IsValidDateTime(FromDate.Trim()))
                    {
                        paramFeedbackMessage += "From Date is an invalid filter. ";
                    }
                }
                if (!string.IsNullOrEmpty(ToDate.Trim()))
                {
                    if (IsValidDateTime(ToDate.Trim()))
                    {
                        paramFeedbackMessage += "To Date is an invalid filter. ";
                    }
                }

                if (!string.IsNullOrEmpty(FromDate.Trim()) && !string.IsNullOrEmpty(ToDate.Trim()))
                {
                    if (!IsValidDateTime(FromDate.Trim()) && !IsValidDateTime(ToDate.Trim()))
                    {
                        if (Convert.ToDateTime(FromDate.Trim()) > Convert.ToDateTime(ToDate.Trim()))
                        {
                            paramFeedbackMessage += "From Date can not be greater than To Date. ";
                        }
                    }
                }
                if (lstReports.SelectedItem.Text.Equals("Patron Balance Details", StringComparison.InvariantCultureIgnoreCase))
                {
                    if (!string.IsNullOrEmpty(UniversalPlayerID))
                    {
                        Regex regex = new Regex(alphaNumeric);

                        if (!regex.IsMatch(UniversalPlayerID))
                        {
                            paramFeedbackMessage += "Invalid universal player Id.";
                        }
                    }
                }

                if (!string.IsNullOrEmpty(paramFeedbackMessage))
                {
                    string reporttext = "Report Error";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", string.Format("ReportError('{0}','{1}');", paramFeedbackMessage, reporttext), true);
                }
                else
                {
                    if (!string.IsNullOrEmpty(FromDate))
                    {
                        FromDate = txtfrmDate.Text.ToString();
                        QueryString += "&FromDate=" + FromDate;
                    }

                    if (!string.IsNullOrEmpty(FromDatePatron))
                    {
                        QueryString += "&FromDate=" + FromDatePatron;
                    }
                    if (!string.IsNullOrEmpty(ToDatePatron))
                    {
                        QueryString += "&ToDate=" + ToDatePatron;
                    }

                    if (!string.IsNullOrEmpty(ToDate))
                    {
                        ToDate = txtToDate.Text.ToString();
                        QueryString += "&ToDate=" + ToDate;
                    }
                    if (!string.IsNullOrEmpty(UniversalPlayerID))
                    {
                        QueryString += "&UniversalPlayerID=" + UniversalPlayerID;
                    }
                    if (!string.IsNullOrEmpty(PropertyIds))
                    {
                        QueryString += "&PropertyID=" + PropertyIds;
                    }

                    if (!string.IsNullOrEmpty(BucketViewIds))
                    {
                        QueryString += "&BucketViewIDs=" + BucketViewIds;
                    }
                    if (!string.IsNullOrEmpty(TransactionIds))
                    {
                        QueryString += "&TransactionIDs=" + TransactionIds;
                    }

                    if (lstReports.SelectedItem.Text.Equals("Patron Balance Details", StringComparison.InvariantCultureIgnoreCase))
                    {
                        txtReportName.Text = lstReports.SelectedItem.Text;
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "selectitem", "selectitem();", true);
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('ReportViewer.aspx?" + QueryString + "', '_blank');", true);
                    }
                    else
                    {
                        Response.Redirect("ReportViewer.aspx?" + QueryString);
                    }


                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", "ReportError('Please select a report','Report Error');", true);
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "InitializeDatePair", "InitializeDatePair();", true);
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
                DataSet dsReport = AdministrationReportDAL.GetReport(ADGroup, Convert.ToInt64(ddlReportType.SelectedValue), null, IsRestrictedPermission);
                if (dsReport.Tables.Count > 0)
                {
                    lstReports.DataSource = dsReport.Tables[0];
                    lstReports.DataValueField = "ReportID";
                    lstReports.DataTextField = "ReportDesc";
                    lstReports.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlReportType_SelectedIndexChanged", "AdministrationReport", ex.Message);
            }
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
                ErrorLoggerDAL.ErrorLog("ddlReportType_SelectedIndexChanged", "AdministrationReport", ex.Message);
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
        private string GetTransactionTypeIds()
        {
            string transactionIds = string.Empty;
            if (ddlTransactionType.Items.Count > 0)
            {
                var propertList = hdnSelectedTranType.Value.Split(',').ToList();
                transactionIds = string.Join(",", propertList);
            }

            return transactionIds;
        }
        private string GetBucketViewsIds()
        {
            string BucketViewIds = string.Empty;
            if (ddlBucketView.Items.Count > 0)
            {
                var propertList = hdnSelectedBucket.Value.Split(',').ToList();
                BucketViewIds = string.Join(",", propertList);
            }

            return BucketViewIds;
        }
        private void BindProperties()
        {
            try
            {
                DataSet ds = _objPropertyManager.GetAllProperty(0);
                if (ds != null && ds.Tables[0] != null)
                {
                    DataTable table = ds.Tables[0];
                    lstPropertyParton.DataSource = ds.Tables[0];
                    lstPropertyParton.DataValueField = "PropertyID";
                    lstPropertyParton.DataTextField = "PropertyName";
                    lstPropertyParton.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperties", "AdministrationReport", ex.Message);
            }
        }
        private void BindTransactionTypes()
        {
            try
            {
                List<BusinessTransactionType.TransactionTypes> lstTransTypes = new List<BusinessTransactionType.TransactionTypes>();
                DAL.TransactionTypeDal dal = new DAL.TransactionTypeDal();
                lstTransTypes = dal.GetPatronBalanceReportTransactions();
                lstTransTypes = lstTransTypes?.OrderBy(x => x.Name).ToList();

                ddlTransactionType.DataSource = lstTransTypes;
                ddlTransactionType.DataTextField = "Name";
                ddlTransactionType.DataValueField = "TransactionTypeID";
                ddlTransactionType.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTransactionTypes", "AdministrationReport", ex.Message);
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
        public void BindBuckets()
        {
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> lstValidBucketViews = new List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo>();
            if (bucketViewInfo == null)
            {
                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                if (extendedBucketViewList != null)
                {
                    extendedBucketViewList = extendedBucketViewList.Where(x =>
                        x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                    lstValidBucketViews = bucketViewInfo = ValidateBucketViews(extendedBucketViewList);
                }
            }
            else
            {
                lstValidBucketViews = bucketViewInfo;
            }
            ddlBucketView.Items.Clear();
            ddlBucketView.DataSource = lstValidBucketViews.OrderBy(x => x.DisplayName);
            ddlBucketView.DataTextField = "DisplayName";
            ddlBucketView.DataValueField = "Id";
            ddlBucketView.DataBind();
        }

        private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>();
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>();
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            var currentPropertDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertDateTime));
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

        #endregion
    }
}
