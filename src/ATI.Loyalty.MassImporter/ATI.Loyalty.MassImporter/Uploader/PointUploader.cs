using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using System;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class PointUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.Points, UploadPoint);
        }
        /// <summary>
        /// Uploads the point.
        /// </summary>
        protected void UploadPoint()
        {
            int index = 0;

            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 6)
                {
                    ErrorString = "Invalid " + FileType + " - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                SafeData safeData = new SafeData();
                //Push Data to DB
                string universalId = columns[0].Trim();
                double pointEarned = safeData.SafeDouble(columns[1], 0);
                DateTime tierPointsEarnedDate = safeData.SafeDateTime(columns[2]);
                DateTime gamingDate = safeData.SafeDateTime(columns[3]);
                long propertyID = safeData.SafeLong(columns[4], 0);
                string subType = columns[5].Trim();
                if (universalId == "")
                {
                    ErrorString = "Universal ID required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (subType == "")
                {
                    ErrorString = "SubType required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                else if (subType.ToUpper() != "B" && subType.ToUpper() != "O" && subType.ToUpper() != "P")
                {
                    ErrorString = "Invalid SubType - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                long patronpointId = BulkUpdateDAL.InsertPoint(RunID, universalId, pointEarned, tierPointsEarnedDate, gamingDate, propertyID, subType.ToUpper());
                if (patronpointId <= 0)
                {
                    ErrorString = "Error Inserting point - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                UploadIdList.Add(patronpointId);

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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.Points);
        }
    }
}
