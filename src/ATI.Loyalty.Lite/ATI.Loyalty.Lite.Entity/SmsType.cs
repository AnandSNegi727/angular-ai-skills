using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class SmsType
    {
        public long SmsTypeID { get; set; }
        public string SmsTypeName { get; set; }
        public string SmsTypeDesc { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public long PropertyID { get; set; }
    }
}
