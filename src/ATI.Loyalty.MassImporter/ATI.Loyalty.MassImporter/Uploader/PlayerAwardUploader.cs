using System;
using System.Collections.Generic;
using System.Linq;
using ATI.BulkUpdateUtility.Entities;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.MassImporter.Resources;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class PlayerAwardUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.PlayerAward, UploadPlayerAward);
        }

        private void UploadPlayerAward()
        {
            int index = 0;
            List<PlayerAward> lstPlayerAwards = new List<PlayerAward>();
            foreach (var line in FileLines)
            {
                var columns = line.Split(',');

                //If number of columns is incorrect report error.
                if (columns.Length != 2)
                {
                    ErrorString = $"{Resource.INVALID} {FileType} {Resource.DASHLINE} {(index + 1)}";
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                var safeData = new SafeData();
                string UniversalPlayerID = safeData.SafeString(columns[0].Trim());
                if (string.IsNullOrWhiteSpace(UniversalPlayerID))
                {
                    ErrorString = $"{Resource.UNIVERSALIDREQUIRED} {Resource.DASHLINE} " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (!string.IsNullOrWhiteSpace(UniversalPlayerID) && UniversalPlayerID.Length > 12)
                {
                    ErrorString = $"{Resource.INVALIDUNIVERSALPLAYERID} {Resource.DASHLINE} " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
                string AwardType = safeData.SafeString(columns[1].Trim());
                if (AwardType == "")
                {
                    ErrorString = $"{Resource.AWARDTYPEREQUIRED} {Resource.DASHLINE} " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }

                if (lstPlayerAwards.Any(award => award.UniversalPlayerId.Equals(UniversalPlayerID, StringComparison.InvariantCultureIgnoreCase)
                     && award.AwardType.Equals(AwardType, StringComparison.InvariantCultureIgnoreCase)))
                {
                    ErrorString = $"{Resource.DUPLICATEAWARD} {Resource.DASHLINE} " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                }

                lstPlayerAwards.Add(new PlayerAward
                {
                    AwardType = AwardType,
                    UniversalPlayerId = UniversalPlayerID,
                    RunId = RunID,
                    Comments = string.Empty,
                    ProcessStatus = "O",
                    ProcessStatusDate = DateTime.Now,
                    CreatedBy = App.UserIdForApi,
                    CreatedDate = DateTime.Now,
                    PropertyID = App.UserDefaultPropId,
                    UpdatedBy = App.UserIdForApi,
                    UpdatedDate = DateTime.Now
                });

                UploadIdList.Add(index);

                index++;

                if (index % 50 == 0)
                {
                    //Update Progress
                    UpdateProgress(index);
                }
            }
            long insertionId = BulkUpdateDAL.InsertPlayerAward(lstPlayerAwards);

            if (insertionId <= 0)
            {
                ErrorString = $"{Resource.ERRORINSERTINGPLAYERAWARD} {Resource.DASHLINE} " + (index + 1);
                UpdateProgress(index);
                RaiseUploadError(this, new EventArgs());
                return;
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
