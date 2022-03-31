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
using BUSINESS.Manager;

namespace HA.HALo.WebApp
{
    public partial class ManageRollover : System.Web.UI.Page
    {

        SessionInfo objSessionInfo;

        #region PUBLIC DECLARATIONS
        private static string sb, adsgroup;
        private static bool _GlobalPrivillage;
        GroupPermissionInfo objGroupPermission;
        TierConfigManager objTierConfigManager = new TierConfigManager();
        RolloverDAL dal = new RolloverDAL();

        #endregion

        #region SET PERMISSIONS

        private void setPermissions()
        {
            try
            {
                btnSave.Visible = objGroupPermission.UPDATEROLLOVER;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("setPermissions", "ManageRollover", ex.Message);
            }
        }

        #endregion

        #region BIND TIER

        private void BindTier()
        {
            try
            {
                DataSet dsTier = new DataSet();
                dsTier = objTierConfigManager.GetTierConfigSliceDetals();
                if (dsTier.Tables.Count > 0)
                {
                    if (dsTier.Tables[0].Rows.Count > 0)
                    {
                        ViewState["TierDataset"] = dsTier;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTier", "ManageRollovers", ex.Message);
            }
        }

        #endregion
        #region ALL CODE
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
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

                    BindTier();
                    SearchTier();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageRollover", ex.Message);
            }
            lblMessage.Text = "";
        }


        private void DisplayTier()
        {
            if (lstTier.SelectedIndex != -1)
            {
                hidTierID.Value = lstTier.SelectedValue;
                txtTierName.Text = lstTier.SelectedItem.Text;

                List<UC_X_TierPointRollover> list = dal.Get_UC_X_TierPointRolloverList(null);
                if (list.Exists(x => x.TierID.ToString() == hidTierID.Value))
                {
                    UC_X_TierPointRollover one = list.Find(x => x.TierID.ToString() == hidTierID.Value);
                    txtThreshold.Text = one.TierPointTreshold.ToString("N2");
                    txtRolloverCap.Text = one.RolloverCap.ToString("N2");
                    hidRolloverID.Value = one.ID.ToString();
                }
                else
                {
                    txtThreshold.Text = "";
                    txtRolloverCap.Text = "";
                    hidRolloverID.Value = "0";
                }
            }
            else
            {
                txtThreshold.Text = "";
                txtRolloverCap.Text = "";
                hidRolloverID.Value = "0";
                hidTierID.Value = "0";
            }

        }

        #region Saving & Validation
        private bool ValidTier()
        {
            if (HA.Lounge.Common.Utility.IsValidDecimal(txtThreshold, "Tier Point Threshold", lblMessage)) return false;
            if (HA.Lounge.Common.Utility.IsValidDecimal(txtRolloverCap, "Rollover Tier Point Cap", lblMessage)) return false;
            return true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.UPDATEROLLOVER && ValidTier())
            {
                string tierName = txtTierName.Text.Trim();
                decimal threshold = Convert.ToDecimal(txtThreshold.Text.Trim());
                decimal cap = Convert.ToDecimal(txtRolloverCap.Text.Trim());

                if (hidRolloverID.Value == "0")
                {
                    dal.Insert_UC_X_TierPointRollover(Convert.ToInt64(hidTierID.Value), threshold, cap, true, objSessionInfo.LoginName);
                }
                else
                {
                    dal.Update_UC_X_TierPointRollover(Convert.ToInt64(hidRolloverID.Value), Convert.ToInt64(hidTierID.Value), threshold, cap, true, objSessionInfo.LoginName); 
                }

                lblMessage.Text = "Rollover Data Saved";
                SearchTier();
            }
        }
        #endregion

        private void ResetTier()
        {
            hidTierID.Value = "";
            txtTierName.Text = "";
            txtThreshold.Text = "";
            txtRolloverCap.Text = "";
        }

        private void SearchTier()
        {
            DataSet dsTier = new DataSet();

            try
            {
                dsTier = objTierConfigManager.GetTierConfigSliceDetals();

                if (dsTier.Tables.Count > 0 && dsTier.Tables[0].Rows.Count > 0)
                {
                    DataSet dsFilteredTier = new DataSet();
                    DataTable dtFilteredTable = new DataTable();

                    DataColumn dc1 = new DataColumn("TierID", typeof(long));
                    dtFilteredTable.Columns.Add(dc1);

                    DataColumn dc2 = new DataColumn("TierName", typeof(string));
                    dtFilteredTable.Columns.Add(dc2);

                    string search = txtFilter.Text.Trim().ToLower();

                    //Copy the dataset but omit entries that don't have the filter criteria.
                    foreach (DataRow row in dsTier.Tables[0].Rows)
                    {
                        if (row["TierName"].ToString().ToLower().Contains(search))
                        {
                            DataRow newRow = dtFilteredTable.NewRow();
                            newRow["TierID"] = row["TierID"];
                            newRow["TierName"] = row["TierName"];
                            dtFilteredTable.Rows.Add(newRow);
                        }
                    }

                    dsFilteredTier.Tables.Add(dtFilteredTable);

                    if (dsFilteredTier.Tables[0].Rows.Count > 0)
                    {
                        lstTier.DataSource = dsFilteredTier;
                        lstTier.DataTextField = "TierName";
                        lstTier.DataValueField = "TierID";
                        lstTier.DataBind();
                    }
                    else
                    {
                        lblMessage.Text = "No tiers match search criteria.";
                    }
                }
                else
                {
                    //No tiers returned.
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ConfigurationTierSlice", ex.Message);
            }

            ResetTier();
            btnSave.Visible = false;
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            SearchTier();
        }

        protected void lstTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayTier();
            btnSave.Visible = objGroupPermission.UPDATEROLLOVER;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstTier.SelectedIndex = -1;
            ResetTier();
            btnSave.Visible = false;
        }

        #endregion


    }
}