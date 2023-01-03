using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;

namespace ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor
{
    public class OfferMasterDisclaimerProcessor : BaseATILoyaltyProcessor
    {
        protected override bool UpdateRecord(long recordId)
        {
            return BulkUpdateDAL.ProcessOfferMasterDisclaimerUpdate(recordId);
        }

        protected override bool PollProgress(out ProgressEventArgs progress)
        {
            progress = new ProgressEventArgs();
            int openCount, processedCount, errorCount, totalCount;

            bool result = BulkUpdateDAL.GetOfferMasterDisclaimerBatchProgress(RunID, out openCount, out processedCount, out errorCount, out totalCount);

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
