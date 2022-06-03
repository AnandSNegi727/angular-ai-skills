using System;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// TierCommissionType
    /// </summary>
    public class TierCommissionType
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// <value>
        /// The id.
        /// </value>
        public long ID { get; set; }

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
        /// Gets or sets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public bool? Active { get; set; }

        /// <summary>
        /// Gets or sets the createdby.
        /// </summary>
        /// <value>
        /// The createdby.
        /// </value>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the createddate.
        /// </summary>
        /// <value>
        /// The createddate.
        /// </value>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets the updatedby.
        /// </summary>
        /// <value>
        /// The updatedby.
        /// </value>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// Gets or sets the updateddate.
        /// </summary>
        /// <value>
        /// The updateddate.
        /// </value>
        public DateTime UpdatedDate { get; set; }
    }
}
