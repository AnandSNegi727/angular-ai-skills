using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class TransactionLimitValidate
    {
        [DataMember]
        public bool allowed { get; set; }
        [DataMember]
        public String notAllowedMessage { get; set; }
    }
}
