using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class PlayerExclusionData
    {
        public string UniversalPlayerID { get; set; }

        public long DAPPlanID { get; set; }

        public string StatusCode { get; set; }

        public DateTime EffectiveDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public string CreatedBy { get; set; }

        public string CreatedDate { get; set; }

        public string PropertyIDCode { get; set; }

        public string PropertyName { get; set; }

        public long ExclusionPlanID { get; set; }

        public string ExclusionPlanName { get; set; }

        public bool IsVisible { get; set; }

        public bool IsEnable { get; set; }
        public string PropPlanType { get; set; }

    }
}
