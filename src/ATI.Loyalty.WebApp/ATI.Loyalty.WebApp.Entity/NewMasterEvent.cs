using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class NewMasterEvent
    {
        public long MasterEventID { get; set; }

        public string MasterEventName { get; set; }

        public string MasterEventCode { get; set; }

        public string MasterEventDesc { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public long EventStatusID { get; set; }

        public long OfferLevelID { get; set; }

        public long OfferID { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public string UpdatedBy { get; set; }

        public long EventMasterID { get; set; }
    }
}

