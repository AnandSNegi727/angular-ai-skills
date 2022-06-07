using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class EventScheduleSearchCriteria
    {
        /// <summary>
        /// Gets or sets the name of the master event.
        /// </summary>
        /// <value>
        /// The name of the master event.
        /// </value>
        public string MasterEventName {get; set;}
        /// <summary>
        /// Gets or sets the master event code.
        /// </summary>
        /// <value>
        /// The master event code.
        /// </value>
	    public string MasterEventCode {get; set;}
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
	    public long? Status{get; set;}
        /// <summary>
        /// Gets or sets the name of the event.
        /// </summary>
        /// <value>
        /// The name of the event.
        /// </value>
	    public string EventName {get; set;}
        /// <summary>
        /// Gets or sets the event code.
        /// </summary>
        /// <value>
        /// The event code.
        /// </value>
	    public string EventCode {get; set;}
        /// <summary>
        /// Gets or sets the event start date.
        /// </summary>
        /// <value>
        /// The event start date.
        /// </value>
	    public DateTime? EventStartDate {get; set;}
        /// <summary>
        /// Gets or sets the event end date time.
        /// </summary>
        /// <value>
        /// The event end date time.
        /// </value>
	    public DateTime? EventEndDateTime {get; set;}
        /// <summary>
        /// Gets or sets the name of the host.
        /// </summary>
        /// <value>
        /// The name of the host.
        /// </value>
	    public string HostName {get; set;}
        /// <summary>
        /// Gets or sets the type of the event.
        /// </summary>
        /// <value>
        /// The type of the event.
        /// </value>
	    public long? EventType {get; set;}
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long? PropertyID { get; set; }
    }
}
