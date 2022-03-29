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
using HA.HALo.WebApp.Business;
using HA.Lounge.Data;

namespace HA.HALo.WebApp
{
    public partial class ManageADGroups : System.Web.UI.Page
    {
        #region PUBLIC DECLARATIONS       
        GroupPermissionInfo _objGroupPermission;
        ConfigADGroupManager adGroupManager = new ConfigADGroupManager();
        string UserName = string.Empty;
        bool GlobalPrivilege = false;

        #endregion

        #region ALL CODE
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    SessionInfo objGetSessionInfo = new SessionInfo();

                    if (Session["UserSessionData"] != null)
                    {
                        objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                        UserName = objGetSessionInfo.LoginName;
                        GlobalPrivilege = objGetSessionInfo.GlobalPrivilege;
                    }

                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                    SearchADGroups();
                    DataBindAllPropertiesList();
                }

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageADGroups", ex.Message);
            }
            lblMessage.Text = "";
        }


        private void DataBindAllPropertiesList()
        {
            DataSet dsPropertyList = new DataSet();

            try
            {
                dsPropertyList = adGroupManager.GetAllActiveProperties();
                ddlProperty.Items.Clear();

                ddlProperty.DataSource = dsPropertyList;
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DataBindAllPropertiesList", "ManageADGroups", ex.Message);

            }
            finally
            {
                dsPropertyList = null;
            }

        }

        private void DisplayADGroup(long ADGroupID)
        {
            ResetADGroup();

            try
            {
                ADGroup adGroup = adGroupManager.GetADGroupList(ADGroupID, null)[0];
                hidADGroupID.Value = ADGroupID.ToString();

                List<ADGroupProperty> adGroupPropertyList = adGroupManager.GetADGroupPropertyList(ADGroupID);

                ddlProperty.Items.Clear();
                ddlProperty.DataSource = adGroupPropertyList;
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();

                foreach (ADGroupProperty prop in adGroupPropertyList)
                {
                    if (prop.DefaultFlag)
                    {
                        ddlProperty.SelectedValue = prop.PropertyID.ToString();
                    }
                }

                txtActiveDirectoryGroup.Text = adGroup.Name;
                checkBoxGlobal.Checked = adGroup.Global;
                btnDeleteADGroup.Enabled = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DisplayADGroup", "ManageADGroups", ex.Message);
            }
            finally
            {
            }
        }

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
        private bool IsValidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        private bool IsValidDecimal(TextBox one, string Msg)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }

        private bool ValidADGroup()
        {
            if (IsRequired(txtActiveDirectoryGroup, "Active Directory Group")) return false;

            return true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (ValidADGroup())
            {
                long adGroupId = Convert.ToInt64(hidADGroupID.Value);
                string adGroupName = txtActiveDirectoryGroup.Text;
                bool global = checkBoxGlobal.Checked;

                long savedId = adGroupManager.SaveADGroup(adGroupId, adGroupName, global);

                string propertyIds = "";
                //adGroup already exists, so getting list of adGroupProperties to modify
                if (adGroupId != -1)
                {
                    for (int i = ddlProperty.Items.Count - 1; i >= 0; i--)
                    {
                        propertyIds = propertyIds + ddlProperty.Items[i].Value.ToString() + ",";
                    }

                    if (propertyIds != "")
                    {
                        propertyIds = propertyIds.Substring(0, propertyIds.Length - 1);
                    }
                }
                //adGroup does not exist, so getting selected adGroupProperty to insert, not whole list
                else
                {
                    propertyIds = ddlProperty.SelectedValue.ToString();
                }


                if (ddlProperty.SelectedValue != "")
                {
                    //saving adGroupProperty if person has picked one
                    adGroupManager.SaveADGroupPropertyList(savedId, propertyIds, UserName, Convert.ToInt32(ddlProperty.SelectedValue));
                }

                SearchADGroups();

                if (savedId > 0)
                {
                    lstADGroup.SelectedValue = savedId.ToString();
                    lstADGroup_SelectedIndexChanged(null, null);
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "AD Group has been saved.";
                }
                else
                {
                    lstADGroup.SelectedIndex = -1;
                    ResetADGroup();

                    lblMessage.Text = "AD Group not saved. Please try again.";
                }

            }


        }
        #endregion

        private void ResetADGroup()
        {
            txtActiveDirectoryGroup.Text = "";
            checkBoxActive.Checked = false;
            checkBoxGlobal.Checked = false;
            btnDeleteADGroup.Enabled = false;

            SessionInfo objGetSessionInfo = new SessionInfo();

            if (Session["UserSessionData"] != null)
            {
                objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                UserName = objGetSessionInfo.LoginName;
                GlobalPrivilege = objGetSessionInfo.GlobalPrivilege;
            }

            if (!GlobalPrivilege)
                checkBoxGlobal.Enabled = false;
            else
                checkBoxGlobal.Enabled = true;
        }

        private void SearchADGroups()
        {
            List<ADGroup> adGroupList = new List<ADGroup>();

            try
            {
                adGroupList = adGroupManager.GetADGroupList(null, null);

                lstADGroup.DataSource = adGroupList.OrderBy(od => od.Name).ToList();
                lstADGroup.DataTextField = "Name";
                lstADGroup.DataValueField = "ID";
                lstADGroup.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchADGroups", "ManageADGroups", ex.Message);
            }
            finally
            {
            }

            ResetADGroup();
            btnSave.Visible = false;

        }
        protected void lstADGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayADGroup(Convert.ToInt64(lstADGroup.SelectedValue));
            btnSave.Visible = true;
        }

        protected void btnAddADGroup_Click(object sender, EventArgs e)
        {
            DataBindAllPropertiesList();
            lstADGroup.SelectedIndex = -1;
            ResetADGroup();
            checkBoxActive.Checked = true;
            hidADGroupID.Value = "-1";
            btnSave.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstADGroup.SelectedIndex = -1;
            hidADGroupID.Value = "-1";
            ResetADGroup();
            btnSave.Visible = false;
        }

        protected void btnDeleteADGroup_Click1(object sender, EventArgs e)
        {
            bool deletedADGroupProperty = false;
            int deletedADGroup = 0;
            
            deletedADGroupProperty = adGroupManager.SaveADGroupPropertyList(Convert.ToInt64(hidADGroupID.Value), "", UserName, 0);

            if (deletedADGroupProperty)
            {
                ddlProperty.Items.Clear();
                deletedADGroup = adGroupManager.DeleteADGroup(Convert.ToInt64(hidADGroupID.Value));
            }

            if (deletedADGroup == 1)
            {
                lstADGroup.SelectedIndex = -1;
                SearchADGroups();
                ResetADGroup();
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "AD Group has been deleted.";
                
            }
            else
            {
                lblMessage.Text = "AD Group not deleted. Please try again.";
            }
            DataBindAllPropertiesList();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchADGroups();
        }


        #endregion
    }
}