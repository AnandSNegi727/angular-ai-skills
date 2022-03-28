using System;

namespace OasisLoyalty.UniMergeService.Shared.Entities
{
    /// <summary>
    /// Merge Transaction Details
    /// </summary>
    public class MergeTransactionDetail
    {
        /// <summary>
        /// Gets or sets the merge action identifier.
        /// </summary>
        /// <value>
        /// The merge action identifier.
        /// </value>
        public long MergeActionId { get; set; }

        /// <summary>
        /// Gets or sets the merge enquiry session identifier.
        /// </summary>
        /// <value>
        /// The merge enquiry session identifier.
        /// </value>
        public long MergeEnquirySessionId { get; set; }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public int PropertyId { get; set; }

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the victim player identifier.
        /// </summary>
        /// <value>
        /// The victim player identifier.
        /// </value>
        public long VictimPlayerId { get; set; }

        /// <summary>
        /// Gets or sets the survivor player identifier.
        /// </summary>
        /// <value>
        /// The survivor player identifier.
        /// </value>
        public long SurvivorPlayerId { get; set; }

        /// <summary>
        /// Gets or sets the long status.
        /// </summary>
        /// <value>
        /// The long status.
        /// </value>
        public string LongStatus { get; set; }

        /// <summary>
        /// Gets or sets the outbound transaction identifier.
        /// </summary>
        /// <value>
        /// The outbound transaction identifier.
        /// </value>
        public long OutboundTransactionId { get; set; }

        /// <summary>
        /// Gets or sets the reason comment.
        /// </summary>
        /// <value>
        /// The reason comment.
        /// </value>
        public string ReasonComment { get; set; }

        /// <summary>
        /// Gets or sets the row status.
        /// </summary>
        /// <value>
        /// The row status.
        /// </value>
        public string RowStatus { get; set; }

        /// <summary>
        /// Gets or sets the transaction date time.
        /// </summary>
        /// <value>
        /// The transaction date time.
        /// </value>
        public DateTimeOffset TransactionDateTime { get; set; }

        /// <summary>
        /// Gets or sets the last updated date time.
        /// </summary>
        /// <value>
        /// The last updated date time.
        /// </value>
        public DateTime LastUpdatedDateTime { get; set; }

        /// <summary>
        /// Gets or sets the merge detail identifier.
        /// </summary>
        /// <value>
        /// The merge detail identifier.
        /// </value>
        public long MergeDetailID { get; set; }

        /// <summary>
        /// Gets or sets the reference entity.
        /// </summary>
        /// <value>
        /// The reference entity.
        /// </value>
        public string ReferenceEntity { get; set; }

        /// <summary>
        /// Gets or sets the reference identifier.
        /// </summary>
        /// <value>
        /// The reference identifier.
        /// </value>
        public long ReferenceID { get; set; }

        /// <summary>
        /// Gets or sets the manual retry count.
        /// </summary>
        /// <value>
        /// The manual retry count.
        /// </value>
        public long ManualRetryCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance can retry.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance can retry; otherwise, <c>false</c>.
        /// </value>
        public bool CanRetry { get; set; }

        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the victim universal player identifier.
        /// </summary>
        /// <value>
        /// The victim universal player identifier.
        /// </value>
        public string VictimUniversalPlayerID { get; set; }

        /// <summary>
        /// Gets or sets the survivor universal player identifier.
        /// </summary>
        /// <value>
        /// The survivor universal player identifier.
        /// </value>
        public string SurvivorUniversalPlayerID { get; set; }

        /// <summary>
        /// Gets or sets the action description.
        /// </summary>
        /// <value>
        /// The action description.
        /// </value>
        public string ActionDescription { get; set; }

        /// <summary>
        /// Gets or sets the mass merge identifier.
        /// </summary>
        /// <value>
        /// The mass merge identifier.
        /// </value>
        public int MassMergeId { get; set; }

        public string CreatedBy { get; set; }      



    }
}
