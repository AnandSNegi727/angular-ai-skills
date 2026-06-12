namespace ATI.Loyalty.Rewards.Data
{
    public class TheoWinRange
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public decimal FromValue { set; get; }
        public decimal ToValue { set; get; }
        public bool AndGreater { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
}
