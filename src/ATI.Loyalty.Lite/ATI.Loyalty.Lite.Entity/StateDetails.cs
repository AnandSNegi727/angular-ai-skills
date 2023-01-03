using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class StateDetails
    {
        [DataMember]
        public long  StateCodeId { get; set; }
        [DataMember]
        public String  StateCode { get; set; }
        [DataMember]
        public string  StateCodeDesc { get; set; }
    }
}
