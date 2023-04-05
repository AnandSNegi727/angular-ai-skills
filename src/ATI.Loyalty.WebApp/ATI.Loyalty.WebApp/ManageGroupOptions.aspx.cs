using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using BUSINESS.Manager;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageGroupOptions : BasePage
    {
        #region CommonConstants
        private const string CONFIGURE = "Configure";
        private const string FIELD_ID = "ID";
        private const string FIELD_NAME = "Name";
        private const string MASTER_EVENT_NAME = "MasterEventName";
        private const string EVENT_MASTER_ID = "EventMasterID";
        private const string EVENT_NAME = "EventName";
        private const string EVENT_ID = "EventID";
        private const string EVENT_BLOCK_ID = "EventBlockID";
        private const string BLOCK_NAME = "BlockName";
        private const string BENEFITID = "BenefitID";
        private const string BENEFITNAME = "BenefitName";
        private const string ENDDATE = "EndDate";
        #endregion

        #region Variable Declaration
        //private GroupPermissionInfo _groupPermission;
        //private SessionInfo _sessionInfo;
        private string DATE_FORMAT;
        private string validFromDate;
        private string validToDate;
        private DateTime? validFrom, validTo;

        private readonly GroupManager _objManager = new GroupManager();
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;
        #endregion


        #region Properties

        /// <summary>
        /// Gets or sets the Benefit list.
        /// </summary>
        /// <value>
        /// The GroupMasterBenefits list.
        /// </value>
        private IEnumerable<GroupMasterBenefits> Benefits
        {
            get => (IEnumerable<GroupMasterBenefits>)ViewState["BenefitList"];
            set => ViewState["BenefitList"] = value;
        }

        /// <summary>
        /// Gets or sets the Benefit list.
        /// </summary>
        ///  /// <value>
        /// The string list.
        /// </value>
        private List<GroupMasterBenefits> SelectedBenefits
        {
            get => (List<GroupMasterBenefits>)ViewState["SelectedBenefits"];
            set => ViewState["SelectedBenefits"] = value;
        }

        #endregion Properties

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                }
                if (!IsPostBack)
                {
                    DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");
                    validFromDate = Request.QueryString["startDate"];
                    validToDate = Request.QueryString["endDate"];
                    btnSave.Enabled = false;
                    BindBenefits();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }


        #region Private Methods

        /// <summary>
        /// Binds master benefits.
        /// </summary>
        private void BindBenefits()
        {
            try
            {
                IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits();
                if (benefits != null && benefits.Count() > 0)
                {
                    UIUtility.BindListBox(lstBenefits, benefits.OrderByDescending(x => x.IsConfigurable).ThenBy(y => y.BenefitName), BENEFITNAME, BENEFITID);
                    //lstBenefits.DataSource = benefits.OrderByDescending(x => x.IsConfigurable).ThenBy(y => y.BenefitName);
                    //lstBenefits.DataValueField = BENEFITID;
                    //lstBenefits.DataTextField = BENEFITNAME;
                    //lstBenefits.DataBind();
                    Benefits = benefits;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }


        /// <summary>
        /// Bind Awards List
        /// </summary>
        private void BindBucketAwards()
        {
            try
            {
                DashBoardBucketAwardManager bucketAwardManager = new DashBoardBucketAwardManager();
                string validFromDate = Request.QueryString["startDate"];
                string validToDate = Request.QueryString["endDate"];
                var DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");
                DateTime? validFrom = null, validTo = null;
                if (!string.IsNullOrEmpty(validFromDate) && !string.IsNullOrEmpty(validToDate))
                {
                    DateTime.TryParseExact(validFromDate, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                    DateTime.TryParseExact(validToDate, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                    validFrom = startDate;
                    validTo = endDate;
                }
                bool? isPrivate = null;
                if (!_objGroupPermission.VIEWASSIGNPRIVATEAWARD)
                {
                    isPrivate = false;
                }
                var bucketAwardsList = bucketAwardManager.GetNotAssignedBucketAward(PlayerID: 0, status: "A", recordSkip: 0, recordCount: int.MaxValue, isPrivate: isPrivate, startDate: validFrom, endDate: validTo);
                if (bucketAwardsList != null && bucketAwardsList.Count > 0)
                {
                    UIUtility.BindListBox(lstAwards, bucketAwardsList.FindAll(x => x.IsKiosk != "Y"), FIELD_NAME, FIELD_ID);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Discounts List
        /// </summary>
        private void BindDiscounts()
        {
            try
            {
                var bucketAwardManager = new DashBoardBucketAwardManager();
                ValidateFromAndtoDate(out validFrom, out validTo);
                var lstActiveDiscounts = new List<LookupInfo>();
                lstActiveDiscounts = TerminalDiscountManager.GetAllActiveDiscounts(startDate: validFrom, endDate: validTo);
                if (lstActiveDiscounts != null && lstActiveDiscounts.Count > 0)
                {
                    UIUtility.BindListBox(lstDiscounts, lstActiveDiscounts, FIELD_NAME, FIELD_ID);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Events List
        /// </summary>
        private void BindEvents()
        {
            try
            {
                ValidateFromAndtoDate(out validFrom, out validTo);
                DataTable dtEventDetails = new EventManagementDal().GetMasterEventDetails(value: "2"); // Active Events
                if (dtEventDetails != null && dtEventDetails.Rows.Count > 0 && dtEventDetails.AsEnumerable().Where(row => row.Field<DateTime>(ENDDATE) >= validFrom && row.Field<DateTime>(ENDDATE) <= validTo).Count() > 0)
                {
                    DataTable dtFiltered = dtEventDetails.AsEnumerable().Where(row => row.Field<DateTime>(ENDDATE) >= validFrom && row.Field<DateTime>(ENDDATE) <= validTo).OrderBy(row => row.Field<String>(MASTER_EVENT_NAME)).CopyToDataTable();
                    if (dtFiltered != null)
                    {
                        UIUtility.BindDropDown(ddlEvent, dtFiltered, MASTER_EVENT_NAME, EVENT_MASTER_ID);
                    }
                }
                else
                {
                    ddlEvent.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
                BindEventSchedulesAndBlocks(Convert.ToInt64(GlobalConstants.NEGONE));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Event's Schedules and Blocks
        /// </summary>
        private void BindEventSchedulesAndBlocks(long masterEventId)
        {
            try
            {
                if (masterEventId == Convert.ToInt64(GlobalConstants.NEGONE))
                {
                    ddlEBSchedule.Items.Clear();
                    ddlBlock.Items.Clear();
                    ddlEBSchedule.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                    ddlBlock.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
                else
                {
                    var _objEventManagementDal = new EventManagementDal();
                    var dsMasterEventDetails = _objEventManagementDal.GetMasterEventDetailsByMasterEventId(masterEventId, 0);
                    if (dsMasterEventDetails != null && dsMasterEventDetails.Tables.Count > 1 && dsMasterEventDetails.Tables[1] != null)
                    {
                        UIUtility.BindDropDown(ddlEBSchedule, dsMasterEventDetails.Tables[1], EVENT_NAME, EVENT_ID);
                    }
                    if (dsMasterEventDetails != null && dsMasterEventDetails.Tables.Count > 2 && dsMasterEventDetails.Tables[2] != null)
                    {
                        UIUtility.BindDropDown(ddlBlock, dsMasterEventDetails.Tables[2], BLOCK_NAME, EVENT_BLOCK_ID);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Periodic Awards
        /// </summary>
        private void BindPeriodicAwards()
        {
            try
            {
                ValidateFromAndtoDate(out validFrom, out validTo);
                var _objPeriodicAwardsManager = new PeriodicAwardsManager();
                var lstPeriodicAwards = _objPeriodicAwardsManager.GetPeriodicGroups();
                if (lstPeriodicAwards != null && lstPeriodicAwards.Count > 0)
                {
                    lstPeriodicAwards = lstPeriodicAwards.Where(x => x.EndDate != null && x.EndDate >= validFrom && x.EndDate <= validTo).ToList();
                    if (lstPeriodicAwards != null)
                    {
                        UIUtility.BindDropDown(ddlPeriodicAward, lstPeriodicAwards, FIELD_NAME, FIELD_ID);
                    }
                }
                else
                {
                    ddlPeriodicAward.Items.Insert(0, new ListItem() { Text = GlobalConstants.SELECT, Value = GlobalConstants.NEGONE });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ValidateFromAndtoDate(out DateTime? validFrom, out DateTime? validTo)
        {
            validFrom = null;
            validTo = null;
            DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");
            validFromDate = Request.QueryString["startDate"];
            validToDate = Request.QueryString["endDate"];
            if (!string.IsNullOrEmpty(validFromDate) && !string.IsNullOrEmpty(validToDate))
            {
                DateTime.TryParseExact(validFromDate, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                DateTime.TryParseExact(validToDate, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                validFrom = startDate;
                validTo = endDate;
            }
        }

        /// <summary>
        /// Bind Periodic Multiplier
        /// </summary>
        private void BindPeriodicMultiplier()
        {
            try
            {
                var objBucketEarningMultiplierDAL = new BucketEarningMultiplierDAL();
                var lstPeriodicMultipliers = objBucketEarningMultiplierDAL.GetAllMultipliers()?.FindAll(x => x.StatusID == 1).ToList();
                if (lstPeriodicMultipliers != null)
                {
                    UIUtility.BindDropDown(ddlPeriodicMultiplier, lstPeriodicMultipliers.OrderBy(x => x.Name), FIELD_NAME, FIELD_ID);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private bool ValidateControls()
        {
            if (SelectedBenefits.Count > 0)
            {
                foreach (GroupMasterBenefits item in SelectedBenefits)
                {
                    if (item.BenefitName.IsIn(FixedBenefits.Awards.GetDisplayName()) && lstAwards.SelectedItem == null)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_AWARD_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.Discounts.GetDisplayName()) && lstDiscounts.SelectedItem == null)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_DISCOUNT_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                    {
                        if (ddlEvent.SelectedValue == GlobalConstants.NEGONE)
                        {
                            lblErrorMessage.Text = Localize("VALIDATION_EVENT_SELECTION");
                            return false;
                        }
                        else if (ddlEBSchedule.SelectedValue == GlobalConstants.NEGONE)
                        {
                            lblErrorMessage.Text = Localize("VALIDATION_EVENT_SCHEDULE_SELECTION");
                            return false;
                        }
                        else if (ddlBlock.SelectedValue == GlobalConstants.NEGONE)
                        {
                            lblErrorMessage.Text = Localize("VALIDATION_EVENT_BLOCK_SELECTION");
                            return false;
                        }
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.GroupMultiplier.GetDisplayName()) && string.IsNullOrWhiteSpace(txtGroupMultiplier.Text))
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_GROUP_MULTIPLIER");
                        return false;
                    }
                    //else if (BenefitName.Text.IsIn(FixedBenefits.Offers.GetDisplayName()) && lstOffers.SelectedItem == null)
                    //{
                    //    lblErrorMessage.Text = Localize("VALIDATION_OFFER_SELECTION");
                    //    return;
                    //}
                    else if (item.BenefitName.IsIn(FixedBenefits.PeriodicAward.GetDisplayName()) && ddlPeriodicAward.SelectedValue == GlobalConstants.NEGONE)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_PERIODIC_AWARD_SELECTION");
                        return false;
                    }
                    else if (item.BenefitName.IsIn(FixedBenefits.PeriodicMultiplier.GetDisplayName()) && ddlPeriodicMultiplier.SelectedValue == GlobalConstants.NEGONE)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_PERIODIC_MULTIPLIER_SELECTION");
                        return false;
                    }
                }
                lblErrorMessage.Text = string.Empty;
                return true;
            }
            return false;
        }
        #endregion

        #region Control Events

        protected void ddlEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindEventSchedulesAndBlocks(Convert.ToInt64(ddlEvent.SelectedValue));
        }


        /// <summary>
        /// Handle rptConfigureBenefits_ItemCommand for configuring Benefits
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        protected void rptConfigureBenefits_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandArgument.ToString() != string.Empty && e.CommandName == CONFIGURE)
            {
                string DiscountCiteriaID = e.CommandArgument.ToString();

            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var dtConfigureBenefits = new DataTable();
                dtConfigureBenefits.Columns.Add(BENEFITID);
                dtConfigureBenefits.Columns.Add(BENEFITNAME);
                short selectedCount = 0;
                SelectedBenefits = new List<GroupMasterBenefits>();
                foreach (ListItem item in lstBenefits.Items)
                {
                    if (item.Selected)
                    {
                        selectedCount++;
                        SelectedBenefits.Add(new GroupMasterBenefits() {BenefitID = Convert.ToByte(item.Value), BenefitName = item.Text});
                        if (Benefits != null && Benefits.Any(x => x.BenefitID == Convert.ToInt16(item.Value) && x.IsConfigurable))
                        {
                            dtConfigureBenefits.Rows.Add(item.Value, item.Text);
                        }
                        else if (item.Text.IsIn(FixedBenefits.Awards.GetDisplayName()))
                        {
                            divAwards.Visible = true;
                            BindBucketAwards();
                        }
                        else if (item.Text.IsIn(FixedBenefits.Discounts.GetDisplayName()))
                        {
                            divDiscounts.Visible = true;
                            BindDiscounts();
                        }
                        else if (item.Text.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                        {
                            divEventBlocks.Visible = true;
                            BindEvents();
                        }
                        else if (item.Text.IsIn(FixedBenefits.GroupMultiplier.GetDisplayName()))
                        {
                            divGroupMultiplier.Visible = true;
                            txtGroupMultiplier.Text = "1.0";
                        }
                        //else if (item.Text.IsIn(FixedBenefits.Offers.GetDisplayName()))
                        //{
                        //    divOffers.Visible = true;
                        //}
                        else if (item.Text.IsIn(FixedBenefits.PeriodicAward.GetDisplayName()))
                        {
                            divPeriodicAward.Visible = true;
                            BindPeriodicAwards();
                        }
                        else if (item.Text.IsIn(FixedBenefits.PeriodicMultiplier.GetDisplayName()))
                        {
                            divPeriodicMultiplier.Visible = true;
                            BindPeriodicMultiplier();
                        }
                    }
                    else
                    {
                        if (item.Text.IsIn(FixedBenefits.Awards.GetDisplayName()))
                        {
                            divAwards.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.Discounts.GetDisplayName()))
                        {
                            divDiscounts.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.EventBlock.GetDisplayName()))
                        {
                            divEventBlocks.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.GroupMultiplier.GetDisplayName()))
                        {
                            divGroupMultiplier.Visible = false;
                        }
                        //else if (item.Text.IsIn(FixedBenefits.Offers.GetDisplayName()))
                        //{
                        //    divOffers.Visible = false;
                        //}
                        else if (item.Text.IsIn(FixedBenefits.PeriodicAward.GetDisplayName()))
                        {
                            divPeriodicAward.Visible = false;
                        }
                        else if (item.Text.IsIn(FixedBenefits.PeriodicMultiplier.GetDisplayName()))
                        {
                            divPeriodicMultiplier.Visible = false;
                        }
                    }
                    if (selectedCount == 0)
                    {
                        lblErrorMessage.Text = Localize("VALIDATION_BENEFIT_SELECTION");
                        btnSave.Enabled = false;
                    }
                    else
                    {
                        lblErrorMessage.Text = string.Empty;
                        btnSave.Enabled = true;
                    }
                }
                rptConfigureBenefits.DataSource = dtConfigureBenefits;
                rptConfigureBenefits.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            ValidateControls();
        }

        protected void CateringTypes_RowDataBound()
        {

        }

        protected void CateringTypes_SelectedIndexChanged()
        {

        }

        protected void CateringTypes_Deleting()
        {

        }

        protected void btnConfigureBenefits_Click(object sender, EventArgs e)
        {
            string header = "Configure Catering Type";
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ConfigureCateringType", "ShowModal('" + header + "');", true);
                BindDropDowns();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindDropDowns()
        {

        }


        /// <summary>
        /// Handles the Cancel event of the ucMessage control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucMessage_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
        }

        #endregion
    }
}