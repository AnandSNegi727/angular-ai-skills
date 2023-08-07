using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class GroupModel
    {
        public int GroupMasterID { get; set; }
        public string GroupName { get; set; }
        public string GroupTypeName { get; set; }
        public string ContactName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Status { get; set; }
        public bool Active { get; set; }
        public int GroupBenefitID { get; set; }
    }
}
