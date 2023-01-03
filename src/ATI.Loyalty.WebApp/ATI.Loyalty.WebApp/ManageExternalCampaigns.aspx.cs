using System;
using System.Linq;
using System.Web.UI;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Business;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageExternalCampaigns : System.Web.UI.Page
    {
        SessionInfo _objGetSessionInfo;
        readonly ManageExternalCampaignDAL _dal = new ManageExternalCampaignDAL();
        private const string DEFAULT_PROP = "DefaultProp";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";

        #region Load Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objGetSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                if (!IsPostBack)
                {
                    //If user doesn't have the view rights notifies the user and hides girds and buttons
                    if (!CheckPermission("ECMGMTVIEW"))
                    {
                        string Msg = "User does not have permissions to use this function";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Manage Host Program", "PumaMessage('" + Msg + "', 'Manage Host Program');", true);
                        btnHistory.Visible = btnHistory.Enabled = false;
                        btnImport.Visible = btnImport.Enabled = false;
                        btnCheckForUpdates.Visible = btnCheckForUpdates.Enabled = false;
                        btnCancel.Visible = btnCancel.Enabled = false;
                        btnImportAll.Visible = btnImportAll.Enabled = false;
                        divHistory.Visible = divImport.Visible = false;
                    }
                    else
                    {
                        //create the grid, dedfaul as import
                        MakeImportVisible(true);
                        //if the user doesn't have the edit permission hides and disables edit buttons
                        if (!CheckPermission("ECMGMTEDIT"))
                        {
                            btnCheckForUpdates.Visible = btnCheckForUpdates.Enabled = false;
                            btnImportAll.Visible = btnImportAll.Enabled = false;
                            btnCancel.Visible = btnCancel.Enabled = false;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageExternalCampaigns", "Page_Load", ex.Message);
            }

        }
        #endregion

        #region Check Permissions
        /// <summary>
        /// Check for permissions
        /// </summary>
        /// <param name="permission"></param>
        /// <returns></returns>
        private bool CheckPermission(string permission)
        {
            bool hasPermission = false;
            if (base.Session[GROUP_PERMISSIONS] != null)
            {
                var objGroupPermission = (GroupPermissionInfo)base.Session[GROUP_PERMISSIONS];
                switch (permission.ToUpper())
                {
                    case "ECMGMTVIEW":
                        if (objGroupPermission.ECMGMTVIEW)
                            hasPermission = true;
                        break;
                    case "ECMGMTEDIT":
                        if (objGroupPermission.ECMGMTEDIT)
                            hasPermission = true;
                        break;
                    case "CAMPAIGNACTIVATE":
                        if (objGroupPermission.CAMPAIGNACTIVATE)
                            hasPermission = true;
                        break;
                    case "CAMPAIGNAPPROVE":
                        if (objGroupPermission.CAMPAIGNAPPROVE)
                            hasPermission = true;
                        break;
                    default:
                        hasPermission = false;
                        break;
                }
            }
            return hasPermission;
        }
        #endregion

        #region Button Event

        /// <summary>
        /// Display the Import Grid and buttons
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnImport_Click(object sender, EventArgs e)
        {
            lblNoUpdates.Text = string.Empty;
            MakeImportVisible(true);
        }

        /// <summary>
        /// Displays the history grid and buttons
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnHistory_Click(object sender, EventArgs e)
        {
            lblNoUpdates.Text = string.Empty;
            MakeImportVisible(false);
        }

        /// <summary>
        /// If no updates, need to display no updates available (lblNoUpdates)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCheckForUpdates_Click(object sender, EventArgs e)
        {
            MakeImportVisible(true);
            if (wgeImport.Rows.Count == 0)
                lblNoUpdates.Text = "No Updates Available.";
            else
                lblNoUpdates.Text = string.Empty;
        }

        //NOT COMPLETE. Need Import SQL SP
        protected void btnImportAll_Click(object sender, EventArgs e)
        {
            lblNoUpdates.Text = string.Empty;
            string message = "No campaign available to import.";
            try
            {
                //ScriptManager.RegisterStartupScript(Page, GetType(), "ShowProgress", "ShowProgress();", true);
                //var ds = (DataSet)wgeImport.DataSource;
                DataSet ds = _dal.Get_ImportList();
                var records = ds.Tables[0].AsEnumerable().Where(rec => Convert.ToString(rec.Field<String>("Status")) == "Push Approved").ToList();
                foreach (DataRow rec in records)
                {
                    message = ProcessImport(Convert.ToString(rec.Field<string>("Code")));
                }
                //ScriptManager.RegisterStartupScript(Page, GetType(), "HideProgress", "HideProgress();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageExternalCampaigns", "btnImportAll_Click", ex.Message);
                message = "Something went wrong. Please try again.";
            }
            MakeImportVisible(true);
            ScriptManager.RegisterStartupScript(Page, GetType(), "External Campaign Import", "PumaMessage('" + message + "', 'External Campaign Import');", true);
        }

        //NOT COMPLETE. I didn't find the requiments for the cancel button
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lblNoUpdates.Text = string.Empty;
            //Need guideance on what the Cancel Button does
        }
        #endregion

        #region Grid Filtering
        /// <summary>
        /// Import Grid when grid filtering is clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void wgeImport_DataFiltering(object sender, EventArgs e)
        {
            BuildImportList();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void wgeImport_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BuildImportList();
            //updPnlCampaign.Update();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void wgeHistory_PageIndexChanged(object sender, PagingEventArgs e)
        {
            BuildHistoryList();
            //Page_Load(null, null);
            //updPnlCampaign.Update();           
        }


        /// <summary>
        /// History Grid when grid filtering is clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void wgeHistory_DataFiltering(object sender, EventArgs e)
        {
            BuildHistoryList();
        }
        #endregion

        /// <summary>
        /// Import Campaigns
        /// </summary>
        /// <param name="campaignId"></param>
        private string ProcessImport(string campaignId)
        {
            var message = "Failed to import one or more campaign.";
            long? propertyID = null;

            if (Session[DEFAULT_PROP] != null)
                propertyID = Convert.ToInt64(Session[DEFAULT_PROP]);

            if (_dal.CampaignImportExecute(campaignId, _objGetSessionInfo.LoginName, propertyID))
            {
                message = "External campaign imported successfully";
            }
            return message;
        }

        /// <summary>
        /// Changes between the Import and History Table, Tab Buttons
        /// if makeVis is true then the Import Table is displayed, if false History Table is displayed
        /// </summary>
        /// <param name="makeVis"></param>
        private void MakeImportVisible(bool makeVis)
        {
            try
            {
                divImport.Visible = makeVis;
                divHistory.Visible = !makeVis;
                if (makeVis)
                {
                    BuildImportList();
                    btnImport.AddCssClass("btn-info");
                    btnImport.RemoveCssClass("btn-outline-info");

                    btnHistory.RemoveCssClass("btn-info");
                    btnHistory.AddCssClass("btn-outline-info");
                }
                else
                {
                    BuildHistoryList();
                    btnHistory.AddCssClass("btn-info");
                    btnHistory.RemoveCssClass("btn-outline-info");

                    btnImport.AddCssClass("btn-outline-info");
                    btnImport.RemoveCssClass("btn-info");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageExternalCampaigns", "MakeImportVisible", ex.Message);
            }
        }

        /// <summary>
        /// Get the list of campaigns to be import
        /// </summary>
        private void BuildImportList()
        {
            try
            {
                DataSet ds = _dal.Get_ImportList();
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    dt.PrimaryKey = new DataColumn[] { dt.Columns["Code"] };

                    wgeImport.DataSource = dt;
                    wgeImport.DataBind();
                    wgeImport.DataKeyFields = "Code,Status";
                }
                else
                {
                    this.ResetImportGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageExternalCampaigns", "buildHistoryList", ex.Message);
                this.ResetImportGrid();
            }
        }

        /// <summary>
        /// Get the list of campaigns already import, History
        /// </summary>
        private void BuildHistoryList()
        {
            try
            {
                DataSet ds = _dal.Get_HistoryList();
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    dt.PrimaryKey = new DataColumn[] { dt.Columns["campaignID"] };

                    // wgeHistory.ClearDataSource();

                    wgeHistory.DataSource = dt;
                    wgeHistory.DataBind();
                    wgeHistory.DataKeyFields = "campaignID";
                }
                else
                {
                    this.ResetHistoryGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageExternalCampaigns", "buildHistoryList", ex.Message);
                this.ResetHistoryGrid();
            }
        }

        /// <summary>
        /// Resets the import grid.
        /// </summary>
        private void ResetImportGrid()
        {
            wgeImport.DataSource = new DataTable();
            wgeImport.DataBind();
        }


        /// <summary>
        /// Resets the history grid.
        /// </summary>
        private void ResetHistoryGrid()
        {
            wgeHistory.DataSource = new DataTable();
            wgeHistory.DataBind();
        }

        //NOT COMPLETE Requiement For 3.1.3 Page 7 
        //Displays Imcomplete PopUp 
        //Needs SQL SP for checking missing items
        protected void wgeHistory_Click(object sender, SelectedRowEventArgs e)
        {
            try
            {
                long campaignId = Convert.ToInt64(wgeHistory.Behaviors.Selection.SelectedRows[0].DataKey[0]);

                string stat = this.wgeHistory.Behaviors.Selection.SelectedRows[0].Items[8].Text;

                if (stat.ToUpper().Contains("INCOMPLETE"))
                {
                    lblcampaignName.Text = this.wgeHistory.Behaviors.Selection.SelectedRows[0].Items[1].Text;
                    lblStartDate.Text = this.wgeHistory.Behaviors.Selection.SelectedRows[0].Items[4].Text;
                    lblCampaignCode.Text = this.wgeHistory.Behaviors.Selection.SelectedRows[0].Items[2].Text;
                    lblEndDate.Text = wgeHistory.Behaviors.Selection.SelectedRows[0].Items[5].Text;
                    lblProperty.Text = this.wgeHistory.Behaviors.Selection.SelectedRows[0].Items[3].Text;
                    lblLastUpdate.Text = this.wgeHistory.Behaviors.Selection.SelectedRows[0].Items[7].Text;
                    lblPullType.Text = this.wgeHistory.Behaviors.Selection.SelectedRows[0].Items[6].Text;
                    lblStatus.Text = this.wgeHistory.Behaviors.Selection.SelectedRows[0].Items[8].Text; ;
                    string errorMessages = _dal.GetIncompleteMessage(campaignId);
                    if (errorMessages != "")
                    {
                        errorMessages = errorMessages.TrimEnd(';');
                        dlMessingField.DataSource = errorMessages.Split(';').ToList();
                        dlMessingField.DataBind();
                    }
                    //updPnlPrizeCriteria.Update();
                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "showPopUp", "mecShowPopUp(); ", true);
                    ScriptManager.RegisterStartupScript(updPnlCampaign, this.GetType(), "MyAction", "mecShowPopUp();", true);

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageExternalCampaigns", "wgeHistory_Click", ex.Message);
            }
        }

        protected void btnImportOne_Click(object sender, EventArgs e)
        {
            lblNoUpdates.Text = string.Empty;
            string Msg = "Please select a row to import.";
            try
            {
                if (wgeImport.Rows.Count > 0 && wgeImport.Behaviors.Selection.SelectedRows.Count > 0)
                {
                    string campaignId = Convert.ToString(wgeImport.Behaviors.Selection.SelectedRows[0].DataKey[0]);
                    if (wgeImport.Behaviors.Selection.SelectedRows[0].Items[7].Text == "Push Approved")
                    {
                        Msg = ProcessImport(campaignId);
                        if (Msg.Contains("Failed"))
                            Msg = "Failed to import.";
                        else
                        {
                            Msg = string.Format("{0} campaign has been imported successfully.", wgeImport.Behaviors.Selection.SelectedRows[0].Items[0].Text);
                        }
                    }
                    else
                    {
                        Msg = "Status is not Approved.";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageExternalCampaigns", "btnImportOne_Click", ex.Message);
                Msg = "Something went worng please try again.";
            }
            wgeImport.ClearDataSource();
            MakeImportVisible(true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Alert", "PumaMessage('" + Msg + "', 'External Campaign Import');", true);
        }

        protected void wgeHistory_InitializeRow(object sender, RowEventArgs e)
        {
            if (Convert.ToString(e.Row.Items[wgeHistory.Columns.FromKey("status").Index].Value) == "Incomplete" || Convert.ToString(e.Row.Items[wgeHistory.Columns.FromKey("status").Index].Value) == "Blocked")
            {
                e.Row.Items[wgeHistory.Columns.FromKey("status").Index].CssClass = "ChangeStatueColorRed";
            }
            else
            {
                e.Row.Items[wgeHistory.Columns.FromKey("status").Index].CssClass = "ChangeStatueColorBlack";
            }
        }
    }
}