using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
	public partial class ManageHosts : BasePage
	{
		#region Private Constants
		private const string ZERO = "0";
		private const string BTN_ACTIVE = "btnActive";
		private const string BTN_INACTIVE = "btnInactive";
		private const string SELECT = "SelectRow";

		#endregion

		#region Variables, Properties & Objects
		SessionInfo _objGetSessionInfo;
		GroupPermissionInfo _objGroupPermission;
		readonly HostDetailDAL _dal = new HostDetailDAL();
		readonly HostTypeDAL _hostTypeDal = new HostTypeDAL();
		private long CurrentHostId
		{
			get { return (ViewState["CurrentHostId"] != null) ? Convert.ToInt64(ViewState["CurrentHostId"]) : 0; }
			set { ViewState["CurrentHostId"] = value; }
		}

		#endregion

		#region Page Events
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{

				if (this.ValidatePageOnInitialization("VIEWHOSTS", "VIEW HOSTS", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
				{


					if (_objGroupPermission.VIEWHOSTS == false)
					{
						pnlHostDetails.Visible = false;
						btnHostDetail.Visible = false;
					}
					if (_objGroupPermission.VIEWHOSTLOCATIONS == false)
					{
						pnlHostLocation.Visible = false;
						btnLocationAssociation.Visible = false;
						btnSaveHostLocation.Visible = false;
					}
					if (_objGroupPermission.VIEWHOSTFLAGS == false)
					{
						pnlHostFlag.Visible = false;
						btnFlagAssociation.Visible = false;
						btnSaveHostFlag.Visible = false;
					}

					if (!IsPostBack)
					{
						if (Session["PlayerId"] != null)
							Session["PlayerId"] = null;
						hidID.Value = ZERO;
						SetFirstActiveTab();
						lblHostIDValue.Text = Resource.ManageHosts_Blank_HostIDValue;
						ResetControls(pnlHostSection);
						ResetControls(pnlHostLocation);
						ResetControls(pnlHostFlag);
						ToggleControlsEnabling(pnlHostSection, false);
						ToggleControlsEnabling(pnlCommand, false);
						ToggleControlsEnabling(pnlHostFlag, false);
						ToggleControlsEnabling(pnlHostLocation, false);
						BindHostType();
						BindLocation();
						SearchHostDetails(ddlStatus.SelectedItem.Text, Convert.ToInt64(ddlLocationFilter.SelectedValue));
					}
					lblMessage.Text = string.Empty;
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("Page_Load", "ManageHosts", ex.Message);
			}
		}
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion Page Events

        #region Left Grid (Host Listing) related functions and methods
        /// <summary>
        /// Bind Host Details
        /// </summary>
        /// <param name="filterType"></param>
        private void SearchHostDetails(string filterType, Int64 locationid)
		{
			try
			{
				if (locationid >= 0)
				{
					ApplicationEnum.ListFilter listFilter =
						ApplicationEnum.ParseEnum<ApplicationEnum.ListFilter>(filterType);
					List<HostEntity> list =
						_dal.GetHost(listFilter, LocationID: locationid, pullforView: false)
							.OrderBy(x => x.HostFullName)
							.ToList();
					if (txtFilter.Text != "")
						list = list.FindAll(x => x.HostFullName.ToLower().Contains(txtFilter.Text.ToLower()));
					grdHostDetails.DataSource = list;
					grdHostDetails.DataBind();
					SelectGridRow(CurrentHostId);
				}
				else
				{
					grdHostDetails.DataSource = null;
					grdHostDetails.DataBind();
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("SearchHostDetails", "ManageHosts", ex.Message);
			}
		}

		/// <summary>
		/// Rebind Grid On 
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void ddlLocationFilter_OnSelectedIndexChanged(object sender, EventArgs e)
		{
			lblHostIDValue.Text = Resource.ManageHosts_Blank_HostIDValue;
			ResetControls(pnlHostSection);
			ResetControls(pnlHostLocation);
			ResetControls(pnlHostFlag);
			ResetImage();

			ToggleControlsEnabling(pnlHostSection, false);
			ToggleControlsEnabling(pnlCommand, false);
			ToggleControlsEnabling(pnlHostFlag, false);
			ToggleControlsEnabling(pnlHostLocation, false);

			pnlCommand.Visible = true;
			pnlCommand1.Visible = false;
			CurrentHostId = 0;


			btnLocationAssociation.Enabled = true;
			btnFlagAssociation.Enabled = true;
			SearchHostDetails(ddlStatus.SelectedItem.Text, Convert.ToInt64(ddlLocationFilter.SelectedValue));
		}

		/// <summary>
		/// GridView RowCommand
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void grdHostDetails_OnRowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == SELECT)
			{
				CurrentHostId = Convert.ToInt64(e.CommandArgument);
				hidID.Value = Convert.ToString(CurrentHostId);
				BindHostDetail(CurrentHostId);
				BindHostLocation(CurrentHostId);
				BindHostFlag(CurrentHostId);
				SelectGridRow(Convert.ToInt64(e.CommandArgument));
				if (_objGroupPermission.VIEWHOSTS)
				{
					imgBtn_OnClick(btnHostDetail, null);
					EnableButtonForUpdateandDelete();
				}
				else if (_objGroupPermission.VIEWHOSTLOCATIONS)
				{
					imgBtn_OnClick(btnLocationAssociation, null);
				}
				else if (_objGroupPermission.VIEWHOSTFLAGS)
				{
					imgBtn_OnClick(btnFlagAssociation, null);
				}
				else
				{
					ShowMessage(false, Resource.ManageHosts_Permissions_To_View_Host_Definitions);
				}
			}
		}

		/// <summary>
		/// Enables the button for updateand delete.
		/// </summary>
		private void EnableButtonForUpdateandDelete()
		{
			if (_objGroupPermission.UPDATEHOST == false)
			{
				btnSave.Enabled = false;
			}
			if (_objGroupPermission.DELETEHOST == false)
			{
				btnDelete.Enabled = false;
				btnDeleteHost.Enabled = false;
			}
		}

		/// <summary>
		/// Highlight Selected Row in GridView
		/// </summary>
		/// <param name="id"></param>
		private void SelectGridRow(long id)
		{
			CurrentHostId = id;
			grdHostDetails.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
			{
				if (x.RowType == DataControlRowType.DataRow)
				{
					var hdnId = x.FindControl("hdnID") as HiddenField;
					if (hdnId != null && hdnId.Value == id.ToString())
					{
						x.Cells[0].ForeColor = Color.Crimson;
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
			foreach (GridViewRow row in grdHostDetails.Rows)
			{
				if (row.RowType == DataControlRowType.DataRow)
				{
					row.Attributes["onmouseover"] = "this.style.cursor='hand';";
					row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
					row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(grdHostDetails,
						"SelectRow$" + ((HiddenField)row.FindControl("hdnID")).Value, true);
				}
			}
			base.Render(writer);
		}

		/// <summary>
		/// Filter Records
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void btnApplyFilter_Click(object sender, EventArgs e)
		{
			SearchHostDetails(ddlStatus.SelectedItem.Text, Convert.ToInt64(ddlLocationFilter.SelectedValue));
		}

		/// <summary>
		/// Load Host Grid By (Active/Inactive Filter) or All
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void btnGridFilter_OnClick(object sender, EventArgs e)
		{

		}

		/// <summary>
		/// Bind Host Data to Right Side Controls
		/// </summary>
		/// <param name="hostDetailId"></param>
		private void BindHostDetail(long hostDetailId)
		{
			ResetControls(pnlHostSection);
			lblMessage.Text = string.Empty;
			#region Bind Detail
			HostEntity hostEntity = _dal.GetHostDetailByhostId(CurrentHostId, false);

			if (hostEntity != null)
			{
				txtFName.Text = hostEntity.FirstName;
				txtLName.Text = hostEntity.LastName;
				txtMName.Text = hostEntity.MiddleName;
				txtDescription.Text = hostEntity.Description;
				txtEmailAddress.Text = hostEntity.Email;
				txtExternalID1.Text = hostEntity.ExternalID1;
				txtExternalID2.Text = hostEntity.ExternalID2;
				txtMobile.Text = hostEntity.MobileTelephone;
				txtTelephone.Text = hostEntity.OfficeTelephone;
				txtExt.Text = hostEntity.Extension;
				txtURL.Text = hostEntity.URL;
				lblHostIDValue.Text = hostEntity.ID.ToString();
				byte[] btImage = hostEntity.Photo;
				BindHostType();

				if (ddlHostType.Items.FindByValue(Convert.ToString(hostEntity.HostTypeID)) != null)
					ddlHostType.SelectedValue = Convert.ToString(hostEntity.HostTypeID);

				if (btImage != null)
				{
					//Create Base64String from MemoryStream
					//Remember to add data:image/jpeg;base64
					string base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(btImage));
					//Add attribute "src" to asp:image control and assign base64String as its value
					imgHost.Attributes.Add("src", base64String);
				}
				else
				{
					ResetImage();
				}
				ToggleControlsEnabling(pnlHostSection, true);
				ToggleControlsEnabling(pnlCommand, true);

				if (hostEntity.Active)
				{
					pnlCommand.Visible = true;
					pnlCommand1.Visible = false;
				}
				else
				{
					pnlCommand.Visible = false;
					pnlCommand1.Visible = true;
					ToggleControlsEnabling(pnlHostSection, false);
					ToggleControlsEnabling(pnlCommand, false);
				}
				btnLocationAssociation.Enabled = true;
				btnFlagAssociation.Enabled = true;
			}
			#endregion
		}

		private void BindHostLocation(long hostDetailId)
		{
			ResetControls(pnlHostLocation);
			lblMessage.Text = string.Empty;

			#region Bind Location Association

			//Bind UnAssigned Locations to Host
			lstHostLocationUnAssigned.Items.Clear();
			lstHostLocationUnAssigned.DataSource = _dal.GetUnAssignedHostLocation(hostDetailId);
			lstHostLocationUnAssigned.DataTextField = "Name";
			lstHostLocationUnAssigned.DataValueField = "ID";
			lstHostLocationUnAssigned.DataBind();

			//Bind Assigned Locations to Host
			lstHostLocationAssigned.Items.Clear();
			var source = _dal.GetAssignedHostLocation(hostDetailId);
			lstHostLocationAssigned.DataSource = source;
			lstHostLocationAssigned.DataTextField = "Name";
			lstHostLocationAssigned.DataValueField = "ID";
			lstHostLocationAssigned.DataBind();
			hdnHostLocationAssociation.Value = source.Any() ? source.Count.ToString("F0") : ZERO;

			if (pnlCommand1.Visible == false)
			{
				ToggleControlsEnabling(pnlHostLocation, true);
				btnSaveHostLocation.Visible = false;
			}
			#endregion
		}

		private void BindHostFlag(long hostDetailId)
		{
			ResetControls(pnlHostFlag);
			lblMessage.Text = string.Empty;
			#region Bind Flag Association
			//Bind Assigned Flags to Host
			lstHostFlagAssigned.Items.Clear();
			lstHostFlagAssigned.DataSource = _dal.GetAssignedHostFlag(hostDetailId);
			lstHostFlagAssigned.DataTextField = "Name";
			lstHostFlagAssigned.DataValueField = "ID";
			lstHostFlagAssigned.DataBind();

			//Bind UnAssigned Flags to Host
			lstHostFlagUnAssigned.Items.Clear();
			lstHostFlagUnAssigned.DataSource = _dal.GetUnAssignedHostFlag(hostDetailId);
			lstHostFlagUnAssigned.DataTextField = "Name";
			lstHostFlagUnAssigned.DataValueField = "ID";
			lstHostFlagUnAssigned.DataBind();

			if (pnlCommand1.Visible == false)
			{
				ToggleControlsEnabling(pnlHostFlag, true);
				btnSaveHostFlag.Visible = false;
			}
			#endregion
		}
		#endregion

		#region Controls Related Methods
		/// <summary>
		/// Clear All Controls under panel
		/// </summary>
		/// <param name="mainControl"></param>
		private void ResetControls(Control mainControl)
		{
			foreach (Control control in mainControl.Controls)
			{
				if (control is TextBox)
				{
					((TextBox)control).Text = string.Empty;
				}
				if (control is CheckBox)
				{
					((CheckBox)control).Checked = false;
				}
				if (control is ListControl)
				{
					((ListControl)control).Items.Clear();
				}
			}
			txtFilter.Text = string.Empty;
		}

		/// <summary>
		/// Reset Host Image and Set Enabled to true
		/// </summary>
		private void ResetImage()
		{
			imgHost.Attributes.Remove("src");
			imgHost.Attributes.Add("src", "Images/Hosts/demo-img.jpg");
			imgHost.Enabled = false;
		}

		/// <summary>
		/// Disable / Enable All Controls
		/// </summary>
		/// <param name="mainControl"></param>
		/// <param name="status"></param>
		private void ToggleControlsEnabling(Control mainControl, bool status)
		{
			foreach (Control control in mainControl.Controls)
			{
				if (control is TextBox)
				{
					((TextBox)control).Enabled = status;
				}
				if (control is CheckBox)
				{
					((CheckBox)control).Enabled = status;
				}
				if (control is ListControl)
				{
					((ListControl)control).Enabled = status;
				}
				if (control is Panel)
				{
					((Panel)control).Enabled = status;
				}
				if (control is ImageButton)
				{
					((ImageButton)control).Enabled = status;
				}
				if (control is Button)
				{
					((Button)control).Enabled = status;
				}
				if (control is FileUpload)
				{
					((FileUpload)control).Enabled = status;
				}
				imgHost.ImageUrl = "Images/Hosts/demo-img.jpg";
			}
		}

		/// <summary>
		/// Set First Active Tab
		/// </summary>
		private void SetFirstActiveTab()
		{
			LinkButton imgBtn;
			if (_objGroupPermission.VIEWHOSTS)
			{
				imgBtn = btnHostDetail;
			}
			else if (_objGroupPermission.VIEWHOSTLOCATIONS)
			{
				imgBtn = btnLocationAssociation;
			}
			else if (_objGroupPermission.VIEWHOSTFLAGS)
			{
				imgBtn = btnFlagAssociation;
			}
			else
			{
				Response.Redirect("Error.aspx");
				return;
			}
			imgBtn.AddCssClass("active");
			hdnTab.Value = imgBtn.ID;
		}

		/// <summary>
		/// Bind HostType from Database
		/// </summary>
		private void BindHostType()
		{
			var source = _hostTypeDal.GetActiveHostTypes();
			if (source != null && source.Tables.Count > 0)
			{
				ddlHostType.DataSource =
					source.Tables[0];
				ddlHostType.DataTextField = "Name";
				ddlHostType.DataValueField = "ID";
				ddlHostType.DataBind();
			}
		}

		/// <summary>
		/// Bind Location from Database
		/// </summary>
		private void BindLocation()
		{
			var source = _dal.GetUniqueHostLocation();
			if (source != null && source.Tables.Count > 0)
			{
				ddlLocationFilter.DataSource =
					source.Tables[0];
				ddlLocationFilter.DataTextField = "Name";
				ddlLocationFilter.DataValueField = "ID";
				ddlLocationFilter.DataBind();

				ddlLocationFilter.Items.Insert(0, new ListItem("Not Associated", ZERO));
			}
		}

		/// <summary>
		/// Tab Buttons
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void imgBtn_OnClick(object sender, EventArgs e)
		{
			#region Hide All Panels
			pnlHostDetails.Visible = false;
			pnlHostLocation.Visible = false;
			pnlHostFlag.Visible = false;
			pnlCommand.Visible = false;
			pnlCommand1.Visible = false;
			pnlHostLocationCommand.Visible = false;
			pnlHostFlagCommand.Visible = false;

			#endregion
			var imgBtn = (LinkButton)sender;
			switch (imgBtn.ID)
			{
				case "btnHostDetail":
					pnlHostDetails.Visible = true;
					pnlCommand.Visible = true;
					pnlCommand1.Visible = false;
					pnlHostLocation.Visible = false;
					pnlHostFlag.Visible = false;
					btnHostDetail.AddCssClass("active");
					btnLocationAssociation.RemoveCssClass("active");
					btnFlagAssociation.RemoveCssClass("active");
					btnAddHost.Enabled = false;
					if ((_objGroupPermission.UPDATEHOST || _objGroupPermission.ADDHOST) && CurrentHostId != 0)
					{
						btnSave.Enabled = true;
						btnCancel.Enabled = true;
					}
					if (_objGroupPermission.ADDHOST)
					{
						btnAddHost.Enabled = true;
					}
					if (_objGroupPermission.DELETEHOST)
					{
						btnDelete.Enabled = true;
						btnDeleteHost.Enabled = true;
					}
					break;
				case "btnLocationAssociation":
					if (CurrentHostId != 0)
					{
						pnlHostDetails.Visible = false;
						pnlHostLocation.Visible = true;
						pnlHostLocationCommand.Visible = true;
						pnlHostFlag.Visible = false;

						btnAddHost.Enabled = false;

						btnHostDetail.RemoveCssClass("active");
						btnLocationAssociation.AddCssClass("active");
						btnFlagAssociation.RemoveCssClass("active");

						btnSaveHostLocation.Enabled = true;
						btnCancelHostLocation.Enabled = true;

						if (_objGroupPermission.UPDATEHOSTLOCATIONS == false)
						{
							ToggleControlsEnabling(pnlHostLocation, false);
							btnSaveHostLocation.Enabled = false;
							btnCancelHostLocation.Enabled = false;
						}
					}
					else
					{
						ShowMessage(false, "Please select a Host first");
						imgBtn_OnClick(btnHostDetail, null);
					}
					break;
				case "btnFlagAssociation":
					if (CurrentHostId != 0)
					{
						pnlHostDetails.Visible = false;
						pnlHostLocation.Visible = false;
						pnlHostFlag.Visible = true;
						pnlHostFlagCommand.Visible = true;


						btnAddHost.Enabled = false;

						btnHostDetail.RemoveCssClass("active");
						btnLocationAssociation.RemoveCssClass("active");
						btnFlagAssociation.AddCssClass("active");
						btnSaveHostFlag.Enabled = true;
						btnCancelHostFlag.Enabled = true;
						if (_objGroupPermission.UPDATEHOSTFLAGS == false)
						{
							ToggleControlsEnabling(pnlHostFlag, false);
							btnSaveHostFlag.Enabled = false;
							btnCancelHostFlag.Enabled = false;
						}
					}
					else
					{
						ShowMessage(false, "Please select a Host first");
						imgBtn_OnClick(btnHostDetail, null);
					}
					break;
			}
		}

		/// <summary>
		/// Assign / UnAssign Items from ListBox
		/// </summary>
		/// <param name="UnAssignedBox"></param>
		/// <param name="AssignedBox"></param>
		/// <param name="UnAssignToAssign"></param>
		/// <param name="TrasnferAll"></param>
		private void MoveItems(ListBox UnAssignedBox, ListBox AssignedBox, bool UnAssignToAssign, bool TrasnferAll)
		{
			try
			{
				if (TrasnferAll)
				{
					if (UnAssignToAssign) // means if you add ALL items to the right box
					{
						for (int i = UnAssignedBox.Items.Count - 1; i >= 0; i--)
						{
							AssignedBox.Items.Add(UnAssignedBox.Items[i]);
							AssignedBox.ClearSelection();
							UnAssignedBox.Items.Remove(UnAssignedBox.Items[i]);
						}

					}
					else // means if you remove ALL items from the right box and add it back to the left box
					{
						for (int i = AssignedBox.Items.Count - 1; i >= 0; i--)
						{
							UnAssignedBox.Items.Add(AssignedBox.Items[i]);
							UnAssignedBox.ClearSelection();
							AssignedBox.Items.Remove(AssignedBox.Items[i]);

						}
					}
				}
				else
				{

					if (UnAssignToAssign) // means if you add items to the right box
					{
						for (int i = UnAssignedBox.Items.Count - 1; i >= 0; i--)
						{
							if (UnAssignedBox.Items[i].Selected)
							{
								AssignedBox.Items.Add(UnAssignedBox.Items[i]);
								AssignedBox.ClearSelection();
								UnAssignedBox.Items.Remove(UnAssignedBox.Items[i]);
							}
						}
					}

					else // means if you remove items from the right box and add it back to the left box
					{
						for (int i = AssignedBox.Items.Count - 1; i >= 0; i--)
						{
							if (AssignedBox.Items[i].Selected)
							{
								UnAssignedBox.Items.Add(AssignedBox.Items[i]);
								UnAssignedBox.ClearSelection();
								AssignedBox.Items.Remove(AssignedBox.Items[i]);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("MoveItems", "ManageHosts", ex.Message);
			}
		}

		/// <summary>
		/// Validate Host Details Before Add/Update
		/// </summary>
		/// <returns></returns>
		private bool ValidateHostDetail()
		{
			if (FormValidator.IsRequired(txtFName, lblMessage, "First Name")) return false;
			if (FormValidator.IsRequired(txtLName, lblMessage, "Last Name")) return false;
			//if (FormValidator.IsDropdownSelected(ddlHostType, lblMessage, "Select Host Type")) return false;
			const string regexEmail = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
			if (!string.IsNullOrEmpty(txtEmailAddress.Text.Trim()) && !Regex.IsMatch(txtEmailAddress.Text.Trim(), regexEmail))
			{
				ShowMessage(false, "Invalid E-Mail ID");
				return false;
			}
			return true;
		}
		#endregion

		#region Host Detail Operations
		/// <summary>
		/// Save Host Data
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (ValidateHostDetail())
			{
				long hostId = Convert.ToInt64(hidID.Value);

				byte[] image = null;
				if (Session["UploadedHostImage"] != null) // New Host case
				{
					image = File.ReadAllBytes(Convert.ToString(Session["UploadedHostImage"]));
				}
				else if (imgHost.Attributes["src"] != null && !imgHost.Attributes["src"].ToString().Equals("Images/Hosts/demo-img.jpg")) // Existing host case with image data
				{
					image = Convert.FromBase64String(imgHost.Attributes["src"].Replace("data:image/jpeg;base64,", string.Empty));
				}

				var hostEntity = new HostEntity();
				long saved;
				if (hostId == -1)
				{
					hostEntity.FirstName = txtFName.Text.Trim();
					hostEntity.MiddleName = txtMName.Text.Trim();
					hostEntity.LastName = txtLName.Text.Trim();
					hostEntity.HostTypeID = Convert.ToInt64(ddlHostType.SelectedValue);
					hostEntity.Description = txtDescription.Text.Trim();
					hostEntity.URL = txtURL.Text.Trim();
					hostEntity.Photo = image;
					hostEntity.OfficeTelephone = txtTelephone.Text.Trim();
					hostEntity.Extension = txtExt.Text.Trim();
					hostEntity.MobileTelephone = txtMobile.Text.Trim();
					hostEntity.Email = txtEmailAddress.Text.Trim();
					hostEntity.ExternalID1 = txtExternalID1.Text;
					hostEntity.ExternalID2 = txtExternalID2.Text;
					hostEntity.Active = true;
					hostEntity.CreatedBy = _objGetSessionInfo.LoginName;
					saved = _dal.InsertHostDetail(hostEntity);
				}
				else
				{
					hostEntity.ID = hostId;
					hostEntity.FirstName = txtFName.Text.Trim();
					hostEntity.MiddleName = txtMName.Text.Trim();
					hostEntity.LastName = txtLName.Text.Trim();
					hostEntity.HostTypeID = Convert.ToInt64(ddlHostType.SelectedValue);
					hostEntity.Description = txtDescription.Text.Trim();
					hostEntity.URL = txtURL.Text.Trim();
					hostEntity.Photo = image;
					hostEntity.OfficeTelephone = txtTelephone.Text.Trim();
					hostEntity.Extension = txtExt.Text.Trim();
					hostEntity.MobileTelephone = txtMobile.Text.Trim();
					hostEntity.ExternalID1 = txtExternalID1.Text;
					hostEntity.ExternalID2 = txtExternalID2.Text;
					hostEntity.Email = txtEmailAddress.Text.Trim();
					hostEntity.Active = true;
					hostEntity.UpdatedBy = _objGetSessionInfo.LoginName;
					saved = _dal.UpdateHostDetail(hostEntity);

					if (Session["UploadedHostImage"] != null)
					{
						hostEntity.ID = hostId;
						image = File.ReadAllBytes(Convert.ToString(Session["UploadedHostImage"]));
						hostEntity.Photo = image;
						hostEntity.UpdatedBy = _objGetSessionInfo.LoginName;
						_dal.UpdateHostPhoto(hostEntity);
					}
				}

				SearchHostDetails(ddlStatus.SelectedItem.Text, Convert.ToInt64(ddlLocationFilter.SelectedValue));
				if (saved == -1)
				{
					ShowMessage(false, Resource.DUPLICATE_EMAIL);
				}
				else if (saved != 0)
				{
					ResetControls(pnlHostSection);
					ResetControls(pnlHostFlag);
					ResetControls(pnlHostLocation);
					ResetImage();
					ToggleControlsEnabling(pnlHostSection, false);
					ToggleControlsEnabling(pnlCommand, false);
					ToggleControlsEnabling(pnlHostFlag, false);
					ToggleControlsEnabling(pnlHostLocation, false);
					pnlCommand.Visible = true;
					pnlCommand1.Visible = false;

					btnLocationAssociation.Enabled = true;
					btnFlagAssociation.Enabled = true;

					CurrentHostId = 0;
					hidID.Value = ZERO;
					SelectGridRow(CurrentHostId);
					if (hostId > 0)
						ShowMessage(true, "Host Updated");
					else
						ShowMessage(true, "Host Saved");

					lblHostIDValue.Text = Resource.ManageHosts_Blank_HostIDValue;
				}
				else
				{
					ResetControls(pnlHostSection);
					lblHostIDValue.Text = Resource.ManageHosts_Blank_HostIDValue;
					ShowMessage(false, "Host cannot be added or updated. Please try again.");
				}
				if (Session["UploadedHostImage"] != null)
				{
					File.Delete(Convert.ToString(Session["UploadedHostImage"]));
				}
				Session["UploadedHostImage"] = null;
			}
		}

		/// <summary>
		/// Reset Controls
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			lblHostIDValue.Text = Resource.ManageHosts_Blank_HostIDValue;
			ResetControls(pnlHostSection);
			ResetControls(pnlHostLocation);
			ResetControls(pnlHostFlag);
			ResetImage();

			ToggleControlsEnabling(pnlHostSection, false);
			ToggleControlsEnabling(pnlCommand, false);
			ToggleControlsEnabling(pnlHostFlag, false);
			ToggleControlsEnabling(pnlHostLocation, false);

			pnlCommand.Visible = true;
			pnlCommand1.Visible = false;
			CurrentHostId = 0;
			hidID.Value = ZERO;

			btnLocationAssociation.Enabled = true;
			btnFlagAssociation.Enabled = true;
			SelectGridRow(CurrentHostId);
		}

		/// <summary>
		/// Add New Host
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void btnAddHostDetail_Click(object sender, EventArgs e)
		{
			if (_objGroupPermission.ADDHOST)
			{
				ddlLocationFilter.SelectedValue = ZERO;
				ddlLocationFilter_OnSelectedIndexChanged(sender, e);

				ToggleControlsEnabling(pnlHostDetails, true);
				ToggleControlsEnabling(pnlHostSection, true);
				ToggleControlsEnabling(pnlCommand, true);
				ToggleControlsEnabling(pnlHostFlag, true);
				ToggleControlsEnabling(pnlHostLocation, true);

				btnLocationAssociation.Enabled = false;
				btnFlagAssociation.Enabled = false;
				hidID.Value = "-1";
				CurrentHostId = -1;
				imgBtn_OnClick(btnHostDetail, null);

				lblMessage.Text = string.Empty;
				BindHostType();
				SelectGridRow(CurrentHostId);
				lblHostIDValue.Text = Resource.ManageHosts_Blank_HostIDValue;
			}
			else
			{
				ShowMessage(false, "You Don't Have Permissions To Add New Host");
			}
		}

		/// <summary>
		/// Delete Host
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void btnDeleteHostDetail_Click(object sender, EventArgs e)
		{
			long id = Convert.ToInt64(hidID.Value);
			if (id == 0)
			{
				ShowMessage(false, "Please select a Host to delete.");
				return;
			}

			HostEntity hostEntity = new HostEntity();
			hostEntity.ID = id;
			hostEntity.UpdatedBy = _objGetSessionInfo.LoginName;
			long saved = _dal.DeleteHostDetail(hostEntity);
			if (saved != 0)
			{
				ShowMessage(true, "Host deleted.");
			}
			else
			{
				ShowMessage(true, "Host cannot be deleted. Please try again.");
			}

			pnlCommand.Visible = true;
			pnlCommand1.Visible = false;
			lblHostIDValue.Text = Resource.ManageHosts_Blank_HostIDValue;
			ResetControls(pnlHostSection);
			ResetControls(pnlHostFlag);
			ResetControls(pnlHostLocation);
			ResetImage();
			ToggleControlsEnabling(pnlHostSection, false);
			ToggleControlsEnabling(pnlCommand, false);
			ToggleControlsEnabling(pnlHostFlag, false);
			ToggleControlsEnabling(pnlHostLocation, false);

			hidID.Value = ZERO;
			CurrentHostId = 0;
			SearchHostDetails(ddlStatus.SelectedItem.Text, Convert.ToInt64(ddlLocationFilter.SelectedValue));
		}
		#endregion

		#region Host Location Association
		protected void imgFilterLocationAssigned_OnClick(object sender, EventArgs e)
		{
			//Filter Assigned Locations to Host
			lstHostLocationAssigned.Items.Clear();
			List<ListEntity> list = _dal.GetAssignedHostLocation(CurrentHostId);
			if (txtFilterLocationAssigned.Text != string.Empty)
			{
				list = list.FindAll(x => x.Name.ToLower().Contains(txtFilterLocationAssigned.Text.ToLower()));
			}
			if (lstHostLocationUnAssigned.Items.Count > 0)
			{
				var selectedIds = list.Select(x => x.ID)
					.Except(lstHostLocationUnAssigned.Items.OfType<ListItem>().Select(x => Convert.ToInt64(x.Value))).ToList();
				list = list.Join(selectedIds, x => x.ID, y => y, (x, y) => x).ToList();
			}
			lstHostLocationAssigned.DataSource = list;
			lstHostLocationAssigned.DataTextField = "Name";
			lstHostLocationAssigned.DataValueField = "ID";
			lstHostLocationAssigned.DataBind();
		}

		protected void imgFilterLocationUnAssigned_OnClick(object sender, EventArgs e)
		{
			//Bind UnAssigned Locations to Host
			lstHostLocationUnAssigned.Items.Clear();
			List<ListEntity> list = _dal.GetUnAssignedHostLocation(CurrentHostId);
			if (txtFilterLocationUnAssigned.Text != string.Empty)
			{
				list = list.FindAll(x => x.Name.ToLower().Contains(txtFilterLocationUnAssigned.Text.ToLower()));
			}

			if (lstHostLocationAssigned.Items.Count > 0)
			{
				var selectedIds = list.Select(x => x.ID)
					.Except(lstHostLocationAssigned.Items.OfType<ListItem>().Select(x => Convert.ToInt64(x.Value))).ToList();
				list = list.Join(selectedIds, x => x.ID, y => y, (x, y) => x).ToList();
			}
			lstHostLocationUnAssigned.DataSource = list;
			lstHostLocationUnAssigned.DataTextField = "Name";
			lstHostLocationUnAssigned.DataValueField = "ID";
			lstHostLocationUnAssigned.DataBind();
		}

		protected void btnAssignLocation_OnClick(object sender, EventArgs e)
		{
			btnSaveHostLocation.Visible = true;
			MoveItems(lstHostLocationUnAssigned, lstHostLocationAssigned, true, false);
			ProcessSaveButtonHostLocationAssociation();
		}

		protected void btnAssignAllLocation_OnClick(object sender, EventArgs e)
		{
			btnSaveHostLocation.Visible = true;
			MoveItems(lstHostLocationUnAssigned, lstHostLocationAssigned, true, true);
			ProcessSaveButtonHostLocationAssociation();
		}

		protected void btnUnAssignLocation_OnClick(object sender, EventArgs e)
		{
			btnSaveHostLocation.Visible = true;
			MoveItems(lstHostLocationUnAssigned, lstHostLocationAssigned, false, false);
			ProcessSaveButtonHostLocationAssociation();
		}

		protected void btnUnAssignAllLocation_OnClick(object sender, EventArgs e)
		{
			btnSaveHostLocation.Visible = true;
			MoveItems(lstHostLocationUnAssigned, lstHostLocationAssigned, false, true);
			ProcessSaveButtonHostLocationAssociation();
		}

		protected void btnSaveHostLocation_OnClick(object sender, EventArgs e)
		{
			hdnHostLocationAssociation.Value = lstHostLocationAssigned.Items.Count.ToString("F0");
			string strIds = String.Join(",", lstHostLocationAssigned.Items.OfType<ListItem>().Select(x => x.Value));
			long saved = _dal.SetHostLocation(CurrentHostId, strIds, _objGetSessionInfo.LoginName);
			if (saved != 0)
			{
				ShowMessage(true, "Host Location Updated.");
			}
			else
			{
				ShowMessage(false, "Host Location cannot be Updated. Please try again.");

			}			
			btnSaveHostLocation.Visible = false;
		}

		protected void btnCancelHostLocation_OnClick(object sender, EventArgs e)
		{
			BindHostLocation(CurrentHostId);
		}

		private void ProcessSaveButtonHostLocationAssociation()
		{
			btnSaveHostLocation.Visible = !hdnHostLocationAssociation.Value.Equals(ZERO) ||
										  lstHostLocationAssigned.Items.Count > 0;
		}
		#endregion

		#region Host Flag Association
		protected void imgFilterFlagAssigned_OnClick(object sender, EventArgs e)
		{
			//Filter Assigned Flags to Host
			lstHostFlagAssigned.Items.Clear();
			List<ListEntity> list = _dal.GetAssignedHostFlag(CurrentHostId);
			if (txtFilterFlagAssigned.Text != string.Empty)
			{
				list = list.FindAll(x => x.Name.ToLower().Contains(txtFilterFlagAssigned.Text.ToLower()));
			}

			if (lstHostFlagUnAssigned.Items.Count > 0)
			{
				var selectedIds = list.Select(x => x.ID)
					.Except(lstHostFlagUnAssigned.Items.OfType<ListItem>().Select(x => Convert.ToInt64(x.Value))).ToList();
				list = list.Join(selectedIds, x => x.ID, y => y, (x, y) => x).ToList();
			}
			lstHostFlagAssigned.DataSource = list;
			lstHostFlagAssigned.DataTextField = "Name";
			lstHostFlagAssigned.DataValueField = "ID";
			lstHostFlagAssigned.DataBind();
		}

		protected void imgFilterFlagUnAssigned_OnClick(object sender, EventArgs e)
		{
			//Bind UnAssigned Flags to Host
			lstHostFlagUnAssigned.Items.Clear();
			List<ListEntity> list = _dal.GetUnAssignedHostFlag(CurrentHostId);
			if (txtFilterFlagUnAssigned.Text != string.Empty)
			{
				list = list.FindAll(x => x.Name.ToLower().Contains(txtFilterFlagUnAssigned.Text.ToLower()));
			}

			if (lstHostFlagAssigned.Items.Count > 0)
			{
				var selectedIds = list.Select(x => x.ID)
					.Except(lstHostFlagAssigned.Items.OfType<ListItem>().Select(x => Convert.ToInt64(x.Value))).ToList();
				list = list.Join(selectedIds, x => x.ID, y => y, (x, y) => x).ToList();
			}
			lstHostFlagUnAssigned.DataSource = list;
			lstHostFlagUnAssigned.DataTextField = "Name";
			lstHostFlagUnAssigned.DataValueField = "ID";
			lstHostFlagUnAssigned.DataBind();
		}
		protected void btnAssignFlag_OnClick(object sender, EventArgs e)
		{
			btnSaveHostFlag.Visible = true;
			MoveItems(lstHostFlagUnAssigned, lstHostFlagAssigned, true, false);
		}

		protected void btnAssignAllFlag_OnClick(object sender, EventArgs e)
		{
			btnSaveHostFlag.Visible = true;
			MoveItems(lstHostFlagUnAssigned, lstHostFlagAssigned, true, true);
		}

		protected void btnUnAssignFlag_OnClick(object sender, EventArgs e)
		{
			btnSaveHostFlag.Visible = true;
			MoveItems(lstHostFlagUnAssigned, lstHostFlagAssigned, false, false);
		}

		protected void btnUnAssignAllFlag_OnClick(object sender, EventArgs e)
		{
			btnSaveHostFlag.Visible = true;
			MoveItems(lstHostFlagUnAssigned, lstHostFlagAssigned, false, true);
		}

		protected void btnSaveHostFlag_OnClick(object sender, EventArgs e)
		{
			string strIds = "";
			for (int i = lstHostFlagAssigned.Items.Count - 1; i >= 0; i--)
			{
				strIds = strIds + lstHostFlagAssigned.Items[i].Value.ToString() + ",";
			}
			if (strIds != "")
			{
				strIds = strIds.Substring(0, strIds.Length - 1);
				long saved = _dal.SetHostFlag(CurrentHostId, strIds, _objGetSessionInfo.LoginName);
				if (saved != 0)
				{
					ShowMessage(true, "Host Flag Updated.");
				}
				else
				{
					ShowMessage(true, "Host Flag cannot be Updated. Please try again.");
				}

				btnSaveHostFlag.Visible = false;
				BindLocation();
			}
		}

		protected void btnCancelHostFlag_OnClick(object sender, EventArgs e)
		{
			BindHostFlag(CurrentHostId);
		}

		#endregion

		protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			ResetControls(pnlHostSection);
			ToggleControlsEnabling(pnlHostSection, false);
			ToggleControlsEnabling(pnlCommand, false);
			lblHostIDValue.Text = Resource.ManageHosts_Blank_HostIDValue;
			hidID.Value = ZERO;
			SearchHostDetails(ddlStatus.SelectedItem.Text, Convert.ToInt64(ddlLocationFilter.SelectedValue));
		}

		private void ShowMessage(bool isSuccess, string msg)
		{
			lblMessage.Text = string.Empty;
			lblMessage.Text = msg;
			lblMessage.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
		}
	}
}
