using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.Common.Utilities;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class OptinUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.Optins, UploadPlayerOptions);
        }

        protected void UploadPlayerOptions()
        {
            int index = 0;

            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 4)
                {
                    ErrorString = "Invalid CSV - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());

                    return;
                }
                SafeData safeData = new SafeData();
                //Push Data to DB
                string universalPlayerId = safeData.SafeString(columns[0].Trim());
                string OptInTypeName = safeData.SafeString(columns[1].Trim());
                string OptInSubTypeName = safeData.SafeString(columns[2].Trim());
                int optinStatus = safeData.SafeInt(columns[3].Trim(), -1);

                if (universalPlayerId == "")
                {
                    ErrorString = "Universal ID required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                long optinId = BulkUpdateDAL.InsertPlayerOptin(RunID, universalPlayerId, OptInTypeName, OptInSubTypeName, optinStatus);
                if (optinId <= 0)
                {
                    ErrorString = "Error Inserting/Updating Player Optins - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                UploadIdList.Add(optinId);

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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.Optins);
        }
    }
}
