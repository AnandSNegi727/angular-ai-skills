using Ati.Buckets.Models.Messages.Request.BulkUploads;
using ATI.Loyalty.BulkUpdateUtility;
using ATI.Loyalty.BulkUpdateUtility.API_Helper;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;

namespace Ati.BulkUpdateUtility.ATILoyaltyProcessor
{
    public class BucketAdjustmentProcessor : BaseATILoyaltyProcessor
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
