using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Configuration;
using HA.Lounge.Common.Sql;
using HA.HALo.WebApp.Entity;
using HA.Flex.Data;
using HA.Flex.DAL;
using System.Data;
using HA.HALo.WebApp.BUSINESS;
using BUSINESS.Manager;
using Entity;
using HA.HALo.WebApp.Business;
using System.Reflection;

namespace HA.HALo.WebApp
{
    public partial class ManageSocialNetworkType : System.Web.UI.Page
    {
        GroupPermissionInfo objGroupPermission;
        SocialTypeManager objSocialTypeManager = new SocialTypeManager();
        PropertyManager objPropertyManager = new PropertyManager();        

        enum ActiveFilter { Active, Inactive, All }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (!IsPostBack)
                {
                    if (objGroupPermission.MANAGESOCIALTYPES)
                    {
                        ResetSocialType();
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        BindSocialType();
                    }                    
                }
                lblMessage.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Manage Social Type", ex.Message);
            }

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
                    lblMessage.Text = "No Social Network Type found.";
                    lstSocialType.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            btnSave.Visible = false;
        }

        private void DisplaySocialType(long SocialTypeID)
        {
            ResetSocialType(true);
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
            btnSave.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidSocialType())
            {
                long ID = 0;
                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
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
                    lblMessage.Text = "Social Network Type successfully saved.";
                else
                    lblMessage.Text = "An error has occurred and the changes could not be saved.";

                BindSocialType();
                ResetSocialType();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstSocialType.SelectedIndex = -1;
            ResetSocialType();
            btnSave.Visible = false;
        }

        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            txtSocialTypeName.Text = "";
            ApplyListBoxFilter();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            txtSocialTypeName.Text = "";
            ApplyListBoxFilter();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            txtSocialTypeName.Text = "";
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            BindSocialType();
        }

        private bool ValidSocialType()
        {
            if (IsRequired(txtSocialTypeName, "Social Type Name")) return false;
            List<SocialNetworkType> socialNetworks = objSocialTypeManager.GetSocialTypeListData(null, null);
            
            if (lstSocialType.SelectedIndex == -1)
                socialNetworks = socialNetworks.FindAll(x => x.SocialType.ToLower().Equals(txtSocialTypeName.Text.ToLower()));
            else
                socialNetworks = socialNetworks.Where(x => x.SocialType.ToLower() == txtSocialTypeName.Text.ToLower() && x.SocialType != hdnSocialTypeName.Value).ToList();

            if (socialNetworks.Count > 0)
            {
                lblMessage.Text = "Social Type Name already exists!";
                return false;
            }
            
            return true;
        }



        protected void btn_UpdateSocialType(object sender, EventArgs e)
        {
            long ID = 0;
            SessionInfo objgetSessionInfo = new SessionInfo();
            objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
            SocialNetworkType socialType = new SocialNetworkType();
            socialType.SocialType = txtSocialTypeName.Text.Trim();
            socialType.Active = true;
           
            socialType.CreatedBy = objgetSessionInfo.LoginName;
            socialType.UpdatedBy = objgetSessionInfo.LoginName;
            socialType.SocialTypeID = Convert.ToInt64(hdnSocialTypeID.Value);
            ID = objSocialTypeManager.UpdateSocialType(socialType);
            if (ID > 0)
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Social Type successfully saved.');", true);
            else
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('An error has occurred and the changes could not be saved.');", true);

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
            btnSave.Visible = true;
        }

        protected void ddlSocialStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetSocialType();
            BindSocialType();
        }
    }
}