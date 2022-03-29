using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Shared.Entities
{
    public class MergeEnquiryHistory
    {
        /// <summary>
        /// Gets or sets the merge enquiry session identifier.
        /// </summary>
        /// <value>
        /// The merge enquiry session identifier.
        /// </value>
        public long MergeEnquirySessionId { get; set; }

        /// <summary>
        /// Gets or sets the transaction date time.
        /// </summary>
        /// <value>
        /// The transaction date time.
        /// </value>
        public DateTimeOffset TransactionDateTime { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the victim player universal identifier.
        /// </summary>
        /// <value>
        /// The victim player universal identifier.
        /// </value>
        public string VictimPlayerUniversalId { get; set; }

        /// <summary>
        /// Gets or sets the victim player identifier.
        /// </summary>
        /// <value>
        /// The victim player identifier.
        /// </value>
        public long VictimPlayerId { get; set; }

        /// <summary>
        /// Gets or sets the survivor player universal identifier.
        /// </summary>
        /// <value>
        /// The survivor player universal identifier.
        /// </value>
        public string SurvivorPlayerUniversalId { get; set; }

        /// <summary>
        /// Gets or sets the survivor player identifier.
        /// </summary>
        /// <value>
        /// The survivor player identifier.
        /// </value>
        public long SurvivorPlayerId { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the mass merge identifier.
        /// </summary>
        /// <value>
        /// The mass merge identifier.
        /// </value>
        public long MassMergeId { get; set; }

        /// <summary>
        /// Gets a value indicating whether this instance is mass merge record.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is mass merge record; otherwise, <c>false</c>.
        /// </value>
        public bool IsMassMergeRecord
        {
            get { return MassMergeId > 0; }
        }

        /// <summary>
        /// Gets or sets the actual transaction date time.
        /// </summary>
        /// <value>
        /// The actual transaction date time.
        /// </value>
        public DateTime ActualTransactionDateTime
        {
            get
            {
                return TransactionDateTime.LocalDateTime;
            }
        }

        /// <summary>
        /// Gets the formatted actual transaction date time.
        /// </summary>
        /// <value>
        /// The formatted actual transaction date time.
        /// </value>
        public string FormattedActualTransactionDateTime
        {
            get
            {
                return string.Format("{0:g}", TransactionDateTime.LocalDateTime);
            }
        }
    }
}
