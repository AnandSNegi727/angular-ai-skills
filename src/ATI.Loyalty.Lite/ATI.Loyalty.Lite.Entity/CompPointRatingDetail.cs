using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class CompPointRating
    {
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeDesc { get; set; }
        public decimal Earned { get; set; }
        public long RatingId { get; set; }
        public string PropertyName { get; set; }
    }

    public class CompPointRatingDetail
    {
        public string CheckNumber { get; set; }

        public string RetailOutletID { get; set; }

        public string IssueEmployee { get; set; }

        public string StoreDescription { get; set; }

        public decimal RoomAmount { get; set; }

        public decimal FoodAmount { get; set; }

        public decimal BeverageAmount { get; set; }

        public decimal TransportationAmount { get; set; }

        public decimal SpaAmount { get; set; }

        public decimal RetailAmount { get; set; }

        public decimal MiscAmount { get; set; }

        public decimal Tax { get; set; }

        public decimal Tip { get; set; }

        public string Comments { get; set; }

    }
    
    

    public class CompPointEarningRating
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
