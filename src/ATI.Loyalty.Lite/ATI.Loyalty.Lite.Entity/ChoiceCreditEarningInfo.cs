using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class ChoiceCreditEarningInfo
    {
        [DataMember]
        public string  PlayerID { get; set; }
        [DataMember]
        public string  DateTime { get; set; }
        [DataMember]
        public Decimal Amount { get; set; }
        [DataMember]
        public string  RatingID { get; set; }

    }


}
