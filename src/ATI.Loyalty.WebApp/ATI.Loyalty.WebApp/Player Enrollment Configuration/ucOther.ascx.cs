using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Infragistics.Web.UI.ListControls;
using System.Web.Services;
using System.Web.Script.Services;

namespace ATI.Loyalty.WebApp.Player_Enrollment_Configuration
{
    public partial class ucOther : System.Web.UI.UserControl
    {
        #region Variables, Properties & Objects
        GroupPermissionInfo _objGroupPermission;
        readonly EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();

        #endregion

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            lblErrorException.Style["display"] = "none";
            lblErrorException.Text = string.Empty;
            lblRequiredMSG.Visible = false;
            lblRequiredMSG.Text = string.Empty;
            lblPOBOXError.Visible = false;
            lblPOBOXError.Text = string.Empty;            
            //Set Permissions
            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            btnSave.Visible = _objGroupPermission.EDITOTHERTAB;

            if (!Page.IsPostBack)
            {
                ResetControl();
                BindProperty();
                BindAddressType();                
                BindOtherCriteria();
            }
        }

        #endregion

        #region USer defined functions

        private void ResetControl()
        {
            chkDefaultOptIn.Checked = false;
            chkEnableContactPreference.Checked = false;
            chkEnablePrintCard.Checked = false;
            rblPrintOption1.Checked = false;
            rblPrintOption2.Checked = false;
            txtPrintOption1.Text = string.Empty;
            chkDuplicateChecking.Checked = false;
            chkPOBox.Checked = false;
            ClearPoBox();            
            chkTemporaryAddress.Checked = false;
            txtminimumAge.Text = string.Empty;
            hdnEnrollmentOtherCriteriaID.Value = "0";
            hdnstatus.Value = "";
            lblErrorException.Style["display"] = "none";
            lblErrorException.Text = string.Empty;
            lblRequiredMSG.Visible = false;
            lblRequiredMSG.Text = string.Empty;
            lblPOBOXError.Visible = false;
            lblPOBOXError.Text = string.Empty;            
            
        }

        private void BindOtherCriteria()
        {
            try
            {
                OtherCriteria otherCriteria = manager.GetOtherCriteria();
                hdnEnrollmentOtherCriteriaID.Value = Convert.ToString(otherCriteria.EnrollmentOtherCriteriaID);
                chkEnableContactPreference.Checked = otherCriteria.EnableContactPreference;
                chkEnablePrintCard.Checked = otherCriteria.EnablePrintCard;
                if (chkEnablePrintCard.Checked)
                {
                    rblPrintOption1.Checked = otherCriteria.PromptDefault;
                    rblPrintOption2.Checked = otherCriteria.PromptUserDefined;
                    if (rblPrintOption1.Checked)
                        txtPrintOption1.Text = otherCriteria.DefaultCount.ToString();
                }
                chkDefaultOptIn.Checked = otherCriteria.DefaultOptIn;

                chkPOBox.Checked = otherCriteria.DisablePOBoxFor;
                ClearPoBox();
                if (otherCriteria.DisablePOBoxFor)
                {

                    if (!string.IsNullOrEmpty(otherCriteria.POBox))
                    {
                        string[] POBoxAddresses = otherCriteria.POBox.Split(',');
                        foreach (var AddressTypeID in POBoxAddresses)
                        {
                            DropDownItem item = ddlPOBoxProperty.Items.FindItemByValue(AddressTypeID);
                            item.Selected = true;
                        }
                    }
                }
                chkDuplicateChecking.Checked = otherCriteria.EnableDuplicateCheck;                
                chkTemporaryAddress.Checked = otherCriteria.EnableTempAddress;
                txtminimumAge.Text = otherCriteria.MinEnrollmentAge.ToString();
                hdnExceptionCount.Value = Convert.ToString(otherCriteria.ExceptionCount);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindOtherCriteria", "Other Configuratiion Page", ex.Message);
            }
        }

        private void BindProperty()
        {
            try
            {
                List<ExceptionProperty> properties = manager.GetAllProperties();
                HttpContext.Current.Session["GetExceptionProperties"] = properties;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperty", "Other Configuratiion Page", ex.Message);
            }
        }

        private void ClearPoBox()
        {
            ddlPOBoxProperty.ClearSelection();
            ddlPOBoxProperty.SelectedItems.Clear();
            ddlPOBoxProperty.SelectedItemIndex = -1;
            ddlPOBoxProperty.SelectedValue = string.Empty;
        }

        private void BindAddressType()
        {
            try
            {
                var AddressType = manager.GetAddressType();
                ddlPOBoxProperty.DataSource = AddressType;
                ddlPOBoxProperty.TextField = "AddressTypeMaster";
                ddlPOBoxProperty.ValueField = "AddressTypeMasterID";
                ddlPOBoxProperty.DataBind();
                ddlPOBoxProperty.SelectedItemIndex = -1;
                ddlPOBoxProperty.SelectedValue = "";
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAddressType", "Other Configuratiion Page", ex.Message);
            }
        }        

        public long InsertOtherCriteria(string userName)
        {
            long record = 0;
            try
            {
                if (ValidateOtherCriteria())
                {
                    EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
                    OtherCriteria otherCriteria = new OtherCriteria();
                    otherCriteria.EnrollmentOtherCriteriaID = Convert.ToInt64(hdnEnrollmentOtherCriteriaID.Value);
                    otherCriteria.EnableContactPreference = chkEnableContactPreference.Checked;
                    otherCriteria.EnablePrintCard = chkEnablePrintCard.Checked;
                    otherCriteria.DefaultOptIn = chkDefaultOptIn.Checked;
                    if (chkEnablePrintCard.Checked)
                    {
                        otherCriteria.PromptDefault = rblPrintOption1.Checked;
                        otherCriteria.PromptUserDefined = rblPrintOption2.Checked;
                        if (rblPrintOption1.Checked)
                            otherCriteria.DefaultCount = Convert.ToInt32(txtPrintOption1.Text);
                    }

                    otherCriteria.EnableDuplicateCheck = chkDuplicateChecking.Checked;                    
                    otherCriteria.EnableTempAddress = chkTemporaryAddress.Checked;
                    otherCriteria.MinEnrollmentAge = Convert.ToInt32(txtminimumAge.Text);
                    otherCriteria.CreatedBy = userName;
                    otherCriteria.DisablePOBoxFor = chkPOBox.Checked;
                    if (chkPOBox.Checked)
                    {
                        int count = ddlPOBoxProperty.SelectedItems.Count;
                        List<long> lstAddressType = new List<long>();
                        for (int i = 0; i < count; i++)
                        {
                            long AddressTypeID = Convert.ToInt64(ddlPOBoxProperty.SelectedItems[i].Value);
                            lstAddressType.Add(AddressTypeID);
                        }

                        long result = manager.InsertPOBOXAddressType(lstAddressType);
                    }
                    record = manager.InsertOtherCriteria(otherCriteria);
                    if (record > 0)
                    {
                        lblRequiredMSG.Text = string.Empty; ;
                        lblRequiredMSG.Visible = false;
                        lblErrorException.Text = "Other type successfully updated";
                        lblErrorException.Style["display"] = "block";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOtherCriteria", "Other Configuratiion Page", ex.Message);
            }
            return record;
        }

        private bool ValidateOtherCriteria()
        {
            if (chkEnablePrintCard.Checked)
            {
                if (!rblPrintOption1.Checked && !rblPrintOption2.Checked)
                {
                    lblErrorException.Text = "Please select any option for print card";
                    lblErrorException.Style["display"] = "block";
                    return false;
                }
                else if (rblPrintOption1.Checked && string.IsNullOrEmpty(txtPrintOption1.Text))
                {
                    lblErrorException.Text = "Please select default # of cards";
                    lblErrorException.Style["display"] = "block";
                    return false;
                }
            }

            if (chkPOBox.Checked && ddlPOBoxProperty.SelectedItems.Count == 0)
            {
                lblPOBOXError.Text = " Required";
                lblPOBOXError.Visible = true;
                return false;
            }            
            if (string.IsNullOrEmpty(txtminimumAge.Text) || Convert.ToInt32(txtminimumAge.Text) < 1)
            {
                lblRequiredMSG.Text = "Required";
                lblRequiredMSG.Visible = true;
                return false;
            }
            return true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                lblErrorException.Text = string.Empty;
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)HttpContext.Current.Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                InsertOtherCriteria(strUserName);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "Other Configuratiion Page", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            BindOtherCriteria();
        }

        

        #endregion

        


    }
}