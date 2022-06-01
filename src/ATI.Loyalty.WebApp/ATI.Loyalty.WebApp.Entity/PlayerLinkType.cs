using System;
namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class PlayerLinkType
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool ShareHighestTier { get; set; }
        public int ShareHighestTierCount { get; set; }
        public bool ShareDiscretionaryComp { get; set; }
        public int ShareDiscretionaryCompCount { get; set; }
        public bool ShareBuckets { get; set; }
        public int MaxCount { get; set; }
        public bool ShareBucketAward { get; set; }
        public int ShareBucketAwardCount { get; set; }
        public bool SharePromoOffer { get; set; }
        public int SharePromoOfferCount { get; set; }
    }

    [Serializable]
    public class PlayerLinkBucketDetails
    {
        public long LinkTypeID { get; set; }

        public long BucketViewID { get; set; }

        public string BucketViewName { get; set; }

        public int Count { get; set; }
    }

    [Serializable]
    public class PlayerBucketViews
    {
        public int BucketViewID { get; set; }

        public string BucketViewName { get; set; }

        public int Count { get; set; }

        public int MaxCount { get; set; }

    }
}
