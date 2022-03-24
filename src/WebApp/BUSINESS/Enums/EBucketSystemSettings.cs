using System.ComponentModel;

namespace BUSINESS.Enums
{
    public enum EBucketSystemSettings
    {
        [Description("Negative")]
        Negative,

        [Description("Exclusive Bucket")]
        ExclusiveBucket,

        [Description("Visible to Players")]
        VisibleToPlayers,

        [Description("Comp Items")]
        CompItems,

        [Description("Consolidated Bucket")]
        ConsolidatedBucket,

        [Description("Free Play")]
        IsFreePlay,

        [Description("Tier Points")]
        IsTierPoints,

        [Description("FunctionalAuthorization")]
        FunctionalAuthorization

    }
}
