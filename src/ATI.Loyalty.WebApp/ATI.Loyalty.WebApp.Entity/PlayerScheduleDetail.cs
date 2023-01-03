using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// PlayerScheduleDetail
    /// </summary>
    public class PlayerScheduleDetail
    {
        /// <summary>
        /// Gets or sets the tour identifier.
        /// </summary>
        /// <value>
        /// The tour identifier.
        /// </value>
        public long TourID { get; set; }
        /// <summary>
        /// Gets or sets the name of the schedule.
        /// </summary>
        /// <value>
        /// The name of the schedule.
        /// </value>
        public string ScheduleName { get; set; }
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }
        /// <summary>
        /// Gets or sets the tour arrival.
        /// </summary>
        /// <value>
        /// The tour arrival.
        /// </value>
        public TimeSpan TourArrival { get; set; }
        /// <summary>
        /// Gets or sets the tour depart.
        /// </summary>
        /// <value>
        /// The tour depart.
        /// </value>
        public TimeSpan TourDepart { get; set; }
    }
}
