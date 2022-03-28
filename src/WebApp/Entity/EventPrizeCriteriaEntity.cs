using System;

namespace Entity
{
    [Serializable]
    public class EventPrizeCriteriaEntity
    {
        public long ID { get; set; }
        public long EventDefinitionPrizeID { get; set; }
        public long EventCriteriaTypeID { get; set; }
        
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public string ListQuery { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsMarkedForDeletion { get; set; }

        //For View Mode
        public string EventCriteriaTypeName { get; set; }
    }
}
