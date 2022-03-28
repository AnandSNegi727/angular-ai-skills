/*=================================================================================    
* Author        : Umesh 
* Created On    : 29th May 2015   
* Description   : Point HALo Processor
================================================================================== */
using HALo.BulkUpdateUtility.DAL;
using HALo.BulkUpdateUtility.Interfaces;

namespace HALo.BulkUpdateUtility.HALoProcessor
{
    public class PointHALoProcessor : BaseHALoProcessor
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
