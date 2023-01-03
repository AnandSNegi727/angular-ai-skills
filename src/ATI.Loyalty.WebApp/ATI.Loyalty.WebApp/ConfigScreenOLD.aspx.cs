using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Business;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.BUSINESS;


namespace ATI.Loyalty.WebApp
{
    public partial class ConfigScreen : System.Web.UI.Page
    {
        #region PUBLIC DECLARATION

        GroupPermissionInfo objGroupPermission;

        #endregion

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            whgrdVariables.Bands[0].RowUpdating += new RowUpdatingHandler(whgrdVariables_RowUpdating);
            whgrdVariables.Bands[0].RowAdding += new RowAddingHandler(whgrdVariables_RowAdding);
            whgrdVariables.Bands[0].RowsDeleting += new RowDeletingHandler(whgrdVariables_RowDeleting);
        }
      
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                BindDataGrid();
                ddlpAcitve.EditorControl.DataSource = ActiveDeactive();
                ddlpGropFlag.EditorControl.DataSource = ActiveDeactive();
                //BindConfigID();
                setPermissions();
                whgrdVariables.InitializeRow += new InitializeRowEventHandler(whgrdVariables_InitializeRow);

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Config.Variable Details", ex.Message);
            }
        }


        #region Events
        protected void whgrdVariables_RowAdding(object sender, RowAddingEventArgs e)
        {
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                var container = (ContainerGrid)sender;

                switch (container.Level)
                {
                    case 1: e.Values["TopID"] = container.ParentRow.DataKey[0];
                        break;
                    case 2:
                        e.Values["MiddleID"] = container.ParentRow.DataKey[0];
                        break;

                }
                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    if (string.IsNullOrEmpty(Convert.ToString(e.Values["GroupFlag"])))
                        e.Values["GroupFlag"] = false;

                    objConfigDetailsManager.InsertConfig(Convert.ToString(e.Values["ConfigCode"]), Convert.ToString(e.Values["ConfigDescription"]), Convert.ToString(e.Values["ConfigValue1"]), Convert.ToString(e.Values["ConfigValue2"]), Convert.ToBoolean(e.Values["GroupFlag"]), Convert.ToString(e.Values["GroupDictionary"]), strUserName);
                    BindDataGrid();
                }
                if (cgContainer.Level == 1)
                {
                    bool bActiveFlag;
                    if (Convert.ToString(e.Values["ActiveFlag"]) == "True")
                        bActiveFlag = true;
                    else
                        bActiveFlag = false;
                    objConfigDetailsManager.InsertConfigDetail(Convert.ToInt64(e.Values["TopID"]), bActiveFlag, Convert.ToString(e.Values["ConfigDetailValue1"]), Convert.ToString(e.Values["ConfigDetailValue2"]), Convert.ToString(e.Values["ConfigDetailValue3"]), Convert.ToString(e.Values["ConfigDetailValue4"]), Convert.ToString(e.Values["ConfigDetailValue5"]), Convert.ToString(e.Values["ConfigDetailValue6"]), strUserName, strUserName);
                    BindDataGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whgrdVariables_RowAdding", "Config.Variable Details", ex.Message);
            }
        }
        protected void whgrdVariables_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            try
            {
                ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {

                    ContainerGridRecord pcgRow = cgContainer.Rows[e.Row.Index];
                    HiddenField hdnDummy = pcgRow.Items[7].FindControl("hdnParent") as HiddenField;
                    objConfigDetailsManager.DeleteConfig(Convert.ToInt64(hdnDummy.Value));
                    BindDataGrid();

                }
                if (cgContainer.Level == 1)
                {
                    ContainerGridRecord pcgRow = cgContainer.Rows[e.Row.Index];
                    HiddenField hdnDummyChild = pcgRow.Items[8].FindControl("hdnChild") as HiddenField;
                    objConfigDetailsManager.DeleteConfigDetail(Convert.ToInt64(hdnDummyChild.Value));
                    BindDataGrid();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whgrdVariables_RowDeleting", "Config.Variable Details", ex.Message);
            }
        }
        protected void whgrdVariables_RowUpdating(object sender, RowUpdatingEventArgs e)
        {
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                var container = (ContainerGrid)sender;

                switch (container.Level)
                {
                    case 1: e.Values["TopID"] = container.ParentRow.DataKey[0];
                        break;
                    case 2:
                        e.Values["MiddleID"] = container.ParentRow.DataKey[0];
                        break;

                }
                ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                ContainerGrid cgContainer = (ContainerGrid)sender;
               
                if (cgContainer.Level == 0)
                {
                     HiddenField hdnEditable = e.Row.Items[8].FindControl("hdnEditable") as HiddenField; 
                if(hdnEditable.Value == "True")
                {
                    objConfigDetailsManager.UpdateConfig(Convert.ToInt64(e.Values["ConfigID"]), Convert.ToString(e.Values["ConfigCode"]), Convert.ToString(e.Values["ConfigDescription"]), Convert.ToString(e.Values["ConfigValue1"]), Convert.ToString(e.Values["ConfigValue2"]), Convert.ToBoolean(e.Values["GroupFlag"]), Convert.ToString(e.Values["GroupDictionary"]), strUserName);
                    BindDataGrid();
                }
                }
                if (cgContainer.Level == 1)
                {
                    bool bActiveFlag;
                    if (Convert.ToString(e.Values["ActiveFlag"]) == "True")
                        bActiveFlag = true;
                    else
                        bActiveFlag = false;
                    objConfigDetailsManager.UpdateConfigDetail(Convert.ToInt64(e.Values["ConfigDetailId"]), Convert.ToInt64(e.Values["TopID"]), bActiveFlag, Convert.ToString(e.Values["ConfigDetailValue1"]), Convert.ToString(e.Values["ConfigDetailValue2"]), Convert.ToString(e.Values["ConfigDetailValue3"]), Convert.ToString(e.Values["ConfigDetailValue4"]), Convert.ToString(e.Values["ConfigDetailValue5"]), Convert.ToString(e.Values["ConfigDetailValue6"]), strUserName);
                    BindDataGrid();
                }
            }
            catch (Exception ex)
            {

                ErrorLoggerDAL.ErrorLog("whgrdVariables_RowUpdating", "Config.Variable Details", ex.Message);
            }
        }
        #endregion



        #region UserDefine Function

        private DataTable ActiveDeactive()
        {
            DataTable Active = new DataTable("Active");

            Active.Columns.Add("Value", System.Type.GetType("System.Boolean"));
            Active.Columns.Add("Text", System.Type.GetType("System.String"));
            Active.Rows.Add(CreateDataRow(Active, true, "Active"));
            Active.Rows.Add(CreateDataRow(Active, false, "Inactive"));
            return Active;
        }

        private DataRow CreateDataRow(DataTable dtData, Boolean bCode, string strText)
        {
            DataRow DataRow = dtData.NewRow();
            DataRow["Value"] = bCode;
            DataRow["Text"] = strText;
            return DataRow;
        }
        #endregion

        private void BindDataGrid()
        {
            try
            {
                DataSet dsConfigDetails = new DataSet();
                ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                dsConfigDetails = objConfigDetailsManager.GetConfigDetailsInfo();
                DataRelation dRelation = new DataRelation("ConfigID", dsConfigDetails.Tables[0].Columns["ConfigID"], dsConfigDetails.Tables[1].Columns["ConfigId"]);
                dsConfigDetails.Relations.Add(dRelation);
                dsConfigDetails.Tables[0].PrimaryKey = new DataColumn[] { dsConfigDetails.Tables[0].Columns["ConfigID"] };

                if (dsConfigDetails.Tables[0].Rows.Count > 0)
                {
                    whgrdVariables.DataSource = dsConfigDetails;
                    whgrdVariables.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "Config.Variable Details", ex.Message);

            }
        }

      

        //private void BindConfigID()
        //{
        //    try
        //    {
        //        DataSet dsConfigId = new DataSet();
        //        ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
        //        dsConfigId = objConfigDetailsManager.GetConfigID();
        //        if (dsConfigId.Tables[0].Rows.Count > 0)
        //        {
        //            ddlpConfigID.EditorControl.ClearSelection();
        //            ddlpConfigID.EditorControl.DataSource = dsConfigId.Tables[0];
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}

        #region SET PERMISSIONS

        private void setPermissions()
        {
            if (!objGroupPermission.EDITUNIVERSAL)
            {
                whgrdVariables.GridView.Behaviors.EditingCore.Behaviors.CellEditing.Enabled = false;
            }
            if (!objGroupPermission.ADDUNIVERSAL)
            {
                whgrdVariables.GridView.Behaviors.EditingCore.Behaviors.RowAdding.Enabled = false;
            }
            if (!objGroupPermission.DELETEUNIVERSAL)
            {
                whgrdVariables.GridView.Columns["EditItem"].Hidden = true;
            }
           
        }

        #endregion

        #region WHGRDVARIABLES _INITIALIZEBAND

        protected void whgrdVariables_InitializeBand(object sender, BandEventArgs e)
        {
            if (e.Band.Key == "ConfigDetailId")
            {
                if (!objGroupPermission.EDITUNIVERSAL)
                {
                    e.Band.Behaviors.EditingCore.Behaviors.CellEditing.Enabled = false;
                }
                if (!objGroupPermission.ADDUNIVERSAL)
                {
                    e.Band.Behaviors.EditingCore.Behaviors.RowAdding.Enabled = false;
                }
                if (!objGroupPermission.DELETEUNIVERSAL)
                {
                    e.Band.Columns["EditChild"].Hidden = true;
                }
            }
        }

        #endregion

        protected void whgrdVariables_RowIslandDataBinding(object sender, RowIslandEventArgs e)
        {
           
        }

        protected void whgrdVariables_RowIslandDataBound(object sender, RowIslandEventArgs e)
        {

            //e.RowIsland.Visible  = false;
            
        }

        protected void whgrdVariables_InitializeRow(object sender, RowEventArgs e)
        {
            try
            {
                GridRecord oRecord = e.Row;
                HiddenField hdnEditable = oRecord.Items[8].FindControl("hdnEditable") as HiddenField;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whgrdVariables_InitializeRow", "ConfigScreen", ex.Message);
            }
           // if (hdnEditable.Value == "NO")
            //{
               
            //}

        }

        protected void whgrdVariables_CellSelectionChanged(object sender, SelectedCellEventArgs e)
        {

        }

        protected void whgrdVariables_RowIslandsPopulating(object sender, ContainerRowCancelEventArgs e)
        {
             ContainerGrid cgContainer = (ContainerGrid)sender;

             if (cgContainer.Level == 0)
             {
                 GridRecord oRecord = e.Row;
                 HiddenField hdnEditable = oRecord.Items[8].FindControl("hdnEditable") as HiddenField;
                 if (hdnEditable.Value == "NO")
                 {
                     whgrdVariables.Behaviors.EditingCore.Behaviors.CreateBehavior<CellEditing>();
                 }
             }
            
        }

    }


}
