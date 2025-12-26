using System;
using System.Web.UI;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;


namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class EVTManageOnetimeSchedule : BasePage
    {
        #region " Private Variables"

        private GroupPermissionInfo _groupPermission = null;
        private SessionInfo _objSessionInfo;

        #endregion

        #region " Public  Variables"
        public ucEventOfferSearch OfferSearch { get { return ucEventOfferSearch; } }
        public ucEventBlock EventBlock { get { return ucEventBlock; } }
        public ucViewEventSchedule ViewEventSchedule { get { return ucViewEventSchedule; } }

        #endregion

        #region " Page Load"

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoggingManager.WriteInfo("EVTManageOnetimeSchedule Page_Load Method Start");
                if (Session["UserSessionData"] != null)
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (Session["GROUPPERMISSIONS"] != null)
                    _groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                long EventScheduleID = Convert.ToInt64(Request.QueryString["EventScheduleID"]);
                bool visibility = true;
                if (_groupPermission != null)
                {
                    if (!_groupPermission.EBM_DELETEBLOCK)
                        visibility = false;
                    else visibility = true;
                }
                ucViewEventSchedule.PopulateEventScheduleData(EventScheduleID);
                ucViewEventSchedule.PopulateGridData(EventScheduleID, visibility);
                LoggingManager.WriteInfo("EVTManageOnetimeSchedule Page_Load Method End");
            }
        }

        #endregion

        #region " Public Methods"

        public void OpenOfferSearchPopup(string control)
        {
            ucEventOfferSearch.Contorl = control;
            ucEventOfferSearch.ResetControl();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AddChangePopup", "AddChangePopup('Manage Campaign');", true);
            updPnlOfferSearch.Update();
        }

        public void CloseOfferSearchPopUp()
        {
            Session["Tag"] = "";
        }

        public void OpenBlockPopUp()
        {
            ucEventBlock.ResetControlls();
            Session["Tag"] = "EVTManageOnetimeScheduleAddEventBlock";
            ucEventBlock.BlockMasterEventID = ucViewEventSchedule.EventMasterID;
            ucEventBlock.EventScheduleId = Convert.ToInt64(Request.QueryString["eventScheduleId"]);
            ucEventBlock.EventId = ucViewEventSchedule.EventID;
            ucEventBlock.BindEventScheduleByEventID();
            ucEventBlock.BindBucketToCharge();
            string header = "Event Block - New";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchEventManagePopUp", "LaunchEventManagePopUp('" + header + "');", true);
            pnlManageCompRedeemModalPopup.Update();
        }

        #endregion

    }
}