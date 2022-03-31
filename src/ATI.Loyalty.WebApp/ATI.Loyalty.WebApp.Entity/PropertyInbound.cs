using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class PropertyInbound
    {
        public long PropertyID { get; set; }
        public string PropertyName { get; set; }
        public bool EnableInboundTrans { get; set; }
        public decimal MaxValueInbound { get; set; }
        public string ServiceURL { get; set; }
        public string TransactionSpendFile { get; set; }
        public long InboundConfigID { get; set; }

    }

    public class PropertyOutbound
    {
        public long OutboundConfigID { get; set; }
        public long PropertyID { get; set; }
        public string PropertyName { get; set; }
        public bool EnableOutboundTrans { get; set; }
        public decimal MaxValueOutbound { get; set; }
        public decimal AllowedForOutBound { get; set; }
    }
}
