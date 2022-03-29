using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.ExtendedBucketModels
{
    [Serializable]
    public class EBPropertyLimit : Ati.Buckets.Models.BO.Cache.Limits.BucketLimitByProperty
    {
        public string PropertyName { get; set; }
    }
}
