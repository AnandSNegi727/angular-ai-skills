using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class ExchangeLog
    {

        public long Rowid { get; set; }
        public long BucketExchangeID { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public string UniversalPlayerID { get; set; }
        public string EGMCode { get; set; }
        public string FromBucket { get; set; }
        public decimal FromAmount { get; set; }
        public string ToBucket { get; set; }
        public decimal ToAmount { get; set; }
        public List<ExchangeLogDetail> ExchangeLogDetail { get; set; }
    }

    public class ExchangeLogDetail
    {
        public decimal ExchangeRate { get; set; }
        public decimal Base { get; set; }
        public decimal Bonus { get; set; }
        public decimal Total { get; set; }
    }
}
