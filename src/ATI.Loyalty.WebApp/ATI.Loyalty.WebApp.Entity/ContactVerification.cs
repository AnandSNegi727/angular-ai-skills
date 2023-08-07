using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class ContactVerification
    {
        public string ReferenceNumber { get; set; }
        public string Type { get; set; }
        public string CurrentAddress { get; set; }
        public string SuggestedAddress { get; set; }
        public string Remark { get; set; }
        public string ResultCode { get; set; }
    }
}
