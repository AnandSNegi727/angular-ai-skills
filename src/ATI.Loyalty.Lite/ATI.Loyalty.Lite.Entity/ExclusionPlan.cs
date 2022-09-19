using System;
using System.Collections.Generic;

namespace ATI.Loyalty.Lite.Entity
{
    [Serializable]
    public class ExclusionPlan
    {
        /// <summary>
        /// Gets or sets the exclusion plan identifier.
        /// </summary>
        /// <value>
        /// The exclusion plan identifier.
        /// </value>
        public long? ExclusionPlanId { get; set; }
        /// <summary>
        /// Gets or sets the name of the exclusion plan.
        /// </summary>
        /// <value>
        /// The name of the exclusion plan.
        /// </value>
        public string ExclusionPlanName { get; set; }
        /// <summary>
        /// Gets or sets the exclusion plan description.
        /// </summary>
        /// <value>
        /// The exclusion plan description.
        /// </value>
        public string ExclusionPlanDescription { get; set; }
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public long? Value { get; set; }
        /// <summary>
        /// Gets or sets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public bool? Active { get; set; }

        /// <summary>
        /// Gets or sets the active text.
        /// </summary>
        /// <value>
        /// The active text.
        /// </value>
        public string ActiveText { get; set; }

        /// <summary>
        /// Gets or sets the timeframe.
        /// </summary>
        /// <value>
        /// The timeframe.
        /// </value>
        public string Timeframe { get; set; }
        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>
        /// The priority.
        /// </value>
        public int Priority { get; set; }
        /// <summary>
        /// Gets or sets the sort order.
        /// </summary>
        /// <value>
        /// The sort order.
        /// </value>
        public int SortOrder { get; set; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { get; set; }
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public string CreatedBy { get; set; }
        /// <summary>
        /// Gets or sets the property.
        /// </summary>
        /// <value>
        /// The property.
        /// </value>
        public string Property { get; set; }
        /// <summary>
        /// Gets or sets the expiration.
        /// </summary>
        /// <value>
        /// The expiration.
        /// </value>
        public string Expiration { get; set; }
        /// <summary>
        /// Gets or sets the selected property.
        /// </summary>
        /// <value>
        /// The selected property.
        /// </value>
        public int SelectedProperty { get; set; }
        /// <summary>
        /// Gets or sets the selected code.
        /// </summary>
        /// <value>
        /// The selected code.
        /// </value>
        public int SelectedCode { get; set; }
        /// <summary>
        /// Gets or sets the created property identifier.
        /// </summary>
        /// <value>
        /// The created property identifier.
        /// </value>
        public long? CreatedPropertyID { get; set; }
        /// <summary>
        /// Gets or sets the property detail.
        /// </summary>
        /// <value>
        /// The property detail.
        /// </value>
        public List<PropertyDetails> propertyDetail { get; set; }

        /// <summary>
        /// Gets or sets the restrictions.
        /// </summary>
        /// <value>
        /// The restrictions.
        /// </value>
        public List<Restriction> Restrictions { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public string StartDate { get; set; }
        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the operation.
        /// </summary>
        /// <value>
        /// The operation.
        /// </value>
        public string Operation { get; set; }

        public string ValidateComments { get; set; }

        public long? ReasonCodeId { get; set; }

        public bool? PasswordEntered { get; set; }
        public bool IsRemovable { get; set; }
        public string Comment { get; set; }

        public string Authorizer { get; set; }
        public bool IsViewButtonVisible { get; set; }
        public bool IsEditButtonVisible { get; set; }
        public long TimePeriodId { get; set; }
        public string TimePeriod { get; set; }
        public long TimeValue { get; set; }
        public bool? IsEdit { get; set; }
        public string ExclusionPlanNameIds { get; set; }
        public short? ExclusionPlanNameId { get; set; }
        public string ExclusionPlanNameString { get; set; }
        public string ExcludedPropertyIds { get; set; }
        public string ExcludedPropertyNames { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public DateTimeOffset TransactionDTO { get; set; }
        public string StatusCode { get; set; }
    }

    [Serializable]
    public class PropertyDetails
    {
        public long PropertyCode { get; set; }
        public long StatusCode { get; set; }
        public bool IsSave { get; set; }
        public long DapPlanId { get; set; }
        public string CorpProp { get; set; }

    }
}
