using BUSINESS.Manager;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ViewAvailableDiscountDetail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ResetControls();
                if (Session["DiscountID"] != null)
                {
                    GetDiscountDetails(Convert.ToInt64(Session["DiscountID"].ToString()));
                }
            }
        }

        private void ResetControls()
        {
            txtDiscountAmount.Text = string.Empty;
   
            txtDiscountDescription.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtDiscountAmount.Text = string.Empty;
            txtDiscountPercentage.Text = string.Empty;
            txtRanking.Text = string.Empty;
            txtProperty.Text = string.Empty;
            txtUsers.Text = string.Empty;
            txtMaxAmount.Text = string.Empty;
            txtDays.Text = string.Empty;
            txtRevenueCentre.Text = string.Empty;
            txtDiscountCriteria.Text = string.Empty;
        }
        private void GetDiscountDetails(long DiscountID)
        {
            DiscountManager dsManager = new DiscountManager();
            DiscountPromotion dsDetails = new DiscountPromotion();
            dsDetails = dsManager.GetDiscountPromotionDetail(DiscountID);
            if (dsDetails != null)
            {
                txtDiscountName.Text = dsDetails.Name;
                txtDiscountDescription.Text = dsDetails.Description;
                txtStartDate.Text = dsDetails.StartDate.ToString();
                txtEndDate.Text = dsDetails.EndDate.ToString();
                txtDiscountAmount.Text = Math.Round(dsDetails.Amount,2).ToString();
                txtDiscountPercentage.Text = Math.Round(dsDetails.Percentage,2).ToString();
                txtRanking.Text = dsDetails.SortOrder.ToString();
                txtProperty.Text = dsDetails.Properties;
                if(dsDetails.DailyUsage != 0){
                    txtUsers.Text = dsDetails.DailyUsage.ToString();
                }
                else if (dsDetails.WeeklyUsage != 0)
                {
                    txtUsers.Text = dsDetails.WeeklyUsage.ToString();
                }
                else if (dsDetails.MaximumUsage != 0)
                {
                    txtUsers.Text = dsDetails.MaximumUsage.ToString();
                }
                
                txtMaxAmount.Text = dsDetails.DailyMaximum.ToString();
                txtDays.Text = GetDays(dsDetails);
                txtRevenueCentre.Text = dsDetails.RevenueCentre;
                if (dsDetails.DiscountCriteria != null && dsDetails.DiscountCriteria.Count > 0)
                {
                    txtDiscountCriteria.Text = GetDiscountCriteria(dsDetails.DiscountCriteria);
                }

                string title = string.Format("Discount Details - [ {0} ]", dsDetails.Name);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SetGrandParentElementValue", "SetGrandParentElementValue('" + title + "');", true);
            }
        }

        private string GetDiscountCriteria(List<string> discountCriteria)
        {
            StringBuilder builder = new StringBuilder();
            foreach (string criteria in discountCriteria)
            {
                builder.Append(criteria).Append(",");
            }
            return builder.ToString().TrimEnd(','); 
        }
        private string GetDays(DiscountPromotion ds)
        {
            List<string> lstDays = new List<string>();
            StringBuilder builder = new StringBuilder();

            if (ds.IsActiveMonday)
                lstDays.Add("Monday");
            if (ds.IsActiveTuesday)
                lstDays.Add("Tuesday");
            if (ds.IsActiveWednesday)
                lstDays.Add("Wednesday");
            if (ds.IsActiveThursday)
                lstDays.Add("Thursday");
            if (ds.IsActiveFriday)
                lstDays.Add("Friday");
            if (ds.IsActiveSaturday)
                lstDays.Add("Saturday");
            if (ds.IsActiveSunday)
                lstDays.Add("Sunday");

            foreach(string day in lstDays)
            {
                
                builder.Append(day).Append(",");
            }
            return builder.ToString().TrimEnd(',');
        }
    }
}