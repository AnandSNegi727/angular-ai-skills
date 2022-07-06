using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.BulkUpdateUtility.Helper
{
    public static class TimeZoneHelper
    {
        public static DateTime GetUniverseDateTime(DateTime dateTimeToBeConverted)
        {
            return TimeZoneInfo.ConvertTime(dateTimeToBeConverted, TimeZoneInfo.FindSystemTimeZoneById(App.UniverseProperty.TimeZone));
        }
    }
}
