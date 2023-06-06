using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class ContactVerificationStatus
    {
        public byte Id { get; set; }
        public string StatusName { get; set; }
        public string StatusDesc { get; set; } 
    }
}
