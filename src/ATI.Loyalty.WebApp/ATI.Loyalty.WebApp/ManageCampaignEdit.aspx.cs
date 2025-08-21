using System.Data;
using System.Globalization;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Rewards.DAL;
using System.Text.RegularExpressions;
using BUSINESS.DAL;
using System.Text;
using System.Collections;
using System.Reflection;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
	public partial class ManageCampaignEdit : BasePage
	{
		SessionInfo _objSessionInfo = new SessionInfo();
		GroupPermissionInfo _objGroupPermission;
		private readonly CampaignManagementManager _manager = new CampaignManagementManager();
		private CampaignManagementManager manager = new CampaignManagementManager();
		CampaignEmailsNotification objCampaignEmailNotification = new CampaignEmailsNotification();
		List<CampaignEmailsNotification> dsEmail = null;

		string StatusMode = string.Empty;

		#region Private Constants
		private const string NAME = "Name";
		private const string APPROVED = "Approved";
		private const string ACTIVE = "Active";
		private const string SUSPENDED = "Suspended";
		private const string NOT_APPROVED = "Not Approved";
		private const string ID_TEXT = "ID";
		private const string NEW = "New";
		private const string PENDING = "Pending";
		private const string INSERT = "insert";
		private const string COPY = "Copy";
		private const string Id = "Id";
		private const string AUTHORIZATION = "AUTHORIZATION";
		private const string SUCCESS_MESSAGE = "SuccessMessage";
		private const string DEFAULT_PROP = "DefaultProp";
		private const string SAVED_CAMPAIGN_ID = "SavedCampaignId";
		private const string New_Campaign_Name = "New Campaign";
		private const string KIOSK_DISTRIBUTION_CHANNEL = "KIOSK";
		private const string BCO_DISTRIBUTION_CHANNEL = "BCO";
		#endregion

		#region ViewState, Memebers, variables
		long CampaignId
		{
			get { return (long)ViewState["CampaignId"]; }
			set { ViewState["CampaignId"] = value; }
		}

		string Mode
		{
			get { return (string)ViewState["Mode"]; }
			set { ViewState["Mode"] = value; }
		}
		string CopyType
		{
			get { return (string)ViewState["CopyType"]; }
			set { ViewState["CopyType"] = value; }
		}

		bool IsCampaignActive
		{
			get { return ViewState["IsCampaignActive"] != null && (bool)ViewState["IsCampaignActive"]; }
			set { ViewState["IsCampaignActive"] = value; }
		}

		bool IsCampaignSuspended
		{
			get { return ViewState["IsCampaignSuspended"] != null && (bool)ViewState["IsCampaignSuspended"]; }
			set { ViewState["IsCampaignSuspended"] = value; }
		}
		bool IsCampaignInactive
		{
			get { return ViewState["IsCampaignInactive"] != null && (bool)ViewState["IsCampaignInactive"]; }
			set { ViewState["IsCampaignInactive"] = value; }
		}
		bool IsCampaignExpired
		{
			get { return ViewState["IsCampaignExpired"] != null && (bool)ViewState["IsCampaignExpired"]; }
			set { ViewState["IsCampaignExpired"] = value; }
		}

		bool IsDeployed
		{
			get { return ViewState["IsDeployed"] != null ? (bool)ViewState["IsDeployed"] : false; }
			set { ViewState["IsDeployed"] = value; }
		}

		bool IsImport
		{
			get { return ViewState["IsImport"] != null ? (bool)ViewState["IsImport"] : false; }
			set { ViewState["IsImport"] = value; }
		}

		public List<CampaignBCOPackage> BcoPackages
		{
			get { return ViewState["BCOPackages"] != null ? (List<CampaignBCOPackage>)ViewState["BCOPackages"] : null; }
			set { ViewState["BCOPackages"] = value; }
		}

		public FileUpload FileUploadDocument
		{
			get { return Session["FileUploadDocument"] != null ? (FileUpload)Session["FileUploadDocument"] : new FileUpload(); }
			set { Session["FileUploadDocument"] = value; }
		}
		public FileUpload FileUploadImage
		{
			get { return Session["FileUploadImage"] != null ? (FileUpload)Session["FileUploadImage"] : new FileUpload(); }
			set { Session["FileUploadImage"] = value; }
		}

		int CampaignStatusId
		{
			get { return (int)ViewState["CampaignStatusId"]; }
			set { ViewState["CampaignStatusId"] = value; }
		}

		#endregion

		#region Page Events
		public string GetDetail(string id, string text)
		{
			return string.Format("#{0}{1}", text, id);
		}

		/// <summary>
		/// Handles the Load event of the Page control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				
				if (Session["GROUPPERMISSIONS"] != null)
					_objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

				if (!_objGroupPermission.UPDATECAMPAIGN)
				{
					btnSave.Enabled = false;
				}
				if (!_objGroupPermission.EDITEMAILNOTIFICATIONS)
				{
					btnEmailNotification.Visible = false;
				}


                if (this.ValidatePageOnInitialization("VIEWCAMPAIGN,UPDATECAMPAIGN", "MANAGE CAMPAIGN", ref _objSessionInfo, ref _objGroupPermission, CommonPopup))
                {
                    if (Request.QueryString["Campid"] != "" && Request.QueryString["Campid"] != null)
					{
						if (_objGroupPermission.CAMPAIGNIMAGEVIEW)
						{
							btnCampaignImage.Enabled = true;
						}
						if (_objGroupPermission.CAMPAIGNDOCUMENTVIEW)
						{
							btnCampaignDocument.Enabled = true;
						}


						btnRemovePlayers.Enabled = false;
						btnRemoveAllPlayer.Enabled = false;
						CampaignId = Convert.ToInt64(Request.QueryString["Campid"]);
						var dsCampaignDetails = _manager.GetCampaignDetails(CampaignId);
						if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0)
						{
							string CampaignStatus = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignStatus"]);
							if ((CampaignStatus != "") && (CampaignStatus.ToLower() != "expired") && (CampaignStatus.ToLower() != "inactive") && (CampaignStatus.ToLower() != "suspended"))
							{
								if (!(!_objGroupPermission.EDITCAMPAIGNSTATUS && (CampaignStatus.Equals(ACTIVE, StringComparison.InvariantCultureIgnoreCase))) && _objGroupPermission.REMOVEPLAYER)
								{
									btnRemovePlayer.Enabled = true;
									btnRemoveAllPlayer.Enabled = true;
								}
							}
						}
					}


					lblMessage.Text = "";

					#region Is Not Postback

					if (!IsPostBack)
					{
						CampaignId = 0;
						ViewState["SavedCampaignId"] = null;
						Mode = string.Empty;
						hdnRedirectionEnabled.Value = "0";
						if (Request.QueryString["Campid"] != "" && Request.QueryString["Campid"] != null)
						{
							CampaignId = Convert.ToInt64(Request.QueryString["Campid"]);
							GetBreadCrumb(CampaignId);
						}
						if (Request.QueryString["mode"] != "" && Request.QueryString["mode"] != null)
						{
							Mode = Convert.ToString(Request.QueryString["mode"]);
						}
						if (Request.QueryString["CopyType"] != "" && Request.QueryString["CopyType"] != null)
						{
							CopyType = Convert.ToString(Request.QueryString["CopyType"]);
						}
						StatusMode = string.Empty;
						StatusMode = Mode;
						BindDropDownData();
						if (Mode != "")
							BindStatus(StatusMode);
						else
							BindStatus("insert");

						if (Request.QueryString["mode"] == null)
						{
							btnViewCampaign.Enabled = false;
						}
						else
						{
							btnViewCampaign.Enabled = true;
							BindData();
							if (ddlStatus.SelectedItem.Text == "Active" || ddlStatus.SelectedItem.Text == "Suspended" || ddlStatus.SelectedItem.Text == "Inactive" || ddlStatus.SelectedItem.Text == "Expired")
							{
								IsCampaignActive = ddlStatus.SelectedItem.Text == "Active";
								IsCampaignSuspended = ddlStatus.SelectedItem.Text == "Suspended";
								IsCampaignInactive = ddlStatus.SelectedItem.Text == "Inactive";
								IsCampaignExpired = ddlStatus.SelectedItem.Text == "Expired";
								if (!_objGroupPermission.EDITCAMPAIGNSTATUS)
									ClearControls(false);
							}
							BindOffers();
							ddlStatus_SelectedIndexChanged(null, null);
							if (Mode == "Copy")
							{
								txtCampaignName.Text = New_Campaign_Name;
								txtCampaignCode.Text = string.Empty;
								txtStartDate.Text = string.Empty;
								txtStarttime.Text = string.Empty;
								txtEndDate.Text = string.Empty;
								txtEndTime.Text = string.Empty;
								txtVisibleBeforeDays.Text = string.Empty;
								btnSave.Text = "Save & Update Offers";
								btnCampaignOffer.Visible = false;
								ddlStatus.SelectedIndex = ddlStatus.Items.IndexOf(ddlStatus.Items.FindByText("New"));
								lblMessage.Text = string.Empty;
							}
							if (Request.QueryString["showoffer"] != null)
							{
								ScriptManager.RegisterStartupScript(this, GetType(), "showPopup", "showPopup('offer');", true);
							}
						}
						if (!_objGroupPermission.EDITCAMPAIGNSTATUS && (ddlStatus.SelectedItem.Text == "Suspended" || ddlStatus.SelectedItem.Text == "Inactive" || ddlStatus.SelectedItem.Text == "Expired" || ddlStatus.SelectedItem.Text == "Active"))
						{
							ClearControls(false);
							ddlStatus.Enabled = false;
							btnSave.Enabled = !IsCampaignSuspended && !IsCampaignExpired && !IsCampaignInactive && !IsCampaignActive;
							btnPackageSave.Enabled = false;
							btnAddBCOPackage.Enabled = false;
						}
						BindDropdownEmail();
					}

					#endregion
				}

					EnabaleDisableBcoContent(StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled);

					AuthorizeExt1.OnAuthorizationSuccessfull += DeployAuthrizationSuccess;
					AuthorizeExt1.UserControlCloseButtonClicked += DeployAuthrizationClose;
					objCampaignEmailNotification.CampaignID = CampaignId;
					dsEmail = _manager.GetCampaignEmailNotificationData(objCampaignEmailNotification);
				

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("Page_Load", "ManageCampaignEdit", ex.Message);
			}
		}

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion

        #region Controls Events
        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
		{
			try
			{
				Response.Redirect("ManageCampaigns.aspx", false);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnCancel_Click", "ManageCampaignEdit", ex.Message);
			}
		}

		/// <summary>
		/// Handles the Click event of the btnViewCampaign control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnViewCampaign_Click(object sender, EventArgs e)
		{
			try
			{
				Response.Redirect("ManageSegment.aspx?cid=" + CampaignId, false);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnViewCampaign_Click", "ManageCampaignEdit", ex.Message);
			}
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlprogramtype control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void ddlprogramtype_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				var ds = _manager.GetBCOProgram(Convert.ToInt64(ddlprogramtype.SelectedValue));
				ddlprogram.Items.Clear();
				if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
				{
					BindDropDown(ddlprogram, ds.Tables[0], "ID", "Name");
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("ddlprogramtype_SelectedIndexChanged", "ManageCampaignEdit", ex.Message);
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
				if (hdnRedirectionEnabled.Value == "1")
				{
					if (Convert.ToInt64(ViewState["SavedCampaignId"]) != 0)
					{
						long CampaignId = Convert.ToInt64(ViewState["CampaignId"]);
						Response.Redirect("ManageCampaignEdit.aspx?Campid=" + CampaignId + "&mode=View", false);
					}
				}
				ScriptManager.RegisterStartupScript(this, GetType(), "Close", "Close();", true);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnClose_Click", "ManageCampaignEdit", ex.Message);
			}
		}
		#endregion

		#region Custom Methods
		/// <summary>
		/// Gets the bread crumb.
		/// </summary>
		/// <param name="campaignId">The campaign identifier.</param>
		private void GetBreadCrumb(long campaignId)
		{
			try
			{
				var campaignDetail = _manager.GetCampaignDetails(campaignId);
				var campaignName = string.Empty;
				if (campaignDetail != null && campaignDetail.Tables.Count > 0)
				{
					campaignName = Convert.ToString(campaignDetail.Tables[0].Rows[0]["CampaignName"]);
				}
				dvBCCampaignEdit.InnerHtml = string.Format("<span><a class='breadcrumb' href='ManageCampaigns.aspx?cid={0}'>Campaigns</a></span>" +
												   "<span>  >>  </span><span><a class='breadcrumb'>{1}</a></span><span>  >>  Manage Campaign Add/Edit<span>"
													, campaignId.ToString(), campaignName);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetBreadCrumb", "ManageCampaignEdit", ex.Message);
			}
		}

		private void ClearControls(bool EnableDisableControls)
		{
			txtCampaignName.Enabled = EnableDisableControls;
			txtCampaignCode.Enabled = EnableDisableControls;
			ddlprogramtype.Enabled = EnableDisableControls;
			ddlprogram.Enabled = EnableDisableControls;
			txtStartDate.Enabled = EnableDisableControls;
			txtStarttime.Enabled = EnableDisableControls;
			txtEndDate.Enabled = EnableDisableControls;
			txtEndTime.Enabled = EnableDisableControls;
			txtVisibleBeforeDays.Enabled = EnableDisableControls;
			ddlreminderType.Enabled = EnableDisableControls;
			chkDistributionChannel.Enabled = EnableDisableControls;
			txtBudgetAllocated.Enabled = EnableDisableControls;
			txtEstimatedRevenue.Enabled = EnableDisableControls;
			txtOverhead.Enabled = EnableDisableControls;
			txtPrintPerPiece.Enabled = EnableDisableControls;
			txtPostagePerPiece.Enabled = EnableDisableControls;
			txtGamingTaxRate.Enabled = EnableDisableControls;
			txtMiscellaneousCosts.Enabled = EnableDisableControls;
			txtNotes.Enabled = EnableDisableControls;
			btnAddBCOPackage.Enabled = EnableDisableControls;

			btnPackageSave.Enabled = EnableDisableControls;
			btnCampaignImage.Enabled = EnableDisableControls;
			btnCampaignDocument.Enabled = EnableDisableControls;
			btnCampaignOffer.Enabled = EnableDisableControls;
			btnViewCampaign.Enabled = EnableDisableControls;
			if (!_objGroupPermission.CAMPAIGNDOCUMENTVIEW)
				btnCampaignDocument.Enabled = false;

			if (!_objGroupPermission.CAMPAIGNIMAGEVIEW)
				btnCampaignImage.Enabled = false;
		}


		/// <summary>
		/// Validations this instance.
		/// </summary>
		/// <returns></returns>
		private bool Validation(DateTime startdatetime, DateTime enddatetime)
		{
			if (FormValidator.IsRequired(txtCampaignName, lblMessage, "Campaign Name")) return false;
			if (FormValidator.IsRequired(txtCampaignCode, lblMessage, "Campaign Code")) return false;
			if (FormValidator.IsRequired(txtStartDate, lblMessage, "Visible Start Date")) return false;
			if (FormValidator.IsRequired(txtStarttime, lblMessage, "Visible Start Time")) return false;

			if (startdatetime >= enddatetime)
			{
				lblMessage.Text = "End Date Time can not be less than or equal to Start Date Time.";
				return false;
			}
			if (enddatetime < DateTime.Now.Date)
			{
				lblMessage.Text = "End date can not be less than Today's date.";
				return false;
			}

			if (startdatetime > enddatetime)
			{
				lblMessage.Text = "Start date can not be greater than End date.";
				return false;
			}

			if (FormValidator.IsDropdownSelected(ddlStatus, lblMessage, "Status")) return false;
			if (!string.IsNullOrEmpty(txtVisibleBeforeDays.Text))
			{
				if (Convert.ToInt32(txtVisibleBeforeDays.Text) > 365)
				{
					lblMessage.Text = "Visible Before Days can not be more than 365 days";
					return false;
				}
			}
			else
			{
				lblMessage.Text = "Visible Before Days";
				return false;
			}
			if (FormValidator.IsValidLong(txtVisibleBeforeDays.Text, lblMessage, "Visible Before Days")) return false;
			if (FormValidator.IsRequired(txtEndDate, lblMessage, "Visible End Date")) return false;
			if (FormValidator.IsRequired(txtEndTime, lblMessage, "Visible End Time")) return false;

			if (!string.IsNullOrEmpty(txtOverhead.Text))
				if (FormValidator.IsValidDecimal(txtOverhead.Text, lblMessage, "Overhead")) return false;

			if (!string.IsNullOrEmpty(txtBudgetAllocated.Text))
				if (FormValidator.IsValidDecimal(txtBudgetAllocated.Text, lblMessage, "Budget Allocated")) return false;

			if (!string.IsNullOrEmpty(txtEstimatedRevenue.Text))
				if (FormValidator.IsValidDecimal(txtEstimatedRevenue.Text, lblMessage, "Estimated Revenue")) return false;

			if (!string.IsNullOrEmpty(txtPrintPerPiece.Text))
				if (FormValidator.IsValidDecimal(txtPrintPerPiece.Text, lblMessage, "Print Per Piece")) return false;

			if (!string.IsNullOrEmpty(txtPostagePerPiece.Text))
				if (FormValidator.IsValidDecimal(txtPostagePerPiece.Text, lblMessage, "Postage Per Piece")) return false;

			if (!string.IsNullOrEmpty(txtGamingTaxRate.Text))
				if (FormValidator.IsValidDecimal(txtGamingTaxRate.Text, lblMessage, "Gaming Tax Rate")) return false;

			if (!string.IsNullOrEmpty(txtMiscellaneousCosts.Text))
				if (FormValidator.IsValidDecimal(txtMiscellaneousCosts.Text, lblMessage, "Miscellaneous Costs")) return false;

			string endDate = txtEndDate.Text.Trim();
			string endTime = txtEndTime.Text.Trim();
			DateTime visibleEndDate = DateTime.Parse(endDate + ' ' + endTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
			if (visibleEndDate <= DateTime.Now)
			{
				ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Campaign End date can not be less than Current date.',0);", true);
			}

			List<Campaign> list = _manager.GetAllCampaignList();
			list = list.FindAll(x => x.CampaignCode.ToLower() == txtCampaignCode.Text.ToLower().Trim() && x.CampaignID != CampaignId);
			if (list.Count > 0)
			{
				ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Campaign already exists.',0);", true);
				return false;
			}
			return true;
		}

		/// <summary>
		/// Binds the data.
		/// </summary>
		private void BindData()
		{
			try
			{
				var dsCampaignDetails = _manager.GetCampaignDetails(CampaignId);
				if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0)
				{

					IsDeployed = Convert.ToBoolean(dsCampaignDetails.Tables[0].Rows[0]["IsDeployed"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["IsDeployed"] : false);
					IsImport = Convert.ToBoolean(dsCampaignDetails.Tables[0].Rows[0]["IsImport"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["IsImport"] : false);
					ViewState["CampaignStatusId"] = ddlStatus.SelectedValue = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignStatusID"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["CampaignStatusID"] : string.Empty);
					if (IsDeployed)
					{
						btnDeploy.Visible = true;
						btnDeploy.Enabled = (_objGroupPermission.ECMGMTDEPLOY || _objGroupPermission.EDITCAMPAIGNSTATUS) && !IsDeployed && ddlStatus.SelectedItem.Text == "Active" && StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled;
					}
					else
					{
						btnDeploy.Visible = (_objGroupPermission.ECMGMTDEPLOY && _objGroupPermission.EDITCAMPAIGNSTATUS) && !IsDeployed && ddlStatus.SelectedItem.Text == "Active" && StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled;
					}
					txtCampaignCode.Text = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignCode"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["CampaignCode"] : string.Empty);
					txtCompainID.Text = Mode == "View" ? Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignID"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["CampaignID"] : string.Empty) : string.Empty;

					txtCampaignName.Text = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignName"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["CampaignName"] : string.Empty);
					txtVisibleBeforeDays.Text = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["VisibleBeforeDays"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["VisibleBeforeDays"] : string.Empty);
					//ddlBCOPackage.SelectedValue = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["BcoPackageID"]);
					ddlprogramtype.SelectedValue = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["ProgramTypeId"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["ProgramTypeId"] : string.Empty);
					ddlprogramtype_SelectedIndexChanged(null, null);

					ddlprogram.SelectedValue = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["ProgramId"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["ProgramId"] : string.Empty);
					ddlreminderType.SelectedValue = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["ReminderTypeID"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["ReminderTypeID"] : string.Empty);

					txtStartDate.Text = dsCampaignDetails.Tables[0].Rows[0]["CampaignStartDate"] == DBNull.Value
						? string.Empty
						: DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", dsCampaignDetails.Tables[0].Rows[0]["CampaignStartDate"]), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");
					//String.Format("{0:MM/dd/yyyy}", dsCampaignDetails.Tables[0].Rows[0]["CampaignStartDate"]); //DateTime.ParseExact(dsCampaignDetails.Tables[0].Rows[0]["CampaignStartDate"].ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString();
					//Convert.ToDateTime(dsCampaignDetails.Tables[0].Rows[0]["CampaignStartDate"]).ToString("MM/dd/yyyy");
					txtStarttime.Text = dsCampaignDetails.Tables[0].Rows[0]["CampaignStartDate"] == DBNull.Value
						? string.Empty
						: Convert.ToDateTime(dsCampaignDetails.Tables[0].Rows[0]["CampaignStartDate"]).ToShortTimeString();
					txtEndDate.Text = dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"] == DBNull.Value
							? string.Empty
							: DateTime.ParseExact(String.Format("{0:MM-dd-yyyy}", dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"]), "mm-dd-yyyy", DateTimeFormatInfo.InvariantInfo).ToString(@"mm\/dd\/yyyy");
					//String.Format("{0:MM/dd/yyyy}", dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"]);//DateTime.ParseExact(dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"].ToString(), "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString();
					//Convert.ToDateTime(dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"]).ToString("MM/dd/yyyy");
					txtEndTime.Text = dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"] == DBNull.Value
						  ? string.Empty
						  : Convert.ToDateTime(dsCampaignDetails.Tables[0].Rows[0]["CampaignEndDate"]).ToShortTimeString();

					// Disable Save Buttons
					if ((!_objGroupPermission.EDITCAMPAIGNSTATUS && (ddlStatus.SelectedItem.Text == "Suspended" || IsDeployed) && Mode != "Copy"))
						btnSave.Enabled = false;
					if (Mode == "Copy")
						BindStatus("Copy");
					else
						BindStatus("edit", Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignStatusID"]));
					txtNoOfSegments.Text = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["TotalSegments"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["TotalSegments"] : string.Empty);
					if (CopyType == "NewCampaign")
						txtNoOfRedemptions.Text = "0/0";
					else
						txtNoOfRedemptions.Text = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignRedemptions"] != DBNull.Value ? dsCampaignDetails.Tables[0].Rows[0]["CampaignRedemptions"] : string.Empty);


					var objP = dsCampaignDetails.Tables[0].Rows[0]["DistributionChannelIDs"] == DBNull.Value ? string.Empty : Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["DistributionChannelIDs"]);
					if (objP != String.Empty)
					{
						string[] k = objP.Split(',');
						for (int m = 0; m <= k.Length - 1; m++)
						{
							for (int i = 0; i <= chkDistributionChannel.Items.Count - 1; i++)
							{
								if (chkDistributionChannel.Items[i].Value == k[m].TrimStart())
								{
									chkDistributionChannel.Items[i].Selected = true;
								}
							}
						}
					}
					if (Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["IsExpired"]) == "True" && Mode != "Copy")
					{
						lblMessage.Text = String.Format("Campaign: {0} has been expired", System.Net.WebUtility.HtmlEncode(txtCampaignName.Text));
						btnSave.Enabled = false;
						btnCampaignDocument.Enabled = false;
						btnCampaignImage.Enabled = false;
					}


					if (!string.IsNullOrEmpty(Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["BudgetAllocated"])))
						txtBudgetAllocated.Text = String.Format("{0:0.00}", Convert.ToDecimal(dsCampaignDetails.Tables[0].Rows[0]["BudgetAllocated"]));

					if (!string.IsNullOrEmpty(Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["EstimatedRevenue"])))
						txtEstimatedRevenue.Text = String.Format("{0:0.00}", Convert.ToDecimal(dsCampaignDetails.Tables[0].Rows[0]["EstimatedRevenue"]));
					if (!string.IsNullOrEmpty(Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["OverheadPerDay"])))
						txtOverhead.Text = String.Format("{0:0.00}", Convert.ToDecimal(dsCampaignDetails.Tables[0].Rows[0]["OverheadPerDay"]));

					if (!string.IsNullOrEmpty(Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["PrintPerPiece"])))
						txtPrintPerPiece.Text = String.Format("{0:0.00}", Convert.ToDecimal(dsCampaignDetails.Tables[0].Rows[0]["PrintPerPiece"]));

					if (!string.IsNullOrEmpty(Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["PostagePerPiece"])))
						txtPostagePerPiece.Text = String.Format("{0:0.00}", Convert.ToDecimal(dsCampaignDetails.Tables[0].Rows[0]["PostagePerPiece"]));

					if (!string.IsNullOrEmpty(Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["GamingTaxRate"])))
						txtGamingTaxRate.Text = String.Format("{0:0.00}", Convert.ToDecimal(dsCampaignDetails.Tables[0].Rows[0]["GamingTaxRate"]));

					if (!string.IsNullOrEmpty(Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["MiscellaneousCosts"])))
						txtMiscellaneousCosts.Text = String.Format("{0:0.00}", Convert.ToDecimal(dsCampaignDetails.Tables[0].Rows[0]["MiscellaneousCosts"]));

					txtNotes.Text = Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["Notes"] != DBNull.Value ? Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["Notes"]) : string.Empty);


					var dsPackages = _manager.GetBCOPackage(null, CampaignId);
					if (dsPackages.Tables.Count > 0)
					{
						BcoPackages = new List<CampaignBCOPackage>();
						foreach (DataRow row in dsPackages.Tables[0].Rows)
						{
							BcoPackages.Add(new CampaignBCOPackage
							{
								PackageId = Convert.ToInt64(row["ID"]),
								CampaignId = Convert.ToInt64(row["CampaignId"]),
								StartDate = row["StartDate"] != DBNull.Value ? Convert.ToDateTime(row["StartDate"]) : (DateTime?)null,
								EndDate = row["EndDate"] != DBNull.Value ? Convert.ToDateTime(row["EndDate"]) : (DateTime?)null,
								DisplayStartDate = row["DisplayStartDate"] != DBNull.Value ? Convert.ToDateTime(row["DisplayStartDate"]) : (DateTime?)null,
								DisplayEndDate = row["DisplayEndDate"] != DBNull.Value ? Convert.ToDateTime(row["DisplayEndDate"]) : (DateTime?)null,
								FriendlyDate = row["FriendlyDate"] != DBNull.Value ? Convert.ToString(row["FriendlyDate"]) : null,
								Name = row["Name"] != DBNull.Value ? Convert.ToString(row["Name"]) : null,
								Disclaimer = row["Disclaimer"] != DBNull.Value ? Convert.ToString(row["Disclaimer"]) : null,
								Description = row["Description"] != DBNull.Value ? Convert.ToString(row["Description"]) : null,
								Active = Convert.ToBoolean(row["Active"]),
								Mode = "Edit"
							});
						}

						if (BcoPackages != null && BcoPackages.Count > 0)
						{
							if (Convert.ToString(ddlStatus.SelectedValue) == "1")
								BcoPackages = BcoPackages.Select(x => { x.IsEnable = true; return x; }).ToList();
							wdgBCOPackages.DataSource = BcoPackages.Where(x => x.Active == true).ToList();
							wdgBCOPackages.DataBind();

						}
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("BindData", "ManageCampaign", ex.Message);
			}
		}


		protected void btnDeleteBCOPackages_Click(object sender, ImageClickEventArgs e)
		{
			if (Convert.ToString(ViewState["CampaignStatusId"]) == "1" || ddlStatus.SelectedItem.Text == "Suspended" || ddlStatus.SelectedItem.Text == "Inactive" || ddlStatus.SelectedItem.Text == "Expired")
				return;
			var item = ((Infragistics.Web.UI.TemplateContainer)(((Control)(sender)).Parent)).Item as GridRecordItem;
			if (item != null)
			{
				var gridRecord = (GridRecord)item.Row;
				var PackageId = Convert.ToInt64(gridRecord.DataKey[0]);
				List<CampaignBCOPackage> packages = BcoPackages.Where(x => x.PackageId == PackageId).ToList();
				if (packages != null && packages.Any())
				{
					packages.ForEach(x => x.Active = false);
				}

				wdgBCOPackages.ClearDataSource();
				if (BcoPackages != null && BcoPackages.Count > 0)
				{
					wdgBCOPackages.DataSource = BcoPackages.Where(x => x.Active == true).ToList();
					wdgBCOPackages.DataBind();
				}
			}

		}

		/// <summary>
		/// Binds the offers.
		/// </summary>
		private void BindOffers()
		{
			try
			{
				var dsCampaignOffers = _manager.GetCampaignOffers(CampaignId);

				if (!_objGroupPermission.MANAGEPRIVATEOFFER)
				{
					DataTable dt = new DataTable();
					
					dt.Columns.Add("ID", typeof(long));
					dt.Columns.Add("OfferName", typeof(string));
					dt.Columns.Add("OfferCode", typeof(string));
					dt.Columns.Add("Amount", typeof(decimal));
					dt.Columns.Add("AvailableStartDate", typeof(DateTime));
					dt.Columns.Add("AvailableEndDate", typeof(DateTime));
					dt.Columns.Add("DateRange", typeof(string));
					dt.Columns.Add("IsPrivate", typeof(bool));

					DataTable dtOfferData = dsCampaignOffers.Tables[1];

					dt = dtOfferData.AsEnumerable().
									Where(x => !x.Field<bool>("IsPrivate")).CopyToDataTable();
					dt.Locale = dsCampaignOffers.Locale;
					dsCampaignOffers.Tables.Remove(dtOfferData);
					dsCampaignOffers.Tables.Add(dt);
				}

				if (dsCampaignOffers != null && dsCampaignOffers.Tables.Count > 0 && dsCampaignOffers.Tables[0].Rows.Count > 0)
				{
					lblPopUpErrorMessage.Text = string.Empty;
					DataRelation dRelation = new DataRelation("DateRange", dsCampaignOffers.Tables[0].Columns["DateRange"], dsCampaignOffers.Tables[1].Columns["DateRange"]);

					try
					{
						dsCampaignOffers.Relations.Add(dRelation);
					}
					catch (Exception)
					{
						//try to display some data if relation breaks
					}
					dsCampaignOffers.Tables[0].PrimaryKey = new DataColumn[] { dsCampaignOffers.Tables[0].Columns["DateRange"] };
					whdgCampaignOffers.Rows.Clear();
					whdgCampaignOffers.DataSource = dsCampaignOffers;
					whdgCampaignOffers.DataBind();
					whdgCampaignOffers.ExpandAll();
				}
				else
				{
					lblPopUpErrorMessage.Text = "No Offer associated with this Campaign.";
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("BindData", "ManageCampaign", ex.Message);
			}
		}


		/// <summary>
		/// Binds the drop down data.
		/// </summary>
		private void BindDropDownData()
		{
			try
			{
				var ds = _manager.GetBCOProgramType(null);
				if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
				{
					BindDropDown(ddlprogramtype, ds.Tables[0], "ID", "Name");
				}
				//ds = _manager.GetBCOPackage(null);
				//BindDropDown(ddlBCOPackage, ds.Tables[0], "ID", "Name");
				//ds = _manager.GetCampaignStatus(null);
				//BindDropDown(ddlStatus, ds.Tables[0], "ID", "Name");
				ds = _manager.GetRemainderType(null);
				if (ds != null && ds.Tables.Count > 0)
				{
					ddlreminderType.DataSource = ds.Tables[0];
					ddlreminderType.DataTextField = "Name";
					ddlreminderType.DataValueField = "ID";
					ddlreminderType.DataBind();
				}

				ds = _manager.GetDistributionChannelList();
				chkDistributionChannel.DataSource = ds;
				chkDistributionChannel.DataValueField = "ID";
				chkDistributionChannel.DataTextField = "Name";
				chkDistributionChannel.DataBind();
				if (!StaticGlobalInfo.objConfigInfo.IsBCOPackageEnabled)
				{
					for (int i = chkDistributionChannel.Items.Count - 1; i >= 0; i--)
					{
						if (chkDistributionChannel.Items[i].Text.ToUpper() == BCO_DISTRIBUTION_CHANNEL || chkDistributionChannel.Items[i].Text.ToUpper() == KIOSK_DISTRIBUTION_CHANNEL)
						{
							chkDistributionChannel.Items.RemoveAt(i);
						}
					}
				}

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
			}
		}

		/// <summary>
		/// Binds the status.
		/// </summary>
		/// <param name="mode">The mode.</param>
		/// <param name="currentStatusId">The current status identifier.</param>
		private void BindStatus(String mode, string currentStatusId = "")
		{
			try
			{
				DataSet ds = new DataSet();
				ds = _manager.GetCampaignStatus(null);
				string requiredStatuses = string.Empty;
				ArrayList statusArray = new ArrayList();

				if (mode == "edit")
				{
					if (_objGroupPermission.EDITCAMPAIGNSTATUS)
					{
						if (!_objGroupPermission.CAMPAIGNAPPROVE)
						{
							statusArray.Add(APPROVED);
						}
						if (!_objGroupPermission.CAMPAIGNACTIVATE)
						{
							statusArray.Add(ACTIVE);
						}
						if (!_objGroupPermission.CAMPAIGNSUSPEND)
						{
							statusArray.Add(SUSPENDED);
						}
						if (!_objGroupPermission.CAMPAIGNNOTAPPROVE)
						{
							statusArray.Add(NOT_APPROVED);
						}
						foreach (DataRow row in ds.Tables[0].Rows)
						{
							if (statusArray.Contains(row[NAME].ToString()))
							{
								statusArray.Remove(row[NAME].ToString());
								row.Delete();
							}
						}
						ds.Tables[0].AcceptChanges();
						BindDropDown(ddlStatus, ds.Tables[0], ID_TEXT, NAME);
						return;
					}

					if (!string.IsNullOrEmpty(ddlStatus.SelectedItem.Text))
						requiredStatuses = ddlStatus.SelectedItem.Text;

					if (ddlStatus.SelectedItem.Text == NEW)
					{
						requiredStatuses = "New,Inactive";
						if (_objGroupPermission.CAMPAIGNAPPROVE)
						{
							requiredStatuses = requiredStatuses + ",Ready for Approval";
						}
					}

					if (ddlStatus.SelectedItem.Text == PENDING)
					{
						requiredStatuses = "Pending,Inactive";
						if (_objGroupPermission.CAMPAIGNAPPROVE)
						{
							requiredStatuses = requiredStatuses + ",Ready for Approval";
						}
					}
					var IsPending = IsImport == true ? PENDING : NEW;
					if (ddlStatus.SelectedItem.Text == "Ready for Approval")
					{
						requiredStatuses += IsPending + ",Inactive,Ready for Approval";
						if (_objGroupPermission.CAMPAIGNAPPROVE)
						{
							requiredStatuses = requiredStatuses + ",Approved";
						}
						if (_objGroupPermission.CAMPAIGNNOTAPPROVE)
						{
							requiredStatuses = requiredStatuses + ",Not Approved";
						}
					}
					if (ddlStatus.SelectedItem.Text == APPROVED)
					{
						requiredStatuses += ",Inactive,Approved";
						if (_objGroupPermission.CAMPAIGNACTIVATE)
						{
							requiredStatuses = requiredStatuses + ",Active";
						}
					}
					if (ddlStatus.SelectedItem.Text == ACTIVE || IsDeployed)
					{
						requiredStatuses = ACTIVE;
						if (_objGroupPermission.CAMPAIGNSUSPEND)
						{
							requiredStatuses = requiredStatuses + ",Suspended";
						}
					}
					if (ddlStatus.SelectedItem.Text == NOT_APPROVED)
					{
						requiredStatuses = "Not Approved,Inactive";
						if (_objGroupPermission.CAMPAIGNAPPROVE)
						{
							requiredStatuses = requiredStatuses + ",Ready for Approval";
						}
					}
					foreach (DataRow row in ds.Tables[0].Rows)
					{
						if (!(requiredStatuses.Split(',')).Contains(row[NAME].ToString()) && (currentStatusId != row[Id].ToString()))
							row.Delete();
					}
					ds.Tables[0].AcceptChanges();
				}
				else if (mode == INSERT || mode == COPY)
				{
					requiredStatuses += NEW;
					foreach (DataRow row in ds.Tables[0].Rows)
					{
						if (!requiredStatuses.Contains(row[NAME].ToString()) && (currentStatusId != row[Id].ToString()))
							row.Delete();
					}
					ds.Tables[0].AcceptChanges();
				}
				if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
				{
					BindDropDown(ddlStatus, ds.Tables[0], ID_TEXT, NAME);
				}

				if (mode == INSERT || mode == COPY)
				{
					ddlStatus.SelectedIndex = ddlStatus.Items.IndexOf(ddlStatus.Items.FindByText(NEW));
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("BindDropDownData", "ManageCampaignEdit", ex.Message);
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
		private void BindDropDown(DropDownList drpObject, DataTable dataBinder, string value, string text, string customSelectText = "-- Select --")
		{
			try
			{

				drpObject.DataSource = dataBinder;
				drpObject.DataTextField = text;
				drpObject.DataValueField = value;
				drpObject.DataBind();
				var li = new ListItem { Text = customSelectText, Value = "-1" };
				drpObject.Items.Insert(0, li);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("BindDropDown", "PlayerIdentity Page", ex.Message);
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
				ViewState["SavedCampaignId"] = "0";
				DateTime visibleStartDate = DateTime.MinValue;
				DateTime visibleEndDate = DateTime.MinValue;
				if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtStarttime.Text))
				{
					string startDate = txtStartDate.Text.Trim();
					string startTime = txtStarttime.Text.Trim();
					visibleStartDate = DateTime.Parse(startDate + ' ' + startTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
				}
				if (!string.IsNullOrEmpty(txtEndDate.Text) && !string.IsNullOrEmpty(txtEndTime.Text))
				{
					string endDate = txtEndDate.Text.Trim();
					string endTime = txtEndTime.Text.Trim();
					visibleEndDate = DateTime.Parse(endDate + ' ' + endTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
				}

				if (Validation(visibleStartDate, visibleEndDate))
				{
					var objCamapign = new Campaign();
					objCamapign.PropertyID = Convert.ToInt64(Session["DefaultProp"]);
					if (ddlStatus.SelectedItem.Text == "Suspended")
					{
						objCamapign.CampaignID = Convert.ToInt64(CampaignId);
						objCamapign.StatusID = Convert.ToInt64(ddlStatus.SelectedValue);
						objCamapign.UpdatedBy = _objSessionInfo.LoginName;
						long result = _manager.UpdateCampaign(objCamapign);
						if (result > 0)
						{
							ViewState["SavedCampaignId"] = Convert.ToString(objCamapign.CampaignID);
							ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes has been successfully saved.',1);", true);
						}
					}
					else
					{

						objCamapign.CampaignCode = txtCampaignCode.Text;
						objCamapign.CampaignName = txtCampaignName.Text;
						objCamapign.StartDate = visibleStartDate;
						objCamapign.EndDate = visibleEndDate;
						if (!string.IsNullOrWhiteSpace(ddlStatus.SelectedValue))
							objCamapign.StatusID = Convert.ToInt64(ddlStatus.SelectedValue);
						objCamapign.VisibleBeforeDays = Convert.ToInt64(txtVisibleBeforeDays.Text);

						var chkDistributionlist = string.Join(", ", chkDistributionChannel.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
						objCamapign.DistributionList = chkDistributionlist == string.Empty ? null : chkDistributionlist;
						if (!string.IsNullOrEmpty(txtMiscellaneousCosts.Text))
							objCamapign.MiscellaneousCosts = Convert.ToDecimal(txtMiscellaneousCosts.Text);
						if (!string.IsNullOrEmpty(txtPrintPerPiece.Text))
							objCamapign.PrintPerPiece = Convert.ToDecimal(txtPrintPerPiece.Text);
						if (!string.IsNullOrEmpty(txtOverhead.Text))
							objCamapign.OverheadPerDay = Convert.ToDecimal(txtOverhead.Text);
						if (!string.IsNullOrEmpty(txtBudgetAllocated.Text))
							objCamapign.BudgetAllocated = Convert.ToDecimal(txtBudgetAllocated.Text);
						if (!string.IsNullOrEmpty(txtEstimatedRevenue.Text))
							objCamapign.EstimatedRevenue = Convert.ToDecimal(txtEstimatedRevenue.Text);
						if (!string.IsNullOrEmpty(txtGamingTaxRate.Text))
							objCamapign.GamingTaxRate = Convert.ToDecimal(txtGamingTaxRate.Text);
						if (!string.IsNullOrEmpty(txtPostagePerPiece.Text))
							objCamapign.PostagePerPiece = Convert.ToDecimal(txtPostagePerPiece.Text);

						objCamapign.Notes = Convert.ToString(txtNotes.Text);
						if (!string.IsNullOrWhiteSpace(ddlprogram.SelectedValue))
							objCamapign.ProgramId = Convert.ToInt64(ddlprogram.SelectedValue);
						// objCamapign.PackageID = Convert.ToInt64(ddlBCOPackage.SelectedValue);
						if (!string.IsNullOrWhiteSpace(ddlreminderType.SelectedValue))
							objCamapign.ReminderTypeId = Convert.ToInt64(ddlreminderType.SelectedValue);

						if (CampaignId != 0 && Mode == "View")
						{
							ViewState["SavedCampaignId"] = Convert.ToString(objCamapign.CampaignID);
							DateTime minStartDate = visibleStartDate, maxEndDate = visibleEndDate;
							DataSet dsOfferMasterDate = _manager.GetOfferMasterMaxEndDateMinStartDateByCampaignID(Convert.ToInt64(CampaignId));
							if (dsOfferMasterDate != null && dsOfferMasterDate.Tables.Count > 0)
							{
								minStartDate = dsOfferMasterDate.Tables[0].Rows[0]["AvailableStartDate"] == DBNull.Value ? visibleStartDate : Convert.ToDateTime(dsOfferMasterDate.Tables[0].Rows[0]["AvailableStartDate"]); ;
								maxEndDate = dsOfferMasterDate.Tables[0].Rows[0]["AvailableEndDate"] == DBNull.Value ? visibleEndDate : Convert.ToDateTime(dsOfferMasterDate.Tables[0].Rows[0]["AvailableEndDate"]); ;
							}
							if (maxEndDate <= visibleEndDate)
							{
								ViewState["CampaignObj"] = objCamapign;
								if (minStartDate >= visibleStartDate)
								{
									objCamapign.CampaignID = Convert.ToInt64(CampaignId);
									objCamapign.UpdatedBy = _objSessionInfo.LoginName;

									if (ddlStatus.SelectedItem.ToString() == "Approved" || ddlStatus.SelectedItem.ToString() == "Active" || ddlStatus.SelectedItem.ToString() == "Suspended" || ddlStatus.SelectedItem.ToString() == "Not Approved")
									{
										try
										{
											var overridedal = new OverrideDAL();
											var overridetype = new UC_X_OverrideType();
											FileUploadImage = FileUploader;
											FileUploadDocument = DocuemntUpload;
											var objEntity = new CampaignCodes { CampaignId = CampaignId, CampaignStatus = Convert.ToInt64((ddlStatus.SelectedValue)), Campaign = objCamapign, BCOPackages = BcoPackages };
											AuthorizeExt1.Refresh();
											if (Convert.ToInt64(ddlStatus.SelectedValue) == 6)
												overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.ApproveCampaign)[0];
											else if (Convert.ToInt64(ddlStatus.SelectedValue) == 1)
												overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.ActivateCampaign)[0];
											else if (Convert.ToInt64(ddlStatus.SelectedValue) == 7)
												overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.SuspendedCampaign)[0];
											else if (Convert.ToInt64(ddlStatus.SelectedValue) == 9)
												overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.CampaignNotApproved)[0];

											if (overridetype.RequireComment || overridetype.RequirePassword || overridetype.RequireReason ||
												overridetype.ShowComment || overridetype.ShowPassword || overridetype.ShowReason)
											{
												AuthorizeExt1.Process(objEntity, overridetype);
												updAuth.Update();
												//wdwCampainDeployAction.Header.CaptionText = "AUTHORIZATION";
												//wdwCampainDeployAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
												ScriptManager.RegisterStartupScript(this, GetType(), "showPopup", "showPopup('auth');", true);

											}
											else
											{
												long result = _manager.UpdateCampaign(objCamapign);
												if (result > 0)
												{
													//CampaignDocumentsInsUpdate(CampaignId, FileUploader);
													//CampaignDocumentsInsUpdate(CampaignId, DocuemntUpload);

													if (result > 0)
													{
														if (BcoPackages != null && BcoPackages.Count > 0)
														{
															var packages = BcoPackages.Select(x => { x.CampaignId = CampaignId; return x; }).ToList();
															_manager.InsertUpdateBCOPackage(packages, _objSessionInfo.LoginName);
														}
													}
													ViewState["SavedCampaignId"] = Convert.ToString(objCamapign.CampaignID);
													ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The Record has been successfully updated.',1);", true);
												}
											}
										}
										catch (Exception ex)
										{
											ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageCampaignEdit", ex.Message);
										}
									}

									else
									{
										long result = _manager.UpdateCampaign(objCamapign);

										if (result > 0)
										{
											if (BcoPackages != null && BcoPackages.Count > 0)
											{
												var packages = BcoPackages.Select(x => { x.CampaignId = CampaignId; return x; }).ToList();
												_manager.InsertUpdateBCOPackage(packages, _objSessionInfo.LoginName);
											}
										}

										if (result > 0)
										{
											//CampaignDocumentsInsUpdate(CampaignId, FileUploader);

											//CampaignDocumentsInsUpdate(CampaignId, DocuemntUpload);                    
											ViewState["SavedCampaignId"] = Convert.ToString(objCamapign.CampaignID);
											ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The Record has been successfully updated.',1);", true);
										}
									}
								}
								else
								{
									ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Campaign start date cannot be greater than its offers start date.',0);", true);
								}
							}
							else
							{
								ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Campaign end date cannot be less than its offers end date.',0);", true);
							}
						}
						else
						{
							objCamapign.CreatedBy = _objSessionInfo.LoginName;
							objCamapign.CampaignID = (Mode == "Copy") ? CampaignId : 0;
							if (Mode == "Copy")
								objCamapign.ProperityList = Session["AssignedProperties"].ToString();

							long result = _manager.InsertCampaign(objCamapign);
							CampaignId = result;
							if (result > 0)
							{
								if (BcoPackages != null && BcoPackages.Count > 0)
								{
									var packages = new List<CampaignBCOPackage>(BcoPackages);
									foreach (var bcopackage in packages)
										bcopackage.Mode = "Add";

									var package = packages.Select(x => { x.CampaignId = CampaignId; return x; }).ToList();
									_manager.InsertUpdateBCOPackage(package, _objSessionInfo.LoginName);
								}

								ViewState["SavedCampaignId"] = Convert.ToString(CampaignId);
								// CampaignDocumentsInsUpdate(CampaignId, FileUploader);
								//CampaignDocumentsInsUpdate(CampaignId, DocuemntUpload);


								if (Mode == "Copy")
								{
									Response.Redirect("ManageCampaignEdit.aspx?Campid=" + result + "&mode=View&showoffer=1", false);
								}
								else
									ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes has been successfully saved.',1);", true);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageCampaigns", ex.Message);
				ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes has not been saved.',0);", true);
			}
		}

		// Save Image or Document ------------
		public bool CampaignDocumentsInsUpdate(long Campaign_ID, FileUpload UploaderFile)
		{
			long result2 = 0;
			try
			{
				if (UploaderFile.HasFile)
				{
					string[] ImageExtensions = { ".ANI", ".BMP", ".TIFF", ".TGA", ".RAS", ".PSD", ".PPM", ".PNG", ".PGM", ".PCT", ".PCX", ".PCD", ".PBM", ".MAC", ".JPG", ".JPEG", ".JPE", ".JBG", ".IMG", ".GIF", ".FAX", ".CAL", ".ICO" };
					string objImageExt = Path.GetExtension(UploaderFile.PostedFile.FileName).ToUpper();
					string selectedExt = Array.Find(ImageExtensions, x => x == Convert.ToString(objImageExt));
					string type = selectedExt != null ? "Image" : "Document";
					CampaignDocumentType objCampaignDocumentType = new CampaignDocumentType();
					objCampaignDocumentType.Name = type;

					List<CampaignDocumentType> objCampaignDocumentTypeList = _manager.GetCampaignDocumentType(objCampaignDocumentType);
					long? DocumentTypeID = null;
					if (objCampaignDocumentTypeList != null)
					{
						DocumentTypeID = Convert.ToInt64(objCampaignDocumentTypeList[0].ID);
					}
					string objPath = string.Empty;
					var dt = DateTime.Now.Ticks.ToString();
					if (type == "Image")
					{
						objPath = "~/Uploads/Campaign/Images/" + dt + objImageExt;
						UploaderFile.PostedFile.SaveAs(Server.MapPath("~/Uploads/Campaign/Images/") + dt + objImageExt);
					}
					else if (type == "Document")
					{
						objPath = "~/Uploads/Campaign/Document/" + dt + objImageExt;
						UploaderFile.PostedFile.SaveAs(Server.MapPath("~/Uploads/Campaign/Document/") + dt + objImageExt);
					}
					CampaignDocuments objCampaignDocuments = new CampaignDocuments();
					objCampaignDocuments.CampaignID = Campaign_ID;
					objCampaignDocuments.DocumentTypeID = DocumentTypeID;
					objCampaignDocuments.DocumentLocation = objPath;


					objCampaignDocuments.CreatedBy = _objSessionInfo.LoginName;
					objCampaignDocuments.CreatedDate = DateTime.Now;
					result2 = _manager.InsertCampaignDocuments(objCampaignDocuments);

					if (UploaderFile.ID == "FileUploader")
					{
						FileUploadImage = null;
					}
					else if (UploaderFile.ID == "DocuemntUpload")
					{
						FileUploadDocument = null;
					}

				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("CampaignDocumentsInsUpdate", "ManageCampaignEdit", ex.Message);
			}
			return result2 > 0 ? true : false;
		}

		#endregion

		#region Campaign Offers

		/// <summary>
		/// Handles the Click event of the btnUpdateAll control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnUpdateAll_Click(object sender, EventArgs e)
		{
			try
			{
				var item =
					((Infragistics.Web.UI.TemplateContainer)(((Control)(sender)).Parent)).Item as GridRecordItem;
				UpdateCampaignOffersDateRange(item, true);

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnViewCampaign_Click", "ManageCampaignEdit", ex.Message);
			}
		}
		/// <summary>
		/// Handles the Click event of the btnUpdateSelected control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnUpdateSelected_Click(object sender, EventArgs e)
		{
			try
			{
				var item =
					((Infragistics.Web.UI.TemplateContainer)(((Control)(sender)).Parent)).Item as GridRecordItem;
				UpdateCampaignOffersDateRange(item, false);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnViewCampaign_Click", "ManageCampaignEdit", ex.Message);
			}
		}

		/// <summary>
		/// Validates the offers.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <returns></returns>
		private bool ValidateOffers(GridRecordItem item)
		{
			string cStartDate = txtStartDate.Text.Trim();
			string cStartTime = txtStarttime.Text.Trim();
			DateTime campaignStartDate = DateTime.Parse(cStartDate + ' ' + cStartTime, CultureInfo.InvariantCulture, DateTimeStyles.None);
			string cEndDate = txtEndDate.Text.Trim();
			string cEndTime = txtEndTime.Text.Trim();
			DateTime campaignEndDate = DateTime.Parse(cEndDate + ' ' + cEndTime, CultureInfo.InvariantCulture, DateTimeStyles.None);

			TextBox txtOfferStartDate = (System.Web.UI.WebControls.TextBox)item.FindControl("txtOfferStartDate");
			TextBox txtOfferEndDate = (System.Web.UI.WebControls.TextBox)item.FindControl("txtOfferEndDate");
			TextBox txtOfferStartTime = (System.Web.UI.WebControls.TextBox)item.FindControl("txtOfferStartTime");
			TextBox txtOfferEndTime = (System.Web.UI.WebControls.TextBox)item.FindControl("txtOfferEndTime");
			Label lblError = (System.Web.UI.WebControls.Label)item.FindControl("lblErrorMessage");

			if (FormValidator.IsRequired(txtOfferStartDate, lblError, "Start Date")) return false;
			if (FormValidator.IsRequired(txtOfferEndDate, lblError, "End Date")) return false;
			if (FormValidator.IsRequired(txtOfferStartTime, lblError, "Start Time")) return false;
			if (FormValidator.IsRequired(txtOfferEndTime, lblError, "End Time")) return false;

			//Parse to TimeSpan
			DateTime.TryParse(txtOfferStartTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime offerStartTime);
			TimeSpan startTime = offerStartTime.TimeOfDay;

			DateTime.TryParse(txtOfferEndTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime offerEndTime);
			TimeSpan endTime = offerEndTime.TimeOfDay;

			//Get the StartDate			
			DateTime.TryParse(txtOfferStartDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime offerStartDate);
			offerStartDate = offerStartDate + startTime;

			//Gets the End Date
			DateTime.TryParse(txtOfferEndDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime offerEndDate);			
			offerEndDate = offerEndDate + endTime;
			if (offerStartDate < campaignStartDate)
			{
				lblError.Text = "Offer start date should be greater than the Campaign start date.";
				return false;
			}
			else if (offerEndDate > campaignEndDate)
			{
				lblError.Text = "Offer end date should be less than the Campaign end date.";
				return false;
			}
			else if (offerEndDate < offerStartDate)
			{
				lblError.Text = "Offer end date should be greater than the offer start date.";
				return false;
			}
			else
			{
				lblError.Text = string.Empty;
			}

			return true;
		}

		/// <summary>
		/// Updates the campaign offers date range.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <param name="ifAll">if set to <c>true</c> [if all].</param>
		private void UpdateCampaignOffersDateRange(GridRecordItem item, bool ifAll)
		{
			if (item != null && ValidateOffers(item))
			{
				TextBox txtOfferStartDate = (System.Web.UI.WebControls.TextBox)item.FindControl("txtOfferStartDate");
				TextBox txtOfferEndDate = (System.Web.UI.WebControls.TextBox)item.FindControl("txtOfferEndDate");
				TextBox txtOfferStartTime = (System.Web.UI.WebControls.TextBox)item.FindControl("txtOfferStartTime");
				TextBox txtOfferEndTime = (System.Web.UI.WebControls.TextBox)item.FindControl("txtOfferEndTime");
				Label lblError = (System.Web.UI.WebControls.Label)item.FindControl("lblErrorMessage");

				ContainerGridRecord gridRecord = (ContainerGridRecord)item.Row;
				bool rowChecked = false;
				foreach (ContainerGridRecord childrow in gridRecord.RowIslands[0].Rows)
				{
					CheckBox chkOffer = (CheckBox)(childrow.Items[0].FindControl("chkOffer"));
					HiddenField hdnOfferId = (HiddenField)(childrow.Items[0].FindControl("hdnOfferId"));
					if (ifAll || chkOffer.Checked)
					{
						rowChecked = true;
						// do the update
						long offerId = Convert.ToInt64(hdnOfferId.Value);

						//Parse to TimeSpan
						DateTime.TryParse(txtOfferStartTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime offerStartTime);
						TimeSpan startTime = offerStartTime.TimeOfDay;

						DateTime.TryParse(txtOfferEndTime.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime offerEndTime);
						TimeSpan endTime = offerEndTime.TimeOfDay;

						//Get the StartDate
						DateTime.TryParse(txtOfferStartDate.Text, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime startDate);
						startDate = startDate + startTime;

						//Gets the End Date
						DateTime.TryParse(txtOfferEndDate.Text, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime endDate);						
						endDate = endDate + endTime;

						if (_manager.UpdateMasterOfferStartEndDate(offerId, startDate, endDate, _objSessionInfo.LoginName) > 0)
						{
							BindOffers();
						}
						else
						{
							lblMessage.Text = "Error Update";
						}
					}
				}

				if (!rowChecked)
				{
					lblError.Text = "One or more offer from within the Date Range must be selected.";
				}
				else
				{
					ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "hidePopup('offer'); SuccessMessage('The Offers has been successfully updated.',1);", true);
				}

			}
		}
		#endregion

		protected void btnCampaignOffer_Click(object sender, EventArgs e)
		{
			ScriptManager.RegisterStartupScript(this, GetType(), "showPopup", "showPopup('offer');", true);
		}

		protected void btnCloseOfferPopup_Click(object sender, EventArgs e)
		{
			ScriptManager.RegisterStartupScript(this, GetType(), "showPopup", "hidePopup('offer');", true);
		}

		protected void btnAddBCOPackage_Click(object sender, ImageClickEventArgs e)
		{
			lblErrorBCO.Text = string.Empty;
			hdnPackageId.Value = "0";
			txtName.Text = string.Empty;
			txtStartDateBCO.Text = string.Empty;
			txtEndDateBCO.Text = string.Empty;
			txtDisplayStartDateBCO.Text = string.Empty;
			txtDisplayEndDateBCO.Text = string.Empty;
			txtFriendlyDate.Text = string.Empty;
			txtDescription.Text = string.Empty;
			txtDisclaimer.Text = string.Empty;
			wdwBCOPackages.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
		}

		protected void lnkPackageName_Command(object sender, CommandEventArgs e)
		{
			try
			{
				var lnk = (LinkButton)sender;
				string CommandName;
				CommandName = e.CommandName;
				long packageId = Convert.ToInt64(e.CommandArgument);
				var bcoPackage = BcoPackages.FirstOrDefault(x => x.PackageId == packageId);
				txtName.Text = bcoPackage.Name;
				txtStartDateBCO.Text = bcoPackage.StartDate != null ? Convert.ToDateTime(bcoPackage.StartDate).ToShortDateString() : null;
				txtEndDateBCO.Text = bcoPackage.EndDate != null ? Convert.ToDateTime(bcoPackage.EndDate).ToShortDateString() : null;
				txtDisplayStartDateBCO.Text = bcoPackage.DisplayStartDate != null ? Convert.ToDateTime(bcoPackage.DisplayStartDate).ToShortDateString() : null;
				txtDisplayEndDateBCO.Text = bcoPackage.DisplayEndDate != null ? Convert.ToDateTime(bcoPackage.DisplayEndDate).ToShortDateString() : null;
				txtFriendlyDate.Text = bcoPackage.FriendlyDate != null ? Convert.ToString(bcoPackage.FriendlyDate) : null;
				txtDescription.Text = bcoPackage.Description;
				txtDisclaimer.Text = bcoPackage.Disclaimer;
				hdnPackageId.Value = Convert.ToString(bcoPackage.PackageId);

				txtStartDateBCO.Enabled = txtEndDateBCO.Enabled = txtDisplayStartDateBCO.Enabled = txtDisplayEndDateBCO.Enabled = txtFriendlyDate.Enabled = txtDescription.Enabled = txtDisclaimer.Enabled = txtName.Enabled = btnPackageSave.Enabled = btnSave.Enabled;

				wdwBCOPackages.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("lnkPackageName_Command", "ManageCampaignEdit", ex.Message);
			}

		}

		protected void btnPackageSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (!ValidateBcoPackage())
					return;

				if (ViewState["BCOPackages"] != null)
				{
					BcoPackages = (List<CampaignBCOPackage>)ViewState["BCOPackages"];
				}

				if (Convert.ToInt64(hdnPackageId.Value) > 0)
				{
					List<CampaignBCOPackage> packages = BcoPackages.Where(x => x.PackageId == Convert.ToInt64(hdnPackageId.Value)).ToList();
					if (packages != null && packages.Any())
					{
						foreach (CampaignBCOPackage package in packages)
						{
							package.Name = txtName.Text;
							package.Description = txtDescription.Text;
							package.Disclaimer = txtDisclaimer.Text;
							package.StartDate = !string.IsNullOrEmpty(txtStartDateBCO.Text) ? Convert.ToDateTime(txtStartDateBCO.Text) : (DateTime?)null;
							package.EndDate = !string.IsNullOrEmpty(txtEndDateBCO.Text) ? Convert.ToDateTime(txtEndDateBCO.Text) : (DateTime?)null;
							package.DisplayStartDate = !string.IsNullOrEmpty(txtDisplayStartDateBCO.Text) ? Convert.ToDateTime(txtDisplayStartDateBCO.Text) : (DateTime?)null;
							package.DisplayEndDate = !string.IsNullOrEmpty(txtDisplayEndDateBCO.Text) ? Convert.ToDateTime(txtDisplayEndDateBCO.Text) : (DateTime?)null;
							package.FriendlyDate = txtFriendlyDate.Text;
						}
					}
				}
				else
				{
					var packages = BcoPackages != null ? new List<CampaignBCOPackage>(BcoPackages) : new List<CampaignBCOPackage>();
					packages.Add(new CampaignBCOPackage
					{
						Name = txtName.Text,
						Description = txtDescription.Text,
						Disclaimer = txtDisclaimer.Text,
						StartDate = !string.IsNullOrEmpty(txtStartDateBCO.Text) ? Convert.ToDateTime(txtStartDateBCO.Text) : (DateTime?)null,
						EndDate = !string.IsNullOrEmpty(txtEndDateBCO.Text) ? Convert.ToDateTime(txtEndDateBCO.Text) : (DateTime?)null,
						DisplayStartDate = !string.IsNullOrEmpty(txtDisplayStartDateBCO.Text) ? Convert.ToDateTime(txtDisplayStartDateBCO.Text) : (DateTime?)null,
						DisplayEndDate = !string.IsNullOrEmpty(txtDisplayEndDateBCO.Text) ? Convert.ToDateTime(txtDisplayEndDateBCO.Text) : (DateTime?)null,
						FriendlyDate = txtFriendlyDate.Text,
						Mode = "Add",
						PackageId = packages.OrderByDescending(x => x.PackageId).FirstOrDefault() != null ? packages.OrderByDescending(x => x.PackageId).FirstOrDefault().PackageId + 1 : 1,
						Active = true
					});
					BcoPackages = new List<CampaignBCOPackage>(packages);
				}
				wdgBCOPackages.ClearDataSource();
				if (BcoPackages != null && BcoPackages.Count > 0)
				{
					wdgBCOPackages.DataSource = BcoPackages.Where(x => x.Active == true).ToList();
					wdgBCOPackages.DataBind();
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnPackageSave_Click", "ManageCampaignEdit", ex.Message);
			}
			wdwBCOPackages.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
		}

		protected void btnPackageCancel_Click(object sender, EventArgs e)
		{
			wdwBCOPackages.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
		}

		private bool ValidateBcoPackage()
		{
			// start date and end date--------------

			if (FormValidator.IsRequired(txtName, lblErrorBCO, "Name")) return false;

			if (!string.IsNullOrEmpty(txtStartDateBCO.Text))
			{
				if (FormValidator.IsValidDateTime(txtStartDateBCO.Text, lblErrorBCO, "Start Date")) return false;
			}

			if (!string.IsNullOrEmpty(txtEndDateBCO.Text))
			{
				if (FormValidator.IsValidDateTime(txtEndDateBCO.Text, lblErrorBCO, "End Date")) return false;
			}

			if (string.IsNullOrEmpty(txtStartDateBCO.Text) && !string.IsNullOrEmpty(txtEndDateBCO.Text))
			{
				if (FormValidator.IsRequired(txtStartDateBCO, lblErrorBCO, "Start Date")) return false;
			}

			if (!string.IsNullOrEmpty(txtStartDateBCO.Text) && string.IsNullOrEmpty(txtEndDateBCO.Text))
			{
				if (FormValidator.IsRequired(txtEndDateBCO, lblErrorBCO, "End Date")) return false;
			}
			if (!string.IsNullOrEmpty(txtStartDateBCO.Text) && !string.IsNullOrEmpty(txtEndDateBCO.Text))
			{
				Label lblMsg = new Label();
				if (!FormValidator.ValidToFromDateValidate(txtEndDateBCO.Text, txtStartDateBCO.Text, lblMsg, "end date"))
				{
					lblErrorBCO.Text = lblMsg.Text;
					return false;
				}
			}

			if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtEndDate.Text))
			{
				if (Convert.ToDateTime(txtStartDateBCO.Text) < Convert.ToDateTime(txtStartDate.Text) || Convert.ToDateTime(txtEndDateBCO.Text) > Convert.ToDateTime(txtEndDate.Text))
				{
					lblErrorBCO.Text = "BCO package duration must be within campaign date range.";
					return false;
				}
			}

			// Display start  date and Display end date--------------
			if (!string.IsNullOrEmpty(txtDisplayStartDateBCO.Text))
			{
				if (FormValidator.IsValidDateTime(txtDisplayStartDateBCO.Text, lblErrorBCO, "Display Start Date")) return false;
			}

			if (!string.IsNullOrEmpty(txtDisplayEndDateBCO.Text))
			{
				if (FormValidator.IsValidDateTime(txtDisplayEndDateBCO.Text, lblErrorBCO, "Display End Date")) return false;
			}

			if (!string.IsNullOrEmpty(txtDisplayStartDateBCO.Text) && string.IsNullOrEmpty(txtDisplayEndDateBCO.Text))
			{
				if (FormValidator.IsRequired(txtDisplayEndDateBCO, lblErrorBCO, "Display End Date")) return false;
			}

			if (string.IsNullOrEmpty(txtDisplayStartDateBCO.Text) && !string.IsNullOrEmpty(txtDisplayEndDateBCO.Text))
			{
				if (FormValidator.IsRequired(txtDisplayStartDateBCO, lblErrorBCO, "Display Start Date")) return false;
			}

			if (!string.IsNullOrEmpty(txtDisplayStartDateBCO.Text) && !string.IsNullOrEmpty(txtDisplayEndDateBCO.Text))
			{
				Label lblMsg = new Label();
				if (!FormValidator.ValidToFromDateValidate(txtDisplayEndDateBCO.Text, txtDisplayStartDateBCO.Text, lblMsg, "Display end date"))
				{
					lblErrorBCO.Text = lblMsg.Text;
					return false;
				}
			}

			if (BcoPackages != null && hdnPackageId.Value == "0")
			{
				if (BcoPackages.Where(x => x.Name.ToUpper() == txtName.Text.ToUpper() && x.Active == true).Count() > 0)
				{
					lblErrorBCO.Text = "BCO Package already exist";
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Handles the Click event of the btnDeploy control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnDeploy_Click(object sender, EventArgs e)
		{
			try
			{
				var objEntity = new CampaignCodes { CampaignId = CampaignId, CampaignStatus = -1 };
				AuthorizeExt1.Refresh();
				var overridedal = new OverrideDAL();
				UC_X_OverrideType overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.DeployCampaign)[0];
				if (overridetype.RequireComment || overridetype.RequirePassword || overridetype.RequireReason ||
					overridetype.ShowComment || overridetype.ShowPassword || overridetype.ShowReason)
				{
					AuthorizeExt1.Process(objEntity, overridetype);
					//wdwCampainDeployAction.Header.CaptionText = AUTHORIZATION;
					//wdwCampainDeployAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
					ScriptManager.RegisterStartupScript(this, GetType(), "showPopup", "showPopup('auth');", true);

				}
				else
				{
					long transId = _manager.DeployCampaign(objEntity.CampaignId, _objSessionInfo.LoginName, base.Context.Request.UserHostAddress, Convert.ToInt64(base.Session[DEFAULT_PROP]));
					if (transId > 0)
					{
						ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "SuccessMessage('Successfully deployed!',1);", true);
						btnDeploy.Enabled = false;
						btnSave.Enabled = _objGroupPermission.CAMPAIGNSUSPEND;
					}
					else
					{
						ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE, "SuccessMessage('Deployment failed. Please try again.',0);", true);
					}
					btnCloseOnly.Visible = true;
					btnClose.Visible = false;
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnDeploy_Click", "ManageCampaignEdit", ex.Message);
			}
		}

		protected void DeployAuthrizationClose(object sender, EventArgs e)
		{
			//wdwCampainDeployAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
			ScriptManager.RegisterStartupScript(this, GetType(), "hidePopup", "hidePopup('auth');", true);
		}

		/// <summary>
		/// Deploys the authrization success.
		/// </summary>
		/// <param name="sender">The sender.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void DeployAuthrizationSuccess(object sender, EventArgs e)
		{
			var objEntity = (CampaignCodes)sender;
			if (objEntity.CampaignId > 0)
			{
				base.ViewState[SAVED_CAMPAIGN_ID] = Convert.ToString(objEntity.CampaignId);
				ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE,
					objEntity.CampaignStatus == -1
						? "SuccessMessage('Successfully deployed!',1);"
						: "SuccessMessage('The Record has been successfully updated.',1);", true);
				btnDeploy.Enabled = false;
				if (!_objGroupPermission.CAMPAIGNSUSPEND)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
			}
			else
			{
				ScriptManager.RegisterStartupScript(this, GetType(), SUCCESS_MESSAGE,
					objEntity.CampaignStatus == -1
						? "SuccessMessage('Deployment failed. Please try again.',1);"
						: "SuccessMessage('The changes has been successfully saved.',1);", true);
			}
			if (objEntity.CampaignStatus == -1)
			{
				btnClose.Visible = true;
			}
			ScriptManager.RegisterStartupScript(this, GetType(), "hidePopup", "hidePopup('auth');", true);
			//wdwCampainDeployAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
		}

		protected void btnCloseOnly_Click(object sender, EventArgs e)
		{
			btnClose.Visible = true;
			btnCloseOnly.Visible = false;
			ScriptManager.RegisterStartupScript(this, GetType(), "Close", "Close();", true);
		}

		protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (_objGroupPermission.EDITCAMPAIGNSTATUS)
			{
				btnSave.Enabled = true;
				return;
			}

			if (ddlStatus.SelectedItem.Text == "Suspended")
			{
				btnSave.Enabled = !IsCampaignSuspended;
			}
			else if (ddlStatus.SelectedItem.Text == "Active")
			{
				btnSave.Enabled = !IsCampaignActive;
			}
			else if (ddlStatus.SelectedItem.Text == "Inactive")
			{
				btnSave.Enabled = !IsCampaignInactive;
			}
			else if (ddlStatus.SelectedItem.Text == "Expired")
			{
				btnSave.Enabled = !IsCampaignExpired;
			}
		}

		protected void EnabaleDisableBcoContent(bool isBcoEnabled)
		{
			dvBCOPackages.Visible = isBcoEnabled;
		}

		protected void btnCampaignImage_Click(object sender, EventArgs e)
		{
			Response.Redirect("ManageCampaignPhoto.aspx?Campid=" + Convert.ToString(CampaignId) + "&mode=" + Mode, false);
		}

		protected void btnCampaignDocument_Click(object sender, EventArgs e)
		{
			Response.Redirect("ManageCampaignDocument.aspx?Campid=" + Convert.ToString(CampaignId) + "&mode=" + Mode, false);
		}

		protected void btnRemovePlayer_Click(object sender, EventArgs e)
		{
			ScriptManager.RegisterStartupScript(this, GetType(), "showdialogData", "showRemovePlayerDialog();", true);
		}

		protected void btnRemovePlayers_Click(object sender, EventArgs e)
		{
			try
			{
				lblerrorMessage.Text = string.Empty;
				lblPlayerName.Text = string.Empty;
				txtPlayer.Text = string.Empty;
				Session["Invalidpassword"] = string.Empty;
				ScriptManager.RegisterStartupScript(this, GetType(), "HidePopUp", "HidePopUp();", true);
				ucOverride1.OverrideTypeID = (long)OverRideType.RemovePlayer;
				if (ucOverride1.ShowUI)
					ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthenticationPopup", "AuthenticationPopup('Validation');", true);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnRemovePlayers_Click", "ManageCampaignEdit", ex.Message);
			}

		}

		protected void btnCancelPlayer_Click(object sender, EventArgs e)
		{
			lblerrorMessage.Text = string.Empty;
			lblPlayerName.Text = string.Empty;
			txtPlayer.Text = string.Empty;
			ScriptManager.RegisterStartupScript(this, GetType(), "HidePopUp", "HidePopUp();", true);
		}

		protected void lnkPlayerSearch_Click(object sender, EventArgs e)
		{
			try
			{
				PlayerManager objPlayer = new PlayerManager();
				PlayerDAL ObjPlayerInfo = new PlayerDAL();
				DataSet lstPlayerInfo = new DataSet();
				DateTime dt = DateTime.MinValue;
				string playerID = txtPlayer.Text.Trim();
				if (playerID.Contains("'"))
					playerID = Regex.Replace(playerID, @"(')", "''");
				if (playerID.Contains(","))
					playerID = Regex.Replace(playerID, @"(,)", "€");
				if (playerID.Contains("'"))
					playerID = Regex.Replace(playerID, @"(')", "''");
				if (playerID.Contains(","))
					playerID = Regex.Replace(playerID, @"(,)", "€");
				if (txtPlayer.Text != "" && txtPlayer.Text != "Player Id")
				{
					string uvPlayerId = string.Empty, externalPlayerID = string.Empty;
					uvPlayerId = StringModifier.AdjustUniversalPlayerIdLength(txtPlayer.Text.Trim(), out externalPlayerID);

					GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
					long Ln_Flag = objPlayer.PlayerExists(Convert.ToString(uvPlayerId),
						objGroupPermission.VIEWDISCREET);
					if (Ln_Flag > 0)
					{
						lstPlayerInfo = manager.getPlayerInfo(uvPlayerId);
						if (lstPlayerInfo.Tables[0].Rows.Count > 0)
						{
							Session["VoidPlayerID"] = lstPlayerInfo.Tables[0].Rows[0]["PlayerID"];
							DataSet dsGrid = _manager.GetCampaignOffersByCampaignAndPlayerID(CampaignId, Convert.ToInt64(lstPlayerInfo.Tables[0].Rows[0]["PlayerID"]));
							if (dsGrid != null && dsGrid.Tables[0].Rows.Count > 0)
							{
								btnRemovePlayers.Enabled = true;
								lblPlayerName.Text = "  - { " + lstPlayerInfo.Tables[0].Rows[0]["FirstName"].ToString() + " " + lstPlayerInfo.Tables[0].Rows[0]["LastName"].ToString() + " }";
								lblerrorMessage.Text = string.Empty;
							}
							else
							{
								lblerrorMessage.Text = "No active offer assigned to Player.";
								lblPlayerName.Text = string.Empty;
							}
						}
						else
						{
							lblerrorMessage.Text = "Player not found.";
							lblPlayerName.Text = string.Empty;
						}
					}
					else
					{
						lblerrorMessage.Text = "Player not found.";
						lblPlayerName.Text = string.Empty;
					}
				}
				else
				{
					lblerrorMessage.Text = "Please enter playerID.";
					lblPlayerName.Text = string.Empty;
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("lnkPlayerSearch_Click", "lnkPlayerSearch_Click", ex.Message);
			}
		}

		protected void ucOverride1_OnCancel(object sender, EventArgs e)
		{
			ucOverride1.OverrideTypeID = (long)OverRideType.RemovePlayer;
			ScriptManager.RegisterStartupScript(this, GetType(), "HideAuthurization", "HideAuthurization();", true);
		}
		protected void ucOverride1_OnOK(object sender, OverrideEventArgs e)
		{
			try
			{
				if ((string)Session["Invalidpassword"] != "InvalidPass")
				{
					if (Session["VoidPlayerID"] != null && !String.IsNullOrWhiteSpace(Convert.ToString(Session["VoidPlayerID"])))
					{
						long? sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
						string userId = _objSessionInfo.LoginName;
						string authorizerID = OverRideType.RemovePlayer.ToString();
						long result = _manager.VoidByOfferCampaignId(CampaignId, Convert.ToInt64(Session["VoidPlayerID"]), _objSessionInfo.LoginName, sourcePropertyID, userId, authorizerID);
						lblerrorMessage.Text = string.Empty;
						lblPlayerName.Text = string.Empty;
						txtPlayer.Text = string.Empty;
						ScriptManager.RegisterStartupScript(this, GetType(), "HideAuthurization", "HideAuthurization();", true);
						ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Player removed successfully.',0);", true);
						Session["VoidPlayerID"] = null;
					}
				}

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("ucOverride1_OnOK", GetType().Name, ex.Message);
			}
		}

		protected void btnRemoveAllPlayer_Click(object sender, EventArgs e)
		{
			try
			{
				long? sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
				string userId = _objSessionInfo.LoginName;
				string authorizerID = null;
				long result = _manager.VoidByOfferAllPlayerCampaignId(CampaignId, _objSessionInfo.LoginName, sourcePropertyID, userId, authorizerID);
				lblerrorMessage.Text = string.Empty;
				ScriptManager.RegisterStartupScript(this, GetType(), "HidePopUp", "HidePopUp();", true);
				ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Players removed successfully.',0);", true);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnRemoveAllPlayer_Click", GetType().Name, ex.Message);
			}

		}
		protected void btnEmailNotification_Click(object sender, EventArgs e)
		{
			lblEmailError.Text = "";
			//wdgEmailNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;

			DataSet ds = _manager.GetPrePostMessageData(objCampaignEmailNotification);
			if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
			{
				PreApprovalMessage.InnerHtml = Convert.ToString(ds.Tables[0].Rows[0]["PreApprovalToken"]);
			}
			if (ds != null && ds.Tables.Count > 0 && ds.Tables[1].Rows.Count > 0)
			{
				PostApprovalMessage.InnerHtml = Convert.ToString(ds.Tables[1].Rows[0]["PostApprovalToken"]);
			}
			if (dsEmail != null && dsEmail.Count > 0)
				binddataEmail();
			else
				chkEmailNotification.Checked = false;
			updEmailNotification.Update();
			ScriptManager.RegisterStartupScript(this, GetType(), "showPopup", "showPopup('email');", true);

		}

		protected void btnSaveEmailNotification_Click(object sender, EventArgs e)
		{
			try
			{
				if (ValidateEmail())
				{
					if (dsEmail != null && dsEmail.Count > 0)
						objCampaignEmailNotification.ID = dsEmail[0].ID;
					objCampaignEmailNotification.CampaignID = CampaignId;
					objCampaignEmailNotification.CampaignNotificationEmailID = Convert.ToInt64(ddlEmailNotification.SelectedValue);
					objCampaignEmailNotification.Active = true;
					objCampaignEmailNotification.CreatedBy = _objSessionInfo.LoginName;
					objCampaignEmailNotification.UpdatedBy = _objSessionInfo.LoginName;
					long result = _manager.CampaignNotificationEmail_InsUpd(objCampaignEmailNotification);
					if (result > 0)
					{

						ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "hidePopup('email'); SuccessMessage('Email notification saved successfully.',0);", true);
						//wdgEmailNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnSaveEmailNotification_Click", GetType().Name, ex.Message);
			}
		}
		private void BindDropDownEmail(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "Select One")
		{
			try
			{
				drpObject.DataSource = dataBinder;
				drpObject.DataTextField = text;
				drpObject.DataValueField = value;
				drpObject.DataBind();
				var li = new ListItem { Text = customSelectText, Value = "-1" };
				drpObject.Items.Insert(0, li);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("BindDropDownEmail", "PlayerIdentity Page", ex.Message);
			}
		}
		private void BindDropdownEmail()
		{
			CampaignNotificationEmailDAL objCampaignNotificationEmail = new CampaignNotificationEmailDAL();
			try
			{
				List<CampaignNotificationEmail> ds = objCampaignNotificationEmail.GetAllNotificationEmail(null, true, null);
				ddlEmailNotification.Items.Clear();
				if (ds != null && ds.Count > 0)
				{
					BindDropDownEmail(ddlEmailNotification, ds, "ID", "EmailAddress");
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("ddlEmailNotification_SelectedIndexChanged", "ManageCampaignEdit", ex.Message);
			}
		}

		protected void btnCancelEmailNotification_Click(object sender, EventArgs e)
		{
			//wdgEmailNotification.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
			ScriptManager.RegisterStartupScript(this, GetType(), "hidePopup", "hidePopup('email');", true);
		}

		protected void chkEmailNotification_CheckedChanged(object sender, EventArgs e)
		{
			lblEmailError.Text = "";
			if (chkEmailNotification.Checked)
				ddlEmailNotification.Enabled = true;
			else
				ddlEmailNotification.Enabled = false;
		}
		public bool ValidateEmail()
		{
			if (!chkEmailNotification.Checked)
			{
				lblEmailError.Text = "Please check checkbox to send notification.";
				return false;
			}
			else if (!(Convert.ToInt64(ddlEmailNotification.SelectedValue) > 0))
			{
				lblEmailError.Text = "Please select an email id.";
				return false;
			}
			if (PreApprovalMessage.InnerHtml == "")
			{
				lblEmailError.Text = "Please save data in PreApproval Message from Campaign Email Notification menu.";
				return false;
			}
			if (PostApprovalMessage.InnerHtml == "")
			{
				lblEmailError.Text = "Please save data in PostApproval Message from Campaign Email Notification menu.";
				return false;
			}
			return true;
		}
		public void binddataEmail()
		{

			ddlEmailNotification.SelectedValue = Convert.ToString(dsEmail[0].CampaignNotificationEmailID);
			chkEmailNotification.Checked = true;
			ddlEmailNotification.Enabled = true;
		}
	}

}
