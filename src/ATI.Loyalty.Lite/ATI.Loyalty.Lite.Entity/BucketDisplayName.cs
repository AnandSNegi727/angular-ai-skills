using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class BucketDisplayName
    {
        [DataMember]
        public long ID { get; set; }
        [DataMember]
        public long BucketTypeID { get; set; }
        [DataMember]
        public string BucketName { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string BucketTypeName { get; set; }
        [DataMember]
        public string Presentation { get; set; }
        [DataMember]
        public string Rounding { get; set; }
        [DataMember]
        public int Precision { get; set; }

        public string GetValue(double num)
        {
            string format = string.Format("{{0:{0}{1}}}", Presentation == "C" ? "C" : "N", Precision);

            if (Rounding == "T")
            {
                return string.Format(format, Truncate(num, Precision));
            }
            else
            {
                return string.Format(format, num);
            }
        }

        public double Truncate(double value, int digits)
        {
            double mult = System.Math.Pow(10.0, digits);
            return System.Math.Truncate(value * mult) / mult;
        }
    }

    [DataContract]
    public class DisplayStatus
    {

        [DataMember]
        public string StatusCode { get; set; }
        [DataMember]
        public string Status { get; set; }
    }

    [DataContract]
    public class ConfigSubBucketDisplayName
    {
        [DataMember]
        public string DisplayNameBase { get; set; }
        [DataMember]
        public string DisplayNameBonus { get; set; }
        [DataMember]
        public string DisplayNamePromotional { get; set; }
    }
}
