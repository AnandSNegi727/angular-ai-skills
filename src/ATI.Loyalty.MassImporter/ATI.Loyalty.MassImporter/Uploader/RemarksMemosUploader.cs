using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using System;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class RemarksMemosUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.RemarksMemos, UploadRemarksMemos);
        }

        protected void UploadRemarksMemos()
        {
            int index = 0;

            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 7)
                {
                    ErrorString = "Invalid " + FileType + " - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                SafeData safeData = new SafeData();
                //Push Data to DB
                long priorityID = safeData.SafeLong(columns[0].Trim(), 0);
                long departmentID = safeData.SafeLong(columns[1].Trim(), -1);
                string corpProp = safeData.SafeString(columns[2].Trim());
                string universalPlayerId = safeData.SafeString(columns[3].Trim());
                DateTime expirationDate = safeData.SafeDateTime(columns[4]);
                string user = safeData.SafeString(columns[5]);
                string comment = safeData.SafeString(columns[6]);

                if (universalPlayerId == "")
                {
                    ErrorString = "Universal ID required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                long remarksMemosID = BulkUpdateDAL.InsertRemarksMemos(RunID, universalPlayerId, priorityID, departmentID, corpProp, expirationDate, user, comment);
                if (remarksMemosID <= 0)
                {
                    ErrorString = "Error Inserting Remarks Memos - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                UploadIdList.Add(remarksMemosID);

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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.RemarksMemos);
        }
    }
}
