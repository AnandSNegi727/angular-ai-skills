using System;

namespace BalanceLookupWidget.Entity
{
    public class RedeemCouponEntity
    {
        public string OfferName { get; set; }
        public decimal Amount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime RedeemDateTime { get; set; }
        public string PlayerName { get; set; }
        public long PlayerOfferId { get; set; }
        public int Status { get; set; }
        public string BarCode { get; set; }
        public int Quantity { get; set; }
        public string OutletName { get; set; }
        public string UniversalPlayerId { get; set; }
        public Int64 PlayerId { get; set; }
        public string OfferDescription { get; set; }
        public string RequestorId { get; set; }
        public string ResponseMessage { get; set; }
        public int ResponseCode { get; set; }
    }
}
