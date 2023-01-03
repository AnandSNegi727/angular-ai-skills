using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class Interest
    {
        [DataMember]
        public long ID { get; set; }       
        [DataMember]
        public long InterestCategoryID { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public bool Active { get; set; }
    }
}
