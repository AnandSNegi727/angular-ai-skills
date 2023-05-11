namespace ATI.Loyalty.WebApp.Business.PlayerArchiveModels
{
    public class OfferInsertPlayer
    {
        public long PlayerId { get; set; }
        public int? GroupMasterID { get; set; } = null;
    }

    public class OfferRemovePlayer
    {
        public long PlayerId { get; set; }
    }
}
