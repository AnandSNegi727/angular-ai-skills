using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PromotionEventPrize
    {
        [DataMember]
        public long PromotionEventPrizeID { get; set; }

        [DataMember]
        public long PromotionEventID { get; set; }

        [DataMember]
        public string PrizeName { get; set; }

        [DataMember]
        public string PrizeTypeName { get; set; }

        [DataMember]
        public bool Qualified { get; set; }
    }
}
