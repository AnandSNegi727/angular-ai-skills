using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.WebApp.Entity
{
    public class ExclusionPlanUpdateRequest
    {
        public long? ExclusionPlanId { get; set; }
        public long? PropertyId { get; set; }
        public long PatronId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DBAction DbAction { get; set; }
        public bool Active { get; set; }
        public string LoggedInUser { get; set; }
        public string Authorizer { get; set; }
        public bool IsEdit { get; set; }
        public string PlanNameIds { get; set; }
        public string Comment { get; set; }
        public short? PlanNameId { get; set; }
    }
}
