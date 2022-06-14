using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class PhoneType
    {
        public long PhoneTypeID { get; set; }
        public string PhoneTypeName { get; set; }
        public string PhoneTypeDesc { get; set; }
        public long PropertyID { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public long PhoneTypeMasterID { get; set; }
    }
}
