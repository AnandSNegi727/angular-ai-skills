using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class RedeemPrize
    {
        public long PromoEventPrizeID { get; set; }
        public string PlayerID { get; set; }
        public DateTime RedeemDate { get; set; }
        public string KioskID { get; set; }
        public int Status { get; set; }
        public long QualifiedPrizeID { get; set; }
        public Decimal RedeemedValue { get; set; }
        public string RedeemedBy { get; set; }
    }
}
