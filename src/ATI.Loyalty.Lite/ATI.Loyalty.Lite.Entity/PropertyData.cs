using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PropertyData
    {
        [DataMember]
        public long PropertyID { get; set; }
        [DataMember]
        public String PropertyName { get; set; }
    }
}
