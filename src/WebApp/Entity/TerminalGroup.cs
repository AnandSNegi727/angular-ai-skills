using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class TerminalGroup
    {
        public long TerminalGroupID { get; set; }

        public string GroupName { get; set; }

        public long PropertyID { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public string TerminalIDs { get; set; }

        public long OfferID { get; set; }

        public long? CompID { get; set; }
    }

    public class OfferTerminalGroupXRef
    {
        public long OfferMasterId { get; set; }

        public TerminalGroup terminalGroup { get; set; }
    }

    public class OfferGroup
    {
        public long TerminalGroupID { get; set; }

        public long OfferMasterId { get; set; }

        public string OfferName { get; set; }

        public bool Active { get; set; }

        public string OfferIDs { get; set; }

        public long PropertyID { get; set; }
    }

    public class OfferGroupXRef
    {
        public long TerminalGroupID { get; set; }

        public OfferGroup offerGroup { get; set; }
    }
}
