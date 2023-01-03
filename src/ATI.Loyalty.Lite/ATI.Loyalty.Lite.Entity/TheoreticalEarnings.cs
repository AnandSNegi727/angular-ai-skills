using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class TheoreticalEarnings
    {
        [DataMember]
        public long SpendCategoryID { get; set; }
        [DataMember]
        public string SpendCategoryName { get; set; }
        [DataMember]
        public long SpendCategoryRatioID { get; set; }
        [DataMember]
        public long BucketTypeID { get; set; }
        [DataMember]
        public decimal Ratio { get; set; }
        [DataMember]
        public string BucketTypeName { get; set; }
        [DataMember]
        public string BucketTypeDesc { get; set; }
        [DataMember]
        public string Presentation { get; set; }
        [DataMember]
        public string Rounding { get; set; }
        [DataMember]
        public int Precision { get; set; }
        [DataMember]
        public decimal AdjustmentLimit { get; set; }
    }
}
