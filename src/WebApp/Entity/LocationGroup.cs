using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class LocationGroup
    {
        public long LocationGroupID { get; set; }
        public string GroupName { get; set; }    
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string LocationIDs { get; set; }
        public bool IsSelected { get; set; }
        public List<LocationGroupItem> lstLocationGroupItem { get; set; }
    }
}
