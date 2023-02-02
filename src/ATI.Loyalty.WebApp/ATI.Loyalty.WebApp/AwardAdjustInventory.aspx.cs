using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Sql;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Doorman.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardAdjustInventory : BasePage
    {
        #region Variables, Properties & Objects
        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly AwardsEventDAL _dalEvent = new AwardsEventDAL();
        readonly AwardsPrizeDetailDAL _dalPrize = new AwardsPrizeDetailDAL();
        readonly AwardsAdjustInventoryDAL _dal = new AwardsAdjustInventoryDAL();
        readonly DoormanDAL _doormanDal = new DoormanDAL(new SqlDbConnectFactory(ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString()));

        private long EventDefinitionId
        {
            get
            {
                return (ViewState["EventDefinitionID"] != null) ? Convert.ToInt64(ViewState["EventDefinitionID"]) : 0;
            }
            set
            {
                ViewState["EventDefinitionID"] = value;
            }
        }

        private List<EventDefinitionEntity> EventDefinitionStore
        {
            get => (ViewState["EventDefinitionStore"] != null) ? (List<EventDefinitionEntity>)ViewState["EventDefinitionStore"] : new List<EventDefinitionEntity>();
            set => ViewState["EventDefinitionStore"] = value;
        }

        #endregion

        #region Page
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                #region Validate Permission against logged in USER
                _objGetSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (_objGroupPermission.AWA_ADJUSTINVENTORY == false)
                {
                    string Msg = Localize("NO_PERMISSION");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("ADJUST_PRIZE_INVENTORY"), "PumaMessage('" + Msg + "','" + Localize("ADJUST_PRIZE_INVENTORY") + "');", true);
                    return;
                }
                PreventDoubleClick();
                btnOK.Visible = true;
                #endregion
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    #region Reset Message Labels
                    lblAdjustInventoryMessage.Text = "";
                    #endregion
                    #region Bind Default Values
                    BindEventDetails();
                    pnlAdjustInventory.Visible = false;
                    #endregion
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnAdjustInventorySave_OnClick(object sender, EventArgs e)
        {
            try
            {
                string prizeNames = string.Empty;
                string adjustedPrizeNames = string.Empty;
                int checkQuantity = 0;
                InventoryAdjustmentTransaction objEntity = new InventoryAdjustmentTransaction();

                foreach (GridViewRow row in grdAdjustInventory.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        DropDownList ddlAdjustReason = (DropDownList)row.FindControl("ddlAdjustReason");
                        DropDownList ddlAdjustmentType = (DropDownList)row.FindControl("ddlAdjustmentType");
                        TextBox txtQty = (TextBox)row.FindControl("txtQty");
                        HiddenField hdnPrizeName = (HiddenField)row.FindControl("hdnName");
                        if (txtQty != null && txtQty.Text.Trim() != string.Empty && txtQty.Text.Trim() != "0")
                        {
                            checkQuantity = 1;

                            long quantity;
                            objEntity = new InventoryAdjustmentTransaction();
                            objEntity.AdjustInventoryReasonID = Convert.ToInt64(ddlAdjustReason.SelectedValue);
                            objEntity.PrizeID = Convert.ToInt64(grdAdjustInventory.DataKeys[row.RowIndex].Values[0]);
                            Int64.TryParse(txtQty.Text, out quantity);
                            objEntity.Quantity = quantity;
                            objEntity.UserID = _objGetSessionInfo.LoginName.ToString();
                            objEntity.Date = DateTime.Now;
                            objEntity.InventoryType = ddlAdjustmentType.SelectedValue;
                            int result = _dal.InsertInventoryAdjustmentTransaction(objEntity);
                            if (result == -1)
                            {
                                adjustedPrizeNames = string.IsNullOrEmpty(adjustedPrizeNames) ? hdnPrizeName.Value : $"{adjustedPrizeNames}, {hdnPrizeName.Value}";
                            }
                            else
                            {
                                prizeNames = string.IsNullOrEmpty(adjustedPrizeNames) ? hdnPrizeName.Value.ToString() : $"{prizeNames}, {hdnPrizeName.Value}";
                            }
                        }
                    }
                }

                if (checkQuantity == 0)
                {
                    ShowMessage(Localize("ENTER_VALID_QUANTITY"), false);
                }
                else
                {
                    if (prizeNames == string.Empty)
                        ShowMessage(Localize("INVENTORY_ADJUSTMENT"), true);
                    else if (adjustedPrizeNames == string.Empty)
                        ShowMessage(Localize("ADJUSTMENT_IS_NOT_ALLOWED") + GlobalConstants.SPACE + prizeNames + GlobalConstants.SPACE + Localize("PRIZES"), false);

                    else
                        ShowMessage(Localize("INVENTORY_ADJUSTMENT_SUCCESS") + adjustedPrizeNames + " prize(s) and Adjustment is not allowed for " + prizeNames + " prize(s).", false);

                    if (ViewState["EventId"] != null)
                    {
                        long eventId;
                        Int64.TryParse(ViewState["EventId"].ToString(), out eventId);
                        DisplayEventPrizes(eventId);
                    }

                }

            }
            catch (Exception ex)
            {
                ShowMessage(Localize("ADJUSTMENT_FAILED"), false);
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }

        protected void btnAdjustInventoryCancel_OnClick(object sender, EventArgs e)
        {
            ResetControls();
        }

        protected void btnAdjust_Click(object sender, EventArgs e)
        {
            string header = Localize("CONFIRMATION");
            lblConfirmMessage.Text = Localize("CONFIRM_ADJUST_INVENTORY");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowConfirmPopup", "ShowConfirmPopup('" + header.ToUpper() + "');", true);
        }
        protected void lnkViewPrize_Click(object sender, EventArgs e)
        {
            LinkButton linkButton = (LinkButton)sender;
            GridViewRow selectedRow = (GridViewRow)linkButton.NamingContainer;
            HiddenField hdnID = selectedRow.FindControl("hdnID") as HiddenField;
            HiddenField hdnEventDefinitionID = selectedRow.FindControl("hdnEventDefinitionID") as HiddenField;
            HiddenField hdnEventPrizeID = selectedRow.FindControl("hdnEventPrizeID") as HiddenField;

            ScriptManager.RegisterStartupScript(this.Page, GetType(), "EventPrizePopup", "ShowEventPrizeDetail();", true);
            ifrmPreviewPrize.Src = "AwardDefinition_Popup.aspx?prizeID=" + hdnID.Value + "&eventID=" + hdnEventDefinitionID.Value + "&eventPrizeDetailId=" + hdnEventPrizeID.Value + "";
            upPrizePreview.Update();
        }

        #endregion

        #region Custom Methods


        private void ResetControls()
        {
            EventDefinitionId = 0;
            txtFilter.Text = string.Empty;
            pnlAdjustInventory.Visible = false;
            grdAdjustInventory.DataSource = null;
            grdAdjustInventory.DataBind();
            lblAdjustInventoryMessage.Text = string.Empty;
            successmessage.Visible = false;
            errormessage.Visible = false;
        }

        private void DisplayEventPrizes(long eventId)
        {
            try
            {
                List<PrizeDetailEntity> objList = _dalEvent.GetEventPrizesByEventId(eventId);
                if (objList != null && objList.Count > 0)
                {
                    objList.ForEach(x => x.EventDefinitionID = eventId);
                    grdAdjustInventory.DataSource = objList;
                    grdAdjustInventory.DataBind();
                    pnlAdjustInventory.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindAdjustInventoryReason(DropDownList objDropDown)
        {
            List<AdjustInventoryReason> lstAdjustInventoryReason = _dal.GetAdjustInventoryReason(Active: true);
            if (lstAdjustInventoryReason.Any())
            {
                objDropDown.DataSource = lstAdjustInventoryReason.OrderBy(x => x.Name).ToList();
                objDropDown.DataValueField = "ID";
                objDropDown.DataTextField = "Name";
                objDropDown.DataBind();
            }
        }

        private void BindFulfillmentType(DropDownList objDropDown)
        {
            var source = _dalPrize.GetFulfillmentTypeInfo();
            if (source != null && source.Tables.Count > 0)
            {
                objDropDown.DataSource =
                    source.Tables[0].AsEnumerable().OrderBy(x => x.Field<string>("FulfillmentCode")).AsDataView();
                objDropDown.DataTextField = "FulfillmentCode";
                objDropDown.DataValueField = "ID";
                objDropDown.DataBind();
            }
        }

        private void BindEventDetails()
        {
            List<EventDefinitionEntity> lstEventDefinition = new List<EventDefinitionEntity>();
            lstEventDefinition = GetEventDetails();
            lstEvents.DataSource = lstEventDefinition.OrderBy(x => x.Name);
            lstEvents.DataTextField = "Name";
            lstEvents.DataValueField = "ID";
            lstEvents.DataBind();

            //Tooltip for all items of listbox
            foreach (ListItem lst in lstEvents.Items)
            {
                lst.Attributes.Add("title", lst.Text);
            }

        }

        private List<EventDefinitionEntity> GetEventDetails(bool active = true)
        {
            List<EventDefinitionEntity> list = _dalEvent.GetAllEventsWithSchedules(active: active).Where(x => x.Active).OrderBy(x => x.Name).ToList();
            if (txtFilter.Text != "")
                list = list.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
            return list;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            string header = string.Empty;
            btnOK.Visible = false;
            lblConfirmMessage.Text = message;
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "CloseConfirmPopup", "CloseConfirmPopup();", true);
            upAlertPopup.Update();
            if (isSuccess)
            {
                header = Localize("SUCCESS");
            }
            else
            {
                header = Localize("ERROR");
            }

            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowConfirmPopup", "ShowConfirmPopup('" + header.ToUpper() + "');", true);
            upAlertPopup.Update();
        }

        /// <summary>
        /// Method to prevent the button for double click
        /// </summary>
        private void PreventDoubleClick()
        {
            btnAdjust.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnAdjust, null) + ";");
            btnAdjustInventoryCancel.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnAdjustInventoryCancel, null) + ";");
        }
        #endregion

        #region Custom Validation

        private bool IsRequired(TextBox textBox, string msg)
        {
            if (string.IsNullOrEmpty(textBox.Text))
            {
                lblAdjustInventoryMessage.Text = msg + " Is Required";
                return true;
            }
            return false;
        }

        private bool IsValidDateTime(TextBox textBox, string msg)
        {
            DateTime value;
            if (!DateTime.TryParse(textBox.Text, out value))
            {
                lblAdjustInventoryMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        private bool IsValidLong(string textBox, string msg)
        {
            long value;
            if (!Int64.TryParse(textBox, out value))
            {
                lblAdjustInventoryMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }
        #endregion

        #region Fill and Search Events

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            EventDefinitionStore = null;
            BindEventDetails();
        }
        #endregion     

        #region Prize Listing Grid View Related Events and Custom Methods

        protected void grdAdjustInventory_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddlAdjustReason = (DropDownList)e.Row.FindControl("ddlAdjustReason");
                if (ddlAdjustReason != null)
                    BindAdjustInventoryReason(ddlAdjustReason);
            }
        }

        #endregion

        protected void lstEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            long eventId;
            var selectedID = lstEvents.SelectedValue;
            Int64.TryParse(selectedID, out eventId);
            ViewState["EventId"] = eventId;
            ResetControls();
            DisplayEventPrizes(eventId);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            btnOK.Visible = true;
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "CloseConfirmPopup", "CloseConfirmPopup();", true);

        }
    }
}