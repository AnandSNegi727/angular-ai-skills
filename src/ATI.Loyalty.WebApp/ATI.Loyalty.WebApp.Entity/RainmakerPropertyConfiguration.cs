using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class RainmakerPropConfig
    {
        public long PropertyID { get; set; }
        public string PropertyName { get; set; }
        public bool GenerateExtract { get; set; }
        public bool IncludeRetail { get; set; }
        public bool Active { get; set; }
        public string OutputDirectory { get; set; }       
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }     
    }
    public class RainmakerPropConfigGroup
    {
        public long ID { get; set; }
        public string Name { get; set; }       
        public bool Active { get; set; }
        public string PropertyIDs { get; set; }       
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }     
    }
   
}
