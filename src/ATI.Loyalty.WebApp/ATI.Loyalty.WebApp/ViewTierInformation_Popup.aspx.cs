using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.CommonHelper;

namespace ATI.Loyalty.WebApp
{
    public partial class ViewTierInformation_Popup : System.Web.UI.Page
    {
        TierInfoManager objTierInfoManager = new TierInfoManager();
        long playerID = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["PlayerId"] != null)
                    long.TryParse(Session["PlayerId"].ToString(), out playerID);
                BindTierInfo(playerID);
            }
        }

        #region UserDefined Functions

        private void BindTierInfo(long playerID)
        {
            int? tierBucketID = BucketApiHandler.ApiAccess.GetAllExtendedBuckets(true).SingleOrDefault(obj => obj.IsTierPoints)?.ID;
            BindTierProgressInfo(playerID, tierBucketID);
            BindNextScheduledExpirations(playerID, tierBucketID);

        }

        #endregion

        protected void BtnCancel_Click(object sender, EventArgs e)
        {
            //Response.Redirect("Home.aspx");
        }

        private void BindTierProgressInfo(long playerID, int? tierBucketID)
        {
            try
            {
                DataSet dsTierProgressinfo = new DataSet();
                dsTierProgressinfo = objTierInfoManager.GetTierProgressInfo(playerID, tierBucketID);
                if (dsTierProgressinfo != null)
                {
                    lblCurrentTier.Text = dsTierProgressinfo.Tables[0].Rows[0]["Tier"].ToString();
                    lblPointsToRetain.Text = string.Format("{0:0,0}", dsTierProgressinfo.Tables[0].Rows[0]["PointsToRetainTier"]);
                    var retainDate = String.Format("{0:MM/dd/yyyy}", dsTierProgressinfo.Tables[0].Rows[0]["Expirationdate"]);
                    if (!string.IsNullOrEmpty(retainDate)) { lblPointsToRetain.Text = $"{lblPointsToRetain.Text} by {retainDate}"; }
                    lblTierPoints.Text = string.Format("{0:0,0}", Math.Floor(Convert.ToDecimal(dsTierProgressinfo.Tables[0].Rows[0]["TierPointBalance"])));

                    LblReqTierpoints.Text = string.Format("{0:0,0}", dsTierProgressinfo.Tables[0].Rows[0]["PointsRequiredforNextTier"]);
                    lblPointstoEarn.Text = string.Format("{0:0,0}", dsTierProgressinfo.Tables[0].Rows[0]["PointsToEarnNextTier"]);
                    var pointsEarndate = String.Format("{0:MM/dd/yyyy}", dsTierProgressinfo.Tables[0].Rows[0]["NextTierExpiration"]);
                    if (!string.IsNullOrEmpty(pointsEarndate)) { lblPointstoEarn.Text = $"{lblPointstoEarn.Text} by {retainDate}"; }

                    lblNexttier.Text = dsTierProgressinfo.Tables[0].Rows[0]["NextTierName"].ToString();


                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTierProgress", "ViewTierInformationPopup", ex.Message);

            }
        }

        private void BindNextScheduledExpirations(long playerID, int? tierBucketID)
        {
            try
            {
                DataSet dsScheduledexpirations = new DataSet();
                dsScheduledexpirations = objTierInfoManager.GetTierProgressInfo(playerID, tierBucketID);
                if (dsScheduledexpirations != null)
                {
                    lblNextTierExpDate.Text = String.Format("{0:MM/dd/yyyy}", dsScheduledexpirations.Tables[0].Rows[0]["NextTierExpiration"]);
                    var nextTierExpTime = String.Format("{0:t}", dsScheduledexpirations.Tables[0].Rows[0]["NextTierExpiration"]);

                    if (!string.IsNullOrEmpty(lblNextTierExpDate.Text)
                        && !string.IsNullOrEmpty(nextTierExpTime))
                    {
                        lblNextTierExpDate.Text = $"{lblNextTierExpDate.Text} at {nextTierExpTime}";
                    }

                    lblNextTierPointExpDate.Text = String.Format("{0:MM/dd/yyyy}", dsScheduledexpirations.Tables[0].Rows[0]["NextTierPointExpiration"]);
                    var nextTierPointExpTime = String.Format("{0:t}", dsScheduledexpirations.Tables[0].Rows[0]["NextTierPointExpiration"]);

                    if (!string.IsNullOrEmpty(lblNextTierPointExpDate.Text)
                       && !string.IsNullOrEmpty(nextTierPointExpTime))
                    {
                        lblNextTierPointExpDate.Text = $"{lblNextTierPointExpDate.Text} at {nextTierPointExpTime}";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindNextScheduledExpirations", "ViewTierInformationPopup", ex.Message);

            }
        }
    }
}
