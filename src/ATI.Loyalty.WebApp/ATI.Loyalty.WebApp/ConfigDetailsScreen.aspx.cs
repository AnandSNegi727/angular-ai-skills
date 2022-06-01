using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using System.Data;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigDetailsScreen : System.Web.UI.Page
    {
        SessionInfo objSessionInfo = null;
        GroupPermissionInfo objGroupPermission = null;
        ConfigDetailsManager configDetailsManager = new ConfigDetailsManager();        
        long configId = -1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            else
            {
                objSessionInfo = new SessionInfo();
                objSessionInfo.LoginName = "TEST";
                objGroupPermission = new GroupPermissionInfo();
                objGroupPermission.EDITUNIVERSAL = false;
            }

            configId = -1;
            String configIdString = (Session["configScreenConfigId"] == null) ? String.Empty : Session["configScreenConfigId"].ToString();
            if(!long.TryParse(configIdString, out configId))
            {
                return;
            }

            if (!IsPostBack)
            {
                ResetVariableList();
                LoadConfigDetails(String.Empty, false);
            }
        }

        private void LoadConfigDetails(String filter, Boolean withFilter)
        {
            DataSet dsConfigDetails = configDetailsManager.GetConfigDetailsInfo(configId);
            DataSet dsFilter = new DataSet();

            DataTable dataTableFiltered = new DataTable();
            DataColumn dataColumn1 = new DataColumn("ConfigDetailValue1", typeof(String));
            DataColumn dataColumn2 = new DataColumn("ConfigDetailId", typeof(long));
            dataTableFiltered.Columns.Add(dataColumn1);
            dataTableFiltered.Columns.Add(dataColumn2);

            foreach (DataRow row in dsConfigDetails.Tables[1].Rows)
            {
                if (row["Visible"].ToString().ToLower() == "true" && row["ConfigId"].ToString() == configId.ToString())
                {
                    if (withFilter && row["ConfigDetailValue1"].ToString().Trim().ToLower().Contains(filter.ToLower()))
                    {
                        var newRow = dataTableFiltered.NewRow();
                        newRow["ConfigDetailValue1"] = row["ConfigDetailValue1"];
                        newRow["ConfigDetailId"] = row["ConfigDetailId"];
                        dataTableFiltered.Rows.Add(newRow);
                    }
                    else if (!withFilter)
                    {
                        var newRow = dataTableFiltered.NewRow();
                        newRow["ConfigDetailValue1"] = row["ConfigDetailValue1"];
                        newRow["ConfigDetailId"] = row["ConfigDetailId"];
                        dataTableFiltered.Rows.Add(newRow);
                    }
                }
            }
            dsFilter.Tables.Add(dataTableFiltered);
            lstUniversalVariables.DataSource = dsFilter;
            lstUniversalVariables.DataTextField = "ConfigDetailValue1";
            lstUniversalVariables.DataValueField = "ConfigDetailId";
            lstUniversalVariables.DataBind();
        }

        private void PopulateDetails()
        {
            try
            {
                DataSet dsConfigDetails = configDetailsManager.GetConfigDetailsInfo(configId);
                long configDetailsId = 0;
                if (!long.TryParse(lstUniversalVariables.SelectedValue, out configDetailsId))
                {
                    throw new Exception(String.Format("Could not parse ConfigID: '{0}'", (String.IsNullOrEmpty(lstUniversalVariables.SelectedValue) ? String.Empty : lstUniversalVariables.SelectedValue)));
                }

                // Make sure we loaded the page first
                if (dsConfigDetails == null)
                    return;

                // Get the Config details
                foreach (DataRow row in dsConfigDetails.Tables[1].Rows)
                {
                    if (row["ConfigDetailID"].ToString() == configDetailsId.ToString())
                    {
                        DataSet dsConfig = configDetailsManager.GetConfigInfo(configId);
                        txtConfigDetailId.Text = configDetailsId.ToString();
                        txtGroupFlagDictionary.Text = dsConfig.Tables[0].Rows[0]["GroupDictionary"].ToString();
                        chkActive.Checked = (row["ActiveFlag"].ToString() == "True");
                        txtDescription.Text = row["ConfigDescription"].ToString();
                        txtValue1.Text = row["ConfigDetailValue1"].ToString();
                        txtValue2.Text = row["ConfigDetailValue2"].ToString();
                        txtValue3.Text = row["ConfigDetailValue3"].ToString();
                        txtValue4.Text = row["ConfigDetailValue4"].ToString();
                        txtValue5.Text = row["ConfigDetailValue5"].ToString();
                        txtValue6.Text = row["ConfigDetailValue6"].ToString();

                        if (row["Editable"].ToString() == "True")
                        {
                            txtConfigDetailId.Enabled = false;
                            txtGroupFlagDictionary.Enabled = true;
                            chkActive.Enabled = true;
                            txtDescription.Enabled = false;
                            txtValue1.Enabled = true;
                            txtValue2.Enabled = true;
                            txtValue3.Enabled = true;
                            txtValue4.Enabled = true;
                            txtValue5.Enabled = true;
                            txtValue6.Enabled = true;
                            btnSave.Visible = objGroupPermission.EDITUNIVERSAL;
                        }
                        else
                        {
                            txtConfigDetailId.Enabled = false;
                            txtGroupFlagDictionary.Enabled = false;
                            chkActive.Enabled = false;
                            txtDescription.Enabled = false;
                            txtValue1.Enabled = false;
                            txtValue2.Enabled = false;
                            txtValue3.Enabled = false;
                            txtValue4.Enabled = false;
                            txtValue5.Enabled = false;
                            txtValue6.Enabled = false;
                            btnSave.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateDetails", "PopulateDetails", ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtGroupFlagDictionary.Enabled == false)
                return;
            long id = 0;
            try
            {
                if (!long.TryParse(txtConfigDetailId.Text, out id))
                {
                    throw new Exception(String.Format("Could not parse Config Detail Id to long: '{0}'", txtConfigDetailId.Text));
                }
                configDetailsManager.UpdateConfigDetail(id, configId, chkActive.Checked, txtValue1.Text, txtValue2.Text, txtValue3.Text, txtValue4.Text, txtValue5.Text, txtValue6.Text, objSessionInfo.LoginName);
                LoadConfigDetails(String.Empty, false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "btnSave_Click", ex.Message);
            }
        }

        protected void btnReturnToConfiguration_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {           
            lstUniversalVariables.SelectedIndex = -1;
            ResetVariableList();
        }

        protected void lstUniversalVariables_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (configId >= 0)
            {
                PopulateDetails();
            }
        }

        protected void btnFilterVariables_Click(object sender, ImageClickEventArgs e)
        {
            ResetVariableList();
            LoadConfigDetails(txtVariableFilter.Text, true);
        }

        private void ResetVariableList()
        {
            txtConfigDetailId.Text = String.Empty;
            txtGroupFlagDictionary.Text = String.Empty;
            txtDescription.Text = String.Empty;
            txtValue1.Text = String.Empty;
            txtValue2.Text = String.Empty;
            txtValue3.Text = String.Empty;
            txtValue4.Text = String.Empty;
            txtValue5.Text = String.Empty;
            txtValue6.Text = String.Empty;

            txtConfigDetailId.Enabled = false;
            txtGroupFlagDictionary.Enabled = false;
            chkActive.Enabled = false;
            txtDescription.Enabled = false;
            txtValue1.Enabled = false;
            txtValue2.Enabled = false;
            txtValue3.Enabled = false;
            txtValue4.Enabled = false;
            txtValue5.Enabled = false;
            txtValue6.Enabled = false;            
            lstUniversalVariables.SelectedIndex = -1;
            btnSave.Visible = false;
        }
    }
}