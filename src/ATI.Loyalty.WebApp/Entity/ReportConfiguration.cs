using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class ReportConfiguration
    {
        /// <summary>
        /// Gets or sets the report identifier.
        /// </summary>
        /// <value>
        /// The report identifier.
        /// </value>
        public long ReportID { get; set; }
        /// <summary>
        /// Gets or sets the name of the report.
        /// </summary>
        /// <value>
        /// The name of the report.
        /// </value>
        public string ReportName { get; set; }
        /// <summary>
        /// Gets or sets the report description.
        /// </summary>
        /// <value>
        /// The report description.
        /// </value>
        public string ReportDescription { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ReportConfiguration"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { get; set; }
    }
}
