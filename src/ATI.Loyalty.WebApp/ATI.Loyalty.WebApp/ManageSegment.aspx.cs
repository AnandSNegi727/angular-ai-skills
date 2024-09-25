using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using System.Data;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using Infragistics.Web.UI.ListControls;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;


namespace ATI.Loyalty.WebApp
{
	/// <summary>
	/// 
	/// </summary>
	/// <seealso cref="System.Web.UI.Page" />
	public partial class ManageSegment : BasePage
	{
		#region Members
		/// <summary>
		/// The manager
		/// </summary>
		CampaignManagementManager manager = new CampaignManagementManager();
		/// <summary>
		/// The object session information
		/// </summary>
		SessionInfo objSessionInfo = new SessionInfo();
		/// <summary>
		/// The object segment global
		/// </summary>
		Segment objSegmentGlobal = new Segment();
		/// <summary>
		/// The object group permission
		/// </summary>
		GroupPermissionInfo _objGroupPermission;

		/// <summary>
		/// Gets or sets the status.
		/// </summary>
		/// <value>
		/// The status.
		/// </value>
		private string _status
		{
			get { return (string)ViewState["status"]; }
			set { ViewState["status"] = value; }
		}
		/// <summary>
		/// The campaign identifier
		/// </summary>
		long CampaignID = 0;
		/// <summary>
		/// The segment identifier
		/// </summary>
		long SegmentID = 0;
		#endregion

		#region Constants
		private const string Cid = "cid";
		#endregion

		#region Page Load Events
		/// <summary>
		/// Handles the Load event of the Page control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Session["GROUPPERMISSIONS"] != null)
				_objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

			if (!_objGroupPermission.UPDATECAMPAIGN)
			{
				btnSave.Enabled = false;
				lnkAddNewSegment.Enabled = false;
				btnClearSegment.Enabled = false;
			}

			lblMessage.Text = "";
			if (this.ValidatePageOnInitialization("VIEWCAMPAIGNSEGMENT", "Manage Segment", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
			{
				if (!Page.IsPostBack)
				{
					btnSave.Enabled = false;
					DataSet ds = null;
					if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
					{
						CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
						ds = manager.GetCampaignDetails(CampaignID);
						GetBreadCrumb(CampaignID);
						hdnCampaignID.Value = Convert.ToString(CampaignID);
						objSegmentGlobal.CampaignID = CampaignID;
						LoadSegmentSearchData(objSegmentGlobal);
						BindStatus();
					}
					if (Request.QueryString["sid"] != "" && Request.QueryString["sid"] != null)
					{
						SegmentID = Convert.ToInt64(Request.QueryString["sid"]);
						LoadSelectedSegment(SegmentID);
						rblistSegment.SelectedValue = SegmentID.ToString();
					}

					if ((ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0) && (Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Suspended") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Inactive") || Convert.ToString(ds.Tables[0].Rows[0]["CampaignStatus"]).Equals("Expired")) && !_objGroupPermission.EDITCAMPAIGNSTATUS)
					{
						EnableControls(false);
					}
				}
			}
		}

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion

        #region Page Events

        /// <summary>
        /// Handles the Click event of the LinkbtnClearFilters control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void LinkbtnClearFilters_Click(object sender, EventArgs e)
		{
			ResetAllFilters();
			if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
			{
				CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
				if (CampaignID > 0)
				{
					objSegmentGlobal.CampaignID = CampaignID;
					LoadSegmentSearchData(objSegmentGlobal);
				}
			}

		}

		/// <summary>
		/// Handles the Click event of the btnClearSegment control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnClearSegment_Click(object sender, EventArgs e)
		{
			try
			{
				if (hdnSegmentID.Value != "")
				{
					Segment objSegment = new Segment();
					objSegment.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
					objSegment.UpdatedBy = objSessionInfo.LoginName;
					long result = manager.ClearPlayersFromSegment(objSegment);
					if (result > 0)
					{
						objSegmentGlobal.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
						LoadSegmentSearchData(objSegmentGlobal);
						ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully saved.');", true);
					}
					ResetAll();
				}
				else
				{
					ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Select a segment from the list.');", true);
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnClearSegment_Click", "ManageSegment", ex.Message);
				ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes haven't been saved.');", true);
			}
		}

		/// <summary>
		/// Handles the Click event of the btnViewPlayers control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnViewPlayers_Click(object sender, EventArgs e)
		{
			if ((hdnCampaignID.Value != "") && (hdnSegmentID.Value != ""))
			{
				Response.Redirect("ManageSegmentPlayers.aspx?cid=" + hdnCampaignID.Value + "&sid=" + hdnSegmentID.Value, false);
			}
			else
			{
				ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Select a segment from the list.');", true);
			}
		}

		/// <summary>
		/// Handles the Click event of the btnViewOffers control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnViewOffers_Click(object sender, EventArgs e)
		{
			if ((hdnCampaignID.Value != "") && (hdnSegmentID.Value != ""))
			{
				Response.Redirect("ManageMasterOffers.aspx?cid=" + hdnCampaignID.Value + "&sid=" + hdnSegmentID.Value, false);
			}
			else
			{
				ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Select a segment from the list.');", true);
			}

		}

		/// <summary>
		/// Handles the Click event of the btnCancel control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			if (txtSegmentName.Enabled)
			{
				ResetAll();
				return;
			}
			if (Request.QueryString[Cid] != "" && Request.QueryString[Cid] != null)
			{
				CampaignID = Convert.ToInt64(Request.QueryString[Cid]);
				Response.Redirect("ManageCampaignEdit.aspx?Campid=" + CampaignID + "&mode=View", false);
			}
		}

		/// <summary>
		/// Handles the Click event of the lnkAddNewSegment control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
		protected void lnkAddNewSegment_Click(object sender, EventArgs e)
		{
			ResetAll();

			ResetAllFilters();

			if (Request.QueryString["cid"] != "" && Request.QueryString["cid"] != null)
			{
				CampaignID = Convert.ToInt64(Request.QueryString["cid"]);
				if (CampaignID > 0)
				{
					objSegmentGlobal.CampaignID = CampaignID;
					LoadSegmentSearchData(objSegmentGlobal);
				}
			}
			txtSegmentName.Focus();

			if (_objGroupPermission.UPDATECAMPAIGNSEGMENT)
			{
				btnSave.Enabled = true;
				txtSegmentName.Enabled = true;
				ddlStatus.Enabled = true;
			}
			else
			{
				btnSave.Enabled = false;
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
				if (Validation())
				{
					Segment objSegment = new Segment();
					objSegment.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
					objSegment.SegmentName = txtSegmentName.Text.Trim();
					objSegment.IsActive = ddlStatus.SelectedValue;
					objSegment.TotalOffer = txtOffers.Text.Trim();
					objSegment.TotalPlayer = txtPlayers.Text.Trim();
					objSegment.SegmentRedemptions = txtRedemptions.Text.Trim();
					if (hdnSegmentID.Value != "")
					{
						objSegment.UpdatedBy = objSessionInfo.LoginName;
						objSegment.SegmentID = Convert.ToInt64(hdnSegmentID.Value);
						long result = manager.UpdateSegment(objSegment);
						if (result > 0)
						{
							objSegmentGlobal.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
							LoadSegmentSearchData(objSegmentGlobal);
							ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully saved.');", true);
						}
					}
					else
					{
						objSegment.CreatedBy = objSessionInfo.LoginName;
						long result = manager.InsertSegment(objSegment);
						if (result > 0)
						{
							objSegmentGlobal.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
							LoadSegmentSearchData(objSegmentGlobal);
							ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes have been successfully saved.');", true);
						}
					}
					ResetAll();
					ClearStatus();
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageSegment", ex.Message);
				ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('The changes haven't been saved.');", true);

			}
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the rblistSegment control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
		protected void rblistSegment_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				SegmentID = Convert.ToInt64(rblistSegment.SelectedValue);
				LoadSelectedSegment(SegmentID);
				var dsCampaignDetails = manager.GetCampaignDetails(Convert.ToInt64(Request.QueryString["cid"]));
				if (dsCampaignDetails != null && dsCampaignDetails.Tables.Count > 0)
				{
					if (Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignStatus"]).Equals("Suspended") || Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignStatus"]).Equals("Inactive") || Convert.ToString(dsCampaignDetails.Tables[0].Rows[0]["CampaignStatus"]).Equals("Expired"))
					{
						if (!_objGroupPermission.EDITCAMPAIGNSTATUS)
							EnableControls(false);
					}
				}
				if (!_objGroupPermission.UPDATECAMPAIGNSEGMENT)
				{
					btnSave.Enabled = false;
					txtSegmentName.Enabled = false;
					ddlStatus.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("rblistSegment_SelectedIndexChanged", "ManageSegment", ex.Message);

			}

		}

		/// <summary>
		/// Handles the Click event of the linkbtnSearch control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void linkbtnSearch_Click(object sender, EventArgs e)
		{
			try
			{
				Segment objSegment = new Segment();
				objSegment.CampaignID = Convert.ToInt64(hdnCampaignID.Value);
				objSegment.SegmentName = txtSegmentNameFilter.Text.Trim();
				var statuslist = string.Join(", ", wddStatus.Items.Cast<Infragistics.Web.UI.ListControls.DropDownItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
				objSegment.IsActive = statuslist == string.Empty ? null : statuslist;
				LoadSegmentSearchData(objSegment);

			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("linkbtnSearch_Click", "ManageSegment", ex.Message);
			}

		}

		/// <summary>
		/// Handles the SelectionChanged event of the wddStatus control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs"/> instance containing the event data.</param>
		protected void wddStatus_SelectionChanged(object sender, Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs e)
		{
			if (e.NewSelection is DropDownItem[])
			{
				var items = e.NewSelection as DropDownItem[];
				_status = string.Join(", ", items.Select(i => i.Value));
			}
		}

		#endregion

		#region Methods

		/// <summary>
		/// Loads the selected segment.
		/// </summary>
		/// <param name="SegmentID">The segment identifier.</param>
		private void LoadSelectedSegment(long SegmentID)
		{
			if (SegmentID > 0)
			{
				hdnSegmentID.Value = Convert.ToString(SegmentID);
				DataSet dsSegmentDetails = new DataSet();
				Segment objSegment = new Segment();
				objSegment.SegmentID = SegmentID;
				if (Session["DefaultProp"] != null && !string.IsNullOrEmpty(Session["DefaultProp"].ToString()))
				{
					objSegment.PropertyId = Convert.ToInt64(Session["DefaultProp"]);
				}
				dsSegmentDetails = manager.GetSegmentBySegmentID(objSegment);
				if (dsSegmentDetails != null && dsSegmentDetails.Tables.Count > 0)
				{
					txtSegmentName.Text = Convert.ToString(dsSegmentDetails.Tables[0].Rows[0]["SegmentName"]);
					txtSegmentUID.Text = Convert.ToString(dsSegmentDetails.Tables[0].Rows[0]["SegmentID"]);
					ddlStatus.SelectedValue = Convert.ToString(dsSegmentDetails.Tables[0].Rows[0]["IsActive"]);
					txtOffers.Text = Convert.ToString(dsSegmentDetails.Tables[0].Rows[0]["TotalOffer"]);
					txtPlayers.Text = Convert.ToString(dsSegmentDetails.Tables[0].Rows[0]["TotalPlayer"]);
					txtRedemptions.Text = Convert.ToString(dsSegmentDetails.Tables[0].Rows[0]["SegmentRedemptions"]);
					hdnsegmentName.Value = txtSegmentName.Text;
					if (dsSegmentDetails.Tables[0].Rows[0]["IsExpired"].ToString() == "True")
					{
						string popUpScriptExpire = string.Format("ShowAlertModalPopup('warn','Offer Expired', 'All offers within {0} segment have been expired.');", txtSegmentName.Text);
						ScriptManager.RegisterStartupScript(Page, this.GetType(), "PumaMessage1", popUpScriptExpire, true);
					}
				}
				if (txtPlayers.Text == "0")
				{
					btnClearSegment.Enabled = false;
					btnViewPlayers.Enabled = true;
				}
				else
				{
					if (!_objGroupPermission.UPDATECAMPAIGN)
					{
						btnClearSegment.Enabled = false;
					}
					else
					{
						btnClearSegment.Enabled = true;
					}
					btnViewPlayers.Enabled = true;
				}
				if (txtOffers.Text == "0")
				{
					btnClearSegment.Enabled = false;
					btnViewPlayers.Enabled = false;
				}
				btnSave.Enabled = true;
				txtSegmentName.Enabled = true;
				ddlStatus.Enabled = true;
			}
		}

		/// <summary>
		/// Resets all.
		/// </summary>
		public void ResetAll()
		{
			txtSegmentName.Text = string.Empty;
			txtSegmentUID.Text = string.Empty;
			txtOffers.Text = string.Empty;
			txtPlayers.Text = string.Empty;
			txtRedemptions.Text = string.Empty;
			hdnSegmentID.Value = string.Empty;
			ddlStatus.SelectedIndex = -1;
			rblistSegment.ClearSelection();
			btnClearSegment.Enabled = false;
			btnViewPlayers.Enabled = false;
			btnSave.Enabled = false;
			txtSegmentName.Enabled = false;
			ddlStatus.Enabled = false;
		}

		/// <summary>
		/// Resets all filters.
		/// </summary>
		public void ResetAllFilters()
		{
			txtSegmentNameFilter.Text = string.Empty;
			ClearStatus();
		}

		/// <summary>
		/// Loads the segment search data.
		/// </summary>
		/// <param name="objSegment">The object segment.</param>
		private void LoadSegmentSearchData(Segment objSegment)
		{
			try
			{
				var objSegmentData = new List<Segment>();
				objSegmentData = manager.GetSegmentByCampaign(objSegment);
				List<long> privateSegmentId = new List<long>();
				foreach(Segment seg in objSegmentData)
				{
					if(IsPrivateSegment(seg.SegmentID) && !_objGroupPermission.MANAGEPRIVATEOFFER)
					{
						privateSegmentId.Add(seg.SegmentID);
					}
				}
			    objSegmentData.RemoveAll(x => privateSegmentId.Any(y => y == x.SegmentID));
				rblistSegment.DataSource = objSegmentData;
				rblistSegment.DataValueField = "SegmentID";
				rblistSegment.DataTextField = "SegmentName";
				rblistSegment.DataBind();
				ResetAll();
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("LoadSegmentSearchData", "ManageSegment", ex.Message);
			}
		}

		/// <summary>
		/// Binds the status.
		/// </summary>
		private void BindStatus()
		{
			DataTable dtStatus = new DataTable();
			dtStatus.Columns.Add(new DataColumn("Name", typeof(System.String)));
			dtStatus.Columns.Add(new DataColumn("ID", typeof(System.String)));

			dtStatus.Rows.Add(new string[] { "Active", "1" });
			dtStatus.Rows.Add(new string[] { "Inactive", "0" });

			wddStatus.DataSource = dtStatus;
			wddStatus.TextField = "Name";
			wddStatus.ValueField = "ID";
			wddStatus.DataBind();
			ClearStatus();
		}

		/// <summary>
		/// Validations this instance.
		/// </summary>
		/// <returns></returns>
		private bool Validation()
		{
			if (FormValidator.IsRequired(txtSegmentName, lblMessage, "Segment Name")) return false;
			CampaignID = Convert.ToInt64(hdnCampaignID.Value);
			if (hdnSegmentID.Value != "")
			{
				List<Segment> list = manager.GetSegmentsByCampaignIdAll(CampaignID);
				list = list.FindAll(x => x.SegmentName.ToLower() == txtSegmentName.Text.ToLower().Trim() && x.CampaignID == CampaignID && x.SegmentName != hdnsegmentName.Value);
				if (list.Count > 0)
				{
					ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Segment already exists for this Campaign.');", true);
					return false;
				}
			}
			else
			{
				List<Segment> list = manager.GetSegmentsByCampaignIdAll(CampaignID);
				list = list.FindAll(x => x.SegmentName.ToLower() == txtSegmentName.Text.ToLower().Trim() && x.CampaignID == CampaignID);

				if (list.Count > 0)
				{
					ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Segment already exists for this Campaign.');", true);
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Clears the status.
		/// </summary>
		public void ClearStatus()
		{
			wddStatus.ClearSelection();
			wddStatus.SelectedItemIndex = 0;
			wddStatus.SelectedItems.Clear();
			wddStatus.CurrentValue = "Active";
		}

		/// <summary>
		/// Gets the bread crumb.
		/// </summary>
		/// <param name="CampaignID">The campaign identifier.</param>
		public void GetBreadCrumb(long CampaignID)
		{
			var campaignDetail = manager.GetCampaignDetails(CampaignID);
			var campaignName = string.Empty;
			if (campaignDetail != null && campaignDetail.Tables.Count > 0)
			{
				campaignName = Convert.ToString(campaignDetail.Tables[0].Rows[0]["CampaignName"]);
			}
			dvBCSegment.InnerHtml = string.Format("<span><a class='breadcrumb' href='ManageCampaignEdit.aspx?Campid={0}&mode=View'>{1}</a></span><span>  >>  Manage Segment<span>", CampaignID.ToString(), campaignName);
		}
		/// <summary>
		/// Enables the controls.
		/// </summary>
		/// <param name="Enable">if set to <c>true</c> [enable].</param>
		private void EnableControls(bool Enable)
		{
			txtSegmentName.Enabled = Enable;
			ddlStatus.Enabled = Enable;
			lnkAddNewSegment.Enabled = Enable;
			btnSave.Enabled = Enable;
		}

		private bool IsPrivateSegment(long SegmentID)
		{
			List<OfferDetails> list = manager.GetMasterOffersListBySegmentID(SegmentID);
			bool isPrivateSegment = list.Any(x => x.IsPrivate.Value);
			return isPrivateSegment;
		}
		#endregion
	}
}