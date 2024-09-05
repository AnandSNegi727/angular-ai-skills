using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageSocialNetworkType : BasePage
    {
        SessionInfo objSessionInfo;
        GroupPermissionInfo objGroupPermission;
        SocialTypeManager objSocialTypeManager = new SocialTypeManager();
        PropertyManager objPropertyManager = new PropertyManager();        

        enum ActiveFilter { Active, Inactive, All }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("MANAGESOCIALTYPES", "MANAGE SOCIAL NETWORK", ref objSessionInfo, ref objGroupPermission, CommonPopup))

                {

                    if (!IsPostBack)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                        btnSave.Enabled = btnAddSocialNetwork.Enabled = objGroupPermission.MANAGESOCIALTYPES;
                        ResetSocialType();
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        BindSocialType();
                    }
                }
                else
                {
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                }
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        private void BindSocialType()
        {
            try
            {
                List<SocialNetworkType> list = objSocialTypeManager.GetSocialTypeListData(null, null);
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlSocialStatus.SelectedItem.Text))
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
                if (list.Any())
                {
                    lstSocialType.DataSource = list;
                    lstSocialType.DataTextField = "SocialType";
                    lstSocialType.DataValueField = "SocialTypeID";
                    lstSocialType.DataBind();
                }
                else
                {
                    lblMessage.Text = Localize("NOT_FOUND");
                    lstSocialType.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            
        }

        private void DisplaySocialType(long SocialTypeID)
        {
            ResetSocialType(objGroupPermission.MANAGESOCIALTYPES);
            List<SocialNetworkType> list = objSocialTypeManager.GetSocialTypeListData(null, null);
            SocialNetworkType socialNetwork = list.FirstOrDefault(x => x.SocialTypeID == SocialTypeID);

            if(socialNetwork != null)
            {
                txtSocialTypeName.Text = socialNetwork.SocialType;
                hdnSocialTypeName.Value = socialNetwork.SocialType;
                chkActive.Checked = socialNetwork.Active;
            }
        }

        private void ResetSocialType(bool flag = false)
        {
            txtSocialTypeName.Text = "";
            txtSocialTypeName.Enabled = flag;
            chkActive.Checked = flag;
            chkActive.Enabled = flag;
            btnSave.Enabled = flag;
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            BindSocialType();
        }        

        protected void lstSocialType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplaySocialType(Convert.ToInt64(lstSocialType.SelectedValue));
            
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidSocialType())
            {
                long ID = 0;
                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
                SocialNetworkType socialType = new SocialNetworkType();
                socialType.SocialType = txtSocialTypeName.Text.Trim();
                socialType.Active = chkActive.Checked;
                socialType.CreatedBy = objgetSessionInfo.LoginName;
                socialType.UpdatedBy = objgetSessionInfo.LoginName;
                socialType.SocialTypeDesc = txtSocialTypeName.Text.Trim();
                if (lstSocialType.SelectedIndex == -1)
                {
                    ID = objSocialTypeManager.InsertSocialType(socialType);
                }
                else
                {
                    socialType.SocialTypeID = Convert.ToInt64(lstSocialType.SelectedValue);
                    ID = objSocialTypeManager.UpdateSocialType(socialType);
                }
                if (ID > 0)
				{
                    lblMessage.Text = Localize("SOCIAL_NETWORK_SAVE");
                    lblMessage.CssClass = GlobalConstants.SUCCESS;
                }                    
                else
				{
                    lblMessage.Text = Localize("SOCIAL_NETWORK_SAVE_ERROR");
                    lblMessage.CssClass = GlobalConstants.ERROR;
                }                   

                BindSocialType();
                ResetSocialType();
            }
			else
			{
                lblMessage.CssClass = GlobalConstants.ERROR;
			}
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstSocialType.SelectedIndex = -1;
            ResetSocialType();
            
        }

        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            txtSocialTypeName.Text = String.Empty;
            ApplyListBoxFilter();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            txtSocialTypeName.Text = String.Empty;
            ApplyListBoxFilter();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            txtSocialTypeName.Text = String.Empty;
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            BindSocialType();
        }

        private bool ValidSocialType()
        {
            if (IsRequired(txtSocialTypeName, Localize("SOCIAL_TYPE_NAME"))) return false;
            List<SocialNetworkType> socialNetworks = objSocialTypeManager.GetSocialTypeListData(null, null);
            
            if (lstSocialType.SelectedIndex == -1)
                socialNetworks = socialNetworks.FindAll(x => x.SocialType.ToLower().Equals(txtSocialTypeName.Text.ToLower()));
            else
                socialNetworks = socialNetworks.Where(x => x.SocialType.ToLower() == txtSocialTypeName.Text.ToLower() && x.SocialType != hdnSocialTypeName.Value).ToList();

            if (socialNetworks.Count > 0)
            {
                lblMessage.Text = Localize("SOCIAL_TYPE_EXISTS");
                return false;
            }
            
            return true;
        }



        protected void btn_UpdateSocialType(object sender, EventArgs e)
        {
            long ID = 0;
            SessionInfo objgetSessionInfo = new SessionInfo();
            objgetSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
            SocialNetworkType socialType = new SocialNetworkType();
            socialType.SocialType = txtSocialTypeName.Text.Trim();
            socialType.Active = true;
           
            socialType.CreatedBy = objgetSessionInfo.LoginName;
            socialType.UpdatedBy = objgetSessionInfo.LoginName;
            socialType.SocialTypeID = Convert.ToInt64(hdnSocialTypeID.Value);
            ID = objSocialTypeManager.UpdateSocialType(socialType);
            if (ID > 0)
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", $"SuccessMessage('{Localize("SOCIAL_NETWORK_SAVE")}');", true);
            else
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", $"SuccessMessage('{Localize("SOCIAL_NETWORK_SAVE_ERROR")}');", true);

            BindSocialType();
            ResetSocialType();
        }

        private bool IsRequired(TextBox one, string Msg)
        {
            if (string.IsNullOrEmpty(one.Text))
            {
                var msg = Msg + " is required.";
                lblMessage.Text = msg;
                return true;
            }
            return false;
        }

        protected void btnAddSocialNetwork_Click(object sender, EventArgs e)
        {
            lstSocialType.SelectedIndex = -1;
            ResetSocialType(true);            
        }

        protected void ddlSocialStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetSocialType();
            BindSocialType();
        }
    }
}