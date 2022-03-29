using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Shared.Entities
{
    /// <summary>
    /// 
    /// </summary>
    public class MergeHistory
    {
        /// <summary>
        /// Gets or sets the merge enquiry session identifier.
        /// </summary>
        /// <value>
        /// The merge enquiry session identifier.
        /// </value>
        public long MergeEnquirySessionId { get; set; }
        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        public DateTime TransactionDate { get; set; }
        /// <summary>
        /// Gets the merge information.
        /// </summary>
        /// <value>
        /// The merge information.
        /// </value>
        public string MergeInformation { get { return string.Format("{0} of {1} records merged", 11, 15); } }
        /// <summary>
        /// Gets the job label.
        /// </summary>
        /// <value>
        /// The job label.
        /// </value>
        public string JobLabel
        {
            get
            {
                return string.Format("Job #{0}", MergeEnquirySessionId);
            }
        }

        /// <summary>
        /// Gets the formatted transaction date.
        /// </summary>
        /// <value>
        /// The formatted transaction date.
        /// </value>
        public string FormattedTransactionDate
        {
            get
            {
                return TransactionDate.ToString("MMMM dd, yyyy hh:mm:ss tt"); ;
            }
        }
    }
}
