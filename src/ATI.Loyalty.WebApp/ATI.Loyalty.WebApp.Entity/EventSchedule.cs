using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class EventSchedule
    {
        /// <summary>
        /// Gets or sets the event schedule identifier.
        /// </summary>
        /// <value>
        /// The event schedule identifier.
        /// </value>
        public long EventScheduleID { get; set; }
        /// <summary>
        /// Gets or sets the name of the event.
        /// </summary>
        /// <value>
        /// The name of the event.
        /// </value>
        public string EventName { get; set; }
        /// <summary>
        /// Gets or sets the event type code.
        /// </summary>
        /// <value>
        /// The event type code.
        /// </value>
        public string EventTypeCode { get; set; }
        /// <summary>
        /// Gets or sets the schedule start time.
        /// </summary>
        /// <value>
        /// The schedule start time.
        /// </value>
        public DateTime ScheduleStartTime { get; set; }
        /// <summary>
        /// Gets or sets the schedule end time.
        /// </summary>
        /// <value>
        /// The schedule end time.
        /// </value>
        public DateTime ScheduleEndTime { get; set; }
        /// <summary>
        /// Gets or sets the type of the event.
        /// </summary>
        /// <value>
        /// The type of the event.
        /// </value>
        public string EventType { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }
        /// <summary>
        /// Gets or sets the name of the host.
        /// </summary>
        /// <value>
        /// The name of the host.
        /// </value>
        public string HostName { get; set; }
        /// <summary>
        /// Gets or sets the schedule status.
        /// </summary>
        /// <value>
        /// The schedule status.
        /// </value>
        public string ScheduleStatus { get; set; }
    }
}
