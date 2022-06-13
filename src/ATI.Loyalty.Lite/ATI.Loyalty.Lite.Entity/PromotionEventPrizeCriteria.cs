using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PromotionEventPrizeCriteria
    {
        [DataMember]
        public long PrizeCriteriaID { get; set; }

        [DataMember]
        public string PrizeCriteriaName { get; set; }

        [DataMember]
        public decimal CriteriaValue { get; set; }

        [DataMember]
        public bool Qualified { get; set; }

        [DataMember]
        public string QualifiedString { get; set; }

        [DataMember]
        public decimal Earned { get; set; }

        [DataMember]
        public decimal Remaining { get; set; }
    }
}
