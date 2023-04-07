using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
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

        private bool IsCorporateGroup => (Request.QueryString["isreward"] != null && Request.QueryString["isreward"] == "true");

        public int GroupMasterId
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

        protected void Page_Load(object sender, EventArgs e)
        {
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
            // TODO :  bulk api call 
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
                    AddedDTO = currentPropertyDateTime
                };


                if (isClearList)
                {
                    var result = ApiHelper.RestApiAccess.DeletePlayerFromGroup(GroupMasterId, String.Empty);
                    ShowMessage(result);
                }

                else if (isRemove && !isClearList)
                {
                    var result = ApiHelper.RestApiAccess.DeletePlayerFromGroup(GroupMasterId, patron.UniversalPlayerID);
                    ShowMessage(result);
                }
                else
                {
                    List<Patron> patrons = new List<Patron>() { patron };
                    var result = ApiHelper.RestApiAccess.AddPlayersToGroup(GroupMasterId, patrons);
                    ShowMessage(result);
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
                var result = ApiHelper.RestApiAccess.SetAllAsEarnerRedeemer(GroupMasterId, patrons);
                ShowMessage(result);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void ShowMessage(bool result)
        {
            if (result)
            {
                ShowMessage(true, "Player removed successfully from group.");
            }
            else
            {
                ShowMessage(false, "An error occured while removing player from group.");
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
    }
}