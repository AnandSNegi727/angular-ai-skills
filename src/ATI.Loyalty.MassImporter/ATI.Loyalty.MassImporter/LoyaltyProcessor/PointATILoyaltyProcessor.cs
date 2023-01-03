/*=================================================================================    
* Author        : Umesh 
* Created On    : 29th May 2015   
* Description   : Point ATI Loyalty Processor
================================================================================== */
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;

namespace ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor
{
    public class PointATILoyaltyProcessor : BaseATILoyaltyProcessor
    {
        protected override bool UpdateRecord(long recordId)
        {
            return BulkUpdateDAL.ProcessMassPointUpdate(recordId);
        }

        protected override bool PollProgress(out ProgressEventArgs progress)
        {
            progress = new ProgressEventArgs();
            int openCount, processedCount, errorCount, totalCount;

            bool result = BulkUpdateDAL.GetPlayerPointBatchProgress(RunID, out openCount, out processedCount, out errorCount, out totalCount);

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
