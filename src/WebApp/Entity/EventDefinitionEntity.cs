using System;
using System.Collections.Generic;

namespace Entity
{
    [Serializable]
    public class EventDefinitionEntity
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long EarningScheduleID { get; set; }
        public bool RedemptionSameAsEarning { get; set; }
        public long? RedemptionScheduleID { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public List<EventScheduleEntity> EventSchedules { get; set; }
    }
}
