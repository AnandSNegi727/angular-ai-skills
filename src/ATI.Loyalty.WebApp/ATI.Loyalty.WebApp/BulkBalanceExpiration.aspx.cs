using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.Enums;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using ClosedXML.Excel;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class BulkBalanceExpiration : BasePage
    {
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string GROUPPERMISSIONS = "GROUPPERMISSIONS";

        #region " Private Variables"
        private readonly PropertyManager _objPropertyManager = new PropertyManager();
        private List<BucketInfo> BucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        private static List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;
        private static int saveStatus = 1;
        BalanceExpirationDAL balanceExpirationDAL = new BalanceExpirationDAL();
        GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objGetSessionInfo;
        #endregion

        #region " Protected methods"
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("BALANCEEXPIRATIONBULKFLAG", "BULK BALANCE EXPIRATION EXCEPTION", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                if (Session[USER_SESSION_DATA] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session[GROUPPERMISSIONS];
                }

                if (!IsPostBack)
                {
                    BindAllBuckes();
                    BindGrid();
                }
            }

        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        /// <summary>
        /// Handles the Click event of the BtnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                txtBucketFilter.Text = string.Empty;
                MoveOutlet(true);
                txtBucketFilter.Text = string.Empty;
                txtFilter2.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnAdd_Click", "BulkBalanceExpiration", ex.Message);
            }
        }
        /// <summary>
        /// Handles the Click event of the Btnremove control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                txtBucketFilter.Text = string.Empty;
                MoveOutlet(false);
                txtBucketFilter.Text = string.Empty;
                txtFilter2.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnRemove_Click", this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the BtnAddall control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnAddall_Click(object sender, EventArgs e)
        {
            try
            {
                var leftlistItems = lstBuckets.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();
                var rightlistItems = lstBucketsExp.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

                rightlistItems.AddRange(leftlistItems);
                rightlistItems = rightlistItems.OrderBy(x => x.DisplayName).ToList();

                leftlistItems.Clear();
                BindListBox(leftlistItems, rightlistItems);
                txtBucketFilter.Text = string.Empty;
                txtFilter2.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnAddall_Click", "BulkBalanceExpiration", ex.Message);
            }
        }
        /// <summary>
        /// Handles the Click event of the lbDownloadSampleXls control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>gvPropertyLimits
        protected void lbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            try
            {
                Response.ContentType = "application/vnd.ms-excel";
                Response.AppendHeader("Content-Disposition", "attachment; filename=BulkExpiration.xlsx");
                Response.TransmitFile(Server.MapPath("~/SampleDownloads/Limits/BulkExpiration.xlsx"));
                Response.Flush();
                Response.Close();
                return;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbDownloadSampleXls_Click", "BulkBalanceExpiration", ex.Message);
            }
        }
        /// <summary>
        /// Handles the Click event of the BtnRemoveall control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void BtnRemoveall_Click(object sender, EventArgs e)
        {
            try
            {
                var leftlistItems = lstBuckets.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();
                var rightlistItems = lstBucketsExp.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

                leftlistItems.AddRange(rightlistItems);
                leftlistItems = leftlistItems.OrderBy(x => x.DisplayName).ToList();
                rightlistItems.Clear();
                BindListBox(leftlistItems, rightlistItems);
                txtBucketFilter.Text = string.Empty;
                txtFilter2.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnRemoveall_Click", "BulkBalanceExpiration", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                lblError.ForeColor = System.Drawing.Color.Red;
                long menuIdValue = (long)InterfacesEnum.OasisLoyaltyWeb;
                int userId = Convert.ToInt32(Session["LoginUserId"]);
                var propertyId = Convert.ToInt64(Session["DefaultProp"]);
                var selectedIds = lstBucketsExp.Items.OfType<ListItem>().Select(x => Convert.ToInt16(x.Value)).ToList();
                var response = GetUIdsData();
                if (CheckValidaions(selectedIds, response.Item1.ToString(), true))
                {
                    var dsFileContent = response.Item2;
                    BulkBalanceExpirationDAL bulkBalanceExpirationDAL = new BulkBalanceExpirationDAL();

                    long runId = bulkBalanceExpirationDAL.GetRunId(btnUploadFile.PostedFile.FileName, menuIdValue, userId.ToString(), propertyId);
                    var result = bulkBalanceExpirationDAL.ApplyExceptions(dsFileContent.Tables[0], GetDateTimeOffset(), runId, selectedIds, userId, propertyId, Convert.ToInt16(menuIdValue), _objGroupPermission.DAPOVERRIDE);
                    if (result == saveStatus)
                    {
                        lblError.Text = Localize("SaveSuccessMsg");
                        lblError.ForeColor = System.Drawing.Color.Green;
                        lstBucketsExp.Items.Clear();
                        BindGrid();
                    }
                    else
                    {
                        lblError.Text = Localize("SaveErrMsg");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "BulkBalanceExpiration", ex.Message);
            }
        }

        // <summary>
        /// Handles the Click event of the btnRemoveExp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemoveExp_Click(object sender, EventArgs e)
        {
            try
            {
                lblError.ForeColor = System.Drawing.Color.Red;
                long menuIdValue = (long)InterfacesEnum.OasisLoyaltyWeb;
                int userId = Convert.ToInt32(Session["LoginUserId"]);
                var propertyId = Convert.ToInt64(Session["DefaultProp"]);
                List<short> selectedIds = new List<short>();
                var response = GetUIdsData();
                if (CheckValidaions(selectedIds, response.Item1.ToString(), false))
                {
                    var dsFileContent = response.Item2;
                    BulkBalanceExpirationDAL bulkBalanceExpirationDAL = new BulkBalanceExpirationDAL();

                    long runId = bulkBalanceExpirationDAL.GetRunId(btnUploadFile.PostedFile.FileName, menuIdValue, userId.ToString(), propertyId);
                    var result = bulkBalanceExpirationDAL.ApplyExceptions(dsFileContent.Tables[0], GetDateTimeOffset(), runId, selectedIds, userId, propertyId, Convert.ToInt16(menuIdValue));

                    if (result == saveStatus)
                    {
                        lblError.Text = Localize("RemoveExpSuccessMsg");
                        lblError.ForeColor = System.Drawing.Color.Green;
                        lstBucketsExp.Items.Clear();
                    }
                    else
                    {
                        lblError.Text = Localize("RemoveExpErrMsg");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRemoveExp_Click", "BulkBalanceExpiration", ex.Message);
            }

        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                lstBucketsExp.Items.Clear();
                BindAllBuckes();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "BulkBalanceExpiration", ex.Message);
            }
        }
        #endregion

        #region " Private Variables"
        private bool CheckValidaions(List<short> selectedIds, string errorMsg, bool insertOrUpdate)
        {
            if (insertOrUpdate)
            {
                if (selectedIds.Count <= 0)
                {
                    lblError.Text = Localize("SelectBktErrMsg");
                    return false;
                }
            }
            if (btnUploadFile.PostedFile != null && btnUploadFile.PostedFile.ContentLength <= 0)
            {
                lblError.Text = Localize("SelectFileErrMsg");
                return false;
            }

            if (!string.IsNullOrEmpty(errorMsg.ToString()))
            {
                lblError.Text = errorMsg;
                return false;
            }

            return true;
        }
        /// <summary>
        /// Get Universal Ids from exel file.
        /// </summary>
        /// <returns>Tuple</returns>
        private Tuple<StringBuilder, DataSet> GetUIdsData()
        {
            {
                string strExtension = string.Empty;
                StringBuilder message = new StringBuilder();
                DataSet dsFileContent = new DataSet();

                strExtension = Path.GetExtension(btnUploadFile.PostedFile.FileName);
                if (strExtension == ".xls" || strExtension == ".xlsx")
                {
                    string path = Server.MapPath(@"Uploads");
                    string actualFileName = Path.GetFileName(btnUploadFile.PostedFile.FileName);
                    string completeFilePath = Path.Combine(path, actualFileName);
                    btnUploadFile.SaveAs(completeFilePath);
                    dsFileContent = ExcelAsDataSet(completeFilePath, completeFilePath);
                    File.Delete(completeFilePath);
                    string error = dsFileContent != null && dsFileContent.Tables.Count > 0 ? ValidateDataSet(dsFileContent.Tables[0]) : "";
                    if (!string.IsNullOrEmpty(error))
                    {
                        message.Append(error);
                    }
                    else if (dsFileContent == null || dsFileContent.Tables.Count == 0 || dsFileContent.Tables[0] == null || dsFileContent.Tables[0].Rows.Count == 0)
                    {
                        message.Append(Localize("InvalidErrMsg"));
                    }
                }
                else
                {
                    message.Append(Localize("FileTypeErrMsg"));

                }
                return Tuple.Create(message, dsFileContent);
            }
        }

        /// <summary>
        /// Validates Exel sheet data.
        /// </summary>
        /// <returns>Tuple</returns>
        private string ValidateDataSet(DataTable dtSeedBuckets)
        {
            StringBuilder errorList = new StringBuilder();

            var columns = dtSeedBuckets.Columns;
            var isColumnsExist = columns[0].ToString().Equals(Localize("ColUniversalId"), StringComparison.InvariantCultureIgnoreCase) ? true : false;

            if (columns.Count != 1)
            {
                errorList.Append(Localize("InvalidNocolumnsErrMsg"));
                return errorList.ToString();
            }
            if (!isColumnsExist)
            {
                errorList.AppendLine(Localize("InvalidColumnErrMsg"));
                return errorList.ToString();
            }

            return errorList.ToString();
        }
        private DateTimeOffset GetDateTimeOffset()
        {
            TransactionTypeDal dal = new TransactionTypeDal();
            string dateTimeOffeset = dal.GetDateTimeOffSet();
            TimeSpan time = TimeSpan.Parse(dateTimeOffeset);
            var cdate = System.DateTime.Now;
            var year = cdate.Year;
            var month = cdate.Month;
            var day = cdate.Day;
            var hh = cdate.Hour;
            var mm = cdate.Minute;
            var ss = cdate.Second;
            var millis = Convert.ToInt32(cdate.ToString("fff"));
            DateTimeOffset dateTimeOffset = new DateTimeOffset(year, month, day, hh, mm, ss, millis, time);
            return dateTimeOffset;
        }
        /// <summary>
        /// Converts Excel To DataSet.
        /// </summary>
        /// <param name="fileName">Excel File Name</param>
        /// <returns>DataSet</returns>
        private DataSet ExcelAsDataSet(string fileName, string filepath)
        {
            DataSet result = null;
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
            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
            }            
            return result;
        }
        /// <summary>
        /// Handles the Click event of the btnRemoveExp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>


        /// <summary>
        /// Moves the outlet.
        /// </summary>
        /// <param name="isAdd">if set to true or false</param>
        private void MoveOutlet(bool isAdd)
        {

            var leftlistItems = lstBuckets.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();
            var rightlistItems = lstBucketsExp.Items.OfType<ListItem>().Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

            if (isAdd)//items added to right list
            {
                var selectedItems = lstBuckets.Items.OfType<ListItem>().Where(r => r.Selected).Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

                rightlistItems.AddRange(selectedItems);
                rightlistItems = rightlistItems.OrderBy(x => x.DisplayName).ToList();

                leftlistItems.RemoveAll(x => selectedItems.Any(y => y.Id == x.Id));
                leftlistItems.OrderBy(x => x.DisplayName).ToList();
            }
            else //items removed to right list
            {
                var selectedItems = lstBucketsExp.Items.OfType<ListItem>().Where(r => r.Selected).Select(x => new Buckets { Id = x.Value, DisplayName = x.Text }).ToList();

                leftlistItems.AddRange(selectedItems);
                leftlistItems = leftlistItems.OrderBy(x => x.DisplayName).ToList();

                rightlistItems.RemoveAll(x => selectedItems.Any(y => y.Id == x.Id));
                rightlistItems.OrderBy(x => x.DisplayName).ToList();
            }
            BindListBox(leftlistItems, rightlistItems);
        }

        /// <summary>
        /// Bind Lists.
        /// </summary>      
        private void BindAllBuckes()
        {
            try
            {
                BindBuckets();
                List<Buckets> lstBucket = new List<Buckets>();
                lstBucket.AddRange(bucketViewInfo.Select(x => new Buckets { Id = x.Id.ToString(), DisplayName = x.DisplayName }).ToList());
                lstBuckets.Items.Clear();
                lstBuckets.AppendDataBoundItems = true;
                lstBuckets.DataSource = lstBucket.OrderBy(x => x.DisplayName);
                lstBuckets.DataTextField = "DisplayName";
                lstBuckets.DataValueField = "Id";
                lstBuckets.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAllBuckes", "BalanceExpiration", ex.Message);
            }
        }

        private void BindListBox(List<Buckets> leftlistItems, List<Buckets> rightlistItems)
        {
            lstBuckets.Items.Clear();
            lstBuckets.AppendDataBoundItems = true;
            lstBuckets.DataSource = leftlistItems;
            lstBuckets.DataTextField = "DisplayName";
            lstBuckets.DataValueField = "Id";
            lstBuckets.DataBind();

            lstBucketsExp.Items.Clear();
            lstBucketsExp.AppendDataBoundItems = true;
            lstBucketsExp.DataSource = rightlistItems;
            lstBucketsExp.DataTextField = "DisplayName";
            lstBucketsExp.DataValueField = "Id";
            lstBucketsExp.DataBind();

        }
        #endregion

        #region " Bind/Validate BucketView Status & Permission "

        /// <summary>
        /// Bind/Validate BucketView Status & Permission.
        /// </summary>     
        public void BindBuckets()
        {
            try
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
                lstBuckets.Items.Clear();
                lstBuckets.AppendDataBoundItems = true;
                lstBuckets.DataSource = lstValidBucketViews.OrderBy(x => x.DisplayName);
                lstBuckets.DataTextField = "DisplayName";
                lstBuckets.DataValueField = "Id";
                lstBuckets.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindBuckets", this.GetType().Name, ex.Message);
            }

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
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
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

            List<BucketViewInfo> lstBucketViewInfo = new List<BucketViewInfo>();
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
                bool isFreeplayBucket = info != null && info.IsFreeplay;
                if (!isFreeplayBucket)
                    lstBucketViewInfo.Add(x);
            });

            return lstBucketViewInfo.OrderBy(x => x.DisplayName).ToList();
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

        #region " GridView Methods"
        private void BindGrid()
        {
            try
            {
                BulkBalanceExpirationDAL bulkBalanceExpirationDAL = new BulkBalanceExpirationDAL();
                var ErrorLogs = bulkBalanceExpirationDAL.GetErrorCount(null);
                ErrorLogs = ErrorLogs.OrderByDescending(x => x.RunId).Take(6).ToList();
                gvBulkExpiration.DataSource = ErrorLogs;
                gvBulkExpiration.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "BulkBalanceExpiration", ex.Message);
            }
        }

        protected void gvBulkExpiration_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            long runId = Convert.ToInt64(gvBulkExpiration.DataKeys[index]?.Value);
            try
            {
                BulkBalanceExpirationDAL bulkBalanceExpirationDAL = new BulkBalanceExpirationDAL();
                var dsErrorLogs = bulkBalanceExpirationDAL.GetErrorLogs(runId);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    DataTable dataTable = new DataTable();
                    dataTable = dsErrorLogs.Tables[0];
                    dataTable.Columns[0].ColumnName = Localize("DownLoadFileColum1");
                    dataTable.Columns[1].ColumnName = Localize("DownLoadFileColum2");
                    wb.Worksheets.Add(dataTable, Localize("DownLoadFileName"));

                    foreach (IXLWorksheet workSheet in wb.Worksheets)
                    {
                        foreach (IXLTable table in workSheet.Tables)
                        {
                            workSheet.Table(table.Name).ShowAutoFilter = false;
                            workSheet.ConditionalFormats.RemoveAll();
                            workSheet.Table(table.Name).ShowColumnStripes = false;
                            workSheet.Table(table.Name).ShowRowStripes = false;
                            workSheet.Tables.FirstOrDefault().Theme = XLTableTheme.None;
                        }
                    }
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("Content-Disposition", "attachment; filename=ErrorLogs.xlsx");
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("gvBulkExpiration_RowCommand", "BulkBalanceExpiration", ex.Message);
            }
        }

        protected void gvBulkExpiration_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var linkButton = e.Row.FindControl("Downloadfile") as LinkButton;
                if (Convert.ToInt64(e.Row.Cells[1].Text) <= 0)
                {
                    linkButton.Visible = false;
                }
            }
        }
        #endregion


    }
}