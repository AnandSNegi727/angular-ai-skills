using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class PropertyDAPPlanEntity
    {
        public long? StatusCodeId { get; set; }
        public long? PropertyID { get; set; }
        public string StatusCode { get; set; }
        public int DaysValid{get;set;}
        public int Priority{get;set;}
        public string StatusCodeDesc { get; set; }
        public bool IsLocalExclusion { get; set; }
        public bool? Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
