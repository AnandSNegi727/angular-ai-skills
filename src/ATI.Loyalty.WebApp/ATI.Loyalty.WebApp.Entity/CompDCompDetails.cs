using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class CompDCompDetails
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
        public string VoideddBy { get; set; }
        public string VoidedDate { get; set; }
        public decimal CompValue { get; set; }
        public decimal CostToPlayer { get; set; }
        public string Reason { get; set; }
        public string Comments { get; set; }

    }
}
