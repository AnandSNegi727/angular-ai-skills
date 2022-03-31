using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Authentication;
using HA.Flex.Data;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using BUSINESS.Manager;
using System.Linq;
using HA.HALo.WebApp.Resources;

namespace HA.HALo.WebApp.UCConfig
{
    public partial class AuthorizeExt : System.Web.UI.UserControl
    {
        private const string OVERRIDETYPE = "overRideType";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string OBJ_ENTITY = "objEntity";
        SessionInfo _objSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly PurgeExceptionDAL _purgeExceptionDal = new PurgeExceptionDAL();

        public event EventHandler UserControlCloseButtonClicked;
        public event EventHandler OnAuthorizationSuccessfull;
        private readonly CampaignManagementManager _manager = new CampaignManagementManager();
        private void OnUserControlCloseButtonClick()
        {
            if (UserControlCloseButtonClicked != null)
            {
                UserControlCloseButtonClicked(this, EventArgs.Empty);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            _objSessionInfo = (SessionInfo)Session["UserSessionData"];
            _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
        }

        public void Refresh()
        {
            MsgBox.Visible = false;
            AuthBox.Visible = true;
            lblMessage.Text = string.Empty;
            lblError.Text = string.Empty;
            TxtAuthComment.Text = string.Empty;
            TxtAuthorisationPwd.Text = string.Empty;
            //ddlReason.SelectedIndex = -1;
        }

        public void Process(dynamic objEntity, UC_X_OverrideType overRideType)
        {
            ViewState["objEntity"] = objEntity;
            ViewState["overRideType"] = overRideType;
            ShowHideControls(overRideType);
        }

        private void ShowHideControls(UC_X_OverrideType overRideType)
        {
            pnlReason.Style.Add("display", overRideType.ShowReason ? "block" : "none");
            pnlComment.Style.Add("display", overRideType.ShowComment ? "block" : "none");
            pnlPass.Style.Add("display", overRideType.ShowPassword ? "block" : "none");
            reqReason.Style.Add("display", overRideType.RequireReason ? "block" : "none");
            reqPass.Style.Add("display", overRideType.RequirePassword ? "block" : "none");
            reqComment.Style.Add("display", overRideType.RequireComment ? "block" : "none");

            switch (ViewState["objEntity"].GetType().ToString())
            {
                case "HA.HALo.WebApp.Entity.PurgeException":
                    {
                        pnlReason.Style.Add("display", "none");
                        reqReason.Style.Add("display", "none");
                        break;
                    }
                case "HA.HALo.WebApp.Entity.OverflowEarning":
                    {
                        var overrideType = (UC_X_OverrideType)ViewState["overRideType"];
                        PlayerManager objPlayerManager = new PlayerManager();
                        ddlReason.DataSource = objPlayerManager.GetOverrideReasons(overrideType.OverrideTypeId);
                        ddlReason.DataTextField = "OverrideReason";
                        ddlReason.DataValueField = "ID";
                        ddlReason.DataBind();
                        ddlReason.Items.Insert(0, new ListItem("Select Reason", "0"));
                        //pnlReason.Style.Add("display", "none");
                        //reqReason.Style.Add("display", "none");
                        break;
                    }
                case "HA.HALo.WebApp.Entity.CampaignCodes":
                    {
                        var overrideType = (UC_X_OverrideType)ViewState["overRideType"];
                        PlayerManager objPlayerManager = new PlayerManager();
                        ddlReason.DataSource = objPlayerManager.GetOverrideReasons(overrideType.OverrideTypeId);
                        ddlReason.DataTextField = "OverrideReason";
                        ddlReason.DataValueField = "ID";
                        ddlReason.DataBind();
                        ddlReason.Items.Insert(0, new ListItem("Select Reason", "0"));
                        break;
                    }
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnSubmit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSubmit_OnClick(object sender, EventArgs e)
        {
            if (Authorize())
            {
                long propertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
                switch (ViewState[OBJ_ENTITY].GetType().ToString())
                {
                    case "HA.HALo.WebApp.Entity.PurgeException":
                        {
                            var objEntity = (PurgeException)ViewState[OBJ_ENTITY];
                            DataSet result = objEntity.Active == true
                                ? _purgeExceptionDal.InsertPurgeException(objEntity)
                                : _purgeExceptionDal.DeletePurgeException(objEntity);

                            if (Convert.ToInt64(result.Tables[0].Rows[0]["result"]) > 0)
                            {
                                FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.Trim(),
                                    string.Empty, _objSessionInfo.LoginName, string.Empty, _objSessionInfo.LoginName,
                                    Convert.ToInt64(result.Tables[0].Rows[0]["playerId"]), propertyId,
                                    OverRideType.PurgeException, _objSessionInfo.LoginName,
                                    Convert.ToInt64(result.Tables[0].Rows[0]["result"]), null, null);
                                lblMessage.Text =
                                    string.Format(
                                        objEntity.Active
                                            ? Resources.Resource.Player_Added_Msg
                                            : Resources.Resource.Player_Removed_Msg,
                                        result.Tables[0].Rows[0]["PlayerName"],
                                        result.Tables[0].Rows[0]["UniversalPlayerId"]);
                                MsgBox.Visible = true;
                                AuthBox.Visible = false;
                            }
                            else if (Convert.ToInt64(result.Tables[0].Rows[0]["result"]) == -1)
                            {
                                lblMessage.Text = objEntity.Active
                                    ? Resources.Resource.Player_Exist_Msg
                                    : Resources.Resource.Exception_Msg;
                                MsgBox.Visible = true;
                                AuthBox.Visible = false;
                            }
                            else if (Convert.ToInt64(result.Tables[0].Rows[0]["result"]) == -2)
                            {
                                lblMessage.Text = objEntity.Active
                                    ? Resources.Resource.Player_NotFound_Msg
                                    : Resources.Resource.Exception_Msg;
                                MsgBox.Visible = true;
                                AuthBox.Visible = false;
                            }
                            break;
                        }
                    case "HA.HALo.WebApp.Entity.CampaignCodes":
                        {
                            var objEntity = (CampaignCodes)ViewState[OBJ_ENTITY];
                            var manager = new CampaignManagementManager();
                            long? resonId = !ddlReason.Visible ? null : (long?)Convert.ToInt64(ddlReason.SelectedValue);
                            long? passwordUsed = TxtAuthorisationPwd.Visible ? string.IsNullOrEmpty(TxtAuthorisationPwd.Text) ? 0 : 1 : 0;
                            if (objEntity.CampaignStatus == -1)
                            {
                                long transId = manager.DeployCampaign(objEntity.CampaignId, _objSessionInfo.LoginName,
                                    Request.UserHostAddress, propertyId);
                                if (transId > 0)
                                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.Trim(),
                                       string.Empty, _objSessionInfo.LoginName, string.Empty, _objSessionInfo.LoginName,
                                       0, propertyId,
                                       OverRideType.DeployCampaign, _objSessionInfo.LoginName,
                                        objEntity.CampaignId, resonId, passwordUsed);
                            }
                            if (objEntity.CampaignStatus == 6)
                            {
                                long result = manager.UpdateCampaign(objEntity.Campaign);
                                if (result > 0)
                                {
                                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.Trim(),
                                        string.Empty, _objSessionInfo.LoginName, string.Empty, _objSessionInfo.LoginName,
                                        0, propertyId,
                                        OverRideType.ApproveCampaign, _objSessionInfo.LoginName,
                                         objEntity.CampaignId, resonId, passwordUsed);
                                    if (objEntity.BCOPackages != null && objEntity.BCOPackages.Count > 0)
                                    {
                                        var BCOPackages = objEntity.BCOPackages;

                                        var packages = BCOPackages.Select(x => { x.CampaignId = objEntity.CampaignId; return x; }).ToList();
                                        _manager.InsertUpdateBCOPackage(packages, _objSessionInfo.LoginName);
                                    }
                                    var ManageCampaign = (ManageCampaignEdit)this.Parent.Page;
                                    ManageCampaign.CampaignDocumentsInsUpdate(objEntity.CampaignId, (FileUpload)ManageCampaign.FileUploadDocument);
                                    ManageCampaign.CampaignDocumentsInsUpdate(objEntity.CampaignId, (FileUpload)ManageCampaign.FileUploadImage);
                                }
                            }
                            if (objEntity.CampaignStatus == 1)
                            {
                                long result = manager.UpdateCampaign(objEntity.Campaign);
                                if (result > 0)
                                {
                                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.Trim(),
                                        string.Empty, _objSessionInfo.LoginName, string.Empty, _objSessionInfo.LoginName,
                                        0, propertyId,
                                        OverRideType.ActivateCampaign, _objSessionInfo.LoginName,
                                         objEntity.CampaignId, resonId, passwordUsed);
                                    if (objEntity.BCOPackages != null && objEntity.BCOPackages.Count > 0)
                                    {
                                        var BCOPackages = objEntity.BCOPackages;

                                        var packages = BCOPackages.Select(x => { x.CampaignId = objEntity.CampaignId; return x; }).ToList();
                                        _manager.InsertUpdateBCOPackage(packages, _objSessionInfo.LoginName);
                                    }
                                    var ManageCampaign = (ManageCampaignEdit)this.Parent.Page;
                                    ManageCampaign.CampaignDocumentsInsUpdate(objEntity.CampaignId, (FileUpload)ManageCampaign.FileUploadDocument);
                                    ManageCampaign.CampaignDocumentsInsUpdate(objEntity.CampaignId, (FileUpload)ManageCampaign.FileUploadImage);
                                }
                            }
                            if (objEntity.CampaignStatus == 7)
                            {
                                long result = manager.UpdateCampaign(objEntity.Campaign);
                                if (result > 0)
                                {
                                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.Trim(),
                                        string.Empty, _objSessionInfo.LoginName, string.Empty, _objSessionInfo.LoginName,
                                        0, propertyId,
                                        OverRideType.SuspendedCampaign, _objSessionInfo.LoginName,
                                         objEntity.CampaignId, resonId, passwordUsed);
                                    if (objEntity.BCOPackages != null && objEntity.BCOPackages.Count > 0)
                                    {
                                        var BCOPackages = objEntity.BCOPackages;

                                        var packages = BCOPackages.Select(x => { x.CampaignId = objEntity.CampaignId; return x; }).ToList();
                                        _manager.InsertUpdateBCOPackage(packages, _objSessionInfo.LoginName);
                                    }
                                    var ManageCampaign = (ManageCampaignEdit)this.Parent.Page;
                                    ManageCampaign.CampaignDocumentsInsUpdate(objEntity.CampaignId, (FileUpload)ManageCampaign.FileUploadDocument);
                                    ManageCampaign.CampaignDocumentsInsUpdate(objEntity.CampaignId, (FileUpload)ManageCampaign.FileUploadImage);
                                }
                            }
                            if (objEntity.CampaignStatus == 9)
                            {
                                long result = manager.UpdateCampaign(objEntity.Campaign);
                                if (result > 0)
                                {
                                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.Trim(),
                                        string.Empty, _objSessionInfo.LoginName, string.Empty, _objSessionInfo.LoginName,
                                        0, propertyId,
                                        OverRideType.CampaignNotApproved, _objSessionInfo.LoginName,
                                         objEntity.CampaignId, resonId, passwordUsed);
                                    if (objEntity.BCOPackages != null && objEntity.BCOPackages.Count > 0)
                                    {
                                        var BCOPackages = objEntity.BCOPackages;

                                        var packages = BCOPackages.Select(x => { x.CampaignId = objEntity.CampaignId; return x; }).ToList();
                                        _manager.InsertUpdateBCOPackage(packages, _objSessionInfo.LoginName);
                                    }
                                    var ManageCampaign = (ManageCampaignEdit)this.Parent.Page;
                                    ManageCampaign.CampaignDocumentsInsUpdate(objEntity.CampaignId, (FileUpload)ManageCampaign.FileUploadDocument);
                                    ManageCampaign.CampaignDocumentsInsUpdate(objEntity.CampaignId, (FileUpload)ManageCampaign.FileUploadImage);
                                }
                            }
                            OnAuthorizationSuccessfull(objEntity, EventArgs.Empty);
                            break;
                        }
                }
            }
        }

        protected void btnClose_OnClick(object sender, EventArgs e)
        {
            OnUserControlCloseButtonClick();
        }

        protected void btnCancel_OnClick(object sender, EventArgs e)
        {
            OnUserControlCloseButtonClick();
        }

        /// <summary>
        /// Authorizes this instance.
        /// </summary>
        /// <returns></returns>
        private bool Authorize()
        {
            bool result = false;
            var objLoginManager = new LoginManager();
            List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = null;
            UC_X_OverrideType overridetype = (UC_X_OverrideType)ViewState[OVERRIDETYPE];
            try
            {
                if (overridetype.ShowPassword && overridetype.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblError.Text = Resource.Enter_Password;
                }
                else if (overridetype.ShowReason && overridetype.RequireReason && (ddlReason.SelectedValue == "-1" || ddlReason.SelectedValue == "0"))
                {
                    lblError.Text = Resource.Select_Reason;
                }
                else if (overridetype.ShowComment && overridetype.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = Resource.Enter_Comment;
                }
                else if (overridetype.ShowPassword && overridetype.RequirePassword)
                {
                    ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(_objSessionInfo.ADGroupName);
                    lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, _objSessionInfo.LoginName.Trim(), TxtAuthorisationPwd.Text);
                    if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                    {
                        lblError.Text = string.Empty;
                        result = true;
                    }
                }
                else
                {
                    lblError.Text = string.Empty;
                    result = true;
                }
            }
            catch (Exception)
            {
                lblError.Text = Resource.InvalidPassword;
            }
            return result;
        }
    }
}