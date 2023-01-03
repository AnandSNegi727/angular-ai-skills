using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Ati.Buckets.Models.Messages.Request;
using ATI.Loyalty.BulkUpdateUtility.API_Helper;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;

namespace ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor
{
    public class CardTierATILoyaltyProcessor : BaseATILoyaltyProcessor
    {
        protected override bool UpdateRecord(long runId)
        {
            bool result = false;
            if (!IsReTransmit && !IsReProcess)
            {
                if (BulkUpdateDAL.ProcessMassTierUpdateValidate(runId))
                {
                    ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
                    BulkTierUpdateRequestMessage requestMessage = new BulkTierUpdateRequestMessage { RunId = runId, PropertyId = App.UserDefaultPropId, UserId = App.CurrentUserID };
                    result = (objApiHelper.PostPublisherMessage(requestMessage)) > 0;
                }
            }
            else
            {
                result = true;
            }
            return result;
        }

        protected override bool PollProgress(out ProgressEventArgs progress)
        {
            progress = new ProgressEventArgs();
            int openCount, processedCount, errorCount, totalCount, skipped, errorInProperty, transmitted, validated;

            bool result = BulkUpdateDAL.GetPlayerTierBatchProgress(RunID, out openCount, out processedCount, out errorCount, out totalCount, out skipped, out errorInProperty, out transmitted, out validated);

            if (result)
            {
                progress.OpenCount = openCount;
                progress.ProcessedCount = processedCount;
                progress.ErrorCount = errorCount;
                progress.TotalCount = totalCount;
                progress.SkippedCount = skipped;
                progress.ErrorInPropertyCount = errorInProperty;
                progress.TransmittedCount = transmitted;
                progress.ValidatedCount = validated;
            }

            return result;
        }
    }
}
