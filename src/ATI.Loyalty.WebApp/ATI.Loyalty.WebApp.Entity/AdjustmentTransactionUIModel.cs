using System;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class AdjustmentTransactionUIModel
    {
        public string TransactionType { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public string Amount { get; set; }
        public string Outlet { get; set; }
        public DateTime GamingDate { get; set; }
        public string PropertyName { get; set; }
        public string Bucket { get; set; }
        public string Reason { get; set; }
        public string ExternalUser { get; set; }
        public string Comment { get; set; }
    }
}
