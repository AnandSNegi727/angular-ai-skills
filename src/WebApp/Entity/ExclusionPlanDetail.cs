using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class ExclusionPlansDetail
    {
        public long ExlusionID { get; set; }
        public string ExclusionPlanName { get; set; }
        public string Property { get; set; }
        public string Expiration { get; set; }
        public int Priority { get; set; }
        public bool? Active { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
