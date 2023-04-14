using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Entity.BulkApi;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using CommonShared = ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    // TODO : work in progres 

    public partial class ManageGroupPatrons : BasePage
    {
        enum PlayerActionEnum
        {
            Earner = 1,
            Redeemer = 2,
            RedeemerAndEarner = 3
        }

        private const string ADD = "ADD";
        private const string REMOVE = "REMOVE";
        private const string CLEAR = "CLEAR";
        private const string SETALL = "SETALL";

        private const string XLSX_FORMAT = ".XLSX";
        private const string XLS_FORMAT = ".XLS";
        private const string CSV_FORMAT = ".CSV";

        private bool IsCorporateGroup => (Request.QueryString["isreward"] != null && Request.QueryString["isreward"] == "true");

        private int GroupMasterId
        {
            get
            {
                if (Request.QueryString["grpid"] != null
                    && int.TryParse(Request.QueryString["grpid"].ToString(), out int groupMasterId))
                {
                    return groupMasterId;
                }
                return 0;
            }
        }

        GroupPermissionInfo _objGroupPermission;


        private CommonShared.Interface.IExcelUtil excelUtility;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
            }

            if (!Page.IsPostBack)
            {
                BindGroupDetails();
                BindPatronDetails();
            }
            RenderControls();
        }

        protected void LbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            try
            {
                var fileName = IsCorporateGroup ? "RewardGroupPatrons" : "GroupPatrons";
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
        }

        protected void rblActionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RenderControls();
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
            AddRemovePlyer(true, true);
        }

        protected void btnViewList_Click(object sender, EventArgs e)
        {
            Response.Redirect($"ManageGroupPatronDetails.aspx?{Request.Url.Query}", false);
        }

        protected void ddlPlayerAction_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ddlPlayerAction.SelectedIndex)
            {
                case (int)PlayerActionEnum.Earner:
                    SetAllPlayer(true, null);
                    break;

                case (int)PlayerActionEnum.Redeemer:
                    SetAllPlayer(null, true);
                    break;

                case (int)PlayerActionEnum.RedeemerAndEarner:
                    SetAllPlayer(true, true);
                    break;

                default:
                    break;
            }
        }





        private void BindGroupDetails()
        {
            try
            {
                var group = ApiHelper.RestApiAccess.GetGroupById(GroupMasterId);
                if (group != null)
                {
                    txtGroupName.Text = group.GroupName;
                    txtGroupType.Text = group.GroupTypeName;
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindPatronDetails()
        {
            try
            {
                IEnumerable<Patron> result = ApiHelper.RestApiAccess.GetGroupPlayer(GroupMasterId);
                txtTotalPatrons.Text = result?.Count().ToString();
                if (IsCorporateGroup)
                {
                    txtTotalEarners.Text = result?.Where(x => x.IsEarner.GetValueOrDefault()).Count().ToString();
                    txtTotalRedeemers.Text = result?.Where(x => x.IsRedeemer.GetValueOrDefault()).Count().ToString();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void UploadPlayerList()
        {
            bool deleteFile = false;
            string path = string.Empty;
            try
            {
                LoggingManager.WriteInfo("Upload Player Started");
                if (string.IsNullOrEmpty(uploadPatronFile.FileName))
                {
                    ShowMessage(false, "Please select a file to upload");
                    return;
                }

                string fileExtension = Path.GetExtension(uploadPatronFile.FileName).ToLower();
                string filePath = "~/Uploads/Groups" + uploadPatronFile.FileName + Guid.NewGuid().ToString() + fileExtension;
                path = Server.MapPath(filePath);

                uploadPatronFile.SaveAs(path);
                var universalPlayerIds = ReadExcel(path);
                deleteFile = true;

                if (universalPlayerIds.IsNullOrEmpty()) return;


                Bulkoperation(universalPlayerIds);
                //IEnumerable<string> duplicates = universalPlayerIds.GroupBy(x => x.UniversalPlayerID)
                //                        .Where(g => g.Count() > 1)
                //                        .Select(x => x.Key);


                LoggingManager.WriteInfo("Upload Player Finished");
            }
            catch (Exception ex)
            {
                ShowMessage(false, "Something went wrong. Please try again later");
                ErrorLoggerDAL.ErrorLog("UploadPlayerList", "ManageGroupPatrons", ex.Message);
            }
            finally
            {
                if (deleteFile && File.Exists(path))
                    File.Delete(path);
            }
        }

        private void AddRemovePlyer(bool isRemove, bool isClearList = false)
        {
            try
            {
                if (!IsValidatePlayer()) { return; }
                DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[CommonShared.GlobalConstants.DEFAULTPROP]));

                var patron = new Patron()
                {
                    GroupMasterID = GroupMasterId,
                    UniversalPlayerID = txtPlayer.Text.Trim(),
                    AddedDTO = currentPropertyDateTime,
                    IsRedeemer = chkRedeemer.Checked,
                    IsEarner = chkEarner.Checked
                };

                if (isClearList)
                {
                    var result = ApiHelper.RestApiAccess.DeletePlayerFromGroup(GroupMasterId, String.Empty, out string message);
                    ShowActionMessage(result, CLEAR);
                }
                else if (isRemove && !isClearList)
                {
                    var result = ApiHelper.RestApiAccess.DeletePlayerFromGroup(GroupMasterId, patron.UniversalPlayerID, out string message);
                    ShowActionMessage(result, REMOVE);
                }
                else
                {
                    List<Patron> patrons = new List<Patron>() { patron };
                    var result = ApiHelper.RestApiAccess.AddPlayersToGroup(GroupMasterId, patrons, out string message);
                    ShowActionMessage(result, ADD);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        protected void SetAllPlayer(bool? isEarner = null, bool? isRedeemer = null)
        {
            try
            {
                List<Patron> patrons = new List<Patron>() { new Patron() { IsEarner = isEarner, IsRedeemer = isRedeemer } };
                var result = ApiHelper.RestApiAccess.SetAllAsEarnerRedeemer(GroupMasterId, patrons,out string message);
                ShowActionMessage(result, SETALL);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void ShowActionMessage(bool result, string action = ADD)
        {
            switch (action)
            {
                case ADD:
                    if (result)
                    {
                        ShowMessage(true, "Player added successfully in group.");
                    }
                    else
                    {
                        ShowMessage(false, "An error occured while adding player in group.");
                    }
                    break;

                case REMOVE:
                    if (result)
                    {
                        ShowMessage(true, "Player removed successfully from group.");
                    }
                    else
                    {
                        ShowMessage(false, "An error occured while removing from group.");
                    }
                    break;

                case CLEAR:
                    if (result)
                    {
                        ShowMessage(true, "Players cleared successfully from group.");
                    }
                    else
                    {
                        ShowMessage(false, "An error occured while clearing group.");
                    }
                    break;

                case SETALL:
                    if (result)
                    {
                        ShowMessage(true, $"Successfully setted all player as {ddlPlayerAction.SelectedItem.Text} in group.");
                    }
                    else
                    {
                        ShowMessage(false, "An error occured while seting all as  earner/redeemer in group.");
                    }
                    break;

                default:
                    ShowMessage(false, "An error occured.");
                    break;
            }

        }

        private void ShowMessage(bool isSuccess, string msg)
        {
            lblErrorMsg.Text = string.Empty;
            lblErrorMsg.Text = msg;
            lblErrorMsg.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void RenderControls()
        {
            divUploadList.Visible = false;
            divAddAndRemovePlayer.Visible = false;
            divEarnerRedemerDetails.Visible = false;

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
            if (IsCorporateGroup)
            {
                divEarnerRedemerDetails.Visible = true;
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
        }

        private bool IsValidatePlayer()
        {
            if (string.IsNullOrEmpty(txtPlayer.Text.Trim()))
            {
                ShowMessage(false, "Please enter a valid PlayerId.");
                return false;
            }

            return true;

        }


        /// <summary>
        /// Reads the excel.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        private List<Patron> ReadExcel(string path)
        {
            string fileExtension = Path.GetExtension(path).ToLower();
            List<Patron> universalPlayerIds = new List<Patron>();
            DataTable dtPatrons;
            bool success = true;
            try
            {
                excelUtility = new ExcelUtil(path);
                if (fileExtension.ToUpper() != XLSX_FORMAT && fileExtension.ToUpper() != XLS_FORMAT && fileExtension.ToUpper() != CSV_FORMAT)
                {
                    ShowMessage(false, "invalid file format");
                    success = false;
                }
                else if (fileExtension.ToUpper() == CSV_FORMAT)
                {
                    dtPatrons = excelUtility.ConvertCSVtoDataTable();
                    if (dtPatrons != null)
                    {
                        universalPlayerIds = dtPatrons.ToList<Patron>();
                    }
                }
                else if (fileExtension.ToUpper() == XLSX_FORMAT || fileExtension.ToUpper() == XLS_FORMAT)
                {
                    DataSet dsPatrons = excelUtility.ExcelAsDataSet();
                    if (dsPatrons != null && dsPatrons.Tables.Count > 0)
                    {
                        universalPlayerIds = dsPatrons.Tables[0].ToList<Patron>();
                    }
                }
                if (success
                    && (universalPlayerIds.Count == 0 || !universalPlayerIds.Any(x => !string.IsNullOrEmpty(x.UniversalPlayerID))))
                {
                    ShowMessage(false, "The selected file has invalid content");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return universalPlayerIds;
        }

        private void Bulkoperation(IEnumerable<Patron> players)
        {
            try
            {
                BulkRequest bulkRequest = new BulkRequest { Requests = new List<BulkOperationRequest>() };
                Dictionary<string, string> _headers = new Dictionary<string, string>
                {
                    { "content-type", "application/json;" },
                    { "x-user-id", ApiHelper.SessionUserId.ToString() }
                };

                BulkApiRequestToAddPlayer(bulkRequest, _headers, players);

                var result = ApiHelper.RestApiAccess.BulkOperation(bulkRequest);
                // TODO : need to capture bulk id for references 
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
                throw;
            }
        }

        private void BulkApiRequestToAddPlayer(BulkRequest bulkRequest, Dictionary<string, string> _headers, IEnumerable<Patron> players)
        {
            try
            {
                var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                var _logger = LoggingManagerSerilog.Log;
                var apiClientConfig = new ApiClientConfiguration(_logger, connectionString);
                var apiUrl = $"{apiClientConfig.GetBackendApiAddress()}/api/v1/group/{GroupMasterId}/player";

                int batchSize = StaticGlobalInfo.objConfigInfo.BatchSizeGroupPatronUpload;
                var results = WebAppPageHelper.GetBatch<Patron>(players.ToList(), StaticGlobalInfo.objConfigInfo.BatchSizeGroupPatronUpload);
                foreach (var request in results)
                {
                    bulkRequest.Requests.Add(new BulkOperationRequest()
                    {
                        Id = $"AddPlayerToGroup-{Guid.NewGuid()}",
                        Headers = _headers,
                        Method = HttpMethod.Post,
                        Url = apiUrl,
                        Body = GetRequestBodyToAddPlayer(request)
                    });
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private object GetRequestBodyToAddPlayer(List<Patron> players)
        {
            DateTime currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]));
            var apiRequestBody = players.Select(p => new Patron()
            {
                GroupMasterID = GroupMasterId,
                UniversalPlayerID = p.UniversalPlayerID,
                IsEarner = p.IsEarner,
                IsRedeemer = p.IsRedeemer,
                IsDapOverrideGranted = _objGroupPermission.DAPOVERRIDE,
                AddedDTO = currentPropertyDateTime
            });

            return apiRequestBody;
        }
    }
}