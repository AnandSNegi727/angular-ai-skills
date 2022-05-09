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

namespace HA.HALo.WebApp
{
    [Serializable]
    public class OverrideReasonDetail
    {
        public long ID { get; set; }
        public long OverrideTypeId { get; set; }
        public string OverrideReason { get; set; }
        public bool Active { get; set; }
    }
    public partial class ManageFunctionAuthorization : System.Web.UI.Page
    {
        PlayerManager _playerManager = new PlayerManager();
        private List<OverrideReasonDetail> OverrideReason
        {
            get => (ViewState["OverrideReason"] != null) ? (List<OverrideReasonDetail>)ViewState["OverrideReason"] : new List<OverrideReasonDetail>();
            set => ViewState["OverrideReason"] = value;
        }
        enum RowIndex { No = 0, ID = 1, OverrideTypeId = 2, Reason = 3, Active = 4 }

        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo;

        /// <summary>
        /// The secondaryuserauthorization
        /// </summary>
        private const string SECONDARYUSERAUTHORIZATION = "SecondaryUserAuthorization";
        private const string bucketActivation = "Bucket Activation";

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
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    SearchList();
                }
                BindCustomGrid(ToDataTable(OverrideReason));
                ScriptManager.RegisterStartupScript(this, typeof(string), "ActiveTab", "UpdateActiveMenu();", true);

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    UserName = objSessionInfo.LoginName;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageADGroups", ex.Message);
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


                if (one.OverrideType == "Manage Redeemed Prizes")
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
                ErrorLoggerDAL.ErrorLog("DisplayADGroup", "ManageADGroups", ex.Message);
            }
            finally
            {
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
            if (one.Text == "")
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

            if (ValidADGroup())
            {
                long adGroupId = Convert.ToInt64(hidADGroupID.Value);
                long savedId = dal.UpdateUC_X_OverrideType(adGroupId, UserName, true, null, null, chkShowPassword.Checked, chkRequirePassword.Checked, chkShowReason.Checked, chkRequireReason.Checked, chkShowComment.Checked, chkRequireComment.Checked, chkShowPlayerPIN.Checked, chkRequirePlayerPIN.Checked, chkSecUserAuth.Checked);
                SearchList();

                lstADGroup.SelectedValue = hidADGroupID.Value;

                if (savedId > 0)
                {
                    DisplayADGroup(adGroupId);
                    btnSave.Visible = true;
                    lblMessage.Text = "Information has been saved.";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    DisplayADGroup(adGroupId);
                    btnSave.Visible = true;
                    lblMessage.Text = "Information not saved. Please try again.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }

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
                ErrorLoggerDAL.ErrorLog("SearchADGroups", "ManageADGroups", ex.Message);

            }
            finally
            {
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
                DataSet dsReason = _playerManager.GetOverrideReasons(Convert.ToInt64(lstADGroup.SelectedValue));
                OverrideReason = (from DataRow dr in dsReason.Tables[0].Rows
                                  select new OverrideReasonDetail()
                                  {
                                      OverrideReason = dr["OverrideReason"].ToString(),
                                      OverrideTypeId = Convert.ToInt64(lstADGroup.SelectedValue),
                                      Active = (bool)dr["Active"],
                                      ID = (long)dr["ID"]

                                  }).ToList();
                OverrideReason = OverrideReason.OrderBy(x => x.Active).ThenBy(x => x.OverrideReason).ToList();
                BindCustomGrid(ToDataTable(OverrideReason));
            }
            catch(Exception ex)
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
            lstADGroup.SelectedIndex = -1;
            hidADGroupID.Value = "-1";
            ResetDetail();
            btnSave.Visible = false;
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

        protected void uc_CustomGridview1_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnExclusion = (HiddenField)data.FindControl("hdnRowIndex");
                int.TryParse(hdnExclusion.Value, out int rowIndex);

                if (OverrideReason?.Any() == true)
                {
                    OverrideReason.RemoveAt(rowIndex - 1);
                }
                BindCustomGrid(ToDataTable(OverrideReason));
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
                e.Row.Cells[(int)RowIndex.No].Visible = false;
                e.Row.Cells[(int)RowIndex.OverrideTypeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.ID].Visible = false;

                e.Row.Cells[(int)RowIndex.Reason].Width = Unit.Percentage(80);
                e.Row.Cells[(int)RowIndex.Reason].HorizontalAlign = HorizontalAlign.Left;

                e.Row.Cells[(int)RowIndex.Reason].Text = "Reason";

            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.No].Visible = false;
                e.Row.Cells[(int)RowIndex.OverrideTypeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.ID].Visible = false;

                e.Row.Cells[(int)RowIndex.Reason].Width = Unit.Percentage(80);
                e.Row.Cells[(int)RowIndex.Reason].HorizontalAlign = HorizontalAlign.Left;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.No].Visible = false;
                e.Row.Cells[(int)RowIndex.OverrideTypeId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.ID].Visible = false;

                e.Row.Cells[(int)RowIndex.Reason].Width = Unit.Percentage(80);
                e.Row.Cells[(int)RowIndex.Reason].HorizontalAlign = HorizontalAlign.Left;
                e.Row.Cells[(int)RowIndex.Reason].ToolTip = e.Row.Cells[(int)RowIndex.Reason].Text;

                if (e.Row.Cells[(int)RowIndex.Reason].Text.Length > 100)
                {
                    e.Row.Cells[(int)RowIndex.Reason].Text = $@"{e.Row.Cells[(int)RowIndex.Reason].Text.Substring(0, 98)}..";
                }

                CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                chkActive.Checked = Convert.ToBoolean(e.Row.Cells[(int)RowIndex.Active].Text);
            }
        }

        protected void btnAddReasons_Click(object sender, EventArgs e)
        {
            try
            {
                OverrideReasonDetail reason = new OverrideReasonDetail
                {
                    OverrideReason = txtReason.Text,
                    Active = true,
                    OverrideTypeId = Convert.ToInt64(lstADGroup.SelectedValue)

                };
                List<OverrideReasonDetail> reasons = OverrideReason == null ? new List<OverrideReasonDetail>() : OverrideReason;
                reasons.Add(reason);
                OverrideReason = reasons.OrderBy(x => x.Active).ThenBy(x => x.OverrideReason).ToList();
                BindCustomGrid(ToDataTable(OverrideReason));

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
    }
}