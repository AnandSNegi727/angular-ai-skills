using System;

namespace Entity
{
    [Serializable]
    public class EventPrizeCriteriaTypeEntity
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string ListQuery { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
