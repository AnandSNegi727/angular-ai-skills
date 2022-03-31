using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace HALo.SideCar.Entity
{
    [DataContract]
    public class HurdleType
    {
        [DataMember]
        public long HurdleTypeId { get; set; }

        [DataMember]
        public string HurdleTypeName { get; set; }
    }
}
