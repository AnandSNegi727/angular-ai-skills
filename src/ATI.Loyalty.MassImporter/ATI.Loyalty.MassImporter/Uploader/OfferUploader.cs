using System;
using System.Windows.Documents;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using System.Collections.Generic;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class OfferUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.Offer, UploadPlayerOffer);
        }

        private void UploadPlayerOffer()
        {
            int index = 0;
            List<string> lstbarcode = new List<string>();
            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 3)
                {
                    ErrorString = "Invalid CSV - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());

                    return;
                }

                var safeData = new SafeData();

                string universalPlayerId = safeData.SafeString(columns[0].Trim());
                long SegmentId = safeData.SafeLong(columns[2].Trim(), 0);
                string BarCode = safeData.SafeString(columns[1].Trim());

                if (universalPlayerId == "")
                {
                    ErrorString = "Universal ID required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                if (SegmentId == 0)
                {
                    ErrorString = "SegmentID is required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                if (!string.IsNullOrEmpty(BarCode))
                {
                    bool IsBarcodeExist = BulkUpdateDAL.IsBarCodeExist(BarCode);
                    if (IsBarcodeExist)
                    {
                        ErrorString = "BarCode already exists - Line " + (index + 1);
                        UpdateProgress(index);
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }
                    if (lstbarcode.Contains(BarCode))
                    {
                        ErrorString = "BarCode already exists - Line " + (index + 1);
                        UpdateProgress(index);
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }
                }                

                long optinId = BulkUpdateDAL.InsertPlayerOffer(RunID, universalPlayerId, SegmentId, BarCode);
                if (optinId <= 0)
                {
                    ErrorString = "Error Inserting/Updating Player Offers - Line " + (index + 1);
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
                string codevalue = BarCode;
                lstbarcode.Add(codevalue);
            }

            UpdateProgress(index);
            RaiseUploadComplete(this, new EventArgs());
        }
        public override void ShowOldUpdate(long runId, string fileName)
        {
            base.ShowOldUpdate(runId, fileName, UpdateTypes.Offer);
        }
    }
}
