using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using System;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigTheoWinRange : System.Web.UI.Page
    {

        #region PUBLIC DECLARATIONS
        SessionInfo objSessionInfo;
        private static string sb, adsgroup;
        private static bool _GlobalPrivillage;
        GroupPermissionInfo objGroupPermission;
        BaseReinvestmentDAL dal = new BaseReinvestmentDAL();
        TierConfigManager tierMgr = new TierConfigManager();
        #endregion

        #region SET PERMISSIONS

        private void setPermissions()
        {
            try
            {
                //btnSave.Visible = objGroupPermission.EDITPROPCONFIG;
                //btnAddTheoWinRange.Enabled = objGroupPermission.ADDPROPCONFIG && objGroupPermission.EDITPROPCONFIG; 
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("setPermissions", "Configuration TheoWinRange", ex.Message);
            }
        }

        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                else
                {
                    objGroupPermission = new GroupPermissionInfo();
                    objSessionInfo = new SessionInfo();
                    objSessionInfo.LoginName = "TEST";
                }
                setPermissions();
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    adsgroup = Convert.ToString(Session["ADGroupList"]);
                    sb = Convert.ToString(Session["LoginProperties"]);
                    UserSessionManager objUserSessionManager = new UserSessionManager();
                    _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);

                    SearchTheoWinRange();
                    PostValidateRanges("");
                }
                //bindHostTheoWinRangeDetailsGrid();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Configuration TheoWinRange", ex.Message);
            }
            lblMessage.Text = "";
        }

        #endregion

        #region Display
        private bool PostValidateRanges(string prefixText)
        {
            List<TheoWinRange> list = dal.GetTheoWinRangeList(null);

            list.Sort((x, y) =>
            {
                if (x.FromValue < y.FromValue) return -1;
                if (x.FromValue > y.FromValue) return 1;

                return 0;
            });

            for (int i = 0; i < list.Count - 1; i++)
            {
                if (list[i].ToValue + 1 < list[i + 1].FromValue)
                {
                    lblMessage.Text = String.Format("{0} Warning: Range '{1}' has a gap with range '{2}' ", prefixText, list[i].Name, list[i + 1].Name);
                    return false;
                }

                if (list[i].ToValue > list[i + 1].FromValue)
                {
                    lblMessage.Text = String.Format("{0} Warning: Range '{1}' has overlaps with range '{2}' ", prefixText, list[i].Name, list[i + 1].Name);
                    return false;
                }

                if (list[i].AndGreater)
                {
                    lblMessage.Text = String.Format("{0} Warning: Range '{1}' is set to 'And Greater' with other ranges having higher from values.", prefixText, list[i].Name);
                    return false;
                }
            }
            lblMessage.Text = prefixText;
            return true;
        }

        private void DisplayTheoWinRange(long TheoWinRangeID)
        {
            ResetTheoWinRange();

            TheoWinRange one = dal.GetTheoWinRangeList(TheoWinRangeID)[0];
            hidID.Value = TheoWinRangeID.ToString();
            txtTheoWinRangeName.Text = one.Name;
            chkActive.Checked = one.Active;
            chkAndGreater.Checked = one.AndGreater;
            txtFromValue.Text = string.Format("{0:N2}", one.FromValue);
            if (one.AndGreater)
                txtToValue.Text = "";
            else
                txtToValue.Text = string.Format("{0:N2}", one.ToValue);
            btnDeleteTheoWinRange.Enabled = true;

        }

        private void ResetTheoWinRange()
        {
            txtTheoWinRangeName.Text = "";
            chkActive.Checked = false;
            txtFromValue.Text = "";
            txtToValue.Text = "";
            chkAndGreater.Checked = false;
            btnDeleteTheoWinRange.Enabled = false;
        }

        private void SearchTheoWinRange()
        {
            try
            {
                List<TheoWinRange> list = dal.GetTheoWinRangeList(null);
                lstTheoWinRange.DataSource = list.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
                lstTheoWinRange.DataTextField = "Name";
                lstTheoWinRange.DataValueField = "ID";
                lstTheoWinRange.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "TheoWinRange", ex.Message);

            }
            finally
            {
            }
            ResetTheoWinRange();
            btnSave.Visible = false;
        }
        #endregion

        #region Saving & Validation

        private bool ValidTheoWinRange()
        {
            //if (IsValidInt(txtID, "TheoWinRange ID")) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtTheoWinRangeName, "TheoWinRange Description", lblMessage)) return false;

            Decimal tmp;
            if (!Decimal.TryParse(txtFromValue.Text, out tmp))
            {
                lblMessage.Text = "From Value is invalid";
                return false;
            }
            else
            {
                if (tmp != 0)
                {
                    List<TheoWinRange> oldRange = dal.GetTheoWinRangeList(null);
                    if (!oldRange.Exists(x => x.ToValue == tmp - 0.01m))
                    {
                        lblMessage.Text = "You cannot save a gapped range";
                        return false;
                    }
                }
            }
            if (!chkAndGreater.Checked && ATI.Loyalty.Doorman.Common.Utility.IsValidDecimal(txtToValue, "To Value", lblMessage)) return false;
            return true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidTheoWinRange())
            {

                TheoWinRange one = new TheoWinRange();
                one.ID = Convert.ToInt64(hidID.Value);
                one.Name = txtTheoWinRangeName.Text;
                one.FromValue = Convert.ToDecimal(txtFromValue.Text);
                if (!chkAndGreater.Checked)
                    one.ToValue = Convert.ToDecimal(txtToValue.Text);
                else
                    one.ToValue = 0;
                one.Active = chkActive.Checked;
                one.AndGreater = chkAndGreater.Checked;
                one.UpdatedBy = objSessionInfo.LoginName;
                one = dal.SaveTheoWinRange(one);
                SearchTheoWinRange();
                lblMessage.ForeColor = PostValidateRanges("Theo Win Range Saved Successfully.") ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                
                if (one.ID != -1 && one.Active)
                {
                    lstTheoWinRange.SelectedValue = one.ID.ToString();
                    lstTheoWinRange_SelectedIndexChanged(null, null);
                }
                else
                {
                    lstTheoWinRange.SelectedIndex = -1;
                    ResetTheoWinRange();
                }

            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }


        }
        #endregion

        #region UI Event

        protected void lstTheoWinRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetTheoWinRange();
            chkActive.Checked = true;
            hidID.Value = "-1";
            btnSave.Visible = true;
            pnlTheoWin.Enabled = true;
            DisplayTheoWinRange(Convert.ToInt64(lstTheoWinRange.SelectedValue));
            btnSave.Visible = true;
        }
        protected void btnAddTheoWinRange_Click(object sender, EventArgs e)
        {
            lstTheoWinRange.SelectedIndex = -1;
            ResetTheoWinRange();
            chkActive.Checked = true;
            hidID.Value = "-1";
            btnSave.Visible = true;
            pnlTheoWin.Enabled = true;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstTheoWinRange.SelectedIndex = -1;
            ResetTheoWinRange();
            hidID.Value = "-1";
            btnSave.Visible = false;
            pnlTheoWin.Enabled = false;
        }
        protected void btnDeleteTheoWinRange_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "TheoWinRange is marked for deletion. Click Save to confirm.";
            chkActive.Checked = false;
            btnSave.Visible = true;
        }

        #endregion

    }
}