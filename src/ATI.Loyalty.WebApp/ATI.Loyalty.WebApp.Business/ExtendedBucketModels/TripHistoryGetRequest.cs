using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ExtendedBucketModels
{
    [Serializable]
    public class TripHistoryGetRequest
    {
        public long PlayerID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<PropertyIds> PropertyIds { get; set; }
        public List<BucketIds> BucketIds { get; set; }
    }

    [Serializable]
    public class PropertyIds
    {
        public long PropertyId { get; set; }
    }

    [Serializable]
    public class BucketIds
    {
        public int BucketId { get; set; }
    }

    [Serializable]
    public class RatingIds
    {
        public long RatingId { get; set; }
    }

    [Serializable]
    public class PropertyGroup
    {
        public long PropertyGroupID { get; set; }
    }
}
