using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using HA.Lounge.Common.Sql;
using HA.HALo.WebApp.Entity;
using HA.Flex.Data;
using HA.Flex.DAL;
using System.Data;
using HA.HALo.WebApp.BUSINESS;
using HA.HALo.WebApp.Business;
using HA.Lounge.Data;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using System.Reflection;
using ATI.Loyalty.WebApp.Entity;
using HA.HALo.WebApp.CommonBase;

namespace HA.HALo.WebApp
{

    public partial class ManageFunctionAuthorization : BasePage
    {
        PlayerManager _playerManager = new PlayerManager();
        private List<OverrideReasonDetail> OverrideReason
        {
            get => (ViewState[OVERRIDE_REASON] != null) ? (List<OverrideReasonDetail>)ViewState[OVERRIDE_REASON] : new List<OverrideReasonDetail>();
            set => ViewState[OVERRIDE_REASON] = value;
        }
        enum RowIndex { No = 0, ID = 1, OverrideTypeId = 2, Reason = 3, Active = 4, SortOrder = 5 }

        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo;

        /// <summary>
        /// The secondaryuserauthorization
        /// </summary>
        private const string SECONDARYUSERAUTHORIZATION = "SecondaryUserAuthorization";
        private const string bucketActivation = "Bucket Activation";
        private const string OVERRIDE_REASON = "OverrideReason";
        private const string MANAGE_REDEEMED_PRIZES = "Manage Redeemed Prizes";
        private const string REASON = "Reason";
        private const string FUNCTION = "Function";

        #region PUBLIC DECLARATIONS

        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo objGroupPermission;
        /// <summary>
        /// The dal
        /// </summary>
        OverrideDAL dal = new OverrideDAL();
        /// <summary>
        /// The user name
        /// </summary>
        string UserName = string.Empty;
        /// <summary>
        /// The object configuration information
        /// </summary>
        ConfigurationBLL objConfigInfo = new ConfigurationBLL();
        /// <summary>
        /// The configuration
        /// </summary>
        UC_X_Config config = new UC_X_Config();
        /// <summary>
        /// The configuration manager
        /// </summary>
        ConfigDetailsManager configManager = new ConfigDetailsManager();
        #endregion

        #region ALL CODE
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Session[GlobalConstants.PLAYERID] != null)
                        Session[GlobalConstants.PLAYERID] = null;

                    SearchList();
                    BindCustomGrid(ToDataTable(OverrideReason));
                }

                if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                    objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
                    UserName = objSessionInfo.LoginName;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            lblMessage.Text = "";
        }


        private void DisplayADGroup(long ID)
        {
            ResetDetail();

            try
            {
                UC_X_OverrideType one = dal.GetUC_X_OverrideTypeList(ID)[0];
                hidADGroupID.Value = ID.ToString();

                chkRequirePassword.Checked = one.RequirePassword;
                chkRequireComment.Checked = one.RequireComment;
                chkRequireReason.Checked = one.RequireReason;
                chkShowReason.Checked = one.ShowReason;
                chkRequirePlayerPIN.Checked = one.RequirePlayerPIN;
                chkShowPlayerPIN.Checked = one.ShowPlayerPIN;
                chkShowComment.Checked = one.ShowComment;
                chkShowPassword.Checked = one.ShowPassword;
                chkShowReason.Checked = one.ShowReason;


                if (one.OverrideType.Equals(MANAGE_REDEEMED_PRIZES))
                {
                    SetPlayerPINControl(true);
                }
                else
                {
                    SetPlayerPINControl(false);
                }
                SetInactiveAccountAuthorizationPanel(one.IsVisibleSecondaryUserAuthorization, one.IsActiveSecondaryUserAuthorization);

                if (one.OverrideType.Equals(bucketActivation, StringComparison.InvariantCultureIgnoreCase))
                {
                    EnableDisableBucketSettingsOnPage(false);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                BindCustomGrid(ToDataTable(OverrideReason));
            }
        }

        private void EnableDisableBucketSettingsOnPage(bool isEnable)
        {
            chkRequirePassword.Enabled = isEnable;
            chkShowPassword.Enabled = isEnable;
            chkRequireReason.Enabled = isEnable;
            chkShowReason.Enabled = isEnable;
            chkRequireComment.Enabled = isEnable;
            chkShowComment.Enabled = isEnable;
        }

        #region Saving & Validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (string.IsNullOrEmpty(one.Text))
            {
                lblMessage.Text = Msg + " is required";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsValidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }
        private bool IsValidDecimal(TextBox one, string Msg)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }

        private bool ValidADGroup()
        {
            if (chkRequireComment.Checked && !chkShowComment.Checked)
            {
                lblMessage.Text = "Comment is required but not visible";
                return false;
            }
            if (chkRequirePassword.Checked && !chkShowPassword.Checked)
            {
                lblMessage.Text = "Password is required but not visible";
                return false;
            }
            if (chkRequireReason.Checked && !chkShowReason.Checked)
            {
                lblMessage.Text = "Reason is required but not visible";
                return false;
            }
            if (chkRequirePlayerPIN.Checked && !chkShowPlayerPIN.Checked)
            {
                lblMessage.Text = "Player PIN is required but not visible";
                return false;
            }
            return true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                long adGroupId = Convert.ToInt64(hidADGroupID.Value);

                if (ValidADGroup())
                {
                    if (hdnActiveMenu.Value.Equals(FUNCTION, StringComparison.InvariantCultureIgnoreCase))
                    {
                        long savedId = dal.UpdateUC_X_OverrideType(adGroupId, UserName, true, null, null, chkShowPassword.Checked, chkRequirePassword.Checked, chkShowReason.Checked, chkRequireReason.Checked, chkShowComment.Checked, chkRequireComment.Checked, chkShowPlayerPIN.Checked, chkRequirePlayerPIN.Checked, chkSecUserAuth.Checked);
                        SearchList();

                        lstADGroup.SelectedValue = hidADGroupID.Value;

                        if (savedId > 0)
                        {
                            DisplayADGroup(adGroupId);
                            btnSave.Visible = true;
                            lblMessage.Text = Localize("FUNCTION_SAVE");
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                        }
                        else
                        {
                            DisplayADGroup(adGroupId);
                            btnSave.Visible = true;
                            lblMessage.Text = Localize("FUNCTION_ERROR");
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        long savedId = SaveOverrideReasons(OverrideReason);
                        if (savedId == -1)
                        {
                            lblMessage.Text = Localize("REASON_SAVE");
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                        }
                        else
                        {
                            lblMessage.Text = Localize("REASON_ERROR");
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                        }
                        lstADGroup_SelectedIndexChanged(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {

            }
        }
        #endregion

        /// <summary>
        /// Resets the UI elements back to Initial level.
        /// </summary>
        private void ResetDetail()
        {
            chkRequirePassword.Enabled = true;
            chkRequirePassword.Checked = false;
            chkRequireComment.Checked = false;
            chkRequirePlayerPIN.Checked = false;
            chkRequireReason.Checked = false;
            chkShowComment.Checked = false;
            chkShowPassword.Checked = false;
            chkShowPlayerPIN.Checked = false;
            chkShowReason.Checked = false;
            lblSecUserAuth.Visible = false;
            chkSecUserAuth.Visible = false;
            chkSecUserAuth.Checked = false;
            EnableDisableBucketSettingsOnPage(true);
        }

        private void SearchList()
        {
            List<UC_X_OverrideType> list = new List<UC_X_OverrideType>();

            try
            {
                list = dal.GetUC_X_OverrideTypeList(null);

                lstADGroup.DataSource = list.FindAll(x => x.OverrideType.ToLower().Contains(txtFilter.Text.ToLower()) && x.Active).OrderBy(x => x.OverrideType).ToList();
                lstADGroup.DataTextField = "OverrideType";
                lstADGroup.DataValueField = "OverrideTypeID";
                lstADGroup.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            ResetDetail();
            btnSave.Visible = false;

        }

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            SearchList();
        }

        protected void lstADGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Set Tab 1 Data
                DisplayADGroup(Convert.ToInt64(lstADGroup.SelectedValue));
                btnSave.Visible = true;

                //Set Tab 2 Data
                txtFunctionAuthName.Text = lstADGroup.SelectedItem.Text;
                txtReason.Text = string.Empty;
                OverrideReason = dal.GetOverrideReasonList(Convert.ToInt64(lstADGroup.SelectedValue));
                OverrideReason = OverrideReason.OrderByDescending(x => x.Active).ThenBy(x => x.OverrideReason).ToList();
                BindCustomGrid(ToDataTable(OverrideReason));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnAddADGroup_Click(object sender, EventArgs e)
        {
            lstADGroup.SelectedIndex = -1;
            ResetDetail();
            hidADGroupID.Value = "-1";
            btnSave.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (hdnActiveMenu.Value.Equals(FUNCTION, StringComparison.InvariantCultureIgnoreCase))
            {
                lstADGroup.SelectedIndex = -1;
                hidADGroupID.Value = "-1";
                ResetDetail();
                btnSave.Visible = false;
                txtReason.Text = string.Empty;
                txtFunctionAuthName.Text = string.Empty;
                BindCustomGrid(ToDataTable(new List<OverrideReasonDetail>()));
            }
            else
            {
                pnlReason.Visible = false;
                pnlFunctionAuth.Visible = true;
                lnkFunctionDetails.AddCssClass("active");
                lnkFunctionReason.RemoveCssClass("active");
            }

        }

        protected void btnDeleteADGroup_Click(object sender, EventArgs e)
        {

        }

        private void SetPlayerPINControl(bool isVisible)
        {
            lblPlayerPIN.Visible = isVisible;
            chkRequirePlayerPIN.Visible = isVisible;
            chkShowPlayerPIN.Visible = isVisible;
        }
        /// <summary>
        /// Sets the inactive account authorization panel.
        /// </summary>
        /// <param name="isVisible">if set to <c>true</c> [is visible].</param>
        private void SetInactiveAccountAuthorizationPanel(bool isVisible, bool isActive)
        {
            if (isVisible)
            {
                lblSecUserAuth.Visible = true;
                chkSecUserAuth.Visible = true;
                chkSecUserAuth.Checked = isActive ? true : false;
                chkRequirePassword.Enabled = isActive ? false : true;
            }
            else
            {
                lblSecUserAuth.Visible = false;
                chkSecUserAuth.Checked = false;
                chkSecUserAuth.Visible = false;
            }
        }

        #endregion

        /// <summary>
        /// Handles the CheckedChanged event of the chkSecUserAuth control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkSecUserAuth_CheckedChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lstADGroup.SelectedValue) && Convert.ToInt64(lstADGroup.SelectedValue).Equals(Convert.ToInt32(OverRideType.BucketActivation)))
            {
                return;
            }
            else
            {
                if (chkSecUserAuth.Checked)
                {
                    chkRequirePassword.Checked = true;
                    chkShowPassword.Checked = true;
                    chkRequirePassword.Enabled = false;
                }
                else
                    chkRequirePassword.Enabled = true;
            }
        }

        protected void checkbox_CheckedChanged(object sender, EventArgs e)
        {
            var chk = (CheckBox)sender;

            if (chk == chkRequirePassword && chk.Checked)
            {
                chkShowPassword.Checked = true;
            }
            if (chk == chkRequireReason && chk.Checked)
            {
                chkShowReason.Checked = true;
            }
            if (chk == chkRequireComment && chk.Checked)
            {
                chkShowComment.Checked = true;
            }

            if (chk == chkShowPassword && !chk.Checked)
            {
                chkRequirePassword.Checked = false;
            }
            if (chk == chkShowReason && !chk.Checked)
            {
                chkRequireReason.Checked = false;
            }
            if (chk == chkShowComment && !chk.Checked)
            {
                chkRequireComment.Checked = false;
            }
            BindCustomGrid(ToDataTable(OverrideReason));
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
                BindCustomGrid(ToDataTable(OverrideReason));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindCustomGrid(DataTable data)
        {
            uc_CustomGridview1.DataSource = data;
            uc_CustomGridview1.DataKeyNames = new string[] { "ID" };
            uc_CustomGridview1.DataBind();
        }

        protected void uc_CustomGridview1_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindCustomGrid(ToDataTable(OverrideReason));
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
                e.Row.Cells[(int)RowIndex.No].Visible = false;
                e.Row.Cells[(int)RowIndex.OverrideTypeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.ID].Visible = false;
                e.Row.Cells[(int)RowIndex.SortOrder].Visible = false;

                e.Row.Cells[(int)RowIndex.Reason].Width = Unit.Percentage(80);
                e.Row.Cells[(int)RowIndex.Reason].CssClass = "text-left";

                e.Row.Cells[(int)RowIndex.Reason].Text = REASON;

            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.No].Visible = false;
                e.Row.Cells[(int)RowIndex.OverrideTypeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.ID].Visible = false;
                e.Row.Cells[(int)RowIndex.SortOrder].Visible = false;

                e.Row.Cells[(int)RowIndex.Reason].Width = Unit.Percentage(80);
                e.Row.Cells[(int)RowIndex.Reason].CssClass = "text-left";
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.No].Visible = false;
                e.Row.Cells[(int)RowIndex.OverrideTypeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.ID].Visible = false;
                e.Row.Cells[(int)RowIndex.SortOrder].Visible = false;

                e.Row.Cells[(int)RowIndex.Reason].Width = Unit.Percentage(80);
                e.Row.Cells[(int)RowIndex.Reason].CssClass = "text-left";
                e.Row.Cells[(int)RowIndex.Reason].ToolTip = e.Row.Cells[(int)RowIndex.Reason].Text;

                if (e.Row.Cells[(int)RowIndex.Reason].Text.Length > 115)
                {
                    e.Row.Cells[(int)RowIndex.Reason].Text = $@"{e.Row.Cells[(int)RowIndex.Reason].Text.Substring(0, 113)}..";
                }

                CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                chkActive.Checked = OverrideReason.FirstOrDefault(x => x.OverrideReason.Equals(e.Row.Cells[(int)RowIndex.Reason].ToolTip, StringComparison.InvariantCultureIgnoreCase)).Active;
                //ScriptManager.GetCurrent(this).RegisterAsyncPostBackControl(chkActive);
            }
        }

        protected void btnAddReasons_Click(object sender, EventArgs e)
        {
            try
            {
                if (OverrideReason.Exists(x => x.OverrideReason.Equals(txtReason.Text, StringComparison.InvariantCultureIgnoreCase)))
                {
                    lblMessage.Text = Localize("REASON_DUPLICATE");
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
                else if (string.IsNullOrEmpty(txtReason.Text))
                {
                    lblMessage.Text = Localize("REASON_REQ");
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    OverrideReasonDetail reason = new OverrideReasonDetail
                    {
                        OverrideReason = txtReason.Text,
                        Active = true,
                        OverrideTypeId = Convert.ToInt64(lstADGroup.SelectedValue),
                        SortOrder = (OverrideReason.Count > 0) ? (OverrideReason.Max(x => x.SortOrder)) + 1 : 1

                    };
                    //OverrideReason = null;
                    List<OverrideReasonDetail> reasons = OverrideReason == null ? new List<OverrideReasonDetail>() : OverrideReason;
                    reasons.Add(reason);
                    OverrideReason = reasons.OrderByDescending(x => x.Active).ThenBy(x => x.OverrideReason).ToList();
                    BindCustomGrid(ToDataTable(OverrideReason));

                    lblMessage.Text = Localize("PlsSaveChanges");
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                BindCustomGrid(ToDataTable(OverrideReason));
            }
        }


        private long SaveOverrideReasons(List<OverrideReasonDetail> overrideReasonDetails)
        {
            long result = 0;
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            int loginUserId = Convert.ToInt32(Session["LoginUserId"]);
            if (overrideReasonDetails.Count > 0)
            {
                result = dal.AddOrUpdateOverrideTypeReason(overrideReasonDetails, loginUserId, Convert.ToInt64(querystringMenuId));
            }
            return result;
        }

        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRow = (HiddenField)data.FindControl("hdnRowIndex");
                int.TryParse(hdnRow.Value, out int rowIndex);

                if (OverrideReason?.Any() == true)
                {
                    OverrideReason[rowIndex - 1].Active = !OverrideReason[rowIndex - 1].Active;
                }
                BindCustomGrid(ToDataTable(OverrideReason));
                lblMessage.Text = Localize("PlsSaveChanges");
                lblMessage.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                BindCustomGrid(ToDataTable(OverrideReason));
            }
        }


        protected void lnkFunctionReason_Click(object sender, EventArgs e)
        {

            long.TryParse(hidADGroupID.Value, out long functionId);
            if (functionId > 0)
            {
                pnlReason.Visible = true;
                pnlFunctionAuth.Visible = false;
                lnkFunctionReason.AddCssClass("active");
                lnkFunctionDetails.RemoveCssClass("active");
                lblMessage.Text = String.Empty;
                hdnActiveMenu.Value = REASON;
                BindCustomGrid(ToDataTable(OverrideReason));
            }
            else
            {
                pnlReason.Visible = false;
                pnlFunctionAuth.Visible = true;
                lnkFunctionDetails.AddCssClass("active");
                lnkFunctionReason.RemoveCssClass("active");
                lblMessage.Text = Localize("SELECT_FUNCTION_FIRST");
            }
        }

        protected void lnkFunctionDetails_Click(object sender, EventArgs e)
        {
            hdnActiveMenu.Value = FUNCTION;
            long.TryParse(hidADGroupID.Value, out long functionId);
            pnlReason.Visible = false;
            pnlFunctionAuth.Visible = true;

            if (functionId > 0)
            {
                lnkFunctionDetails.AddCssClass("active");
                lnkFunctionReason.RemoveCssClass("active");
                lblMessage.Text = String.Empty;
            }
        }
    }
}