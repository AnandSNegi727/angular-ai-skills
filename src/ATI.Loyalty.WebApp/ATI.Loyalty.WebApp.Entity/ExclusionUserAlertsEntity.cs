using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class ExclusionUserAlertsEntity
    {
        public long UserExclusionAlertsID { get; set; }
        public string Name { get; set; }
        public string EmailAddress { get; set; }
        public bool? Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string ExclusionPlansIds { get; set; }
        public List<ExclusionPlanList> ExclusionPlansList { get; set; }
    }
}
