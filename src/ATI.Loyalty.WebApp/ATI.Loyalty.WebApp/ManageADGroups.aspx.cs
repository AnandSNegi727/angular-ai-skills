using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageADGroups :BasePage
    {
        #region PUBLIC DECLARATIONS       
        GroupPermissionInfo _objGroupPermission;
        ConfigADGroupManager adGroupManager = new ConfigADGroupManager();
        string UserName = string.Empty;
        bool GlobalPrivilege = false;
        private const string USER_SESSION_DATA = "UserSessionData";

        #endregion

        #region ALL CODE
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    SessionInfo objGetSessionInfo = new SessionInfo();

                    if (this.ValidatePageOnInitialization("MANAGEADGROUPS", "Manage AD Groups", ref objGetSessionInfo, ref _objGroupPermission, CommonPopup))
                    {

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
                }
          

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageADGroups", ex.Message);
            }
            lblMessage.Text = "";
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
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
                SessionInfo sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                UserName = sessionInfo.LoginName;
                long adGroupId = Convert.ToInt64(hidADGroupID.Value);
                string adGroupName = txtActiveDirectoryGroup.Text;
                bool global = checkBoxGlobal.Checked;
                long savedId = 0;
                string errorMessage = string.Empty;

                DataTable dtADGroups = new DataTable();
                dtADGroups.Columns.Add("PropertyID", typeof(long));
                dtADGroups.Columns.Add("ADGroupName", typeof(string));
                dtADGroups.Columns.Add("GlobalFlag", typeof(bool));
                dtADGroups.Columns.Add("ADGroupId", typeof(long));
                dtADGroups.Columns.Add("IsDefaultProperty", typeof(bool));

                long? _adGroupId = null;
                bool isUpdated = false;
                if (adGroupId > 0)
                {
                    _adGroupId = adGroupId;
                    isUpdated = true;
                }

                dtADGroups.Rows.Add(ddlProperty.SelectedValue, adGroupName, global, _adGroupId);

                if (ddlProperty.SelectedValue != "")
                {
                    //saving adGroupProperty if person has picked one
                    var result = adGroupManager.SaveADGroupPropertyList(dtADGroups, false, UserName, isUpdated, false);
                    savedId = result.Item1;
                    errorMessage = result.Item2;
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
                    lblMessage.ForeColor = System.Drawing.Color.Red;

                    if (!string.IsNullOrEmpty(errorMessage))
                        lblMessage.Text = errorMessage;
                    else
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
            try
            {
                int deletedADGroup = adGroupManager.DeleteADGroup(Convert.ToInt64(hidADGroupID.Value));

                if (deletedADGroup > -1)
                {
                    ddlProperty.Items.Clear();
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
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnDeleteADGroup", "ManageADGroups", ex.ToString());

            }
        }
        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchADGroups();
        }


        #endregion
    }
}