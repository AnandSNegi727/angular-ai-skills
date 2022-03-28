using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class BucketAwardTransaction
    {
        public long ID { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public string PropertyName { get; set; }
        public string Amount { get; set; }
        public DateTime GamingDate { get; set; }
        public string Location { get; set; }
        public bool EGM { get; set; }

        public string CurrencySymbol { get; set; }
    }
}
