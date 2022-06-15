using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class CashBackEarning
    {
        public long RowId { get; set; }
        public string TransactionDate { get; set; }
        public decimal Earned { get; set; }
        public long BucketTypeID { get; set; }

        public List<CashBackEarningTransactions> Transactions { get; set; }
    }

    public class CashBackEarningTransactions
    {
        public DateTime TransDate { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionTypeName { get; set; }

        public decimal Earned { get; set; }

        public string PropertyName { get; set; }

        public long BucketTypeID { get; set; }

        public long DetailID { get; set; }

        public string FlexRuleName { get; set; }
    }
}
