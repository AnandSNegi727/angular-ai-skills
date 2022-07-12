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

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardTrips : System.Web.UI.Page
    {
        #region " Variables, Properties "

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
            get => (Session["TripRatingHistory"] != null)
                    ? (List<List<ExpandoObject>>)Session["TripRatingHistory"]
                    : null;
            set => Session["TripRatingHistory"] = value;
        }

        private const string BTNCSS = "btn bg-olive";
        private const string BTNCSS_ACTIVE = "btn bg-olive active";
        private const string CLASS = "class";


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
            btnPlyrTrpHstry.RemoveCssClass("active");
            btnPlayerRatings.RemoveCssClass("active");
            btnActivityCharts.RemoveCssClass("active");

            var linkId = ((LinkButton)sender).ID;

            switch (linkId)
            {
                case "btnPlyrTrpHstry":
                    btnPlyrTrpHstry.AddCssClass("active");
                    plyrTripHstry.Visible = true;
                    dvTripPlayerRatings.Visible = false;
                    break;
                case "btnPlayerRatings":
                    btnPlayerRatings.AddCssClass("active");
                    plyrTripHstry.Visible = false;
                    dvTripPlayerRatings.Visible = true;
                    SearchTripsAndTripRatings();
                    break;
                case "btnActivityCharts":
                    btnActivityCharts.AddCssClass("active");
                    plyrTripHstry.Visible = false;
                    dvTripPlayerRatings.Visible = false;
                    break;
            }
        }
        protected void lnkSearch_Click(object sender, EventArgs e)
        {
            SearchTripsAndTripRatings();
        }

        private void SearchTripsAndTripRatings()
        {
            _tripCardDetails = null;
            _allRatingData = null;
            BindAllDataForTripRatings(true);
        }

        #endregion

        #region " Trip Ratings Function's "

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


                        TripCardDetails cardDetails = new TripCardDetails()
                        {
                            TripCardData = tripCardDetails,
                            TripRatingPoint = ratingDataPoints.OrderBy(x => x.Name).ToList(),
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
                        view.Sort = "Rating ID DESC";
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
                                    ratings.HeaderValue = row[column].ToString();
                                    listOfRating.Add(ratings);
                                }
                            }
                            collectionOfRatings.Add(listOfRating);
                        }
                        _allRatingData = collectionOfRatings;
                        dvPaging.Visible = _allRatingData.Count > 4;
                        //GetPagingNumberFromList(_allRatingData.Count);

                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        //TO-DO

        //private void GetPagingNumberFromList(int numberOfRatings)
        //{
        //    if (numberOfRatings > 0)
        //    {
        //        int page = numberOfRatings / 4;
        //        int noOfPage = numberOfRatings % 4;
        //        if (noOfPage != 0)
        //        {
        //            page++;
        //        }
        //    }
        //}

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
            DataSet dataset = objTripManager.USP_UC_PL_TripHistory_TripRatingList(isRating, playerId, tripNumber, ratingId, gamingDate, GetAllSelectedPropertyIds(), GetAllSelectedRatingIds());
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

        private List<Properties> GetAllSelectedPropertyIds()
        {
            List<Properties> selectedProperties = new List<Properties>();
            var selected = ddlPropertyGroup.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            if (selected > 0)
            {
                foreach (ListItem item in ddlPropertyGroup.Items)
                {
                    if (item.Selected && long.TryParse(item.Value, out long pgroupId))
                    {
                        var propertyGroup = _propertyGroups.FirstOrDefault(p => p.ID.Equals(pgroupId));
                        selectedProperties.Add(new Properties()
                        {
                            PropertyID = propertyGroup.TransactionPropertyGroupID,
                        });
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

        #region Paging With Ratings
        protected void btnFirstTrp_Click(object sender, EventArgs e)
        {
            RemovePagingCss();
            lblFrstTrp.Attributes.Add(CLASS, BTNCSS_ACTIVE);
            lblNxtTrp.Attributes.Add(CLASS, BTNCSS);
            lblLstTrp.Attributes.Add(CLASS, BTNCSS);
        }

        protected void btnPreviousTrp_Click(object sender, EventArgs e)
        {
            RemovePagingCss();
            lblFrstTrp.Attributes.Add(CLASS, BTNCSS);
            lblNxtTrp.Attributes.Add(CLASS, BTNCSS);
            lblLstTrp.Attributes.Add(CLASS, BTNCSS);
        }

        protected void btnNxtTrp_Click(object sender, EventArgs e)
        {
            RemovePagingCss();
            lblFrstTrp.Attributes.Add(CLASS, BTNCSS);
            lblNxtTrp.Attributes.Add(CLASS, BTNCSS_ACTIVE);
            lblLstTrp.Attributes.Add(CLASS, BTNCSS);
        }

        protected void btnLstTrp_Click(object sender, EventArgs e)
        {
            RemovePagingCss();
            lblFrstTrp.Attributes.Add(CLASS, BTNCSS);
            lblNxtTrp.Attributes.Add(CLASS, BTNCSS);
            lblLstTrp.Attributes.Add(CLASS, BTNCSS_ACTIVE);
        }

        private void RemovePagingCss()
        {
            lblFrstTrp.Attributes.Remove("class");
            lblNxtTrp.Attributes.Remove("class");
            lblLstTrp.Attributes.Remove("class");
        }

        private void GetNextRatingsFromPage(int pageNumber)
        {
            int numberOfObjectsPerPage = 4;
            var queryResultPage = _allRatingData.Skip(numberOfObjectsPerPage * pageNumber).Take(numberOfObjectsPerPage);
        }

        #endregion

        #endregion
    }
}

