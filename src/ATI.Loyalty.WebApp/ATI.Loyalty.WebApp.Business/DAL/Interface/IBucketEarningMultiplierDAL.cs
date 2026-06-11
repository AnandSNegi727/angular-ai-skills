using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;

namespace BUSINESS.DAL.Interface
{
    public interface IBucketEarningMultiplierDAL
    {
        List<BucketEarningMultiplierExt> GetAllMultipliers(long? multiplierID);
        long AddOrUpdateMultiplier(BucketEarningMultiplier bucketEarningMultiplier);
        BucketEarningMultiplierSchedule GetMultiplierSchedule(Int64 pointMultiplierId);
        bool AddOrUpdateSchedule(BucketEarningMultiplierSchedule bucketEarningMultiplierSchedule);
        List<TierObject> GetActiveTier();
    }
}
