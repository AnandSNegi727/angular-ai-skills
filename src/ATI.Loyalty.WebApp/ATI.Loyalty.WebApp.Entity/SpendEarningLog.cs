using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class SpendEarningLog
    {

        public long Rowid { get; set; }
        public long RatingID { get; set; }
        public DateTime TransactionDate { get; set; }
        public string UniversalPlayerID { get; set; }
        public string LocationName { get; set; }
        public string LocationCategoryCode { get; set; }
        public decimal TransactionAmount { get; set; }
        public List<SpendEarningLogDetail> SpendEarningLogDetail { get; set; }
    }

    public class SpendEarningLogDetail
    {       
        public string BucketName { get; set; }
        public string RuleName { get; set; }
        public decimal BucketAmount { get; set; }
    }
}
