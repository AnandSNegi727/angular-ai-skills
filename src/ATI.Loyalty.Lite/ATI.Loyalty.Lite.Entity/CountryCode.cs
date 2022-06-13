using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class CountryCode
    {
        public long CountryCodeID { get; set; }
        public string CountryCodeName { get; set; }
        public string CountryName { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public long CountryCodeMasterID { get; set; }
        public long PropertyID { get; set; }
        public int DefaultCountry { get; set; }
    }
}
