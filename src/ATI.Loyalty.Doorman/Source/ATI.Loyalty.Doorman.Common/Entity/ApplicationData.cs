using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Utility.Utilities;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class ApplicationData : BaseResponse
    {
        /// <summary>
        /// Gets or sets the application version.
        /// </summary>
        /// <value>
        /// The application version.
        /// </value>
        public string ApplicationVersion { get; set; }
        /// <summary>
        /// Gets or sets the ad domains.
        /// </summary>
        /// <value>
        /// The ad domains.
        /// </value>
        public List<Domain> ADDomains { get; set; }
        /// <summary>
        /// Gets or sets the reason codes.
        /// </summary>
        /// <value>
        /// The reason codes.
        /// </value>
        public List<DoormanReasonCode> ReasonCodes { get; set; }
        /// <summary>
        /// Gets or sets the locations.
        /// </summary>
        /// <value>
        /// The locations.
        /// </value>
        public List<DoormanLocation> Locations { get; set; }
        
        /// <summary>
        /// Gets or sets the tier display text.
        /// </summary>
        /// <value>
        /// The tier display text.
        /// </value>
        public string TierDisplayText { get; set; }
        
        /// <summary>
        /// Gets or sets the property codes.
        /// </summary>
        /// <value>
        /// The property codes.
        /// </value>
        public List<DoormanProperty> PropCodes { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [nine digit player identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [nine digit player identifier]; otherwise, <c>false</c>.
        /// </value>
        public bool NineDigitPlayerID { get; set; }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyId { get; set; }
    }

}
