using Ati.Buckets.Models.Messages.Request.BulkUploads;
using ATI.Loyalty.BulkUpdateUtility.API_Helper;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;

namespace ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor
{
    public class PlayerCompsATILoyaltyProcessor : BaseATILoyaltyProcessor
    {
        protected override bool UpdateRecord(long runId)
        {
            ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
            bool result = (objApiHelper.AddIssueCompAdjustment(new IssueBulkCompRequestMessage { RunId = runId, UserId = App.UserIdForApi, UserDefaultPropId = App.UserDefaultPropId, IsDAPOVERRIDEGranted = App.IsDAPOVERRIDEGranted })) > 0;
            return result;
        }

        protected override bool PollProgress(out ProgressEventArgs progress)
        {
            progress = new ProgressEventArgs();
            int openCount, processedCount, errorCount, totalCount;

            bool result = BulkUpdateDAL.GetPlayerCompsBatchProgress(RunID, out openCount, out processedCount, out errorCount, out totalCount);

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
