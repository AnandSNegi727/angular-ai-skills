using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class Suffix
    {
        public long SuffixID { get; set; }

        public string SuffixName { get; set; }

        public string SuffixDesc { get; set; }

        public long PropertyID { get; set; }

        public bool Active { get; set; }

        public long SuffixMasterID { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
