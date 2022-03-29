using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace HALo.SideCar.Entity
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
