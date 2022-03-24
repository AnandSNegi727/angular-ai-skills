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
    public class ExternalPlayerFlag
    {
        /// <summary>
        /// Gets or sets the type of the external flag.
        /// </summary>
        /// <value>
        /// The type of the external flag.
        /// </value>
        public String ExternalFlagType { get; set; }
        /// <summary>
        /// Gets or sets the external flag.
        /// </summary>
        /// <value>
        /// The external flag.
        /// </value>
        public String ExternalFlag { get; set; }
        /// <summary>
        /// Gets or sets the external flag value.
        /// </summary>
        /// <value>
        /// The external flag value.
        /// </value>
        public String ExternalFlagValue { get; set; }
    }
}
