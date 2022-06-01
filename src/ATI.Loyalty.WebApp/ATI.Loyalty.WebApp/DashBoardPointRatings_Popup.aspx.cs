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

namespace ATI.Loyalty.WebApp
{
    // NOT IN USE
    public partial class DashBoardPointRatings_Popup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PlayerId"] != null)
            {
                int PlayerId = Convert.ToInt32(Session["PlayerId"]);
                string TierDetail = "";
                //if (Convert.ToString(Session["TierDetailId"]) != "") TierDetail = Session["TierDetailId"].ToString();
                if (Convert.ToString(Request["TierDetailId"]) != "") TierDetail = Request["TierDetailId"];               
                if (!IsPostBack)
                {
                    BindDataGrid(TierDetail);
                }
               
            }
        }

        #region User Define Function

        private void BindDataGrid(string iTierDetail)
        {
            int iRatingsId = 0;
            try
            {
                DataSet dsTierDetails = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                dsTierDetails = objDashBoardTPEarningsManager.GetDashBoardPointDetailGetById(iTierDetail);
                string[] sArray = iTierDetail.Split('|');
                string buckettypeid = sArray.Length > 1 ? sArray[1] : "2";
                BoundDataField headercolumn;
                headercolumn = (BoundDataField)wdgTierPointDetails.Columns.FromKey("Earned");
                headercolumn.Header.Tooltip = buckettypeid == "2" ? Global.DisplayName.DisplayNameCashbackPoints : Global.DisplayName.DisplayNameComps;
                headercolumn.Header.Text = buckettypeid == "2" ? Global.DisplayName.DisplayNameCashbackPoints : Global.DisplayName.DisplayNameComps;

                if (dsTierDetails.Tables[0].Rows.Count > 0)
                {
                    wdgTierPointDetails.DataSource = dsTierDetails;
                    wdgTierPointDetails.DataBind();                    
                }
                if (dsTierDetails.Tables[0].Rows.Count > 0)
                {
                    if (dsTierDetails.Tables[0].Rows[0]["TransactionType"] != null && dsTierDetails.Tables[0].Rows[0]["RatingID"] != null)
                    {
                        if ((dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "T") || 
                            (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "R") || 
                            (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "_") ||
                            (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == "2") || 
                            (dsTierDetails.Tables[0].Rows[0]["TransactionType"].ToString() == ";"))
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
                    wdgRatingView.Visible = true;
                    wdgRatingView.DataSource = dsRatings;
                    wdgRatingView.DataBind();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatingsTableGameGrid", "DashBoardTierPointRatings_Popup", ex.Message);

            }
        }

        private void BindRatinsSlotGamesGrid(int iRatingId)
        {
            try
            {
                DataSet dsRatings = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                dsRatings = objDashBoardTPEarningsManager.GetDashBoardTierPointRatingSlotGamesGetById(iRatingId);

                if (dsRatings.Tables[0].Rows.Count > 0)
                {
                    wdgRatingView.Visible = true;
                    wdgRatingView.DataSource = dsRatings;
                    wdgRatingView.DataBind();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatinsSlotGamesGrid", "DashBoardTierPointRatings_Popup", ex.Message);

            }
        }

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
                    wdgRatingView.Visible = true;
                    wdgRatingView.DataSource = dsRatings;
                    wdgRatingView.DataBind();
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
                    wdgRatingView.Visible = true;
                    wdgRatingView.DataSource = dsRatings;
                    wdgRatingView.DataBind();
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
                    wdgRatingView.Visible = true;
                    wdgRatingView.DataSource = dsRatings;
                    wdgRatingView.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindRatinsRetailGrid", "DashBoardTierPointRatings_Popup", ex.Message);
            }
        }

        private void GetFormattedComments(string comment)
        {
            string result = comment;            
            if (comment.Contains(@"&#xA;"))
            {
                result = Regex.Replace(comment, @"&#xa;", "<br/>", RegexOptions.IgnoreCase);                    
            }
            litRetail.Text = result;
        }  

      

        #endregion
    }
}
