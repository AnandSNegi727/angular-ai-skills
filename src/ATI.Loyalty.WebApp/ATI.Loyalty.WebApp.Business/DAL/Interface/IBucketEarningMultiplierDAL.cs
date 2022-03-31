using ATI.Loyalty.Common.Shared.Entity;
using System;
using System.Collections.Generic;

namespace BUSINESS.DAL.Interface
{
    public interface IBucketEarningMultiplierDAL
    {
        List<BucketEarningMultiplier> GetAllMultipliers(long? multiplierID);

        long AddOrUpdateMultiplier(BucketEarningMultiplier bucketEarningMultiplier);

        BucketEarningMultiplierSchedule GetMultiplierSchedule(Int64 pointMultiplierId);

        bool AddOrUpdateSchedule(BucketEarningMultiplierSchedule bucketEarningMultiplierSchedule);

        
    }
}
