using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.BUSINESS;
using Infragistics.Web.UI.GridControls;
using System.Text.RegularExpressions;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Common.Shared;
using System.Configuration;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardCompRating_popup : System.Web.UI.Page
    {
        GroupPermissionInfo _objGroupPermission;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PlayerId"] != null)
            {
                int PlayerId = Convert.ToInt32(Session["PlayerId"]);
                int TierDetailId = 0;
                //if (Convert.ToString(Session["TierDetailId"]) != "") TierDetailId = Convert.ToInt32(Session["TierDetailId"]);
                if (Convert.ToString(Request["TierDetailId"]) != "") TierDetailId = Convert.ToInt32(Request["TierDetailId"]);
                //int PlayerId = 20599;
                //int TierDetailId = 561076;

                if (!IsPostBack)
                {
                    BindDataGrid(TierDetailId);
                }

            }
        }

        #region User Define Function

        private void BindDataGrid(int iTierDetailId)
        {
            int iRatingsId = 0;
            String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            try
            {
                var dsTierDetails = new DataSet();
                var objDashBoard = new DashBoardCompEarningsManager();
                dsTierDetails = objDashBoard.GetDashBoardCompEarningsByKey(iTierDetailId);

                if (dsTierDetails != null && dsTierDetails.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsTierDetails.Tables[0].Rows.Count; i++)
                    {
                        Decimal amount = Convert.ToDecimal(dsTierDetails.Tables[0].Rows[i]["Earned"]);
                        dsTierDetails.Tables[0].Rows[i]["Earned"] = NumberFormatterUtil.Format(amount, 3, connString);
                    }

                    wdgTierPointDetails.DataSource = dsTierDetails;
                    wdgTierPointDetails.DataBind();

                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }

                    if (_objGroupPermission.VIEWEARNINGDETAIL)
                    {
                        if (dsTierDetails.Tables[0].Rows[0]["FlexRuleName"] != null)
                        {
                            litRetail.Text = dsTierDetails.Tables[0].Rows[0]["FlexRuleName"].ToString();
                        }
                    }
                }
                if (dsTierDetails != null && dsTierDetails.Tables[0].Rows.Count > 0)
                {
                    if (dsTierDetails.Tables[0].Rows[0]["TransactionType"] != null && dsTierDetails.Tables[0].Rows[0]["RatingID"] != null)
                    {
                        if ((dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "T") 
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "R") 
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "_")
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "2")
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == ";"))
                        {
                            iRatingsId = Convert.ToInt32(dsTierDetails.Tables[0].Rows[0]["RatingID"].ToString());
                            BindRatingsTableGameGrid(iRatingsId);
                        }
                        else if ((dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "S") 
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "M") 
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "~")
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "]"))
                        {
                            iRatingsId = Convert.ToInt32(dsTierDetails.Tables[0].Rows[0]["RatingID"].ToString());
                            BindRatinsSlotGamesGrid(iRatingsId);
                        }
                        else if ((dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "!")
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "4"))
                        {
                            iRatingsId = Convert.ToInt32(dsTierDetails.Tables[0].Rows[0]["RatingID"].ToString());
                            BindRatinsRetailGrid(iRatingsId);
                        }
                        else if ((dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "3")
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "^"))
                        {
                            iRatingsId = Convert.ToInt32(dsTierDetails.Tables[0].Rows[0]["RatingID"].ToString());
                            BindRatinsHotelGrid(iRatingsId);
                        }
                        else if ((dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "5")
                            || (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "N"))
                        {
                            iRatingsId = Convert.ToInt32(dsTierDetails.Tables[0].Rows[0]["RatingID"].ToString());
                            BindRatinsParimutuelGrid(iRatingsId);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "DashBoardTierPointRatings_Popup", ex.Message);

            }
        }

        private void BindRatingsTableGameGrid(int iRatingId)
        {
            try
            {
                DataSet dsRatings = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                dsRatings = objDashBoardTPEarningsManager.GetDashBoardTierPointRatingsTablesGamesGetById(iRatingId);

                if (dsRatings.Tables[0].Rows.Count > 0)
                {
                    wdgRatings.Visible = true;
                    wdgRatings.DataSource = dsRatings;
                    wdgRatings.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatingsTableGameGrid", "DashBoardTierPointRatings_Popup", ex.Message);

            }
        }

        /// <summary>
        /// Binds the ratins slot games grid.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        private void BindRatinsSlotGamesGrid(int iRatingId)
        {
            try
            {
                DataSet dsRatings = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                dsRatings = objDashBoardTPEarningsManager.GetDashBoardTierPointRatingSlotGamesGetById(iRatingId);

                DataTable dtRating = dsRatings.Tables[0];
                if (dtRating.Rows.Count > 0)
                {
                    foreach (DataRow item in dtRating.Rows)
                    {
                        if (item.Field<string>(AppConstants.MGMD_ENABLED) != AppConstants.IS_MGMD_ENABLED)
                        {
                            if (dtRating.Columns.Contains(AppConstants.MGMD_ENABLED))
                            {
                                dtRating.Columns.Remove(AppConstants.GAME_SEQUENCE);
                                dtRating.Columns.Remove(AppConstants.GAME_PAR_PERCENTAGE);
                                dtRating.Columns.Remove(AppConstants.PAYTABLE_ID);
                                dtRating.Columns.Remove(AppConstants.ADDITIONALGAME_ID);
                                dtRating.Columns.Remove(AppConstants.SUBGAME_NUMBER);
                                dtRating.Columns.Remove(AppConstants.SUBGAME_DESCRIPTION);
                                dtRating.Columns.Remove(AppConstants.METER_DENOMINATION);
                                dtRating.Columns.Remove(AppConstants.PLAYED_DENOM_INMONEY);
                                dtRating.Columns.Remove(AppConstants.MGMD_ENABLED);
                            }
                        }
                    }
                    wdgRatings.Visible = true;
                    wdgRatings.DataSource = dsRatings;
                    wdgRatings.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatinsSlotGamesGrid", "DashBoardCompRatings_Popup", ex.Message);

            }
        }

        /// <summary>
        /// Binds the ratins retail grid.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        private void BindRatinsRetailGrid(int iRatingId)
        {
            try
            {
                DataSet dsRatings = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingRetailGetById(iRatingId);

                if (dsRatings.Tables[0].Rows.Count > 0)
                {
                    GetFormattedComments(Convert.ToString(dsRatings.Tables[0].Rows[0]["comments"]));
                    dsRatings.Tables[0].Columns.Remove("comments");
                    wdgRatings.Visible = true;
                    wdgRatings.DataSource = dsRatings;
                    wdgRatings.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatinsRetailGrid", "DashBoardTierPointRatings_Popup", ex.Message);
            }
        }

        /// <summary>
        /// Binds the ratins hotel grid.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        private void BindRatinsHotelGrid(int iRatingId)
        {
            try
            {
                DataSet dsRatings = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingHotelGetById(iRatingId);

                if (dsRatings.Tables[0].Rows.Count > 0)
                {
                    wdgRatings.Visible = true;
                    wdgRatings.DataSource = dsRatings;
                    wdgRatings.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatinsRetailGrid", "DashBoardTierPointRatings_Popup", ex.Message);
            }
        }

        /// <summary>
        /// Binds the ratins parimutuel grid.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        private void BindRatinsParimutuelGrid(int iRatingId)
        {
            try
            {
                DataSet dsRatings = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingParimutuelGetById(iRatingId);

                if (dsRatings.Tables[0].Rows.Count > 0)
                {
                    wdgRatings.Visible = true;
                    wdgRatings.DataSource = dsRatings;
                    wdgRatings.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatinsRetailGrid", "DashBoardTierPointRatings_Popup", ex.Message);
            }
        }

        #endregion

        private void GetFormattedComments(string comment)
        {
            string result = comment;
            if (comment.Contains(@"&#xA;"))
            {
                result = Regex.Replace(comment, @"&#xa;", "<br/>", RegexOptions.IgnoreCase);
            }
            litRetail.Text = result;
        }
    }
}
