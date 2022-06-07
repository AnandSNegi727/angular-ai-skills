using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// EventStatus
    /// </summary>
    public class EventStatus
    {
        /// <summary>
        /// Gets or sets the event status identifier.
        /// </summary>
        /// <value>
        /// The event status identifier.
        /// </value>
        public long EventStatusID { get; set; }
        /// <summary>
        /// Gets or sets the event status.
        /// </summary>
        /// <value>
        /// The event status.
        /// </value>
        public string EventStatusName { get; set; }
    }
}
