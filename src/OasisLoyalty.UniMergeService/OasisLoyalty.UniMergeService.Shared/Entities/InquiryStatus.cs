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
    public class InquiryStatus
    {
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyID { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the long status.
        /// </summary>
        /// <value>
        /// The long status.
        /// </value>
        public string LongStatus { get; set; }

        /// <summary>
        /// Gets or sets the trans identifier.
        /// </summary>
        /// <value>
        /// The trans identifier.
        /// </value>
        public long TransID { get; set; }
    }
}
