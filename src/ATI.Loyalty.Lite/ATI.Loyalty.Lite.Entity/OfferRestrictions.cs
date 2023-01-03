using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class OfferRestrictions
    {
        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public string Details { get; set; }
    }
}
