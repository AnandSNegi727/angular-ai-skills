using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HALo.BulkUpdateUtility.DAL;
using HALo.BulkUpdateUtility.Interfaces;

namespace HALo.BulkUpdateUtility.HALoProcessor
{
    public class OfferMasterDisclaimerProcessor : BaseHALoProcessor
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
