using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class EventBlockDetailsEntity
    {        
        public string MasterEventName { get; set; }
        public string ScheduleEventName { get; set; }
        public string ScheduleBlockName { get; set; }
        public long EventScheduleBlockID { get; set; }
    }
}
