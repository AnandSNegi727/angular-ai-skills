using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Common.Utility.Utilities;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using HA.Lounge.Common;
using Infragistics.Web.UI.GridControls;

namespace HA.HALo.WebApp
{
    public partial class HotelReservationHistory : System.Web.UI.Page
    {
        #region Variables, Properties & Objects
        SessionInfo _objSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly HotelReservationDAL _dal = new HotelReservationDAL();
        private String ReservationId
        {
            get { return (ViewState["ReservationId"] != null) ? Convert.ToString(ViewState["ReservationId"]) : String.Empty; }
            set { ViewState["ReservationId"] = value; }
        }

        private long PlayerId
        {
            get { return (ViewState["PlayerId"] != null) ? Convert.ToInt64(ViewState["PlayerId"]) : 0; }
            set { ViewState["PlayerId"] = value; }
        }

        private long CurrentSelection
        {
            get { return (ViewState["CurrentSelection"] != null) ? Convert.ToInt64(ViewState["CurrentSelection"]) : 0; }
            set { ViewState["CurrentSelection"] = value; }
        }

        private string CurrentListFilter
        {
            get { return (ViewState["CurrentListFilter"] != null) ? Convert.ToString(ViewState["CurrentListFilter"]) : "Current"; }
            set { ViewState["CurrentListFilter"] = value; }
        }
        #endregion

        #region Page Level Events
        protected void Page_Init(object sender, EventArgs e)
        {
            #region Bind & Load Calendar on Page
            //BindCalendar();
            #endregion
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                #region Access Permissions
                _objSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                else
                {
                    Response.Redirect("~/Login.aspx", true);
                    return;
                }
                if (_objGroupPermission.VIEWHOTELRESERVATION == false)
                {
                    string Msg = "User does not have permissions to use this function";
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Hotel Reservation History", "PumaMessage('" + Msg + "', 'Hotel Reservation History');", true);
                    return;
                }
                #endregion
                if (!IsPostBack)
                {
                    FillFolioWindowType();
                    PlayerId = Convert.ToInt32(Session["PlayerId"]);
                    SearchHotelStatusHistory(CurrentListFilter, Convert.ToInt64(ddlLocationFilter.SelectedValue), true);

                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Hotel Reservation History", ex.Message);
            }
        }
        #endregion

        #region Host Reservation Listing related functions and methods
        /// <summary>
        /// </summary>
        private void FillFolioWindowType()
        {
            List<HotelFolioWindowType> list = _dal.GetHotelFolioWindowType();
            ddlWindow.DataSource = list;
            ddlWindow.DataTextField = "Name";
            ddlWindow.DataValueField = "ID";
            ddlWindow.DataBind();

            ddlWindow.Items.Insert(0, new ListItem("All", "0"));
        }
        /// <summary>
        /// </summary>
        private void FillFolioWindowTypeDesc(long id)
        {
            HotelFolioWindowType objEntity = _dal.GetHotelFolioWindowTypeByKey(id);
            txtWindowDescription.Text = objEntity.Description;
        }
        /// <summary>
        /// Bind Host Details
        /// </summary>
        /// <param name="filterType"></param>
        /// <param name="locationid"></param>
        private void SearchHotelStatusHistory(string filterType, Int64? locationid = 0, bool? firstTimeLoad = false)
        {
            try
            {
                List<HotelStay> list = _dal.GetHotelStayAll(PlayerId);
                if (txtFilter.Text != "")
                    list = list.FindAll(x => x.ReservationId.ToLower().Contains(txtFilter.Text.ToLower()));

                if (filterType.ToUpper() != "ALL")
                {
                    if (filterType.ToUpper() == "CURRENT")
                        list = list.FindAll(x => x.Departure >= DateTime.Now.Date && x.Arrival <= DateTime.Now.Date);
                    else
                        list = list.FindAll(x => x.Departure < DateTime.Now.Date);
                }
                grdHotelReservation.DataSource = list;
                grdHotelReservation.DataBind();
                if (firstTimeLoad == true && list.Count > 0)
                {
                    var hotelStay = list.FirstOrDefault();
                    if (hotelStay != null)
                    {
                        CurrentSelection = hotelStay.Id;
                        hidID.Value = Convert.ToString(CurrentSelection);
                        SelectGridRow(CurrentSelection);
                        BindHotelReservationDetail(PlayerId, hotelStay.Id, hotelStay.ReservationId);
                    }
                    BindHotelFolio(Convert.ToInt64(ddlWindow.SelectedValue));
                    BindHotelStatusTransaction();
                }
                else
                {
                    ResetControls(pnlHotelReservationHistory);
                    lblReservationNo.Text = "";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchHotelStatusHistory", "Hotel Reservation History", ex.Message);
            }
        }


        protected void grdHotelReservation_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            long hotelStayId = Convert.ToInt64(grdHotelReservation.DataKeys[e.NewSelectedIndex].Values[0]);
            string hotelReservationId = grdHotelReservation.DataKeys[e.NewSelectedIndex].Values[1].ToString();

            CurrentSelection = hotelStayId;
            hidID.Value = Convert.ToString(CurrentSelection);
            SelectGridRow(CurrentSelection);
            BindHotelReservationDetail(PlayerId, hotelStayId, hotelReservationId);
            BindHotelFolio(Convert.ToInt64(ddlWindow.SelectedValue));
            BindHotelStatusTransaction();
        }

        protected void grdHotelReservation_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(grdHotelReservation, "Select$" + e.Row.RowIndex);
            }
        }

        /// <summary>
        /// Highlight Selected Row in GridView
        /// </summary>
        /// <param name="id"></param>
        private void SelectGridRow(long id)
        {
            CurrentSelection = id;
            grdHotelReservation.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
            {
                if (x.RowType == DataControlRowType.DataRow)
                {
                    var hdnHotelStatusId = x.FindControl("hdnHotelStatusId") as HiddenField;
                    var hdnReservationId = x.FindControl("hdnReservationId") as HiddenField;
                    if (hdnHotelStatusId != null && hdnHotelStatusId.Value == Convert.ToString(id))
                    {
                        x.Cells[0].ForeColor = Color.Crimson;
                        if (hdnReservationId != null) ReservationId = hdnReservationId.Value;
                    }
                    else
                    {
                        x.Cells[0].ForeColor = Color.Black;
                    }
                }
            });
        }

        /// <summary>
        /// Attach ServerSide RowClick
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlTextWriter writer)
        {
            foreach (GridViewRow row in grdHotelReservation.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    row.Attributes["onmouseover"] = "this.style.cursor='hand';";
                    row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                    row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdHotelReservation,
                        "Select$" + row.RowIndex, true);
                }
            }
            base.Render(writer);
        }

        /// <summary>
        /// Reservation Filter
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            SearchHotelStatusHistory(CurrentListFilter, Convert.ToInt64(ddlLocationFilter.SelectedValue), true);
        }

        /// <summary>
        /// Date Filter (Page Bottom)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnGridFilter_OnClick(object sender, EventArgs e)
        {
            var lnkBtn = (LinkButton)sender;
            var listFilter = ApplicationEnum.ParseEnum<ApplicationEnum.ListFilter>(lnkBtn.CommandArgument);
            CurrentListFilter = listFilter.ToString();
            SearchHotelStatusHistory(CurrentListFilter, Convert.ToInt64(ddlLocationFilter.SelectedValue), true);

            lblInactve.Attributes.Remove("class");
            lblAll.Attributes.Remove("class");
            lblActve.Attributes.Remove("class");

            var linkId = ((LinkButton)sender).ID;
            switch (linkId)
            {
                case "btnCurrentReservation":
                    lblInactve.Attributes.Add("class", "btn bg-olive");
                    lblAll.Attributes.Add("class", "btn bg-olive");
                    lblActve.Attributes.Add("class", "btn bg-olive active");
                    break;
                case "btnPastReservation":
                    lblInactve.Attributes.Add("class", "btn bg-olive active");
                    lblAll.Attributes.Add("class", "btn bg-olive");
                    lblActve.Attributes.Add("class", "btn bg-olive");
                    break;
                case "btnAllReservation":
                    lblInactve.Attributes.Add("class", "btn bg-olive");
                    lblAll.Attributes.Add("class", "btn bg-olive active");
                    lblActve.Attributes.Add("class", "btn bg-olive");
                    break;
            }
        }

        protected void wgrdFolioCharges_OnPageIndexChanged(object sender, PagingEventArgs e)
        {
            BindHotelFolio(Convert.ToInt64(ddlWindow.SelectedValue));
        }
        #endregion

        #region DataBinding for Selected Player and Reservation Id
        /// <summary>
        /// Get and Bind Reservation Details like no. of Rooms/Adults/Childs, arrival date, departure date
        /// </summary>
        private void BindHotelReservationDetail(long playerId, long hotelStayId, string reservationId)
        {
            ResetControls(pnlHotelReservationHistory);
            lblMessage.Text = string.Empty;
            #region Bind Detail
            HotelStay hotelStay = _dal.GetHotelStay(playerId, hotelStayId, reservationId);

            if (hotelStay != null)
            {
                lblReservationNo.Text = ReservationId;

                txtCompany.Text = Convert.ToString(hotelStay.Company);
                txtGroup.Text = Convert.ToString(hotelStay.GroupDesc);
                txtRoomType.Text = Convert.ToString(hotelStay.RoomType);
                txtRoomNumber.Text = Convert.ToString(hotelStay.RoomCount);
                txtRateCode.Text = Convert.ToString(hotelStay.RateCode);
                txtRate.Text = Convert.ToString(hotelStay.Rate.ToString("C"));

                txtPropertyName.Text = Convert.ToString(hotelStay.PropertyName);

                txtArrival.Text = Convert.ToString(hotelStay.Arrival.ToShortDateString());
                txtNTS.Text = Convert.ToString(hotelStay.NTS);

                if (hotelStay.Departure != null)
                    txtDeparture.Text = Convert.ToString(hotelStay.Departure.GetValueOrDefault().ToShortDateString());
                txtADL.Text = Convert.ToString(hotelStay.Adults);
                txtCHLD.Text = Convert.ToString(hotelStay.Children);
                txtRMS.Text = Convert.ToString(hotelStay.RoomCount);
                lblHistoryUpdateDate.Text = Convert.ToString(hotelStay.ReservationId) + " Updated " + Convert.ToString(hotelStay.UpdatedDate);
            }
            else
            {
                lblReservationNo.Text = "";
            }
            #endregion
        }

        /// <summary>
        /// Check In and Check Out Details for selected reservation id during stay
        /// </summary>
        private void BindHotelStatusTransaction()
        {
            List<HotelStayTransaction> stayTrnsactions = _dal.GetHotelStayTransactions(PlayerId, ReservationId);
            if (stayTrnsactions != null && stayTrnsactions.Count > 0)
            {
                wgrdChangeHistory.DataSource = stayTrnsactions;
                wgrdChangeHistory.DataBind();
            }
        }

        /// <summary>
        /// Bills/Folio for selected Reservation
        /// </summary>
        private void BindHotelFolio(long folioWindowTypeId)
        {
            DataSet ds = _dal.GetHotelFolio(PlayerId, ReservationId, folioWindowTypeId == 0 ? (long?)null : folioWindowTypeId);
            if (ds != null && ds.Tables.Count > 0)
            {
                wgrdFolioCharges.DataSource = ds.Tables[0];
                wgrdFolioCharges.DataBind();

                decimal total = ds.Tables[0].AsEnumerable().Sum(r => r.Field<decimal?>("Amount") ?? 0);
                txtTotalAmountforWindow.Text = total.ToString("C");
            }
        }
        #endregion

        #region Supporting Methods
        /// <summary>
        /// Clear All Controls
        /// </summary>
        /// <param name="mainControl"></param>
        private void ResetControls(Control mainControl)
        {
            foreach (Control control in mainControl.Controls)
            {
                if (control is Panel)
                {
                    ResetControls(control);
                }
                if (control is TextBox)
                {
                    ((TextBox)control).Text = string.Empty;
                }
                if (control is CheckBox)
                {
                    ((CheckBox)control).Checked = false;
                }
                //if (control is ListControl)
                //{
                //    ((ListControl)control).Items.Clear();
                //}
            }
            txtFilter.Text = string.Empty;
        }

        /// <summary>
        /// Bind Calendar to Control
        /// </summary>
        private void BindCalendar()
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptFixedFrom", Utility.addcalendar(txtArrival), true);
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptFixedTo", Utility.addcalendar(txtDeparture), true);
        }
        #endregion

        protected void ddlWindow_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            FillFolioWindowTypeDesc(Convert.ToInt64(ddlWindow.SelectedValue));
            BindHotelFolio(Convert.ToInt64(ddlWindow.SelectedValue));
            BindHotelStatusTransaction();
        }

    }
}