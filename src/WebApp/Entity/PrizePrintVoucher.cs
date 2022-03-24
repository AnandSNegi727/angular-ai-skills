using System;

namespace Entity
{
    [Serializable]
    public class PrizePrintVoucher
    {
        public String PrizeName { get; set; }
        public String PrizeDescription { get; set; }
        public String PrizeType { get; set; }
        public decimal PrizeValue { get; set; }
        public String ExternalItemID { get; set; }
        public string CurrentDate { get; set; }
        public string CurrentTime { get; set; }
        public String EventName { get; set; }
        public Int64 PlayerID { get; set; }
        public String UniversalPlayerID { get; set; }
        public String PlayerIDBC { get; set; }
        public String UniversalPlayerIDBC { get; set; }
        public Int64 RedemptionID { get; set; }
        public String RedemptionIDBC { get; set; }
        public String PlayerName { get; set; }
        public String PlayerFirstName { get; set; }
        public String PlayerLastName { get; set; }
        public String Address1 { get; set; }
        public String Address2 { get; set; }
        public String Address3 { get; set; }
        public String City { get; set; }
        public String State { get; set; }
        public String PostalCode { get; set; }
        public String Country { get; set; }
        public String PhoneNumber { get; set; }
        public String Email { get; set; }
        public decimal RedemptionAmount { get; set; }
        public String RedeemedLocation { get; set; }
        public bool PrizeSplit { get; set; }
        public bool SingleVoucher { get; set; }
        public string CashAmount { get; set; }
        public string PointRedeemed { get; set; }
        public long DocumentNumber { get; set; }
        public string EnteredBy { get; set; }
    }
}
