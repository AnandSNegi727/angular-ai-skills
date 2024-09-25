using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class PropertyDetail : BasePage
    {
        SessionInfo objSessionInfo = null;
        GroupPermissionInfo groupPermission = null;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            whgrdProperty.Bands[0].RowAdding += new RowAddingHandler(whgrdProperty_RowAdding);
            whgrdProperty.Bands[0].RowUpdating += new RowUpdatingHandler(whgrdProperty_RowUpdating);
            whgrdProperty.Bands[0].RowsDeleting += new RowDeletingHandler(whgrdProperty_RowDeleting);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    Session["PlayerId"] = null;
            }

            if (this.ValidatePageOnInitialization("VIEWPROPCONFIG", "PROPERTY DETAILS", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                BindDataGrid();

                ddlpAcitve.EditorControl.DataSource = ActiveDeactive();
                ddlpGropFlag.EditorControl.DataSource = ActiveDeactive();
                BindPropertyID();
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #region Events
        protected void whgrdProperty_RowAdding(object sender, RowAddingEventArgs e)
        {
            try
            {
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
                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                    if (string.IsNullOrEmpty(Convert.ToString(e.Values["GroupFlag"])))
                        e.Values["GroupFlag"] = false;
                    objConfigDetailsManager.InsertConfig(Convert.ToString(e.Values["ConfigCode"]), Convert.ToString(e.Values["ConfigDescription"]), Convert.ToString(e.Values["ConfigValue1"]), Convert.ToString(e.Values["ConfigValue2"]), Convert.ToBoolean(e.Values["GroupFlag"]), Convert.ToString(e.Values["GroupDictionary"]), strUserName);
                    BindDataGrid();

                }
                if (cgContainer.Level == 1)
                {
                    bool bActiveFlag;
                    if (string.IsNullOrEmpty(Convert.ToString(e.Values["ActiveFlag"])))
                        bActiveFlag = false;
                    else
                    {
                        if (Convert.ToString(e.Values["ActiveFlag"]) == "True")
                            bActiveFlag = true;
                        else
                            bActiveFlag = false;
                    }
                    PropertyDetailManager objPropertyDetailManager = new PropertyDetailManager();
                    objPropertyDetailManager.InsertPropertyDetail(Convert.ToInt64(e.Values["TopID"]), Convert.ToInt64(e.Values["PropertyID"]), bActiveFlag, Convert.ToString(e.Values["ConfigValue1"]), Convert.ToString(e.Values["ConfigValue2"]), Convert.ToString(e.Values["ConfigValue3"]), Convert.ToString(e.Values["ConfigValue4"]), Convert.ToString(e.Values["ConfigValue5"]), Convert.ToString(e.Values["ConfigValue6"]), strUserName, strUserName);
                    BindDataGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whgrdProperty_RowAdding", "Property Variables", ex.Message);
            }
        }
        protected void whgrdProperty_RowUpdating(object sender, RowUpdatingEventArgs e)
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
                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                    objConfigDetailsManager.UpdateConfig(Convert.ToInt64(e.Values["ConfigID"]), Convert.ToString(e.Values["ConfigCode"]), Convert.ToString(e.Values["ConfigDescription"]), Convert.ToString(e.Values["ConfigValue1"]), Convert.ToString(e.Values["ConfigValue2"]), Convert.ToBoolean(e.Values["GroupFlag"]), Convert.ToString(e.Values["GroupDictionary"]), strUserName);
                    BindDataGrid();
                }
                if (cgContainer.Level == 1)
                {
                    bool bActiveFlag;
                    if (Convert.ToString(e.Values["ActiveFlag"]) == "True")
                        bActiveFlag = true;
                    else
                        bActiveFlag = false;
                    PropertyDetailManager objPropertyDetailManager = new PropertyDetailManager();
                    objPropertyDetailManager.UpdatePropertyDetail(Convert.ToInt64(e.Values["ConfigPropDetailID"]), Convert.ToInt64(e.Values["TopID"]), Convert.ToInt64(e.Values["PropertyID"]), bActiveFlag, Convert.ToString(e.Values["ConfigValue1"]), Convert.ToString(e.Values["ConfigValue2"]), Convert.ToString(e.Values["ConfigValue3"]), Convert.ToString(e.Values["ConfigValue4"]), Convert.ToString(e.Values["ConfigValue5"]), Convert.ToString(e.Values["ConfigValue6"]), strUserName);
                    BindDataGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whgrdProperty_RowUpdating", "Property Variables", ex.Message);

            }
        }
        protected void whgrdProperty_RowDeleting(object sender, RowDeletingEventArgs e)
        {
            try
            {

                ContainerGrid cgContainer = (ContainerGrid)sender;
                if (cgContainer.Level == 0)
                {
                    ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                    ContainerGridRecord pcgRow = cgContainer.Rows[e.Row.Index];
                    HiddenField hdnDummy = pcgRow.Items[7].FindControl("hdnParent") as HiddenField;
                    objConfigDetailsManager.DeleteConfig(Convert.ToInt64(hdnDummy.Value));
                    BindDataGrid();

                }
                if (cgContainer.Level == 1)
                {
                    ContainerGridRecord pcgRow = cgContainer.Rows[e.Row.Index];
                    HiddenField hdnDummyChild = pcgRow.Items[9].FindControl("hdnChild") as HiddenField;
                    PropertyDetailManager objPropertyDetailManager = new PropertyDetailManager();
                    objPropertyDetailManager.DeleteConfigDetail(Convert.ToInt64(hdnDummyChild.Value));
                    BindDataGrid();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whgrdProperty_RowDeleting", "Property Variables", ex.Message);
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

        private void BindDataGrid()
        {
            try
            {
                DataSet dsConfigDetails = new DataSet();
                PropertyDetailManager objPropertyDetailManager = new PropertyDetailManager();
                dsConfigDetails = objPropertyDetailManager.GetConfigPropertyDetailsInfo();
                DataRelation dRelation = new DataRelation("ConfigID", dsConfigDetails.Tables[0].Columns["ConfigID"], dsConfigDetails.Tables[1].Columns["ConfigID"]);
                dsConfigDetails.Relations.Add(dRelation);
                dsConfigDetails.Tables[0].PrimaryKey = new DataColumn[] { dsConfigDetails.Tables[0].Columns["ConfigID"] };

                if (dsConfigDetails.Tables[0].Rows.Count > 0)
                {
                    /*Removed "GatewaySSLPassword" and "DAP_ENCRYPTION_KEY" variable from Property Details screen.
                     BUG 687935, A defect will be raised and other keys will also be removed that are marked as visible false
                    Then below hardcoded keys will be remeoved from here and will be controlled by isvisble column of DB.
                     */

                    var query = dsConfigDetails.Tables[0].AsEnumerable().Where(r => r.Field<string>("ConfigCode") == "GatewaySSLPassword"
                    || r.Field<string>("ConfigCode") == "DAP_ENCRYPTION_KEY");

                    foreach (var row in query.ToList())
                        row.Delete();

                    whgrdProperty.DataSource = dsConfigDetails;
                    whgrdProperty.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "Property Variables", ex.Message);

            }
        }
        private void BindPropertyID()
        {
            try
            {
                DataSet dsPropertyId = new DataSet();
                PropertyDetailManager objPropertyDetailManager = new PropertyDetailManager();
                dsPropertyId = objPropertyDetailManager.GetPropertyID();
                if (dsPropertyId.Tables[0].Rows.Count > 0)
                {
                    ddlpConfigPropertyID.EditorControl.ClearSelection();
                    ddlpConfigPropertyID.EditorControl.DataSource = dsPropertyId.Tables[0];
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPropertyID", "Property Variables", ex.Message);
            }
        }
        #endregion


    }
}
