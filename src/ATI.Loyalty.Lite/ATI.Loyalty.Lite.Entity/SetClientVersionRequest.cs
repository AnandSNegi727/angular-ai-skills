using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class SetClientVersionRequest
    {
        /// <summary>
        /// Gets or sets the client version.
        /// </summary>
        /// <value>
        /// The client version.
        /// </value>
        [DataMember]
        public string ClientVersion { get; set; }

        /// <summary>
        /// Gets or sets the client ip address.
        /// </summary>
        /// <value>
        /// The client ip address.
        /// </value>
        [DataMember]
        public string ClientIPAddress { get; set; }

        /// <summary>
        /// Gets or sets the client workstation identifier.
        /// </summary>
        /// <value>
        /// The client workstation identifier.
        /// </value>
        [DataMember]
        public string ClientWorkstationId { get; set; }
    }
}
