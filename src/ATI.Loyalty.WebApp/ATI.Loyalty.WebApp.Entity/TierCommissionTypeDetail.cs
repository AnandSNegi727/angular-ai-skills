using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class TierCommissionTypeDetail
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// <value>
        /// The id.
        /// </value>
        public long ID { get; set; }

        /// <summary>
        /// Gets or sets the tiercommissiontypeid.
        /// </summary>
        /// <value>
        /// The tiercommissiontypeid.
        /// </value>
        public long TierCommissionTypeID { get; set; }

        /// <summary>
        /// Gets or sets the minaveragerange.
        /// </summary>
        /// <value>
        /// The minaveragerange.
        /// </value>
        public decimal MinAverageRange { get; set; }

        /// <summary>
        /// Gets or sets the maxaveragerange.
        /// </summary>
        /// <value>
        /// The maxaveragerange.
        /// </value>
        public decimal MaxAverageRange { get; set; }

        /// <summary>
        /// Gets or sets the commissionpercustomer.
        /// </summary>
        /// <value>
        /// The commissionpercustomer.
        /// </value>
        public decimal CommissionPerCustomer { get; set; }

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
