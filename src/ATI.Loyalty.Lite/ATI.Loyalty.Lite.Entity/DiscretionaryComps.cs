using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    public class DiscretionaryComps
    {
        [DataMember]
        public long CompDetailId { get; set; }

        [DataMember]
        public DateTime TransactionDate { get; set; }

        [DataMember]
        public DateTime GamingDate { get; set; }

        [DataMember]
        public string PropertyDescription { get; set; }

        [DataMember]
        public string OutletDescription { get; set; }

        [DataMember]
        public string CompDescription { get; set; }

        [DataMember]
        public string CompStatus { get; set; }

        [DataMember]
        public decimal CompAmount { get; set; }

        [DataMember]
        public decimal CompCost { get; set; }

        [DataMember]
        public string Type { get; set; }

        [DataMember]
        public bool Voidable { get; set; }

        [DataMember]
        public string VoidableVisible { get; set; }
    }
    
}
