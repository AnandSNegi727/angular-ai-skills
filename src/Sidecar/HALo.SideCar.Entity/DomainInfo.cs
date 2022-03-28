using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace HALo.SideCar.Entity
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
