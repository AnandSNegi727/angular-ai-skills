using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class ManageCompAccountingEntity
    {
        public string IssuedBy { get; set; }
        public string UniversalPlayerID { get; set; }
        public DateTime? IssuedDate { get; set; }
        public string PlayerFirstName { get; set; }
        public decimal? IssuedAmount { get; set; }
        public string PlayerLastName { get; set; }
        public DateTime? RedeemedDate { get; set; }
        public long? PropertyID { get; set; }
        public decimal? RedeemedAmount { get; set; }
        public long? OutletID { get; set; }
        public long? CompID { get; set; }
        public string Status { get; set; }
        public DateTime? TransactionDate { get; set; }
    }

    public class ManageCompAccountingModel
    {
        public string UniversalPlayerId { get; set; }
        public string Status { get; set; }
        public string FormatedRedeemAmount { get; set; }
        public decimal RedeemAmount { get; set; }
        public string FormatedIssuedAmount { get; set; }
        public decimal IssuedAmount { get; set; }
        public string IssuedBy { get; set; }
        public string CompName { get; set; }
        public string OutletName { get; set; }
        public string PropertyName { get; set; }
        public string PlayerFullName { get; set; }
        public long PlayerId { get; set; }
        public DateTimeOffset? RedeemDate { get; set; }
        public string RedeemLocalDate { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public string TransactionLocalDate { get; set; }
        public DateTimeOffset IssuedDate { get; set; }
        public string IssuedLocalDate { get; set; }
        public long TransactionId { get; set; }
        public string CurrencySymbol { get; set; }
        public short DataPrecision { get; set; }
        public string Bucket { get; set; }
        public string InterfaceName { get; set; }
    }
}
