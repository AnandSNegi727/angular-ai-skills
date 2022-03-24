using Ati.Buckets.Models.Messages.Request.BulkUploads;
using HALo.BulkUpdateUtility.API_Helper;
using HALo.BulkUpdateUtility.DAL;
using HALo.BulkUpdateUtility.Interfaces;

namespace HALo.BulkUpdateUtility.HALoProcessor
{
    public class PlayerCompsHALoProcessor : BaseHALoProcessor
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
