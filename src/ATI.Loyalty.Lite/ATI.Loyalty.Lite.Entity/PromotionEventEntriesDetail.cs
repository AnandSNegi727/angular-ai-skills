using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PromotionEventEntriesDetail
    {
        [DataMember]
        public int Earned { get; set; }

        [DataMember]
        public int Awarded { get; set; }

        [DataMember]
        public int TotalEntries { get; set; }

        [DataMember]
        public int Activated { get; set; }

        [DataMember]
        public int Remaining { get; set; }
    }
}
