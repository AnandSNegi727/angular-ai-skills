using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class DomainInfo
    {
        [DataMember]
        public String DomainName { get; set; }
        [DataMember]
        public long  DomainId { get; set; }
    }

}
