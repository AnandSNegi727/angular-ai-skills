using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace HALo.SideCar.Entity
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
