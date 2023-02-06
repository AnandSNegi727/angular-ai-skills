using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class CompDetail
    {
        public string OutletType { get; set; }
        public string CompItem { get; set; }
        public string IssuedDate { get; set; }
        public string IssuedAmount { get; set; }
        public string IssuedBy { get; set; }
        public string Property { get; set; }
        public string OutletName { get; set; }
        public string Status { get; set; }
        public string CompNumber { get; set; }
        public string RedeemedDate { get; set; }
        public string RedeemedAmount { get; set; }
        public string RedeemedBy { get; set; }
        public string CompRemaining { get; set; }
        public string ExpirationDate { get; set; }
        public string VoidedBy { get; set; }
        public string VoidedDate { get; set; }
        public string CompValue { get; set; }
        public string CostToPlayer { get; set; }
        public string Reason { get; set; }
        public string Comments { get; set; }
        public string ActualIssuedAmount { get; set; }
        public string ActualRedeemedAmount { get; set; }
        public string ActualCostToPlayer { get; set; }
        public string ActualCompRemaining { get; set; }
        public bool IsNumericBucket { get; set; }
    }
}
