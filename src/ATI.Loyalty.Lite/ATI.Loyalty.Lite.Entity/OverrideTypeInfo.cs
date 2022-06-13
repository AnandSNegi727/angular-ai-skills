using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class OverrideTypeInfo
    {
        [DataMember]
        public long OverrideTypeId { set; get; }
        [DataMember]
        public string UpdatedBy { set; get; }
        [DataMember]
        public bool Active { set; get; }
        [DataMember]
        public string OverrideType { set; get; }
        [DataMember]
        public string OverrideTypeDesc { set; get; }
        [DataMember]
        public bool ShowPassword { set; get; }
        [DataMember]
        public bool RequirePassword { set; get; }
        [DataMember]
        public bool ShowReason { set; get; }
        [DataMember]
        public bool RequireReason { set; get; }
        [DataMember]
        public bool ShowComment { set; get; }
        [DataMember]
        public bool RequireComment { set; get; }
        [DataMember]
        public bool IsVisibleSecondaryUserAuthorization { set; get; }
        [DataMember]
        public bool IsActiveSecondaryUserAuthorization { set; get; }
    }
}
