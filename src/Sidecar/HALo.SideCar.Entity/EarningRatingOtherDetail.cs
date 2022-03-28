using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HALo.SideCar.Entity
{
    public class EarningRatingOtherDetail
    {
        public long RatingID { get; set; }
        public decimal Handle { get; set; }
        public decimal Winnings { get; set; }
        public int BetCount { get; set; }
        public decimal TotalTheoWin { get; set; }
    }
}
