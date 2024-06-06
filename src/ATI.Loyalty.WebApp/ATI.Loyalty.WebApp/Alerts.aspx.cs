using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class Alerts : BasePage
    {
        DataSet dsErrorLogDetails = new DataSet();
        SessionInfo objSessionInfo;
        GroupPermissionInfo groupPermission = null;

        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.ValidatePageOnInitialization("VIEWALERTS", "VIEW ALERTS", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                    ddlpAcitve.EditorControl.DataSource = ActiveDeactive();
                }
                BindErrorLogDetails();
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        public void BindErrorLogDetails()
        {
            dsErrorLogDetails.Clear();
            try
            {
                dsErrorLogDetails = ErrorLoggerDAL.GetErrorLogDetails();
                if (dsErrorLogDetails != null)
                {
                    if (dsErrorLogDetails.Tables.Count > 0)
                    {
                        dsErrorLogDetails.Tables[0].PrimaryKey = new DataColumn[] { dsErrorLogDetails.Tables[0].Columns["ErrorLogID"] };

                        if (dsErrorLogDetails.Tables[0].Rows.Count > 0)
                        {
                            wdgCompDetails.DataSource = dsErrorLogDetails;
                            wdgCompDetails.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindErrorLogDetails", "Alerts", ex.Message);
            }
        }

        private DataTable ActiveDeactive()
        {
            DataTable Active = new DataTable("Active");
            Active.Columns.Add("Value", System.Type.GetType("System.Boolean"));
            Active.Columns.Add("Text", System.Type.GetType("System.String"));
            Active.Rows.Add(CreateDataRow(Active, true, "True"));
            Active.Rows.Add(CreateDataRow(Active, false, "False"));
            return Active;
        }

        private DataRow CreateDataRow(DataTable dtData, Boolean bCode, string strText)
        {
            DataRow DataRow = dtData.NewRow();
            DataRow["Value"] = bCode;
            DataRow["Text"] = strText;
            return DataRow;
        }

        protected void wdgCompDetails_RowUpdating(object sender, RowUpdatingEventArgs e)
        {
            try
            {
                ErrorLoggerDAL.ErrorLogUpdate(Convert.ToInt64(e.Values["ErrorLogID"]), Convert.ToBoolean(e.Values["Cleared"]));
                BindErrorLogDetails();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("wdgCompDetails_RowUpdating", "Alerts", ex.Message);
            }
        }

        protected void wdgAlertDetails_RowUpdating(object sender, RowUpdatingEventArgs e)
        {
            try
            {
                ErrorLoggerDAL.ErrorLogUpdate(Convert.ToInt64(e.Values["ErrorLogID"]), Convert.ToBoolean(e.Values["Cleared"]));
                BindErrorLogDetails();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("wdgCompDetails_RowUpdating", "Alerts", ex.Message);
            }

        }

    }
}
