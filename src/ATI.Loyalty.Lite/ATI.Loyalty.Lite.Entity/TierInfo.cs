using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class TierInfo
    {
        [DataMember]
        public long? TierId{ get; set; }
        [DataMember]
        public String  TierName { get; set; }
        [DataMember]
        public Decimal?   TierThreshold { get; set; }
        [DataMember]
        public bool?  AutoPromote { get; set; }
        [DataMember]
        public bool?  AutoDemote { get; set; }
        [DataMember]
        public bool?  InvitationOnly { get; set; }
        [DataMember]
        public bool?  Visible { get; set; }
        [DataMember]
        public bool?  Active { get; set; }
        [DataMember]
        public int? SortOrder { get; set; }
        [DataMember]
        public string  CreatedBy { get; set; }
        [DataMember]
        public DateTime?  CreatedDate { get; set; }
        [DataMember]
        public string  UpdatedBy { get; set; }
        [DataMember]
        public DateTime? UpdatedDate { get; set; }


    }

    [DataContract]
    public class TierName
    {
        [DataMember]
        public string  Tiername { get; set; }
    }

    [DataContract]
    public class TierImageInfo
    {
        [DataMember]
        public long ID { get; set; }

        [DataMember]
        public long TierID { get; set; }

        [DataMember]
        public byte[] BigImage { get; set; }

        [DataMember]
        public byte[] SmallImage { get; set; }

        [DataMember]
        public bool Active { get; set; }

        [DataMember]
        public string CreatedBy { get; set; }

        [DataMember]
        public string UpdatedBy { get; set; }

    }


}
