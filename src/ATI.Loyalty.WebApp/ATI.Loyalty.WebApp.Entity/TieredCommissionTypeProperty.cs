using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class TieredCommissionTypeProperty
    {
        /// <summary>
        /// Gets or sets the tieredcommissiontypeid.
        /// </summary>
        /// The tieredcommissiontypeid.
        /// </value>
        public long TieredCommissionTypeID { get; set; }
        /// <summary>
        /// Gets or sets the propertyid.
        /// </summary>
        /// The propertyid.
        /// </value>
        public long PropertyID { get; set; }
        /// <summary>
        /// Gets or sets the active.
        /// </summary>
        /// The active.
        /// </value>
        public bool Active { get; set; }
        /// <summary>
        /// Gets or sets the createdby.
        /// </summary>
        /// The createdby.
        /// </value>
        public string CreatedBy { get; set; }
        /// <summary>
        /// Gets or sets the createddate.
        /// </summary>
        /// The createddate.
        /// </value>
        public DateTime CreatedDate { get; set; }
        /// <summary>
        /// Gets or sets the updatedby.
        /// </summary>
        /// The updatedby.
        /// </value>
        public string UpdatedBy { get; set; }
        /// <summary>
        /// Gets or sets the updateddate.
        /// </summary>
        /// The updateddate.
        /// </value>
        public DateTime UpdatedDate { get; set; }
    }
}
