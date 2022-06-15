using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class GetCurrentVersionResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether this instance is automatic update enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is automatic update enabled; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsAutoUpdateEnabled { get; set; }

        /// <summary>
        /// Gets or sets the side car client version.
        /// </summary>
        /// <value>
        /// The side car client version.
        /// </value>
        [DataMember]
        public string SideCarClientVersion { get; set; }

        /// <summary>
        /// Gets or sets the update download URL.
        /// </summary>
        /// <value>
        /// The update download URL.
        /// </value>
        [DataMember]
        public string UpdateDownloadURL { get; set; }
    }
}
