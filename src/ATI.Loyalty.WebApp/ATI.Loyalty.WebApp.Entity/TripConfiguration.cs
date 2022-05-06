using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class TripConfiguration
    {
        /// <summary>
        /// Gets or sets the trip identifier.
        /// </summary>
        /// <value>
        /// The trip identifier.
        /// </value>
        public long TripID { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the inactivity days.
        /// </summary>
        /// <value>
        /// The inactivity days.
        /// </value>
        public long InactivityDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="TripConfiguration"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use gaming date].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use gaming date]; otherwise, <c>false</c>.
        /// </value>
        public bool UseGamingDate { get; set; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public DateTime UpdatedDate { get; set; }

        /// <summary>
        /// Gets or sets the sort order.
        /// </summary>
        /// <value>
        /// The sort order.
        /// </value>
        public long SortOrder { get; set; }

        /// <summary>
        /// Gets or sets the maximum days.
        /// </summary>
        /// <value>
        /// The maximum days.
        /// </value>
        public long MaxDays { get; set; }

        /// <summary>
        /// Gets or sets the trip events.
        /// </summary>
        /// <value>
        /// The trip events.
        /// </value>
        public List<TripEvents> TripEvents { get; set; }

        /// <summary>
        /// Gets or sets the properties.
        /// </summary>
        /// <value>
        /// The properties.
        /// </value>
        public List<Property> Properties { get; set; }

        public List<AdjustBalanceBuckets> BucketsBalances { get; set; }


        public string EventsIds { get; set; }

        public string PropertyIds { get; set; }

        public string buckets { get; set; }

        public long TripTypeID { get; set; }

        public bool CloseAtCheckout { get; set; }
        public long MenuId { get; set; }

        public string TripTypeName { get; set; }
    }
}
