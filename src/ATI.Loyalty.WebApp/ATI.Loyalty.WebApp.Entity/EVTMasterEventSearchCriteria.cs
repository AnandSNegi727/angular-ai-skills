using System;

namespace Entity
{
    public class EVTMasterEventSearchCriteria
    {
        public string MasterEventName { get; set; }

        public string MasterEventCode { get; set; }

        public long EventStatus { get; set; }

        public string EventStatusVal { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public long EventMasterId { get; set; }
    }
}
