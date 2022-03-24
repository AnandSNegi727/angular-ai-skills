using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.PlayerArchiveModels
{
    public class PlayerArchivingSchedule
    {
        public int PlayerArchivingScheduleID { get; set; }
        public int PlayerArchivingRuleID { get; set; }
        public int ScheduleTypeID { get; set; }
        public DateTime? ScheduleDate { get; set; }
        public DateTime ScheduleTime { get; set; }
        public int Frequency { get; set; }
        public String Value { get; set; }
        public int ScheduleMonth { get; set; }
        public int UserID { get; set; }
        public int MenuID { get; set; }
    }
}
