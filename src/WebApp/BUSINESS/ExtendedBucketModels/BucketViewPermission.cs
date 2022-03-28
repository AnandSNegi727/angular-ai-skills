using System;

namespace BUSINESS.ExtendedBucketModels
{
    [Serializable]
    public class BucketViewPermission
    {
        public int BucketViewId { get; set; }
        public string BucketViewName { get; set; }
        public string BucketViewType { get; set; }
    }

    [Serializable]
    public class BucketInfoPermission
    {
        public int BucketViewId { get; set; }
        public int BucketInfoId { get; set; }
        public string BucketName { get; set; }
        public bool IsActive { get; set; }
        public bool IsConsolidated { get; set; }
    }
}