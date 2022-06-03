using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class VariableDetails : System.Web.UI.Page
    {
        #region Private Constants
        private const string CONFIG_CODE = "ConfigCode";
        private const string CONFIG_ID = "ConfigID";
        private const string VISIBLE = "Visible";
        private const string TRUE = "true";
        private const string CONFIG_CODE_ASC = "ConfigCode ASC";
        #endregion

        #region Private Variables
        SessionInfo objSessionInfo = null;
        GroupPermissionInfo objGroupPermission = null;
        ConfigDetailsManager configDetailsManager = new ConfigDetailsManager();
        Boolean groupFlag = false; 
        #endregion

        #region Methods and Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            txtVariableFilter.Text = string.Empty;
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            else
            {
                objGroupPermission = new GroupPermissionInfo();
                objGroupPermission.EDITUNIVERSAL = false;
                objSessionInfo = new SessionInfo();
                objSessionInfo.LoginName = "TEST";
            }
            if (!IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    Session["PlayerId"] = null;

                ResetVariableList();
                LoadConfigDetails(String.Empty, false);
            }
        }

        /// <summary>
        /// Loads the configuration details.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <param name="withFilter">if set to <c>true</c> [with filter].</param>
        private void LoadConfigDetails(String filter, Boolean withFilter)
        {
            DataSet dsConfigDetails = configDetailsManager.GetConfigDetailsInfo();
            DataSet dsFilter = new DataSet();

            DataTable dataTableFiltered = new DataTable();
            DataColumn dataColumn1 = new DataColumn(CONFIG_CODE, typeof(String));
            DataColumn dataColumn2 = new DataColumn(CONFIG_ID, typeof(long));
            dataTableFiltered.Columns.Add(dataColumn1);
            dataTableFiltered.Columns.Add(dataColumn2);

            foreach (DataRow row in dsConfigDetails.Tables[0].Rows)
            {
                if (row[VISIBLE].ToString().ToLower() == TRUE)
                {
                    if (withFilter && row[CONFIG_CODE].ToString().Trim().ToLower().Contains(filter.ToLower()))
                    {
                        var newRow = dataTableFiltered.NewRow();
                        newRow[CONFIG_CODE] = row[CONFIG_CODE];
                        newRow[CONFIG_ID] = row[CONFIG_ID];
                        dataTableFiltered.Rows.Add(newRow);
                    }
                    else if (!withFilter)
                    {
                        var newRow = dataTableFiltered.NewRow();
                        newRow[CONFIG_CODE] = row[CONFIG_CODE];
                        newRow[CONFIG_ID] = row[CONFIG_ID];
                        dataTableFiltered.Rows.Add(newRow);
                    }
                }
            }

            DataRow[] foundRows = dataTableFiltered.Select(null, CONFIG_CODE_ASC);

            if (foundRows.Count() > 0)
            {
                DataTable dt = foundRows.CopyToDataTable();
                dsFilter.Tables.Add(dt);

                lstUniversalVariables.DataSource = dsFilter;
                lstUniversalVariables.DataTextField = CONFIG_CODE;
                lstUniversalVariables.DataValueField = CONFIG_ID;
                lstUniversalVariables.DataBind();
            }
            else
            {
                lstUniversalVariables.Items.Clear();
            }
        }

        /// <summary>
        /// Populates the details.
        /// </summary>
        /// <exception cref="System.Exception"></exception>
        private void PopulateDetails()
        {
            try
            {
                lblErrorMsg.Text = string.Empty;
                long id = 0;
                if (!long.TryParse(lstUniversalVariables.SelectedValue, out id))
                {
                    throw new Exception(String.Format("Could not parse ConfigID: '{0}'", (String.IsNullOrEmpty(lstUniversalVariables.SelectedValue) ? String.Empty : lstUniversalVariables.SelectedValue)));
                }
                DataSet dsConfigDetails = configDetailsManager.GetConfigDetailsInfo(id);
                Boolean detailsAvailable = false;

                foreach (DataRow row in dsConfigDetails.Tables[1].Rows)
                {
                    if (row["ConfigId"].ToString() == id.ToString())
                    {
                        detailsAvailable = true;
                        break;
                    }
                }

                btnGotoConfigurationDetail.Visible = detailsAvailable;

                txtVariableId.Text = dsConfigDetails.Tables[0].Rows[0][CONFIG_ID].ToString();
                txtCode.Text = dsConfigDetails.Tables[0].Rows[0][CONFIG_CODE].ToString();
                txtDescription.Text = dsConfigDetails.Tables[0].Rows[0]["ConfigDescription"].ToString();
                txtGroupFlagDictionary.Text = dsConfigDetails.Tables[0].Rows[0]["GroupDictionary"].ToString();
                txtValue1.Text = dsConfigDetails.Tables[0].Rows[0]["ConfigValue1"].ToString();
                txtValue2.Text = dsConfigDetails.Tables[0].Rows[0]["ConfigValue2"].ToString();

                Session["configScreenConfigId"] = txtVariableId.Text;

                // Check to see if it is editable
                if (dsConfigDetails.Tables[0].Rows[0]["Editable"].ToString() == "False")
                {
                    txtVariableId.Enabled = false;
                    txtCode.Enabled = false;
                    txtDescription.Enabled = false;
                    txtGroupFlagDictionary.Enabled = false;
                    txtValue1.Enabled = false;
                    txtValue2.Enabled = false;
                    btnSave.Visible = false;
                }
                else
                {
                    txtVariableId.Enabled = false;
                    txtCode.Enabled = true;
                    txtDescription.Enabled = true;
                    txtGroupFlagDictionary.Enabled = true;
                    txtValue1.Enabled = true;
                    txtValue2.Enabled = true;
                    btnSave.Visible = objGroupPermission.EDITUNIVERSAL;
                }
                if (dsConfigDetails.Tables[0].Rows[0]["GroupFlag"] != null)
                    groupFlag = (dsConfigDetails.Tables[0].Rows[0]["GroupFlag"].ToString() == "True");
                else
                    groupFlag = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PopulateDetails", "PopulateDetails", ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstUniversalVariables control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstUniversalVariables_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Populate details screen
            PopulateDetails();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstUniversalVariables.SelectedIndex = -1;
            ResetVariableList();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCode.Enabled == false)
                return;

            long configId = 0;
            if (!long.TryParse(txtVariableId.Text, out configId))
            {
                return;
            }
            configDetailsManager.UpdateConfig(configId, txtCode.Text, txtDescription.Text, txtValue1.Text, txtValue2.Text, groupFlag, txtGroupFlagDictionary.Text, objSessionInfo.LoginName);
            LoadConfigDetails(String.Empty, false);
            lblErrorMsg.Text = "Universal variable updated successfully.";
            lblErrorMsg.ForeColor = System.Drawing.Color.Green;
        }

        /// <summary>
        /// Resets the variable list.
        /// </summary>
        private void ResetVariableList()
        {
            txtVariableId.Text = String.Empty;
            txtCode.Text = String.Empty;
            txtDescription.Text = String.Empty;
            txtGroupFlagDictionary.Text = String.Empty;
            txtValue1.Text = String.Empty;
            txtValue2.Text = String.Empty;

            txtVariableId.Enabled = false;
            txtCode.Enabled = false;
            txtDescription.Enabled = false;
            txtGroupFlagDictionary.Enabled = false;
            txtValue1.Enabled = false;
            txtValue2.Enabled = false;

            lstUniversalVariables.SelectedIndex = -1;
            lblErrorMsg.Text = string.Empty;

            btnGotoConfigurationDetail.Visible = false;

            btnSave.Visible = false;
        }

        /// <summary>
        /// Handles the Click event of the btnFilterVariables control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnFilterVariables_Click(object sender, ImageClickEventArgs e)
        {
            ResetVariableList();
            LoadConfigDetails(txtVariableFilter.Text, true);
        }
        #endregion
    }
}