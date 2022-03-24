using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    [Serializable]
    public class PointMultiplierScheduleDetail
    {
          public long ScheduleId {get;set;}
          public long PointMultiplierID {get;set;}
          public DateTime? StartDate {get;set;}
          public DateTime? StartTime {get;set;}
          public DateTime?  EndDate {get;set;}
          public DateTime? EndTime {get;set;}
          public DateTime? MonStartTime {get;set;}
          public DateTime? MonEndTime {get;set;}
          public bool? MonAllDay {get;set;}
          public DateTime? TueStartTime {get;set;}
          public DateTime? TueEndTime {get;set;}
          public bool? TueAllDay {get;set;}
          public DateTime? WedStartTime {get;set;}
          public DateTime? WedEndTime {get;set;}
          public bool? WedAllDay {get;set;}
          public DateTime? ThuStartTime {get;set;}
          public DateTime? ThuEndTime {get;set;}
          public bool? ThuAllDay {get;set;}
          public DateTime? FriStartTime {get;set;}
          public DateTime? FriEndTime {get;set;}
          public bool? FriAllDay {get;set;}
          public DateTime? SatStartTime {get;set;}
          public DateTime? SatEndTime {get;set;}
          public bool? SatAllDay {get;set;}
          public DateTime? SunStartTime {get;set;}
          public DateTime? SunEndTime {get;set;}
          public bool? SunAllDay {get;set;}
          public bool? ScheduleByDay {get;set;}
          public bool? IsMonday {get;set;}
          public bool? IsTuesday {get;set;}
          public bool? IsWednesday {get;set;}
          public bool? IsThursday {get;set;}
         public bool? IsFriday {get;set;}
         public bool? IsSaturday {get;set;}
         public bool? IsSunday {get;set;} 
         public string CreatedBy { get; set; }
         public DateTime? CreatedDate { get; set; }
         public string UpdatedBy { get; set; }
         public DateTime? UpdatedDate { get; set; }


    }



}
