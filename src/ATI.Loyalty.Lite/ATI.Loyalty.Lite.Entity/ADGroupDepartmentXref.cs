using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class ADGroupDepartmentXref
    {
        [DataMember]
        public long DepartmentID { get; set; }
        [DataMember]
        public String Name { get; set; }
    }
}
