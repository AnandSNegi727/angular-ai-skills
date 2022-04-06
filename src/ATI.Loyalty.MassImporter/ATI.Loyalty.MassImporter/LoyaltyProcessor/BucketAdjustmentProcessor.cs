using Ati.Buckets.Models.Messages.Request.BulkUploads;
using HALo.BulkUpdateUtility;
using HALo.BulkUpdateUtility.API_Helper;
using HALo.BulkUpdateUtility.DAL;
using HALo.BulkUpdateUtility.HALoProcessor;
using HALo.BulkUpdateUtility.Interfaces;

namespace Ati.BulkUpdateUtility.HALoProcessor
{
    public class BucketAdjustmentProcessor : BaseHALoProcessor
    {
        protected override bool UpdateRecord(long recordId)
        {
            bool result = false;
            if (BulkUpdateDAL.ProcessMassBucketAdjustment(recordId))
            {
                ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
                result = (objApiHelper.AddBucketAdjustment(new AddBulkBucketAdjustmentRequestMessage { RunId = recordId, UserId = App.UserIdForApi, PropertyId = App.UserDefaultPropId, HasDapOverridePermission = App.IsDAPOVERRIDEGranted })) > 0;
            }
            return result;
        }

        protected override bool PollProgress(out ProgressEventArgs progress)
        {
            progress = new ProgressEventArgs();
            int openCount, processedCount, errorCount, totalCount;

            bool result = BulkUpdateDAL.GetBucketAdjustmentBatchProgress(RunID, out openCount, out processedCount, out errorCount, out totalCount);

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
