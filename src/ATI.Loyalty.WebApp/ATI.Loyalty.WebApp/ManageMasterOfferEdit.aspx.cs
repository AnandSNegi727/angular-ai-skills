using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NPOI.SS.Formula.Functions;
using System.Reflection;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;
using System.Net;

namespace ATI.Loyalty.WebApp
{
	public partial class MasterOfferEdit : BasePage
	{
		#region Private Constants
		private const string USE_SESSION_DATA = "UserSessionData";
		private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
		private const string O_ID = "oid";
		private const string C_ID = "cid";
		private const string S_ID = "sid";
		private const string MODE = "mode";
		private const string CAMPAIGN_STATUS = "CampaignStatus";
		private const string SUSPENDED = "Suspended";
		private const string INACTIVE = "Inactive";
		private const string VIEW = "View";
		private const string EXPIRED = "Expired";
		private const string ACTIVE = "Active";
		private const string NOT_ASSIGNED_PROPERTIES = "NotAssignedProperties";
		private const string DISABLE_TEXTBOX = "disableTextBox";
		private const string FORM_CONTROL = "form-control form-control-sm";
		private const string NUMERIC = "numeric";
		private const string ZERO = "0";
		private const string ID_ROW = "ID";
		private const string NAME_ROW = "NAME";
		private const string KIOSK_DISTRIBUTION_CHANNEL = "KIOSK";
		private const string BCO_DISTRIBUTION_CHANNEL = "BCO";
		#endregion

		#region Members
		/// <summary>
		/// The manager
		/// </summary>
		CampaignManagementManager manager = new CampaignManagementManager();
		/// <summary>
		/// The terminal offer manager
		/// </summary>
		TerminalOfferManager terminalOfferManager = new TerminalOfferManager();
		/// <summary>
		/// The object session information
		/// </summary>
		SessionInfo objSessionInfo = new SessionInfo();
		/// <summary>
		/// The object offer detail
		/// </summary>
		OfferDetails objOfferDetail = new OfferDetails();
		/// <summary>
		/// The object group permission
		/// </summary>
		GroupPermissionInfo _objGroupPermission;
		/// <summary>
		/// The object offer master ex
		/// </summary>
		OfferMasterEx objOfferMasterEx;
		/// <summary>
		/// The location type list
		/// </summary>
		List<TerminalGroup> _locationTypeList;
		/// <summary>
		/// The location list
		/// </summary>
		List<TerminalGroup> _locationList;
		/// <summary>
		/// The added location list
		/// </summary>
		List<TerminalGroup> _addedLocationList;
		/// <summary>
		/// The removed location list
		/// </summary>
		List<TerminalGroup> _removedLocationList;
		/// <summary>
		/// The ofr master identifier
		/// </summary>
		long ofrMasterId = 0;
		/// <summary>
		/// The campaign identifier
		/// </summary>
		long CampaignID = 0;
		/// <summary>
		/// The segment identifier
		/// </summary>
		long SegmentID = 0;
		/// <summary>
		/// The offer identifier
		/// </summary>
		long OfferID = 0;
		/// <summary>
		/// The saverev
		/// </summary>
		long saverev = 0;
		/// <summary>
		/// The revenue
		/// </summary>
		bool revenue = false;
		/// <summary>
		/// The offer barcode
		/// </summary>
		bool _OfferBarcode;

		/// <summary>
		/// The mode
		/// </summary>
		string Mode = string.Empty;
		/// <summary>
		/// The barcode
		/// </summary>
		string Barcode = string.Empty;

		#region Private Constants
		/// <summary>
		/// The promo offertype
		/// </summary>
		private const string PROMO_OFFERTYPE = "Promo";
		/// <summary>
		/// BONUSING offer type
		/// </summary>
		private const string BONUSING = "BONUSING";
		/// <summary>
		/// The user session data
		/// </summary>
		private const string USER_SESSION_DATA = "UserSessionData";
		/// <summary>
		/// The campaignstatus
		/// </summary>
		private const string _CAMPAIGNSTATUS = "_CampaignStatus";
		/// <summary>
		/// The offer sub types
		/// </summary>
		private const string OFFER_SUB_TYPES = "OfferSubTypes";
		/// <summary>
		/// The offer types
		/// </summary>
		private const string OFFER_TYPES = "OfferTypes";
		/// <summary>
		/// The login page
		/// </summary>
		private const string LOGIN_PAGE = "Login.aspx";
		/// <summary>
		/// The logout method
		/// </summary>
		private const string LOGOUT_METHOD = "LogoutToMain();";
		/// <summary>
		/// The button black disable
		/// </summary>
		private const string BUTTON_BLACK_DISABLE = "btn btnBlack disableButton";
		/// <summary>
		/// The oid
		/// </summary>
		private const string OID = "oid";
		/// <summary>
		/// The cid
		/// </summary>
		private const string CID = "cid";
		/// <summary>
		/// The sid
		/// </summary>
		private const string SID = "sid";
		/// <summary>
		/// The disable text box
		/// </summary>
		private const string DISABLE_TEXT_BOX = "disableTextBox";
		/// <summary>
		/// The page load
		/// </summary>
		private const string PAGE_LOAD = "Page_Load";
		/// <summary>
		/// The manage master offers
		/// </summary>
		private const string MANAGE_MASTER_OFFERS = "ManageMasterOffers";
		/// <summary>
		/// The control show hide
		/// </summary>
		private const string CONTROL_SHOW_HIDE = "ControlShowHide";
		/// <summary>
		/// The is enable control
		/// </summary>
		private const string IS_ENABLE_CONTROL = "IsEnabledControl";
		/// <summary>
		/// The active
		/// </summary>
		//private const string ACTIVE = "Active";
		/// <summary>
		/// The deployed
		/// </summary>
		private const string DEPLOYED = "Deployed";
		/// <summary>
		/// The slot dollar
		/// </summary>
		private const string SLOT_DOLLAR = "Slot Dollar";
		/// <summary>
		/// The slot dollar cannot be updated
		/// </summary>
		private const string SLOT_DOLLAR_CANNOT_BE_UPDATED = "The slot dollar cannot be updated due to the date.";
		/// <summary>
		/// The add
		/// </summary>
		private const string ADD = "Add";
		private const string Copy = "Copy";
		/// <summary>
		/// The zero
		/// </summary>
		//private const string ZERO = "0";
		/// <summary>
		/// The check active camp status
		/// </summary>
		private const string CHECK_ACTIVE_CAMP_STATUS = "CheckActiveCampStatus";
		/// <summary>
		/// The visible before days
		/// </summary>
		private const string VISIBLE_BEFORE_DAYS = "VisibleBeforeDays";
		/// <summary>
		/// The offer code
		/// </summary>
		private const string OFFER_CODE = "OfferCode";
		/// <summary>
		/// The offer name
		/// </summary>
		private const string OFFER_NAME = "OfferName";
		/// <summary>
		/// The amount
		/// </summary>
		private const string AMOUNT = "Amount";
		/// <summary>
		/// The description
		/// </summary>
		private const string DESCRIPTION = "Description";
		/// <summary>
		/// The short description
		/// </summary>
		private const string SHORT_DESCRIPTION = "ShortDescription";
		/// <summary>
		/// The load visible before days
		/// </summary>
		private const string LOAD_VISIBLE_BEFORE_DAYS = "LoadVisiblebeforeDays";
		/// <summary>
		/// The valid sunday
		/// </summary>
		private const string VALID_SUNDAY = "ValidSunday";
		/// <summary>
		/// The true
		/// </summary>
		private const string TRUE = "true";
		/// <summary>
		/// The valid monday
		/// </summary>
		private const string VALID_MONDAY = "ValidMonday";
		/// <summary>
		/// The valid tuesday
		/// </summary>
		private const string VALID_TUESDAY = "ValidTuesday";
		/// <summary>
		/// The valid wednesday
		/// </summary>
		private const string VALID_WEDNESDAY = "ValidWednesday";
		/// <summary>
		/// The valid thursday
		/// </summary>
		private const string VALID_THURSDAY = "ValidThursday";
		/// <summary>
		/// The valid friday
		/// </summary>
		private const string VALID_FRIDAY = "ValidFriday";
		/// <summary>
		/// The valid saturday
		/// </summary>
		private const string VALID_SATURDAY = "ValidSaturday";
		/// <summary>
		/// The printable
		/// </summary>
		private const string PRINTABLE = "Printable";
		/// <summary>
		/// The allow partial redemption
		/// </summary>
		private const string ALLOW_PARTIAL_REDEMPTION = "AllowPartialRedemption";
		/// <summary>
		/// The reservable
		/// </summary>
		private const string RESERVABLE = "Reservable";
		/// <summary>
		/// The available start date
		/// </summary>
		private const string AVAILABLE_START_DATE = "AvailableStartDate";

		private const string OFFER_EXPIRATION_DATE = "ExpirationDate";
		private const string OFFER_EXPIRATION_DAYS = "ExpiryDays";
		private const string OFFER_EXPIRATION_HOURS = "ExpiryHours";
		private const string DAYS = "Day(s)";
		private const string HOURS = "Hour(s)";

		/// <summary>
		/// The available end date
		/// </summary>
		private const string AVAILABLE_END_DATE = "AvailableEndDate";
		/// <summary>
		/// The offer type identifier
		/// </summary>
		private const string OFFER_TYPE_ID = "OfferTypeID";
		/// <summary>
		/// The slot dollar caps
		/// </summary>
		private const string SLOT_DOLLAR_CAPS = "SLOT DOLLAR";
		/// <summary>
		/// The mm dd yy
		/// </summary>
		private const string MM_DD_YY = "MM/dd/yyyy";
		/// <summary>
		/// The success message
		/// </summary>
		private const string SUCCESS_MESSAGE = "SuccessMessage";
		/// <summary>
		/// The message slot dollar cannot be modified
		/// </summary>
		private const string MESSAGE_SLOT_DOLLAR_CANNOT_BE_MODIFIED = "SuccessMessage('Slot Dollar Offer cannot be modified as it is already started.');";
		/// <summary>
		/// The promo caps
		/// </summary>
		private const string PROMO_CAPS = "PROMO";
		/// <summary>
		/// The barcode
		/// </summary>
		private const string BARCODE = "Barcode";
		/// <summary>
		/// The offer subtype identifier
		/// </summary>
		private const string OFFER_SUBTYPE_ID = "OfferSubTypeID";
		/// <summary>
		/// The name
		/// </summary>
		private const string NAME = "Name";
		/// <summary>
		/// The program identifier
		/// </summary>
		private const string PROGRAM_ID = "ProgramID";
		/// <summary>
		/// The is expired
		/// </summary>
		private const string IS_EXPIRED = "IsExpired";
		/// <summary>
		/// The offer has been expired
		/// </summary>
		private const string OFFER_HAS_BEEN_EXPIRED = "Offer: {0} has been expired";
		/// <summary>
		/// The properties
		/// </summary>
		private const string PROPERTIES = "Properties";
		/// <summary>
		/// The property group ids
		/// </summary>
		private const string PROPERTY_GROUP_IDS = "PropertyGroupIDs";
		/// <summary>
		/// The pp
		/// </summary>
		private const string PP_ = "PP_";
		/// <summary>
		/// The comma
		/// </summary>
		private const string COMMA = ", ";
		/// <summary>
		/// The pg
		/// </summary>
		private const string PG_ = "PG_";
		/// <summary>
		/// The comma split
		/// </summary>
		private const char COMMA_SPLIT = ',';
		/// <summary>
		/// The not assigned properties group
		/// </summary>
		private const string NOT_ASSIGNED_PROPERTIES_GROUP = "NotAssignedPropertiesGroup";
		/// <summary>
		/// The distribution ids
		/// </summary>
		private const string DISTRIBUTION_IDS = "DistributionIDs";
		/// <summary>
		/// The four
		/// </summary>
		private const string FOUR = "4";
		/// <summary>
		/// The select
		/// </summary>
		private const string SELECT = "Select";
		/// <summary>
		/// The identifier
		/// </summary>
		private const string ID_ = "ID";
		/// <summary>
		/// The disclaimer identifier
		/// </summary>
		private const string DISCLAIMER_ID = "DisclaimerID";
		/// <summary>
		/// The disclaimer
		/// </summary>
		private const string DISCLAIMER = "Disclaimer";
		/// <summary>
		/// The panel name
		/// </summary>
		private const string PANEL_NAME = "PanelName";
		/// <summary>
		/// The property type lists
		/// </summary>
		private const string PROPERTY_TYPE_LISTS = "PropertyTypeLists";
		/// <summary>
		/// The load selected master offer data
		/// </summary>
		private const string LOAD_SELECTED_MASTER_OFFER_DATA = "LoadSelectedMasterOfferData";
		/// <summary>
		/// The offer name space
		/// </summary>
		private const string OFFER_NAME_SPACE = "Offer Name";
		/// <summary>
		/// The property property group
		/// </summary>
		private const string PROPERTY_PROPERTY_GROUP = "Property/Property Group";
		/// <summary>
		/// The offer type required
		/// </summary>
		private const string OFFER_TYPE_REQUIRED = "Offer Type Is Required";
		/// <summary>
		/// The offer sub type is required
		/// </summary>
		private const string OFFER_SUB_TYPE_IS_REQUIRED = "Offer Sub Type Is Required";
		/// <summary>
		/// The offer value
		/// </summary>
		private const string OFFER_VALUE = "Offer Value";
		/// <summary>
		/// The start date
		/// </summary>
		private const string START_DATE = "Start Date";
		/// <summary>
		/// The start time
		/// </summary>
		private const string START_TIME = "Start Time";
		/// <summary>
		/// The visible before days message
		/// </summary>
		private const string VISIBLE_BEFORE_DAYS_MESSAGE = "Visible Before Days cannot be more than 365 days";
		/// <summary>
		/// The end date
		/// </summary>
		private const string END_DATE = "End Date";
		/// <summary>
		/// The end time
		/// </summary>
		private const string END_TIME = "End Time";
		/// <summary>
		/// The disclaimer required
		/// </summary>
		private const string DISCLAIMER_REQUIRED = "Disclaimer Is Required";
		/// <summary>
		/// The genral offer barcode
		/// </summary>
		private const string GENRAL_OFFER_BARCODE = "General Offer Barcode";
		/// <summary>
		/// The campaign start date
		/// </summary>
		private const string CAMPAIGN_START_DATE = "CampaignStartDate";
		/// <summary>
		/// The campaign end date
		/// </summary>
		private const string CAMPAIGN_END_DATE = "CampaignEndDate";
		/// <summary>
		/// The offer start date message
		/// </summary>
		private const string OFFER_START_DATE_MESSAGE = "SuccessMessage('Offer start date cannot be less than its campaign start date.');";
		/// <summary>
		/// The comma nospace
		/// </summary>
		private const string COMMA_NOSPACE = ",";
		/// <summary>
		/// The changes updated message
		/// </summary>
		private const string CHANGES_UPDATED_MESSAGE = "SuccessMessage('The changes have been successfully updated.');";
		/// <summary>
		/// The expirationdate greater than offer message
		/// </summary>
		private const string EXPIRATIONDATE_GREATER_THAN_OFFER_MESSAGE = "SuccessMessage('Offer expiration date cannot be less than Offer start date.');";
		/// <summary>
		/// The offer end date message
		/// </summary>
		private const string OFFER_END_DATE_MESSAGE = "SuccessMessage('Offer end date cannot be greater than its campaign end date.');";
		/// <summary>
		/// The negone
		/// </summary>
		private const string NEGONE = "-1";
		/// <summary>
		/// The update success revnu not updated
		/// </summary>
		private const string UPDATE_SUCCESS_REVNU_NOT_UPDATED = "SuccessMessage('The changes have been successfully updated. Revenue Center not mapped.');";
		/// <summary>
		/// The go barcode exists
		/// </summary>
		private const string GO_BARCODE_EXISTS = "SuccessMessage('General Offer Barcode already exists.');";
		/// <summary>
		/// The success
		/// </summary>
		private const string SUCCESS = "Success";
		/// <summary>
		/// The changes saved success
		/// </summary>
		private const string CHANGES_SAVED_SUCCESS = "SuccessMessage('The changes have been successfully saved.');";
		/// <summary>
		/// The update success revnu not mapped
		/// </summary>
		private const string UPDATE_SUCCESS_REVNU_NOT_MAPPED = "SuccessMessage('The changes have been successfully saved. Revenue Center not mapped.');";
		/// <summary>
		/// The save click
		/// </summary>
		private const string SAVE_CLICK = "btnSave_Click";
		/// <summary>
		/// The changes not saved
		/// </summary>
		private const string CHANGES_NOT_SAVED = "SuccessMessage('The changes have not been saved.');";
		private const string RTB_EXPIRATION_DATE = "rtbExpirationDate";
		private const string RTB_EXPIRATION_HOURS = "rtbExpirationHours";
		private const string ISPRIVATE = "IsPrivate";
		private const string VALUE = "Value";
		private const string TEXT = "Text";
		#endregion

		/// <summary>
		/// Gets or sets a value indicating whether [campaign status].
		/// </summary>
		/// <value><c>true</c> if [campaign status]; otherwise, <c>false</c>.</value>
		private bool _CampaignStatus
		{
			get { return ViewState[_CAMPAIGNSTATUS] == null ? false : (bool)ViewState[_CAMPAIGNSTATUS]; }
			set { ViewState[_CAMPAIGNSTATUS] = value; }
		}

		/// <summary>
		/// Gets or sets the offer sub types.
		/// </summary>
		/// <value>The offer sub types.</value>
		private DataSet OfferSubTypes
		{
			get { return ViewState[OFFER_SUB_TYPES] == null ? new DataSet() : (DataSet)ViewState[OFFER_SUB_TYPES]; }
			set { ViewState[OFFER_SUB_TYPES] = value; }
		}

		/// <summary>
		/// Gets or sets the offer types.
		/// </summary>
		/// <value>The offer types.</value>
		private DataSet OfferTypes
		{
			get { return ViewState[OFFER_TYPES] == null ? new DataSet() : (DataSet)ViewState[OFFER_TYPES]; }
			set { ViewState[OFFER_TYPES] = value; }
		}


		#endregion

		/// <summary>
		/// Handles the Load event of the Page control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (Session[USER_SESSION_DATA] == null)
					Response.Redirect(LOGIN_PAGE, false);

				if (Session[USER_SESSION_DATA] != null)
				{
					objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
				}
				if (Session[GROUP_PERMISSIONS] != null)
					_objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];

				if (_objGroupPermission != null && !_objGroupPermission.UPDATECAMPAIGN)
				{
					btnSave.Enabled = false;
					btnSave.CssClass = BUTTON_BLACK_DISABLE;
				}



				lblMessage.Text = string.Empty;
				if (!Page.IsPostBack)
				{
					if (_objGroupPermission != null)
						chkIsPrivate.Visible = _objGroupPermission.MANAGEPRIVATEOFFER;

					if (Request.QueryString[OID] != string.Empty && Request.QueryString[OID] != null)
					{
						ofrMasterId = Convert.ToInt64(Request.QueryString[OID]);
					}
					else
					{
						if (!rtbExpirationDate.Checked)
							rtbExpirationHours.Checked = true;
						VisibleExpirationControls(false);
					}
					if (Request.QueryString[CID] != string.Empty && Request.QueryString[CID] != null)
					{
						CampaignID = Convert.ToInt64(Request.QueryString[CID]);
					}
					if (Request.QueryString[SID] != string.Empty && Request.QueryString[SID] != null)
					{
						SegmentID = Convert.ToInt64(Request.QueryString[SID]);
					}
					if (Request.QueryString[MODE] != string.Empty && Request.QueryString[MODE] != null)
					{
						Mode = Convert.ToString(Request.QueryString[MODE]);
						hdnMode.Value = Mode;
					}

					GetBreadCrumb(CampaignID, SegmentID);
					BindStatus();
					hdnCampaignID.Value = Convert.ToString(CampaignID);
					hdnSegmentID.Value = Convert.ToString(SegmentID);
					objOfferDetail.CampaignID = CampaignID;
					objOfferDetail.SegmentID = SegmentID;
					LoadOfferTypeData();
					LoadOfferSubTypeData();
					LoadPropertyData();
					LoadDistributionChannel();
					LoadBCOProgram();
					LoadBCOPackage();
					LoadBCOBookingType();
					ControlShowHide();
					LoadVisiblebeforeDays();
					DataSet ds = manager.GetCampaignDetails(CampaignID);
					string campaignStatus = Convert.ToString(ds.Tables[0].Rows[0][CAMPAIGN_STATUS]);
					if (Request.QueryString[OID] != string.Empty && Request.QueryString[OID] != null)
					{
						OfferID = Convert.ToInt64(Request.QueryString[OID]);
						LoadSelectedMasterOfferData(OfferID, campaignStatus);
						if (!_objGroupPermission.MANAGEPRIVATEOFFER && chkIsPrivate.Checked)
						{
							divHidePageBasedOnAccess.Visible = false;
							ScriptManager.RegisterStartupScript(Page, this.GetType(), "loginpage", LOGOUT_METHOD, true);
							return;
						}
						txtOfferMasterID.Text = hdnMode.Value == VIEW ? OfferID.ToString() : string.Empty;
						if (ddlOfferType.SelectedItem.Text.ToUpper() == BONUSING)
						{
							chkIsPrivate.Enabled = false;
							chkIsPrivate.ToolTip = Localize("BONUSING_CANNOT_PRIVATE");
						}						
					}
					else
					{
						ChkMonday.Checked = true;
						ChkTuesday.Checked = true;
						ChkWednesday.Checked = true;
						ChkThursday.Checked = true;
						ChkFriday.Checked = true;
						ChkSaturday.Checked = true;
						ChkSunday.Checked = true;
					}

					if ((_objGroupPermission != null && !_objGroupPermission.EDITCAMPAIGNSTATUS && (Convert.ToString(ds.Tables[0].Rows[0][CAMPAIGN_STATUS]).Equals(SUSPENDED) || Convert.ToString(ds.Tables[0].Rows[0][CAMPAIGN_STATUS]).Equals(INACTIVE) || Convert.ToString(ds.Tables[0].Rows[0][CAMPAIGN_STATUS]).Equals(EXPIRED))) || Convert.ToString(ds.Tables[0].Rows[0][CAMPAIGN_STATUS]).Equals(ACTIVE))
					{
						EnableDisable(false);
					}
					ViewState[NOT_ASSIGNED_PROPERTIES] = string.Empty;
					LoadDisclaimer();
					if (ddlBookingtype.SelectedValue != ZERO)
					{
						txtBookingPhone.ReadOnly = false;
						txtBookingPhoneExt.ReadOnly = false;
						txtBookingPhone.RemoveCssClass(DISABLE_TEXT_BOX);
						txtBookingPhone.AddCssClass(FORM_CONTROL);
						txtBookingPhoneExt.RemoveCssClass(DISABLE_TEXT_BOX);
						txtBookingPhoneExt.AddCssClass(FORM_CONTROL);
						txtBookingPhone.AddCssClass(NUMERIC);
						txtBookingPhoneExt.AddCssClass(NUMERIC);
					}
					GeneralOfferBarcodeShowHide();
					
				}
				else
				{
					if (ddlOfferType.SelectedItem.Text.ToUpper() == BONUSING)
					{
						chkKiosk.Visible = false;
					}
					else
					{
						chkKiosk.Visible = true;
					}
					if (ddlOfferType.SelectedItem.Text == PROMO_OFFERTYPE)
					{
						VisibleExpirationControls(true);
					}
					else
						VisibleExpirationControls(false);
				}

				

				EnabaleDisableBCOContent(StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled);


			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		#region Private Methods

		/// <summary>
		/// Controls the show hide.
		/// </summary>
		private void ControlShowHide()
		{
			try
			{
				if (!StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
				{
					trRowBCO.Visible = false;
				}
				else
				{
					trRowBCO.Visible = true;
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}
		/// <summary>
		/// Determines whether [is enabled control] [the specified flag].
		/// </summary>
		/// <param name="flag">if set to <c>true</c> [flag].</param>
		private void IsEnabledControl(bool flag)
		{
			try
			{
				txtOfferName.Enabled = ddlOfferType.Enabled = ddlOfferSubType.Enabled = txtOfferAmount.Enabled = txtStartDate.Enabled = txtStarttime.Enabled = txtEndDate.Enabled = txtEndTime.Enabled =
				   ChkSunday.Enabled = ChkMonday.Enabled = ChkTuesday.Enabled = ChkWednesday.Enabled = ChkThursday.Enabled = ChkFriday.Enabled = ChkSaturday.Enabled = chkPrintable.Enabled =
				   chkReserve.Enabled = chkPartialRedemptions.Enabled = txtOfferDescription.Enabled = txtAlternateOfferDescription.Enabled = ddlDisclaimer.Enabled = chkLstDistChannel.Enabled =
				   masterPanel.Enabled = ddlBcoPackage.Enabled = ddlBcoProgram.Enabled = txtFriendlyName.Enabled = txtFriendlydate.Enabled = txtFriendlyDescription.Enabled = txtPostingDate.Enabled =
				   txtFinalDate.Enabled = txtBCOdisclaimer.Enabled = ddlBookingtype.Enabled = chkbarCode.Enabled = chkPrintfromBCO.Enabled = chkDispalyAtBco.Enabled = chkOnlineOnly.Enabled = btnSave.Enabled =
				   chklstproperties.Enabled = flag;
				startDate.Disabled = endDate.Disabled = PostingDate.Disabled = FinalDate.Disabled = !flag;

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}
		/// <summary>
		/// Checks the active camp status.
		/// </summary>
		/// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
		private bool CheckActiveCampStatus()
		{
			try
			{
				_CampaignStatus = false;
				if (Request.QueryString[MODE] != string.Empty && Request.QueryString[MODE] != null)
				{
					Mode = Convert.ToString(Request.QueryString[MODE]);
					if (Request.QueryString[CID] != string.Empty && Request.QueryString[CID] != null)
					{
						CampaignID = Convert.ToInt64(Request.QueryString[CID]);
					}
					var dsCampaignDetails = manager.GetCampaignDetails(CampaignID);
					if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0 && dsCampaignDetails.Tables[0].Rows.Count > 0)
					{
						if ((Mode == VIEW) && ((Convert.ToString(dsCampaignDetails.Tables[0].Rows[0][CAMPAIGN_STATUS]) == ACTIVE) || (Convert.ToString(dsCampaignDetails.Tables[0].Rows[0][CAMPAIGN_STATUS]) == DEPLOYED)))
						{
							DateTime time = Convert.ToDateTime(txtStarttime.Text);
							if (ddlOfferType.SelectedItem.Text == SLOT_DOLLAR && Convert.ToDateTime(txtStartDate.Text).AddHours(time.Hour).AddMinutes(time.Minute).AddSeconds(time.Second) < DateTime.Now)
							{
								lblMessage.Text = SLOT_DOLLAR_CANNOT_BE_UPDATED;
								_CampaignStatus = true;
								return _CampaignStatus;
							}
						}
					}
					if (Mode == ADD)
					{
						IsEnabledControl(true);
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
			return _CampaignStatus;
		}

		/// <summary>
		/// Checks the general offer barcode.
		/// </summary>
		/// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
		private bool CheckGeneralOfferBarcode()
		{
			try
			{
				DataSet dsGeneralOfferBarcode;
				_OfferBarcode = false;
				dsGeneralOfferBarcode = manager.ValidateGetBarcodeDetails(Barcode);
				if (Convert.ToInt32(dsGeneralOfferBarcode.Tables[0].Rows[0]["RESULT"]) == 1)
				{
					_OfferBarcode = false;
				}
				else
				{
					_OfferBarcode = true;

				}

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
			return _OfferBarcode;
		}
		/// <summary>
		/// Visibles the expiration controls.
		/// </summary>
		/// <param name="visibility">if set to <c>true</c> [visibility].</param>
		private void VisibleExpirationControls(bool visibility)
		{
			lblExpirationDate.Visible = visibility;
			ddlExpiry.Visible = visibility;
			txtDaysOrHours.Visible = visibility;
			lblValidExpirationDate.Visible = visibility;
			lblValidExpirationTime.Visible = visibility;
			Span1.Visible = visibility;
			ExpirationTimeSpan.Visible = visibility;

			rtbExpirationDate.Visible = visibility;
			rtbExpirationHours.Visible = visibility;
			txtExpirationDate.Visible = visibility;
			dvExpirationdate.Visible = visibility;

			txtExpirationTime.Visible = visibility;
			dvExpirationtime.Visible = visibility;

			rtbExpirationDate.Visible = visibility;
			rtbExpirationHours.Visible = visibility;

			chkPartialRedemptions.Enabled = !visibility;
			chkReserve.Enabled = !visibility;
			chkPrintable.Enabled = !visibility;

			if (visibility)
			{
				chkPartialRedemptions.Checked = visibility;
				chkReserve.Checked = !visibility;
				chkPrintable.Checked = !visibility;
				if (!rtbExpirationDate.Checked && !rtbExpirationHours.Checked)
					rtbExpirationHours.Checked = visibility;
			}
			else
			{
				txtExpirationDate.Text = string.Empty;
				txtExpirationTime.Text = string.Empty;
				txtDaysOrHours.Text = string.Empty;
			}
		}
		/// <summary>
		/// Loads the visiblebefore days.
		/// </summary>
		private void LoadVisiblebeforeDays()
		{
			try
			{
				var dsCampaignDetails = manager.GetCampaignDetails(CampaignID);
				if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0)
				{
					txtVisibleBeforeDays.Text = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0][VISIBLE_BEFORE_DAYS] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0][VISIBLE_BEFORE_DAYS] : string.Empty);
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}
		/// <summary>
		/// Loads the selected master offer data.
		/// </summary>
		/// <param name="offerMasterId">The offer master identifier.</param>
		/// <param name="campaignStatusforSlot">The campaign statusfor slot.</param>
		private void LoadSelectedMasterOfferData(long offerMasterId, string campaignStatusforSlot)
		{
			try
			{
				if (offerMasterId > 0)
				{
					hdnOfferMasterID.Value = Convert.ToString(offerMasterId);
					DataSet dsOfferDetails = new DataSet();
					OfferDetails objOfferDetails = new OfferDetails();
					objOfferDetails.OfferID = offerMasterId;
					dsOfferDetails = manager.GetOfferDetailbyOfferId(objOfferDetails);
					if (dsOfferDetails != null && dsOfferDetails.Tables.Count > 0 && dsOfferDetails.Tables[0].Rows.Count > 0)
					{
						txtOfferMasterID.Text = hdnMode.Value == VIEW ? offerMasterId.ToString() : string.Empty;
						txtVisibleBeforeDays.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][VISIBLE_BEFORE_DAYS]);
						txtOfferCode.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][OFFER_CODE]);
						hidOfferCode.Value = txtOfferCode.Text.Trim();
						txtOfferName.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][OFFER_NAME]);
						txtOfferAmount.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][AMOUNT]);
						txtOfferDescription.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][DESCRIPTION]);
						txtAlternateOfferDescription.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][SHORT_DESCRIPTION]);

						ChkSunday.Checked = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][VALID_SUNDAY]).ToLower() == TRUE ? true : false;
						ChkMonday.Checked = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][VALID_MONDAY]).ToLower() == TRUE ? true : false;
						ChkTuesday.Checked = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][VALID_TUESDAY]).ToLower() == TRUE ? true : false;
						ChkWednesday.Checked = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][VALID_WEDNESDAY]).ToLower() == TRUE ? true : false;
						ChkThursday.Checked = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][VALID_THURSDAY]).ToLower() == TRUE ? true : false;
						ChkFriday.Checked = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][VALID_FRIDAY]).ToLower() == TRUE ? true : false;
						ChkSaturday.Checked = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][VALID_SATURDAY]).ToLower() == TRUE ? true : false;

						chkPrintable.Checked = Convert.ToBoolean(dsOfferDetails.Tables[0].Rows[0][PRINTABLE]);
						chkPartialRedemptions.Checked = Convert.ToBoolean(dsOfferDetails.Tables[0].Rows[0][ALLOW_PARTIAL_REDEMPTION]);
						chkReserve.Checked = Convert.ToBoolean(dsOfferDetails.Tables[0].Rows[0][RESERVABLE]);
						txtStartDate.Text = dsOfferDetails.Tables[0].Rows[0][AVAILABLE_START_DATE] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0][AVAILABLE_START_DATE]).ToString(MM_DD_YY);
						txtStarttime.Text = dsOfferDetails.Tables[0].Rows[0][AVAILABLE_START_DATE] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0][AVAILABLE_START_DATE]).ToShortTimeString();
						txtEndDate.Text = dsOfferDetails.Tables[0].Rows[0][AVAILABLE_END_DATE] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0][AVAILABLE_END_DATE]).ToString(MM_DD_YY);
						txtEndTime.Text = dsOfferDetails.Tables[0].Rows[0][AVAILABLE_END_DATE] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0][AVAILABLE_END_DATE]).ToShortTimeString();
						ddlOfferType.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][OFFER_TYPE_ID]);
						chkIsPrivate.Checked = Convert.ToBoolean(dsOfferDetails.Tables[0].Rows[0][ISPRIVATE]);

						if (ddlOfferType.SelectedItem.Text.ToUpper() == SLOT_DOLLAR_CAPS && Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0][AVAILABLE_START_DATE]) < DateTime.Now && (campaignStatusforSlot == ACTIVE || campaignStatusforSlot == DEPLOYED))
						{
							_CampaignStatus = true;
							btnSave.Enabled = false;
							ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, MESSAGE_SLOT_DOLLAR_CANNOT_BE_MODIFIED, true);
						}
						else
						{
							_CampaignStatus = false;
						}

						if (ddlOfferType.SelectedItem.Text.ToUpper() == "BONUSING")
						{
							chkKiosk.Visible = false;
						}
						else
						{
							chkKiosk.Visible = true;
						}


						if (ddlOfferType.SelectedItem.Text.ToUpper() == PROMO_CAPS)
						{
							VisibleExpirationControls(true);
							string expirationDate = dsOfferDetails.Tables[0].Rows[0][OFFER_EXPIRATION_DATE] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0][OFFER_EXPIRATION_DATE]).ToString(MM_DD_YY);
							string expirationTime = dsOfferDetails.Tables[0].Rows[0][OFFER_EXPIRATION_DATE] == DBNull.Value ? string.Empty : Convert.ToDateTime(dsOfferDetails.Tables[0].Rows[0][OFFER_EXPIRATION_DATE]).ToShortTimeString();
							byte expirationDays = dsOfferDetails.Tables[0].Rows[0][OFFER_EXPIRATION_DAYS] == DBNull.Value ? Convert.ToByte(0) : Convert.ToByte(dsOfferDetails.Tables[0].Rows[0][OFFER_EXPIRATION_DAYS]);
							byte expirationHours = dsOfferDetails.Tables[0].Rows[0][OFFER_EXPIRATION_HOURS] == DBNull.Value ? Convert.ToByte(0) : Convert.ToByte(dsOfferDetails.Tables[0].Rows[0][OFFER_EXPIRATION_HOURS]);

							if (!string.IsNullOrEmpty(expirationDate) && !string.IsNullOrEmpty(expirationTime))
							{
								rtbExpirationDate.Checked = true;
								rtbExpirationHours.Checked = false;
								ExpirationControlsEnableDisable(RTB_EXPIRATION_DATE);
								txtExpirationDate.Text = expirationDate;
								txtExpirationTime.Text = expirationTime;
							}
							else if (expirationDays > 0 || expirationHours > 0)
							{
								rtbExpirationDate.Checked = false;
								rtbExpirationHours.Checked = true;
								ExpirationControlsEnableDisable(RTB_EXPIRATION_HOURS);
								txtDaysOrHours.Text = expirationDays > 0 ? expirationDays.ToString() : expirationHours.ToString();
								ddlExpiry.SelectedValue = expirationDays > 0 ? DAYS : HOURS;
							}
						}
						else
						{
							VisibleExpirationControls(false);
						}



						//Bind General Offer Barcode 
						if (dvH_GeneralOffer.Visible)
							txtHotelGenBarcode.Text = dsOfferDetails.Tables[0].Rows[0][BARCODE] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][BARCODE]);
						if (dvF_GeneralOffer.Visible)
							txtFoodGenBarcode.Text = dsOfferDetails.Tables[0].Rows[0][BARCODE] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][BARCODE]);
						if (dvPR_GeneralOffer.Visible)
							txtPromoGenBarcode.Text = dsOfferDetails.Tables[0].Rows[0][BARCODE] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][BARCODE]);
						if (dvG_GeneralOffer.Visible)
							txtGameGenOffeBarcode.Text = dsOfferDetails.Tables[0].Rows[0][BARCODE] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][BARCODE]);
						if (dvP_GeneralOffer.Visible)
							txtPromoGenOfferBarcode.Text = dsOfferDetails.Tables[0].Rows[0][BARCODE] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][BARCODE]);
						if (dvA_GeneralOffer.Visible)
							txtAmentyGenOfferBarcode.Text = dsOfferDetails.Tables[0].Rows[0][BARCODE] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][BARCODE]);
						if (dvM_GeneralOffer.Visible)
							txtMiscGenOfferBarcode.Text = dsOfferDetails.Tables[0].Rows[0][BARCODE] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][BARCODE]);
						if (dvS_GeneralOffer.Visible)
							txtSlotGenOfferBarcode.Text = dsOfferDetails.Tables[0].Rows[0][BARCODE] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][BARCODE]);

						LoadOfferSubTypeData();
						ddlOfferSubType.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][OFFER_SUBTYPE_ID]);
						ddlBcoPackage.SelectedIndex = ddlBcoPackage.Items.IndexOf(ddlBcoPackage.Items.FindByText(dsOfferDetails.Tables[0].Rows[0][NAME] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][NAME])));
						ddlBcoProgram.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][PROGRAM_ID]);
						ddlStatus.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][ACTIVE]);


						if (_CampaignStatus)
						{
							if (ddlStatus.SelectedValue == ZERO)
							{
								ddlStatus.Enabled = false;
								btnSave.Enabled = false;
							}
							else
							{
								ddlStatus_SelectedIndexChanged(null, null);
							}
						}
						if (dsOfferDetails.Tables[0].Rows[0][IS_EXPIRED].ToString().ToLower() == TRUE)
						{
							lblMessage.Text = String.Format(OFFER_HAS_BEEN_EXPIRED, WebUtility.HtmlEncode(txtOfferName.Text));
						}

						var objP = dsOfferDetails.Tables[0].Rows[0][PROPERTIES] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][PROPERTIES]);
						var objPG = dsOfferDetails.Tables[0].Rows[0][PROPERTY_GROUP_IDS] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][PROPERTY_GROUP_IDS]);

						string notAssignedP = string.Empty;
						string assignedPropertyList = string.Empty;
						if (objP != String.Empty)
						{
							string[] k = objP.Split(COMMA_SPLIT);
							for (int m = 0; m <= k.Length - 1; m++)
							{
								for (int i = 0; i <= chklstproperties.Items.Count - 1; i++)
								{
									if (chklstproperties.Items[i].Value == PP_ + k[m].TrimStart())
									{
										chklstproperties.Items[i].Selected = true;

										if (!string.IsNullOrEmpty(assignedPropertyList.Trim()))
											assignedPropertyList = assignedPropertyList + COMMA + chklstproperties.Items[i].Value;
										else
											assignedPropertyList = chklstproperties.Items[i].Value;
									}
								}
							}

							string[] assignedlst = assignedPropertyList.Split(COMMA_SPLIT);

							foreach (var propId in k)
							{
								foreach (var values in assignedlst)
								{
									if (propId.Trim() == values.Trim())
									{
										if (!string.IsNullOrEmpty(propId.Trim()))
											k = k.Where(s => s.Trim() != values.Trim()).ToArray();
									}
								}
							}

							foreach (var item in k)
							{
								if (!string.IsNullOrEmpty(notAssignedP))
									notAssignedP += COMMA + item;
								else
									notAssignedP += item;
							}

							ViewState[NOT_ASSIGNED_PROPERTIES] = notAssignedP;
						}

						//--------------------------------------------------------------------

						string notAssignedPG = string.Empty;
						string assignedPropertyGroupList = string.Empty;
						if (objPG != String.Empty)
						{
							string[] k = objPG.Split(COMMA_SPLIT);
							for (int m = 0; m <= k.Length - 1; m++)
							{
								for (int i = 0; i <= chklstproperties.Items.Count - 1; i++)
								{
									if (chklstproperties.Items[i].Value == PG_ + k[m].TrimStart())
									{
										chklstproperties.Items[i].Selected = true;

										if (!string.IsNullOrEmpty(assignedPropertyGroupList.Trim()))
											assignedPropertyGroupList = assignedPropertyGroupList + COMMA + chklstproperties.Items[i].Value;
										else
											assignedPropertyGroupList = chklstproperties.Items[i].Value;
									}
								}
							}

							string[] assignedlst = assignedPropertyGroupList.Split(COMMA_SPLIT);

							foreach (var propId in k)
							{
								foreach (var values in assignedlst)
								{
									if (propId.Trim() == values.Trim())
									{
										if (!string.IsNullOrEmpty(propId.Trim()))
											k = k.Where(s => s.Trim() != values.Trim()).ToArray();
									}
								}
							}

							foreach (var item in k)
							{
								if (!string.IsNullOrEmpty(notAssignedPG))
									notAssignedPG += COMMA + item;
								else
									notAssignedPG += item;
							}

							ViewState[NOT_ASSIGNED_PROPERTIES_GROUP] = notAssignedPG;
						}

						//---------------------------------------------------------------------

						var distIds = dsOfferDetails.Tables[0].Rows[0][DISTRIBUTION_IDS] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][DISTRIBUTION_IDS]);
						if (distIds != String.Empty)
						{
							string[] distributionIds = distIds.Split(COMMA_SPLIT);
							for (int m = 0; m <= distributionIds.Length - 1; m++)
							{
								for (int i = 0; i <= chkLstDistChannel.Items.Count - 1; i++)
								{
									if (chkLstDistChannel.Items[i].Value == distributionIds[m].TrimStart())
									{
										chkLstDistChannel.Items[i].Selected = true;
										if (distributionIds[m].TrimStart() == FOUR)
										{
											trRowBCO.Visible = true;
										}
									}
								}
							}

							//Code For Checking Kiosk Distribution Channel.
							DataSet distributionChannel = manager.GetDistributionChannelList();
							if (distributionChannel != null && distributionChannel.Tables != null && distributionChannel.Tables.Count > 0 && distributionChannel.Tables[0].Rows.Count > 0 && distributionIds.Length > 0)
							{
								foreach (DataRow channel in distributionChannel.Tables[0].Rows)
								{
									if (channel[NAME_ROW] != null && channel[ID_ROW] != null && channel[NAME_ROW].ToString().ToUpper() == KIOSK_DISTRIBUTION_CHANNEL && distributionIds.FirstOrDefault(x => x.TrimStart() == channel[ID_ROW].ToString()) != null)
									{
										if (chkKiosk.Visible)
										{
											chkKiosk.Checked = true;
										}

										break;
									}
								}
							}
						}

						var lst = new ListItem { Text = SELECT, Value = ZERO };
						var list = manager.GetDisclaimer(null, Convert.ToInt64(ddlOfferSubType.SelectedValue), objP, objPG);
						if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
						{
							ddlDisclaimer.DataSource = list;
							ddlDisclaimer.DataValueField = ID_;
							ddlDisclaimer.DataTextField = NAME;
							ddlDisclaimer.DataBind();
							ddlDisclaimer.Items.Insert(0, lst);
						}
						ddlDisclaimer.SelectedValue = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][DISCLAIMER_ID]);
						txtDisclaimer.Text = Convert.ToString(dsOfferDetails.Tables[0].Rows[0][DISCLAIMER]);

						var panelName = dsOfferDetails.Tables[0].Rows[0][PANEL_NAME] == DBNull.Value ? string.Empty : Convert.ToString(dsOfferDetails.Tables[0].Rows[0][PANEL_NAME]);
						hdnPanelName.Value = panelName;
						if (dsOfferDetails.Tables[1] != null && dsOfferDetails.Tables[1].Rows.Count > 0)
						{
							BindOfferMoreDetails(dsOfferDetails.Tables[1], panelName);
						}

						_locationTypeList = terminalOfferManager.GetActiveTerminalGroupListData(chklstproperties.SelectedValue.Remove(0, 3));
						Session[PROPERTY_TYPE_LISTS] = _locationTypeList;
						DisplayOfferRevenueCenter(offerMasterId);
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, MANAGE_MASTER_OFFERS, ex.ToString());
			}
		}

		/// <summary>
		/// Loads the offer type data.
		/// </summary>
		private void LoadOfferTypeData()
		{
			try
			{
				var li = new ListItem { Text = SELECT, Value = ZERO };
				OfferTypes = manager.GetOfferType(null);
				ddlOfferType.DataSource = OfferTypes;
				ddlOfferType.DataValueField = "OfferTypeId";
				ddlOfferType.DataTextField = "OfferTypeName";
				ddlOfferType.DataBind();
				ddlOfferType.Items.Insert(0, li);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Loads the offer sub type data.
		/// </summary>
		private void LoadOfferSubTypeData()
		{
			try
			{
				DataSet ds = manager.GetOfferSubType(Convert.ToInt64(ddlOfferType.SelectedValue));


				var li = new ListItem { Text = SELECT, Value = ZERO };
				if (ds.Tables[0].Rows.Count > 0)
				{
					OfferSubTypes = ds;
					ddlOfferSubType.DataSource = ds;
					ddlOfferSubType.DataValueField = ID_;
					ddlOfferSubType.DataTextField = "OfferSubTypeName";
					ddlOfferSubType.DataBind();
					ddlOfferSubType.Items.Insert(0, li);
					//masterPanel.Visible = true;
				}
				else
				{
					ddlOfferSubType.Items.Clear();
					ddlOfferSubType.Items.Insert(0, li);
					masterPanel.Visible = false;
				}

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Loads the property data.
		/// </summary>
		private void LoadPropertyData()
		{
			try
			{
				var li = new ListItem { Text = SELECT, Value = ZERO };

				chklstproperties.DataSource = manager.GetPropAndPropGroup(Session["AssignedProperties"].ToString());
				chklstproperties.DataTextField = NAME;
				chklstproperties.DataValueField = "PropertyIDs";
				chklstproperties.DataBind();
				chklstproperties.Items.Insert(0, li);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Loads the distribution channel.
		/// </summary>
		private void LoadDistributionChannel()
		{
			try
			{
				chkLstDistChannel.DataSource = manager.GetDistributionChannelList();
				chkLstDistChannel.DataValueField = ID_;
				chkLstDistChannel.DataTextField = DESCRIPTION;
				chkLstDistChannel.DataBind();
				if (!StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
				{
					for (int i = chkLstDistChannel.Items.Count - 1; i >= 0; i--)
					{
						if (chkLstDistChannel.Items[i].Text.ToUpper() == BCO_DISTRIBUTION_CHANNEL || chkLstDistChannel.Items[i].Text.ToUpper() == KIOSK_DISTRIBUTION_CHANNEL)
						{
							chkLstDistChannel.Items.RemoveAt(i);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, MANAGE_MASTER_OFFERS, ex.ToString());
			}
		}

		/// <summary>
		/// Loads the bco program.
		/// </summary>
		private void LoadBCOProgram()
		{
			try
			{
				BCOProgramManager bcoProgramManager = new BCOProgramManager();
				BCOProgramType bcoTrogramType = new BCOProgramType();
				bcoTrogramType.Active = true;
				var li = new ListItem { Text = SELECT, Value = ZERO };
				ddlBcoProgram.DataSource = bcoProgramManager.GetProgramType(bcoTrogramType);
				ddlBcoProgram.DataValueField = "BCOProgramId";
				ddlBcoProgram.DataTextField = NAME;
				ddlBcoProgram.DataBind();
				ddlBcoProgram.Items.Insert(0, li);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Loads the type of the bco booking.
		/// </summary>
		private void LoadBCOBookingType()
		{
			try
			{
				var li = new ListItem { Text = SELECT, Value = ZERO };
				ddlBookingtype.DataSource = manager.GetBCOBookingType(null);
				ddlBookingtype.DataValueField = ID_;
				ddlBookingtype.DataTextField = NAME;
				ddlBookingtype.DataBind();
				ddlBookingtype.Items.Insert(0, li);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Loads the bco package.
		/// </summary>
		private void LoadBCOPackage()
		{
			try
			{
				var li = new ListItem { Text = SELECT, Value = ZERO };
				ddlBcoPackage.DataSource = manager.GetBCOPackage(null, CampaignID);
				ddlBcoPackage.DataValueField = ID_;
				ddlBcoPackage.DataTextField = NAME;
				ddlBcoPackage.DataBind();
				ddlBcoPackage.Items.Insert(0, li);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Loads the disclaimer.
		/// </summary>
		private void LoadDisclaimer()
		{
			try
			{
				var chklist = chklstproperties.SelectedValue.ToString();
				var chklistArray = chklist.Split(COMMA_SPLIT);
				var PropertyGroupIDs = string.Empty;
				var ProperityList = string.Empty;
				foreach (string t in chklistArray)
				{
					if ((Convert.ToString(t)).Contains(PG_))
						PropertyGroupIDs += string.Concat(Convert.ToString((t)).Replace(PG_, string.Empty), COMMA_NOSPACE);
					if ((Convert.ToString(t)).Contains(PP_))
						ProperityList += string.Concat(Convert.ToString((t)).Replace(PP_, string.Empty), COMMA_NOSPACE);
				}

				var lst = new ListItem { Text = SELECT, Value = ZERO };
				var list = manager.GetDisclaimer(null, Convert.ToInt64(ddlOfferSubType.SelectedValue), ProperityList, PropertyGroupIDs);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					int selectedID = Convert.ToInt32(ddlDisclaimer.SelectedValue);

					ddlDisclaimer.Items.Clear();
					ddlDisclaimer.SelectedIndex = -1;
					ddlDisclaimer.SelectedValue = null;
					ddlDisclaimer.ClearSelection();

					ddlDisclaimer.DataSource = list;
					ddlDisclaimer.DataValueField = ID_;
					ddlDisclaimer.DataTextField = NAME;
					ddlDisclaimer.DataBind();
					ddlDisclaimer.Items.Insert(0, lst);
					var rowCol = list.Tables[0].AsEnumerable();
					var DisclaimerID = (from r in rowCol
										where r.Field<System.Int64>(ID_) == Convert.ToInt64(selectedID)
										select r.Field<System.Int64>(ID_)).FirstOrDefault<System.Int64>();
					if (DisclaimerID != 0)
					{
						ddlDisclaimer.SelectedValue = Convert.ToString(selectedID);
						txtDisclaimer.Text = (from r in rowCol
											  where r.Field<System.Int64>(ID_) == Convert.ToInt64(selectedID)
											  select r.Field<System.String>(DISCLAIMER).ToString()).FirstOrDefault();
					}
					else
					{
						txtDisclaimer.Text = string.Empty;
					}

				}
				else
				{
					ddlDisclaimer.Items.Clear();
					ddlDisclaimer.Items.Insert(0, lst);
					txtDisclaimer.Text = string.Empty;
				}

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Resets all filters.
		/// </summary>
		public void ResetAllFilters()
		{
			try
			{
				txtOfferAmount.Text = string.Empty;
				txtOfferMasterID.Text = string.Empty;
				txtOfferCode.Text = string.Empty;
				txtOfferName.Text = string.Empty;
				txtStartDate.Text = string.Empty;
				txtStarttime.Text = string.Empty;
				txtEndDate.Text = string.Empty;
				txtEndTime.Text = string.Empty;
				chkPrintable.Checked = false;
				chkPartialRedemptions.Checked = false;
				chkReserve.Checked = false;
				chklstproperties.SelectedValue = ZERO;

				int count1 = chkLstDistChannel.Items.Count;
				for (int i = 0; i < count1; i++)
				{
					if (chkLstDistChannel.Items[i].Selected == true)
					{
						chkLstDistChannel.Items[i].Selected = false;
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Resets all.
		/// </summary>
		public void ResetAll()
		{
			try
			{
				txtOfferMasterID.Text = string.Empty;
				txtOfferCode.Text = string.Empty;
				txtOfferName.Text = string.Empty;
				txtOfferAmount.Text = string.Empty;
				txtOfferDescription.Text = string.Empty;
				txtAlternateOfferDescription.Text = string.Empty;
				txtDisclaimer.Text = string.Empty;
				txtStarttime.Text = string.Empty;
				txtStartDate.Text = string.Empty;
				txtEndDate.Text = string.Empty;
				txtEndTime.Text = string.Empty;
				ddlStatus.SelectedIndex = -1;

				ChkSunday.Checked = true;
				ChkMonday.Checked = true;
				ChkTuesday.Checked = true;
				ChkWednesday.Checked = true;
				ChkThursday.Checked = true;
				ChkFriday.Checked = true;
				ChkSaturday.Checked = true;

				chkPrintable.Checked = false;
				chkPartialRedemptions.Checked = false;
				chkReserve.Checked = false;
				LoadPropertyData();
				hdnOfferMasterID.Value = string.Empty;
				txtVisibleBeforeDays.Text = string.Empty;

				ddlOfferType.SelectedIndex = 0;
				ddlOfferSubType.SelectedIndex = 0;
				ddlBcoPackage.SelectedIndex = 0;
				ddlBcoProgram.SelectedIndex = 0;
				ddlBookingtype.SelectedIndex = 0;
				ddlDisclaimer.SelectedIndex = 0;
				hdnError.Value = string.Empty;
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Binds the status.
		/// </summary>
		private void BindStatus()
		{
			try
			{
				DataTable dtStatus = new DataTable();
				dtStatus.Columns.Add(new DataColumn(NAME, typeof(System.String)));
				dtStatus.Columns.Add(new DataColumn(ID_, typeof(System.String)));

				dtStatus.Rows.Add(new string[] { ACTIVE, "1" });
				dtStatus.Rows.Add(new string[] { INACTIVE, ZERO });

				ddlStatus.DataSource = dtStatus;
				ddlStatus.DataValueField = ID_;
				ddlStatus.DataTextField = NAME;
				ddlStatus.DataBind();
				ClearStatus();
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Clears the status.
		/// </summary>
		public void ClearStatus()
		{
			try
			{
				ddlStatus.ClearSelection();
				ddlStatus.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Validations this instance.
		/// </summary>
		/// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
		private bool Validation()
		{
			if (FormValidator.IsRequired(txtOfferName, lblMessage, OFFER_NAME_SPACE)) return false;

			if (chklstproperties.SelectedValue == ZERO)
			{
				lblMessage.Text = PROPERTY_PROPERTY_GROUP;
				return false;
			}
			if (ddlOfferType.SelectedValue == ZERO)
			{
				lblMessage.Text = OFFER_TYPE_REQUIRED;
				return false;
			}
			if (ddlOfferSubType.SelectedValue == ZERO)
			{
				lblMessage.Text = OFFER_SUB_TYPE_IS_REQUIRED;
				return false;
			}
			if (FormValidator.IsRequired(txtOfferAmount, lblMessage, OFFER_VALUE)) return false;
			if (FormValidator.IsValidDecimal(txtOfferAmount.Text.Trim(), lblMessage, OFFER_VALUE)) return false;
			if (FormValidator.IsRequired(txtStartDate, lblMessage, START_DATE)) return false;
			if (FormValidator.IsRequired(txtStarttime, lblMessage, START_TIME)) return false;

			if (!string.IsNullOrEmpty(txtVisibleBeforeDays.Text))
			{
				if (Convert.ToInt32(txtVisibleBeforeDays.Text) > 365)
				{
					lblMessage.Text = VISIBLE_BEFORE_DAYS_MESSAGE;
					return false;
				}
			}

			if (FormValidator.IsRequired(txtEndDate, lblMessage, END_DATE)) return false;
			if (FormValidator.IsRequired(txtEndTime, lblMessage, END_TIME)) return false;
			if (ddlDisclaimer.SelectedValue == ZERO || ddlDisclaimer.SelectedValue == string.Empty)
			{
				lblMessage.Text = DISCLAIMER_REQUIRED;
				return false;
			}

			if (FormValidator.IsAlphaNumeric(txtHotelGenBarcode, lblMessage, GENRAL_OFFER_BARCODE)) return false;
			if (FormValidator.IsAlphaNumeric(txtFoodGenBarcode, lblMessage, GENRAL_OFFER_BARCODE)) return false;
			if (FormValidator.IsAlphaNumeric(txtPromoGenBarcode, lblMessage, GENRAL_OFFER_BARCODE)) return false;
			if (FormValidator.IsAlphaNumeric(txtGameGenOffeBarcode, lblMessage, GENRAL_OFFER_BARCODE)) return false;
			if (FormValidator.IsAlphaNumeric(txtPromoGenOfferBarcode, lblMessage, GENRAL_OFFER_BARCODE)) return false;
			if (FormValidator.IsAlphaNumeric(txtEvents, lblMessage, GENRAL_OFFER_BARCODE)) return false;
			if (FormValidator.IsAlphaNumeric(txtAmentyGenOfferBarcode, lblMessage, GENRAL_OFFER_BARCODE)) return false;
			if (FormValidator.IsAlphaNumeric(txtMiscGenOfferBarcode, lblMessage, GENRAL_OFFER_BARCODE)) return false;
			if (FormValidator.IsAlphaNumeric(txtTournament, lblMessage, GENRAL_OFFER_BARCODE)) return false;



			var dsCampaignDetails = new DataSet();
			if (Request.QueryString[CID] != string.Empty && Request.QueryString[CID] != null)
			{
				CampaignID = Convert.ToInt64(Request.QueryString[CID]);
				DateTime? CampaignEnddateTime = null;

				dsCampaignDetails = manager.GetCampaignDetails(CampaignID);
				if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0)
				{
					DateTime CampaignStartdateTime = Convert.ToDateTime(dsCampaignDetails.Tables[0].Rows[0][CAMPAIGN_START_DATE]);

					if (dsCampaignDetails.Tables[0].Rows[0][CAMPAIGN_END_DATE] != null)
					{
						CampaignEnddateTime = Convert.ToDateTime(dsCampaignDetails.Tables[0].Rows[0][CAMPAIGN_END_DATE]);
					}
					if (CampaignStartdateTime != null)
					{
						DateTime? ofrStartDateTime = DateTime.Parse(txtStartDate.Text + ' ' + txtStarttime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None);
						if (CampaignStartdateTime > ofrStartDateTime)
						{
							ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, OFFER_START_DATE_MESSAGE, true);
							return false;
						}
					}
					if (CampaignEnddateTime != null)
					{
						DateTime? ofrEndDateTime = DateTime.Parse(txtEndDate.Text + ' ' + txtEndTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None);
						if (CampaignEnddateTime < ofrEndDateTime)
						{
							ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, OFFER_END_DATE_MESSAGE, true);
							return false;
						}
					}

				}
			}

			if (ddlOfferType.SelectedItem.Text.ToUpper() == PROMO_CAPS)
			{
				bool validPromoExpiry = ValidatePromoOfferExpiration();
				if (!validPromoExpiry)
					return validPromoExpiry;
			}

			SegmentID = Convert.ToInt64(hdnSegmentID.Value);
			string message = string.Empty;
			if (SegmentID > 0 && hdnOfferMasterID.Value != string.Empty)
			{
				List<OfferDetails> list = ShowErrorForPrivateOffer(ref message);
				list = list.FindAll(x => x.OfferCode.ToLower() == txtOfferCode.Text.ToLower().Trim() && x.SegmentID == SegmentID && x.OfferCode != hidOfferCode.Value);
				if (list.Count > 0)
				{
					ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "SuccessMessage('Offer is already exists for this segment');", true);
					return false;
				}

				if (!string.IsNullOrEmpty(message))
				{
					lblMessage.Text = Localize("PRIVATE_NON_PRIVATE_MSG");
					return false;
				}
			}
			else
			{
				List<OfferDetails> list = ShowErrorForPrivateOffer(ref message);
				if (!string.IsNullOrEmpty(message))
				{
					lblMessage.Text = Localize("PRIVATE_NON_PRIVATE_MSG");
					return false;
				}
				list = list.FindAll(x => x.OfferCode.ToLower() == txtOfferCode.Text.ToLower().Trim() && x.SegmentID == SegmentID);

				if (list.Count > 0)
				{
					ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "SuccessMessage('Offer is already exists for this segment');", true);
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Validates the promo offer expiration.
		/// </summary>
		/// <returns></returns>
		private bool ValidatePromoOfferExpiration()
		{
			DateTime expirationDate;
			DateTime startDate;
			DateTime endDate;
			byte daysOrHours;

			bool validExpirationDate = DateTime.TryParse(txtExpirationDate.Text + ' ' + txtExpirationTime.Text, out expirationDate);
			bool validStartDate = DateTime.TryParse(txtStartDate.Text + ' ' + txtStarttime.Text, out startDate);
			bool validEndDate = DateTime.TryParse(txtEndDate.Text + ' ' + txtEndTime.Text, out endDate);
			bool validDaysOrHours = Byte.TryParse(txtDaysOrHours.Text, out daysOrHours);

			try
			{
				if (!validStartDate || !validEndDate)
				{
					lblMessage.Text = Resource.Invalid_OfferStart_OfferEnd_Date_Msg;
					return false;
				}

				if (rtbExpirationDate.Checked)
				{
					if (!validExpirationDate)
					{
						lblMessage.Text = Resource.Invalid_Offer_Expiration_Date_Msg;
						return false;
					}
					else if (expirationDate <= endDate)
					{
						lblMessage.Text = Resource.Offer_Expiration_Outside_Range_Msg;
						return false;
					}
				}
				else if (rtbExpirationHours.Checked)
				{
					if (!validDaysOrHours || daysOrHours == 0)
					{
						lblMessage.Text = Resource.Invalid_Offer_Expiration_Days_Hours_Msg;
						return false;
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
				return false;
			}
		}

		/// <summary>
		/// Gets the bread crumb.
		/// </summary>
		/// <param name="CampaignID">The campaign identifier.</param>
		/// <param name="SegmentID">The segment identifier.</param>
		public void GetBreadCrumb(long CampaignID, long SegmentID)
		{
			try
			{
				var campaignName = string.Empty;
				var segmentName = string.Empty;
				var campaignDetail = manager.GetCampaignDetails(CampaignID);

				Segment objSegment = new Segment();
				objSegment.SegmentID = SegmentID;
				if (Session["DefaultProp"] != null && !string.IsNullOrEmpty(Session["DefaultProp"].ToString()))
				{
					objSegment.PropertyId = Convert.ToInt64(Session["DefaultProp"]);
				}
				var segmentDetail = manager.GetSegmentBySegmentID(objSegment);

				if (campaignDetail != null && campaignDetail.Tables.Count > 0 && campaignDetail.Tables[0].Rows.Count > 0)
					campaignName = Convert.ToString(campaignDetail.Tables[0].Rows[0]["CampaignName"]);

				if (segmentDetail != null && segmentDetail.Tables.Count > 0 && segmentDetail.Tables[0].Rows.Count > 0)
					segmentName = Convert.ToString(segmentDetail.Tables[0].Rows[0]["SegmentName"]);

				dvBCOffer.InnerHtml = string.Format("<span><a class='breadcrumb' href='ManageCampaignEdit.aspx?Campid={0}&mode=View'>{1}</a></span>" +
													"<span>  >>  </span><span><a class='breadcrumb' href='ManageSegment.aspx?cid={0}&sid={2}'>{3}</a></span><span>  >>  Master Offers<span>"
													 , CampaignID.ToString(), campaignName, SegmentID.ToString(), segmentName);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		#endregion  Private Methods

		/// <summary>
		/// Handles the Click event of the btnViewBlackOuts control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnViewBlackOuts_Click(object sender, EventArgs e)
		{
			try
			{
				if (hdnOfferMasterID.Value != string.Empty)
				{
					Response.Redirect("ManageMasterOfferBlackouts.aspx?oid=" + hdnOfferMasterID.Value + "&cid=" + Request.QueryString[CID] + "&sid=" + Request.QueryString[SID], false);
				}
				else
				{
					ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "SuccessMessage('Select an offer from the list.');", true);
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnViewBlackOuts_Click", MANAGE_MASTER_OFFERS, ex.Message);
			}
		}

		/// <summary>
		/// Handles the Click event of the btnSave control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnSave_Click(object sender, EventArgs e)
		{
			try
			{

				if (Validation() && !CheckActiveCampStatus())
				{
					OfferDetails objOffer = new OfferDetails();
					objOffer.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
					objOffer.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
					objOffer.OfferName = txtOfferName.Text.Trim();
					objOffer.OfferTypeID = Convert.ToInt64(ddlOfferType.SelectedValue);
					objOffer.OfferSubTypeID = Convert.ToInt64(ddlOfferSubType.SelectedValue);
					objOffer.Amount = Convert.ToDecimal(txtOfferAmount.Text);
					objOffer.OfferDescription = txtOfferDescription.Text.Trim();
					objOffer.AlternateDescription = txtAlternateOfferDescription.Text.Trim();
					objOffer.DisclaimerID = Convert.ToInt64(ddlDisclaimer.SelectedValue);
					if (txtVisibleBeforeDays.Text != string.Empty)
						objOffer.VisibleBeforeDays = Convert.ToInt64(txtVisibleBeforeDays.Text);
					string dte = txtStartDate.Text;
					string tme = txtStarttime.Text;
					DateTime availablestartTime = DateTime.Parse(dte + ' ' + tme, CultureInfo.InvariantCulture, DateTimeStyles.None);
					objOffer.AvailableStartDateTime = availablestartTime;
					string dteEnd = txtEndDate.Text;
					string timeEnd = txtEndTime.Text;
					DateTime endDateTime = DateTime.Parse(dteEnd + ' ' + timeEnd, CultureInfo.InvariantCulture, DateTimeStyles.None);
					objOffer.AvailableEndDateTime = endDateTime;

					if (ddlOfferType.SelectedItem.Text.ToUpper() == PROMO_CAPS)
					{
						if (rtbExpirationDate.Checked)
						{
							string expirationDate = txtExpirationDate.Text;
							string expirationTime = txtExpirationTime.Text;
							DateTime expirationDateTime = DateTime.Parse(expirationDate + ' ' + expirationTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
							objOffer.ExpirationDate = expirationDateTime;
						}
						else if (rtbExpirationHours.Checked && ddlExpiry.SelectedValue == DAYS)
						{
							objOffer.ExpirationDays = Convert.ToByte(txtDaysOrHours.Text);
						}
						else if (rtbExpirationHours.Checked && ddlExpiry.SelectedValue == HOURS)
						{
							objOffer.ExpirationHours = Convert.ToByte(txtDaysOrHours.Text);
						}
					}

					objOffer.SundayEnabled = ChkSunday.Checked;
					objOffer.MondayEnabled = ChkMonday.Checked;
					objOffer.TuesdayEnabled = ChkTuesday.Checked;
					objOffer.WednesdayEnabled = ChkWednesday.Checked;
					objOffer.ThursdayEnabled = ChkThursday.Checked;
					objOffer.FridayEnabled = ChkFriday.Checked;
					objOffer.SaturdayEnabled = ChkSaturday.Checked;

					objOffer.Printable = chkPrintable.Checked;
					objOffer.AllowPartialRedemption = chkPartialRedemptions.Checked;
					objOffer.Reservable = chkReserve.Checked;
					objOffer.Status = ddlStatus.SelectedValue;

					var chklist = chklstproperties.SelectedValue.ToString();
					var chklistArray = chklist.Split(COMMA_SPLIT);
					foreach (string t in chklistArray)
					{
						if ((Convert.ToString(t)).Contains(PG_))
							objOffer.PropertyGroupIDs += string.Concat(Convert.ToString((t)).Replace(PG_, string.Empty), COMMA_NOSPACE);
						if ((Convert.ToString(t)).Contains(PP_))
							objOffer.ProperityList += string.Concat(Convert.ToString((t)).Replace(PP_, string.Empty), COMMA_NOSPACE);
					}

					string allAssignedProperties = ViewState[NOT_ASSIGNED_PROPERTIES].ToString();

					var chkDistributionlist = string.Join(COMMA, chkLstDistChannel.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());

					string kioskDistributionId = string.Empty;
					if (chkKiosk.Checked)
					{
						DataSet distributionChannel = manager.GetDistributionChannelList();
						if (distributionChannel != null && distributionChannel.Tables != null && distributionChannel.Tables.Count > 0 && distributionChannel.Tables[0].Rows.Count > 0)
						{
							foreach (DataRow channel in distributionChannel.Tables[0].Rows)
							{
								if (channel[NAME_ROW] != null && channel[ID_ROW] != null && channel[NAME_ROW].ToString().ToUpper() == KIOSK_DISTRIBUTION_CHANNEL)
								{
									kioskDistributionId = channel[ID_ROW].ToString();
									break;
								}
							}
						}
					}

					objOffer.IsPrivate = chkIsPrivate.Checked;

					if (!string.IsNullOrEmpty(kioskDistributionId))
						chkDistributionlist = chkDistributionlist + COMMA + kioskDistributionId;

					objOffer.DistributionList = chkDistributionlist == string.Empty ? null : chkDistributionlist;
					objOffer.PackageID = ddlBcoPackage.SelectedValue == NEGONE ? (long?)null : Convert.ToInt64(ddlBcoPackage.SelectedValue);
					objOfferMasterEx = SetOfferExValues();
					objOffer.Barcode = Barcode;
					objOffer.OfferMasterExDetails = objOfferMasterEx;
					bool flag = true;
					if (hdnOfferMasterID.Value != string.Empty && hdnMode.Value == VIEW)
					{
						objOffer.UpdatedBy = objSessionInfo.LoginName;
						objOffer.OfferID = Convert.ToInt64(hdnOfferMasterID.Value);
						objOfferMasterEx.OfferMasterID = Convert.ToInt64(hdnOfferMasterID.Value);
						objOffer.OfferMasterExDetails = objOfferMasterEx;

						if (hdnbarcode.Value != Barcode && Barcode != null && Barcode != string.Empty)
						{
							flag = CheckGeneralOfferBarcode();
						}
						if (flag)
						{
							long result = manager.UpdateMasterOfferDetails(objOffer);
							if (result > 0)
							{
								if (Request.QueryString[OID] != string.Empty && Request.QueryString[OID] != null)
								{
									result = Convert.ToInt64(Request.QueryString[OID]);
								}
								string strTerminalID = string.Empty;
								foreach (ListItem li in lstselectedSites.Items)
								{
									strTerminalID += li.Value;
									strTerminalID += COMMA_NOSPACE;
								}
								if (strTerminalID.Length != 0)
								{
									saverev = SaveRevenueCenterMapping(result);
									revenue = true;
								}
								objOfferDetail.SegmentID = Convert.ToInt64(hdnSegmentID.Value);

								if (revenue)
								{
									if (saverev != 0)
									{

										if (saverev != -1)
										{
											ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, CHANGES_UPDATED_MESSAGE, true);
										}
									}
									else
									{
										ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, UPDATE_SUCCESS_REVNU_NOT_UPDATED, true);
									}
								}
								else
									ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, CHANGES_UPDATED_MESSAGE, true);
								hdnError.Value = SUCCESS;
							}
						}
						else
						{
							ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, GO_BARCODE_EXISTS, true);
							btnSave.Enabled = true;
						}

					}

					else
					{
						objOffer.CreatedBy = objSessionInfo.LoginName;
						objOffer.OfferMasterExDetails = objOfferMasterEx;
						if (Barcode != null && Barcode != string.Empty)
						{
							flag = CheckGeneralOfferBarcode();
						}
						if (flag)
						{
							long result = manager.InsertMasterOfferDetails(objOffer);
							if (result > 0)
							{
								string strTerminalID = string.Empty;
								foreach (ListItem li in lstselectedSites.Items)
								{
									strTerminalID += li.Value;
									strTerminalID += COMMA_NOSPACE;
								}
								if (strTerminalID.Length != 0)
								{
									saverev = SaveRevenueCenterMapping(result);
									revenue = true;
								}
								objOfferDetail.SegmentID = Convert.ToInt64(hdnSegmentID.Value);

								if (revenue)
								{
									if (saverev != 0)
									{

										if (saverev != -1)
										{
											ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, CHANGES_SAVED_SUCCESS, true);
										}
									}
									else
									{
										ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, UPDATE_SUCCESS_REVNU_NOT_MAPPED, true);
									}
								}
								else
									ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, CHANGES_SAVED_SUCCESS, true);
								hdnError.Value = SUCCESS;
							}
						}
						else
						{
							ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, GO_BARCODE_EXISTS, true);
						}
					}
					//  ResetAll();
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(SAVE_CLICK, MANAGE_MASTER_OFFERS, ex.Message);
				ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, CHANGES_NOT_SAVED, true);
			}
		}

		/// <summary>
		/// Sets the offer ex values.
		/// </summary>
		/// <returns>OfferMasterEx.</returns>
		private OfferMasterEx SetOfferExValues()
		{
			objOfferMasterEx = new OfferMasterEx();
			try
			{
				DateTime dt = new DateTime();
				var PanelType = ddlOfferType.SelectedItem.Text.Replace(" ", string.Empty).ToUpper();//hdnPanelName.Value;
				objOfferMasterEx.ProgramID = ddlBcoProgram.SelectedValue == NEGONE ? (long?)null : Convert.ToInt64(ddlBcoProgram.SelectedValue);
				objOfferMasterEx.FriendlyName = txtFriendlyName.Text == string.Empty ? null : txtFriendlyName.Text;
				objOfferMasterEx.FriendlyStartDate = txtFriendlydate.Text == string.Empty ? null : txtFriendlydate.Text; ;
				objOfferMasterEx.FriendlyDescription = txtFriendlyDescription.Text == string.Empty ? null : txtFriendlyDescription.Text;
				if (DateTime.TryParse(txtPostingDate.Text, out dt))
				{
					objOfferMasterEx.PostingDate = Convert.ToDateTime(txtPostingDate.Text);
				}
				if (DateTime.TryParse(txtFinalDate.Text, out dt))
				{
					objOfferMasterEx.FinalDate = Convert.ToDateTime(txtFinalDate.Text);
				}

				objOfferMasterEx.FriendlyDisclaimer = txtBCOdisclaimer.Text == string.Empty ? null : txtBCOdisclaimer.Text; ;
				objOfferMasterEx.BookingTypeID = ddlBookingtype.SelectedValue == ZERO ? (long?)null : Convert.ToInt64(ddlBookingtype.SelectedValue);
				objOfferMasterEx.BookingPhoneNumber = txtBookingPhone.Text;
				objOfferMasterEx.BookingPhoneExt = txtBookingPhoneExt.Text;

				objOfferMasterEx.PrintBCO = chkPrintfromBCO.Checked;
				objOfferMasterEx.OnlineOnly = chkOnlineOnly.Checked;
				objOfferMasterEx.BarCode = chkbarCode.Checked;


				if (Enum.IsDefined(typeof(PanelTypeEnum), PanelType))
				{
					switch ((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), PanelType))
					{
						case PanelTypeEnum.HOTEL:
							objOfferMasterEx.BillingDepartment = txtHotelBillDept.Text;
							objOfferMasterEx.GeneralOffer =
								Convert.ToBoolean(ddlHotelGenOffer.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.YieldRank = txtHtlRank.Text;
							objOfferMasterEx.ResnetCode = txtResnetCode.Text;
							objOfferMasterEx.GeneralOfferBarcode = txtHotelGenBarcode.Text;
							Barcode = txtHotelGenBarcode.Text;
							break;

						case PanelTypeEnum.FOOD:
							objOfferMasterEx.BillingDepartment = txtFoodBillDept.Text;
							objOfferMasterEx.GeneralOffer =
								Convert.ToBoolean(ddlFoodGenOffer.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.GeneralOfferBarcode = txtFoodGenBarcode.Text;
							Barcode = txtFoodGenBarcode.Text;
							break;
						case PanelTypeEnum.PROMO:
							objOfferMasterEx.BillingDepartment = txtPromoBillDept.Text;
							objOfferMasterEx.GeneralOffer =
								Convert.ToBoolean(ddlPromoGeneralOffer.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.GeneralOfferBarcode = txtPromoGenBarcode.Text;
							Barcode = txtPromoGenBarcode.Text;
							break;

						case PanelTypeEnum.GAMING:
							objOfferMasterEx.BillingDepartment = txtGameBillDept.Text;
							objOfferMasterEx.GeneralOffer =
								Convert.ToBoolean(ddlGameGenOffer.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.GroupCode = txtGameGrpCode.Text;
							objOfferMasterEx.Multiplier = txtGameMultiplier.Text == string.Empty ? (long?)null : Convert.ToInt64(txtGameMultiplier.Text);
							objOfferMasterEx.GeneralOfferBarcode = txtGameGenOffeBarcode.Text;
							Barcode = txtGameGenOffeBarcode.Text;
							break;

						case PanelTypeEnum.PROMOTIONS:
							objOfferMasterEx.BillingDepartment = txtPromotionBillDept.Text;
							objOfferMasterEx.GeneralOffer =
								Convert.ToBoolean(ddlPromoGenOffer.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.MysteryPrize = txtPromoMysterypPrize.Text;
							objOfferMasterEx.SweepTakes = txtPromoSweepStakes.Text;
							objOfferMasterEx.Entries = txtPromoEntry.Text == string.Empty ? (long?)null : Convert.ToInt64(txtPromoEntry.Text);
							objOfferMasterEx.GeneralOfferBarcode = txtPromoGenOfferBarcode.Text;
							Barcode = txtPromoGenOfferBarcode.Text;
							break;

						case PanelTypeEnum.EVENT:
							objOfferMasterEx.BillingDepartment = txtEventBillDept.Text;
							objOfferMasterEx.EventCode = txtEventCode.Text;
							objOfferMasterEx.MaxGuests = txtEventGuest.Text == string.Empty ? (long?)null : Convert.ToInt64(txtEventGuest.Text);
							objOfferMasterEx.GeneralOffer =
							  Convert.ToBoolean(ddlEvents.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.GeneralOfferBarcode = txtEvents.Text;
							Barcode = txtEvents.Text;

							break;

						case PanelTypeEnum.AMENITIES:
							objOfferMasterEx.BillingDepartment = txtAmenitiesBilldept.Text;
							objOfferMasterEx.GeneralOffer =
								Convert.ToBoolean(ddlAmentyGenOffer.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.GeneralOfferBarcode = txtAmentyGenOfferBarcode.Text;
							Barcode = txtAmentyGenOfferBarcode.Text;
							break;

						case PanelTypeEnum.MISC:
							objOfferMasterEx.BillingDepartment = txtMiscBilldept.Text;
							objOfferMasterEx.GeneralOffer =
								Convert.ToBoolean(ddlMiscGenOffer.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.MysteryPrize = txtMiscMysterypPrize.Text;
							objOfferMasterEx.SweepTakes = txtMiscSweepStakes.Text;
							objOfferMasterEx.Entries = txtMiscEntry.Text == string.Empty ? (long?)null : Convert.ToInt64(txtMiscEntry.Text);
							objOfferMasterEx.GeneralOfferBarcode = txtMiscGenOfferBarcode.Text;
							Barcode = txtMiscGenOfferBarcode.Text;

							break;

						case PanelTypeEnum.SLOTDOLLAR:
							objOfferMasterEx.BillingDepartment = txtSlotBillDept.Text;
							objOfferMasterEx.GeneralOffer =
								Convert.ToBoolean(ddlSlotGenOffer.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.ReqOfferRedemption = Convert.ToBoolean(ddlSlotOfferRedemp.SelectedValue == ZERO ? "false" : TRUE);
							//objOfferMasterEx.EarnPoints = txtSlotEarnPoint.Text == string.Empty ? (long?)null : Convert.ToInt64(txtSlotEarnPoint.Text);
							objOfferMasterEx.EarnPoints = txtSlotEarnPoint.Text == "N" ? 0 : (long?)null;
							objOfferMasterEx.EBonusCode = txtSlotEbonus.Text;
							objOfferMasterEx.DaysToExpire = txtSlotDayExpire.Text == string.Empty ? (long?)null : Convert.ToInt64(txtSlotDayExpire.Text);
							objOfferMasterEx.DaysToQualify = txtSlotDayQualifier.Text == string.Empty ? (long?)null : Convert.ToInt64(txtSlotDayQualifier.Text);
							objOfferMasterEx.PlayAmount = txtSlotPlayAmount.Text == string.Empty ? (decimal?)null : Convert.ToDecimal(txtSlotPlayAmount.Text);
							objOfferMasterEx.GetAmount = txtGetAmount.Text == string.Empty ? (decimal?)null : Convert.ToDecimal(txtGetAmount.Text);
							objOfferMasterEx.CreditType = txtSlotCredit.Text;
							objOfferMasterEx.PIN = Convert.ToBoolean(ddlSlotPin.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.Increment = txtSlotIncrement.Text == string.Empty ? (decimal?)null : Convert.ToDecimal(txtSlotIncrement.Text);
							objOfferMasterEx.GeneralOfferBarcode = txtSlotGenOfferBarcode.Text;
							Barcode = txtSlotGenOfferBarcode.Text;
							break;
						case PanelTypeEnum.TOURNAMENT:
							objOfferMasterEx.BillingDepartment = txtTournamentBillDept.Text;
							objOfferMasterEx.EventCode = txtTourEventCode.Text;
							objOfferMasterEx.MaxGuests = txtTourGuest.Text == string.Empty ? (long?)null : Convert.ToInt64(txtTourGuest.Text);
							objOfferMasterEx.GeneralOffer =
							  Convert.ToBoolean(ddlTournament.SelectedValue == ZERO ? "false" : TRUE);
							objOfferMasterEx.GeneralOfferBarcode = txtTournament.Text;
							Barcode = txtTournament.Text;

							break;

						default:
							break;
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
			return objOfferMasterEx;
		}

		/// <summary>
		/// Handles the Click event of the btnCancel control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			try
			{
				Response.Redirect("ManageMasterOffers.aspx?cid=" + hdnCampaignID.Value + "&sid=" + hdnSegmentID.Value, false);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlOfferType control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlOfferType_SelectedIndexChanged(object sender, EventArgs e)
		{
			masterPanel.Visible = false;
			if (ddlOfferType.SelectedItem.Text.ToUpper() == BONUSING)
			{
				chkKiosk.Visible = false;
				chkIsPrivate.Checked = false;
				chkIsPrivate.Enabled = false;
				chkIsPrivate.ToolTip = Localize("BONUSING_CANNOT_PRIVATE");
			}
			else
			{
				chkKiosk.Visible = true;
				chkIsPrivate.Enabled = true;
				chkIsPrivate.ToolTip = string.Empty;
			}
			if (ddlOfferType.SelectedItem.Text.ToUpper() == PROMO_CAPS)
			{
				VisibleExpirationControls(true);

			}
			else
			{
				VisibleExpirationControls(false);
			}
			LoadOfferSubTypeData();
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlDisclaimer control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlDisclaimer_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				var chklist = chklstproperties.SelectedValue.ToString();
				var chklistArray = chklist.Split(COMMA_SPLIT);
				var PropertyGroupIDs = string.Empty;
				var ProperityList = string.Empty;
				foreach (string t in chklistArray)
				{
					if ((Convert.ToString(t)).Contains(PG_))
						PropertyGroupIDs += string.Concat(Convert.ToString((t)).Replace(PG_, string.Empty), COMMA_NOSPACE);
					if ((Convert.ToString(t)).Contains(PP_))
						ProperityList += string.Concat(Convert.ToString((t)).Replace(PP_, string.Empty), COMMA_NOSPACE);
				}
				DataSet ds = manager.GetDisclaimer(Convert.ToInt64(ddlDisclaimer.SelectedValue), Convert.ToInt64(ddlOfferSubType.SelectedValue), ProperityList, PropertyGroupIDs);
				txtDisclaimer.Text = ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0][DISCLAIMER].ToString() : string.Empty;
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlOfferSubType control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlOfferSubType_SelectedIndexChanged(object sender, EventArgs e)
		{
			// To Load Disclaimer
			try
			{
				// txtDisclaimer.Text = string.Empty;
				LoadDisclaimer();

				//DataSet dsPanel = manager.GetOfferSubTypePanel(Convert.ToInt64(ddlOfferSubType.SelectedValue));
				// if (dsPanel != null && dsPanel.Tables.Count > 0 && dsPanel.Tables[0].Rows.Count > 0)
				if (Convert.ToInt64(ddlOfferType.SelectedValue) > 0 && Convert.ToInt64(ddlOfferSubType.SelectedValue) > 0)
				{
					masterPanel.Visible = true;
					//var objPanelType = dsPanel.Tables[0].Rows[0]["PanelName"].ToString();
					var objPanelType = ddlOfferType.SelectedItem.Text.ToString().Trim().ToUpper().Replace(" ", string.Empty);
					hdnPanelName.Value = objPanelType;

					if (Enum.IsDefined(typeof(PanelTypeEnum), objPanelType))
					{
						SubTypeElement objElement = new SubTypeElement();

						var elementList = manager.GetSubTypeElement((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), objPanelType), Convert.ToString(ddlOfferSubType.SelectedItem.Text));
						switch ((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), objPanelType))
						{
							case PanelTypeEnum.HOTEL:
								pnlHotel.Visible = true;
								pnlFood.Visible =
									pnlGaming.Visible =
										pnlPromotion.Visible =
											pnlEvents.Visible =
												pnlAmenities.Visible =
													pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;


								dvH_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
								if (dvH_GeneralOffer.Visible)
									BindGeneralOffer(ddlHotelGenOffer, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								dvH_YieldRank.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.YieldRank).ElementVisibility;
								dvH_ResnetCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.ResNetCode).ElementVisibility;
								txtHtlRank.Text = string.Empty;
								txtResnetCode.Text = string.Empty;
								break;
							case PanelTypeEnum.FOOD:
								pnlFood.Visible = true;
								pnlHotel.Visible =
									pnlGaming.Visible =
										pnlPromotion.Visible =
											pnlEvents.Visible =
												pnlAmenities.Visible =
													pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

								dvF_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
								if (dvF_GeneralOffer.Visible)
									BindGeneralOffer(ddlFoodGenOffer, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								break;
							case PanelTypeEnum.PROMO:
								pnlPromo.Visible = true;
								pnlHotel.Visible =
									pnlGaming.Visible =
										pnlPromotion.Visible =
											pnlEvents.Visible =
												pnlAmenities.Visible =
													pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlFood.Visible = false;

								dvPR_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
								if (dvPR_GeneralOffer.Visible)
									BindGeneralOffer(ddlPromoGeneralOffer, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								break;
							case PanelTypeEnum.GAMING:
								pnlGaming.Visible = true;
								pnlHotel.Visible =
									pnlFood.Visible =
										pnlEvents.Visible =
											pnlPromotion.Visible =
												pnlAmenities.Visible =
													pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

								dvG_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
								if (dvG_GeneralOffer.Visible)
									BindGeneralOffer(ddlGameGenOffer, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								dvF_GroupCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Multiplier).ElementVisibility;
								dvF_Multiplier.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Multiplier).ElementVisibility;
								txtGameGrpCode.Text = string.Empty;
								txtGameMultiplier.Text = string.Empty;
								break;
							case PanelTypeEnum.PROMOTIONS:
								pnlPromotion.Visible = true;
								pnlHotel.Visible =
									pnlFood.Visible =
										pnlEvents.Visible =
											pnlGaming.Visible =
												pnlAmenities.Visible =
													pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

								dvP_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
								if (dvP_GeneralOffer.Visible)
									BindGeneralOffer(ddlPromoGenOffer, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								dvP_MysteryPrize.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MysteryPrize).ElementVisibility;
								dvP_SweepStakes.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.SweepStakes).ElementVisibility;
								dvP_Entries.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Entries).ElementVisibility;
								txtPromoMysterypPrize.Text = string.Empty;
								txtPromoSweepStakes.Text = string.Empty;
								txtPromoEntry.Text = string.Empty;
								break;
							case PanelTypeEnum.EVENT:
								pnlEvents.Visible = true;
								pnlHotel.Visible =
									pnlFood.Visible =
										pnlPromotion.Visible =
											pnlGaming.Visible =
												pnlAmenities.Visible =
													pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

								if (StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
								{
									dvE_GeneralOffer.Visible = false;
									dvE_General_Offer_Barcode.Visible = false;
								}

								if (dvE_GeneralOffer.Visible)
									BindGeneralOffer(ddlEvents, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								dvE_EventCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EventCode).ElementVisibility;
								dvE_MaxGuests.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MaxGuests).ElementVisibility;
								txtEventCode.Text = string.Empty;
								txtEventGuest.Text = string.Empty;
								break;

							case PanelTypeEnum.AMENITIES:
								pnlAmenities.Visible = true;
								pnlHotel.Visible =
									pnlFood.Visible =
										pnlPromotion.Visible =
											pnlGaming.Visible =
												pnlEvents.Visible =
													pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

								dvA_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
								if (dvA_GeneralOffer.Visible)
									BindGeneralOffer(ddlAmentyGenOffer, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								break;

							case PanelTypeEnum.MISC:
								pnlMisc.Visible = true;
								pnlPromotion.Visible =
								  pnlHotel.Visible =
									pnlFood.Visible =
										pnlEvents.Visible =
											pnlGaming.Visible =
												pnlAmenities.Visible =
													pnlSlotDoller.Visible = pnlTournament.Visible = pnlPromo.Visible = false;

								dvM_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;

								if (dvM_GeneralOffer.Visible)
									BindGeneralOffer(ddlMiscGenOffer, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								dvM_MysteryPrize.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MysteryPrize).ElementVisibility;
								dvM_SweepStakes.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.SweepStakes).ElementVisibility;
								dvM_Entries.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Entries).ElementVisibility;
								txtMiscMysterypPrize.Text = string.Empty;
								txtMiscSweepStakes.Text = string.Empty;
								txtMiscEntry.Text = string.Empty;

								break;

							case PanelTypeEnum.SLOTDOLLAR:
								pnlSlotDoller.Visible = true;
								pnlHotel.Visible =
									pnlFood.Visible =
										pnlPromotion.Visible =
											pnlGaming.Visible =
												pnlAmenities.Visible = pnlEvents.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

								dvS_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
								if (ddlOfferType.SelectedItem.Text == SLOT_DOLLAR)
								{
									ddlSlotOfferRedemp.SelectedValue = ZERO;
								}
								if (dvS_GeneralOffer.Visible)
									BindGeneralOffer(ddlSlotGenOffer, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								dvS_RequireOfferRedemption.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.RequireOfferRedemption).ElementVisibility;
								dvS_EarnPoints.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EarnPoints).ElementVisibility;
								dvS_EbonusCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EbonusCode).ElementVisibility;
								dvS_DaysToExpire.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.DaysToExpire).ElementVisibility;
								dvS_DaysToQualify.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.DaysToQualify).ElementVisibility;
								dvS_PlayAmount.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.PlayAmount).ElementVisibility;
								dvS_GetAmount.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GetAmount).ElementVisibility;
								dvS_CreditType.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.CreditType).ElementVisibility;
								dvS_PINRequired.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.PINRequired).ElementVisibility;
								dvS_Increment.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Increment).ElementVisibility;
								//txtSlotEarnPoint.Text = string.Empty;
								txtSlotEbonus.Text = string.Empty;
								txtSlotDayExpire.Text = string.Empty;
								txtSlotDayQualifier.Text = string.Empty;
								txtSlotPlayAmount.Text = string.Empty;
								txtGetAmount.Text = txtOfferAmount.Text;
								//txtSlotCredit.Text = string.Empty;
								txtSlotIncrement.Text = string.Empty;
								break;
							case PanelTypeEnum.TOURNAMENT:
								pnlTournament.Visible = true;
								pnlHotel.Visible =
									pnlFood.Visible =
										pnlPromotion.Visible =
											pnlGaming.Visible =
												pnlAmenities.Visible = pnlEvents.Visible = pnlSlotDoller.Visible = pnlMisc.Visible = pnlPromo.Visible = false;
								dvT_EventCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EventCode).ElementVisibility;
								dvT_MaxGuests.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MaxGuests).ElementVisibility;
								txtTourEventCode.Text = string.Empty;
								txtTourGuest.Text = string.Empty;

								if (StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
								{
									dvT_GeneralOffer.Visible = false;
									dvT_General_Offer_Barcode.Visible = false;
								}

								if (dvT_GeneralOffer.Visible)
									BindGeneralOffer(ddlTournament, listGeneralOffer(), VALUE, TEXT);
								GeneralOfferBarcodeShowHide();
								break;
						}
					}
					else
					{
						masterPanel.Visible = false;
					}
				}
				else
				{
					masterPanel.Visible = false;

				}
				EnabaleDisableBCOContent(StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Binds the drop down.
		/// </summary>
		/// <param name="drpObject">The DRP object.</param>
		/// <param name="dataBinder">The data binder.</param>
		/// <param name="value">The value.</param>
		/// <param name="text">The text.</param>
		/// <param name="customSelectText">The custom select text.</param>
		private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
		{
			try
			{
				DataTable dt = (DataTable)dataBinder;
				if (dt != null && dt.Rows.Count > 0)
				{
					drpObject.DataSource = dataBinder;
					drpObject.DataTextField = text;
					drpObject.DataValueField = value;
					drpObject.DataBind();
					var li = new ListItem { Text = customSelectText, Value = NEGONE };
					drpObject.Items.Insert(0, li);
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Binds the general offer.
		/// </summary>
		/// <param name="drpObject">The DRP object.</param>
		/// <param name="dataBinder">The data binder.</param>
		/// <param name="value">The value.</param>
		/// <param name="text">The text.</param>
		private void BindGeneralOffer(DropDownList drpObject, DataTable dataBinder, string value, string text)
		{
			try
			{
				DataTable dt = (DataTable)dataBinder;
				if (dt != null && dt.Rows.Count > 0)
				{
					drpObject.DataSource = dataBinder;
					drpObject.DataTextField = text;
					drpObject.DataValueField = value;
					drpObject.DataBind();

				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Lists the general offer.
		/// </summary>
		/// <returns>DataTable.</returns>
		private DataTable listGeneralOffer()
		{
			DataTable dt = new DataTable();
			try
			{
				dt.Columns.Add(VALUE);
				dt.Columns.Add(TEXT);
				DataRow dr = dt.NewRow();
				dr[VALUE] = ZERO;
				dr[TEXT] = "No";
				dt.Rows.Add(dr);

				dr = dt.NewRow();
				dr[VALUE] = "1";
				dr[TEXT] = "Yes";
				dt.Rows.Add(dr);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
			return dt;
		}

		/// <summary>
		/// Binds the offer more details.
		/// </summary>
		/// <param name="objPanelType">Type of the object panel.</param>
		/// <param name="distIds">The dist ids.</param>
		private void BindOfferMoreDetails(DataTable objPanelType, string distIds)
		{
			try
			{
				//ddlBcoProgram.SelectedValue = Convert.ToString(objPanelType.Rows[0]["ProgramID"] == DBNull.Value ? "0" : Convert.ToString(objPanelType.Rows[0]["ProgramID"]));
				txtFriendlyName.Text = Convert.ToString(objPanelType.Rows[0]["FriendlyName"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["FriendlyName"]));
				txtFriendlydate.Text = Convert.ToString(objPanelType.Rows[0]["FriendlyStartDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(objPanelType.Rows[0]["FriendlyStartDate"]).ToString(MM_DD_YY));
				txtFriendlyDescription.Text = Convert.ToString(objPanelType.Rows[0]["FriendlyDescription"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["FriendlyDescription"]));
				txtPostingDate.Text = objPanelType.Rows[0]["PostingDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(objPanelType.Rows[0]["PostingDate"]).ToString(MM_DD_YY);
				txtFinalDate.Text = objPanelType.Rows[0]["FinalDate"] == DBNull.Value ? string.Empty : Convert.ToDateTime(objPanelType.Rows[0]["FinalDate"]).ToString(MM_DD_YY);
				ddlBookingtype.SelectedValue = Convert.ToString(objPanelType.Rows[0]["BookingTypeID"] == DBNull.Value ? ZERO : Convert.ToString(objPanelType.Rows[0]["BookingTypeID"]));
				txtBookingPhone.Text = Convert.ToString(objPanelType.Rows[0]["BookingPhoneNumber"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["BookingPhoneNumber"]));
				txtBookingPhoneExt.Text = Convert.ToString(objPanelType.Rows[0]["BookingPhoneExt"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["BookingPhoneExt"]));
				txtBCOdisclaimer.Text = Convert.ToString(objPanelType.Rows[0]["FriendlyDisclaimer"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["FriendlyDisclaimer"]));
				chkPrintfromBCO.Checked = Convert.ToBoolean(objPanelType.Rows[0]["PrintBCO"] == DBNull.Value ? false : Convert.ToBoolean(objPanelType.Rows[0]["PrintBCO"]));
				chkOnlineOnly.Checked = Convert.ToBoolean(objPanelType.Rows[0]["OnlineOnly"] == DBNull.Value ? false : Convert.ToBoolean(objPanelType.Rows[0]["OnlineOnly"]));
				chkbarCode.Checked = Convert.ToBoolean(objPanelType.Rows[0]["BarCode"] == DBNull.Value ? false : Convert.ToBoolean(objPanelType.Rows[0]["BarCode"]));
				chkDispalyAtBco.Checked = Convert.ToBoolean(objPanelType.Rows[0]["DisplayBCO"] == DBNull.Value ? false : Convert.ToBoolean(objPanelType.Rows[0]["DisplayBCO"]));
				var objPanelOfferType = ddlOfferType.SelectedItem.Text.ToString().Trim().ToUpper().Replace(" ", string.Empty);
				SubTypeElement objElement = new SubTypeElement();
				var elementList = manager.GetSubTypeElement((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), objPanelOfferType), Convert.ToString(ddlOfferSubType.SelectedItem.Text));

				if (Enum.IsDefined(typeof(PanelTypeEnum), objPanelOfferType))
				{
					masterPanel.Visible = true;
					switch ((PanelTypeEnum)Enum.Parse(typeof(PanelTypeEnum), objPanelOfferType))
					{
						case PanelTypeEnum.HOTEL:
							pnlHotel.Visible = true;
							pnlFood.Visible =
								pnlGaming.Visible =
									pnlPromotion.Visible =
										pnlEvents.Visible =
											pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

							dvH_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
							if (dvH_GeneralOffer.Visible)
								BindGeneralOffer(ddlHotelGenOffer, listGeneralOffer(), VALUE, TEXT);
							dvH_YieldRank.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.YieldRank).ElementVisibility;
							dvH_ResnetCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.ResNetCode).ElementVisibility;


							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtHotelBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] ==
																 DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								if (dvH_GeneralOffer.Visible)
									ddlHotelGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";

								if (dvH_GeneralOffer.Visible)
									hdnbarcode.Value = txtHotelGenBarcode.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);

								if (dvH_YieldRank.Visible)
									txtHtlRank.Text = objPanelType.Rows[0]["YieldRank"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["YieldRank"]);
								if (dvH_ResnetCode.Visible)
									txtResnetCode.Text = objPanelType.Rows[0]["ResnetCode"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["ResnetCode"]);
							}
							break;
						case PanelTypeEnum.FOOD:
							pnlFood.Visible = true;
							pnlHotel.Visible =
								pnlGaming.Visible =
									pnlPromotion.Visible =
										pnlEvents.Visible =
											pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

							dvF_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
							if (dvF_GeneralOffer.Visible)
								BindGeneralOffer(ddlFoodGenOffer, listGeneralOffer(), VALUE, TEXT);

							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtFoodBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								if (dvF_GeneralOffer.Visible)
									ddlFoodGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";
								if (dvF_GeneralOffer.Visible)
									hdnbarcode.Value = txtFoodGenBarcode.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);
							}
							break;
						case PanelTypeEnum.PROMO:
							pnlPromo.Visible = true;
							pnlHotel.Visible =
								pnlGaming.Visible =
									pnlPromotion.Visible =
										pnlEvents.Visible =
											pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlFood.Visible = false;

							dvPR_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
							if (dvPR_GeneralOffer.Visible)
								BindGeneralOffer(ddlPromoGeneralOffer, listGeneralOffer(), VALUE, TEXT);

							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtPromoBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								if (dvPR_GeneralOffer.Visible)
								{
									ddlPromoGeneralOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";
								}
								hdnbarcode.Value = txtPromoGenBarcode.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);
							}
							break;
						case PanelTypeEnum.GAMING:
							pnlGaming.Visible = true;
							pnlHotel.Visible =
								pnlFood.Visible =
									pnlEvents.Visible =
										pnlPromotion.Visible =
											pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

							dvG_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
							if (dvG_GeneralOffer.Visible)
								BindGeneralOffer(ddlGameGenOffer, listGeneralOffer(), VALUE, TEXT);
							dvF_GroupCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Multiplier).ElementVisibility;
							dvF_Multiplier.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Multiplier).ElementVisibility;

							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtGameBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								if (dvG_GeneralOffer.Visible)
									ddlGameGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";
								if (dvG_GeneralOffer.Visible)
									hdnbarcode.Value = txtGameGenOffeBarcode.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);
								if (dvF_GroupCode.Visible)
									txtGameGrpCode.Text = objPanelType.Rows[0]["GroupCode"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["GroupCode"]);
								if (dvF_Multiplier.Visible)
									txtGameMultiplier.Text = objPanelType.Rows[0]["Multiplier"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["Multiplier"]);
							}
							break;
						case PanelTypeEnum.PROMOTIONS:
							pnlPromotion.Visible = true;
							pnlHotel.Visible =
								pnlFood.Visible =
									pnlEvents.Visible =
										pnlGaming.Visible =
											pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;
							dvP_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
							if (dvP_GeneralOffer.Visible)
								BindGeneralOffer(ddlPromoGenOffer, listGeneralOffer(), VALUE, TEXT);

							dvP_MysteryPrize.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MysteryPrize).ElementVisibility;
							dvP_SweepStakes.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.SweepStakes).ElementVisibility;
							dvP_Entries.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Entries).ElementVisibility;

							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtPromotionBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									  ? string.Empty
									  : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								ddlPromoGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";
								hdnbarcode.Value = txtPromoGenOfferBarcode.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);
								if (dvP_MysteryPrize.Visible)
									txtPromoMysterypPrize.Text = objPanelType.Rows[0]["MysteryPrize"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["MysteryPrize"]);
								if (dvP_SweepStakes.Visible)
									txtPromoSweepStakes.Text = objPanelType.Rows[0]["SweepTakes"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["SweepTakes"]);
								if (dvP_Entries.Visible)
									txtPromoEntry.Text = objPanelType.Rows[0]["Entries"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["Entries"]);
							}
							break;
						case PanelTypeEnum.EVENT:
							pnlEvents.Visible = true;
							pnlHotel.Visible =
								pnlFood.Visible =
									pnlPromotion.Visible =
										pnlGaming.Visible =
											pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

							if (StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
							{
								dvE_GeneralOffer.Visible = false;
								dvE_General_Offer_Barcode.Visible = false;
							}

							if (dvE_GeneralOffer.Visible)
								BindGeneralOffer(ddlEvents, listGeneralOffer(), VALUE, TEXT);
							dvE_EventCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EventCode).ElementVisibility;
							dvE_MaxGuests.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MaxGuests).ElementVisibility;

							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtEventBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								if (dvE_EventCode.Visible)
									txtEventCode.Text = objPanelType.Rows[0]["EventCode"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["EventCode"]);
								if (dvE_MaxGuests.Visible)
									txtEventGuest.Text = objPanelType.Rows[0]["MaxGuests"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["MaxGuests"]);
								if (dvE_GeneralOffer.Visible)
									ddlEvents.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
									   ? string.Empty
								   : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";

								hdnbarcode.Value = txtEvents.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);
							}
							break;
						case PanelTypeEnum.AMENITIES:
							pnlAmenities.Visible = true;
							pnlHotel.Visible =
								pnlFood.Visible =
									pnlPromotion.Visible =
										pnlGaming.Visible =
											pnlEvents.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;
							dvA_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
							if (dvA_GeneralOffer.Visible)
								BindGeneralOffer(ddlAmentyGenOffer, listGeneralOffer(), VALUE, TEXT);
							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtAmenitiesBilldept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								if (dvA_GeneralOffer.Visible)
									ddlAmentyGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";

								hdnbarcode.Value = txtAmentyGenOfferBarcode.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);
							}
							break;

						case PanelTypeEnum.MISC:
							pnlMisc.Visible = true;
							pnlPromotion.Visible =
							pnlHotel.Visible =
								pnlFood.Visible =
									pnlEvents.Visible =
										pnlGaming.Visible =
											pnlAmenities.Visible = pnlSlotDoller.Visible = pnlTournament.Visible = pnlPromo.Visible = false;
							dvM_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;

							if (dvM_GeneralOffer.Visible)
								BindGeneralOffer(ddlMiscGenOffer, listGeneralOffer(), VALUE, TEXT);

							dvM_MysteryPrize.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MysteryPrize).ElementVisibility;
							dvM_SweepStakes.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.SweepStakes).ElementVisibility;
							dvM_Entries.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Entries).ElementVisibility;

							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtMiscBilldept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									  ? string.Empty
									  : Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								ddlMiscGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";

								hdnbarcode.Value = txtMiscGenOfferBarcode.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);

								if (dvM_MysteryPrize.Visible)
									txtMiscMysterypPrize.Text = objPanelType.Rows[0]["MysteryPrize"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["MysteryPrize"]);
								if (dvM_SweepStakes.Visible)
									txtMiscSweepStakes.Text = objPanelType.Rows[0]["SweepTakes"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["SweepTakes"]);
								if (dvM_Entries.Visible)
									txtMiscEntry.Text = objPanelType.Rows[0]["Entries"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["Entries"]);
							}
							break;

						case PanelTypeEnum.SLOTDOLLAR:
							pnlSlotDoller.Visible = true;
							pnlHotel.Visible =
								pnlFood.Visible =
									pnlPromotion.Visible =
										pnlGaming.Visible =
											pnlAmenities.Visible = pnlEvents.Visible = pnlTournament.Visible = pnlMisc.Visible = pnlPromo.Visible = false;

							dvS_GeneralOffer.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GeneralOffer).ElementVisibility;
							if (dvS_GeneralOffer.Visible)
								BindGeneralOffer(ddlSlotGenOffer, listGeneralOffer(), VALUE, TEXT);

							dvS_RequireOfferRedemption.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.RequireOfferRedemption).ElementVisibility;
							dvS_EarnPoints.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EarnPoints).ElementVisibility;
							dvS_EbonusCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EbonusCode).ElementVisibility;
							dvS_DaysToExpire.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.DaysToExpire).ElementVisibility;
							dvS_DaysToQualify.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.DaysToQualify).ElementVisibility;
							dvS_PlayAmount.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.PlayAmount).ElementVisibility;
							dvS_GetAmount.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.GetAmount).ElementVisibility;
							dvS_CreditType.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.CreditType).ElementVisibility;
							dvS_PINRequired.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.PINRequired).ElementVisibility;
							dvS_Increment.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.Increment).ElementVisibility;

							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtSlotBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								if (dvS_GeneralOffer.Visible)
									ddlSlotGenOffer.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";

								hdnbarcode.Value = txtSlotGenOfferBarcode.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);
								if (dvS_RequireOfferRedemption.Visible)
									ddlSlotOfferRedemp.SelectedValue = objPanelType.Rows[0]["ReqOfferRedemption"] == DBNull.Value
										? string.Empty
										: Convert.ToInt32(objPanelType.Rows[0]["ReqOfferRedemption"]).ToString();
								//if (S_EarnPoints.Visible)
								//    txtSlotEarnPoint.Text = objPanelType.Rows[0]["EarnPoints"] == DBNull.Value
								//        ? string.Empty
								//        : Convert.ToString(objPanelType.Rows[0]["EarnPoints"]);
								if (dvS_EbonusCode.Visible)
									txtSlotEbonus.Text = objPanelType.Rows[0]["EBonusCode"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["EBonusCode"]);
								if (dvS_DaysToExpire.Visible)
									txtSlotDayExpire.Text = objPanelType.Rows[0]["DaysToExpire"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["DaysToExpire"]);
								if (dvS_DaysToQualify.Visible)
									txtSlotDayQualifier.Text = objPanelType.Rows[0]["DaysToQualify"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["DaysToQualify"]);
								if (dvS_PlayAmount.Visible)
									txtSlotPlayAmount.Text = objPanelType.Rows[0]["PlayAmount"] == DBNull.Value
										? string.Empty
										: Convert.ToString(Convert.ToInt32(objPanelType.Rows[0]["PlayAmount"]));
								if (dvS_GetAmount.Visible)
									txtGetAmount.Text = txtOfferAmount.Text;
								//if (S_CreditType.Visible)
								//    txtSlotCredit.Text = objPanelType.Rows[0]["CreditType"] == DBNull.Value
								//        ? string.Empty
								//        : String.Format("{0:0.00}", objPanelType.Rows[0]["CreditType"]);
								if (dvS_PINRequired.Visible)
									ddlSlotPin.SelectedValue = objPanelType.Rows[0]["PIN"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["PIN"]).ToLower() == "false" ? ZERO : "1";
								if (dvS_Increment.Visible)
									txtSlotIncrement.Text = objPanelType.Rows[0]["Increment"] == DBNull.Value
										? string.Empty
										: Convert.ToString(Convert.ToInt32(objPanelType.Rows[0]["Increment"]));
							}
							break;
						case PanelTypeEnum.TOURNAMENT:
							pnlTournament.Visible = true;
							pnlHotel.Visible =
								pnlFood.Visible =
									pnlPromotion.Visible =
										pnlGaming.Visible =
											pnlAmenities.Visible = pnlEvents.Visible = pnlSlotDoller.Visible = pnlMisc.Visible = pnlPromo.Visible = false;
							if (StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
							{
								dvT_GeneralOffer.Visible = false;
								dvT_General_Offer_Barcode.Visible = false;
							}
							if (dvT_GeneralOffer.Visible)
								BindGeneralOffer(ddlTournament, listGeneralOffer(), VALUE, TEXT);

							dvT_EventCode.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.EventCode).ElementVisibility;
							dvT_MaxGuests.Visible = elementList.FirstOrDefault(x => x.ElementName == OfferPanelElements.MaxGuests).ElementVisibility;


							if (objPanelType != null && objPanelType.Rows.Count > 0)
							{
								txtTournamentBillDept.Text = objPanelType.Rows[0]["BillingDepartment"] == DBNull.Value
									? string.Empty
									: Convert.ToString(objPanelType.Rows[0]["BillingDepartment"]);
								if (dvT_EventCode.Visible)
									txtTourEventCode.Text = objPanelType.Rows[0]["EventCode"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["EventCode"]);
								if (dvT_MaxGuests.Visible)
									txtTourGuest.Text = objPanelType.Rows[0]["MaxGuests"] == DBNull.Value
										? string.Empty
										: Convert.ToString(objPanelType.Rows[0]["MaxGuests"]);

								ddlTournament.SelectedValue = Convert.ToString(objPanelType.Rows[0]["GeneralOffer"] == DBNull.Value
									 ? string.Empty
								 : Convert.ToString(objPanelType.Rows[0]["GeneralOffer"])).ToLower() == "false" ? ZERO : "1";
								hdnbarcode.Value = txtTournament.Text = objPanelType.Rows[0]["GeneralOfferBarcode"] == DBNull.Value ? string.Empty : Convert.ToString(objPanelType.Rows[0]["GeneralOfferBarcode"]);
							}
							break;
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Handles the Click event of the btnClose control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnClose_Click(object sender, EventArgs e)
		{
			try
			{
				if (hdnError.Value == SUCCESS)
				{
					ResetAll();
					Response.Redirect("ManageMasterOffers.aspx?cid=" + hdnCampaignID.Value + "&sid=" + hdnSegmentID.Value, false);
				}
				else
				{
					ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "Close();", true);
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlBookingtype control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlBookingtype_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlBookingtype.SelectedValue != ZERO)
			{
				txtBookingPhone.ReadOnly = false;
				txtBookingPhoneExt.ReadOnly = false;
				txtBookingPhone.RemoveCssClass(DISABLE_TEXT_BOX);
				txtBookingPhone.AddCssClass(FORM_CONTROL);
				txtBookingPhone.AddCssClass(NUMERIC);
				txtBookingPhoneExt.RemoveCssClass(DISABLE_TEXT_BOX);
				txtBookingPhoneExt.AddCssClass(FORM_CONTROL);
				txtBookingPhoneExt.AddCssClass(NUMERIC);
			}
			else
			{
				txtBookingPhone.ReadOnly = true;
				txtBookingPhoneExt.ReadOnly = true;
				txtBookingPhone.AddCssClass(FORM_CONTROL);
				txtBookingPhone.AddCssClass(DISABLE_TEXT_BOX);
				txtBookingPhoneExt.AddCssClass(FORM_CONTROL);
				txtBookingPhoneExt.AddCssClass(DISABLE_TEXT_BOX);
				txtBookingPhone.Text = string.Empty;
				txtBookingPhoneExt.Text = string.Empty;
			}
		}
		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlHotelGenOffer control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlHotelGenOffer_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlHotelGenOffer.SelectedValue != ZERO)
			{
				txtHotelGenBarcode.ReadOnly = false;

				txtHotelGenBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtHotelGenBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtHotelGenBarcode.ReadOnly = true;
				txtHotelGenBarcode.AddCssClass(FORM_CONTROL);
				txtHotelGenBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtHotelGenBarcode.Text = string.Empty;

			}
		}
		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlFoodGenOffer control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlFoodGenOffer_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlFoodGenOffer.SelectedValue != ZERO)
			{
				txtFoodGenBarcode.ReadOnly = false;

				txtFoodGenBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtFoodGenBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtFoodGenBarcode.ReadOnly = true;
				txtFoodGenBarcode.AddCssClass(FORM_CONTROL);
				txtFoodGenBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtFoodGenBarcode.Text = string.Empty;

			}
		}
		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlGameGenOffer control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlGameGenOffer_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlGameGenOffer.SelectedValue != ZERO)
			{
				txtGameGenOffeBarcode.ReadOnly = false;
				txtGameGenOffeBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtGameGenOffeBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtGameGenOffeBarcode.ReadOnly = true;
				txtGameGenOffeBarcode.AddCssClass(FORM_CONTROL);
				txtGameGenOffeBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtGameGenOffeBarcode.Text = string.Empty;

			}
		}
		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlAmentyGenOffer control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlAmentyGenOffer_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlAmentyGenOffer.SelectedValue != ZERO)
			{
				txtAmentyGenOfferBarcode.ReadOnly = false;
				txtAmentyGenOfferBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtAmentyGenOfferBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtAmentyGenOfferBarcode.ReadOnly = true;
				txtAmentyGenOfferBarcode.AddCssClass(FORM_CONTROL);
				txtAmentyGenOfferBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtAmentyGenOfferBarcode.Text = string.Empty;

			}
		}


		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlPromoGenOffer control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlPromoGenOffer_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlPromoGenOffer.SelectedValue != ZERO)
			{
				txtPromoGenOfferBarcode.ReadOnly = false;
				txtPromoGenOfferBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtPromoGenOfferBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtPromoGenOfferBarcode.ReadOnly = true;
				txtPromoGenOfferBarcode.AddCssClass(FORM_CONTROL);
				txtPromoGenOfferBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtPromoGenOfferBarcode.Text = string.Empty;

			}
		}
		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlSlotGenOffer control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlSlotGenOffer_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlSlotGenOffer.SelectedValue != ZERO)
			{
				txtSlotGenOfferBarcode.ReadOnly = false;
				txtSlotGenOfferBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtSlotGenOfferBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtSlotGenOfferBarcode.ReadOnly = true;
				txtSlotGenOfferBarcode.AddCssClass(FORM_CONTROL);
				txtSlotGenOfferBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtSlotGenOfferBarcode.Text = string.Empty;

			}
		}
		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlMiscGenOffer control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlMiscGenOffer_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlMiscGenOffer.SelectedValue != ZERO)
			{
				txtMiscGenOfferBarcode.ReadOnly = false;
				txtMiscGenOfferBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtMiscGenOfferBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtMiscGenOfferBarcode.ReadOnly = true;
				txtMiscGenOfferBarcode.AddCssClass(FORM_CONTROL);
				txtMiscGenOfferBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtMiscGenOfferBarcode.Text = string.Empty;

			}
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlEvents_ control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlEvents__SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlEvents.SelectedValue != ZERO)
			{
				txtEvents.ReadOnly = false;
				txtEvents.RemoveCssClass(DISABLE_TEXT_BOX);
				txtEvents.AddCssClass(FORM_CONTROL);
			}
			else
			{
				txtEvents.ReadOnly = true;
				txtEvents.AddCssClass(FORM_CONTROL);
				txtEvents.AddCssClass(DISABLE_TEXT_BOX);
				txtEvents.Text = string.Empty;
			}
		}
		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlTournament_ control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlTournament__SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlTournament.SelectedValue != ZERO)
			{
				txtTournament.ReadOnly = false;
				txtTournament.RemoveCssClass(DISABLE_TEXT_BOX);
				txtTournament.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtTournament.ReadOnly = true;
				txtTournament.AddCssClass(FORM_CONTROL);
				txtTournament.AddCssClass(DISABLE_TEXT_BOX);
				txtTournament.Text = string.Empty;

			}
		}



		/// <summary>
		/// Handles the Click event of the btnPropertyChanged control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnPropertyChanged_Click(object sender, EventArgs e)
		{
			try
			{
				LoadDisclaimer();
				BindRevenue();
				DisplayOfferRevenueCenter(OfferID);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Binds the revenue.
		/// </summary>
		protected void BindRevenue()
		{
			var chklist = chklstproperties.SelectedValue.ToString();
			var chklistArray = chklist.Split(COMMA_SPLIT);
			bool isPropertyGroup = false;

			foreach (string t in chklistArray)
			{
				if ((Convert.ToString(t)).Contains(PG_))
					isPropertyGroup = true;
			}

			if (chklstproperties.SelectedValue.Length > 3)
			{
				_locationTypeList = terminalOfferManager.GetActiveTerminalGroupListData(chklstproperties.SelectedValue.Remove(0, 3), isPropertyGroup);
			}
			else
			{
				_locationTypeList = terminalOfferManager.GetActiveTerminalGroupListData(chklstproperties.SelectedValue, isPropertyGroup);
			}

			Session[PROPERTY_TYPE_LISTS] = _locationTypeList;
		}

		/// <summary>
		/// Enabales the content of the disable bco.
		/// </summary>
		/// <param name="IsBCOEnabled">if set to <c>true</c> [is bco enabled].</param>
		protected void EnabaleDisableBCOContent(bool IsBCOEnabled)
		{
			trRowBCO.Visible = IsBCOEnabled;
			dvH_YieldRank.Visible = IsBCOEnabled;
			dvH_ResnetCode.Visible = IsBCOEnabled;


			dvP_MysteryPrize.Visible = IsBCOEnabled;
			dvM_MysteryPrize.Visible = IsBCOEnabled;
			dvP_SweepStakes.Visible = IsBCOEnabled;
			dvM_SweepStakes.Visible = IsBCOEnabled;
			dvM_Entries.Visible = IsBCOEnabled;
			dvP_Entries.Visible = IsBCOEnabled;
			dvE_EventCode.Visible = IsBCOEnabled;
			dvT_EventCode.Visible = IsBCOEnabled;
			dvE_MaxGuests.Visible = IsBCOEnabled;
			dvT_MaxGuests.Visible = IsBCOEnabled;
			if (ddlOfferType.SelectedItem.Text.ToString().Trim().ToUpper().Replace(" ", string.Empty) == OfferPanelElements.Multiplier.ToString())
				dvF_GroupCode.Visible = IsBCOEnabled;

			dvS_RequireOfferRedemption.Visible = IsBCOEnabled;
			dvS_EarnPoints.Visible = IsBCOEnabled;
			dvS_EbonusCode.Visible = IsBCOEnabled;
			dvS_CreditType.Visible = IsBCOEnabled;
			dvS_DaysToExpire.Visible = IsBCOEnabled;
			dvS_DaysToQualify.Visible = IsBCOEnabled;

			dvS_PlayAmount.Visible = IsBCOEnabled;
			dvS_GetAmount.Visible = IsBCOEnabled;
			dvS_PINRequired.Visible = IsBCOEnabled;
			dvS_Increment.Visible = IsBCOEnabled;


		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlStatus control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (_CampaignStatus && ddlStatus.SelectedValue == "1")
				btnSave.Enabled = false;
			else
				btnSave.Enabled = true;

		}
		/// <summary>
		/// Enables the disable.
		/// </summary>
		/// <param name="Enable">if set to <c>true</c> [enable].</param>
		private void EnableDisable(bool Enable)
		{
			txtOfferName.Enabled = Enable;
			ddlStatus.Enabled = Enable;
			txtOfferCode.Enabled = Enable;
			chklstproperties.Enabled = Enable;
			ddlOfferType.Enabled = Enable;
			ddlOfferSubType.Enabled = Enable;
			txtOfferAmount.Enabled = Enable;
			txtStartDate.Enabled = Enable;
			txtStarttime.Enabled = Enable;
			txtEndDate.Enabled = Enable;
			txtEndTime.Enabled = Enable;
			ChkSunday.Enabled = Enable;
			ChkMonday.Enabled = Enable;
			ChkThursday.Enabled = Enable;
			ChkWednesday.Enabled = Enable;
			ChkTuesday.Enabled = Enable;
			ChkFriday.Enabled = Enable;
			ChkSaturday.Enabled = Enable;
			chkPrintable.Enabled = Enable;
			chkReserve.Enabled = Enable;
			chkPartialRedemptions.Enabled = Enable;
			txtOfferDescription.Enabled = Enable;
			txtAlternateOfferDescription.Enabled = Enable;
			ddlDisclaimer.Enabled = Enable;
			chkLstDistChannel.Enabled = Enable;
			masterPanel.Enabled = Enable;
			ddlBcoPackage.Enabled = Enable;
			ddlBcoProgram.Enabled = Enable;
			txtFriendlyName.Enabled = Enable;
			txtFriendlydate.Enabled = Enable;
			txtFriendlyDescription.Enabled = Enable;
			PostingDateDiv.Disabled = !Enable;
			FinalDateDiv.Disabled = !Enable;
			txtBCOdisclaimer.Enabled = Enable;
			ddlBookingtype.Enabled = Enable;
			txtBookingPhone.Enabled = Enable;
			txtBookingPhoneExt.Enabled = Enable;
			chkbarCode.Enabled = Enable;
			chkPrintfromBCO.Enabled = Enable;
			chkDispalyAtBco.Enabled = Enable;
			chkOnlineOnly.Enabled = Enable;
			btnSave.Enabled = Enable;

		}

		/// <summary>
		/// Handles the Click event of the btnAddInclude control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
		protected void btnAddInclude_Click(object sender, EventArgs e)
		{
			MoveIncludeItems(true);
		}

		/// <summary>
		/// Handles the Click event of the btnNotIncludedSearch control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
		protected void btnNotIncludedSearch_Click(object sender, ImageClickEventArgs e)
		{
			if (Request.QueryString[OID] != string.Empty && Request.QueryString[OID] != null)
			{
				ofrMasterId = Convert.ToInt64(Request.QueryString[OID]);
				DisplayOfferRevenueCenter(ofrMasterId, "NotIncluded");
			}
			else
			{
				DisplayOfferRevenueCenter(OfferID, "NotIncluded");
			}
		}

		/// <summary>
		/// Handles the Click event of the btnIncludedSearch control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
		protected void btnIncludedSearch_Click(object sender, ImageClickEventArgs e)
		{
			if (Request.QueryString[OID] != string.Empty && Request.QueryString[OID] != null)
			{
				ofrMasterId = Convert.ToInt64(Request.QueryString[OID]);
				DisplayOfferRevenueCenter(ofrMasterId, "Included");
			}
			else
			{
				DisplayOfferRevenueCenter(OfferID, "Included");
			}
		}

		/// <summary>
		/// Handles the Click event of the btnAddAlInclude control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
		protected void btnAddAlInclude_Click(object sender, EventArgs e)
		{
			MoveAllIncludeItems(true);

		}

		/// <summary>
		/// Handles the Click event of the btnRemoveInclude control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
		protected void btnRemoveInclude_Click(object sender, EventArgs e)
		{
			MoveIncludeItems(false);
		}

		/// <summary>
		/// Handles the Click event of the btnRemoveAllInclude control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
		protected void btnRemoveAllInclude_Click(object sender, EventArgs e)
		{
			MoveAllIncludeItems(false);
		}

		/// <summary>
		/// Moves the include items.
		/// </summary>
		/// <param name="isAdd">if set to <c>true</c> [is add].</param>
		private void MoveIncludeItems(bool isAdd)
		{
			try
			{
				if (isAdd)// means if you add items to the right box
				{
					for (int i = LstNonselectedsites.Items.Count - 1; i >= 0; i--)
					{
						if (LstNonselectedsites.Items[i].Selected)
						{
							lstselectedSites.Items.Add(LstNonselectedsites.Items[i]);
							lstselectedSites.ClearSelection();
							LstNonselectedsites.Items.Remove(LstNonselectedsites.Items[i]);
						}
					}
				}

				else // means if you remove items from the right box and add it back to the left box
				{
					for (int i = lstselectedSites.Items.Count - 1; i >= 0; i--)
					{
						if (lstselectedSites.Items[i].Selected)
						{
							LstNonselectedsites.Items.Add(lstselectedSites.Items[i]);
							LstNonselectedsites.ClearSelection();
							lstselectedSites.Items.Remove(lstselectedSites.Items[i]);
						}

					}
				}

				string strTerminalID = string.Empty;
				foreach (ListItem li in lstselectedSites.Items)
				{
					strTerminalID += li.Value;
					strTerminalID += COMMA_NOSPACE;
				}
				if (strTerminalID.Length != 0)
				{
					btnSave.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Moves all include items.
		/// </summary>
		/// <param name="isAddAll">if set to <c>true</c> [is add all].</param>
		private void MoveAllIncludeItems(bool isAddAll)
		{
			try
			{
				if (isAddAll)// means if you add ALL items to the right box
				{
					for (int i = LstNonselectedsites.Items.Count - 1; i >= 0; i--)
					{
						lstselectedSites.Items.Add(LstNonselectedsites.Items[i]);
						lstselectedSites.ClearSelection();
						LstNonselectedsites.Items.Remove(LstNonselectedsites.Items[i]);

					}

				}
				else // means if you remove ALL items from the right box and add it back to the left box
				{
					for (int i = lstselectedSites.Items.Count - 1; i >= 0; i--)
					{
						LstNonselectedsites.Items.Add(lstselectedSites.Items[i]);
						LstNonselectedsites.ClearSelection();
						lstselectedSites.Items.Remove(lstselectedSites.Items[i]);

					}
				}

				string strTerminalID = string.Empty;
				foreach (ListItem li in lstselectedSites.Items)
				{
					strTerminalID += li.Value;
					strTerminalID += COMMA_NOSPACE;
				}
				if (strTerminalID.Length != 0)
				{
					btnSave.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Displays the offer revenue center.
		/// </summary>
		/// <param name="BaseOfferID">The base offer identifier.</param>
		/// <param name="SearchFilter">The search filter.</param>
		private void DisplayOfferRevenueCenter(long BaseOfferID, string SearchFilter = "")
		{
			long PropId = 0;
			long OfferID = 0;
			if (chklstproperties.SelectedValue != ZERO)
			{
				var chklist = chklstproperties.SelectedValue.ToString();
				var chklistArray = chklist.Split(COMMA_SPLIT);
				bool isPropertyGroup = false;

				foreach (string t in chklistArray)
				{
					if ((Convert.ToString(t)).Contains(PG_))
						isPropertyGroup = true;
				}

				PropId = Convert.ToInt64(chklstproperties.SelectedValue.Remove(0, 3));
				OfferID = Convert.ToInt64(Request.QueryString[OID]);

				if (OfferID > 0)
					_locationList = terminalOfferManager.GetTerminalOfferGroupsByID(OfferID, PropId, isPropertyGroup);
				else
					_locationList = terminalOfferManager.GetTerminalOfferGroupsByID(BaseOfferID, PropId, isPropertyGroup);

				_addedLocationList = new List<TerminalGroup>();
				_removedLocationList = new List<TerminalGroup>();
				Session["PropertyList"] = _locationList;
				Session["AddedPropertyList"] = _addedLocationList;
				Session["RemovedPropertyList"] = _removedLocationList;
				DisplayLocation(SearchFilter);
			}
		}

		/// <summary>
		/// Displays the location.
		/// </summary>
		/// <param name="SearchFilter">The search filter.</param>
		private void DisplayLocation(string SearchFilter = "")
		{
			BindRevenue();
			_locationTypeList = (List<TerminalGroup>)Session[PROPERTY_TYPE_LISTS];
			List<TerminalGroup> list2 = new List<TerminalGroup>();
			foreach (TerminalGroup one in _locationList)
			{
				list2.Add(new TerminalGroup() { OfferID = one.OfferID, TerminalGroupID = one.TerminalGroupID, GroupName = one.GroupName }); //
			}
			list2.AddRange(_addedLocationList);
			foreach (TerminalGroup one in _removedLocationList)
			{
				list2.Remove(list2.Find(x => x.TerminalGroupID == one.TerminalGroupID));
			}

			List<TerminalGroup> list1 = new List<TerminalGroup>();
			//list1.AddRange(_locationTypeList.FindAll(x=>x.PropertyID.ToString()==ddlProperty.SelectedValue));
			list1.AddRange(_locationTypeList);
			foreach (TerminalGroup one in list2)
			{
				list1.Remove(list1.Find(x => x.TerminalGroupID == one.TerminalGroupID));
			}

			if (SearchFilter == "NotIncluded")
			{
				list1 = list1.FindAll(x => x.GroupName.ToLower().Contains(txtNotIncludedSearch.Text.ToLower()));
			}
			if (SearchFilter == "Included")
			{
				list2 = list2.FindAll(x => x.GroupName.ToLower().Contains(txtIncludeRoleSearch.Text.ToLower()));
			}

			LstNonselectedsites.DataSource = list1;
			LstNonselectedsites.DataBind();
			lstselectedSites.DataSource = list2;
			lstselectedSites.DataBind();
		}

		/// <summary>
		/// Gets the not included search.
		/// </summary>
		private void GetNotIncludedSearch()
		{

		}


		/// <summary>
		/// Saves the revenue center mapping.
		/// </summary>
		/// <param name="OfferMasterID">The offer master identifier.</param>
		/// <returns>System.Int64.</returns>
		private long SaveRevenueCenterMapping(long OfferMasterID)
		{
			long ID = 0;
			string userName = string.Empty;
			SessionInfo objgetSessionInfo = new SessionInfo();
			objgetSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
			userName = objgetSessionInfo.LoginName;

			OfferTerminalGroupXRef offerTerminalGroupXRef = new OfferTerminalGroupXRef();
			offerTerminalGroupXRef.terminalGroup = new TerminalGroup();
			offerTerminalGroupXRef.OfferMasterId = OfferMasterID;

			string strTerminalID = string.Empty;
			foreach (ListItem li in lstselectedSites.Items)
			{
				strTerminalID += li.Value;
				strTerminalID += COMMA_NOSPACE;
			}
			if (strTerminalID.Length != 0)
				offerTerminalGroupXRef.terminalGroup.TerminalIDs = strTerminalID.Remove(strTerminalID.Length - 1);
			else
				offerTerminalGroupXRef.terminalGroup.TerminalIDs = string.Empty;

			ID = terminalOfferManager.InsertOfferTerminalGroups(offerTerminalGroupXRef);

			if (ID != 0)
			{

				if (ID != -1)
				{
					LstNonselectedsites.Items.Clear();
					lstselectedSites.Items.Clear();
				}
			}

			return ID;
		}


		/// <summary>
		/// Generals the offer barcode show hide.
		/// </summary>
		private void GeneralOfferBarcodeShowHide()
		{
			if (ddlHotelGenOffer.SelectedIndex > 0)
			{
				txtHotelGenBarcode.ReadOnly = false;
				txtHotelGenBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtHotelGenBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtHotelGenBarcode.ReadOnly = true;
				txtHotelGenBarcode.AddCssClass(FORM_CONTROL);
				txtHotelGenBarcode.AddCssClass(DISABLE_TEXT_BOX);

				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
				txtPromoGenBarcode.Text = string.Empty;

			}

			if (ddlFoodGenOffer.SelectedValue != ZERO)
			{
				txtFoodGenBarcode.ReadOnly = false;
				txtFoodGenBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtFoodGenBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtFoodGenBarcode.ReadOnly = true;
				txtFoodGenBarcode.AddCssClass(FORM_CONTROL);
				txtFoodGenBarcode.AddCssClass(DISABLE_TEXT_BOX);

				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
				txtPromoGenBarcode.Text = string.Empty;
			}

			if (ddlPromoGenOffer.SelectedValue != ZERO)
			{
				txtPromoGenOfferBarcode.ReadOnly = false;
				txtPromoGenOfferBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtPromoGenOfferBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtPromoGenOfferBarcode.ReadOnly = true;
				txtPromoGenOfferBarcode.AddCssClass(FORM_CONTROL);
				txtPromoGenOfferBarcode.AddCssClass(DISABLE_TEXT_BOX);

				txtPromoGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
			}

			if (ddlPromoGeneralOffer.SelectedValue != ZERO)
			{
				txtPromoGenBarcode.ReadOnly = false;
				txtPromoGenBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtPromoGenBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtPromoGenBarcode.ReadOnly = true;
				txtPromoGenBarcode.AddCssClass(FORM_CONTROL);
				txtPromoGenBarcode.AddCssClass(DISABLE_TEXT_BOX);

				txtPromoGenOfferBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
			}

			if (ddlAmentyGenOffer.SelectedValue != ZERO)
			{
				txtAmentyGenOfferBarcode.ReadOnly = false;
				txtAmentyGenOfferBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtAmentyGenOfferBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtAmentyGenOfferBarcode.ReadOnly = true;
				txtAmentyGenOfferBarcode.AddCssClass(FORM_CONTROL);
				txtAmentyGenOfferBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtAmentyGenOfferBarcode.Text = string.Empty;

			}
			if (ddlGameGenOffer.SelectedValue != ZERO)
			{
				txtGameGenOffeBarcode.ReadOnly = false;
				txtGameGenOffeBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtGameGenOffeBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtGameGenOffeBarcode.ReadOnly = true;
				txtGameGenOffeBarcode.AddCssClass(FORM_CONTROL);
				txtGameGenOffeBarcode.AddCssClass(DISABLE_TEXT_BOX);

				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
				txtPromoGenBarcode.Text = string.Empty;

			}

			if (ddlSlotGenOffer.SelectedValue != ZERO)
			{
				txtSlotGenOfferBarcode.ReadOnly = false;
				txtSlotGenOfferBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtSlotGenOfferBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtSlotGenOfferBarcode.ReadOnly = true;
				txtSlotGenOfferBarcode.AddCssClass(FORM_CONTROL);
				txtSlotGenOfferBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
				txtPromoGenBarcode.Text = string.Empty;


			}
			if (ddlMiscGenOffer.SelectedValue != ZERO)
			{
				txtMiscGenOfferBarcode.ReadOnly = false;
				txtMiscGenOfferBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtMiscGenOfferBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtMiscGenOfferBarcode.ReadOnly = true;
				txtMiscGenOfferBarcode.AddCssClass(FORM_CONTROL);
				txtMiscGenOfferBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
				txtPromoGenBarcode.Text = string.Empty;

			}

			if (ddlEvents.SelectedValue != ZERO)
			{
				txtEvents.ReadOnly = false;
				txtEvents.RemoveCssClass(DISABLE_TEXT_BOX);
				txtEvents.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtEvents.ReadOnly = true;
				txtEvents.AddCssClass(FORM_CONTROL);
				txtEvents.AddCssClass(DISABLE_TEXT_BOX);
				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
				txtPromoGenBarcode.Text = string.Empty;

			}
			if (ddlTournament.SelectedValue != ZERO)
			{
				txtTournament.ReadOnly = false;
				txtTournament.RemoveCssClass(DISABLE_TEXT_BOX);
				txtTournament.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtTournament.ReadOnly = true;
				txtTournament.AddCssClass(FORM_CONTROL);
				txtTournament.AddCssClass(DISABLE_TEXT_BOX);
				txtHotelGenBarcode.Text = string.Empty;
				txtFoodGenBarcode.Text = string.Empty;
				txtAmentyGenOfferBarcode.Text = string.Empty;
				txtGameGenOffeBarcode.Text = string.Empty;
				txtSlotGenOfferBarcode.Text = string.Empty;
				txtMiscGenOfferBarcode.Text = string.Empty;
				txtTournament.Text = string.Empty;
				txtEvents.Text = string.Empty;
				txtPromoGenBarcode.Text = string.Empty;

			}
		}
		/// <summary>
		/// Handles the CheckedChanged event of the rtbExpirationDate control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void rtbExpirationDate_CheckedChanged(object sender, EventArgs e)
		{

			if (rtbExpirationDate.Checked && !rtbExpirationHours.Checked)
			{
				ExpirationControlsEnableDisable(RTB_EXPIRATION_DATE);
			}
			else
			{
				ExpirationControlsEnableDisable(RTB_EXPIRATION_HOURS);
			}
		}

		/// <summary>
		/// Handles the CheckedChanged event of the rtbExpirationHours control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void rtbExpirationHours_CheckedChanged(object sender, EventArgs e)
		{

			if (rtbExpirationHours.Checked && !rtbExpirationDate.Checked)
			{
				ExpirationControlsEnableDisable("rtbExpirationHours");
			}
			else
			{
				ExpirationControlsEnableDisable(RTB_EXPIRATION_DATE);
			}
		}

		/// <summary>
		/// Expirations the controls enable disable.
		/// </summary>
		/// <param name="enabledButtonName">Name of the enabled button.</param>
		private void ExpirationControlsEnableDisable(string enabledButtonName)
		{
			txtDaysOrHours.Text = string.Empty;
			txtExpirationDate.Text = string.Empty;
			txtExpirationTime.Text = string.Empty;
			if (enabledButtonName == RTB_EXPIRATION_DATE)
			{
				ddlExpiry.Enabled = false;
				txtDaysOrHours.Enabled = false;
				txtExpirationTime.Enabled = true;
				txtExpirationDate.Enabled = true;
				rtbExpirationDate.Checked = true;
				rtbExpirationHours.Checked = false;
			}
			else
			{
				ddlExpiry.Enabled = true;
				txtDaysOrHours.Enabled = true;
				txtExpirationTime.Enabled = false;
				txtExpirationDate.Enabled = false;
				rtbExpirationHours.Checked = true;
				rtbExpirationDate.Checked = false;
			}
		}

		protected void ddlPromoGeneralOffer_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ddlPromoGeneralOffer.SelectedValue != ZERO)
			{
				txtPromoGenBarcode.ReadOnly = false;

				txtPromoGenBarcode.RemoveCssClass(DISABLE_TEXT_BOX);
				txtPromoGenBarcode.AddCssClass(FORM_CONTROL);

			}
			else
			{
				txtPromoGenBarcode.ReadOnly = true;
				txtPromoGenBarcode.AddCssClass(FORM_CONTROL);
				txtPromoGenBarcode.AddCssClass(DISABLE_TEXT_BOX);
				txtPromoGenBarcode.Text = string.Empty;

			}
		}

		private List<OfferDetails> ShowErrorForPrivateOffer(ref string message)
		{

			bool isPrivateOfferExists = false;
			SegmentID = Convert.ToInt64(hdnSegmentID.Value);
			string modeValue = hdnMode.Value;
			List<OfferDetails> list = manager.GetMasterOffersListBySegmentID(SegmentID);
			isPrivateOfferExists = list.Any(x => x.IsPrivate.Value);

			if ((modeValue.Equals(ADD, StringComparison.InvariantCultureIgnoreCase) || modeValue.Equals(Copy, StringComparison.InvariantCultureIgnoreCase)) && list.Count > 0 && ((chkIsPrivate.Checked && !isPrivateOfferExists) || (!chkIsPrivate.Checked && isPrivateOfferExists)))
			{
				message = Localize("PRIVATE_NON_PRIVATE_MSG");
			}
			else if (string.Equals(modeValue, VIEW) && list.Count > 1 && ((chkIsPrivate.Checked && !isPrivateOfferExists) || (!chkIsPrivate.Checked && isPrivateOfferExists)))
			{
				message = Localize("PRIVATE_NON_PRIVATE_MSG");
			}
			return list;
		}
	}
}
