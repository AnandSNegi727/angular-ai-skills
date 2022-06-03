using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class TourSearchCriteria
    {
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// Gets or sets the arrival time.
        /// </summary>
        /// <value>
        /// The arrival time.
        /// </value>
        public TimeSpan? ArrivalTime { get; set; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime? EndDate { get; set; }
        /// <summary>
        /// Gets or sets the depart time.
        /// </summary>
        /// <value>
        /// The depart time.
        /// </value>
        public TimeSpan? DepartTime { get; set; }
        /// <summary>
        /// Gets or sets the confirm.
        /// </summary>
        /// <value>
        /// The confirm.
        /// </value>
        public long? Confirm { get; set; }
        /// <summary>
        /// Gets or sets the carrier.
        /// </summary>
        /// <value>
        /// The carrier.
        /// </value>
        public string Carrier { get; set; }
        /// <summary>
        /// Gets or sets the agreement.
        /// </summary>
        /// <value>
        /// The agreement.
        /// </value>
        public string Agreement { get; set; }
        /// <summary>
        /// Gets or sets the operator.
        /// </summary>
        /// <value>
        /// The operator.
        /// </value>
        public string Operator { get; set; }
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}
