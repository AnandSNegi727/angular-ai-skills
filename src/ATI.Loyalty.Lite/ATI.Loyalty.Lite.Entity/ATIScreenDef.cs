using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class ATIScreenDef
    {
        [DataMember]
        public long ATIScreenDefid { get; set; }
        [DataMember]
        public string ProcessName { get; set; }
        [DataMember]
        public string ParentWindowTitle { get; set; }
        [DataMember]
        public string PlayerIDRegEx { get; set; }
        [DataMember]
        public string ClassName { get; set; }
        [DataMember]
        public string WindowRoute { get; set; }

    }
}
