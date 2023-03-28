using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class GroupManagement
    {
        public short GroupMasterID { get; set; }
        public string GroupName { get; set; }
        public string GroupTypeName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool? Active { get; set; }
        public string ContactName { get; set; }        
    }
}
