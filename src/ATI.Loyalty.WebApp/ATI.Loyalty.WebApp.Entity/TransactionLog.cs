using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class TransactionLog
    {

        public long PayPlusTransactionID { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public string UniversalPlayerID { get; set; }
        public string PropertyName { get; set; }
        public string LocationName { get; set; }
        public string TransactionType { get; set; }
        public decimal TransactionAmount { get; set; }
        public decimal Balance { get; set; }
        

     
    }
}
