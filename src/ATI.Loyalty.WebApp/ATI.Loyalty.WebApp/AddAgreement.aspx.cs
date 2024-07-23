using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Transactions;
using System.Web.UI;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using ListItem = System.Web.UI.WebControls.ListItem;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class AddAgreement : BasePage
    {
        #region Constants
        private const string Schedule_List = "objScheduleList";
        private const string Time_Format = "h:mm tt";
        private const string Date_Format = "MM/dd/yyyy";
        private const string Zero = "0";
        private const string Days = "Day(s)";
        private const string InvalidPromoNotAllowed = "{0} should be positive value.";
        private const string BUCKET_INFO_KEY = "BucketInfo";
        private const string BUCKET_VIEWS = "BucketsViews";
        #endregion

        #region Private Variables
        private long _agreementId = -1;
        private AgreementsDAL _agreementDal = null;
        private LetterTemplateDAL _letterTemplateDAL = null;
        private GroupPermissionInfo groupPermission = null;
        private ITourManager _tourManager;
        SessionInfo objSessionInfo;


        private List<BucketInfo> _bucketInfoCollection
        {
            get
            {
                List<BucketInfo> bucketInfos = ViewState[BUCKET_INFO_KEY] as List<BucketInfo>;
                if (bucketInfos.IsNullOrEmpty())
                {
                    bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                    ViewState[BUCKET_INFO_KEY] = bucketInfos;
                }

                return bucketInfos;
            }
            set
            {
                ViewState[BUCKET_INFO_KEY] = value;
            }
        }

        private List<BucketViewInfo> _bucketViewCollection
        {
            get
            {
                List<BucketViewInfo> extendedBVList = ViewState[BUCKET_VIEWS] as List<BucketViewInfo>;
                if (extendedBVList.IsNullOrEmpty())
                {
                    extendedBVList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                    ViewState[BUCKET_VIEWS] = extendedBVList;
                }

                return extendedBVList;
            }
            set
            {
                ViewState[BUCKET_VIEWS] = value;
            }
        }
        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("TM_VIEWAGREEMENT", "Add Agreement", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
              
            if (groupPermission.TM_MANAGEAGREEMENT)
            {
                btnAdd.Enabled = groupPermission.TM_MANAGEAGREEMENT;
                btnSave.Enabled = groupPermission.TM_MANAGEAGREEMENT;
            }
      

                if (Session["viewAgreementId"] != null)
                {
                    string selectedAgreementId = Session["viewAgreementId"].ToString();
                    long.TryParse(selectedAgreementId, out _agreementId);
                }
                if (!IsPostBack)
                {
                    PopulateUI();
                    if (Request.QueryString["Child"] == "1")
                    {
                        Session[Schedule_List] = null;
                        if (_agreementId != -1)
                        {
                            PopulateAgreementUIById(_agreementId);
                            PopulateScheduleUIById(_agreementId);
                        }
                    }
                    else
                    {
                        Session[Schedule_List] = null;
                        grdSchedules.ClearDataSource();
                        grdSchedules.DataSource = new List<AgreementSchedule>();
                        grdSchedules.DataBind();
                    }

                }
                //wddOffer.Enabled = chkOfferr.Checked;
                // ddlOffers.Enabled = chkOfferr.Checked;

            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        /// <summary>
        /// Populates the UI.
        /// </summary>
        protected void PopulateUI()
        {
            PopulateCarrier();
            PopulateOperator();
            PopulateStatus();
            PopulateDay();
            PopulateOffer();
            PopulateBucketAward();
            PopulateCompItems();
            PopulateLetterTemplates();
            PopulateDestinations();
            PopulateTieredCommissions();
        }

        private void PopulateTieredCommissions()
        {
            TierCommissionTypeDAL dal = new TierCommissionTypeDAL();
            DataSet ds = dal.GetAllTieredCommissionType(null, true);

            if (ds != null && ds.Tables.Count > 0)
            {
                ddlTieredStrategy.DataSource = ds.Tables[0];
                ddlTieredStrategy.DataValueField = "ID";
                ddlTieredStrategy.DataTextField = "Name";
                ddlTieredStrategy.DataBind();
                ddlTieredStrategy.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select One", Zero));
            }
        }

        /// <summary>
        /// Populates the carrier.
        /// </summary>
        protected void PopulateCarrier()
        {
            CarrierDal carrierDal = new CarrierDal();
            DataTable dt = carrierDal.GetCarrierSummary();
            if (dt != null && dt.Rows.Count > 0)
            {
                dt = (from c in dt.AsEnumerable()
                      where c.Field<bool>("Active") == true
                      select c).CopyToDataTable<DataRow>(); ;
            }
            ddlCarrier.DataSource = dt;
            ddlCarrier.DataValueField = "ID";
            ddlCarrier.DataTextField = "Name";
            ddlCarrier.DataBind();
            ddlCarrier.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select One", Zero));

        }

        /// <summary>
        /// Populates the operator.
        /// </summary>
        private void PopulateOperator()
        {
            OperatorsDal operatorDal = new OperatorsDal();
            DataTable dt = operatorDal.GetOperatorsSummary();
            if (dt != null && dt.Rows.Count > 0)
            {
                dt = (from c in dt.AsEnumerable()
                      where c.Field<bool>("Active") == true
                      select c).CopyToDataTable<DataRow>(); ;
            }
            ddlOperator.DataSource = dt;
            ddlOperator.DataValueField = "ID";
            ddlOperator.DataTextField = "Name";
            ddlOperator.DataBind();

            ddlOperator.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select One", Zero));
        }

        private void PopulateStatus()
        {
            List<Status> StatusList = new List<Status>();

            StatusList.Add(new Status { StatusValue = "1", StatusDescription = "Active" });
            StatusList.Add(new Status { StatusValue = Zero, StatusDescription = "Inactive" });

            ddlStatus.DataSource = StatusList;
            ddlStatus.DataTextField = "StatusDescription";
            ddlStatus.DataValueField = "StatusValue";
            ddlStatus.DataBind();
        }

        /// <summary>
        /// Populates the destination.
        /// </summary>
        private void PopulateDestination()
        {
            //Need to confirm about destinations.
        }

        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDate", "CheckDate();", true);

            if (checkDate() && CheckPromo())
            {
                AddSchedule();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ClearControls", "ClearControls();", true);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "EnableDisblePageControls", "EnableDisblePageControls();", true);
            }
        }

        private void ClearTourControls()
        {
            txtScheduleName.Text = string.Empty;
            rdSpecificDate.Checked = true;
            txtArrivalTime.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtDepartTime.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            lblNoOfNight.Text = string.Empty;
            rdWeekly.Checked = false;
            chkMonday.Checked = false;
            chkTuesday.Checked = false;
            chkWednesday.Checked = false;
            chkThursday.Checked = false;
            chkFriday.Checked = false;
            chkSaturday.Checked = false;
            chkSunday.Checked = false;
            rdMonthly.Checked = false;
            ddlMonthly.SelectedIndex = -1;
            rdYearly.Checked = false;
            ddlYearly.SelectedIndex = -1;
            ddlDaysYearly.SelectedIndex = -1;
            txtRecurrenceRangeStartDate.Text = string.Empty;
            txtEndBy.Text = string.Empty;
            rdEndBy.Checked = true;
            rdOccueences.Checked = false;
            rdNoEndDate.Checked = false;
            txtTourArrivalTime.Text = string.Empty;
            txtTourDepartTime.Text = string.Empty;
            txtTourNoOfNight.Text = string.Empty;
            rdNoCommission.Checked = true;
            ddlTieredStrategy.SelectedIndex = -1;
            ddlLetterTemplate.SelectedIndex = -1;
            chkComp.Checked = chkBucketAward.Checked = chkOfferr.Checked = false;
            ddlComp.SelectedIndex = -1;
            ddlchkBucketAward.SelectedIndex = -1;
            ddlOffers.ClearSelection();
            txtBoxAdCoOp.Text = txtBoxOtherDbt.Text = txtBoxMeals.Text = string.Empty;

        }

        bool checkDate()
        {
            if (rdSpecificDate.Checked)
            {
                DateTime SpecificStart = DateTime.ParseExact(txtStartDate.Text, Date_Format, CultureInfo.InvariantCulture); //Convert.ToDateTime(txtStartDate.Text);
                DateTime SpecificEnd = DateTime.ParseExact(txtEndDate.Text, Date_Format, CultureInfo.InvariantCulture); //Convert.ToDateTime(txtEndDate.Text);
                //int TourNumberOfNights = (SpecificEnd.Date - SpecificStart.Date).Days;
                if (SpecificEnd >= SpecificStart)
                {
                    return true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDate", "alert('Start date should be less than End Date.');", true);
                    return false;
                }
            }
            else
            {
                if (rdOccueences.Checked || rdNoEndDate.Checked)
                {
                    return true;
                }

                DateTime RecurrenceStart = DateTime.ParseExact(txtRecurrenceRangeStartDate.Text, Date_Format, CultureInfo.InvariantCulture); //Convert.ToDateTime(txtStartDate.Text);
                DateTime RecurrenceEnd = DateTime.ParseExact(txtEndBy.Text, Date_Format, CultureInfo.InvariantCulture); //Convert.ToDateTime(txtEndDate.Text);
                //int TourNumberOfNights = (SpecificEnd.Date - SpecificStart.Date).Days;
                if (RecurrenceEnd >= RecurrenceStart)
                {
                    return true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckDate", "alert('Start date should be less than EndBy.');", true);
                    return false;
                }
            }
        }

        private bool CheckPromo()
        {
            if (chkPromoAmount.Checked)
            {
                decimal amount = 0;
                if (decimal.TryParse(txtPromoAmount.Text, out amount) && amount > 0)
                {
                    int expiry = 0;
                    if (int.TryParse(txtExpiry.Text, out expiry) && expiry > 0)
                    {
                        return true;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckPromoAmount", "alert('" + string.Format(InvalidPromoNotAllowed, "Promo Expiration") + "');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CheckPromoAmount", "alert('" + string.Format(InvalidPromoNotAllowed, "Promo amount") + "');", true);
                    return false;
                }

            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Handles the Agreement event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Agreement(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblError.Visible = false;
            if (IsCheckCarrierInsuranceExist())
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "AlertModalPopup", "AlertModalPopup('Notification');", true);
            }
        }

        /// <summary>
        /// Adds the schedule.
        /// </summary>
        protected void AddSchedule()
        {
            AgreementSchedule objSchedule = new AgreementSchedule();
            List<AgreementSchedule> objScheduleList = null;

            if (Session[Schedule_List] != null)
            {
                objScheduleList = (List<AgreementSchedule>)Session[Schedule_List];
            }
            else
            {
                objScheduleList = new List<AgreementSchedule>();
            }

            objSchedule.ScheduleName = txtScheduleName.Text.ToString();

            if (rdSpecificDate.Checked)
            {
                objSchedule = CheckSpecificDate(objSchedule);
            }

            if (rdWeekly.Checked)
            {
                objSchedule = CheckWeekly(objSchedule);
            }

            if (rdMonthly.Checked)
            {
                objSchedule = CheckMonthly(objSchedule);
            }

            if (rdYearly.Checked)
            {
                objSchedule = CheckYearly(objSchedule);
            }

            // Recurrence Area
            if (rdEndBy.Checked)
            {
                objSchedule = CheckReccuringEndBy(objSchedule);
            }

            if (!string.IsNullOrEmpty(txtRecurrenceRangeStartDate.Text) && rdOccueences.Checked)
            {
                objSchedule.RecurrenceStart = DateTime.ParseExact(txtRecurrenceRangeStartDate.Text, Date_Format, CultureInfo.InvariantCulture);
                objSchedule.RecurrenceCount = Convert.ToInt32(txtOccueences.Text);
            }

            if (!string.IsNullOrEmpty(txtRecurrenceRangeStartDate.Text) && rdNoEndDate.Checked)
            {
                objSchedule.RecurrenceStart = DateTime.ParseExact(txtRecurrenceRangeStartDate.Text, Date_Format, CultureInfo.InvariantCulture);
            }

            if (!string.IsNullOrEmpty(txtTourArrivalTime.Text) && !string.IsNullOrEmpty(txtTourDepartTime.Text))
            {
                var datetime = DateTime.ParseExact(txtTourArrivalTime.Text, Time_Format, CultureInfo.InvariantCulture);
                objSchedule.TourArrival = datetime.TimeOfDay;

                datetime = DateTime.ParseExact(txtTourDepartTime.Text, Time_Format, CultureInfo.InvariantCulture);
                objSchedule.TourDepart = datetime.TimeOfDay;
            }

            if (!string.IsNullOrEmpty(txtTourNoOfNight.Text))
            {
                objSchedule.TourNumberOfNights = Convert.ToInt32(txtTourNoOfNight.Text);
            }

            decimal tempValue;
            objSchedule.AdCoOp = decimal.TryParse(txtBoxAdCoOp.Text, out tempValue) ? tempValue : 0;
            objSchedule.Meals = decimal.TryParse(txtBoxMeals.Text, out tempValue) ? tempValue : 0;
            objSchedule.OtherDebt = decimal.TryParse(txtBoxOtherDbt.Text, out tempValue) ? tempValue : 0;
            long letterTemplateID;
            objSchedule.LetterTemplateID = long.TryParse(ddlLetterTemplate.SelectedValue, out letterTemplateID) ? letterTemplateID : -1;
            if (rdNoCommission.Checked)
            {
                objSchedule.CommisionStrategy = 'N';
                objSchedule.Amount = Convert.ToDecimal(0);
            }
            else if (rdPerCustomer.Checked)
            {
                objSchedule.CommisionStrategy = 'C';
                objSchedule.Amount = Convert.ToDecimal(txtPerCustomer.Text);
            }
            else if (rdPerBus.Checked)
            {
                objSchedule.CommisionStrategy = 'B';
                objSchedule.Amount = Convert.ToDecimal(txtPerBus.Text);
            }
            else if (rdCustomerSpend.Checked)
            {
                objSchedule.CommisionStrategy = 'S';
                objSchedule.Amount = Convert.ToDecimal(txtCustomerSpend.Text);
            }
            else if (rdTieredStrategy.Checked)
            {
                objSchedule.CommisionStrategy = 'T';
                objSchedule.TierStrategyID = Convert.ToInt64(ddlTieredStrategy.SelectedValue);
            }

            AgreementOffers ofr = new AgreementOffers();

            if (chkOfferr.Checked)
            {
                ofr.OfferTypeOffer = true;
                ofr.OfferTypeOfferIds = new List<long>();
                ofr.OfferTypeOfferIds = GetSelectedOffers();
            }

            if (chkBucketAward.Checked)
            {
                ofr.OfferTypeBucket = true;
                if (ddlchkBucketAward.SelectedValue == Zero)
                {
                    ddlchkBucketAward.BorderColor = System.Drawing.Color.Red;
                    return;
                }
                else
                    ofr.OfferTypeBucketId = Convert.ToInt64(ddlchkBucketAward.SelectedValue);
            }

            if (chkComp.Checked)
            {
                ofr.OfferTypeComp = true;
                if (ddlComp.SelectedValue == Zero)
                {
                    ddlComp.BorderColor = System.Drawing.Color.Red;
                    return;
                }
                else
                    ofr.OfferTypeCompId = Convert.ToInt64(ddlComp.SelectedValue);
            }

            if (chkPromoAmount.Checked)
            {
                ofr.OfferTypePromo = true;
                ofr.PromoAmount = Convert.ToDecimal(txtPromoAmount.Text);

                if (ddlExpiry.Text.Equals(Days))
                {
                    ofr.PromoExpiryDays = Convert.ToInt32(txtExpiry.Text);
                }
                else
                {
                    ofr.PromoExpiryHours = Convert.ToInt32(txtExpiry.Text);
                }
            }

            objSchedule.Offers = ofr;
            objScheduleList.Add(objSchedule);
            Session[Schedule_List] = objScheduleList;

            grdSchedules.ClearDataSource();
            grdSchedules.DataSource = objScheduleList;
            grdSchedules.DataBind();
        }

        /// <summary>
        /// <summary>
        /// Handles the Click event of the btnRemoveSchedule control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemoveSchedule_Click(object sender, EventArgs e)
        {
            List<AgreementSchedule> objScheduleList = null;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            if (item != null)
            {
                Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
                if (Session[Schedule_List] != null && (item.Record).DataKey[0].ToString() == Zero)
                {
                    objScheduleList = (List<AgreementSchedule>)Session[Schedule_List];
                    objScheduleList.RemoveAt(gridRecord.Index);
                    Session[Schedule_List] = objScheduleList;
                    grdSchedules.ClearDataSource();
                    grdSchedules.DataSource = objScheduleList.Where(x => !x.IsDeleted);
                    grdSchedules.DataBind();
                }
                else if (Session[Schedule_List] != null && (item.Record).DataKey[0].ToString() != Zero)
                {
                    objScheduleList = (List<AgreementSchedule>)Session[Schedule_List];
                    objScheduleList.Where(x => x.ID.ToString() == (item.Record).DataKey[0].ToString()).FirstOrDefault().IsDeleted = true;
                    Session[Schedule_List] = objScheduleList;
                    grdSchedules.ClearDataSource();
                    grdSchedules.DataSource = objScheduleList.Where(x => !x.IsDeleted);
                    grdSchedules.DataBind();
                    //grdSchedules.Rows[(item.Record).Index].CssClass = "hideRow";
                }
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "EnableDisblePageControls", "EnableDisblePageControls();", true);
        }

        /// <summary>
        /// Handles the DataFiltering event of the wdgSchedule control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void wdgSchedule_DataFiltering(object sender, FilteringEventArgs e)
        {
            if (_agreementId != -1)
            {
                PopulateScheduleUIById(_agreementId);
            }
        }

        protected void btnInsuranceYes_Click(object sender, EventArgs e)
        {
            SaveAgreemement();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AlertModalPopup", "AlertModalPopup('Notification');", true);
        }

        protected void chkOfferr_CheckedChanged(object sender, EventArgs e)
        {
            ddlOffers.Enabled = chkOfferr.Checked;
            if (!ddlOffers.Enabled)
            {
                ddlOffers.ClearSelection();
            }
        }



        protected void btnClose_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Close", "Close();", true);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Populates the agreement UI by identifier.
        /// </summary>
        /// <param name="agreementId">The agreement identifier.</param>
        private void PopulateAgreementUIById(long agreementId)
        {
            AgreementsDAL agreementDal = new AgreementsDAL();
            Agreement agreement = agreementDal.GetAgreementDetails(agreementId);

            if (agreement != null)
            {
                //Need to save the AgreementId.
                txtName.Text = agreement.Name;
                txtDescription.Text = agreement.Description;
                switch (agreement.InvoiceTo)
                {
                    case 'O':
                        rdInvoiceTo.SelectedValue = Localize("RdInvoiceValue1");
                        break;
                    case 'C':
                        rdInvoiceTo.SelectedValue = Localize("RdInvoiceValue2");
                        break;

                }

                if (agreement.TourCost > 0)
                {
                    txtYourCost.Text = String.Format("{0:0.##}", agreement.TourCost);
                }

                txtCityOfOrigin.Text = agreement.CityOfOrigin;

                switch (agreement.CommisionStrategy)
                {
                    case 'N':
                        rdNoCommission.Checked = true;
                        break;
                    case 'C':
                        rdPerCustomer.Checked = true;
                        txtPerCustomer.Text = agreement.Amount > 0 ? String.Format("{0:0.##}", agreement.Amount) : Zero;
                        break;
                    case 'B':
                        rdPerBus.Checked = true;
                        txtPerBus.Text = agreement.Amount > 0 ? String.Format("{0:0.##}", agreement.Amount) : Zero;
                        break;
                    case 'S':
                        rdCustomerSpend.Checked = true;
                        txtCustomerSpend.Text = agreement.Amount > 0 ? String.Format("{0:0.##}", agreement.Amount) : Zero;
                        break;
                    case 'T':
                        rdTieredStrategy.Checked = true;
                        ddlTieredStrategy.SelectedValue = agreement.TieredStrategyID.ToString();
                        break;
                }

                //var offers = agreementDal.GetAgreementOffer(agreement.ID);
                //if (offers.OfferTypeBucket && offers.OfferTypeBucketId.ToString() != "0")
                //{

                //    chkBucketAward.Checked = true;
                //    ddlchkBucketAward.SelectedValue = offers.OfferTypeBucketId.ToString();

                //}
                //if (offers.OfferTypeComp && offers.OfferTypeCompId.ToString() != "0")
                //{

                //    chkComp.Checked = true;
                //    ddlComp.SelectedValue = offers.OfferTypeCompId.ToString();
                //}

                //if (offers.OfferTypeOffer && offers.OfferTypeOfferIds != null && offers.OfferTypeOfferIds.Count > 0)
                //{
                //    chkOfferr.Checked = true;
                //    wddOffer.Enabled = true;
                //    foreach (var item in wddOffer.Items)
                //    {
                //        if (offers.OfferTypeOfferIds.Any(x => x == Convert.ToInt64(((DropDownItem)item).Value)))
                //            ((DropDownItem)item).Selected = true;
                //    }
                //}

                ddlCarrier.SelectedValue = agreement.CarrierID.ToString();
                ddlOperator.SelectedValue = agreement.OperatorID.ToString();
                ddlDestination.SelectedValue = agreement.Destination.ToString();
                txtNoOFCharters.Text = agreement.NumberOfCharters.ToString();
                txtBenefitDescription.Text = agreement.BenefitsDescription;
                txtMaxPassengers.Text = agreement.MaxPassengers.ToString();
                ddlLetterTemplate.SelectedValue = agreement.LetterTemplateID.ToString();
                txtBoxMeals.Text = agreement.Meals > 0 ? String.Format("{0:0.##}", agreement.Meals) : string.Empty;
                txtBoxAdCoOp.Text = agreement.AdCoOp > 0 ? String.Format("{0:0.##}", agreement.AdCoOp) : string.Empty;
                txtBoxOtherDbt.Text = agreement.OtherDebt > 0 ? String.Format("{0:0.##}", agreement.OtherDebt) : string.Empty;
                if (agreement.Active)
                    ddlStatus.SelectedValue = "1";
                else
                    ddlStatus.SelectedValue = Zero;
            }
        }

        /// <summary>
        /// Populates the schedule UI by identifier.
        /// </summary>
        /// <param name="agreementId">The agreement identifier.</param>
        private void PopulateScheduleUIById(long agreementId)
        {
            _agreementDal = new AgreementsDAL();
            List<AgreementSchedule> schedules = _agreementDal.GetAgreementSchedule(agreementId);
            if (schedules != null && schedules.Count > 0)
            {
                Session[Schedule_List] = schedules;
                grdSchedules.ClearDataSource();
                grdSchedules.DataSource = schedules;
                grdSchedules.DataBind();
            }
            else
            {
                grdSchedules.ClearDataSource();
                grdSchedules.DataBind();
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStatus.SelectedValue == "1" && _agreementId != -1)
            {
                bool isActiveAllowed = GetInactiveStatus();
                if (!isActiveAllowed)
                {
                    ddlStatus.SelectedValue = Zero;
                    lblError.Visible = true;
                    lblError.Text = Localize("lblErrScheduleMsg");
                    lblError.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }
        }

        private bool GetInactiveStatus()
        {
            bool state = false;
            for (int i = 0; i < grdSchedules.Rows.Count; i++)
            {
                if ((Convert.ToDateTime(grdSchedules.Rows[i].Items[3].Text) + DateTime.ParseExact(grdSchedules.Rows[i].Items[5].Text, Localize("timeFormat"), CultureInfo.InvariantCulture).TimeOfDay) > DateTime.Now)
                {
                    state = true;
                    break;
                }
            }
            return state;
        }

        private void PopulateDay()
        {
            ddlDaysYearly.Items.Clear();
            ddlMonthly.Items.Clear();
            System.Web.UI.WebControls.ListItem lt = new System.Web.UI.WebControls.ListItem();
            //lt.Text = "DD";
            //lt.Value = "0";
            //ddlDaysYearly.Items.Add(lt);
            int days = 31; // DateTime.DaysInMonth(this.Year, this.Month);
            for (int i = 1; i <= days; i++)
            {
                lt = new System.Web.UI.WebControls.ListItem();
                lt.Text = i.ToString();
                lt.Value = i.ToString();
                ddlDaysYearly.Items.Add(lt);
                ddlMonthly.Items.Add(lt);
            }
            // ddlDaysYearly.Items.FindByValue(DateTime.Now.Day.ToString()).Selected = true;
        }

        private void PopulateOffer()
        {
            _tourManager = new TourManager();
            List<MasterOffer> offers = _tourManager.GetActiveOfferMaster();
            if (offers != null && offers.Count > 0)
            {
                // offers.Insert(0, new MasterOffer { OfferName = Localize("SelectTxt"), OfferMasterId = 0 });
                //wddOffer.DataSource = offers;
                //wddOffer.TextField = "OfferName";
                //wddOffer.ValueField = "OfferMasterId";
                //wddOffer.DataBind();

                ddlOffers.DataSource = groupPermission.MANAGEPRIVATEOFFER ? offers : offers.Where(o => !o.IsPrivate);
                ddlOffers.DataTextField = "OfferName";
                ddlOffers.DataValueField = "OfferMasterId";
                ddlOffers.DataBind();
                //wddOffer.Items[0].Enabled = false;
            }
        }

        private void PopulateBucketAward()
        {
            List<TransportationOffer> bucketAwardList = new TransportationOffersDAL().GetActiveBucketAwardOffer().Where(x => !x.IsKiosk).ToList();

            if (bucketAwardList != null && bucketAwardList.Count > 0)
            {
                ddlchkBucketAward.DataSource = groupPermission.VIEWASSIGNPRIVATEAWARD ? bucketAwardList : bucketAwardList.Where(o => !o.IsPrivate);
                ddlchkBucketAward.DataTextField = "Name";
                ddlchkBucketAward.DataValueField = "ID";
                ddlchkBucketAward.DataBind();
                ddlchkBucketAward.Items.Insert(0, new System.Web.UI.WebControls.ListItem(Localize("SelectTxt"), Zero));
            }
        }

        private void PopulateCompItems()
        {
            List<TransportationOffer> compItemList = new TransportationOffersDAL().GetActiveCompItems();
            ScheduledTourDAL _scheduleTourDal = new ScheduledTourDAL();
            var compItemBucketViewIdMappings = _scheduleTourDal.GetBucketViewIdForCompItems();
            if (!compItemList.IsNullOrEmpty() && !compItemBucketViewIdMappings.IsNullOrEmpty())
            {
                var dCompBucketViewInfos = BucketViewsHelper.Instance().GetDiscretionaryBucketViews(this._bucketViewCollection, this._bucketInfoCollection);
                var dCompBucketViewIds = dCompBucketViewInfos?.Select(x => x.Id);
                if (!dCompBucketViewIds.IsNullOrEmpty())
                {
                    compItemList.RemoveAll(ci => compItemBucketViewIdMappings.ContainsKey(ci.OfferID) && compItemBucketViewIdMappings[ci.OfferID].All(bv => dCompBucketViewIds.Contains(bv)));
                }
                ddlComp.DataSource = compItemList;
                ddlComp.DataTextField = "OfferName";
                ddlComp.DataValueField = "OfferID";
                ddlComp.DataBind();
                ddlComp.Items.Insert(0, new System.Web.UI.WebControls.ListItem(Localize("SelectTxt"), Zero));
            }
        }

        private void SaveAgreemement()
        {
            //GetAgreementObject from Controls.
            Agreement agreement = GetCurrentAgreement();

            AgreementsDAL dal = new AgreementsDAL();

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    long agreementId = dal.InsertUpdateAgreementDetails(agreement);

                    if (Session[Schedule_List] is List<AgreementSchedule> agreementSchedules)
                    {

                        foreach (AgreementSchedule schdle in agreementSchedules)
                        {
                            if (ddlStatus.SelectedValue == "1")
                                schdle.Active = true;
                            else
                                schdle.Active = false;
                        }

                        agreementSchedules.ForEach(schedule =>
                        {
                            if (schedule.IsDeleted && schedule.ID > 0)
                            {
                                dal.InsertUpdateAgreementOffers(new AgreementOffers() { AgreementScheduleID = schedule.ID });
                                dal.DeleteAgreementSchedule(schedule);
                            }
                            else if (!schedule.IsDeleted && schedule.ID == 0)
                            {
                                schedule.AgreementID = agreementId;

                                long agreementScheduleID = dal.InsertUpdateAgreementSchedule(schedule);
                                schedule.Offers.AgreementScheduleID = agreementScheduleID;
                                dal.InsertUpdateAgreementOffers(schedule.Offers);
                            }
                        });
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SaveAgreemement", "AddAgreement", ex.Message);
            }
        }

        private Agreement GetCurrentAgreement()
        {
            Agreement agreement = new Agreement();

            //Need to save the AgreementId.
            agreement.ID = _agreementId;
            agreement.Name = txtName.Text;
            agreement.Description = txtDescription.Text;

            if (rdInvoiceTo.SelectedValue == Localize("RdInvoiceValue1"))
                agreement.InvoiceTo = 'O';
            else
                agreement.InvoiceTo = 'C';

            if (!string.IsNullOrWhiteSpace(txtYourCost.Text))
            {
                agreement.TourCost = Convert.ToDecimal(txtYourCost.Text);
            }
            agreement.CityOfOrigin = txtCityOfOrigin.Text;
            if (ddlCarrier.SelectedValue != "-1" && !String.IsNullOrWhiteSpace(ddlCarrier.SelectedValue))
                agreement.CarrierID = Convert.ToInt64(ddlCarrier.SelectedValue);
            if (ddlOperator.SelectedValue != "-1" && !String.IsNullOrWhiteSpace(ddlOperator.SelectedValue))
                agreement.OperatorID = Convert.ToInt64(ddlOperator.SelectedValue);
            agreement.Destination = Convert.ToInt64(ddlDestination.SelectedValue);
            agreement.NumberOfCharters = Convert.ToInt32(txtNoOFCharters.Text);
            agreement.BenefitsDescription = txtBenefitDescription.Text;
            agreement.MaxPassengers = Convert.ToInt32(txtMaxPassengers.Text);
            if (ddlLetterTemplate.SelectedValue != "-1" && !String.IsNullOrWhiteSpace(ddlLetterTemplate.SelectedValue))
                agreement.LetterTemplateID = Convert.ToInt64(ddlLetterTemplate.SelectedValue);
            agreement.Meals = string.IsNullOrEmpty(txtBoxMeals.Text.Trim()) ? 0 : Convert.ToDecimal(txtBoxMeals.Text.Trim());
            agreement.AdCoOp = string.IsNullOrEmpty(txtBoxAdCoOp.Text.Trim()) ? 0 : Convert.ToDecimal(txtBoxAdCoOp.Text.Trim());
            agreement.OtherDebt = string.IsNullOrEmpty(txtBoxOtherDbt.Text.Trim()) ? 0 : Convert.ToDecimal(txtBoxOtherDbt.Text.Trim());
            if (ddlStatus.SelectedValue == "1")
                agreement.Active = true;
            else
                agreement.Active = false;

            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            agreement.CreatedBy = objSessionInfo.LoginName;
            agreement.UpdatedBy = objSessionInfo.LoginName;
            return agreement;
        }

        private void PopulateLetterTemplates()
        {
            _letterTemplateDAL = new LetterTemplateDAL();
            List<LetterTemplate> letterTemplates = _letterTemplateDAL.GetLetterTemplate(new LetterTemplate() { Active = true });
            ddlLetterTemplate.DataSource = letterTemplates;
            ddlLetterTemplate.DataTextField = "Name";
            ddlLetterTemplate.DataValueField = "ID";
            ddlLetterTemplate.DataBind();
            ddlLetterTemplate.Items.Insert(0, new System.Web.UI.WebControls.ListItem(Localize("SelectOneTxt"), Zero));
        }


        private void PopulateDestinations()
        {
            var propertyIds = Session["AssignedProperties"];
            PlayerManager objPlayerManager = new PlayerManager();
            var dsProperties = objPlayerManager.GetSyncPropertyByPropertyIdList(Convert.ToString(propertyIds));

            if (dsProperties != null && dsProperties.Tables.Count > 0)
            {
                long propertyID = 0;
                if (Session["DefaultProp"] != null)
                {
                    propertyID = Convert.ToInt64(Session["DefaultProp"]);

                }
                ddlDestination.DataSource = dsProperties;
                ddlDestination.DataTextField = "PropertyName";
                ddlDestination.DataValueField = "PropertyID";
                ddlDestination.DataBind();
                ddlDestination.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select One", Zero));
            }
        }

        private bool IsCheckCarrierInsuranceExist()
        {
            Agreement agreement = GetCurrentAgreement();
            var carrierDal = new CarrierDal();
            var details = carrierDal.GetCarrierDetails(agreement.CarrierID);
            bool isInsurance = false;

            if (details != null)
            {
                if (details.InsuranceExpiration != null && details.InsuranceExpiration.Value < DateTime.Today.Date)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "hideProgressBar", "hideProgressBar();", true);
                    lblArrivedMessage.Text = string.Format(Localize("InsuranceExpErrMsg"), ddlCarrier.SelectedItem);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "InsurancePopup", "InsurancePopup('Notification');", true);
                }
                else
                {
                    SaveAgreemement();
                    isInsurance = true;
                }
            }
            return isInsurance;
        }

        private AgreementSchedule CheckSpecificDate(AgreementSchedule objSchedule)
        {
            objSchedule.SpecificStart = DateTime.ParseExact(txtStartDate.Text, Date_Format, CultureInfo.InvariantCulture);
            objSchedule.SpecificEnd = DateTime.ParseExact(txtEndDate.Text, Date_Format, CultureInfo.InvariantCulture);
            objSchedule.ScheduleType = 'S';

            var datetime = DateTime.ParseExact(txtDepartTime.Text, Time_Format, CultureInfo.InvariantCulture);
            objSchedule.TourDepart = datetime.TimeOfDay;

            datetime = DateTime.ParseExact(txtArrivalTime.Text, Time_Format, CultureInfo.InvariantCulture);
            objSchedule.TourArrival = datetime.TimeOfDay;

            objSchedule.TourNumberOfNights = (objSchedule.SpecificEnd.Date - objSchedule.SpecificStart.Date).Days;

            return objSchedule;
        }

        private AgreementSchedule CheckWeekly(AgreementSchedule objSchedule)
        {
            objSchedule.ScheduleType = 'W';
            if (chkMonday.Checked)
                objSchedule.WeeklyMonday = true;
            if (chkTuesday.Checked)
                objSchedule.WeeklyTuesday = true;
            if (chkWednesday.Checked)
                objSchedule.WeeklyWednesday = true;
            if (chkThursday.Checked)
                objSchedule.WeeklyThursday = true;
            if (chkFriday.Checked)
                objSchedule.WeeklyFriday = true;
            if (chkSaturday.Checked)
                objSchedule.WeeklySaturday = true;
            if (chkSunday.Checked)
                objSchedule.WeeklySunday = true;

            return objSchedule;
        }

        private AgreementSchedule CheckMonthly(AgreementSchedule objSchedule)
        {
            objSchedule.ScheduleType = 'M';

            if (ddlMonthly.SelectedIndex >= 0)
            {
                objSchedule.MonthlyDay = Convert.ToInt32(ddlMonthly.SelectedValue);
            }

            return objSchedule;
        }

        private AgreementSchedule CheckYearly(AgreementSchedule objSchedule)
        {
            objSchedule.ScheduleType = 'Y';
            if (ddlYearly.SelectedIndex >= 0)
            {
                objSchedule.YearlyMonth = Convert.ToInt32(ddlYearly.SelectedValue);
                objSchedule.YearlyDay = Convert.ToInt32(ddlDaysYearly.SelectedValue);
            }

            return objSchedule;
        }

        private AgreementSchedule CheckReccuringEndBy(AgreementSchedule objSchedule)
        {
            if (!string.IsNullOrEmpty(txtRecurrenceRangeStartDate.Text) && !string.IsNullOrEmpty(txtEndBy.Text))
            {
                objSchedule.RecurrenceStart = DateTime.ParseExact(txtRecurrenceRangeStartDate.Text, Date_Format, CultureInfo.InvariantCulture);
                objSchedule.RecurrenceEnd = DateTime.ParseExact(txtEndBy.Text, Date_Format, CultureInfo.InvariantCulture);
            }
            return objSchedule;
        }


        private List<long> GetSelectedOffers()
        {
            List<long> selectedOfferIds = new List<long>();
            var bucketsSeleted = ddlOffers.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            if (bucketsSeleted > 0)
            {
                foreach (ListItem item in ddlOffers.Items)
                {
                    if (item.Selected)
                    {
                        selectedOfferIds.Add(Convert.ToInt64(item.Value));
                    }
                }
            }
            return selectedOfferIds;
        }

        #endregion

    
    }
}
