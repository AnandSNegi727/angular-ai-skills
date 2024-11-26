using Ati.Buckets.Models.BO.Comp;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using Comp = Ati.Buckets.Models.BO.Comp;

namespace ATI.Loyalty.WebApp
{
    public partial class ADTRange : BasePage
    {

        #region Variable Declarations
        SessionInfo objSessionInfo;
        private GroupPermissionInfo groupPermission = null;

        private List<Comp.ADTLevel> AdtLimits
        {
            get => (ViewState["ADTLimits"] != null) ? (List<Comp.ADTLevel>)ViewState["ADTLimits"] : new List<Comp.ADTLevel>();
            set => ViewState["ADTLimits"] = value;
        }
        private bool ADTLimitsDeleted
        {
            get => (ViewState["ADTLimitsDeleted"] != null) ? (bool)ViewState["ADTLimitsDeleted"] : false;
            set => ViewState["ADTLimitsDeleted"] = value;
        }

        private List<ADTGroup> AdtGroupRanges
        {
            get => (ViewState["AdtGroupRanges"] != null) ? (List<ADTGroup>)ViewState["AdtGroupRanges"] : new List<ADTGroup>();
            set => ViewState["AdtGroupRanges"] = value;
        }
        enum RowIndex { No = 0, Delete = 8, AdtRangeId = 1, AdtRangeName = 2, AdtRangeDescription = 3, AdtMin = 4, AdtMax = 5, Active = 6, Extensions = 7 }
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ucMessage.Visible = false;
                if (this.ValidatePageOnInitialization("MANAGEDISCRETIONARYCOMP", "MANAGE DISCRETIONARY COMP", ref objSessionInfo, ref groupPermission, CommonPopup))
                {

                    if (!IsPostBack)
                    {
                        ucMessage.Visible = true;
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        hidTabName.Value = "Configuration";
                        SearchADTLevel();
                    }
                    BindCustomGrid(ToDataTable(AdtLimits));
                    SetMessage(false, false, string.Empty);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            SetMessage(false, false, string.Empty);
        }


        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region Private Methods

        private void DisplayADTLevel(long adtRangeGroupId)
        {
            ResetAdtGroup();

            var limits = ApiHelper.RestApiAccess.GetADTLimitsByID(adtRangeGroupId);
            AdtLimits = limits.Where(x => x.Active).OrderBy(x => x.ADTMin).ToList();
            txtADTRangeGroupName.Text = hdnAdtGroupName.Value;
            chkActive.Checked = AdtGroupRanges?.FirstOrDefault(x => x.ADTRangeGroupID == adtRangeGroupId)?.Active == true;
            BindCustomGrid(ToDataTable(AdtLimits));
        }

        private void ResetAdtGroup()
        {
            txtADTRangeGroupName.Text = string.Empty;
            chkActive.Checked = false;

            ResetAdtLevel();

            uc_CustomGridview1.Visible = true;
            AdtLimits = new List<Comp.ADTLevel>();
            BindCustomGrid(ToDataTable(AdtLimits));
            ADTLimitsDeleted = false;
        }

        private void ResetAdtLevel()
        {
            txtADTRangeName.Text = string.Empty;
            txtADTRangeDescription.Text = string.Empty;
            txtMinimumADT.Text = string.Empty;
            txtMaximumADT.Text = string.Empty;
            hdnAdtLevelId.Value = string.Empty;
            hdnRowIndex.Value = string.Empty;
        }

        private void BindCustomGrid(DataTable data)
        {
            uc_CustomGridview1.DataSource = data;
            uc_CustomGridview1.DataKeyNames = new string[] { "ADTLevelID" };
            uc_CustomGridview1.DataBind();
        }

        private void SearchADTLevel()
        {
            try
            {
                List<ADTGroup> adtGroups = ApiHelper.RestApiAccess.GetADTGroups();
                AdtGroupRanges = adtGroups;
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        adtGroups = adtGroups.FindAll(x => x.Active);
                        break;
                    case ActiveFilter.Inactive:
                        adtGroups = adtGroups.FindAll(x => !x.Active);
                        break;
                    case ActiveFilter.All:
                        break;
                }
                lstADTLevel.DataSource = adtGroups;
                lstADTLevel.DataTextField = "ADTRangeGroupName";
                lstADTLevel.DataValueField = "ADTRangeGroupID";
                lstADTLevel.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            ResetAdtGroup();
            btnSave.Visible = false;
        }

        private bool IsRequired(TextBox one, string message)
        {
            if (string.IsNullOrEmpty(one.Text))
            {
                SetMessage(true, false, $"{message} {Localize("IsRequired")}");
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsCharacterLimitBreached(string textControl, int limit, string message)
        {
            if (textControl.Length > limit)
            {
                SetMessage(true, false, $"{message} {Localize("CharcterLimitMessage")} {limit.ToString()}");
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsInvalidDecimal(TextBox one, string message)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text, out tmp) || tmp < 0)
            {
                SetMessage(true, false, $"{message} {Localize("IsInvalid")}");
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsInvalidRange()
        {
            bool isInValid = false;
            var limits = AdtLimits?.Select(x => new { ADTLevelID = x.ADTLevelID, ADTMax = x.ADTMax, ADTMin = x.ADTMin })?.ToList();
            double minValue = Convert.ToDouble(txtMinimumADT.Text);
            double maxValue = Convert.ToDouble(txtMaximumADT.Text);
            long.TryParse(hdnAdtLevelId.Value, out long adtLevelId);
            int.TryParse(hdnRowIndex.Value, out int rowIndex);

            if (adtLevelId == 0 && !string.IsNullOrEmpty(hdnRowIndex.Value))
            {
                limits.RemoveAt(rowIndex);
            }
            else if (adtLevelId != 0)
            {
                limits = limits.Where(x => x.ADTLevelID != adtLevelId).ToList();
            }

            isInValid = limits?.Exists(x => (minValue >= x.ADTMin && minValue <= x.ADTMax) || (maxValue >= x.ADTMin && maxValue <= x.ADTMax)) == true;

            if (isInValid)
            {
                SetMessage(true, false, Localize("ADTRangeOverlapping"));
            }
            else if (minValue > maxValue)
            {
                isInValid = true;
                SetMessage(true, false, Localize("MidRangeOverlapping"));
            }
            else if (minValue > 999999999)
            {
                isInValid = true;
                SetMessage(true, false, Localize("MinValueRangeMessage"));
            }
            else if (maxValue > 999999999)
            {
                isInValid = true;
                SetMessage(true, false, Localize("MaxValueRangeMessage"));
            }

            return isInValid;
        }

        private bool IsGroupNameDuplicate(string groupName)
        {
            long.TryParse(hdnAdtGroupId.Value, out long adtGroupId);
            if (AdtGroupRanges.Exists(x => x.ADTRangeGroupName.Equals(groupName, StringComparison.InvariantCultureIgnoreCase) && x.ADTRangeGroupID != adtGroupId))
                return true;
            else
                return false;
        }


        /// <summary>
        /// Hide/Show appropriate messages on UI
        /// </summary>
        /// <param name="error"></param>
        /// <param name="success"></param>
        /// <param name="message"></param>
        private void SetMessage(bool error, bool success, string message)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
            lblSuccessMessage.Text = success ? message : string.Empty;
            lblErrorMessage.Text = error ? message : string.Empty;
        }

        /// <summary>
        /// UI validations for various Inputs.
        /// </summary>
        /// <returns></returns>
        private bool ValidADTLevel()
        {
            if (string.IsNullOrEmpty(txtADTRangeName.Text))
            {
                SetMessage(true, false, Localize("InvalidAdtRangeName"));
                return false;
            }
            if (IsCharacterLimitBreached(txtADTRangeName.Text, 255, Localize("ADTRangeName"))) return false;
            if (IsRequired(txtADTRangeDescription, Localize("ADTRangeDescription"))) return false;
            if (IsCharacterLimitBreached(txtADTRangeDescription.Text, 1024, Localize("ADTRangeDescription"))) return false;
            if (IsRequired(txtMinimumADT, Localize("MinimumADT"))) return false;
            if (IsInvalidDecimal(txtMinimumADT, Localize("MinimumADT"))) return false;
            if (IsRequired(txtMaximumADT, Localize("MaximumADT"))) return false;
            if (IsInvalidDecimal(txtMaximumADT, Localize("MaximumADT"))) return false;
            if (IsInvalidRange()) return false;
            return true;
        }

        private void ApplyListBoxFilter()
        {
            SearchADTLevel();
        }
        #endregion


        #region UI Event
        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchADTLevel();
        }

        protected void btnAddADTRange_Click(object sender, EventArgs e)
        {
            if (ValidADTLevel())
            {
                btnSave.Visible = btnCancel.Visible = true;
                double.TryParse(txtMaximumADT.Text, out var maxADT);
                double.TryParse(txtMinimumADT.Text, out var minADT);
                long.TryParse(hdnAdtLevelId.Value, out long adtLevelId);
                int.TryParse(hdnRowIndex.Value, out int rowIndex);

                Comp.ADTLevel adtDetail = new Comp.ADTLevel()
                {
                    ADTLevelID = adtLevelId,
                    ADTLevelName = txtADTRangeName.Text,
                    ADTLevelDesc = txtADTRangeDescription.Text,
                    ADTMax = Math.Round(maxADT, 2),
                    ADTMin = Math.Round(minADT, 2),
                    Active = true
                };

                List<Comp.ADTLevel> limits = AdtLimits == null ? new List<Comp.ADTLevel>() : AdtLimits;
                if (limits.Exists(x => x.ADTLevelID == adtLevelId && adtLevelId != 0))
                {
                    limits.Remove(limits.Find(x => x.ADTLevelID == adtLevelId));
                }
                else if (!string.IsNullOrEmpty(hdnRowIndex.Value))
                {
                    limits.RemoveAt(rowIndex);
                }

                limits.Insert(0, adtDetail);
                AdtLimits = limits.OrderBy(x => x.ADTMin).ToList();
                BindCustomGrid(ToDataTable(AdtLimits));
                SetMessage(false, true, Localize("PlsSaveChanges"));
                ResetAdtLevel();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsRequired(txtADTRangeGroupName, Localize("ADTGroupName")))
                {
                    IsRequired(txtADTRangeGroupName, Localize("ADTGroupName"));
                }
                else if (IsGroupNameDuplicate(txtADTRangeGroupName.Text))
                {
                    SetMessage(true, false, Localize("DuplicateGroupName"));
                }
                else if (!AdtLimits.Any())
                {
                    SetMessage(true, false, Localize("NoLimitsToSave"));
                }
                else
                {
                    int.TryParse(hdnAdtGroupId.Value, out int adtGroupId);
                    ADTGroup one = new ADTGroup()
                    {
                        ADTRangeGroupID = adtGroupId == 0 ? default(int?) : adtGroupId,
                        ADTRangeGroupName = txtADTRangeGroupName.Text,
                        ADTLevels = AdtLimits,
                        UpdatedBy = objSessionInfo.LoginName,
                        UserID = (int)BucketApiHandler.SessionUserId,
                        Active = chkActive.Checked
                    };

                    (bool isSuccess, string message) = ApiHelper.RestApiAccess.AddOrUpdateADTLimits(one);
                    if (isSuccess)
                    {
                        SearchADTLevel();
                        if (AdtGroupRanges.Any(x => x.ADTRangeGroupName.Equals(one.ADTRangeGroupName, StringComparison.InvariantCultureIgnoreCase)))
                        {
                            var adtRangeGroupId = AdtGroupRanges.First(x => x.ADTRangeGroupName.Equals(one.ADTRangeGroupName, StringComparison.InvariantCultureIgnoreCase)).ADTRangeGroupID;
                            hdnAdtGroupId.Value = adtRangeGroupId.ToString();
                            ListItem listItem = lstADTLevel.Items.FindByValue(adtRangeGroupId.ToString());
                            if(listItem != null)
                            {
                                lstADTLevel.SelectedValue = hdnAdtGroupId.Value;
                                lstADTLevel_SelectedIndexChanged(null, null);
                            }
                        }
                        
                        SetMessage(false, true, Localize("ADTLevelCreatedUpdated"));
                    }
                    else
                    {
                        SetMessage(true, false, message);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                SetMessage(true, false, ex.Message);
            }
            finally
            {
                BindCustomGrid(ToDataTable(AdtLimits));
            }
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void lstADTLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdnAdtGroupId.Value = string.Empty;
            hdnAdtGroupId.Value = lstADTLevel.SelectedValue;
            hdnAdtGroupName.Value = lstADTLevel.SelectedItem.ToString();
            long.TryParse(hdnAdtGroupId.Value, out long adtGroupId);
            DisplayADTLevel(adtGroupId);
            btnSave.Visible = true;
            btnCancel.Visible = true;
        }

        protected void btnAddADTLevel_Click(object sender, EventArgs e)
        {
            lstADTLevel.SelectedIndex = -1;
            ResetAdtGroup();
            hdnAdtGroupId.Value = "-1";
            btnSave.Visible = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (AreChangesUnsaved())
            {
                ucMessage.ShowCloseButton = true;
                ucMessage.ShowProceedButton = true;
                ucMessage.HeaderText = Localize("UnsavedChanges");
                ucMessage.BodyText = Localize("UnsavedChangesLost");
                ucMessage.ProceedButtonText = Globalize("Yes");
                ucMessage.CloseButtonText = Globalize("No");
                ucMessage.ModalType = Enums.ModalType.Warning;
                ucMessage.ShowMessageBox_AsyncPostback();
            }
            else
            {
                SearchADTLevel();
                ResetAdtGroup();
            }
        }
        private bool AreChangesUnsaved()
        {
            if (
                AdtLimits.Any(y => y.ADTLevelID == 0) || ADTLimitsDeleted ||
                    (
                        lstADTLevel.SelectedItem != null &&
                        !lstADTLevel.SelectedItem.Text.Equals(txtADTRangeGroupName.Text, StringComparison.InvariantCultureIgnoreCase)
                    )
               )
                return true;
            else
                return false;
        }
        protected void btnDeleteADTLevel_Click(object sender, ImageClickEventArgs e)
        {
            chkActive.Checked = false;
            SetMessage(false, true, Localize("ADTLevelMarkedForDeletion"));
            btnSave.Visible = true;
        }

        protected void btnPitConfiguration_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketConfiguration.aspx?Child={querystringMenuId ?? string.Empty}");
        }
        protected void btnConfiguration_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketParameter.aspx?Child={querystringMenuId ?? string.Empty}");
        }
        protected void btnMatrix_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketAdtMatrix.aspx?Child={querystringMenuId ?? string.Empty}");
        }

        protected void btnManageADTRanges_Click(object sender, EventArgs e)
        {
            hidTabName.Value = "Ranges";
            lstADTLevel.SelectedIndex = -1;
            ResetAdtGroup();
            hdnAdtGroupId.Value = "-1";
            btnSave.Visible = false;
        }
        private DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        protected void uc_CustomGridview1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;

                hdnRowIndex.Value = rowIndex.ToString();
                hdnAdtLevelId.Value = row.Cells[(int)RowIndex.AdtRangeId].ToolTip;
                txtADTRangeName.Text = row.Cells[(int)RowIndex.AdtRangeName].ToolTip;
                txtADTRangeDescription.Text = row.Cells[(int)RowIndex.AdtRangeDescription].ToolTip;
                txtMinimumADT.Text = row.Cells[(int)RowIndex.AdtMin].ToolTip;
                txtMaximumADT.Text = row.Cells[(int)RowIndex.AdtMax].ToolTip;

                gridView.HeaderRow.Cells[(int)RowIndex.Delete].Text = Localize("Action");
                gridView.HeaderRow.Cells[(int)RowIndex.AdtRangeName].Text = Localize("ADTRangeName");
                gridView.HeaderRow.Cells[(int)RowIndex.AdtRangeDescription].Text = Localize("Description");
                gridView.HeaderRow.Cells[(int)RowIndex.AdtMin].Text = Localize("MinimumADT");
                gridView.HeaderRow.Cells[(int)RowIndex.AdtMax].Text = Localize("MaximumADT");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void uc_CustomGridview1_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindCustomGrid(ToDataTable(AdtLimits));
        }

        protected void uc_CustomGridview1_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnExclusion = (HiddenField)data.FindControl("hdnRowIndex");
                int.TryParse(hdnExclusion.Value, out int rowIndex);

                if (AdtLimits?.Any() == true)
                {
                    AdtLimits.RemoveAt(rowIndex - 1);
                }
                BindCustomGrid(ToDataTable(AdtLimits));
                SetMessage(false, true, Localize("PlsSaveChanges"));
                ADTLimitsDeleted = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// This method is setting up the Grid Header/Column properties.
        /// This is invoked from the Row Bound event of Grid Control
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void uc_CustomGridview1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.AdtRangeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.Extensions].Visible = false;

                e.Row.Cells[(int)RowIndex.Delete].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.AdtRangeName].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.AdtRangeDescription].Width = Unit.Percentage(25);
                e.Row.Cells[(int)RowIndex.AdtMin].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.AdtMax].Width = Unit.Percentage(20);

                e.Row.Cells[(int)RowIndex.Delete].Text = Localize("Action");
                e.Row.Cells[(int)RowIndex.AdtRangeName].Text = Localize("ADTRangeName");
                e.Row.Cells[(int)RowIndex.AdtRangeDescription].Text = Localize("Description");
                e.Row.Cells[(int)RowIndex.AdtMin].Text = Localize("MinimumADT");
                e.Row.Cells[(int)RowIndex.AdtMax].Text = Localize("MaximumADT");
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.AdtRangeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.Extensions].Visible = false;

                e.Row.Cells[(int)RowIndex.Delete].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.AdtRangeName].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.AdtRangeDescription].Width = Unit.Percentage(25);
                e.Row.Cells[(int)RowIndex.AdtMin].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.AdtMax].Width = Unit.Percentage(20);
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.AdtRangeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.Extensions].Visible = false;

                e.Row.Cells[(int)RowIndex.Delete].Width = Unit.Percentage(5);
                e.Row.Cells[(int)RowIndex.AdtRangeName].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.AdtRangeDescription].Width = Unit.Percentage(25);
                e.Row.Cells[(int)RowIndex.AdtMin].Width = Unit.Percentage(20);
                e.Row.Cells[(int)RowIndex.AdtMax].Width = Unit.Percentage(20);

                e.Row.Cells[(int)RowIndex.No].ToolTip = e.Row.Cells[(int)RowIndex.No].Text;
                e.Row.Cells[(int)RowIndex.Delete].ToolTip = e.Row.Cells[(int)RowIndex.Delete].Text;
                e.Row.Cells[(int)RowIndex.AdtRangeId].ToolTip = e.Row.Cells[(int)RowIndex.AdtRangeId].Text;
                e.Row.Cells[(int)RowIndex.AdtRangeName].ToolTip = e.Row.Cells[(int)RowIndex.AdtRangeName].Text;
                e.Row.Cells[(int)RowIndex.AdtRangeDescription].ToolTip = e.Row.Cells[(int)RowIndex.AdtRangeDescription].Text;
                e.Row.Cells[(int)RowIndex.AdtMin].ToolTip = e.Row.Cells[(int)RowIndex.AdtMin].Text;
                e.Row.Cells[(int)RowIndex.AdtMax].ToolTip = e.Row.Cells[(int)RowIndex.AdtMax].Text;
                e.Row.Cells[(int)RowIndex.Active].ToolTip = e.Row.Cells[(int)RowIndex.Active].Text;

                if (e.Row.Cells[(int)RowIndex.AdtRangeName].Text.Length > 15)
                {
                    e.Row.Cells[(int)RowIndex.AdtRangeName].Text = $@"{e.Row.Cells[(int)RowIndex.AdtRangeName].Text.Substring(0, 13)}..";
                }
                if (e.Row.Cells[(int)RowIndex.AdtRangeDescription].Text.Length > 20)
                {
                    e.Row.Cells[(int)RowIndex.AdtRangeDescription].Text = $@"{e.Row.Cells[(int)RowIndex.AdtRangeDescription].Text.Substring(0, 17)}..";
                }
                if (e.Row.Cells[(int)RowIndex.AdtMin].Text.Length > 5)
                {
                    e.Row.Cells[(int)RowIndex.AdtMin].Text = $@"{e.Row.Cells[(int)RowIndex.AdtMin].Text.Substring(0, 5)}..";
                }
                if (e.Row.Cells[(int)RowIndex.AdtMax].Text.Length > 5)
                {
                    e.Row.Cells[(int)RowIndex.AdtMax].Text = $@"{e.Row.Cells[(int)RowIndex.AdtMax].Text.Substring(0, 5)}..";
                }
            }
        }
        #endregion

        protected void ucMessage_Proceed(object sender, EventArgs e)
        {
            SearchADTLevel();
            ResetAdtGroup();
        }
    }
}