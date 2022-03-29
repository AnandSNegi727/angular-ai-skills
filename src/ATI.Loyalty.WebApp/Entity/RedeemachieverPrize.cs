using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class RedeemachieverPrize
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UniversalPlayerID { get; set; }
        public string PrizeName { get; set; }
        public bool Split { get; set; }      
        public long MaxSplit { get; set; }
        public long Template { get; set; }
        public Decimal Amount { get; set; }
        public string PrizeType { get; set; }
        public string AchieverName { get; set; }
        public DateTime ExpireDate { get; set; }
        public bool IsRedeemed { get; set; }
    }
}
