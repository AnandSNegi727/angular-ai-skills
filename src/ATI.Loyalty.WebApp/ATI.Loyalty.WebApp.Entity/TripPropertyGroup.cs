using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class TripPropertyGroup
    {
        public long TripPropertyGroupID { get; set; }
        public string TripPropertyGroupName { get; set; }
        public string TripPropertyGroupDescription { get; set; }
        public bool IsActiveTripPropertyGroup { get; set; }
        public List<Property> PropertyIds { get; set; }
        public int UserId { get; set; }
        public long MenuId { get; set; }
    }
}
