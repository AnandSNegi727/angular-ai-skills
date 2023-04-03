using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Models.BO.GroupsAndRewards;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp
{
    // TODO : work in progres 
    public partial class ManageGroupPatrons : BasePage
    {
        private bool IsCorporateGroup
        {
            get
            {
                return (Request.QueryString["corp"] != null && Request.QueryString["corp"] == "true" ? true : false);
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
                Response.ContentType = "application/vnd.ms-excel";
                Response.AppendHeader("Content-Disposition", "attachment; filename=GroupPatrons.xlsx");
                Response.TransmitFile(Server.MapPath("~/SampleDownloads/Limits/GroupPatrons.xlsx"));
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
                    // TODO : Bulk Upload work 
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
            // TODO: Need to redirect to View/Update patron list screen 
            // Response.Redirect("")/
        }



        private void BindGroupDetails()
        {
        }

        private void BindPatronDetails()
        {
            try
            {
                // TODO: hard code value 1 need to replace with actual group id 
                //IEnumerable<Patron> result = ApiHelper.RestApiAccess.GetGroupPlayer(1);
                //txtTotalPatrons.Text = result?.Count().ToString();
                //txtTotalEarners.Text = result?.Count().ToString();
                //txtTotalRedeemers.Text = result?.Count().ToString();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void AddRemovePlyer(bool isRemove, bool isClearAll = false)
        {
            try
            {
                var patron = new Patron()
                {
                    Active = isRemove ? true : false,
                    GroupMasterID = 1,
                };

                if (!isClearAll)
                {
                    patron.PlayerID = long.Parse(txtPlayer.Text); // this need to be chagne 
                }
                else
                {
                    patron.PlayerID = null;
                }

                if (isRemove)
                {
                    ApiHelper.RestApiAccess.RemovePlayerFromGroup(patron, 1, isClearAll);
                    ShowMessage(true, "");
                }
                else
                {
                    ApiHelper.RestApiAccess.AddPlayerToGroup(patron, 1);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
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
            divTotalEarners.Visible = false;
            divTotalRedeemers.Visible = false;

            chkRedeemer.Visible = false;
            chkEarner.Visible = false;

            switch (rblActionType.SelectedIndex)
            {
                case 0:
                    divUploadList.Visible = true;
                    break;

                case 1:
                case 2:
                    divAddAndRemovePlayer.Visible = true;
                    break;

                default:
                    break;
            }

            if (IsCorporateGroup)
            {
                divTotalEarners.Visible = true;
                divTotalRedeemers.Visible = true;
                chkEarner.Visible = true;
                chkRedeemer.Visible = true;
            }
        }

    }
}