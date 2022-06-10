using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class EventLogInfo
    {
        [DataMember]
        public string  MethodName { get; set; }
        [DataMember]
        public string  Message { get; set; }
    }
}
