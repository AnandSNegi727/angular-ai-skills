using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class LockTypeInfo
    {
        [DataMember]
        public long TierLockTypeID { get; set; }
        [DataMember]
        public string TierLockType { get; set; }
    }

}
