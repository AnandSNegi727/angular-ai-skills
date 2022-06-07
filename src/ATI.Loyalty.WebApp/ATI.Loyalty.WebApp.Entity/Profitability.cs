using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// Profitability
    /// </summary>
    public class ProfitabilityDetails
    {
        /// <summary>
        /// Gets or sets the name of the schedule.
        /// </summary>
        /// <value>
        /// The name of the schedule.
        /// </value>
        public string ScheduleName { get; set; }
        /// <summary>
        /// Gets or sets the operator.
        /// </summary>
        /// <value>
        /// The operator.
        /// </value>
        public string Operator { get; set; }
        /// <summary>
        /// Gets or sets the carrier.
        /// </summary>
        /// <value>
        /// The carrier.
        /// </value>
        public string Carrier { get; set; }
        /// <summary>
        /// Gets or sets the start date arrival time.
        /// </summary>
        /// <value>
        /// The start date arrival time.
        /// </value>
        public string StartDateArrivalTime { get; set; }
        /// <summary>
        /// Gets or sets the end date depart time.
        /// </summary>
        /// <value>
        /// The end date depart time.
        /// </value>
        public string EndDateDepartTime { get; set; }
        /// <summary>
        /// Gets or sets the slot coin in.
        /// </summary>
        /// <value>
        /// The slot coin in.
        /// </value>
        public string SlotCoinIn { get; set; }
        /// <summary>
        /// Gets or sets the slot jackpots.
        /// </summary>
        /// <value>
        /// The slot jackpots.
        /// </value>
        public string SlotJackpots { get; set; }
        /// <summary>
        /// Gets or sets the slot theo win.
        /// </summary>
        /// <value>
        /// The slot theo win.
        /// </value>
        public string SlotTheoWin { get; set; }
        /// <summary>
        /// Gets or sets the slot actual win.
        /// </summary>
        /// <value>
        /// The slot actual win.
        /// </value>
        public string SlotActualWin { get; set; }
        /// <summary>
        /// Gets or sets the table buy in.
        /// </summary>
        /// <value>
        /// The table buy in.
        /// </value>
        public string TableBuyIn { get; set; }
        /// <summary>
        /// Gets or sets the table theo win.
        /// </summary>
        /// <value>
        /// The table theo win.
        /// </value>
        public string TableTheoWin { get; set; }
        /// <summary>
        /// Gets or sets the table actual win.
        /// </summary>
        /// <value>
        /// The table actual win.
        /// </value>
        public string TableActualWin { get; set; }
        /// <summary>
        /// Gets or sets the non gaming spend.
        /// </summary>
        /// <value>
        /// The non gaming spend.
        /// </value>
        public string NonGamingSpend { get; set; }
        /// <summary>
        /// Gets or sets the total value of offers redeemed.
        /// </summary>
        /// <value>
        /// The total value of offers redeemed.
        /// </value>
        public string TotalValueOfOffersRedeemed { get; set; }
        /// <summary>
        /// Gets or sets the total value of Awards redeemed.
        /// </summary>
        /// <value>
        /// The total value of awards redeemed.
        /// </value>
        public string TotalValueOfAwardsRedeemed { get; set; }
        /// <summary>
        /// Gets or sets the total value of Comps redeemed.
        /// </summary>
        public string TotalValueOfCompsRedeemed { get; set; }

        /// <summary>
        /// Gets or sets the promo issued.
        /// </summary>
        /// <value>
        /// The promo issued.
        /// </value>
        public string PromoIssued { get; set; }
        /// <summary>
        /// Gets or sets the promo redeemed.
        /// </summary>
        /// <value>
        /// The promo redeemed.
        /// </value>
        public string PromoRedeemed { get; set; }
        /// <summary>
        /// Gets or sets the promo expired.
        /// </summary>
        /// <value>
        /// The promo expired.
        /// </value>
        public string PromoExpired { get; set; }

        /// <summary>
        /// Gets or sets the commission payable to operator.
        /// </summary>
        /// <value>
        /// The commission payable to operator.
        /// </value>
        public string CommissionPayableToOperator { get; set; }
        /// <summary>
        /// Gets or sets the gaming tax.
        /// </summary>
        /// <value>
        /// The gaming tax.
        /// </value>
        public string GamingTax { get; set; }


        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyID { get; set; }
        public string CurrencySymbol { get; set; }
        public short Precision { get; set; }
    }
}
