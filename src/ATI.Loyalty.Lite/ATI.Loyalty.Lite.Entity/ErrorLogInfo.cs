using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class ErrorLogInfo
    {
        [DataMember]
        public DateTime LogDate { get; set; }
        [DataMember]
        public String LogType { get; set; }
        [DataMember]
        public String SourceType { get; set; }
        [DataMember]
        public String LogMessage { get; set; }
        [DataMember]
        public bool Active { get; set; }

    }

}
