using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Entity
{
    public class KioskUrl

    {
        [DataMember]
        public string EncryptedUrl { get; set; }
        [DataMember]
        public string Browser { get; set; }
    }
}
