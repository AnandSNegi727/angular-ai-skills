using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class EmailType
    {
        public long EmailTypeID { get; set; }
        public string EmailTypeName { get; set; }
        public string EmailTypeDesc { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public long PropertyID { get; set; }
        public long EmailTypeMasterID { get; set; }
    }
}
