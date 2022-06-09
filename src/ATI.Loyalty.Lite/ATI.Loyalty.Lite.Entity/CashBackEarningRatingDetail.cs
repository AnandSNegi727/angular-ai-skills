using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class CashBackEarningRating
    {
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeDesc { get; set; }
        public decimal Earned { get; set; }
        public long RatingId { get; set; }
        public string PropertyName { get; set; }
        public string FlexRuleName { get; set; }
    }

    

    
    public class TierPointEarningRating
    {
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeDesc { get; set; }
        public decimal Earned { get; set; }
        public long RatingId { get; set; }
        public string PropertyName { get; set; }
        public string FlexRuleName { get; set; }
    }
}
