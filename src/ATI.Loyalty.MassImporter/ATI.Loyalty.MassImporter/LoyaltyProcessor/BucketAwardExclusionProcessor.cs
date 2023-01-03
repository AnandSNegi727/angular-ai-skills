using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;

namespace ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor
{
    public class BucketAwardExclusionProcessor : BaseATILoyaltyProcessor
    {
        protected override bool UpdateRecord(long runId)
        {
            return BulkUpdateDAL.ProcessBucketAwardBlackoutUpdate(runId);
        }

        protected override bool PollProgress(out ProgressEventArgs progress)
        {
            progress = new ProgressEventArgs();
            int openCount, processedCount, errorCount, totalCount;

            bool result = BulkUpdateDAL.GetBucketAwardExclusionBatchProgress(RunID, out openCount, out processedCount, out errorCount, out totalCount);

            if (result)
            {
                progress.OpenCount = openCount;
                progress.ProcessedCount = processedCount;
                progress.ErrorCount = errorCount;
                progress.TotalCount = totalCount;
            }

            return result;
        }
    }
}
