using Ati.Buckets.Models.BO;

namespace HALo.SideCar.Client.Entities
{
    public class PromoTransactionsDetail : PlayerPromoTransactionDetail
    {
        public string IsUniversal { get; set; }
        public string ExpirationDateTimeStr { get; set; }
        public string AmountStr { get; set; }
    }
}
