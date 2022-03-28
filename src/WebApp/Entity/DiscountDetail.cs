using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
     public class DiscountDetail
    {
        public string DiscountName { get; set; }
        public long DiscountID { get; set; }

        public long DiscountHistoryID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal FlatAmount { get; set; }
        public decimal Percentage { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string Property { get; set; }
        public string Status { get; set; }
        public string OutletID { get; set; }
        public string RevenueCenter { get; set; }
        public string TerminalID { get; set;}
        public string UserID { get; set; }
    }
}
