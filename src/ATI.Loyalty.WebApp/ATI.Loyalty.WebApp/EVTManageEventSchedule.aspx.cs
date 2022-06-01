using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Infragistics.Web.UI.GridControls;
using NPOI.SS.Formula.Functions;


namespace ATI.Loyalty.WebApp.Event_Management
{
    public partial class EVTManageEventSchedule : System.Web.UI.Page
    {
        #region Private Variables

        private GroupPermissionInfo _groupPermission = null;
        private SessionInfo _objSessionInfo;
        public TextBox Offer { get { return ucViewEventScheduleSeries.OfferName; } }
        public long OfferSearchId { get { return ucViewEventScheduleSeries.OfferSearchId; } set { ucViewEventScheduleSeries.OfferSearchId = value; } }
        public TextBox BlockOfferName { get { return ucViewEventScheduleSeries.BlockOfferName; } }
        public long BlockOfferSearchID { get { return ucViewEventScheduleSeries.BlockOfferID; } set { ucViewEventScheduleSeries.BlockOfferID = value; } }
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (Session["GROUPPERMISSIONS"] != null)
                _groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (!IsPostBack)
            {
                ucViewEventScheduleSeries.BindControlls(Convert.ToInt64(Request.QueryString["EventID"]));
            }
        }


        #endregion

        public void CloseOfferPopUp()
        {
            ucViewEventScheduleSeries.CloseOfferPopUp();
        }

        public void CloseBlockPopUp()
        {
            ucViewEventScheduleSeries.CloseBlockPopup();
        }

        
        public void closeSearchPopUp()
        {
            wdwOfferSearch.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        public void btnAddOffer_Click(object sender, EventArgs e)
        {
            try
            {
                if (sender == null)
                {
                    ucEventOfferSearch.Contorl = "AddRecurSearch";
                }
                else
                {
                    ucEventOfferSearch.Contorl = "ManageEvent";
                }
                ucEventOfferSearch.ResetControl();
                wdwOfferSearch.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddOffer_Click", "EVTManageEventsEdit", ex.Message);
            }
        }

        //public void OpenOfferSearchPopup(string control)
        //{
        //    ucEventOfferSearch.Contorl = control;
        //    ucEventOfferSearch.ResetControl();
        //    wdwOfferSearch.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        //}
    }
}