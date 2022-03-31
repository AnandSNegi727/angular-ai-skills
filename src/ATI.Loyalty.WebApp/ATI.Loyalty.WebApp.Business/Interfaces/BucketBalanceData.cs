using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Interface
{
    public class BucketBalanceData
    {
        public String Name { get; set; }
        public bool Active { get; set; }
        public CurrencyTypeEnum CurrencyType { get; set; }
        public decimal Value { get; set; }
        public String Description { get; set; }
    }
}
