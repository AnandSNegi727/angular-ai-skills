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
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp
{
    public partial class ManageFunctionAuthorization : System.Web.UI.Page
    {
        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo;

        /// <summary>
        /// The secondaryuserauthorization
        /// </summary>
        private const string SECONDARYUSERAUTHORIZATION = "SecondaryUserAuthorization";
        private const string bucketActivation = "Bucket Activation";

        #region PUBLIC DECLARATIONS

        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo objGroupPermission;
        /// <summary>
        /// The dal
        /// </summary>
        OverrideDAL dal = new OverrideDAL();
        /// <summary>
        /// The user name
        /// </summary>
        string UserName = string.Empty;
        /// <summary>
        /// The object configuration information
        /// </summary>
        ConfigurationBLL objConfigInfo = new ConfigurationBLL();
        /// <summary>
        /// The configuration
        /// </summary>
        UC_X_Config config = new UC_X_Config();
        /// <summary>
        /// The configuration manager
        /// </summary>
        ConfigDetailsManager configManager = new ConfigDetailsManager();
        #endregion

        #region ALL CODE
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    SearchList();
                }

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    UserName = objSessionInfo.LoginName;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageADGroups", ex.Message);
            }
            lblMessage.Text = "";
        }


        private void DisplayADGroup(long ID)
        {
            ResetDetail();

            try
            {
                UC_X_OverrideType one = dal.GetUC_X_OverrideTypeList(ID)[0];
                hidADGroupID.Value = ID.ToString();

                chkRequirePassword.Checked = one.RequirePassword;
                chkRequireComment.Checked = one.RequireComment;
                chkRequireReason.Checked = one.RequireReason;
                chkShowReason.Checked = one.ShowReason;
                chkRequirePlayerPIN.Checked = one.RequirePlayerPIN;
                chkShowPlayerPIN.Checked = one.ShowPlayerPIN;
                chkShowComment.Checked = one.ShowComment;
                chkShowPassword.Checked = one.ShowPassword;
                chkShowReason.Checked = one.ShowReason;


                if (one.OverrideType == "Manage Redeemed Prizes")
                {
                    SetPlayerPINControl(true);
                }
                else
                {
                    SetPlayerPINControl(false);
                }
                SetInactiveAccountAuthorizationPanel(one.IsVisibleSecondaryUserAuthorization, one.IsActiveSecondaryUserAuthorization);

                if (one.OverrideType.Equals(bucketActivation, StringComparison.InvariantCultureIgnoreCase))
                {
                    EnableDisableBucketSettingsOnPage(false);
                }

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

        private void EnableDisableBucketSettingsOnPage(bool isEnable)
        {
            chkRequirePassword.Enabled = isEnable;
            chkShowPassword.Enabled = isEnable;
            chkRequireReason.Enabled = isEnable;
            chkShowReason.Enabled = isEnable;
            chkRequireComment.Enabled = isEnable;
            chkShowComment.Enabled = isEnable;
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
            if (chkRequireComment.Checked && !chkShowComment.Checked)
            {
                lblMessage.Text = "Comment is required but not visible";
                return false;
            }
            if (chkRequirePassword.Checked && !chkShowPassword.Checked)
            {
                lblMessage.Text = "Password is required but not visible";
                return false;
            }
            if (chkRequireReason.Checked && !chkShowReason.Checked)
            {
                lblMessage.Text = "Reason is required but not visible";
                return false;
            }
            if (chkRequirePlayerPIN.Checked && !chkShowPlayerPIN.Checked)
            {
                lblMessage.Text = "Player PIN is required but not visible";
                return false;
            }
            return true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (ValidADGroup())
            {
                long adGroupId = Convert.ToInt64(hidADGroupID.Value);
                long savedId = dal.UpdateUC_X_OverrideType(adGroupId, UserName, true, null, null, chkShowPassword.Checked, chkRequirePassword.Checked, chkShowReason.Checked, chkRequireReason.Checked, chkShowComment.Checked, chkRequireComment.Checked, chkShowPlayerPIN.Checked, chkRequirePlayerPIN.Checked, chkSecUserAuth.Checked);
                SearchList();

                lstADGroup.SelectedValue = hidADGroupID.Value;

                if (savedId > 0)
                {
                    DisplayADGroup(adGroupId);
                    btnSave.Visible = true;
                    lblMessage.Text = "Information has been saved.";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    DisplayADGroup(adGroupId);
                    btnSave.Visible = true;
                    lblMessage.Text = "Information not saved. Please try again.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }

            }


        }
        #endregion

        /// <summary>
        /// Resets the UI elements back to Initial level.
        /// </summary>
        private void ResetDetail()
        {
            chkRequirePassword.Enabled = true;
            chkRequirePassword.Checked = false;
            chkRequireComment.Checked = false;
            chkRequirePlayerPIN.Checked = false;
            chkRequireReason.Checked = false;
            chkShowComment.Checked = false;
            chkShowPassword.Checked = false;
            chkShowPlayerPIN.Checked = false;
            chkShowReason.Checked = false;
            btnDeleteADGroup.Enabled = false;
            lblSecUserAuth.Visible = false;
            chkSecUserAuth.Visible = false;
            chkSecUserAuth.Checked = false;
            EnableDisableBucketSettingsOnPage(true);
        }

        private void SearchList()
        {
            List<UC_X_OverrideType> list = new List<UC_X_OverrideType>();

            try
            {
                list = dal.GetUC_X_OverrideTypeList(null);

                lstADGroup.DataSource = list.FindAll(x => x.OverrideType.ToLower().Contains(txtFilter.Text.ToLower()) && x.Active).OrderBy(x => x.OverrideType).ToList();
                lstADGroup.DataTextField = "OverrideType";
                lstADGroup.DataValueField = "OverrideTypeID";
                lstADGroup.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchADGroups", "ManageADGroups", ex.Message);

            }
            finally
            {
            }

            ResetDetail();
            btnSave.Visible = false;

        }

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            SearchList();
        }

        protected void lstADGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayADGroup(Convert.ToInt64(lstADGroup.SelectedValue));
            btnSave.Visible = true;
        }

        protected void btnAddADGroup_Click(object sender, EventArgs e)
        {
            lstADGroup.SelectedIndex = -1;
            ResetDetail();
            //checkBoxActive.Checked = true;
            hidADGroupID.Value = "-1";
            btnSave.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstADGroup.SelectedIndex = -1;
            hidADGroupID.Value = "-1";
            ResetDetail();
            btnSave.Visible = false;
        }

        protected void btnDeleteADGroup_Click(object sender, EventArgs e)
        {

        }

        private void SetPlayerPINControl(bool isVisible)
        {
            lblPlayerPIN.Visible = isVisible;
            chkRequirePlayerPIN.Visible = isVisible;
            chkShowPlayerPIN.Visible = isVisible;
        }
        /// <summary>
        /// Sets the inactive account authorization panel.
        /// </summary>
        /// <param name="isVisible">if set to <c>true</c> [is visible].</param>
        private void SetInactiveAccountAuthorizationPanel(bool isVisible, bool isActive)
        {
            if (isVisible)
            {
                lblSecUserAuth.Visible = true;
                chkSecUserAuth.Visible = true;
                chkSecUserAuth.Checked = isActive ? true : false;
                chkRequirePassword.Enabled = isActive ? false : true;
            }
            else
            {
                lblSecUserAuth.Visible = false;
                chkSecUserAuth.Checked = false;
                chkSecUserAuth.Visible = false;
            }
        }

        #endregion

        /// <summary>
        /// Handles the CheckedChanged event of the chkSecUserAuth control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkSecUserAuth_CheckedChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lstADGroup.SelectedValue) && Convert.ToInt64(lstADGroup.SelectedValue).Equals(Convert.ToInt32(OverRideType.BucketActivation)))
            {
                return;
            }
            else
            {
                if (chkSecUserAuth.Checked)
                {
                    chkRequirePassword.Checked = true;
                    chkShowPassword.Checked = true;
                    chkRequirePassword.Enabled = false;
                }
                else
                    chkRequirePassword.Enabled = true;
            }
        }

        protected void checkbox_CheckedChanged(object sender, EventArgs e)
        {
            var chk = (CheckBox)sender;

            if (chk == chkRequirePassword && chk.Checked)
            {
                chkShowPassword.Checked = true;
            }
            if (chk == chkRequireReason && chk.Checked)
            {
                chkShowReason.Checked = true;
            }
            if (chk == chkRequireComment && chk.Checked)
            {
                chkShowComment.Checked = true;
            }

            if (chk == chkShowPassword && !chk.Checked)
            {
                chkRequirePassword.Checked = false;
            }
            if (chk == chkShowReason && !chk.Checked)
            {
                chkRequireReason.Checked = false;
            }
            if (chk == chkShowComment && !chk.Checked)
            {
                chkRequireComment.Checked = false;
            }

        }
    }
}