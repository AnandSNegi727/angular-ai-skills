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
    public class ConfigInfo
    {
        /// <summary>
        /// Gets or sets a value indicating whether [universal merge only].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [universal merge only]; otherwise, <c>false</c>.
        /// </value>
        public bool UniversalMergeOnly { get; set; }
        /// <summary>
        /// Gets or sets the merge screen expire time.
        /// </summary>
        /// <value>
        /// The merge screen expire time.
        /// </value>
        public Int32 MergeScreenExpireTime { get; set; }
        /// <summary>
        /// Gets or sets the duration of the merge inquiry.
        /// </summary>
        /// <value>
        /// The duration of the merge inquiry.
        /// </value>
        public Int32 MergeInquiryDuration { get; set; }
        /// <summary>
        /// Gets or sets the display name of the tier.
        /// </summary>
        /// <value>
        /// The display name of the tier.
        /// </value>
        public string TierDisplayName { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [nine digit player identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [nine digit player identifier]; otherwise, <c>false</c>.
        /// </value>
        public bool AccountDigitConversion { get; set; }
        /// <summary>
        /// Gets or sets the victim player not found.
        /// </summary>
        /// <value>
        /// The victim player not found.
        /// </value>
        public string VictimPlayerNotFound { get; set; }
        /// <summary>
        /// Gets or sets the survivor player not found.
        /// </summary>
        /// <value>
        /// The survivor player not found.
        /// </value>
        public string SurvivorPlayerNotFound { get; set; }
        /// <summary>
        /// Gets or sets the maximum manual retry count.
        /// </summary>
        /// <value>
        /// The maximum manual retry count.
        /// </value>
        public long MaximumManualRetryCount { get; set; }
    }
}
