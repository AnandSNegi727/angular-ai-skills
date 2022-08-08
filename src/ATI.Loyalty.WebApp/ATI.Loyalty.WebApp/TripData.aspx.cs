using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.App_Constants;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using CommonShared = ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using System.Reflection;
using Ati.Buckets.Models.BO.TripConfiguration.TripDetailedView;
using ATI.Loyalty.WebApp.Common;
using System.Web.UI;

namespace ATI.Loyalty.WebApp
{
    public partial class TripData : System.Web.UI.Page
    {
        private const string SUCCESS = "SUCCESS";
        private const string ERROR = "ERROR";

        private int SessionUserId => Convert.ToInt32(Session["LoginUserId"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString != null
                && Request.QueryString["tripDataPointType"] != null
                && Char.TryParse(Request.QueryString["tripDataPointType"].ToString(), out char dataPointType))
            {
                ucTripDataPoints.TripDataPointType = dataPointType;
                ucTripDataPoints.SessionUserId = SessionUserId;                

                if (Session[AppConstants.TRIP_DATA_POINT] != null
                    && Session[AppConstants.TRIP_DATA_POINT] is List<TripDataPointUserAttributeMapping>)
                {
                    ucTripDataPoints.TripDataPointUserAttributeMappings = (List<TripDataPointUserAttributeMapping>)Session[AppConstants.TRIP_DATA_POINT];
                }
            }
        }

        protected void BtnSaveDataPoint_Click(object sender, EventArgs e)
        {
            try
            {
                var dataPoints = GetTripDataPointAttributes();
                if (IsValidDataPoints(dataPoints))
                {
                    Session[AppConstants.TRIP_DATA_POINT] = dataPoints;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Success", "Success();", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(ERROR, "Unable to save data points.");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ShowMessage(string type, string message)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = (type.Equals(ERROR)) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
        }

        private List<TripDataPointUserAttributeMapping> GetTripDataPointAttributes()
        {
            List<TripDataPointUserAttributeMapping> lstTripDataPoints = new List<TripDataPointUserAttributeMapping>();
            if (ucTripDataPoints.FindControl("lstDisplay") is ListBox lstBox && lstBox.Items.Count > 0)
            {
                for (byte i = 0; i < lstBox.Items.Count; i++)
                {
                    lstTripDataPoints.Add(new TripDataPointUserAttributeMapping
                    {
                        IsVisibleOnUI = true,
                        SortOrder = (byte)(i + 1),
                        TripDataPointID = Convert.ToByte(lstBox.Items[i].Value),
                        TripDataPointType = CommonShared.GlobalConstants.TRIPDETAILVIEWIDENTIFIER.ToString()
                    });
                }
            }
            return lstTripDataPoints;
        }

        private bool IsValidDataPoints(List<TripDataPointUserAttributeMapping> tripDataPointUserAttributes)
        {
            if (tripDataPointUserAttributes.IsNullOrEmpty())
            {
                ShowMessage(ERROR, "Please select at least one data point.");
                return false;
            }
            return true;
        }

    }
}