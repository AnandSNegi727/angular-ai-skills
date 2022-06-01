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
using Entity;
using System.Drawing;

namespace ATI.Loyalty.WebApp
{
    public partial class InterestCategoryInventory : System.Web.UI.Page
    {
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        readonly InterestCategoryDAL _dal = new InterestCategoryDAL();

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
                if (!objGroupPermission.MANAGEINTERESTCATEGORY)
                {
                    string Msg = "User does not have permissions to use this function";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Interest Category Inventory", "PumaMessage('" + Msg + "', 'Interest Category Inventory');", true);
                    return;
                }
                if (!IsPostBack)
                {
                    GetInterestCategoryAll();
                    hidID.Value = "-1";
                    ToggleControl(false);
                }
            }            
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "InterestCategoryInventory", ex.Message);
            }

            lblMessage.Text = "";
        }

        #endregion Page Events

        #region display

        public void GetInterestCategoryAll()
        {
            try
            {
                DataSet ds = _dal.GetAllInterestCategory();
                lstInterestCategoryInventory.DataSource = ds;
                lstInterestCategoryInventory.DataTextField = "Name";
                lstInterestCategoryInventory.DataValueField = "ID";
                lstInterestCategoryInventory.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetInterestCategoryAll", "InterestCategoryInventory", ex.Message);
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
            if (IsRequired(txtInterestCategory, "Interest Category")) return false;
            return true;
        }

        #endregion validation

        #region filter

        #endregion filter

        #region save and cancel add delete

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidInterestCategory())
                {
                    long interestCategoryId = Convert.ToInt64(hidID.Value);
                    var interestCategory = new InterestCategoryEntity
                    {
                        Active = chkActive.Checked,
                        Name = txtInterestCategory.Text.Trim()
                    };

                    long saved;
                    if (interestCategoryId == -1)
                    {
                        interestCategory.CreatedBy = objGetSessionInfo.LoginName;
                        interestCategory.CreatedDate = DateTime.Now;
                        saved = _dal.Insert_InterestCategory(interestCategory);
                    }
                    else
                    {
                        interestCategory.ID = interestCategoryId;
                        interestCategory.UpdatedBy = objGetSessionInfo.LoginName;
                        interestCategory.UpdatedDate = DateTime.Now;
                        saved = _dal.Update_InterestCategory(interestCategory);
                    }

                    GetInterestCategoryAll();

                    if (saved != 0)
                    {
                        if (interestCategoryId != -1)
                        {
                            lblMessage.Text = "Interest Category Detail Updated";
                        }
                        else
                        {

                            btnSave.Visible = false;
                            lblMessage.Text = "Interest Category Detail Saved";
                        }
                        ResetControl();
                        ToggleControl(false);
                    }
                    else
                    {
                        btnSave.Visible = false;
                        lblMessage.Text = "Interest Category Definition not Updated. Please try again.";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "Interest Category Inventory", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
            btnSave.Visible = false;
        }

        #endregion save cancel add delete

        public void ResetControl()
        {
            chkActive.Checked = true;
            txtInterestCategory.Text = string.Empty;
            txtFilter.Text = string.Empty;
            lstInterestCategoryInventory.SelectedIndex = -1;
            hidID.Value = "-1";
        }

        public void ToggleControl(bool value)
        {
            txtInterestCategory.Enabled = value;
            chkActive.Enabled = value;
            btnSave.Visible = value;
            btnCancel.Visible = value;
        }

        public void LoadInterestCategoryDetails(long interestCategoryId)
        {
            try
            {
                DataSet ds = _dal.GetAllInterestCategory(interestCategoryId);
                txtInterestCategory.Text = Convert.ToString(ds.Tables[0].Rows[0]["Name"].ToString());
                chkActive.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["Active"]);
                hidID.Value = interestCategoryId.ToString();
                ToggleControl(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadInterestCategoryDetails", "InterestCategoryInventory", ex.Message);
            }
        }


        protected void lstInterestCategoryInventory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadInterestCategoryDetails(Convert.ToInt64(lstInterestCategoryInventory.SelectedValue));
            btnSave.Visible = true;
        }

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            switch (imgBtn.ID)
            {
                case "btnInterests":
                    Response.Redirect("~/InterestInventory.aspx", true);
                    break;
                case "btnInterestCategory":
                    GetInterestCategoryAll();
                    btnCancel_Click(btnCancel, null);
                    break;
            }
        }

        protected void btnAddInterestCategories_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
            chkActive.Enabled = false;
        }
    }
}