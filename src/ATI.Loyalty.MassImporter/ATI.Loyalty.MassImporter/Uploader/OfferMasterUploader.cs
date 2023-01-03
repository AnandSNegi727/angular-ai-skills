using System;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using System.Globalization;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class OfferMasterUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.OfferMaster, UploadOfferMaster);
        }

        private void UploadOfferMaster()
        {
            int index = 0;

            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 18)
                {
                    ErrorString = "Invalid CSV - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());

                    return;
                }

                var safeData = new SafeData();
                string CompaignCode = safeData.SafeString(columns[0].Trim());
                if (CompaignCode == "")
                {
                    ErrorString = "Campaign Code is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string CompaignName = safeData.SafeString(columns[1].Trim());
                if (CompaignName == "")
                {
                    ErrorString = "Campaign Name is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string SegmentName = safeData.SafeString(columns[2].Trim());
                if (SegmentName == "")
                {
                    ErrorString = "Segment Name is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string OfferCode = safeData.SafeString(columns[3].Trim());
                if (OfferCode == "")
                {
                    ErrorString = "Offer Code is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string OfferName = safeData.SafeString(columns[4].Trim());
                if (OfferName == "")
                {
                    ErrorString = "Offer Name is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string ShortDescription = safeData.SafeString(columns[5].Trim());
                if (ShortDescription == "")
                {
                    ErrorString = "Short Description is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string FullDescription = safeData.SafeString(columns[6].Trim());
                if (FullDescription == "")
                {
                    ErrorString = "Full Description is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string OfferTypeName = safeData.SafeString(columns[7].Trim());
                if (OfferTypeName == "")
                {
                    ErrorString = "Offer Type is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                decimal Amount = safeData.SafeDecimal(columns[8].Trim(), 0);
                if (Amount == 0)
                {
                    ErrorString = "Amount is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string AllowPartialRedeemption = safeData.SafeString(columns[9].Trim());
                if (AllowPartialRedeemption == "")
                {
                    ErrorString = "Allow Partial Redeemption? is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }


                string strVisibleAfterDateTime = safeData.SafeString(columns[10].Trim());
                if (strVisibleAfterDateTime == "")
                {
                    ErrorString = "Visible After Date Time is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                DateTime VisibleAfterDateTime = new DateTime();
                try
                {
                    VisibleAfterDateTime = Convert.ToDateTime(strVisibleAfterDateTime);
                }
                catch
                {
                    ErrorString = "Invalid Visible After Date Time  - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string strVisibleEndDateTime = safeData.SafeString(columns[11].Trim());
                if (strVisibleEndDateTime == "")
                {
                    ErrorString = "Visible End Date Time is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                DateTime VisibleEndDateTime = new DateTime();
                try
                {
                    VisibleEndDateTime = Convert.ToDateTime(strVisibleEndDateTime);
                }
                catch
                {
                    ErrorString = "Invalid Visible End Date Time  - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }


                string strAvailableStartDate = safeData.SafeString(columns[12].Trim());
                if (strAvailableStartDate == "")
                {
                    ErrorString = "Available Start Date Time is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                DateTime AvailableStartDateTime = new DateTime();
                try
                {
                    AvailableStartDateTime = Convert.ToDateTime(strAvailableStartDate);
                }
                catch
                {
                    ErrorString = "Invalid Available Start Date Time  - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string strAvailableEndDateTime = safeData.SafeString(columns[13].Trim());
                if (strAvailableEndDateTime == "")
                {
                    ErrorString = "Available End Date Time is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                DateTime AvailableEndDateTime = new DateTime();
                try
                {
                    AvailableEndDateTime = Convert.ToDateTime(strAvailableEndDateTime);
                }
                catch
                {
                    ErrorString = "Invalid Available End Date  - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string corpProp = safeData.SafeString(columns[14].Trim());
                if (corpProp == string.Empty)
                {
                    ErrorString = "Invalid Corp Prop. - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string Printable = safeData.SafeString(columns[15].Trim());
                if (Printable == "")
                {
                    ErrorString = "Printable? is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string Reservable = safeData.SafeString(columns[16].Trim());
                if (Reservable == "")
                {
                    ErrorString = "Reservable? is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                string VisibleDays = safeData.SafeString(columns[17].Trim());
                if (VisibleDays == "")
                {
                    ErrorString = "VisibleDays? is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (VisibleAfterDateTime > VisibleEndDateTime)
                {
                    ErrorString = "Visible End Date should be after Visible After Date - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (AvailableStartDateTime > AvailableEndDateTime)
                {
                    ErrorString = "Available End Date should be after Available Start Date - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                         
                if (VisibleAfterDateTime > AvailableStartDateTime)
                {
                    ErrorString = "Offer Start Date and End Date should always be within range of Visible Start Date and End Date - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (VisibleEndDateTime < AvailableEndDateTime)
                {
                    ErrorString = "Offer Start Date and End Date should always be within range of Visible Start Date and End Date - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                long insertionId = BulkUpdateDAL.InsertOfferMaster(RunID, CompaignCode, CompaignName, SegmentName, OfferName, ShortDescription, FullDescription, OfferTypeName, Amount, Convert.ToBoolean(AllowPartialRedeemption), OfferCode, VisibleAfterDateTime, VisibleEndDateTime, AvailableStartDateTime, AvailableEndDateTime, corpProp, Convert.ToBoolean(Printable), Convert.ToBoolean(Reservable), VisibleDays);

                if (insertionId <= 0)
                {
                    ErrorString = "Error Inserting/Updating Offer Master - Line " + (index + 1);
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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.OfferMaster);
        }
    }
}
