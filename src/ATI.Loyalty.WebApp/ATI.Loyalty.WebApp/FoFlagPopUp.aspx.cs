using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Data;
using System.Reflection;
using System.Web.UI;
using ATI.Loyalty.WebApp.Resources;
using System.Drawing;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Linq;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class FoFlagPopUp : BasePage
    {
        #region Variable Declarations
        long playerId = 0;
        long _propertyID = 0;
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        PropertyDAPPlanDAL objPropDapdal = new PropertyDAPPlanDAL();
        DataSet dsProp86 = new DataSet();
        IExclusionManager _exclusionManager;
        bool isDap = false, isDeceased = false, isMergeVictim = false, isArchived = false;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                var _propertyDAL = new PropertyDAL();
                var lstPropertyPlayerFlagInfo = _propertyDAL.GetAllPlayerRelatedProperties(playerId, PlayerFlagType.Frozen.GetDescription());
                grdProperties.DataSource = lstPropertyPlayerFlagInfo;
                grdProperties.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void Initialize()
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermissionInfo = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session["PlayerId"] != null)
            {
                playerId = Convert.ToInt64(Session["PlayerId"].ToString());
            }
            if (Session["DefaultProp"] != null)
            {
                _propertyID = Convert.ToInt64(Session["DefaultProp"]);
            }
        }

        protected void grdProperties_RowDataBound(object sender, EventArgs e)
        {
            var gridEvent = e as GridViewRowEventArgs;
            if (gridEvent != null && gridEvent.Row.RowType == DataControlRowType.DataRow)
            {
                gridEvent.Row.Cells[1].ToolTip = gridEvent.Row.Cells[1].Text;
            }
        }
    }
}