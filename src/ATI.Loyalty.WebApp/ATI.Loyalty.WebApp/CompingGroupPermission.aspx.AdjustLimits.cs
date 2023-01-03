using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Cache.Limits;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using static ATI.Loyalty.WebApp.Resources.Resource;

namespace ATI.Loyalty.WebApp
{
	/// <summary>
	/// Player Transaction Limits User Interface Logic.
	/// </summary>
	/// <seealso cref="BasePage" />
	public partial class CompingGroupPermission : BasePage
	{
		private long SessionUserId => Convert.ToInt64(Session["LoginUserId"]);

		public List<AdjustmentLimit> AllADGroupLimits
		{
			get
			{
				return (ViewState["AllADGroupLimits"] != null) ? (List<AdjustmentLimit>)ViewState["AllADGroupLimits"] : new List<AdjustmentLimit>();
			}
			set
			{
				ViewState["AllADGroupLimits"] = value;
			}
		}

		public List<AdjustmentLimit> AllADGroupLimits_Prestine
		{
			get
			{
				return (ViewState["AllADGroupLimits_Prestine"] != null) ? (List<AdjustmentLimit>)ViewState["AllADGroupLimits_Prestine"] : new List<AdjustmentLimit>();
			}
			set
			{
				ViewState["AllADGroupLimits_Prestine"] = value;
			}
		}

		public List<BucketViewInfo> BucketViews
		{
			get
			{
				return (ViewState["BucketViews"] != null) ? (List<BucketViewInfo>)ViewState["BucketViews"] : new List<BucketViewInfo>();
			}
			set
			{
				ViewState["BucketViews"] = value;
			}
		}

		/// <summary>
		/// Binds the type of the bucket.
		/// </summary>
		private void BindBucketType()
		{
			var bucketviews = BucketApiHandler.ApiAccess.GetAllBucketViews();
			var defaultBucketView = bucketviews.Where(x => x.IsDefaultBucketView && x.IsActive).ToList<BucketViewInfo>();
			var adGroupId = Convert.ToInt64(ddlUsergrp.SelectedValue);
			var bucketAdjustmentLimits = BucketApiHandler.ApiAccess.GetBucketAdjustmentLimits();
			var bucketlimits = bucketAdjustmentLimits.Where(x => x.ADGroupID == adGroupId && x.MaxAdjustment != 0);
			List<long> adGroupList = GetAdGroupList();

			defaultBucketView = bucketviews.CheckBucketViewPermission(defaultBucketView, adGroupList);

			defaultBucketView = defaultBucketView != null ? BucketViewHelper.FilterOutPointInTimeBucketViews(defaultBucketView) : defaultBucketView;
			if (defaultBucketView != null && defaultBucketView.Any())
			{
				BucketViews = defaultBucketView.OrderBy(x => x.DisplayName).ToList();
				cmbBucketView.DataSource = BucketViews;
				cmbBucketView.DataValueField = "Id";
				cmbBucketView.DataTextField = "DisplayName";
				cmbBucketView.DataBind();
				cmbBucketView.SelectedIndex = -1;
				Tooltip(cmbBucketView);
				var bucketviewdict = defaultBucketView.ToDictionary(x => x.Id, x => x.DisplayName);

				if (bucketlimits != null)
				{
					List<AdjustmentLimit> adlimits = new List<AdjustmentLimit>();
					foreach (var item in bucketlimits)
					{
						if (bucketviewdict.ContainsKey(item.BucketViewID))
						{
							var adlimit = new AdjustmentLimit()
							{
								ADGroupID = item.ADGroupID,
								ADGroupLimitID = item.ADGroupLimitID,
								BucketViewID = item.BucketViewID,
								ADGroupName = item.ADGroupName,
								BucketViewName = bucketviewdict[item.BucketViewID],
								MaxAdjustment = item.MaxAdjustment
							};
							adlimits.Add(adlimit);
						}
					}
					AllADGroupLimits = adlimits;
					AllADGroupLimits_Prestine = adlimits;
				}
			}

			BindTierLimitsGridView();
		}

		/// <summary>
		/// Displays bucketview name on mouse hover
		/// </summary>
		/// <param name="lc"></param>
		private void Tooltip(DropDownList cmb)
		{
			for (int d = 0; d < cmb.Items.Count; d++)
			{
				cmb.Items[d].Attributes.Add("title", cmb.Items[d].Text);
			}
		}

		/// <summary>
		/// Displays the bucket.
		/// </summary>
		/// <param name="groupid">The groupid.</param>
		private void DisplayBucket(long groupid)
		{
			BindBucketType();
			txtMaxAdjustment.Text = "";
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the lstBucketType control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void cmbBucketView_SelectedIndexChanged(object sender, EventArgs e)
		{
			var selecteditem = AllADGroupLimits.Find(x => x.BucketViewID.ToString() == cmbBucketView.SelectedValue);
			txtMaxAdjustment.Text = selecteditem == null ? "0" : selecteditem.MaxAdjustment.ToString("F0");
		}

		protected void gvADGroupAdjLimit_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Page")
			{
				return;
			}
			else if (e.CommandName == "Sorting")
			{
				BindTierLimitsGridView(e.CommandArgument.ToString());
				return;
			}
			else if (e.CommandName == "Select")
			{
				int selectedIndex;
				Int32.TryParse(e.CommandArgument.ToString(), out selectedIndex);
				SelectBucketAdjustmentLimit(selectedIndex);
				return;
			}
		}

		protected void gvADGroupAdjLimit_PageIndexChanging(object sender, GridViewPageEventArgs e)
		{
			gvADGroupAdjLimit.PageIndex = e.NewPageIndex;
			bool asc = gvADGroupAdjLimit.HeaderRow.FindControl("lnkSortBucketNameAsc").Visible;
			string sort = (asc == true) ? "Asc" : "Desc";
			BindTierLimitsGridView(sort);
		}

		protected void AddBucketViewAdjLimit_Click(object sender, EventArgs e)
		{
			if (IsValidate(txtMaxAdjustment, "Max Adjustment", lblMessageAdjustmentLimit))
			{
				return;
			}
			if (cmbBucketView.SelectedValue == string.Empty || cmbBucketView.SelectedItem == null)
			{
				string msg = "Please select a Bucket.";
				lblMessageAdjustmentLimit.Text = msg;
				return;
			}
			int bucketViewId;
			int.TryParse(cmbBucketView.SelectedValue, out bucketViewId);
			decimal maxAdjustment;
			decimal.TryParse(txtMaxAdjustment.Text, out maxAdjustment);
			if (maxAdjustment <= 0)
			{
				lblMessageAdjustmentLimit.Text = "Max Adjustment is invalid";
				return;
			}
			var adGroupId = Convert.ToInt64(ddlUsergrp.SelectedValue);
			//bool asc = lnkSortBucketNameAsc.Visible;
			bool asc = true;
			string sort = (asc == true) ? "Asc" : "Desc";

			var bucketAdjustmentLimits = AllADGroupLimits.Where(x => x.BucketViewID == bucketViewId && x.ADGroupID == adGroupId).FirstOrDefault();
			if (bucketAdjustmentLimits == null)
			{
				bucketAdjustmentLimits = new AdjustmentLimit()
				{
					ADGroupID = adGroupId,
					BucketViewID = bucketViewId,
					BucketViewName = cmbBucketView.SelectedItem.Text,
					MaxAdjustment = maxAdjustment
				};
				AllADGroupLimits.Add(bucketAdjustmentLimits);
			}
			else
			{
				bucketAdjustmentLimits.MaxAdjustment = maxAdjustment;
			}

			BindTierLimitsGridView(sort, true, bucketAdjustmentLimits);
			lblMessageAdjustmentLimit.Text = "Please save the changes";
			lblMessageAdjustmentLimit.ForeColor = System.Drawing.Color.Red;
		}

		private void BindTierLimitsGridView(string sortOrder = "Asc", bool isadded = false, AdjustmentLimit adjustmentLimit = null)
		{
			try
			{
				List<AdjustmentLimit> adgroupLimits = AllADGroupLimits;
				if (sortOrder == "Asc")
				{
					adgroupLimits = adgroupLimits.OrderBy(x => x.BucketViewName).ToList();					
				}
				else
				{
					adgroupLimits = adgroupLimits.OrderByDescending(x => x.BucketViewName).ToList();					
				}

				if (isadded && adjustmentLimit != null)
				{
					adgroupLimits.Remove(adjustmentLimit);
					adgroupLimits.Insert(0, adjustmentLimit);
				}

				int remainingrows = adgroupLimits.Count < 8 ? 8 - adgroupLimits.Count : 0;
				for (int i = 0; i < remainingrows; i++)
				{
					AdjustmentLimit dr = new AdjustmentLimit
					{
						ADGroupID = -1,
						ADGroupLimitID = -1,
						ADGroupName = ""
					};
					adgroupLimits.Add(dr);
				}
				gvADGroupAdjLimit.DataSource = adgroupLimits;
				gvADGroupAdjLimit.DataBind();
				if (sortOrder == "Asc")
				{					
					gvADGroupAdjLimit.HeaderRow.FindControl("lnkSortBucketNameAsc").Visible = true;
					gvADGroupAdjLimit.HeaderRow.FindControl("lnkSortBucketNameDesc").Visible = false;
				}
				else
				{					
					gvADGroupAdjLimit.HeaderRow.FindControl("lnkSortBucketNameAsc").Visible = false;
					gvADGroupAdjLimit.HeaderRow.FindControl("lnkSortBucketNameDesc").Visible = true;
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("BindTierLimitsGridView", "", ex.Message);
			}
		}

		protected override void Render(HtmlTextWriter writer)
		{
			foreach (GridViewRow row in gvCompLimits.Rows)
			{
				this.Page.ClientScript.RegisterForEventValidation(gvCompLimits.UniqueID.ToString(), "Select$" + row.RowIndex);
			}
			base.Render(writer);
		}

		private void SelectGridRow(long id)
		{
			gvADGroupAdjLimit.Rows.OfType<GridViewRow>().ToList().ForEach(x =>
			{
				if (x.RowType == DataControlRowType.DataRow)
				{
					var eventId = Convert.ToInt64(gvADGroupAdjLimit.DataKeys[x.RowIndex].Value);
					x.Cells[0].ForeColor = eventId == id ? Color.Crimson : Color.Black;
				}
			});
		}

		private void SelectBucketAdjustmentLimit(int index)
		{
			try
			{
				if (cmbBucketView.Enabled)
				{
					GridViewRow row = gvADGroupAdjLimit.Rows[index];
					int bucketviewid = Convert.ToInt32(gvADGroupAdjLimit.DataKeys[index].Value);
					List<AdjustmentLimit> list = AllADGroupLimits == null ? new List<AdjustmentLimit>() : AllADGroupLimits;
					var buckeAdjustmentLimit = list.Find(x => x.BucketViewID == bucketviewid);
					if (buckeAdjustmentLimit != null)
					{
						cmbBucketView.SelectedValue = buckeAdjustmentLimit.BucketViewID.ToString();
						txtMaxAdjustment.Text = buckeAdjustmentLimit.MaxAdjustment.ToString();
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("SelectBucketAdjustmentLimit", "", ex.Message);
			}
		}

		protected void OnRowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (e.Row.RowIndex == -1)
				{
					return;
				}

				var bucketViewid = Convert.ToInt32(gvADGroupAdjLimit.DataKeys[e.Row.RowIndex].Value);
				int i = 0;
				foreach (TableCell cell in e.Row.Cells)
				{
					i++;
					string bucketView = cell.Text;
					if (bucketView.Length > 50 && i == 1)
					{
						cell.Text = bucketView.Substring(0, 50) + "...";
						cell.ToolTip = bucketView;
					}

					if (bucketViewid == 0)
					{
						cell.Text = "&nbsp;";
					}
					else
					{
						cell.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvADGroupAdjLimit, "Select$" + e.Row.RowIndex);

						// when mouse is over the row, save original color to new attribute, and change it to highlight color
						e.Row.Attributes.Add("onmouseover", "this.originalstyle=this.style.backgroundColor;this.style.backgroundColor='#EEFFAA'");

						// when mouse leaves the row, change the bg color to its original value
						e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=this.originalstyle;");

						e.Row.ToolTip = "Click to select this row";
					}
				}
			}
		}

		/// <summary>
		/// Handles the Click event of the btnSave2 control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void btnSave2_Click(object sender, EventArgs e)
		{
			try
			{
				if (AllADGroupLimits == null || !AllADGroupLimits.Any())
				{
					lblMessageAdjustmentLimit.Text = "There are no changes to save";
					return;
				}

				// Check any update in existing rows
				List<AdjustmentLimit> updated = AllADGroupLimits_Prestine.Where(c => AllADGroupLimits.Any(d => c.BucketViewID == d.BucketViewID && c.MaxAdjustment == d.MaxAdjustment)).ToList();
				if (updated.Count == AllADGroupLimits_Prestine.Count && AllADGroupLimits.Count == AllADGroupLimits_Prestine.Count)
				{
					lblMessageAdjustmentLimit.Text = "There are no changes to save";
					return;
				}

				List<BucketAdjustmentLimit> bucketAdjustmentLimits = new List<BucketAdjustmentLimit>();
				foreach (var item in AllADGroupLimits)
				{
					BucketAdjustmentLimit bucketAdjustmentLimit = item;
					bucketAdjustmentLimits.Add(bucketAdjustmentLimit);
				}

				BucketApiHandler.ApiAccess.PutBucketAdjustmentLimits(bucketAdjustmentLimits);
				hidValueChanged.Value = BUCKET_ADJUSTMENT_LIMIT_TAB_NAME;

				AllADGroupLimits_Prestine = AllADGroupLimits;
				lblMessageAdjustmentLimit.Text = "Adjustment limits saved!";
				lblMessageAdjustmentLimit.ForeColor = Color.Green;
			}
			catch (Exception ex)
			{
				lblMessageAdjustmentLimit.Text = "Error, see log for more details";
				ErrorLoggerDAL.ErrorLog("btnSave2_Click", this.GetType().Name, ex.Message);
			}
		}

		/// <summary>
		/// Determines whether the specified one is validate.
		/// </summary>
		/// <param name="one">The one.</param>
		/// <param name="Msg">The MSG.</param>
		/// <param name="lblMessageAdjustmentLimit">The label message.</param>
		/// <returns>
		///   <c>true</c> if the specified one is validate; otherwise, <c>false</c>.
		/// </returns>
		public bool IsValidate(TextBox one, string Msg, Label lblMessageAdjustmentLimit)
		{
			if (string.IsNullOrEmpty(txtMaxAdjustment.Text))
			{
				lblMessageAdjustmentLimit.Text = BLANK_ADJUSTMENT;
				return true;
			}

			//Data Type Money has Max Value as 922337203685477
			if (!decimal.TryParse(one.Text, out decimal maxAdjustment) || maxAdjustment > 922337203685477)
			{
				lblMessageAdjustmentLimit.Text = string.Format($"{Msg} {Localize("OutsideRange")}", 922337203685477);
				lblMessageAdjustmentLimit.ForeColor = System.Drawing.Color.Red;
				return true;
			}
			return false;
		}

		private List<long> GetAdGroupList()
		{
			List<long> groupList = new List<long>();
			SessionInfo objSessionInfo = new SessionInfo();
			List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
			objSessionInfo = (SessionInfo)Session["UserSessionData"];
			if (objSessionInfo != null)
			{
				AccessControlManager objaccesscontrolmanager = new AccessControlManager();
				DataSet dsADUserGroups = null;
				if (objSessionInfo.GlobalPrivilege == false)
				{
					StringBuilder sb = (StringBuilder)Session["LoginProperties"];
					dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
					if (objSessionInfo.lstActiveDirGrpInfo != null)
					{
						adGroupList = objSessionInfo.lstActiveDirGrpInfo;
					}
				}
				else
				{
					dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
					if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
					{
						foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
						{
							ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
							groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
							groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
							adGroupList.Add(groupInfo);
						}
					}
				}
			}

			if (adGroupList != null && adGroupList.Any())
			{
				var adGroup = adGroupList.Where(x => x.GroupName == ddlUsergrp.SelectedItem.Text).FirstOrDefault();
				if (adGroup != null)
				{
					groupList.Add(adGroup.GroupId);
				}
			}
			return groupList;
		}
	}

	[Serializable]
	public class AdjustmentLimit : BucketAdjustmentLimit
	{
		public string BucketViewName { get; set; }
	}
}
