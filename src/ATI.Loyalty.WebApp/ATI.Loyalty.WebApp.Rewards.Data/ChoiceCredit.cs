using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data.ChoiceCredit
{
    public class Activity
    {
        public long ActivityID { get; set; }
        public string Name { get; set; }
        public Decimal Cost { get; set; }
        public int TicketsAvailable { get; set; }
        public DateTime ActivityDateTime { get; set; }
        public string GroupCode { get; set; }
        public string GroupType { get; set; }
    }

    public class ExConfig
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public DateTime FromDate { set; get; }
        public DateTime ToDate { set; get; }
        public string Code { set; get; }
        public int ChoiceCreditValue { set; get; }
        public int ExchangeValue { set; get; }
        public int Expire { set; get; }
        public long ExpireTypeID { set; get; }
        public byte[] OnIcon { set; get; }
        public byte[] OffIcon { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
    public class ExSlotPlay : ExConfig
    {
    }
    public class ExMatchPlay : ExConfig
    {
    }
    public class ExFreeTableBet : ExConfig
    {
    }
    public class ExComp : ExConfig
    {
        public new decimal ExchangeValue { set; get; }
    }

    public class ExDefinition
    {
        public long TierID { set; get; }
        public string Name { set; get; }
        public long MaxPeriodExchange { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
    public class ExMessage
    {
        public long ExchangeBucketTypeID { set; get; }
        public string Name { set; get; }
        public string SuccessMessage { set; get; }
        public string FailedMessage { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
    public class LookUpType
    {
        public long ID { set; get; }
        public string Name { set; get; }
    }
}
