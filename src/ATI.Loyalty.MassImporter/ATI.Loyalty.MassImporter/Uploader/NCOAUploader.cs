using System;
using System.Globalization;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Entities;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class NCOAUploader : BaseUploader
    {
        const string ErrorIdRequired = "Universal ID Required";
        const string ErrorCommentPriorityRequired = "Comment Priority Required";
        const string ErrorCommentExpirationRequired = "Comment Expiration Date Required";
        const string ErrorCommentExpirationFormat = "Comment Expiration Date is not in required format (mm/dd/yyyy)";
        const string ErrorCommentExpirationValidation = "Comment Expiration Date should not be less than today's date";
        const string ErrorCommentDepartmentRequired = "Comment Department Required";
        const string ErrorCommentLocationRequired = "Comment Location Required";

        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.NCOA, UploadNCOA);
        }

        bool ValidDatetime(string val)
        {
            try
            {
                DateTime dt = DateTime.ParseExact(val, "MM/dd/yyyy", CultureInfo.InvariantCulture.DateTimeFormat);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Uploads the ncoa.
        /// </summary>
        protected void UploadNCOA()
        {
            int index = 0;
            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length < 14)
                {
                    ErrorString = "Invalid " + FileType + " - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                //Push Data to DB
                var safeData = new SafeData();
                var address = new AddressNCOA();
                address.RunId = RunID;
                address.UniversalPlayerID = safeData.SafeString(columns[0].Trim());
                address.Address1 = safeData.SafeString(columns[1].Trim());
                address.Address2 = safeData.SafeString(columns[2].Trim());
                address.Address3 = safeData.SafeString(columns[3].Trim());
                address.City = safeData.SafeString(columns[4].Trim());
                address.State = safeData.SafeString(columns[5].Trim());
                address.Zip = safeData.SafeString(columns[6].Trim());
                address.Zip4 = safeData.SafeString(columns[7].Trim());
                address.CountryCode = safeData.SafeString(columns[8].Trim());
                address.Primary = safeData.SafeString(columns[9].Trim());
                address.Active = safeData.SafeString(columns[10].Trim());
                address.UpdatedBy = App.CurrentUserID;
                address.Preferred = safeData.SafeString(columns[12].Trim());
                if (address.UniversalPlayerID == "")
                {
                    ErrorString = ErrorIdRequired + " - Line " + (index + 1);
                    index = this.HandleSkips(index, ErrorString);
                    continue;
                }
                if (columns.Length == 19)
                {
                    address.Comment = safeData.SafeString(columns[13].Trim());
                    if (address.Comment.Length > 0)
                    {
                        address.CommentPriorityId = safeData.SafeLong(columns[14], 0);
                        if (address.CommentPriorityId == 0)
                        {
                            ErrorString = ErrorCommentPriorityRequired + " - Line " + (index + 1);
                            index = this.HandleSkips(index, ErrorString);
                            continue;
                        }
                        string strExpirationDate = safeData.SafeString(columns[15].Trim());
                        if (strExpirationDate == "")
                        {
                            ErrorString = ErrorCommentExpirationRequired + " - Line " + (index + 1);
                            index = this.HandleSkips(index, ErrorString);
                            continue;
                        }
                        if (!ValidDatetime(strExpirationDate))
                        {

                            ErrorString = ErrorCommentExpirationFormat + " - Line " + (index + 1);
                            index = this.HandleSkips(index, ErrorString);
                            continue;
                        }
                        if (Convert.ToDateTime(strExpirationDate) < DateTime.Now.Date)
                        {
                            ErrorString = ErrorCommentExpirationValidation + " - Line " + (index + 1);
                            index = this.HandleSkips(index, ErrorString);
                            continue;
                        }
                        address.CommentExpirationDate = Convert.ToDateTime(strExpirationDate);
                        address.CommentDepartmentId = safeData.SafeLong(columns[16], -1);
                        if (address.CommentDepartmentId == -1)
                        {
                            ErrorString = ErrorCommentDepartmentRequired + " - Line " + (index + 1);
                            index = this.HandleSkips(index, ErrorString);
                            continue;
                        }
                        address.CommentLocationId = safeData.SafeLong(columns[17], -1);
                        if (address.CommentLocationId == -1)
                        {
                            ErrorString = ErrorCommentLocationRequired + " - Line " + (index + 1);
                            index = this.HandleSkips(index, ErrorString);
                            continue;
                        }
                    }
                }
                address.AddressType = safeData.SafeString(columns[18].Trim());
                address.Status = "O";
                address.ProcessStatus = "O";
                address.ProcessStatusDate = DateTime.Now;
                long addressId = BulkUpdateDAL.InsertAddress(address);
                if (addressId <= 0)
                {
                    ErrorString = "Error Inserting Address - Line " + (index + 1);
                    index = this.HandleSkips(index, ErrorString);
                    continue;
                }

                UploadIdList.Add(addressId);

                index++;

                if (index % 50 == 0)
                {
                    //Update Progress
                    UpdateProgress(index-SkippedCounts+1);
                }
            }

            UpdateProgress(index - SkippedCounts);
            RaiseUploadComplete(this, new EventArgs());
        }

        public override void ShowOldUpdate(long runId, string fileName)
        {
            base.ShowOldUpdate(runId, fileName, UpdateTypes.NCOA);
        }
    }
}
