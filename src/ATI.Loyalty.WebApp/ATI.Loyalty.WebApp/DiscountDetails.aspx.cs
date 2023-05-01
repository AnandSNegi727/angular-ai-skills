using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Business;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Rewards.DAL;
using System.Data;
using System.Text;
using System.Reflection;
using ATI.Loyalty.WebApp.Utitlity;
using Groups = ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;
using Property = Entity.Property;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    /// <seealso cref="System.Web.UI.Page" />
    public partial class DiscountDetails : BasePage
    {
        /// <summary>
        /// The included events
        /// </summary>
        private static List<PropertyToList> includedEvents = new List<PropertyToList>();
        /// <summary>
        /// The dic criteria
        /// </summary>
        private Dictionary<string, string> dicCriteria = new Dictionary<string, string>();
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo _objGroupPermission = new GroupPermissionInfo();
        /// <summary>
        /// The object get session information
        /// </summary>
        SessionInfo _objGetSessionInfo;
        /// <summary>
        /// The temporary discount
        /// </summary>
        List<TerminalGroupDiscount> tmpDiscount = new List<TerminalGroupDiscount>();
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                LoggingManager.WriteDebug($"Page_Load :: DiscountDetails :: Page Load called ");
                _objGetSessionInfo = new SessionInfo();
                if (Session["UserSessionData"] == null)
                {
                    Response.Redirect("Login.aspx", false);
                }
                else
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                //Applying permissions

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    btnSave.Enabled = _objGroupPermission.MANAGEDISCOUNTS;
                    btnAdddiscountDefinition.Visible = _objGroupPermission.MANAGEDISCOUNTS;
                }

                if (!IsPostBack)
                {
                    LoggingManager.WriteDebug($"Page_Load :: DiscountDetails :: Not Postback");
                    ResetControls(false);
                    if (_objGroupPermission != null && !_objGroupPermission.REVENUECENTERGROUPDISCMAPEDIT)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "disableRevenueCenter", "disableRevenueCenter();", true);
                    }
                    RefreshListView();
                }
                else
                {
                    LoggingManager.WriteDebug($"Page_Load :: DiscountDetails :: Postback");
                    uc_GroupSearchView.StartDate = txtStartDate.Text;
                    uc_GroupSearchView.EndDate = txtEndDate.Text;
                }

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "DiscountDetails.ascx.cs", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
        }

        /// <summary>
        /// Refreshes the ListView.
        /// </summary>
        private void RefreshListView()
        {
            BindProperty();

            if (ddlPropertyList.SelectedValue != null)
            {
                ddlStatus_SelectedIndexChanged(null, null);
            }
            else
            {
                ResetControls();
                SetExcluded_Property_ProperyGroupLists();
                LoadRevenuCenterInformation(null);

            }

            DataTable dt = new DataTable();
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
        }

        /// <summary>
        /// Displays the discounts.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        private void DisplayDiscounts(long DiscountID)
        {

            ResetControls();

            if (DiscountID != 0)
            {
                DiscountPromotion _discountDetail = new DiscountPromotion();
                DiscountManager mgr = new DiscountManager();
                _discountDetail = mgr.GetDiscountPromotionDetail(DiscountID);
                SetDiscountPromotions(_discountDetail);
                Populate_Property_PropertyGroup();
                PopulateRevenueCenters(DiscountID);
                PopulateCriteriaFeilds(DiscountID);
            }

        }

        /// <summary>
        /// Populates the criteria feilds.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        private void PopulateCriteriaFeilds(long DiscountID)
        {
            uc_GroupSearchView.ResetGroupSearch();
            uc_GroupSearchView.StartDate = txtStartDate.Text;
            uc_GroupSearchView.EndDate = txtEndDate.Text;
            uc_GroupSearchView.IncludeExpiredGroups = false;
            uc_GroupSearchView.GroupMasterIds = new List<int>();
            uc_GroupSearchView.SelectedGroups = new List<GroupModel>();
            uc_GroupSearchView.IsLandingPage = false;
            LoggingManager.WriteDebug($"PopulateCriteriaFeilds :: DiscountDetails :: Refreshing Grid view {txtStartDate.Text} {txtEndDate.Text}");
            uc_GroupSearchView.btnSearchResult_Click(null, null);
            DiscountManager mgr = new DiscountManager();
            DataTable dt = mgr.GetDiscountCriteriaByDiscountID(DiscountID);
            LoggingManager.WriteDebug($"PopulateCriteriaFeilds :: DiscountDetails :: Discount criteria fetched");
            ct = (from DataRow row in dt.Rows

                  select new Criteria
                  {
                      CriteriaID = Convert.ToInt32(row["CriteriaID"].ToString()),
                      CriteriaType = row["CriteriaType"].ToString(),
                      CriteriaValue = row["CriteriaValue"].ToString(),
                      GroupMasterIDs= row["GroupMasterIDs"].ToString()
                  }).ToList();
            Repeater1.DataSource = ToDataTable(ct);
            Repeater1.DataBind();

            ViewState["ControlVal"] = ct;
            LoggingManager.WriteDebug($"PopulateCriteriaFeilds :: DiscountDetails :: Going for repeater bind");
        }

        /// <summary>
        /// Populates the revenue centers.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        private void PopulateRevenueCenters(long DiscountID)
        {
            LoadRevenuCenterInformation(DiscountID);
        }

        /// <summary>
        /// Sets the discount promotions.
        /// </summary>
        /// <param name="discountDetail">The discount detail.</param>
        private void SetDiscountPromotions(DiscountPromotion discountDetail)
        {
            hdnDiscountTypeID.Value = Convert.ToString(discountDetail.DiscountTypeID);
            txtDiscountName.Text = discountDetail.Name;
            txtDiscountDiscription.Text = discountDetail.Description;
            txtStartDate.Text = discountDetail.StartDate.HasValue ? discountDetail.StartDate.Value.ToString("MM/dd/yyyy") : string.Empty;
            txtStarttime.Text = discountDetail.StartDate.HasValue ? discountDetail.StartDate.Value.ToString("HH:mm") : string.Empty;
            txtEndDate.Text = discountDetail.EndDate.HasValue ? discountDetail.EndDate.Value.ToString("MM/dd/yyyy") : string.Empty;
            txtEndTime.Text = discountDetail.EndDate.HasValue ? discountDetail.EndDate.Value.ToString("HH:mm") : string.Empty;
            txtFlatAmount.Text = Convert.ToString(Math.Round(discountDetail.Amount, 2));
            txtPercentage.Text = Convert.ToString(Math.Round(discountDetail.Percentage, 2));
            txtDiscountRanking.Text = Convert.ToString(discountDetail.SortOrder);
            chkActive.Checked = discountDetail.IsActive;

            if (discountDetail.DailyUsage.ToString() != null && discountDetail.DailyUsage != 0)
            {
                txtNumberofUses.Enabled = true;
                txtNumberofUses.ReadOnly = false;
                ddlUsage.Enabled = true;
                txtNumberofUses.Text = discountDetail.DailyUsage.ToString();
                ddlUsage.SelectedIndex = ddlUsage.Items.IndexOf(ddlUsage.Items.FindByText("Day"));
                chkNumberofUses.Checked = true;
                chkNumberofUses_CheckedChanged(null, null);
            }
            else if (discountDetail.WeeklyUsage.ToString() != null && discountDetail.WeeklyUsage != 0)
            {
                txtNumberofUses.Enabled = true;
                txtNumberofUses.ReadOnly = false;
                ddlUsage.Enabled = true;
                txtNumberofUses.Text = discountDetail.WeeklyUsage.ToString();
                chkNumberofUses.Checked = true;
                chkNumberofUses_CheckedChanged(null, null);
                ddlUsage.SelectedIndex = ddlUsage.Items.IndexOf(ddlUsage.Items.FindByText("Week"));
            }
            else if (discountDetail.MaximumUsage.ToString() != null && discountDetail.MaximumUsage != 0)
            {
                txtNumberofUses.Enabled = true;
                txtNumberofUses.ReadOnly = false;
                ddlUsage.Enabled = true;
                txtNumberofUses.Text = discountDetail.MaximumUsage.ToString();
                ddlUsage.SelectedIndex = ddlUsage.Items.IndexOf(ddlUsage.Items.FindByText("Over All"));
                chkNumberofUses.Checked = true;
                chkNumberofUses_CheckedChanged(null, null);
            }
            if (!string.IsNullOrEmpty(Convert.ToString(discountDetail.DailyMaximum)))
            {
                if (discountDetail.DailyMaximum > 0)
                {
                    txtDailyMaximumAmount.Enabled = true;
                    txtDailyMaximumAmount.ReadOnly = false;
                    txtDailyMaximumAmount.Text = Convert.ToString(Math.Round(discountDetail.DailyMaximum, 2));
                    chkDailyMaximumAmount.Checked = true;
                    chkDailyMaximumAmount_CheckedChanged(null, null);
                }
                else
                {
                    chkDailyMaximumAmount.Checked = false;
                    chkDailyMaximumAmount_CheckedChanged(null, null);
                }
            }

            chkMon.Checked = discountDetail.IsActiveMonday;
            chkTue.Checked = discountDetail.IsActiveTuesday;
            chkWed.Checked = discountDetail.IsActiveWednesday;
            chkThu.Checked = discountDetail.IsActiveThursday;
            chkFri.Checked = discountDetail.IsActiveFriday;
            chkSat.Checked = discountDetail.IsActiveSaturday;
            chkSun.Checked = discountDetail.IsActiveSunday;

            if (discountDetail.IsActiveMonday == true
                && discountDetail.IsActiveTuesday == true
                && discountDetail.IsActiveWednesday == true
                && discountDetail.IsActiveThursday == true
                && discountDetail.IsActiveFriday == true
                && discountDetail.IsActiveSaturday == true
                && discountDetail.IsActiveSunday == true)
            {
                ckhDaysOfWeek.Checked = false;
                ckhDaysOfWeek_CheckedChanged(null, null);
            }
            else
            {
                ckhDaysOfWeek.Checked = true;
                ckhDaysOfWeek_CheckedChanged(null, null);
            }
        }

        /// <summary>
        /// Resets the controls.
        /// </summary>
        /// <param name="IsSet">if set to <c>true</c> [is set].</param>
        private void ResetControls(bool IsSet)
        {
            hdnDiscountTypeID.Value = string.Empty;
            lstDiscountIncluded.Enabled = IsSet;
            lstDiscountExcluded.Enabled = IsSet;
            btnAddAll.Enabled = IsSet;
            btnAddOne.Enabled = IsSet;
            btnRemoveAll.Enabled = IsSet;
            btnRemoveOne.Enabled = IsSet;
            txtDiscountName.Enabled = IsSet;
            txtDiscountDiscription.Enabled = IsSet;
            txtFlatAmount.Enabled = IsSet;
            txtPercentage.Enabled = IsSet;
            txtDiscountRanking.Enabled = IsSet;
            txtStartDate.Enabled = IsSet;
            txtEndDate.Enabled = IsSet;
            txtStarttime.Enabled = IsSet;
            txtEndTime.Enabled = IsSet;
            btnAddDiscountCriteria.Enabled = IsSet;
        }

        /// <summary>
        /// Resets the controls.
        /// </summary>
        private void ResetControls()
        {
            lblError.Text = string.Empty;
            lblError.Visible = false;
            hdnDiscountTypeID.Value = string.Empty;
            BindUsageCombo();
            ddlUsage.SelectedIndex = 0;
            txtDiscountName.Text = string.Empty;
            txtDiscountDiscription.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtStarttime.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtEndTime.Text = string.Empty;
            txtFlatAmount.Text = string.Empty;
            txtPercentage.Text = string.Empty;
            txtDiscountRanking.Text = string.Empty;
            txtNumberofUses.Text = string.Empty;
            txtDailyMaximumAmount.Text = string.Empty;
            chkNumberofUses.Checked = false;
            ckhDaysOfWeek.Checked = false;
            chkDailyMaximumAmount.Checked = false;
            chkActive.Checked = true;
            chkMon.Checked = true;
            chkTue.Checked = true;
            chkWed.Checked = true;
            chkThu.Checked = true;
            chkFri.Checked = true;
            chkSat.Checked = true;
            chkSun.Checked = true;
            lstDiscountExcluded.Items.Clear();
            lstDiscountIncluded.Items.Clear();
            txtExcludedTerminal.Text = string.Empty;
            txtIncludedRevenueCenter.Text = string.Empty;
            txtFilter.Text = string.Empty;
            txtIncludedFilter.Text = string.Empty;
            txtExcludedFilter.Text = string.Empty;
            chkNumberofUses_CheckedChanged(null, null);
            ckhDaysOfWeek_CheckedChanged(null, null);
            chkDailyMaximumAmount_CheckedChanged(null, null);
            DataTable dt = new DataTable();
            Repeater1.DataSource = dt;
            Repeater1.DataBind();
        }


        /// <summary>
        /// Binds the usage combo.
        /// </summary>
        private void BindUsageCombo()
        {
            List<DailyUsage> _dailyUsageSource = new List<DailyUsage>();
            _dailyUsageSource.Add(new DailyUsage() { ID = 0, Value = "Select One" });
            _dailyUsageSource.Add(new DailyUsage() { ID = 1, Value = "Day" });
            _dailyUsageSource.Add(new DailyUsage() { ID = 2, Value = "Week" });
            _dailyUsageSource.Add(new DailyUsage() { ID = 3, Value = "Over All" });

            ddlUsage.DataSource = _dailyUsageSource;
            ddlUsage.DataTextField = "Value";
            ddlUsage.DataValueField = "ID";
            ddlUsage.DataBind();


        }

        /// <summary>
        /// Loads the location information.
        /// </summary>
        private void LoadLocationInformation()
        {
            DiscountManager mgr = new DiscountManager();
            List<Property> notIncludedEvents = mgr.GetAllDiscountLocations(null);
            List<PropertyToList> notIncludedProperties = notIncludedEvents.Select(x => new PropertyToList
            {
                PropertyID = x.IsPropertyGroup ? x.PropertyId + "#PG" : x.PropertyId + "#PP",
                PropertyName = x.PropertyName
            }).ToList();
            List<PropertyToList> includedEvents = new List<PropertyToList>();
            BindDiscountLocationListBox(includedEvents, notIncludedProperties);
        }

        /// <summary>
        /// Loads the revenu center information.
        /// </summary>
        /// <param name="DiscountID">The discount identifier.</param>
        private void LoadRevenuCenterInformation(long? DiscountID)
        {
            DiscountManager mgr = new DiscountManager();
            long tmpLong = 0, PropertyId = 0;
            string prop = string.Empty, PropertyIDs = string.Empty;
            for (int i = 0; i < lstDiscountIncluded.Items.Count; i++)
            {
                prop = lstDiscountIncluded.Items[i].Value.ToString();
                PropertyId = long.TryParse(prop.Substring(0, prop.IndexOf('#')), out tmpLong) ? tmpLong : 0;
                PropertyIDs += PropertyId + ",";
            }
            List<TerminalGroup> notIncludedRevenueCenters = TerminalDiscountManager.GetTerminalGroupsByPropertyIDs(PropertyIDs);
            List<TerminalGroup> includedRevenueCenters = new List<TerminalGroup>();
            if (string.IsNullOrEmpty(Convert.ToString(DiscountID)))
            {
                includedRevenueCenters = new List<TerminalGroup>();
            }
            else
            {
                long propertyID = ddlPropertyList.SelectedValue == null ? 0 : Convert.ToInt64(ddlPropertyList.SelectedValue);
                var TerminalGroup = TerminalDiscountManager.GetTerminalDiscountGroupsByID(propertyID, (long)DiscountID);

                includedRevenueCenters = TerminalGroup.Select(x => new TerminalGroup() { TerminalGroupID = x.TerminalGroupID, GroupName = x.GroupName }).ToList();
            }
            if (includedRevenueCenters.Count > 0)
            {
                chkRevenueCentreGroupMapping.Checked = true;
                chkRevenueCentreGroupMapping_CheckedChanged(null, null);
                notIncludedRevenueCenters.RemoveAll(x => includedRevenueCenters.Exists(y => y.TerminalGroupID == x.TerminalGroupID
                                                      && y.GroupName == x.GroupName));
            }
            else
            {
                chkRevenueCentreGroupMapping.Checked = false;
                chkRevenueCentreGroupMapping_CheckedChanged(null, null);
            }
            BindDiscountRevenueCenterListBox(includedRevenueCenters, notIncludedRevenueCenters);
        }

        /// <summary>
        /// Binds the discount location ListBox.
        /// </summary>
        /// <param name="includedEvents">The included events.</param>
        /// <param name="notIncludedEvents">The not included events.</param>
        private void BindDiscountLocationListBox(List<PropertyToList> includedEvents, List<PropertyToList> notIncludedEvents)
        {
            //Binding included Properties to listbox
            lstDiscountIncluded.DataSource = includedEvents;
            lstDiscountIncluded.DataTextField = "PropertyName";
            lstDiscountIncluded.DataValueField = "PropertyID";
            lstDiscountIncluded.DataBind();

            //Binding not included Properties to list box
            lstDiscountExcluded.DataSource = notIncludedEvents;
            lstDiscountExcluded.DataTextField = "PropertyName";
            lstDiscountExcluded.DataValueField = "PropertyID";
            lstDiscountExcluded.DataBind();
        }

        /// <summary>
        /// Binds the discount revenue center ListBox.
        /// </summary>
        /// <param name="includedEvents">The included events.</param>
        /// <param name="notIncludedEvents">The not included events.</param>
        private void BindDiscountRevenueCenterListBox(List<TerminalGroup> includedEvents, List<TerminalGroup> notIncludedEvents)
        {
            //Binding included Properties to listbox
            lstIncludeRevenueCenter.DataSource = includedEvents;
            lstIncludeRevenueCenter.DataTextField = "GroupName";
            lstIncludeRevenueCenter.DataValueField = "TerminalGroupID";
            lstIncludeRevenueCenter.DataBind();

            //Binding not included Properties to list box
            lstExcludeRevenueCenter.DataSource = notIncludedEvents;
            lstExcludeRevenueCenter.DataTextField = "GroupName";
            lstExcludeRevenueCenter.DataValueField = "TerminalGroupID";
            lstExcludeRevenueCenter.DataBind();
        }
        /// <summary>
        /// Validates this instance.
        /// </summary>
        /// <returns></returns>
        private new bool Validate()
        {
            if (FormValidator.IsRequired(txtDiscountName, lblError, "Discount Name")) return false;
            if (FormValidator.IsRequired(txtStartDate, lblError, "Start Date")) return false;
            if (FormValidator.IsRequired(txtEndDate, lblError, "End Date")) return false;
            if (FormValidator.IsValidDateTime(txtStartDate.Text, lblError, "Start Date")) return false;
            if (FormValidator.IsValidDateTime(txtEndDate.Text, lblError, "End Date")) return false;
            if (!FormValidator.ValidToFromDateValidate(txtEndDate.Text, txtStartDate.Text, lblError, "End Date")) return false;
            return true;
        }

        /// <summary>
        /// Saves the discount details.
        /// </summary>
        private void SaveDiscountDetails()
        {
            if (!Validate())
            {
                lblError.Visible = true;
                lblError.ForeColor = System.Drawing.Color.Red;
                ResetControls(true);
                return;
            }
            if (chkNumberofUses.Checked)
            {
                if (FormValidator.IsRequired(txtNumberofUses, lblError, "Number of Uses"))
                {
                    lblError.Visible = true;
                    return;
                }
                if (FormValidator.IsDropdownSelectedItemText(ddlUsage, lblError, "Per User"))
                {
                    lblError.Visible = true;
                    return;
                }
            }
            if (chkDailyMaximumAmount.Checked)
            {
                if (FormValidator.IsRequired(txtDailyMaximumAmount, lblError, "Daily Maximum Amount"))
                {
                    lblError.Visible = true;
                    return;
                }
            }
            if (ckhDaysOfWeek.Checked)
            {
                if ((chkMon.Checked == false) && (chkTue.Checked == false) && (chkWed.Checked == false) && (chkThu.Checked == false) && (chkFri.Checked == false) && (chkSat.Checked == false) && (chkSun.Checked == false))
                {
                    lblError.Visible = true;
                    lblError.Text = "Day(s) of Week Is Required";
                    return;
                }
            }
            if (chkRevenueCentreGroupMapping.Checked)
            {
                if (lstIncludeRevenueCenter.Items.Count == 0)
                {
                    lblError.Visible = true;
                    lblError.Text = "Revenue Center Group Is Required";
                    return;
                }
            }
            DiscountPromotion _discountPromotion = new DiscountPromotion();
            _discountPromotion.DiscountCriteriaValues = new List<DiscountCriteriaInfo>();
            DiscountManager mgr = new DiscountManager();

            foreach (RepeaterItem ri in Repeater1.Items)
            {
                Label CriteriaID = (Label)ri.FindControl("CriteriaID");
                TextBox CriteriaText = (TextBox)ri.FindControl("CriteriaValue");
                DropDownList CriteriaCmb = (DropDownList)ri.FindControl("cboCriteria");
                Label CriteriaType = (Label)ri.FindControl("CriteriaType");
                TextBox TxtGroups = (TextBox)ri.FindControl("txtGroups");
                Label groupMasterIDs = (Label)ri.FindControl("GroupMasterIDs");
                string selectedCriteriaText = string.Empty;
                string selectedCriteriaCombo = string.Empty;

                if (!string.IsNullOrEmpty(CriteriaCmb.SelectedValue))
                {
                    selectedCriteriaCombo = Convert.ToString(CriteriaCmb.SelectedValue);

                }

                if (!string.IsNullOrEmpty(CriteriaText.Text))
                {
                    selectedCriteriaText = Convert.ToString(CriteriaText.Text);
                }
                if (!CriteriaType.Text.Equals("Group (equal to)", StringComparison.InvariantCultureIgnoreCase))
                {
                    _discountPromotion.DiscountCriteriaValues.Add(new DiscountCriteriaInfo()
                    {
                        CriteriaID = Convert.ToInt64(CriteriaID.Text.ToString()),
                        CriteriaValue = string.IsNullOrEmpty(selectedCriteriaCombo) ? selectedCriteriaText : selectedCriteriaCombo,
                        CriteriaType = CriteriaType.Text
                    });
                }
                else
                {
                    if (string.IsNullOrEmpty(groupMasterIDs.Text) && !string.IsNullOrEmpty(CriteriaID.Text))
                    {
                        if (lstDiscounts != null && !string.IsNullOrEmpty(lstDiscounts.SelectedValue))
                        {
                            new DiscountManager().DeleteCriteriaValue(Convert.ToInt64(CriteriaID.Text), Convert.ToInt64(lstDiscounts.SelectedValue), _objGetSessionInfo.LoginName);
                        }
                    }
                    else
                    {
                        string criteriaValue = (string.Join(", ", uc_GroupSearchView.Groups.Where(x => x.Active).Select(x => x.GroupMasterID)));
                        _discountPromotion.DiscountCriteriaValues.Add(new DiscountCriteriaInfo()
                        {
                            CriteriaID = Convert.ToInt64(CriteriaID.Text.ToString()),
                            CriteriaValue = string.IsNullOrEmpty(criteriaValue) ? TxtGroups.Text : criteriaValue,
                            CriteriaType = CriteriaType.Text
                        });
                    }
                }
            }

            // temp varaibles used while converting values to int/long/decimal
            long tmpLong = 0;
            decimal tmpDecimal = 0;
            int tmpInt = 0;

            _discountPromotion.Name = txtDiscountName.Text;
            _discountPromotion.IsActive = chkActive.Checked;
            _discountPromotion.Description = txtDiscountDiscription.Text;

            string startDate = txtStartDate.Text;
            string startTime = txtStarttime.Text;
            _discountPromotion.StartDate = DateTime.Parse(startDate + ' ' + startTime, CultureInfo.InvariantCulture, DateTimeStyles.None);

            string endDate = txtEndDate.Text;
            string endTime = txtEndTime.Text;
            _discountPromotion.EndDate = DateTime.Parse(endDate + ' ' + endTime, CultureInfo.InvariantCulture, DateTimeStyles.None);

            if (!string.IsNullOrEmpty(txtFlatAmount.Text))
                _discountPromotion.Amount = decimal.TryParse(txtFlatAmount.Text, out tmpDecimal) ? tmpDecimal : 0;
            else
                _discountPromotion.Amount = 0;
            if (!string.IsNullOrEmpty(txtPercentage.Text))
                _discountPromotion.Percentage = decimal.TryParse(txtPercentage.Text, out tmpDecimal) ? tmpDecimal : 0;
            else
                _discountPromotion.Percentage = 0;

            if (!string.IsNullOrEmpty(txtDiscountRanking.Text))
                _discountPromotion.SortOrder = int.TryParse(txtDiscountRanking.Text, out tmpInt) ? tmpInt : 0;
            else
                _discountPromotion.SortOrder = 0;
            string propertyIds = string.Empty;

            if (lstDiscountIncluded.Items.Count > 0)
            {
                List<string> selectedEvents = (from ListItem events in lstDiscountIncluded.Items
                                               select events.Value).ToList();

                _discountPromotion.AssociatedProperties = selectedEvents.Select(x => new Property()
                {
                    PropertyId = long.TryParse(x.Substring(0, x.IndexOf('#')), out tmpLong) ? tmpLong : 0,
                    IsPropertyGroup = (x.Substring(x.IndexOf('#') + 1) == "PG" ? true : false)
                }).ToList();

                propertyIds = string.Join(",", selectedEvents);
            }


            #region Limitations
            if (chkNumberofUses.Checked)
            {
                var UsageType = ddlUsage.SelectedItem.Text;
                switch (UsageType)
                {
                    case "Day":
                        _discountPromotion.DailyUsage = long.TryParse(txtNumberofUses.Text, out tmpLong) ? tmpLong : 0;
                        break;
                    case "Week":
                        _discountPromotion.WeeklyUsage = long.TryParse(txtNumberofUses.Text, out tmpLong) ? tmpLong : 0;
                        break;
                    case "Over All":
                        _discountPromotion.MaximumUsage = long.TryParse(txtNumberofUses.Text, out tmpLong) ? tmpLong : 0;
                        break;
                }

                // _discountPromotion.DailyUsage = long.TryParse(txtNumberofUses.Text, out tmpLong) ? tmpLong : 0;
            }
            if (chkDailyMaximumAmount.Checked)
            {
                _discountPromotion.DailyMaximum = Decimal.TryParse(txtDailyMaximumAmount.Text, out tmpDecimal) ? tmpDecimal : 0;
            }

            if (!ckhDaysOfWeek.Checked)
            {
                _discountPromotion.IsActiveMonday = true;
                _discountPromotion.IsActiveTuesday = true;
                _discountPromotion.IsActiveWednesday = true;
                _discountPromotion.IsActiveThursday = true;
                _discountPromotion.IsActiveFriday = true;
                _discountPromotion.IsActiveSaturday = true;
                _discountPromotion.IsActiveSunday = true;
            }
            else
            {
                _discountPromotion.IsActiveMonday = chkMon.Checked;
                _discountPromotion.IsActiveTuesday = chkTue.Checked;
                _discountPromotion.IsActiveWednesday = chkWed.Checked;
                _discountPromotion.IsActiveThursday = chkThu.Checked;
                _discountPromotion.IsActiveFriday = chkFri.Checked;
                _discountPromotion.IsActiveSaturday = chkSat.Checked;
                _discountPromotion.IsActiveSunday = chkSun.Checked;
            }
            #endregion Limitations


            if (lstIncludeRevenueCenter.Items.Count > 0)
            {
                List<string> selectedRevenueCentres = (from ListItem events in lstIncludeRevenueCenter.Items
                                                       select events.Value).ToList();
                _discountPromotion.RevenueCentre = string.Join(",", selectedRevenueCentres);
            }

            long response; long discountId=0;
            if (!string.IsNullOrEmpty(Convert.ToString(lstDiscounts.SelectedValue)))
            {
                _discountPromotion.DiscountID = long.TryParse(lstDiscounts.SelectedValue, out tmpLong) ? tmpLong : 0;
            }
            if (_discountPromotion.DiscountID != 0)
            {
                _discountPromotion.DiscountTypeID = long.TryParse(hdnDiscountTypeID.Value, out tmpLong) ? tmpLong : 0;
                _discountPromotion.UpdatedBy = _objGetSessionInfo.LoginName;
                _discountPromotion.UpdatedDate = DateTime.Now;
                response = mgr.UpdateDiscountPromotion(_discountPromotion);
                discountId = _discountPromotion.DiscountID;
            }
            else
            {
                _discountPromotion.CreatedBy = _objGetSessionInfo.LoginName;
                _discountPromotion.CreatedDate = DateTime.Now;
                response = discountId = mgr.CreateDiscountPromotion(_discountPromotion);
            }
            if(response > 0)
            {
                foreach (var criteria in _discountPromotion.DiscountCriteriaValues)
                {
                    if (criteria.CriteriaType.Equals("Group (equal to)", StringComparison.InvariantCultureIgnoreCase))
                    {
                        var groupMasterIDs = uc_GroupSearchView.Groups.Where(x => x.Active)?.Select(x => x.GroupMasterID).ToList();
                        if (groupMasterIDs == null)
                            groupMasterIDs = new List<int> { 0 };
                        CreateUpdateGroupDiscountCriteria(discountId, groupMasterIDs);
                    }
                    else
                    {
                        mgr.CreateUpdateDiscountCriteria(criteria, discountId, _discountPromotion.CreatedBy);
                    }
                }
            }

            RefreshListView();
            ResetControls(false);
            lblError.Visible = true;
            if (response > 0)
            {
                lblError.Text = Localize("SAVED_SUCCESSFULLY");
                lblError.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblError.Text = Localize("ERROR_OCCURED");
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }

        private int CreateUpdateGroupDiscountCriteria(long discountId,List<int> groupMasterIds)
        {
            int result = 1;
            try
            {
                List<GroupMasterBenefits> masterBenefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                var benfitID = masterBenefits?.FirstOrDefault(x => x.BenefitName.Equals("Discounts", StringComparison.InvariantCultureIgnoreCase))?.BenefitID;
                if (benfitID != null)
                {
                    GroupOptionBenefitRequest groupOptionBenefitRequest = new GroupOptionBenefitRequest();
                    groupOptionBenefitRequest.BenefitDateTime = DateTime.Now;
                    groupOptionBenefitRequest.GroupBenefits = new List<GroupBenefit>() { new GroupBenefit()
                            {
                                BenefitID = benfitID.Value,
                                OtherBenefitTypeID = discountId
                            }};
                    groupOptionBenefitRequest.GroupMasterIDs = groupMasterIds;
                    groupOptionBenefitRequest.IsMultiGroupAllowed = true;
                    var res = ApiHelper.RestApiAccess.AddGroupOptionBenefits(groupOptionBenefitRequest);
                }
            }
            catch (Exception ex)
            {
                result = -1;
                ErrorLoggerDAL.ErrorLog("CreateUpdateGroupDiscountCriteria", "DiscountDetails.aspx.cs", ex.Message);
            }
            return result;
        }


        #region Initial Page Load Methods
        /// <summary>
        /// Binds the property.
        /// </summary>
        private void BindProperty()
        {
            ddlPropertyList.Items.Clear();
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> properties = TerminalDiscountManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = properties.Where(x => userProps.Contains(x.ID.ToString())).ToList();
            result.Insert(0, new LookupInfo() { ID = 0, Name = "All" });
            ddlPropertyList.DataSource = result;
            ddlPropertyList.DataTextField = "Name";
            ddlPropertyList.DataValueField = "ID";
            ddlPropertyList.DataBind();
        }


        /// <summary>
        /// ListBoxes to list discount.
        /// </summary>
        /// <param name="lstBox">The LST box.</param>
        /// <param name="lstOutput">The LST output.</param>
        private void ListBoxToListDiscount(ListBox lstBox, out List<TerminalGroup> lstOutput)
        {
            lstOutput = new List<TerminalGroup>();
            if (lstBox.Items.Count > 0)
            {
                foreach (ListItem item in lstBox.Items)
                {
                    long TerminalID = 0;
                    TerminalID = long.TryParse(item.Value, out TerminalID) ? TerminalID : 0;

                    TerminalGroup discount = new TerminalGroup();
                    discount.TerminalGroupID = TerminalID;
                    discount.GroupName = item.Text;
                    lstOutput.Add(discount);
                }
            }
        }
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlProperty control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            long propertyID = 0;
            propertyID = long.TryParse(ddlPropertyList.SelectedValue, out propertyID) ? propertyID : 0;
            ddlStatus_SelectedIndexChanged(null, null);
        }
        /// <summary>
        /// Binds the active discounts.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        private void BindActiveDiscounts(long? propertyId = null)
        {
            List<LookupInfo> Discounts = new List<LookupInfo>();
            if (propertyId != 0)
                Discounts = TerminalDiscountManager.GetActiveDiscountsByPropertyId(propertyId);
            else
                Discounts = TerminalDiscountManager.GetAllActiveDiscounts();
            lstDiscounts.DataSource = Discounts;
            lstDiscounts.DataTextField = "Name";
            lstDiscounts.DataValueField = "ID";
            lstDiscounts.DataBind();
        }

        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the Click event of the btnAddAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            while (lstDiscountIncluded.Items.Count != 0)
            {
                for (int i = 0; i < lstDiscountIncluded.Items.Count; i++)
                {
                    lstDiscountExcluded.Items.Add(lstDiscountIncluded.Items[i]);
                    lstDiscountIncluded.Items.Remove(lstDiscountIncluded.Items[i]);
                    //includedEvents = new List<PropertyToList>();
                }
            }

            #region Remove all the RCG if no peroperty is Selected
            lstIncludeRevenueCenter.Items.Clear();
            lstIncludeRevenueCenter.DataSource = null;
            lstIncludeRevenueCenter.DataBind();
            lstExcludeRevenueCenter.Items.Clear();
            lstExcludeRevenueCenter.DataSource = null;
            lstExcludeRevenueCenter.DataBind();
            #endregion

            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);

        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            long tmpLong = 0, PropertyId = 0;
            string prop = string.Empty, PropertyIDs = string.Empty;
            for (int i = lstDiscountExcluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstDiscountExcluded.Items[i].Selected)
                {
                    lstDiscountIncluded.Items.Add(lstDiscountExcluded.Items[i]);
                    includedEvents.Add(new PropertyToList() { PropertyName = lstDiscountExcluded.Items[i].Text, PropertyID = lstDiscountExcluded.Items[i].Value });
                    lstDiscountIncluded.ClearSelection();
                    lstDiscountExcluded.Items.Remove(lstDiscountExcluded.Items[i]);
                }
            }

            #region RevenueCenterGroups For Selected Property
            for (int i = 0; i < lstDiscountIncluded.Items.Count; i++)
            {
                prop = lstDiscountIncluded.Items[i].Value.ToString();
                PropertyId = long.TryParse(prop.Substring(0, prop.IndexOf('#')), out tmpLong) ? tmpLong : 0;
                PropertyIDs += PropertyId + ",";
            }

            List<TerminalGroup> excludeList = TerminalDiscountManager.GetTerminalGroupsByPropertyIDs(PropertyIDs);
            lstExcludeRevenueCenter.ClearSelection();
            lstExcludeRevenueCenter.DataSource = excludeList;
            lstExcludeRevenueCenter.DataBind();

            ListItemCollection objDiscount = new ListItemCollection();
            foreach (ListItem item in lstIncludeRevenueCenter.Items)
            {
                if (excludeList.Exists(x => x.TerminalGroupID.ToString() == item.Value.ToString()))
                {
                    excludeList.RemoveAll(x => x.TerminalGroupID.ToString() == item.Value.ToString());
                    objDiscount.Add(item);
                }
            }
            lstExcludeRevenueCenter.ClearSelection();
            lstExcludeRevenueCenter.DataSource = excludeList;
            lstExcludeRevenueCenter.DataBind();
            #endregion

            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);

        }

        /// <summary>
        /// Handles the Click event of the btnRemoveAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            while (lstDiscountExcluded.Items.Count != 0)
            {
                for (int i = 0; i < lstDiscountExcluded.Items.Count; i++)
                {
                    lstDiscountIncluded.Items.Add(lstDiscountExcluded.Items[i]);
                    // includedEvents.Add(new PropertyToList() { PropertyName = lstDiscountExcluded.Items[i].Text, PropertyID = lstDiscountExcluded.Items[i].Value });
                    lstDiscountExcluded.Items.Remove(lstDiscountExcluded.Items[i]);
                }
            }

            #region All RCG Displayed In Excluded
            DiscountManager mgr = new DiscountManager();
            List<TerminalGroup> notIncludedRevenueCenters = mgr.GetAlldiscountGroup(null);
            notIncludedRevenueCenters = notIncludedRevenueCenters.Where(x => x.Active == true).ToList();
            lstExcludeRevenueCenter.DataSource = notIncludedRevenueCenters;
            lstExcludeRevenueCenter.DataTextField = "GroupName";
            lstExcludeRevenueCenter.DataValueField = "TerminalGroupID";
            lstExcludeRevenueCenter.DataBind();
            #endregion

            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);

        }
        /// <summary>
        /// Handles the Click event of the btnAddOne control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            string prop = string.Empty, PropertyIDs = string.Empty;
            long PropertyId = 0, tmpLong = 0;

            List<ListItem> deletedItems = new List<ListItem>();
            for (int i = lstDiscountIncluded.Items.Count - 1; i >= 0; i--)
            {
                if (lstDiscountIncluded.Items[i].Selected)
                {
                    ListItem item = lstDiscountIncluded.Items[i];
                    prop = lstDiscountIncluded.Items[i].Value;
                    lstDiscountExcluded.Items.Add(item);
                    lstDiscountExcluded.ClearSelection();
                    lstDiscountIncluded.Items.Remove(item);
                    includedEvents.Remove(includedEvents.Where(a => a.PropertyID == item.Value).FirstOrDefault());

                    PropertyId = long.TryParse(prop.Substring(0, prop.IndexOf('#')), out tmpLong) ? tmpLong : 0;
                    PropertyIDs += PropertyId + ",";
                }
            }

            #region RevenueCenterGroups For Selected Property

            ListItemCollection includeRevenue = new ListItemCollection();
            includeRevenue.AddRange(lstIncludeRevenueCenter.Items.Cast<ListItem>().ToArray());
            ListItemCollection excludeRevenue = new ListItemCollection();
            excludeRevenue.AddRange(lstExcludeRevenueCenter.Items.Cast<ListItem>().ToArray());
            List<TerminalGroup> removedList = TerminalDiscountManager.GetTerminalGroupsByPropertyIDs(PropertyIDs);

            foreach (ListItem item in includeRevenue)
            {
                if (removedList.Exists(x => x.TerminalGroupID.ToString() == item.Value.ToString()))
                {
                    lstIncludeRevenueCenter.Items.Remove(item);
                }
            }

            foreach (ListItem item in excludeRevenue)
            {
                if (removedList.Exists(x => x.TerminalGroupID.ToString() == item.Value.ToString()))
                {
                    lstExcludeRevenueCenter.Items.Remove(item);
                }
            }
            #endregion

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);
        }

        /// <summary>
        /// Handles the Click event of the btnDeleteDiscountCriteria control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDeleteDiscountCriteria_Click(object sender, EventArgs e)
        {
            try
            {
                GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
                if (item != null)
                {
                    Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
                    if (gridRecord != null && gridRecord.DataKey != null && gridRecord.DataKey[0] != null)
                    {
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", "CallPopUp('EDITREWARD');", true);
                    }
                }
                //else
                //{
                //    string Msg = "User is not allowed to add, update and deactivate a Corporate Reward.";
                //    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Corporate Reward", "PumaMessage('" + Msg + "', 'Corporate Reward');", true);
                //}
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEditCorporateReward_Click", "CorporateRewards.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddDiscountCriteria control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddDiscountCriteria_Click(object sender, EventArgs e)
        {
            try
            {
                if (FormValidator.IsRequired(txtStartDate, lblError, "Start Date") ||
                FormValidator.IsRequired(txtEndDate, lblError, "End Date") ||
                FormValidator.IsValidDateTime(txtStartDate.Text, lblError, "Start Date") ||
                FormValidator.IsValidDateTime(txtEndDate.Text, lblError, "End Date"))
                {
                    lblError.Visible = true;
                    return;
                }
                else
                    lblError.Visible = false;
                uc_GroupSearchView.IncludeExpiredGroups = false;
                uc_GroupSearchView.IsLandingPage = false;
                uc_GroupSearchView.btnSearchResult_Click(null, null);
                BindDiscountCriteriaListBox();
                uc_GroupSearchView.ResetGridPageIndex();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchDiscountCriteriaPopUp", "LaunchDiscountCriteriaPopUp('Add Criteria');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddDiscountCriteria_Click", "DiscountDetails.aspx.cs", ex.Message);
            }
        }


        #region RevenueCenter

        /// <summary>
        /// Handles the Click event of the btnAddAllRevenue control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        protected void btnAddAllRevenue_Click(object sender, EventArgs e)
        {
            while (lstIncludeRevenueCenter.Items.Count != 0)
            {
                for (int i = 0; i < lstIncludeRevenueCenter.Items.Count; i++)
                {
                    lstExcludeRevenueCenter.Items.Add(lstIncludeRevenueCenter.Items[i]);
                    lstIncludeRevenueCenter.Items.Remove(lstIncludeRevenueCenter.Items[i]);
                    //includedEvents = new List<PropertyToList>();
                }
            }
            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);
        }
        /// <summary>
        /// Handles the Click event of the btnRemoveOneRevenue control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        protected void btnRemoveOneRevenue_Click(object sender, EventArgs e)
        {
            for (int i = lstExcludeRevenueCenter.Items.Count - 1; i >= 0; i--)
            {
                if (lstExcludeRevenueCenter.Items[i].Selected)
                {
                    lstIncludeRevenueCenter.Items.Add(lstExcludeRevenueCenter.Items[i]);
                    // includedEvents.Add(new PropertyToList() { PropertyName = lstDiscountExcluded.Items[i].Text, PropertyID = lstDiscountExcluded.Items[i].Value });
                    lstIncludeRevenueCenter.ClearSelection();
                    lstExcludeRevenueCenter.Items.Remove(lstExcludeRevenueCenter.Items[i]);
                }
            }

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);

            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }
        /// <summary>
        /// Handles the Click event of the btnRemoveAllRevenue control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        protected void btnRemoveAllRevenue_Click(object sender, EventArgs e)
        {
            while (lstExcludeRevenueCenter.Items.Count != 0)
            {
                for (int i = 0; i < lstExcludeRevenueCenter.Items.Count; i++)
                {
                    lstIncludeRevenueCenter.Items.Add(lstExcludeRevenueCenter.Items[i]);
                    // includedEvents.Add(new PropertyToList() { PropertyName = lstDiscountExcluded.Items[i].Text, PropertyID = lstDiscountExcluded.Items[i].Value });
                    lstExcludeRevenueCenter.Items.Remove(lstExcludeRevenueCenter.Items[i]);
                }
            }

            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);

        }
        /// <summary>
        /// Handles the Click event of the btnAddOneRevenue control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        protected void btnAddOneRevenue_Click(object sender, EventArgs e)
        {
            for (int i = lstIncludeRevenueCenter.Items.Count - 1; i >= 0; i--)
            {
                if (lstIncludeRevenueCenter.Items[i].Selected)
                {
                    ListItem item = lstIncludeRevenueCenter.Items[i];
                    lstExcludeRevenueCenter.Items.Add(item);
                    lstExcludeRevenueCenter.ClearSelection();
                    lstIncludeRevenueCenter.Items.Remove(item);
                    includedEvents.Remove(includedEvents.Where(a => a.PropertyID == item.Value).FirstOrDefault());
                }
            }

            System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);

        }
        #endregion

        #endregion

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                SaveDiscountDetails();
            }

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);

        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstDiscounts.ClearSelection();
            ResetControls();
            ResetControls(false);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstDiscounts control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstDiscounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoggingManager.WriteDebug($"lstDiscounts_SelectedIndexChanged :: DiscountDetails :: SelectedIndex called");
            if (lstDiscounts.SelectedValue != null && lstDiscounts.SelectedValue != "0")
            {
                DisplayDiscounts(Convert.ToInt64(lstDiscounts.SelectedValue));
                ResetControls(true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnDiscountCriteriaCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDiscountCriteriaCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divDiscountCriteriaPopup');", true);
        }

        /// <summary>
        /// Binds the discount criteria ListBox.
        /// </summary>
        private void BindDiscountCriteriaListBox()
        {
            DiscountManager dsManager = new DiscountManager();
            DataTable dt = dsManager.GetDiscountCriteriaList();
            if (dt != null && dt.Rows.Count > 0)
            {
                lstCriteriaType.DataSource = dt;
                lstCriteriaType.DataTextField = "CriteriaName";
                lstCriteriaType.DataValueField = "CriteriaID";
                lstCriteriaType.DataBind();
            }
        }

        ///// <summary>
        ///// The dg source
        ///// </summary>
        //List<Criteria> dgSource = new List<Criteria>();

        /// <summary>
        /// To the data table.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items">The items.</param>
        /// <returns></returns>
        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Defining type of data column gives proper data table 
                var type = (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>) ? Nullable.GetUnderlyingType(prop.PropertyType) : prop.PropertyType);
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name, type);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }

        /// <summary>
        /// Gets the options.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        public DataTable GetOptions(dynamic ID)
        {
            //List<Data> lst = ct.Where(x => x.CriteriaID == ID).SelectMany(m => m.CriteriaCmb).ToList(); //ct.SelectMany(x => x.CriteriaCmb).Where(x=>x.CriteriaID == ID).ToList();

            var mgr = new DiscountManager();
            string criteriatype = (from lstcriteria in ct
                                   where lstcriteria.CriteriaID == Convert.ToInt32(ID)
                                   select lstcriteria.CriteriaType).ToList().FirstOrDefault();
            Dictionary<int, string> temp = mgr.GetListQuery(Convert.ToInt32(ID), criteriatype);
            List<Data> lst = temp.Select(x => new Data() { CriteriaID = x.Key, CriteriaValue = x.Value }).ToList();
            DataTable dt = new DataTable();

            dt = ToDataTable(lst);
            return dt;
        }

        /// <summary>
        /// The ct
        /// </summary>
        List<Criteria> ct = new List<Criteria>();
        /// <summary>
        /// Handles the Click event of the btnDiscountCriteriaSelect control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDiscountCriteriaSelect_Click(object sender, EventArgs e)
        {
            for (int i = 0; i <= lstCriteriaType.Items.Count - 1; i++)
            {

                if (lstCriteriaType.Items[i].Selected)
                {
                    if (lstCriteriaType.Items[i].Text == "Group (equal to)")
                    {
                        if (lstDiscounts.SelectedValue != null && lstDiscounts.SelectedValue != "0")
                        {
                            uc_GroupSearchView.StartDate = txtStartDate.Text;
                            uc_GroupSearchView.EndDate = txtEndDate.Text;
                        }
                        Session["GroupCriteriaListItem"] = new Criteria()
                        {
                            CriteriaID = Convert.ToInt32(lstCriteriaType.Items[i].Value),
                            CriteriaType = Convert.ToString(lstCriteriaType.Items[i].Text)
                        };
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchGroupSearchPopup", "LaunchGroupSearchPopup('Add/Remove Groups');", true);
                    }
                    else
                    {
                        foreach (RepeaterItem ri in Repeater1.Items)
                        {
                            Label CriteriaID = (Label)ri.FindControl("CriteriaID");
                            TextBox CriteriaText = (TextBox)ri.FindControl("CriteriaValue");
                            DropDownList CriteriaCmb = (DropDownList)ri.FindControl("cboCriteria");
                            TextBox TxtGroups = (TextBox)ri.FindControl("txtGroups");

                            if (!CriteriaID.Text.Equals("Group(equal to)", StringComparison.InvariantCultureIgnoreCase))
                            {
                                CriteriaCmb.Visible = true;
                                TxtGroups.Visible = false;

                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divDiscountCriteriaPopup');", true);

                        ct.Add(new Criteria()
                        {
                            CriteriaID = Convert.ToInt32(lstCriteriaType.Items[i].Value),
                            CriteriaType = Convert.ToString(lstCriteriaType.Items[i].Text)
                        });

                        DataTable dt = new DataTable();

                        if (ViewState["ControlVal"] != null)
                        {
                            var oldList = (List<Criteria>)ViewState["ControlVal"];

                            List<Criteria> temp = new List<Criteria>();
                            temp.AddRange(ct.Concat(oldList)
                                        .GroupBy(x => x.CriteriaID)
                                        .Select(x => x.First()));

                            ct.Clear();
                            ct.AddRange(temp);

                        }

                        dt = ToDataTable(ct);

                        Repeater1.DataSource = dt;
                        Repeater1.DataBind();

                        ViewState["ControlVal"] = ct;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Handles the ItemDataBound event of the Repeater1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RepeaterItemEventArgs"/> instance containing the event data.</param>
        protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
            {
                LoggingManager.WriteDebug($"Repeater1_ItemDataBound :: DiscountDetails :: Repeater bind started");
                TextBox TextBox1 = (TextBox)e.Item.FindControl("CriteriaValue");
                DropDownList CheckBox1 = (DropDownList)e.Item.FindControl("cboCriteria");
                TextBox1.Visible = false;

                if (!string.IsNullOrEmpty(TextBox1.Text))
                {
                    CheckBox1.Text = TextBox1.Text; //Items.IndexOf(Convert.ToInt32(TextBox1.Text));
                }

                Label CriteriaType = (Label)e.Item.FindControl("CriteriaType");
                TextBox CriteriaText = (TextBox)e.Item.FindControl("CriteriaValue");
                DropDownList CriteriaCmb = (DropDownList)e.Item.FindControl("cboCriteria");
                TextBox TxtGroups = (TextBox)e.Item.FindControl("txtGroups");
                Label groupMasterIDs = (Label)e.Item.FindControl("GroupMasterIDs");
                if (CriteriaType.Text.Equals("Group (equal to)", StringComparison.InvariantCultureIgnoreCase))
                {
                    CriteriaCmb.Visible = false;
                    uc_GroupSearchView.StartDate = txtStartDate.Text;
                    uc_GroupSearchView.EndDate = txtEndDate.Text;
                    uc_GroupSearchView.IncludeExpiredGroups = false;
                    if (!string.IsNullOrEmpty(CriteriaText.Text) || (uc_GroupSearchView.Groups != null && uc_GroupSearchView.Groups.Count > 0 && uc_GroupSearchView.Groups.Any(x => x.Active == true)))
                    {
                        CriteriaType.Visible = false;
                        TxtGroups.Visible = true;
                        string groups = (string.Join(", ", uc_GroupSearchView.Groups.Where(x => x.Active).Select(x => x.GroupName)));
                        TxtGroups.Text = string.IsNullOrWhiteSpace(groups) ? CriteriaText.Text : groups;
                        TxtGroups.ToolTip = string.IsNullOrWhiteSpace(groups) ? CriteriaText.Text : groups;
                        groupMasterIDs.Text = string.IsNullOrWhiteSpace(groups) ? groupMasterIDs.Text : string.Join(", ", uc_GroupSearchView.Groups.Where(x => x.Active).Select(x => x.GroupMasterID));
                        uc_GroupSearchView.IsLandingPage = false;
                        if (string.IsNullOrWhiteSpace(groups) && !string.IsNullOrWhiteSpace(groupMasterIDs.Text))
                        {
                                string[] groupIDs = groupMasterIDs.Text.Split(',');
                                uc_GroupSearchView.GroupMasterIds = uc_GroupSearchView.Groups.Where(x => groupIDs.Any(y => x.GroupMasterID.ToString() == y)).Select(x => (int)x.GroupMasterID).ToList();
                                LoggingManager.WriteDebug($"Repeater1_ItemDataBound :: DiscountDetails :: Refreshing Groups for #{uc_GroupSearchView.GroupMasterIds?.Count} GroupMasterIDs: {groupMasterIDs.Text}");
                                uc_GroupSearchView.btnSearchResult_Click(null, null);
                        }
                        else
                        {
                            uc_GroupSearchView.GroupMasterIds = uc_GroupSearchView.Groups.Where(x => x.Active).Select(x => (int)x.GroupMasterID).ToList();
                            uc_GroupSearchView.btnSearchResult_Click(null, null);
                        }
                        TxtGroups.Text = TxtGroups.Text.Length > 77 ? TxtGroups.Text.Substring(0, 77) + "..." : TxtGroups.Text;

                    }
                    else
                    {
                        CriteriaType.Visible = false;
                        TxtGroups.Visible = false;   
                    }
                }
                else
                {
                    CriteriaCmb.Visible = true;
                    TxtGroups.Visible = false;
                }
            }
        }

        /// <summary>
        /// Handles the ItemCommand event of the Repeater1 control.
        /// </summary>
        /// <param name="source">The source of the event.</param>
        /// <param name="e">The <see cref="RepeaterCommandEventArgs"/> instance containing the event data.</param>
        protected void Repeater1_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete" && e.CommandArgument.ToString() != "")
            {
                string DiscountCiteriaID = e.CommandArgument.ToString();
                var mgr = new DiscountManager();
                var lstCriteria = (List<Criteria>)ViewState["ControlVal"];
                string criteriaType = lstCriteria.Where(Y => Y.CriteriaID == Convert.ToInt32(DiscountCiteriaID)).FirstOrDefault().CriteriaType;
                if (lstDiscounts != null && !string.IsNullOrEmpty(lstDiscounts.SelectedValue))
                {
                    if (criteriaType.Equals("Group (equal to)", StringComparison.InvariantCultureIgnoreCase))
                    {
                        CreateUpdateGroupDiscountCriteria(Convert.ToInt64(lstDiscounts.SelectedValue), new List<int> { 0 });
                    }
                    else
                        mgr.DeleteCriteriaValue(Convert.ToInt64(DiscountCiteriaID), Convert.ToInt64(lstDiscounts.SelectedValue), _objGetSessionInfo.LoginName);

                    PopulateCriteriaFeilds(Convert.ToInt64(lstDiscounts.SelectedValue));
                }
                else
                {
                    var x = (List<Criteria>)ViewState["ControlVal"];
                    x.RemoveAll(y => y.CriteriaID == Convert.ToInt32(DiscountCiteriaID));
                    DataTable dt = new DataTable();
                    dt = ToDataTable(x);

                    Repeater1.DataSource = dt;
                    Repeater1.DataBind();
                }
                if (criteriaType.Equals("Group (equal to)", StringComparison.InvariantCultureIgnoreCase))
                {
                    uc_GroupSearchView.GroupMasterIds = new List<int>();
                    uc_GroupSearchView.SelectedGroups = null;
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAdddiscountDefinition control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAdddiscountDefinition_Click(object sender, EventArgs e)
        {
            uc_GroupSearchView.Groups = new List<GroupModel>();
            uc_GroupSearchView.GroupMasterIds = new List<int>();
            ViewState["ControlVal"] = null;
            ResetControls();
            ResetControls(true);
            lstDiscounts.SelectedIndex = -1;
            //LoadLocationInformation();
            SetExcluded_Property_ProperyGroupLists();
            lstExcludeRevenueCenter.Items.Clear();
            lstIncludeRevenueCenter.Items.Clear();
            //LoadRevenuCenterInformation(null);
        }

        /// <summary>
        /// Handles the Click event of the imgIncludedFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void imgIncludedFilter_Click(object sender, ImageClickEventArgs e)
        {
            if (lstDiscounts.SelectedValue != null && lstDiscounts.SelectedValue != "0")
            {
                SetIncluded_Property_ProperyGroupLists();
                List<PropertyToList> lstIncludedProperty;
                PropertyGroupListBoxToList(lstDiscountIncluded, out lstIncludedProperty);
                lstIncludedProperty = lstIncludedProperty.FindAll(x => x.PropertyName.ToLower().Contains(txtIncludedFilter.Text.ToLower()));

                lstDiscountIncluded.Items.Clear();
                lstDiscountIncluded.DataSource = lstIncludedProperty;
                lstDiscountIncluded.DataBind();

            }
        }

        /// <summary>
        /// Handles the Click event of the imgExcludedFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void imgExcludedFilter_Click(object sender, ImageClickEventArgs e)
        {
            if (lstDiscounts.SelectedValue != null && lstDiscounts.SelectedValue != "0")
            {
                SetExcluded_Property_ProperyGroupLists();
                List<PropertyToList> lstNotIncludedProperty;
                PropertyGroupListBoxToList(lstDiscountExcluded, out lstNotIncludedProperty);
                List<PropertyToList> lstIncludedProperty;
                PropertyGroupListBoxToList(lstDiscountIncluded, out lstIncludedProperty);
                lstNotIncludedProperty.RemoveAll(x => lstIncludedProperty.Exists(y => (x.PropertyID == y.PropertyID && x.PropertyName == y.PropertyName)));
                lstNotIncludedProperty = lstNotIncludedProperty.FindAll(x => x.PropertyName.ToLower().Contains(txtExcludedFilter.Text.ToLower()));

                lstDiscountExcluded.Items.Clear();
                lstDiscountExcluded.DataSource = lstNotIncludedProperty;
                lstDiscountExcluded.DataBind();

            }

        }
        #region Private Methods
        /// <summary>
        /// Properties the group ListBox to list.
        /// </summary>
        /// <param name="lstBox">The LST box.</param>
        /// <param name="lstProperty">The LST property.</param>
        private void PropertyGroupListBoxToList(ListBox lstBox, out List<PropertyToList> lstProperty)
        {
            lstProperty = new List<PropertyToList>();
            if (lstBox.Items.Count > 0)
            {
                foreach (ListItem lstBoxItem in lstBox.Items)
                {
                    PropertyToList propertyGroup = new PropertyToList();
                    propertyGroup.PropertyID = lstBoxItem.Value.ToString();
                    propertyGroup.PropertyName = lstBoxItem.Text;
                    lstProperty.Add(propertyGroup);
                }
            }
        }

        /// <summary>
        /// Sets the included property propery group lists.
        /// </summary>
        private void SetIncluded_Property_ProperyGroupLists()
        {
            long DiscountID;
            DiscountID = long.TryParse(lstDiscounts.SelectedValue, out DiscountID) ? DiscountID : 0;
            DiscountManager mgr = new DiscountManager();
            List<Property> IncludedEvents = mgr.GetDiscountPropertyMapping(DiscountID);
            List<PropertyToList> includedEvents = IncludedEvents.Select(x => new PropertyToList
            {
                PropertyID = x.IsPropertyGroup ? x.PropertyId + "#PG" : x.PropertyId + "#PP",
                PropertyName = x.PropertyName
            }).ToList();


            Session["IncludedProperties"] = includedEvents;

            //Binding included Properties to listbox
            lstDiscountIncluded.DataSource = includedEvents;
            lstDiscountIncluded.DataTextField = "PropertyName";
            lstDiscountIncluded.DataValueField = "PropertyID";
            lstDiscountIncluded.DataBind();
        }
        /// <summary>
        /// Sets the excluded property propery group lists.
        /// </summary>
        private void SetExcluded_Property_ProperyGroupLists()
        {
            DiscountManager mgr = new DiscountManager();
            List<Property> notIncludedEvents = mgr.GetAllDiscountLocations();

            List<PropertyToList> notIncludedProperties = notIncludedEvents.Select(x => new PropertyToList
            {
                PropertyID = x.IsPropertyGroup ? x.PropertyId + "#PG" : x.PropertyId + "#PP",
                PropertyName = x.PropertyName
            }).ToList();
            Session["NotIncludedProperties"] = notIncludedProperties;

            //Binding not included Properties to list box
            lstDiscountExcluded.DataSource = notIncludedProperties;
            lstDiscountExcluded.DataTextField = "PropertyName";
            lstDiscountExcluded.DataValueField = "PropertyID";
            lstDiscountExcluded.DataBind();
        }
        /// <summary>
        /// Populates the property property group.
        /// </summary>
        private void Populate_Property_PropertyGroup()
        {
            SetIncluded_Property_ProperyGroupLists();
            SetExcluded_Property_ProperyGroupLists();

            List<PropertyToList> includedProperties;
            List<PropertyToList> excludedProperties;
            PropertyGroupListBoxToList(lstDiscountIncluded, out includedProperties);
            PropertyGroupListBoxToList(lstDiscountExcluded, out excludedProperties);
            excludedProperties.RemoveAll(x => includedProperties.Exists(y => (x.PropertyID == y.PropertyID && x.PropertyName == y.PropertyName)));

            //Binding not included Properties to list box
            lstDiscountExcluded.DataSource = excludedProperties;
            lstDiscountExcluded.DataTextField = "PropertyName";
            lstDiscountExcluded.DataValueField = "PropertyID";
            lstDiscountExcluded.DataBind();

        }

        #endregion

        /// <summary>
        /// Handles the CheckedChanged event of the chkRevenueCentreGroupMapping control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkRevenueCentreGroupMapping_CheckedChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);

            if (_objGroupPermission != null && !_objGroupPermission.REVENUECENTERGROUPDISCMAPEDIT)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "disableRevenueCenter", "disableRevenueCenter();", true);
            }
        }

        /// <summary>
        /// Handles the CheckedChanged event of the chkNumberofUses control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkNumberofUses_CheckedChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);
        }

        /// <summary>
        /// Handles the CheckedChanged event of the chkDailyMaximumAmount control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkDailyMaximumAmount_CheckedChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);
        }

        /// <summary>
        /// Handles the CheckedChanged event of the ckhDaysOfWeek control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ckhDaysOfWeek_CheckedChanged(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "checkRevenueCentreGroupMapping", "checkRevenueCentreGroupMapping();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckNumberofUses", "CheckNumberofUses();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDailyMaximumAmount", "CheckDailyMaximumAmount();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDaysOfWeek", "CheckDaysOfWeek();", true);
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            // PreLoad Data
            ResetControls();
            SetExcluded_Property_ProperyGroupLists();
            LoadRevenuCenterInformation(null);

            if (ddlPropertyList.SelectedValue != null)
            {
                List<LookupInfo> Discounts = new List<LookupInfo>();
                if (ddlPropertyList.SelectedValue != "0")
                {
                    Discounts = TerminalDiscountManager.GetActiveDiscountsByPropertyId(Convert.ToInt64(ddlPropertyList.SelectedValue));
                }
                else
                {
                    Discounts = TerminalDiscountManager.GetAllActiveDiscounts();
                }
                if (ddlStatus.SelectedItem.Text.Equals("Active", StringComparison.InvariantCultureIgnoreCase))
                {
                    Discounts = Discounts.Where(x => x.Active == true).ToList();
                }
                else if (ddlStatus.SelectedItem.Text.Equals("Inactive", StringComparison.InvariantCultureIgnoreCase))
                {
                    Discounts = Discounts.Where(x => x.Active == false).ToList();
                }
                lstDiscounts.DataSource = Discounts;
                lstDiscounts.DataTextField = "Name";
                lstDiscounts.DataValueField = "ID";
                lstDiscounts.DataBind();
            }
        }

        protected void btnAddGroup_Click(object sender, EventArgs e)
        {

        }
        protected void btnSelect_Click(object sender, EventArgs e)
        {
            if(uc_GroupSearchView.SelectedGroups != null && uc_GroupSearchView.SelectedGroups.Count > 0)
            {
                if (uc_GroupSearchView.Groups == null)
                    uc_GroupSearchView.Groups = new List<GroupModel>();

                foreach (GroupModel group in uc_GroupSearchView.SelectedGroups)
                {
                    if(!uc_GroupSearchView.Groups.Any(x=> x.GroupMasterID == group.GroupMasterID))
                    {
                        uc_GroupSearchView.Groups.Add(group);
                    }
                }
            }
            uc_GroupSearchView.ResetGroupSearch();
            if (Session["GroupCriteriaListItem"] != null)
            {
                ct.Add((Criteria)Session["GroupCriteriaListItem"]);

                DataTable dt = new DataTable();

                if (ViewState["ControlVal"] != null)
                {
                    var oldList = (List<Criteria>)ViewState["ControlVal"];

                    List<Criteria> temp = new List<Criteria>();
                    temp.AddRange(ct.Concat(oldList)
                                .GroupBy(x => x.CriteriaID)
                                .Select(x => x.First()));

                    ct.Clear();
                    ct.AddRange(temp);

                }
                Criteria c = ct.Where(x => x.CriteriaType.Equals("Group (equal to)", StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                if (c != null)
                {
                    if (!uc_GroupSearchView.Groups.Any(x => x.Active))
                    {
                        if (lstDiscounts != null && !string.IsNullOrEmpty(lstDiscounts.SelectedValue))
                        {
                            CreateUpdateGroupDiscountCriteria(Convert.ToInt64(lstDiscounts.SelectedValue), new List<int> { 0 });
                        }
                        ct.Remove(c);
                        uc_GroupSearchView.GroupMasterIds = new List<int>();
                    }
                }
                dt = ToDataTable(ct);

                Repeater1.DataSource = dt;
                Repeater1.DataBind();

                ViewState["ControlVal"] = ct;
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divDiscountCriteriaPopup');", true);
        }

        protected void btnCancelGroupPopup_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divGroupSearchPopup');", true);
        }
    }
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    class Criteria
    {
        /// <summary>
        /// Gets or sets the criteria type identifier.
        /// </summary>
        /// <value>
        /// The criteria type identifier.
        /// </value>
        public int CriteriaTypeID { get; set; }
        /// <summary>
        /// Gets or sets the type of the criteria.
        /// </summary>
        /// <value>
        /// The type of the criteria.
        /// </value>
        public string CriteriaType { get; set; }
        /// <summary>
        /// Gets or sets the criteria value.
        /// </summary>
        /// <value>
        /// The criteria value.
        /// </value>
        public string CriteriaValue { get; set; }
        //public List<Data> CriteriaCmb { get; set; }
        /// <summary>
        /// Gets or sets the criteria identifier.
        /// </summary>
        /// <value>
        /// The criteria identifier.
        /// </value>
        public int CriteriaID { get; set; }
        /// <summary>
        /// Gets or sets the group master i ds.
        /// </summary>
        /// <value>
        /// The group master i ds.
        /// </value>
        public string GroupMasterIDs { get;set; }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    class Data
    {
        /// <summary>
        /// Gets or sets the criteria identifier.
        /// </summary>
        /// <value>
        /// The criteria identifier.
        /// </value>
        public int CriteriaID { get; set; }
        /// <summary>
        /// Gets or sets the criteria value.
        /// </summary>
        /// <value>
        /// The criteria value.
        /// </value>
        public string CriteriaValue { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    class PropertyToList
    {
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public string PropertyID { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    class DailyUsage
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int ID { get; set; }
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }
    }
}