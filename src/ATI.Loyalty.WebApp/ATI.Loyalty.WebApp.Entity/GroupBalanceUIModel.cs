using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    public class GroupBalanceUIModel
    {
        public DateTime TransactionDateTime { get; set; }
        public string UniversalPlayerID { get; set; }
        public string PropertyName { get; set; }        
        public string TransactionType { get; set; }
        public string TransactionAmount { get; set; }
        public string AvailableBalance { get; set; }
        public string Status { get; set; }
        public string TransactionAmountToolTip { get; set; }
        public string AvailableBalanceToolTip { get; set; }
        public long TransactionID { get; set; }
        public long PropertyID { get; set; }
        public bool IsVoid { get; set; }
    }
}
