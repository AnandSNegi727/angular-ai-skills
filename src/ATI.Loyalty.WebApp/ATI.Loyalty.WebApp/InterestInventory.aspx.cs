using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using System.Drawing;
using Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class InterestInventory : System.Web.UI.Page
    {
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        readonly InterestDAL _dal = new InterestDAL();

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                objGetSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (!objGroupPermission.MANAGEINTERESTS)
                {
                    string Msg = "User does not have permissions to use this function";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Interest Inventory", "PumaMessage('" + Msg + "', 'Interest Inventory');", true);
                    return;
                }

                if (!objGroupPermission.MANAGEINTERESTCATEGORY)
                {
                    btnInterestCategory.Visible = false;
                }
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    GetInterestAll();
                    BindInterestCategory();
                    hidID.Value = "-1";
                    ToggleControl(false);
                }
            }            
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ConfigTierExpiration", ex.Message);
            }

            lblMessage.Text = "";
        }

        #endregion Page Events

        #region display

        public void GetInterestAll()
        {
            try
            {
                DataSet ds = _dal.GetAllInterest();
                lstInterest.DataSource = ds;
                lstInterest.DataTextField = "Name";
                lstInterest.DataValueField = "ID";
                lstInterest.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetInterestAll", "InterestInventory", ex.Message);
            }

        }

        private void BindInterestCategory()
        {
            try
            {
                InterestCategoryDAL _dalIC = new InterestCategoryDAL();
                DataSet dsInterestCategory = _dalIC.GetAllInterestCategory();

                if (dsInterestCategory != null)
                {
                    ddlInterestCategoryName.DataSource = dsInterestCategory;
                    ddlInterestCategoryName.DataTextField = "Name";
                    ddlInterestCategoryName.DataValueField = "ID";
                    ddlInterestCategoryName.DataBind();
                }
            }
            catch (Exception ex)
            {
                 ErrorLoggerDAL.ErrorLog("BindInterestCategory", "Interest Inventory", ex.Message);
            }

        }

        #endregion display

        #region validation
        private bool IsRequired(TextBox textBox, string msg)
        {
            if (string.IsNullOrEmpty(textBox.Text.Trim()))
            {
                lblMessage.Text = msg + " Is Required";
                return true;
            }
            return false;
        }


        private bool ValidInterestCategory()
        {
            if (IsRequired(txtInterest, "Interest Name")) return false;
            if (ddlInterestCategoryName.SelectedIndex == -1)
            {
                lblMessage.Text = "Interest Category Is Required";
                return false;
            }
            return true;
        }

        #endregion validation

       

        #region save and cancel add delete

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidInterestCategory())
                {
                    if (hidID.Value == string.Empty) hidID.Value = "-1";
                    long interestId = Convert.ToInt64(hidID.Value);
                    var interest = new InterestEntity
                    {
                        Active = chkActive.Checked,
                        Name = txtInterest.Text.Trim(),
                        InterestCategoryID = Convert.ToInt64(ddlInterestCategoryName.SelectedValue)
                    };

                    long saved;
                    if (interestId == -1)
                    {
                        interest.CreatedBy = objGetSessionInfo.LoginName;
                        interest.CreatedDate = DateTime.Now;
                        saved = _dal.Insert_Interest(interest);
                    }
                    else
                    {
                        interest.ID = interestId;
                        interest.UpdatedBy = objGetSessionInfo.LoginName;
                        interest.UpdatedDate = DateTime.Now;
                        saved = _dal.Update_Interest(interest);
                    }

                    GetInterestAll();

                    if (saved != 0)
                    {
                        if (interestId != -1)
                        {
                            lblMessage.Text = "Interest Definition Updated";
                        }
                        else
                        {

                            btnSave.Visible = false;
                            lblMessage.Text = "Interest Definition Saved";
                        }
                        ResetControl();
                        ToggleControl(false);
                    }
                    else
                    {
                        btnSave.Visible = false;
                        lblMessage.Text = "Interest Definition not Updated. Please try again.";
                    }
                }
            }
            catch (Exception ex)
            {
               ErrorLoggerDAL.ErrorLog("Save", "Interest Inventory", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
        }

        #endregion save cancel add delete

        public void ResetControl()
        {
            chkActive.Checked = true;
            txtInterest.Text = string.Empty;
            txtFilter.Text = string.Empty;
            lstInterest.SelectedIndex = -1;
            ddlInterestCategoryName.SelectedIndex = -1;
            hidID.Value = "-1";
        }

        public void ToggleControl(bool value)
        {
            btnSave.Visible = value;
            btnCancel.Visible = value;
            txtInterest.Enabled = value;
            ddlInterestCategoryName.SelectedIndex = -1;
            ddlInterestCategoryName.Enabled = value;
            if (!value)
                ddlInterestCategoryName.BackColor = System.Drawing.Color.Silver;
            else
                ddlInterestCategoryName.BackColor = System.Drawing.Color.White;
            chkActive.Enabled = value;
        }

        public void LoadInterestCategoryDetails(long interestId)
        {
            try
            {
                ToggleControl(true);
                DataSet ds = _dal.GetAllInterest(interestId);
                txtInterest.Text = Convert.ToString(ds.Tables[0].Rows[0]["Name"].ToString());
                ddlInterestCategoryName.SelectedValue = ds.Tables[0].Rows[0]["InterestCategoryID"].ToString();
                chkActive.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["Active"]);
                hidID.Value = interestId.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadInterestCategoryDetails", "Interest Inventory", ex.Message);
            }

        }

        
        protected void lstInterest_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadInterestCategoryDetails(Convert.ToInt64(lstInterest.SelectedValue));
        }

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            switch (imgBtn.ID)
            {
                case "btnInterests":
                    GetInterestAll();
                    BindInterestCategory();
                    btnCancel_Click(btnCancel, null);
                    break;
                case "btnInterestCategory":
                    Response.Redirect("~/InterestCategoryInventory.aspx", true);
                    break;
            }
        }

        protected void btnAddInterest_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
            chkActive.Enabled = false;
        }
    }
}