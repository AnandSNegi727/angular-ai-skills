using System;
using System.Collections.Generic;

namespace Entity
{
    [Serializable]
    public class EventPrizeEntity
    {
        public long ID { get; set; }
        public long EventDefinitionID { get; set; }
        public long PrizeID { get; set; }
        public string PrizeName { get; set; }
        public bool AllowPrint { get; set; }
        public long? PrintTemplateID { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool AllowSingleVoucher { get; set; }
        public List<EventPrizeCriteriaEntity> EventPrizeCriterias { get; set; }

        //For View Mode
        public string EventName { get; set; }
        public string PrintTemplateName { get; set; }
        public string PrizeDescription { get; set; }
    }
}
