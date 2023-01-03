using System;
using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class PhoneUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.Phone, UploadPhone);
        }

        protected void UploadPhone()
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

                //Push Data to DB
                string universalId = columns[0].Trim();
                string country = columns[1];
                string areaCode = columns[2];
                string phoneNumber = columns[3];
                string callToPhone = columns[4];
                string excludePhone = columns[5];
                if (universalId == "")
                {
                    ErrorString = "Universal ID required - Line " + (index + 1);
                    index = this.HandleSkips(index, ErrorString);
                    continue;
                }

                long patronTelephoneId = BulkUpdateDAL.InsertPhone(RunID, universalId, country, areaCode, phoneNumber, callToPhone, excludePhone, App.CurrentUserID);
                if (patronTelephoneId <= 0)
                {
                    ErrorString = "Error Inserting Phone - Line " + (index + 1);
                    index = this.HandleSkips(index, ErrorString);
                    continue;
                }

                UploadIdList.Add(patronTelephoneId);

                index++;

                if (index % 50 == 0)
                {
                    //Update Progress
                    UpdateProgress(index - SkippedCounts + 1);
                }
            }

            UpdateProgress(index - SkippedCounts);
            RaiseUploadComplete(this, new EventArgs());
        }

        public override void ShowOldUpdate(long runId, string fileName)
        {
            base.ShowOldUpdate(runId, fileName, UpdateTypes.Phone);
        }
    }
}
