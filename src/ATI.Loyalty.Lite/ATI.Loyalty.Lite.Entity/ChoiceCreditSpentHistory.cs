using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
   public  class ChoiceCreditSpentHistory
    {
        [DataMember]
        public DateTime  Time { get; set; }
        [DataMember]
        public string  SpendType { get; set; }
        [DataMember]
        public string  Description { get; set; }
        [DataMember]
        public decimal Amount { get; set; }

    }
}
