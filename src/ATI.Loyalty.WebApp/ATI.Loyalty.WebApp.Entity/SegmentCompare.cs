using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class SegmentCompare
    {
        /// <summary>
        /// Gets or sets the segment identifier.
        /// </summary>
        /// <value>
        /// The segment identifier.
        /// </value>
        public long SegmentID { get; set; }
        /// <summary>
        /// Gets or sets the name of the segment.
        /// </summary>
        /// <value>
        /// The name of the segment.
        /// </value>
        public string SegmentName { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="SegmentCompare"/> is status.
        /// </summary>
        /// <value>
        ///   <c>true</c> if status; otherwise, <c>false</c>.
        /// </value>
        public bool Status { get; set; }
        /// <summary>
        /// Gets or sets to segment identifier.
        /// </summary>
        /// <value>
        /// To segment identifier.
        /// </value>
        public long? ToSegmentID { get; set; }
    }
}
