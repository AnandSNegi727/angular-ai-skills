using System;
using System.Windows.Documents;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using System.Collections.Generic;
namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class POSTerminalGroupsUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.POSTerminalGroups, UploadPOSTerminalGroups);
        }

        private void UploadPOSTerminalGroups()
        {
            int index = 0;
            List<string> lstbarcode = new List<string>();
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

                var safeData = new SafeData();

                string groupName = safeData.SafeString(columns[0].Trim());
                string campaignCode = safeData.SafeString(columns[1].Trim());
                string segmentName = safeData.SafeString(columns[2].Trim());
                string offerCode = safeData.SafeString(columns[3].Trim());

                if (groupName == "")
                {
                    ErrorString = "Group Name required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                if (campaignCode == "")
                {
                    ErrorString = "Campaign Code required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                if (segmentName == "")
                {
                    ErrorString = "Segment Name required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                if (offerCode == "")
                {
                    ErrorString = "Offer Code required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                long posTerminalId = BulkUpdateDAL.InsertPOSTerminalGroups(RunID, groupName, campaignCode, segmentName,offerCode);
                if (posTerminalId <= 0)
                {
                    ErrorString = "Error Inserting/Updating POS Terminal Group - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                UploadIdList.Add(posTerminalId);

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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.POSTerminalGroups);
        }
    }
}
