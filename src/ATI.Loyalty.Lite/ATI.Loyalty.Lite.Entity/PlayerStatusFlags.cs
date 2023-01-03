using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class PlayerStatusFlags
    {
        public long FlagTypeID { get; set; }
        public long PlayerId { get; set; }
        public string FlagTypeName { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public string Source { get; set; }
        public long PropertyId { get; set; }
        public string UserID { get; set; }
        public string AuthorizerID { get; set; }
        public DateTime? TransactionDate { get; set; }
    }
}
