using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class PickXEntryUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.PickXEntry, UploadPickXEntry);
        }

        private void UploadPickXEntry()
        {
            int index = 0;

            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 4)
                {
                    ErrorString = "Invalid " + FileType + " - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                var safeData = new SafeData();

                string UniversalPlayerID = safeData.SafeString(columns[0].Trim());
                if (UniversalPlayerID == "")
                {
                    ErrorString = "UniversalPlayerID is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                
                long promotionId = 0;
                try
                {
                    promotionId = safeData.SafeLong(columns[1].Trim(), 0);
                }
                catch
                {
                    ErrorString = "Invalid Promotion - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                int entryCount = 0;
                try
                {
                    entryCount = safeData.SafeInt(columns[2].Trim(), 0);
                }
                catch
                {
                    ErrorString = "Invalid Entry Count - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                bool activate = false;
                try
                {
                    activate = safeData.SafeBool(columns[3].Trim(), false);
                }
                catch
                {
                    
                }

                long insertionId = BulkUpdateDAL.InsertPickXEntry(RunID, UniversalPlayerID, entryCount, promotionId, activate);

                if (insertionId <= 0)
                {
                    ErrorString = "Error Inserting/Updating PickX Entry - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                UploadIdList.Add(insertionId);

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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.PickXEntry);
        }
    }
}
