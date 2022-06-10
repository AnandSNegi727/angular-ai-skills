using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    
    public class GiftPointInfo
    {
        public long RowId { get; set; }
        public string TransactionDate { get; set; }
        public decimal GiftPoint { get; set; }
        public long BucketTypeID { get; set; }

        public List<GiftPointEarningTransactions> Transactions { get; set; }
    }

    public class GiftPointEarningTransactions
    {
        public DateTime TransDate { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionTypeName { get; set; }

        public decimal GiftPoint { get; set; }

        public string PropertyName { get; set; }

        public long PropertyId { get; set; }

        public long BucketAdjustmentID { get; set; }

        public bool IsAdjusted { get; set; }

        public string FlexRuleName { get; set; }

        public long BucketTypeID { get; set; }

        public long DetailID { get; set; }
    }
}
