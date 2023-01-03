using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class OfferMasterDisclaimerUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.Offer, UploadPlayerOffer);
        }

        private void UploadPlayerOffer()
        {
            int index = 0;

            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 2)
                {
                    ErrorString = "Invalid CSV - Line " + (index + 1);
                    RaiseUploadError(this, new EventArgs());

                    return;
                }

                var safeData = new SafeData();

                string OfferID = safeData.SafeString(columns[0].Trim());
                string Desc = safeData.SafeString(columns[1].Trim()); 
                int value;

                if (!int.TryParse(OfferID, out value))
                {
                    ErrorString = "Invalid Master ID  - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (OfferID == "")
                {
                    ErrorString = "Offer Master ID required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (Desc=="")
                {
                    ErrorString = "Description required - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                long optinId = BulkUpdateDAL.InsertOfferMasterDisclaimer(RunID, Convert.ToInt64(OfferID), Desc);
                if (optinId <= 0)
                {
                    ErrorString = "Error Inserting/Updating  Offers master Disclaimer - Line " + (index + 1);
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
            base.ShowOldUpdate(runId, fileName, UpdateTypes.Offer);
        }
    }
}
