using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.ExtendedBucketModels;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO;
using System.Dynamic;
using ATI.Loyalty.WebApp.Entity;
using System.Globalization;
using System.Web;
using ATI.Loyalty.WebApp.UserControls;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardTrips : System.Web.UI.Page
    {
        #region " Variables, Properties "

        private const short NOOFRATINGSPERPAGE = 4;

        private const string CREATEDDATE = "Created Date";
        private const string ENDDATETIME = "End Date Time";
        private const string GAMEDATE = "Game Date";
        private const string STARTDATETIME = "Start Date Time";
        private const string TRANDATETIME = "Transaction Date Time";
        private const string RATINGDATADESC = "Rating ID DESC";
        private const string NOOFRATINGDT = "NumberofRatedDays";
        private const string TIMEPLAYEDDT = "TimePlayed";


        readonly TripManager objTripManager = new TripManager();

        private IEnumerable<PropertyGroups> _propertyGroups
        {
            get => (ViewState["PropertyGroups"] != null) ? (IEnumerable<PropertyGroups>)ViewState["PropertyGroups"] : null;
            set => ViewState["PropertyGroups"] = value;
        }
        protected TripCardDetails _tripCardDetails
        {
            get => (ViewState["TripCardDetails"] != null)
                    ? (TripCardDetails)ViewState["TripCardDetails"]
                    : null;
            set => ViewState["TripCardDetails"] = value;
        }

        protected List<List<ExpandoObject>> _allRatingData
        {
            get => (Session["AllTripRatingHistory"] != null)
                    ? (List<List<ExpandoObject>>)Session["AllTripRatingHistory"]
                    : null;
            set => Session["AllTripRatingHistory"] = value;
        }

        protected List<List<ExpandoObject>> _filterRatingData
        {
            get => (Session["FilteredTripRatingHistory"] != null)
                    ? (List<List<ExpandoObject>>)Session["FilteredTripRatingHistory"]
                    : null;
            set => Session["FilteredTripRatingHistory"] = value;
        }

        private string DateFormat
        {
            get
            {
                HiddenField hdnDateFormat = (HiddenField)(Page.Master as PUMA).FindControl("hdnDateFormat");
                if (hdnDateFormat == null) return string.Empty;
                return hdnDateFormat.Value.Replace('D', 'd');
            }
        }

        #endregion

        #region " Page Events "

        protected void Page_Load(object sender, EventArgs e)
        {

            Session["PlayerDashBoard"] = null;
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");
            if (Session["GROUPPERMISSIONS"] == null) { Response.Redirect("Login.aspx"); }
            try
            {
                if (!Page.IsPostBack)
                {
                    _propertyGroups = null;
                    _tripCardDetails = null;
                    _allRatingData = null;
                    _filterRatingData = null;
                    DefaultTripsTab();
                    BindAllDataForTripRatings();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void tripHistryTab_Click(object sender, EventArgs e)
        {
            Session[AppConstants.TRIP_DATA_POINT] = null;
            var linkId = ((LinkButton)sender).ID;
            DefaultTripsTab(linkId);
        }

        protected void lnkSearch_Click(object sender, EventArgs e)
        {
            //TODO
            //SearchTripsAndTripRatings();
        }

        #endregion

        #region " Trip Ratings Function's "

        private void DefaultTripsTab(string linkId = "Default")
        {
            btnPlyrTrpHstry.RemoveCssClass("active");
            btnPlayerRatings.RemoveCssClass("active");
            btnActivityCharts.RemoveCssClass("active");

            switch (linkId)
            {
                case "btnPlyrTrpHstry":
                case "Default":
                    btnPlyrTrpHstry.AddCssClass("active");
                    plyrTripHstry.Visible = true;
                    dvTripPlayerRatings.Visible = false;
                    divPlayerChart.Visible = false;
                    break;
                case "btnPlayerRatings":
                    btnPlayerRatings.AddCssClass("active");
                    plyrTripHstry.Visible = false;
                    dvTripPlayerRatings.Visible = true;
                    divPlayerChart.Visible = false;
                    SearchTripsAndTripRatings();
                    break;
                case "btnActivityCharts":
                    btnActivityCharts.AddCssClass("active");
                    plyrTripHstry.Visible = false;
                    dvTripPlayerRatings.Visible = false;
                    divPlayerChart.Visible = true;
                    ucPlayerChart.LoadCharts();
                    //(new uc_PlayerChart()).LoadCharts();
                    break;
            }
        }

        private void SearchTripsAndTripRatings()
        {
            _tripCardDetails = null;
            _allRatingData = null;
            _filterRatingData = null;
            BindAllDataForTripRatings(true);
        }

        protected decimal GetDecimalFormat(string decimalNo)
        {
            var isNumeric = int.TryParse(decimalNo, out _);

            return isNumeric ? Convert.ToDecimal(decimalNo) : Convert.ToDecimal(decimalNo.Remove(0, 1));
        }

        protected string GetFormatedString(decimal amount, string currency = "$")
        {
            bool isNegative = amount < 0;

            if (isNegative)
            {
                amount = -amount;
            }

            string formattedAmount;
            if (isNegative)
            {
                formattedAmount = $"({currency ?? "$"}{amount})";
            }
            else
            {
                formattedAmount = $"{currency}({Math.Abs(amount)})";
            }

            return formattedAmount;
        }

        private void BindAllDataForTripRatings(bool isSearch = false)
        {
            if (!isSearch)
            {
                BindPropertyGroup();
                BindRatingTypes();
            }
            BindTripDetailCard(isSearch);
            BindTripRatingCards(isSearch);
            ResetTripRatingControls(isSearch);
        }

        private void BindTripDetailCard(bool isSearch)
        {
            try
            {
                if (_tripCardDetails == null || isSearch)
                {
                    DataSet dataset = GetTripRatingData(false);

                    if (dataset.HasData(0))
                    {
                        List<TripCard> tripCardDetails = ConversionHelper.ConvertDataTableToList<TripCard>(dataset.Tables[0]);
                        List<RatingDataPoints> ratingDataPoints = ConversionHelper.ConvertDataTableToList<RatingDataPoints>(dataset.Tables[1]);

                        List<RatingDataPoints> ratingDatas = new List<RatingDataPoints>();

                        foreach (var dtValue in ratingDataPoints)
                        {
                            if (dtValue.Name.IsIn(NOOFRATINGDT, TIMEPLAYEDDT))
                            {
                                ratingDatas.Add(new RatingDataPoints()
                                {
                                    Name = dtValue.Name,
                                    Value = dtValue.Value
                                });
                            }
                            else
                            {
                                decimal negativeVal = Convert.ToDecimal(dtValue.Value);
                                if (Math.Sign(negativeVal).Equals(-1))
                                {
                                    ratingDatas.Add(new RatingDataPoints()
                                    {
                                        Name = dtValue.Name,
                                        Value = GetFormatedString(negativeVal)
                                    });
                                }
                                else
                                {
                                    ratingDatas.Add(new RatingDataPoints()
                                    {
                                        Name = dtValue.Name,
                                        Value = $"${dtValue.Value}"
                                    });
                                }
                            }
                        }


                        TripCardDetails cardDetails = new TripCardDetails()
                        {
                            TripCardData = tripCardDetails,
                            TripDataPoints = ratingDatas.OrderBy(x => x.Name).ToList(),
                        };

                        _tripCardDetails = cardDetails;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTripRatingCards(bool isSearch)
        {
            try
            {
                if (_allRatingData == null || isSearch)
                {
                    DataSet dataset = GetTripRatingData(true);

                    if (dataset.HasData(0))
                    {
                        DataView view = dataset.Tables[0].DefaultView;
                        view.Sort = RATINGDATADESC;
                        DataTable sortedDataTable = view.ToTable();

                        List<List<ExpandoObject>> collectionOfRatings = new List<List<ExpandoObject>>();
                        foreach (DataRow row in sortedDataTable.Rows)
                        {
                            List<ExpandoObject> listOfRating = new List<ExpandoObject>();
                            foreach (DataColumn column in sortedDataTable.Columns)
                            {
                                if (!string.IsNullOrEmpty(row[column].ToString()))
                                {
                                    dynamic ratings = new ExpandoObject();
                                    ratings.HeaderName = column.ColumnName;

                                    if (column.ColumnName.IsIn(CREATEDDATE, ENDDATETIME, GAMEDATE, STARTDATETIME, TRANDATETIME))
                                    {
                                        ratings.HeaderValue = Convert.ToDateTime(row[column].ToString()).ToString(DateFormat);
                                    }
                                    else
                                    {
                                        if (row[column].ToString().Contains("-"))
                                        {
                                            string negativeVal = row[column].ToString();
                                            negativeVal = negativeVal.Replace("-", string.Empty);
                                            ratings.HeaderValue = $"({negativeVal})";
                                        }
                                        else
                                        {
                                            ratings.HeaderValue = row[column].ToString();
                                        }
                                    }

                                    listOfRating.Add(ratings);
                                }
                            }
                            collectionOfRatings.Add(listOfRating);
                        }
                        _allRatingData = collectionOfRatings;
                        _filterRatingData = _allRatingData;
                        dvPaging.Visible = _allRatingData.Count > NOOFRATINGSPERPAGE;
                        if (dvPaging.Visible)
                        {
                            GetPagingNumberFromList(_allRatingData.Count);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void GetPagingNumberFromList(int numberOfRatings)
        {
            if (numberOfRatings > 0)
            {
                int page = numberOfRatings / NOOFRATINGSPERPAGE;
                int remainPage = numberOfRatings % NOOFRATINGSPERPAGE;
                if (remainPage != 0)
                {
                    page++;
                }

                var source = new Dictionary<int, int>();

                for (int i = 2; i < page; i++)
                {
                    source.Add(i - 1, i);
                }

                ddlPaging.DataSource = source;
                ddlPaging.DataValueField = "Key";
                ddlPaging.DataTextField = "Value";
                ddlPaging.DataBind();
                ddlPaging.Items.Insert(0, "Go To Page");
            }
        }
        private DataSet GetTripRatingData(bool isRating)
        {
            long playerId = Convert.ToInt64(Session["PlayerId"]);
            int? tripNumber = string.IsNullOrEmpty(txtTripNumber.Text) ? 0 : Convert.ToInt32(txtTripNumber.Text);
            int? ratingId = string.IsNullOrEmpty(txtRatingId.Text) ? 0 : Convert.ToInt32(txtRatingId.Text);
            DateTime? gamingDate = null;
            if (!string.IsNullOrEmpty(txtGamingDate.Text))
            {
                gamingDate = Convert.ToDateTime(txtGamingDate.Text);
            }
            DataSet dataset = objTripManager.USP_UC_PL_TripHistory_TripRatingList(isRating, playerId, tripNumber, ratingId, gamingDate, StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips, GetAllSelectedPropertyIds(), GetAllSelectedRatingIds());
            return dataset;
        }

        private void ResetTripRatingControls(bool isSearch)
        {
            if (!isSearch)
            {
                txtTripNumber.Text = String.Empty;
                txtRatingId.Text = String.Empty;
                txtGamingDate.Text = String.Empty;
            }
        }

        private void BindPropertyGroup()
        {
            try
            {
                if (_propertyGroups == null || _propertyGroups.Count() == 0)
                {
                    _propertyGroups = ApiHelper.RestApiAccess.GetAllPropertyGroups(true);
                }
                List<PropertyGroups> propertyGroups = _propertyGroups.Where(p => p.Active).ToList();

                ddlPropertyGroup.Items.Clear();
                if (propertyGroups != null && propertyGroups.Count != 0)
                {
                    ddlPropertyGroup.DataSource = propertyGroups.OrderBy(p => p.Name);
                    ddlPropertyGroup.DataTextField = "Name";
                    ddlPropertyGroup.DataValueField = "ID";
                    ddlPropertyGroup.DataBind();

                    foreach (ListItem item in ddlPropertyGroup.Items)
                    {
                        //Select all property default
                        item.Selected = true;

                        if (item.Value != "-1")
                        {
                            List<Ati.Buckets.Models.BO.TripConfiguration.Property> PropertyGroupsProperties = propertyGroups.FirstOrDefault(p => p.ID.Equals(Convert.ToInt32(item.Value)))?.PropertyGroupsProperties;

                            if (PropertyGroupsProperties != null && PropertyGroupsProperties.Count > 0)
                            {
                                var str = String.Join(",", PropertyGroupsProperties.Select(p => p.PropertyName));
                                item.Attributes.Add("title", str);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindRatingTypes()
        {
            try
            {
                List<RatingType> ratingTypes = ApiHelper.RestApiAccess.GetAllRatingsType();
                ratingTypes.RemoveAll(x => x.RatingTypeName == AppConstants.ManSlotRatingType
                || x.RatingTypeName == AppConstants.ManTableRatingType
                || x.RatingTypeName == AppConstants.CardSpendRatingType
                || x.RatingTypeName == AppConstants.VoidTableRatingType
                || x.RatingTypeName == AppConstants.OtherRatingType);

                ddlRatingType.Items.Clear();
                if (ratingTypes != null && ratingTypes.Count != 0)
                {
                    ddlRatingType.DataSource = ratingTypes.OrderBy(p => p.RatingTypeName);
                    ddlRatingType.DataTextField = "RatingTypeName";
                    ddlRatingType.DataValueField = "RatingTypeID";
                    ddlRatingType.DataBind();

                    foreach (ListItem rating in ddlRatingType.Items)
                    {
                        rating.Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<PropertyIds> GetAllSelectedPropertyIds()
        {
            List<PropertyIds> selectedProperties = new List<PropertyIds>();
            var selected = ddlPropertyGroup.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (selected > 0)
            {
                foreach (ListItem item in ddlPropertyGroup.Items)
                {
                    if (item.Selected && long.TryParse(item.Value, out long pgroupId))
                    {
                        var propertyGroup = _propertyGroups.FirstOrDefault(p => p.ID.Equals(pgroupId));
                        if (!selectedProperties.Any(p => p.PropertyId.Equals(propertyGroup.TransactionPropertyGroupID)))
                        {
                            selectedProperties.Add(new PropertyIds()
                            {
                                PropertyId = propertyGroup.TransactionPropertyGroupID,
                            });
                        }
                    }
                }
            }

            return selectedProperties;
        }

        private List<RatingIds> GetAllSelectedRatingIds()
        {
            List<RatingIds> selectedRatings = new List<RatingIds>();
            var selected = ddlRatingType.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (selected > 0)
            {
                foreach (ListItem item in ddlRatingType.Items)
                {
                    if (item.Selected)
                    {
                        RatingIds rating = new RatingIds { RatingId = Convert.ToInt32(item.Value) };
                        selectedRatings.Add(rating);
                    }
                }
            }

            return selectedRatings;
        }

        #endregion

        #region " Paging With Ratings "

        private void GetNextRatingsFromPage(int pageNumber = 0)
        {
            if (pageNumber != 0)
            {
                pageNumber--;
            }

            int pageNo = pageNumber;
            int numberOfObjectsPerPage = NOOFRATINGSPERPAGE;
            List<List<ExpandoObject>> lstKeyValue = new List<List<ExpandoObject>>();
            lstKeyValue = _allRatingData.Skip(numberOfObjectsPerPage * pageNo).Take(numberOfObjectsPerPage).ToList();
            _filterRatingData = lstKeyValue;
        }

        protected void btnFirstTrp_Click(object sender, EventArgs e)
        {
            GetNextRatingsFromPage();
            ddlPaging.SelectedIndex = 0;
            lblFrstTrp.Attributes.Remove("class");
            lblFrstTrp.Attributes.Add("class", "btn paging-active paging-btn");
            lblLstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
            lblNxtTrp.Attributes.Add("class", "btn paging-bg");
        }

        protected void btnLstTrp_Click(object sender, EventArgs e)
        {
            int lastPageNo = ddlPaging.Items.Count + 1;
            GetNextRatingsFromPage(lastPageNo);
            ddlPaging.SelectedIndex = 0;
            lblLstTrp.Attributes.Remove("class");
            lblLstTrp.Attributes.Add("class", "btn paging-active paging-btn");
            lblFrstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
            lblNxtTrp.Attributes.Add("class", "btn paging-bg");
        }

        protected void ddlPaging_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPaging.SelectedIndex != 0)
            {
                GetNextRatingsFromPage(Convert.ToInt32(ddlPaging.SelectedItem.Text));
                lblNxtTrp.Attributes.Remove("class");
                lblNxtTrp.Attributes.Add("class", "btn paging-active");
                lblFrstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
                lblLstTrp.Attributes.Add("class", "btn paging-bg paging-btn");
            }
            if (ddlPaging.SelectedIndex == 0)
                btnFirstTrp_Click(null, null);
        }

        #endregion
    }
}

