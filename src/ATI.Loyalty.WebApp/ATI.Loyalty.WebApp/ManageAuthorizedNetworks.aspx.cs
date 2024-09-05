using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageAuthorizedNetworks : BasePage
    {
        #region PUBLIC DECLARATIONS
        SessionInfo objSessionInfo;
        private static string sb, adsgroup;
        private static bool _GlobalPrivillage;
        GroupPermissionInfo objGroupPermission;
        AuthorizeNetworkDAL dal = new AuthorizeNetworkDAL();
        private long _AuthorizeNetworkID;

        #endregion

        #region SET PERMISSIONS

        private void setPermissions()
        {
            try
            {
                //btnSave.Visible = objGroupPermission.EDITPROPCONFIG;
                //btnAddBaseReinvestment.Enabled = objGroupPermission.ADDPROPCONFIG && objGroupPermission.EDITPROPCONFIG; 
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("setPermissions", "Configuration AuthorizedNetworks", ex.Message);
            }
        }

        #endregion

        #region Page Load
        protected void Page_Init(object sender, EventArgs e)
        {

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (this.ValidatePageOnInitialization("MANAGEAUTHORIZEDNETWORKS", "MANAGE AUTHORIZED NETWORKS", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    setPermissions();
                    if (!IsPostBack)
                    {

                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        adsgroup = Convert.ToString(Session["ADGroupList"]);
                        sb = Convert.ToString(Session["LoginProperties"]);
                        UserSessionManager objUserSessionManager = new UserSessionManager();
                        _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);


                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        SearchAuthorizeNetworks();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Configuration AuthorizationNetworks", ex.Message);
            }
            lblMessage.Text = "";
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion

        #region Display
        private void DisplayAuthorizeNetwork(long AuthorizeNetworkID)
        {
            ResetAuthorizeNetwork(true);
            AuthorizeNetwork one = dal.GetAuthorizeNetwork(AuthorizeNetworkID)[0];
            hidAuthorizeNetworkID.Value = AuthorizeNetworkID.ToString();

            txtIPRange1.Text = one.NetworkIP1;
            txtIPRange2.Text = one.NetworkIP2;
            txtIPRange3.Text = one.NetworkIP3;
            txtIPRange4.Text = one.NetworkIP4;

            if (string.IsNullOrEmpty(one.NetworkIP2))
            {
                rdbLstIPRange2.SelectedIndex = 1;
                txtIPRange2.Enabled = false;
            }
            else
                rdbLstIPRange2.SelectedIndex = 0;

            if (string.IsNullOrEmpty(one.NetworkIP3))
            {
                rdbLstIPRange3.SelectedIndex = 1;
                txtIPRange3.Enabled = false;
            }
            else
                rdbLstIPRange3.SelectedIndex = 0;

            if (string.IsNullOrEmpty(one.NetworkIP4))
            {
                rdbLstIPRange4.SelectedIndex = 1;
                txtIPRange4.Enabled = false;
            }
            else
                rdbLstIPRange4.SelectedIndex = 0;

            if (one.Active)
                rdbLstStatus.SelectedIndex = 0;
            else
                rdbLstStatus.SelectedIndex = 1;

            btnDeleteAuthorizeNetwork.Enabled = true;
        }

        private void ResetAuthorizeNetwork(bool isConfigurationEnable = false)
        {
            pnlConfiguration.Enabled = true;
            hidDeleteFlag.Value = "false";
            hidAuthorizeNetworkID.Value = "-1";
            txtIPRange1.Enabled = true;
            txtIPRange2.Enabled = true;
            txtIPRange3.Enabled = true;
            txtIPRange4.Enabled = true;
            txtIPRange1.Text = string.Empty;
            txtIPRange2.Text = string.Empty;
            txtIPRange3.Text = string.Empty;
            txtIPRange4.Text = string.Empty;
            rdbLstStatus.SelectedIndex = 1;
            rdbLstIPRange1.SelectedIndex = 0;
            rdbLstIPRange2.SelectedIndex = 0;
            rdbLstIPRange3.SelectedIndex = 0;
            rdbLstIPRange4.SelectedIndex = 0;
            pnlConfiguration.Enabled = isConfigurationEnable;
            btnDeleteAuthorizeNetwork.Enabled = false;
        }


        private void SearchAuthorizeNetworks()
        {
            try
            {
                List<AuthorizeNetwork> list = dal.GetAuthorizeNetwork(0);
                if (txtFilter.Text != "") list = list.FindAll(x => x.DisplayNetworkAddress.ToLower().Contains(txtFilter.Text.ToLower()));

                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        list = list.FindAll(x => x.Active);
                        break;
                    case ActiveFilter.Inactive:
                        list = list.FindAll(x => !x.Active);
                        break;
                    case ActiveFilter.All:
                        break;
                }
                lstAuthorizedNetwork.DataSource = list.OrderBy(x => x.NetworkIP1).ThenBy(x => x.NetworkIP2).ThenBy(x => x.NetworkIP3).ThenBy(x => x.NetworkIP4);
                lstAuthorizedNetwork.DataTextField = "DisplayNetworkAddress";
                lstAuthorizedNetwork.DataValueField = "NetworkId";
                lstAuthorizedNetwork.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "AuthorizeNetworks", ex.Message);

            }
            finally
            {
            }
            ResetAuthorizeNetwork();
            pnlConfiguration.Enabled = false;
            btnSave.Visible = false;
        }
        #endregion

        #region Saving & Validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text == "")
            {
                lblMessage.Text = Msg + " is required";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                one.Text = tmp.ToString();
                return false;
            }
        }


        private bool IsInvalidIPPart(TextBox one, string Msg)
        {
            if (Convert.ToInt32(one.Text) > 255 || Convert.ToInt32(one.Text) < 0)
            {
                lblMessage.Text = Msg + " is invalid. IP part can only be between 0-255.";
                return true;
            }
            else
            {
                return false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int id = 0;
                AuthorizeNetwork network = new AuthorizeNetwork();
                network.NetworkId = Convert.ToInt64(hidAuthorizeNetworkID.Value);

                if (rdbLstStatus.SelectedIndex == 0)
                    network.Active = true;
                else
                    network.Active = false;
                network.TransactionBy = objSessionInfo.LoginName;
                if (Convert.ToBoolean(hidDeleteFlag.Value))
                {
                    id = dal.AuthorizeNetwork_Delete(network);
                    lblMessage.Text = "Authorize network deleted successfully.";
                    if (id > 0)
                    {
                        ResetAuthorizeNetwork();
                        hidAuthorizeNetworkID.Value = "-1";
                        SearchAuthorizeNetworks();
                        btnSave.Visible = false;
                    }
                    else
                        lblMessage.Text = "Transaction failed. Please try again.";
                }
                else
                {
                    if (ValidateData())
                    {
                        string networkAddress = txtIPRange1.Text + ".";
                        networkAddress += txtIPRange2.Text + (string.IsNullOrEmpty(txtIPRange2.Text) ? string.Empty : ".");
                        networkAddress += txtIPRange3.Text + (string.IsNullOrEmpty(txtIPRange3.Text) ? string.Empty : ".");
                        networkAddress += txtIPRange4.Text;
                        network.NetworkAddress = networkAddress;

                        if (network.NetworkId > 0)
                        {
                            id = dal.AuthorizeNetwork_Update(network);
                            lblMessage.Text = "Authorize network updated successfully.";
                        }
                        else
                        {
                            id = dal.AuthorizeNetwork_Insert(network);
                            lblMessage.Text = "Authorize network created successfully.";
                        }
                        if (id > 0)
                        {
                            ResetAuthorizeNetwork();
                            lstAuthorizedNetwork.SelectedIndex = -1;
                            SearchAuthorizeNetworks();
                            btnSave.Visible = false;
                        }
                        else
                            lblMessage.Text = "Transaction failed. Please try again.";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "AuthorizeNetworks", ex.Message);
                lblMessage.Text = "Transaction failed. Please try again.";
            }
        }
        #endregion

        #region UI Event


        protected void lstAuthorizedNetwork_SelectedIndexChanged(object sender, EventArgs e)
        {
            _AuthorizeNetworkID = Convert.ToInt64(lstAuthorizedNetwork.SelectedValue);
            pnlConfiguration.Enabled = true;
            DisplayAuthorizeNetwork(_AuthorizeNetworkID);
            btnSave.Visible = true;
        }
        protected void btnAddAuthorizeNetwork_Click(object sender, EventArgs e)
        {
            ResetAuthorizeNetwork(true);
            rdbLstStatus.SelectedIndex = 0;
            lstAuthorizedNetwork.SelectedIndex = -1;
            btnSave.Visible = true;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetAuthorizeNetwork();
            lblMessage.Text = string.Empty;
            lstAuthorizedNetwork.SelectedIndex = -1;
            btnSave.Visible = false;
        }
        protected void btnDeleteAuthorizeNetwork_Click(object sender, EventArgs e)
        {
            hidDeleteFlag.Value = "true";
            lblMessage.Text = "Authorized Network is marked for deletion. Click save to confirm.";
            rdbLstStatus.SelectedIndex = 1;
            btnSave.Visible = true;
        }
        #endregion

        enum ActiveFilter { Active, Inactive, All }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchAuthorizeNetworks();
        }

        private bool ValidateData()
        {
            if (IsRequired(txtIPRange1, "First IP part"))
                return false;
            if (IsInvalidInt(txtIPRange1, "First IP part"))
                return false;
            if (IsInvalidIPPart(txtIPRange1, "First IP part"))
                return false;

            if (!string.IsNullOrEmpty(txtIPRange2.Text))
            {
                if (IsInvalidInt(txtIPRange2, "Second IP part"))
                    return false;
                if (IsInvalidIPPart(txtIPRange2, "Second IP part"))
                    return false;
            }
            else
            {
                if (!IsRequired(txtIPRange3, "Third IP part"))
                {
                    lblMessage.Text = "Third IP part should not have value as Second IP part is empty.";
                    return false;
                }
                if (!IsRequired(txtIPRange4, "Fourth IP part"))
                {
                    lblMessage.Text = "Fourth IP part should not have value as Second IP part is empty.";
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(txtIPRange3.Text))
            {
                if (IsInvalidInt(txtIPRange3, "Third IP part"))
                    return false;
                if (IsInvalidIPPart(txtIPRange3, "Third IP part"))
                    return false;
            }
            else
            {
                if (!IsRequired(txtIPRange4, "Fourth IP part"))
                {
                    lblMessage.Text = "Fourth IP part should not have value as Third IP part is empty.";
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(txtIPRange4.Text))
            {
                if (IsInvalidInt(txtIPRange4, "Fourth IP part"))
                    return false;
                if (IsInvalidIPPart(txtIPRange4, "Fourth IP part"))
                    return false;
            }

            return true;
        }

        #region RadioButtons

        protected void rdbLstIPRange1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdbLstIPRange1.SelectedIndex == 0)
                txtIPRange1.Enabled = true;
            else
            {
                txtIPRange4.Text = string.Empty;
                txtIPRange4.Enabled = false;
                rdbLstIPRange4.SelectedIndex = 1;
                txtIPRange3.Text = string.Empty;
                txtIPRange3.Enabled = false;
                rdbLstIPRange3.SelectedIndex = 1;
                txtIPRange2.Text = string.Empty;
                txtIPRange2.Enabled = false;
                rdbLstIPRange2.SelectedIndex = 1;
                txtIPRange1.Text = string.Empty;
                txtIPRange1.Enabled = false;
            }
        }

        protected void rdbLstIPRange2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdbLstIPRange2.SelectedIndex == 0)
                txtIPRange2.Enabled = true;
            else
            {
                txtIPRange4.Text = string.Empty;
                txtIPRange4.Enabled = false;
                rdbLstIPRange4.SelectedIndex = 1;
                txtIPRange3.Text = string.Empty;
                txtIPRange3.Enabled = false;
                rdbLstIPRange3.SelectedIndex = 1;
                txtIPRange2.Text = string.Empty;
                txtIPRange2.Enabled = false;
            }
        }

        protected void rdbLstIPRange3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdbLstIPRange3.SelectedIndex == 0)
                txtIPRange3.Enabled = true;
            else
            {
                txtIPRange4.Text = string.Empty;
                txtIPRange4.Enabled = false;
                rdbLstIPRange4.SelectedIndex = 1;
                txtIPRange3.Text = string.Empty;
                txtIPRange3.Enabled = false;
            }
        }



        protected void rdbLstIPRange4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdbLstIPRange4.SelectedIndex == 0)
                txtIPRange4.Enabled = true;
            else
            {
                txtIPRange4.Text = string.Empty;
                txtIPRange4.Enabled = false;
            }
        }

        #endregion
    }
}