using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class ChoiceCreditSpendHistory
    {
        public long PlayerID { set; get; }
        public DateTime RedeemDate { set; get; }
        public string SpendType { set; get; }
        public string SpendInfo { set; get; }
        public decimal RedeemAmount { set; get; }
    }
}
