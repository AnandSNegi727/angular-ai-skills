using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace HALo.SideCar.Entity
{
    [DataContract]
    public class PlayerSurvivorInfo
    {
        [DataMember]
        public long PlayerID { get; set; }

        [DataMember]
        public String UniversalPlayerID { get; set; }
    }
}
