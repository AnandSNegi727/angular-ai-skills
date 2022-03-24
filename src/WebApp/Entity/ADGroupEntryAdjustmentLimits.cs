using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
   public class ADGroupEntryAdjustmentLimits
    {
        public long ID { get; set; }
        public long? ADGroupID { get; set; }
        public decimal MaxEntryAdjustment { get; set; }
        public bool? Active { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
