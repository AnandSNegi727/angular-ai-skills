using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class TerminalGroupDiscount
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

        public long DiscountID { get; set; }

    }

    public class DiscountTerminalGroupXRef
    {
        public long DiscountId { get; set; }

        public TerminalGroupDiscount terminalGroup { get; set; }
    }

    public class DiscountGroup
    {
        public long TerminalGroupID { get; set; }

        public long DiscountId { get; set; }

        public string DiscountName { get; set; }

        public bool Active { get; set; }

        public string DiscountIDs { get; set; }

        public long PropertyID { get; set; }
    }

    public class DiscountGroupXRef
    {
        public long TerminalGroupID { get; set; }

        public DiscountGroup discountGroup { get; set; }
    }
}
