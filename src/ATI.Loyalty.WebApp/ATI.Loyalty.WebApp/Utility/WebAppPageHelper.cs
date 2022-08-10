using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Utils
{
    /// <summary>
    /// Placeholder for page helper methods
    /// </summary>
    public static class WebAppPageHelper
    {
        /// <summary>
        /// Modifies GameParPercentage and CalcTheoPct values on basis of permission when data fields are returned column wise
        /// </summary>
        /// <param name="dsRatings"></param>
        /// <param name="groupPermission"></param>
        public static void ModifyRatingDataUsingGroupPermissionColumnWise(DataSet dsRatings, GroupPermissionInfo groupPermission)
        {
            if (groupPermission != null)
            {
                string gameParPercentage = "GameParPercentage";
                string calcTheoPct = "CalcTheoPct";
                string fixedValue = "0.00";

                bool modifyGameParPercent = !groupPermission.GAMEPARPERCENTAGE && dsRatings.Tables[0].Columns.Contains(gameParPercentage);
                bool modifycalcTheoPct = !groupPermission.CALCTHEOPCT && dsRatings.Tables[0].Columns.Contains(calcTheoPct);

                if (modifyGameParPercent || modifycalcTheoPct)
                {
                    for (int i = 0; i < dsRatings.Tables[0].Rows.Count; i++)
                    {
                        if (modifyGameParPercent)
                        {
                            dsRatings.Tables[0].Rows[i][gameParPercentage] = fixedValue;
                        }
                        if (modifycalcTheoPct)
                        {
                            dsRatings.Tables[0].Rows[i][calcTheoPct] = fixedValue;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// /// Modifies GameParPercentage and CalcTheoPct values on basis of permission when data fields are returned row wise
        /// </summary>
        /// <param name="dsRatings"></param>
        /// <param name="groupPermission"></param>
        public static void ModifyRatingDataUsingGroupPermissionRowWise(DataSet dsRatings, GroupPermissionInfo groupPermission)
        {
            if (groupPermission != null)
            {
                string gameParPercentage = "GameParPercentage";
                string calcTheoPct = "CalcTheoPct";
                string fixedValue = "0.00";
                string name = "Name";
                string value = "Value";

                bool modifyGameParPercent = !groupPermission.GAMEPARPERCENTAGE;
                bool modifycalcTheoPct = !groupPermission.CALCTHEOPCT;

                if (modifyGameParPercent || modifycalcTheoPct)
                {
                    for (int i = 0; i < dsRatings.Tables[0].Rows.Count; i++)
                    {
                        if (modifyGameParPercent && string.Equals(Convert.ToString(dsRatings.Tables[0].Rows[i][name]), gameParPercentage, StringComparison.InvariantCultureIgnoreCase))
                        {
                            dsRatings.Tables[0].Rows[i][value] = fixedValue;
                        }
                        else if (modifycalcTheoPct && string.Equals(Convert.ToString(dsRatings.Tables[0].Rows[i][name]), calcTheoPct, StringComparison.InvariantCultureIgnoreCase))
                        {
                            dsRatings.Tables[0].Rows[i][value] = fixedValue;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets Local Property Datetime
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        public static DateTime GetPropertyDateTime(long propertyId)
        {
            return TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);
        }

        public static string GetTimeSpan(double duration)
        {
            TimeSpan t = TimeSpan.FromSeconds(duration);
            string formatedTime = string.Format("{0:D2}:{1:D2}:{2:D2}", ((t.Days * 24) + t.Hours), t.Minutes, t.Seconds);
            return formatedTime;
        }

        public static bool IsDataPointInExist(this List<TripDataPointUserAttributeMapping> configTripDataPoints, List<TripDataPoints> allDataPoints, string dataPointName)
        {
            bool isDataPointExists = false;
            if (configTripDataPoints.IsNullOrEmpty() && allDataPoints.IsNullOrEmpty()) return false;
            foreach (var item in configTripDataPoints)
            {
                isDataPointExists = allDataPoints.Any(p => p.TripDataPointID.Equals(item.TripDataPointID) && p.TripDataPointName.Equals(dataPointName));
                if (isDataPointExists) break;
            }
            return isDataPointExists;
        }

    }
}
