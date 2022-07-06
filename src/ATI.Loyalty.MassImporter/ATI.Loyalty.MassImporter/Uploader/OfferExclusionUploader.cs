using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class OfferExclusionUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.Offer, UploadOfferBlackOutDate);
        }
        bool validdatetime(string val)
        {

            try
            {
                DateTime dt = DateTime.ParseExact(val, "MM-dd-yyyy", CultureInfo.InvariantCulture.DateTimeFormat);
                return true;
            }
            catch
            {
                return false;
            }
        }
        private void UploadOfferBlackOutDate()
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

                var safeData = new SafeData();
                string BlackOutName = safeData.SafeString(columns[0].Trim());
                long OfferMasterID = safeData.SafeLong(columns[1].Trim(), 0);
                string strBlackOutStartDateTime = safeData.SafeString(columns[2].Trim());
                string strBlackOutEndDateTime = safeData.SafeString(columns[3].Trim());
               
                if (OfferMasterID == 0)
                {
                    ErrorString = "Offer MasterID required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                
                if (strBlackOutStartDateTime == "")
                {
                    ErrorString = "Black Out Start Date Time is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                DateTime blackOutStartDateTime = new DateTime();
                try
                {
                    blackOutStartDateTime = Convert.ToDateTime(strBlackOutStartDateTime);
                }
                catch
                {
                    ErrorString = "Invalid Blackout Start Datetime  - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (strBlackOutEndDateTime == "")
                {
                    ErrorString = "Blackout End Datetime is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                DateTime blackOutEndDateTime = new DateTime();
                try
                {
                    blackOutEndDateTime = Convert.ToDateTime(strBlackOutEndDateTime);
                }
                catch
                {
                    ErrorString = "Invalid Blackout End Datetime  - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }


                long optinId = BulkUpdateDAL.InsertOfferExclusion(RunID, OfferMasterID, blackOutStartDateTime, blackOutEndDateTime , BlackOutName);
                if (optinId <= 0)
                {
                    ErrorString = "Error Inserting/Updating Offers Blackout Date - Line " + (index + 1);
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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.OfferBlackOutDate);
        }
    }
}
