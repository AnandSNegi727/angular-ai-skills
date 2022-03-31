using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class LocationGroupItem
    {
        public long LocationGroupID { get; set; }
        public string GroupName { get; set; }
        public long LocationGroupItemID { get; set; }
        public string LocationName { get; set; }
        public long LocationID { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
       
              
    }
}
