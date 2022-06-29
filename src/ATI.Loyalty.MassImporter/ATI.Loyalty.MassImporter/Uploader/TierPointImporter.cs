using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using System;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class TierPointImporter : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.TierPoint, UploadTierPoint);
        }

        protected void UploadTierPoint()
        {
            int index = 0;

            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 5)
                {
                    ErrorString = "Invalid " + FileType + " - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                SafeData safeData = new SafeData();
                //Push Data to DB
                string universalId = columns[0].Trim();
                double tierPoints = safeData.SafeDouble(columns[1], 0);
                DateTime tierPointsEarnedDate = safeData.SafeDateTime(columns[2]);
                DateTime gamingDate = safeData.SafeDateTime(columns[3]);
                long propertyID = safeData.SafeLong(columns[4], 0);

                if (string.IsNullOrWhiteSpace(universalId))
                {
                    ErrorString = "Universal ID required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                long patronTPId = BulkUpdateDAL.InsertTierPoint(RunID, universalId, tierPoints, tierPointsEarnedDate, gamingDate, propertyID);
                if (patronTPId <= 0)
                {
                    ErrorString = "Error Inserting Tier Point - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                UploadIdList.Add(patronTPId);

                index++;

                if (index % 50 == 0)
                {
                    //Update Progress
                    UpdateProgress(index);
                }
            }

            UpdateProgress(index);
            RaiseUploadComplete(this, new EventArgs());
        }

        public override void ShowOldUpdate(long runId, string fileName)
        {
            base.ShowOldUpdate(runId, fileName, UpdateTypes.TierPoint);
        }
    }
}
