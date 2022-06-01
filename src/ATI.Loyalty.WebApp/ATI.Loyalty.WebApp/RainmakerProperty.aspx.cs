using BUSINESS.Manager;
using ATI.Loyalty.WebApp.BUSINESS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp
{
    public partial class RainmakerProperty : System.Web.UI.Page
    {
        ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
        RainmakerPropertyManager objRainmakerPropertyManager = new RainmakerPropertyManager();
        GroupPermissionInfo _objGroupPermission;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (!IsPostBack)
                {
                    ResetControls();
                    DisableControls(false);
                    ddlStatus_SelectedIndexChanged(null, null);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "RainmakerProperty.aspx.cs", ex.Message);
            }
        }

        #region Property List Binding
        public void BindPropertyList()
        {
            DataSet dsProperty = objConfigurationPropertyManager.getConfigurationProperty("", true);
            if (dsProperty.Tables.Count > 0)
            {
                if (dsProperty.Tables[0].Rows.Count > 0)
                {
                    lstProperty.DataSource = dsProperty.Tables[0];
                    lstProperty.DataValueField = "PropertyID";
                    lstProperty.DataTextField = "PropertyName";
                    lstProperty.DataBind();
                }
            }
        }

        private void DisplayProperty(long PropertyID)
        {
            try
            {
                List<RainmakerPropConfig> lstRainmakerProp = objRainmakerPropertyManager.GetRainmakerProperty(PropertyID);
                if (lstRainmakerProp != null && lstRainmakerProp.Count > 0)
                {
                    foreach (var item in lstRainmakerProp)
                    {
                        txtPropertyName.Text = item.PropertyName;
                        chkIncludeInGeneral.Checked = item.GenerateExtract;
                        txtShareDirec.Text = item.OutputDirectory;
                        chkIncludeRetailSpend.Checked = item.IncludeRetail;
                        txtShareDirec.Enabled = chkIncludeInGeneral.Checked;
                        chkIncludeRetailSpend.Enabled = chkIncludeInGeneral.Checked;
                    }
                }

                if (_objGroupPermission.RAINMAKER_UPDATEPROPERTY)
                    btnSave.Enabled = true;
                else
                    btnSave.Enabled = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DisplayProperty", "RainmakerProperty.aspx.cs", ex.Message);
            }
        }

        protected void lstProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ResetControls();
                DisableControls(true);
                DisplayProperty(Convert.ToInt64(lstProperty.SelectedValue));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstProperty_SelectedIndexChanged", "RainmakerProperty.aspx.cs", ex.Message);
            }
        }

        public void ResetControls()
        {
            txtPropertyName.Text = string.Empty;
            txtShareDirec.Text = string.Empty;
            lblError.Text = string.Empty;
            chkIncludeRetailSpend.Checked = false;
            chkIncludeInGeneral.Checked = false;
        }
        public void DisableControls(bool input)
        {
            txtShareDirec.Enabled = input;
            chkIncludeRetailSpend.Enabled = input;
            chkIncludeInGeneral.Enabled = input;
            btnSave.Enabled = input;
            btnCancel.Enabled = input;
        }
        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInputs())
                {
                    long i = 0;
                    SessionInfo objSessionInfo = new SessionInfo();
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    RainmakerPropertyManager objRainmakerProp = new RainmakerPropertyManager();
                    RainmakerPropConfig objRainmakerPropConfig = new RainmakerPropConfig();
                    objRainmakerPropConfig.PropertyName = txtPropertyName.Text;
                    objRainmakerPropConfig.PropertyID = Convert.ToInt64(lstProperty.SelectedValue);
                    objRainmakerPropConfig.GenerateExtract = chkIncludeInGeneral.Checked;
                    objRainmakerPropConfig.OutputDirectory = txtShareDirec.Text;
                    objRainmakerPropConfig.IncludeRetail = chkIncludeRetailSpend.Checked;
                    objRainmakerPropConfig.CreatedBy = objSessionInfo.LoginName;
                    objRainmakerPropConfig.UpdatedBy = objSessionInfo.LoginName;
                    i = objRainmakerProp.InsUpdRainmakerProperty(objRainmakerPropConfig);
                    ResetControls();
                    DisableControls(false);
                    lstProperty.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "RainmakerProperty.aspx.cs", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls();
            DisableControls(false);
            lstProperty.ClearSelection();
        }

        protected void chkIncludeInGeneral_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIncludeInGeneral.Checked)
            {
                txtShareDirec.Enabled = true;
                chkIncludeRetailSpend.Enabled = true;
            }
            else
            {
                txtShareDirec.Text = string.Empty;
                txtShareDirec.Enabled = false;
                chkIncludeRetailSpend.Checked = false;
                chkIncludeRetailSpend.Enabled = false;

            }

        }

        private bool ValidateInputs()
        {
            if (chkIncludeInGeneral.Checked)
            {
                if (FormValidator.IsRequired(txtShareDirec, lblError, "Shared Directory")) return false;
            }
            return true;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isactive = ddlStatus.SelectedValue.Equals("Active") ? true : false;
            GetActiveInactiveRecords(isactive);
        }

        private void GetActiveInactiveRecords(bool isActive)
        {
            ResetControls();
            DisableControls(false);
            List<RainmakerPropConfig> lstProperties = new List<RainmakerPropConfig>();
            DataSet dsProperty = objConfigurationPropertyManager.getConfigurationProperty("", true);
            if (!ddlStatus.SelectedValue.Equals("All"))
            {
                lstProperties = (from DataRow row in dsProperty.Tables[0].Rows

                                       select new RainmakerPropConfig
                                       {
                                           PropertyID = Convert.ToInt32(row["PropertyID"].ToString()),
                                           PropertyName = row["PropertyName"].ToString(),
                                           Active = Convert.ToBoolean(row["Active"])
                                       }).ToList();

                lstProperties = lstProperties.Where(x => x.Active == isActive).ToList();
                lstProperty.DataSource = lstProperties.OrderBy(x => x.PropertyName).ToList();
            }
            else
            {
                lstProperty.DataSource = dsProperty;
            }
            lstProperty.DataTextField = "PropertyName";
            lstProperty.DataValueField = "PropertyID";
            lstProperty.DataBind();
            Session["lnkTab"] = ddlStatus.SelectedItem.Text;

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);

        }
    }
}