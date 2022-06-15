using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PlayerHost 
    {
        [DataMember]
        public  int HostId { get; set; }

        [DataMember]
        public string HostFirstName { get; set; }

        [DataMember]
        public string HostType { get; set; }

        [DataMember]
        public string HostLocation { get; set; }

        [DataMember]
        public long HostPropertyId { get; set; }

        [DataMember]
        public long HostTypeId { get; set; }

        [DataMember]
        public bool IsPrimary { get; set; }

        [DataMember]
        public bool CurrentStatus { get; set; }

        [DataMember]
        public bool IsEnabled { get; set; }
    }
}
