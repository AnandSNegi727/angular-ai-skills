using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ATI.Loyalty.WebApp.Enums
{
    public enum DateFilter
    {
        /// <summary>
        /// Month to date
        /// </summary>
        MTD = 1,
        /// <summary>
        /// The past month
        /// </summary>
        PastMonth = 2,
        /// <summary>
        /// The past two months
        /// </summary>
        PastTwoMonths = 3,

        /// <summary>
        /// The past Three months
        /// </summary>
        PastThreeMonths = 4,
        /// <summary>
        /// The past six months
        /// </summary>
        PastSixMonths = 5,
        /// <summary>
        /// The Year To Date
        /// </summary>
        YTD = 6,
        /// <summary>
        /// The past year
        /// </summary>
        PastYear = 7,
        /// <summary>
        /// The past Two year
        /// </summary>
        PastTwoYear = 8,
        /// <summary>
        /// Life to date
        /// </summary>
        LTD = 9,
        /// <summary>
        /// The custom
        /// </summary>
        Custom = 10
    }
}