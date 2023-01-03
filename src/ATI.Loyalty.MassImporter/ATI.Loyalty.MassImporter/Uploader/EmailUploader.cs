using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class EmailUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.Email, UploadEmail);
        }

        protected void UploadEmail()
        {
            int index = 0;

            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 11)
                {
                    ErrorString = "Invalid " + FileType + " - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                //Push Data to DB
                string universalId = columns[0].Trim();
                string emailAddress = columns[1];
                string primary = columns[2] == "NULL" ? string.Empty : columns[2];
                string active = columns[3] == "NULL" ? string.Empty : columns[3];
                string excludeEmail = columns[4] == "NULL" ? string.Empty : columns[4];
                string updatedBy = columns[5] == "NULL" ? string.Empty : columns[5];
                string BadEmail = columns[6] == "NULL" ? string.Empty : columns[6];
                string OptIn = columns[7] == "NULL" ? string.Empty : columns[7];
                string globalPreference = columns[8] == "NULL" ? string.Empty : columns[8];
                string preferred = columns[9] == "NULL" ? string.Empty : columns[9];
                string contactStatusTypeId = columns[10] == "NULL" ? string.Empty : columns[10];

                if (universalId == "")
                {
                    ErrorString = "Universal ID required - Line " + (index + 1);
                    index = this.HandleSkips(index, ErrorString);
                    continue;
                }
                if (!IsValidEmail(emailAddress))
                {
                    ErrorString = "Invalid EmailId - Line " + (index + 1);
                    index = this.HandleSkips(index, ErrorString);
                    continue;
                }

                long patronEmailId = BulkUpdateDAL.InsertEmail(RunID, universalId, emailAddress, App.CurrentUserID, primary, active, excludeEmail, updatedBy, BadEmail, OptIn, globalPreference, contactStatusTypeId, preferred);
                if (patronEmailId <= 0)
                {
                    ErrorString = "Error Inserting Email - Line " + (index + 1);
                    index = this.HandleSkips(index, ErrorString);
                    continue;
                }

                UploadIdList.Add(patronEmailId);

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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.Email);
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            const string regexEmail = @"^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$";
            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, regexEmail) || email.Contains(".."))
                return false;
            string domainPart = email.Substring(email.IndexOf('@') + 1);
            string localPart = email.Substring(0, email.IndexOf('@'));

            List<String> lineElements;
            lineElements = domainPart.Split('.').ToList();

            foreach (var item in lineElements)
            {
                if (item.Length > 63)
                    return false;
            }
            if ((domainPart.Length > 255) || (email.Length > 320) || localPart.Length > 64)
                return false;

            return true;
        }
    }
}
