using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class OfferReasonCode
    {

        [DataMember]
        public long ReasonCodeId { get; set; }
        [DataMember]
        public string Reason { get; set; }

    }
}
