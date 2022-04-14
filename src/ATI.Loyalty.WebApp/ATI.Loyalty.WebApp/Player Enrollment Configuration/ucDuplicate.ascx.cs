using System;
using System.Collections.Generic;
using System.Drawing;
using System.Web.UI;
using BUSINESS.Manager;
using Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;

namespace HA.HALo.WebApp.Player_Enrollment_Configuration
{
    public partial class ucDuplicate : System.Web.UI.UserControl
    {
        private const string MenuName = "PlayerEnrollmentConfiguration";
        #region Variables, Properties & Objects
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();

        #endregion

        #region Page Events
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMessage.Style["display"] = "none";
            lblMessage.Text = string.Empty;
            //Set Permissions
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            btnSave.Visible = _objGroupPermission.EDITDUPLICATETAB;

            objGetSessionInfo = new SessionInfo();
            if (Session["UserSessionData"] != null)
            {
                objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
            }

            if (!Page.IsPostBack)
            {
                ResetControls();
                BindDuplicateCriteria();
            }

        }

        #endregion

        #region Save/Cancel
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls();
            BindDuplicateCriteria();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DuplicateCriteria duplicateCriteria = new DuplicateCriteria();
                duplicateCriteria.EnrollmentDuplicateID = Convert.ToInt64(hdnDuplicateCriteriaID.Value);
                duplicateCriteria.IsFirstName = chkFirstName.Checked;
                duplicateCriteria.IsLastName = chkLastName.Checked;
                duplicateCriteria.IsBirthday = chkBirthday.Checked;
                duplicateCriteria.IsGender = chkGender.Checked;
                duplicateCriteria.IsCity = chkCity.Checked;
                duplicateCriteria.IsState = chkState.Checked;
                duplicateCriteria.IsAddress = false;
                duplicateCriteria.IsArchived = chkArchived.Checked;
                duplicateCriteria.IsIdentification = chkIdentification.Checked;
                duplicateCriteria.CreatedBy = objGetSessionInfo.LoginName;
                List<MenuDetailsInfo> menuList = MenuDAL.getAccessMenu(Session["ADGroupList"] as string, false);
                duplicateCriteria.MenuId = menuList?.Find(x => x.MenuName.ToUpper() == MenuName)?.AccessMenuId.ToString();
                duplicateCriteria.UserId = Convert.ToInt32(Session["LoginUserId"]);
                long result = manager.InsertDuplicateCriteria(duplicateCriteria);
                if (!string.IsNullOrEmpty(result.ToString()))
                {
                    lblMessage.Text = "Duplicate criteria saved successfully.";
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Style["display"] = "block";
                    BindDuplicateCriteria();
                }
                else if (result == 0 || string.IsNullOrEmpty(result.ToString()))
                {
                    lblMessage.Text = "Some error occured, check logs for more details.";
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Style["display"] = "block";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucDuplicatePage", ex.Message);
            }
        }
        #endregion

        #region USer defined functions

        private void ResetControls()
        {
            hdnDuplicateCriteriaID.Value = "0";
            chkFirstName.Checked = false;
            chkLastName.Checked = false;
            chkBirthday.Checked = false;
            chkGender.Checked = false;
            chkCity.Checked = false;
            chkState.Checked = false;
            chkArchived.Checked = false;
            chkIdentification.Checked = false;
            lblMessage.Style["display"] = "none";
            lblMessage.Text = string.Empty;
        }

        private void BindDuplicateCriteria()
        {
            try
            {
                DuplicateCriteria duplicateCriteria = manager.GetDuplicateCriteria();
                hdnDuplicateCriteriaID.Value = Convert.ToString(duplicateCriteria.EnrollmentDuplicateID);
                chkFirstName.Checked = duplicateCriteria.IsFirstName;
                chkLastName.Checked = duplicateCriteria.IsLastName;
                chkBirthday.Checked = duplicateCriteria.IsBirthday;
                chkGender.Checked = duplicateCriteria.IsGender;
                chkCity.Checked = duplicateCriteria.IsCity;
                chkState.Checked = duplicateCriteria.IsState;
                chkArchived.Checked = duplicateCriteria.IsArchived;
                chkIdentification.Checked = duplicateCriteria.IsIdentification;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDuplicateCriteria", "ucDuplicatePage", ex.Message);
            }

        }
        #endregion
    }
}