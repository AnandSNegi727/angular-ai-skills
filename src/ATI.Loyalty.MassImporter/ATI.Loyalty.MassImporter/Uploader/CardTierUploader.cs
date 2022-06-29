using System;
using System.Collections.Generic;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Entities;
using ATI.Loyalty.MassImporter.Resources;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class CardTierUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.Tier, UploadTier);
        }

        protected void UploadTier()
        {
            int index = 0;
            List<PlayerTier> lstPlayerTier = new List<PlayerTier>();           
                foreach (var line in FileLines)
                {
                    var columns = line.Split(',');

                    //If number of columns is incorrect report error.
                    if (columns.Length != 3)
                    {
                        ErrorString = $"{Resource.INVALID} {FileType} {Resource.DASHLINE} {(index + 1)}";
                    RaiseUploadError(this, new EventArgs());

                        return;
                    }

                    SafeData safeData = new SafeData();
                    //Push Data to DB
                    string universalId = columns[0].Trim();
                    long tierID = safeData.SafeLong(columns[1], 0);
                    DateTime expireDate = safeData.SafeDateTime(columns[2]);
                    lstPlayerTier.Add(new PlayerTier
                    {
                        Comments = string.Empty,
                        ExpireDate = expireDate,
                        ProcessStatus = "O",
                        ProcessStatusDate = DateTime.Now,
                        RunID = RunID,
                        TierID = tierID,
                        UniversalPlayerID = universalId
                    });
                    if (universalId == "")
                    {
                        ErrorString = $"{Resource.UNIVERSALIDREQUIRED} {Resource.DASHLINE} " + (index + 1);
                        UpdateProgress(index);
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }


                    UploadIdList.Add(index);

                    index++;

                    if (index % 50 == 0)
                    {
                        //Update Progress
                        UpdateProgress(index);
                    }
            }
           

            long patronClubId = BulkUpdateDAL.InsertTier(lstPlayerTier);
            if (patronClubId <= 0)
            {
                ErrorString = $"{Resource.ERRORINSERTINGTIER} {Resource.DASHLINE} " + (index + 1);
                UpdateProgress(index);
                RaiseUploadError(this, new EventArgs());
                return;
            }


            UpdateProgress(index);
            RaiseUploadComplete(this, new EventArgs());
        }

        public override void ShowOldUpdate(long runId, string fileName)
        {
            base.ShowOldUpdate(runId, fileName, UpdateTypes.Tier);
        }
    }
}
