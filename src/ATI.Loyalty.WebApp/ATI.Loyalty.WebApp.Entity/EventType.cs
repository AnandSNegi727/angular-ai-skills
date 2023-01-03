using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class EventType
    {
        /// <summary>
        /// Gets or sets the event type identifier.
        /// </summary>
        /// <value>
        /// The event type identifier.
        /// </value>
        public long EventTypeID { get; set; }
        /// <summary>
        /// Gets or sets the type of the event.
        /// </summary>
        /// <value>
        /// The type of the event.
        /// </value>
        public string EventTypeName { get; set; }
    }
}
