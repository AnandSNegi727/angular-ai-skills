using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PlayerHostDetail  
    {
        [DataMember]
        public PlayerHost PlayerHost { get; set; }

        [DataMember]
        public string MiddleName { get; set; }

        [DataMember]
        public string LastName { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public string Url { get; set; }

        [DataMember]
        public string OfficeTelephoneNumber { get; set; }

        [DataMember]
        public string MobileNumber { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public byte[] Photo { get; set; }

        [DataMember]
        public string Extension { get; set; }
    }
}
