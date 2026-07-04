using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Entity.BulkApi;
using ATI.Loyalty.WebApp.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Web;
using System.Web.UI;
using CommonShared = ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageGroupPatrons : BasePage
    {
        enum PlayerActionEnum
        {
            Earner = 1,
            Redeemer = 2,
            RedeemerAndEarner = 3
        }
        private const string GroupBenefits = "tx.groupbenefits";
        private const string ADD = "ADD";
        private const string REMOVE = "REMOVE";
        private const string CLEAR = "CLEAR";
        private const string SETALL = "SETALL";

        private const string XLSX_FORMAT = ".XLSX";
        private const string XLS_FORMAT = ".XLS";
        private const string CSV_FORMAT = ".CSV";
        private const string YES = "Y";
        private const string ErrorFileName = "PlayerUploadErrorReport.xls";
        private const string REWARDGROUPPATRONS = "RewardGroupPatrons";
        private const string GROUPPATRONS = "GroupPatrons";
        private readonly GroupManager _objManager = new GroupManager();


        private bool IsRewardGroup
        {
            get
            {
                IEnumerable<GroupBenefit> selectedBenfits = ApiHelper.RestApiAccess.GetGroupOptionBenefits(GroupMasterId);
                IEnumerable<GroupMasterBenefits> masterbenefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);
                foreach (var selectedBenefit in selectedBenfits)
                {
                    var benefit = masterbenefits.FirstOrDefault(B => B.BenefitID == selectedBenefit.BenefitID);
                    if (benefit != null)
                    {
                        if (benefit.BenefitName.IsIn(FixedBenefits.Rewards.GetDisplayName()))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
        }

        private int GroupMasterId
        {
            get
            {
                int groupMasterId = 0;
                var group = (Group)Session["GroupInfo"];
                if (group != null)
                {
                    groupMasterId = group.GroupMasterID;
                }
                return groupMasterId;
            }
        }

        private DateTime? GroupStartDate
        {
            get
            {
                DateTime? groupStartDate = null;
                var group = (Group)Session["GroupInfo"];
                if (group != null)
                {
                    groupStartDate = group.StartDate;
                }
                return groupStartDate;
            }
        }

        private GroupPermissionInfo _objGroupPermission;
        private GroupManager _groupManager = new GroupManager();
        private CommonShared.Interface.IExcelUtil excelUtility;

        private int SessionUserId
        {
            get
            {
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                int.TryParse(loginId, out int loginUserId);
                return loginUserId;
            }
        }
        private List<BulkOperationResponse> _bulkOperationDetails
        {
            get
            {
                return (ViewState["BulkOperationResponse"] != null)
                    ? (List<BulkOperationResponse>)ViewState["BulkOperationResponse"]
                    : null;
            }
            set
            {
                ViewState["BulkOperationResponse"] = value;
            }
        }

        private bool IsDownloadErrosVisible { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
            }

            if (!Page.IsPostBack)
            {
                BindPatronDetails();
                BindGroupDetails();
            }
            RenderControls();
            lblErrorMsg.Text = String.Empty;
            if (Session["GroupInfo"] != null && (((Group)Session["GroupInfo"]).GroupExpired == true))
            {
                rblActionType.Enabled = uploadPatronFile.Enabled = btnSave.Enabled = ddlPlayerAction.Enabled = btnClearList.Enabled = false;
            }
        }

        protected void LbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            try
            {
                var fileName = IsRewardGroup ? REWARDGROUPPATRONS : GROUPPATRONS;
                Response.ContentType = "application/vnd.ms-excel";
                Response.AppendHeader("Content-Disposition", $"attachment; filename={fileName}.xlsx");
                Response.TransmitFile(Server.MapPath($"~/SampleDownloads/Limits/{fileName}.xlsx"));
                Response.Flush();
                Response.Close();
                return;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbDownloadSampleXls_Click", "GropuPatrons", ex.Message);
            }
        }

        protected void LnkDownloadErros_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_bulkOperationDetails.IsNullOrEmpty())
                {
                    var errorcollections = GetPlayerStatuses();
                    if (!errorcollections.IsNullOrEmpty())
                    {
                        var data = (from error in errorcollections
                                    select new
                                    {
                                        UniversalPlayerID = error.UniversalPlayerID.Trim(),
                                        Reason = error.Comments.Trim()
                                    }).ToList();

                        var datatable = CommonShared.Helpers.ListExtensions.ToDataTable(data);
                        var dataset = new DataSet();
                        dataset.Tables.Add(datatable);

                        ExportListFromTable(dataset, ErrorFileName);
                        ApiHelper.RestApiAccess.GetBulkOperationDetail(_bulkOperationDetails.FirstOrDefault().BulkID);
                    }
                    LnkDownloadErros.Visible = false;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
                ShowMessage(false, Localize("MSG_ERROR_DONLOAD"));
            }
        }

        protected void rblActionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RenderControls();
            ResetControl();
            ddlPlayerAction.SelectedIndex = 0;
            updEarnerRedeemer.Update();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            switch (rblActionType.SelectedIndex)
            {
                case 0:
                    UploadPlayerList();
                    break;

                case 1:
                    AddRemovePlyer(false);
                    break;

                case 2:
                    AddRemovePlyer(true);
                    break;

                default:
                    break;
            }
        }

        protected void btnClearList_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ManageGroupPatrons", "ShowWarningModalPatron();", true);
        }

        protected void btnViewList_Click(object sender, EventArgs e)
        {
            var tabNum = Request.QueryString["tab"];
            Response.Redirect(string.Format("ManageGroupPatronDetails.aspx?tab={0}", tabNum), false);
        }

        protected void ddlPlayerAction_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMsg.Text = string.Empty;
            updMessage.Update();
            ResetControl();

            int.TryParse(txtTotalPatrons.Text, out int totalPatrons);
            int.TryParse(txtTotalEarners.Text, out int totalEarners);
            int.TryParse(txtTotalRedeemers.Text, out int totalRedeemers);

            switch (ddlPlayerAction.SelectedIndex)
            {
                case (int)PlayerActionEnum.Earner:
                    if (totalPatrons == totalEarners)
                    {
                        ShowMessage(false, Localize("MSG_ERROR_ALREADY_EARNER"));
                        return;
                    }
                    else
                    {
                        SetAllPlayer(true, null);
                    }
                    break;

                case (int)PlayerActionEnum.Redeemer:
                    if (totalPatrons == totalRedeemers)
                    {
                        ShowMessage(false, Localize("MSG_ERROR_ALREADY_REDEEMER"));
                        return;
                    }
                    else
                    {
                        SetAllPlayer(null, true);
                    }
                    break;

                case (int)PlayerActionEnum.RedeemerAndEarner:
                    if ((totalPatrons == totalRedeemers)
                        && (totalPatrons == totalEarners))
                    {
                        ShowMessage(false, Localize("MSG_ERROR_ALREADY_EARNER_REDEEMER"));
                        return;
                    }
                    else
                    {
                        SetAllPlayer(true, true);
                    }
                    break;

                default:
                    break;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();            
            ddlPlayerAction.SelectedIndex = 0;
            lblErrorMsg.Text = string.Empty;
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            AddRemovePlyer(true, true);
            BindPatronDetails();
            ResetControl();
            ddlPlayerAction.SelectedIndex = 0;
            rblActionType.SelectedIndex = 0;
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ManageGroupPatrons", "HideWarningModalPatron();", true);
        }


        private void BindGroupDetails()
        {
            IsDownloadErrosVisible = false;
            try
            {
                Models.BO.Group.Group group = ApiHelper.RestApiAccess.GetGroupById(GroupMasterId);
                if (group != null)
                {
                    txtGroupName.Text = group.GroupName;
                    var groupTypes = ApiHelper.RestApiAccess.GetGroupTypes(new Models.BO.Filter.Group.GroupTypeFilter() { Active = true });

                    if (!groupTypes.IsNullOrEmpty()
                        && groupTypes.Any(g => g.GroupTypeId == Convert.ToInt32(group.GroupTypeID)))
                    {
                        var groupType = groupTypes.FirstOrDefault(g => g.GroupTypeId == Convert.ToInt32(group.GroupTypeID));
                        txtGroupType.Text = groupType.GroupTypeName;
                    }
                }
                _bulkOperationDetails = _groupManager.GetBulkOperationDetails(GroupMasterId, SessionUserId).ToList();

                if (!_bulkOperationDetails.IsNullOrEmpty()
                      && GetPlayerStatuses()?.Count() > 0)
                {
                    IsDownloadErrosVisible = true;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }
        public bool IsPatronListChanged()
        {
            bool isChanged = false;
            try
            {
                IEnumerable<Patron> result = ApiHelper.RestApiAccess.GetGroupPlayer(GroupMasterId, string.Empty, Int32.MaxValue, 0);
                if (!txtTotalPatrons.Text.Equals(result?.Count().ToString())
                     || ((rblActionType.SelectedIndex == 1 || rblActionType.SelectedIndex == 2) && !string.IsNullOrEmpty(txtPlayer.Text))
                     || (rblActionType.SelectedIndex == 0 && !string.IsNullOrEmpty(uploadPatronFile.FileName))
                    )
                {
                    isChanged = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckFormChanges", "ManageGroupPatrons", ex.ToString());
            }
            return isChanged;
        }

        private void BindPatronDetails()
        {
            try
            {
                var objPlayerManager = new PlayerManager();
                IEnumerable<Patron> result = ApiHelper.RestApiAccess.GetGroupPlayer(GroupMasterId, string.Empty, Int32.MaxValue, 0);
                txtTotalPatrons.Text = result?.Count().ToString();
                txtActivePatrons.Text = objPlayerManager.GetActivePlayersInGroup(GroupMasterId).ToString();
                if (IsRewardGroup)
                {
                    txtTotalEarners.Text = result?.Where(x => x.IsEarner.GetValueOrDefault()).Count().ToString();
                    txtTotalRedeemers.Text = result?.Where(x => x.IsRedeemer.GetValueOrDefault()).Count().ToString();
                }

                updTotalPatron.Update();
                updEarnerRedeemer.Update();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void UploadPlayerList()
        {
            try
            {
                LoggingManager.WriteInfo("Upload Player Started");
                if (string.IsNullOrEmpty(uploadPatronFile.FileName))
                {
                    ShowMessage(false, Localize("MSG_FILE_REQUIRED"));
                    return;
                }

                string fileExtension = Path.GetExtension(uploadPatronFile.FileName).ToLower();
                string filePath = "~/Uploads/Groups" + uploadPatronFile.FileName + Guid.NewGuid().ToString() + fileExtension;
                string path = Server.MapPath(filePath);
                uploadPatronFile.SaveAs(path);
                var players = ReadExcel(path);

                if (File.Exists(path)) File.Delete(path);

                if (players.IsNullOrEmpty()) return;

                if (ProcessBulkoperation(players))
                {
                    #region Assigning offers immediately after the group has started
                    DateTime currentDefaultPropertyDateTime = GetCurrentDefaultPropertyDateTime();
                    if (GroupStartDate != null && GroupStartDate.HasValue && GroupStartDate.Value.Date <= currentDefaultPropertyDateTime.Date)
                    {
                        LoggingManager.WriteInfo("Starting process for for sending request for assigning group offers");
                        GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
                        benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
                        benefitsAssignmentRequest.CurrentDate = currentDefaultPropertyDateTime;
                        benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
                        benefitsAssignmentRequest.GroupMasterID = GroupMasterId;
                        benefitsAssignmentRequest.RemoveGroupBenefits = false;
                        ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
                        LoggingManager.WriteInfo("Finished process for sending request for assigning group offers");
                    }
                    #endregion                    
                }

                LoggingManager.WriteInfo("Upload Player Finished");
            }
            catch (Exception ex)
            {
                ShowMessage(false, Globalize("GenericError"));
                ErrorLoggerDAL.ErrorLog("UploadPlayerList", "ManageGroupPatrons", ex.Message);
            }
        }

        private DateTime GetCurrentDefaultPropertyDateTime()
        {
            long propID = Convert.ToInt64(Session["DefaultProp"]);
            var currentPropertyDateTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propID);
            return currentPropertyDateTime;
        }

        private void AddRemovePlyer(bool isRemove, bool isClearList = false)
        {
            try
            {
                if (!isClearList && !IsValidatePlayer()) { return; }
                DateTimeOffset currentPropertyDateTimeOffset = WebAppPageHelper.GetPropertyDateTimeOffset(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]));
                string errorMessage;
                var patron = new Patron()
                {
                    GroupMasterID = GroupMasterId,
                    UniversalPlayerID = txtPlayer.Text.Trim(),
                    AddedDTO = currentPropertyDateTimeOffset,
                    IsRedeemer = chkRedeemer.Checked,
                    IsEarner = chkEarner.Checked,
                    IsDapOverrideGranted = _objGroupPermission.DAPOVERRIDE
                };

                if (isClearList)
                {
                    var result = ApiHelper.RestApiAccess.DeletePlayerFromGroup(GroupMasterId, String.Empty, out errorMessage);
                    ShowActionMessage(result, CLEAR, errorMessage);
                    if (GroupStartDate != null && string.IsNullOrEmpty(errorMessage) && GroupStartDate.HasValue && GroupStartDate.Value.Date <= currentPropertyDateTimeOffset.Date)
                    {
                        GroupBenefitsAssignRemove(currentPropertyDateTimeOffset.DateTime, String.Empty, true);
                    }
                }
                else if (isRemove && !isClearList)
                {
                    var result = ApiHelper.RestApiAccess.DeletePlayerFromGroup(GroupMasterId, patron.UniversalPlayerID, out errorMessage);
                    ShowActionMessage(result, REMOVE, errorMessage);
                    if (GroupStartDate != null && string.IsNullOrEmpty(errorMessage) && GroupStartDate.HasValue && GroupStartDate.Value.Date <= currentPropertyDateTimeOffset.Date)
                    {
                        GroupBenefitsAssignRemove(currentPropertyDateTimeOffset.DateTime, patron.UniversalPlayerID, true);
                    }
                }
                else
                {
                    List<Patron> patrons = new List<Patron>() { patron };
                    var result = ApiHelper.RestApiAccess.AddPlayersToGroup(GroupMasterId, patrons, out errorMessage);
                    ShowActionMessage(result, ADD, errorMessage);
                    #region Assign Benefits To Player

                    if (GroupStartDate != null && string.IsNullOrEmpty(errorMessage) && GroupStartDate.HasValue && GroupStartDate.Value.Date <= currentPropertyDateTimeOffset.Date)
                    {
                        GroupBenefitsAssignRemove(currentPropertyDateTimeOffset.DateTime, patron.UniversalPlayerID, false);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
                ShowMessage(false, Globalize("GenericError"));
            }
        }

        private void GroupBenefitsAssignRemove(DateTime currentDate, string universalPlayerId, bool isRemove = false)
        {
            LoggingManager.WriteInfo("Starting process for for sending request for assigning group offers");
            GroupBenefitsAssignmentRemovalRequest benefitsAssignmentRequest = new GroupBenefitsAssignmentRemovalRequest();
            benefitsAssignmentRequest.PropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
            benefitsAssignmentRequest.CurrentDate = currentDate;
            benefitsAssignmentRequest.UserID = (int)ApiHelper.SessionUserId;
            if (!string.IsNullOrEmpty(universalPlayerId))
            {
                benefitsAssignmentRequest.PlayerID = _objManager.GetPlayerId(universalPlayerId);
            }
            benefitsAssignmentRequest.GroupMasterID = GroupMasterId;
            benefitsAssignmentRequest.RemoveGroupBenefits = isRemove;
            ApiHelper.RestApiAccess.PostPublisherMessage(benefitsAssignmentRequest, GroupBenefits, MessageType.GroupBenefits);
            LoggingManager.WriteInfo("Finished process for for sending request for assigning group offers");

        }
        protected void SetAllPlayer(bool? isEarner = null, bool? isRedeemer = null)
        {
            try
            {
                string errorMessage;
                List<Patron> patrons = new List<Patron>()
                {
                    new Patron() { GroupMasterID = GroupMasterId, IsEarner = isEarner, IsRedeemer = isRedeemer }
                };
                var result = ApiHelper.RestApiAccess.SetAllAsEarnerRedeemer(GroupMasterId, patrons, out errorMessage);
                ShowActionMessage(result, SETALL, errorMessage);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
                ShowMessage(false, Globalize("GenericError"));
            }
        }

        private void ShowActionMessage(bool result, string action = ADD, string message = "")
        {
            if (!string.IsNullOrEmpty(message))
            {
                ShowMessage(false, message);
                return;
            }

            switch (action)
            {
                case ADD:
                    if (result)
                    {
                        ShowMessage(true, Localize("MSG_SUCCESS_ADD_PLAYER"));
                        ResetControl();
                        chkEarner.Checked = chkRedeemer.Checked = false;
                    }
                    else
                    {
                        ShowMessage(false, Localize("MSG_ERROR_ADD_PLAYER"));
                    }
                    break;

                case REMOVE:
                    if (result)
                    {
                        ShowMessage(true, Localize("MSG_SUCCESS_REMOVE_PLAYER"));
                        ResetControl();
                    }
                    else
                    {
                        ShowMessage(false, Localize("MSG_ERROR_REMOVE_PLAYER"));
                    }
                    break;

                case CLEAR:
                    if (result)
                    {
                        ShowMessage(true, Localize("MSG_SUCCESS_CLEAR_ALL"));
                    }
                    else
                    {
                        ShowMessage(false, Localize("MSG_ERROR_CLEAR_ALL"));
                    }
                    break;

                case SETALL:
                    if (result)
                    {
                        ShowMessage(true, string.Format(Localize("MSG_SUCCESS_SET_ALL_AS"), ddlPlayerAction.SelectedItem.Text));
                    }
                    else
                    {
                        ShowMessage(false, string.Format(Localize("MSG_ERROR_SET_ALL_AS"), ddlPlayerAction.SelectedItem.Text));
                    }
                    break;

                default:
                    ShowMessage(false, Globalize("GenericError"));
                    break;
            }

            BindPatronDetails();
            RenderControls();
        }

        private void ShowMessage(bool isSuccess, string msg)
        {
            lblErrorMsg.Text = string.Empty;
            lblErrorMsg.Text = msg;
            lblErrorMsg.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;

            updMessage.Update();
        }

        private void RenderControls()
        {
            divUploadList.Visible = false;
            divAddAndRemovePlayer.Visible = false;
            updEarnerRedeemer.Visible = false;

            ddlPlayerAction.Enabled = false;
            chkRedeemer.Visible = false;
            chkEarner.Visible = false;

            btnClearList.Enabled = false;
            btnViewList.Enabled = false;

            switch (rblActionType.SelectedIndex)
            {
                case 0: // Upload patron list 
                    divUploadList.Visible = true;
                    break;

                case 1:
                case 2:
                    divAddAndRemovePlayer.Visible = true;
                    break;

                default:
                    break;
            }

            int.TryParse(txtTotalPatrons.Text, out int totalPatron);
            if (IsRewardGroup)
            {
                updEarnerRedeemer.Visible = true;
                chkEarner.Visible = chkRedeemer.Visible = (rblActionType.SelectedIndex == 1);
                ddlPlayerAction.Enabled = (totalPatron) > 0;
            }
            if (totalPatron > 0)
            {
                btnViewList.Enabled = true;
                btnClearList.Enabled = true;
            }

            if (!_objGroupPermission.GROUPMANAGEMENT)
            {
                btnSave.Enabled = false;
                btnClearList.Enabled = false;
            }

            LnkDownloadErros.Visible = (IsDownloadErrosVisible);
        }

        private bool IsValidatePlayer()
        {
            LoggingManager.WriteInfo("IsValidatePlayer started...");

            if (string.IsNullOrEmpty(txtPlayer.Text.Trim()))
            {
                ShowMessage(false, Localize("MSG_INVALID_PLAYER_ID"));
                return false;
            }

            LoggingManager.WriteInfo("IsValidatePlayer finished...");
            return true;
        }

        /// <summary>
        /// Reads the excel.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        private List<GroupPlayer> ReadExcel(string path)
        {
            string fileExtension = Path.GetExtension(path).ToLower();
            List<GroupPlayer> players = new List<GroupPlayer>();
            DataTable dtPatrons;
            bool success = true;
            try
            {
                excelUtility = new ExcelUtil(path);
                if (fileExtension.ToUpper() != XLSX_FORMAT && fileExtension.ToUpper() != XLS_FORMAT && fileExtension.ToUpper() != CSV_FORMAT)
                {
                    ShowMessage(false, Localize("MSG_INVALID_FILE_FORMAT"));
                    success = false;
                }
                else if (fileExtension.ToUpper() == CSV_FORMAT)
                {
                    dtPatrons = excelUtility.ConvertCSVtoDataTable();
                    if (dtPatrons != null)
                    {
                        players = dtPatrons.ToList<GroupPlayer>();
                    }
                }
                else if (fileExtension.ToUpper() == XLSX_FORMAT || fileExtension.ToUpper() == XLS_FORMAT)
                {
                    DataSet dsPatrons = excelUtility.ExcelAsDataSet();
                    if (dsPatrons != null && dsPatrons.Tables.Count > 0)
                    {
                        players = dsPatrons.Tables[0].ToList<GroupPlayer>();
                    }
                }
                if (success
                    && (players.Count == 0 || !players.Any(x => !string.IsNullOrEmpty(x.UniversalPlayerID))))
                {
                    ShowMessage(false, Localize("MSG_INVALID_FILE_CONTENT"));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return players;
        }

        private bool ProcessBulkoperation(IEnumerable<GroupPlayer> players)
        {
            try
            {
                BulkRequest bulkRequest = new BulkRequest { Requests = new List<BulkOperationRequest>() };
                Dictionary<string, string> _headers = new Dictionary<string, string>
                {
                    { "content-type", "application/json;" },
                    { "UserId", ApiHelper.SessionUserId.ToString() }
                };

                BulkApiRequestToAddPlayer(bulkRequest, _headers, players);
                var result = ApiHelper.RestApiAccess.BulkOperation(bulkRequest);
                if (!result.IsNullOrEmpty())
                {
                    var bulkResponse = JsonConvert.DeserializeObject<BulkResponse>(result);
                    if (!bulkResponse.Single.Responses.IsNullOrEmpty()
                        && bulkResponse.Single.Responses.ElementAt(0).Id != Guid.Empty)
                    {
                        var isSaved = _groupManager.InsertBulkReference(bulkResponse.Single.Responses.ElementAt(0).Id, GroupMasterId, (int)InterfacesEnum.OasisLoyaltyWeb, SessionUserId);

                        if (isSaved)
                        {
                            ShowMessage(true, Localize("MSG_PLAYERS_UPLOAD"));
                            return true;
                        }
                        else
                        {
                            ShowMessage(false, Globalize("GenericError"));
                            return false;

                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
                ShowMessage(false, Globalize("GenericError"));
                return false;
            }
        }

        private void BulkApiRequestToAddPlayer(BulkRequest bulkRequest, Dictionary<string, string> _headers, IEnumerable<GroupPlayer> players)
        {
            try
            {
                var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                var results = WebAppPageHelper.GetBatch<GroupPlayer>(players.ToList(), StaticGlobalInfo.objConfigInfo.BatchSizeGroupPatronUpload);
                foreach (var request in results)
                {
                    bulkRequest.Requests.Add(new BulkOperationRequest()
                    {
                        Id = $"AddPlayerToGroup-{Guid.NewGuid()}",
                        Headers = _headers,
                        Method = HttpMethod.Post,
                        Url = ApiHelper.RestApiAccess.GetAddPlayersToGroupApiEndPoint(GroupMasterId),
                        Body = GetRequestBodyToAddPlayer(request)
                    });
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
                ShowMessage(false, Globalize("GenericError"));
            }
        }

        private IEnumerable<Patron> GetRequestBodyToAddPlayer(List<GroupPlayer> players)
        {
            DateTimeOffset currentPropertyDateTimeOffset = WebAppPageHelper.GetPropertyDateTimeOffset(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]));
            var apiRequestBody = new List<Patron>();
            try
            {
                foreach (var player in players)
                {
                    var patron = new Patron();
                    patron.GroupMasterID = GroupMasterId;
                    patron.UniversalPlayerID = player.UniversalPlayerID.Trim();
                    patron.IsEarner = player.Earner != null && player.Earner.Equals(YES, StringComparison.InvariantCultureIgnoreCase);
                    patron.IsRedeemer = player.Redeemer != null && player.Redeemer.Equals(YES, StringComparison.InvariantCultureIgnoreCase);
                    patron.IsDapOverrideGranted = _objGroupPermission.DAPOVERRIDE;
                    patron.AddedDTO = currentPropertyDateTimeOffset;
                    apiRequestBody.Add(patron);
                }
            }
            catch (Exception)
            {
                ShowMessage(false, Globalize("GenericError"));
            }

            return apiRequestBody;
        }

        /// <summary>
        /// Exports the list from table.
        /// </summary>
        private void ExportListFromTable(DataSet data, string fileName)
        {
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", fileName));
            Response.Clear();

            MemoryStream result = null;
            try
            {
                ExcelHandler exclhndlr = new ExcelHandler();
                result = exclhndlr.ExportDataToExcel(data);
                Response.BinaryWrite(result.GetBuffer());
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                if (result != null)
                {
                    result.Dispose();
                }
            }
        }

        private List<PlayerStatus> GetPlayerStatuses()
        {
            LoggingManager.WriteInfo("GetPlayerStatuses started...");
            var playerStatusList = new List<PlayerStatus>();
            try
            {
                foreach (var response in _bulkOperationDetails)
                {
                    if (response.HttpStatus == (int)HttpStatusCode.OK)
                    {
                        var apiresponse = JsonConvert.DeserializeObject<ApiResponse<PlayerStatus>>(response.Response);
                        if (apiresponse != null
                            && apiresponse.Result != null)
                        {
                            playerStatusList.AddRange(apiresponse.Result);
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(response.Request))
                        {
                            var patrons = JsonConvert.DeserializeObject<List<Patron>>(response.Request);
                            var errorList = new List<ATI.Loyalty.Common.Data.Models.ErrorModel>();
                            if (!string.IsNullOrEmpty(response.Response))
                            {
                                errorList = JsonConvert.DeserializeObject<ATI.Loyalty.Common.Data.Models.ApiResponseModel<string>>(response.Response)?.Errors;
                            }

                            var errors = patrons?.Select(p => new PlayerStatus()
                            {
                                UniversalPlayerID = p.UniversalPlayerID,
                                Comments = (errorList != null && errorList.Count() > 0) ? errorList[0].Detail : "Internal server error"
                            });

                            if (!errors.IsNullOrEmpty()) { playerStatusList.AddRange(errors); }
                        }
                    }
                }

                LoggingManager.WriteInfo("GetPlayerStatuses finished.");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbDownloadSampleXls_Click", "GetPlayerStatuses", ex.Message);

                throw;
            }
            return playerStatusList;
        }

        private void ResetControl()
        {
            txtPlayer.Text = String.Empty;
            updTotalPatron.Update();
        }
    }
}