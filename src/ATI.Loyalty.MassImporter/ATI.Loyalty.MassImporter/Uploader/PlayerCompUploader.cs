using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ATI.BulkUpdateUtility.Logger;
using ATI.Loyalty.BulkUpdateUtility.API_Helper;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Entities;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.MassImporter.Resources;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class PlayerCompUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.PlayerComps, UploadPlayerComps);
        }

        private void UploadPlayerComps()
        {
            int index = 0;
            try
            {
                List<PlayerComp> lstPlayerComps = new List<PlayerComp>();
                ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
                var lstBucketViews = objApiHelper.ValidateBucketViews();
                var lstBuckets = objApiHelper.GetBuckets();
                foreach (var line in FileLines)
                {
                    var columns = line.Split(',');

                    //If number of columns is incorrect report error.
                    if (columns.Length != 12)
                    {
                        ErrorString = "Invalid " + FileType + " - Line " + (index + 1);
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }

                    var safeData = new SafeData();

                    string UniversalPlayerID = safeData.SafeString(columns[0].Trim());
                    if (UniversalPlayerID == "")
                    {
                        ErrorString = "UniversalPlayerID is required - Line " + (index + 1);
                        UpdateProgress(index);
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }
                    string corpProp = safeData.SafeString(columns[1].Trim());

                    string strCompDate = safeData.SafeString(columns[2].Trim());

                    DateTime CompDate = new DateTime();
                    if (strCompDate != "")
                    {
                        try
                        {
                            CompDate = Convert.ToDateTime(strCompDate);
                        }
                        catch
                        {
                            ErrorString = "Invalid Comp Date  - Line " + (index + 1);
                            UpdateProgress(index);
                            RaiseUploadError(this, new EventArgs());
                            return;
                        }
                    }

                    string CompIssuer = safeData.SafeString(columns[3].Trim());

                    int CompQuantity = 0;
                    try
                    {
                        CompQuantity = safeData.SafeInt(columns[4].Trim(), 0);
                    }
                    catch
                    {
                        ErrorString = "Invalid Comp Quantity - Line " + (index + 1);
                        UpdateProgress(index);
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }

                    decimal CompValue = 0;
                    try
                    {
                        CompValue = safeData.SafeDecimal(columns[5].Trim(), 0);
                    }
                    catch
                    {
                        ErrorString = "Invalid Comp Value - Line " + (index + 1);
                        UpdateProgress(index);
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }

                    decimal CompCost = 0;
                    try
                    {
                        CompCost = safeData.SafeDecimal(columns[6].Trim(), -1);
                    }
                    catch
                    {
                        ErrorString = "Invalid Comp Cost - Line " + (index + 1);
                        UpdateProgress(index);
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }

                    string BucketName = safeData.SafeString(columns[7].Trim());
                    if (!string.IsNullOrWhiteSpace(BucketName) && lstBucketViews != null && lstBuckets != null)
                    {
                        var primaryBucketId = (from bucketView in lstBucketViews
                                               where bucketView.DisplayName.Equals(BucketName.Trim(), StringComparison.InvariantCultureIgnoreCase)
                                               from bucket in bucketView.BucketInfo
                                               where bucket.IsPrimaryBucket
                                               select bucket.Id)?.FirstOrDefault();

                        var bucketInfo = lstBuckets.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                        if (bucketInfo != null && !string.IsNullOrEmpty(bucketInfo.ConversionCurrencySymbol))
                        {
                            CompValue = CompValue / (bucketInfo.ConversionRate ?? 1);
                            CompCost = CompCost / (bucketInfo.ConversionRate ?? 1);
                        }
                    }
                    string OutletType = safeData.SafeString(columns[8].Trim());

                    string CompName = safeData.SafeString(columns[9].Trim());

                    string CompStatus = safeData.SafeString(columns[10].Trim());
                    string OutletName = safeData.SafeString(columns[11].Trim());

                    lstPlayerComps.Add(new PlayerComp
                    {
                        BucketViewName = BucketName,
                        CompCost = CompCost,
                        CompDate = CompDate,
                        CompIssuer = CompIssuer,
                        CompName = CompName,
                        CompQuantity = CompQuantity,
                        CompStatus = CompStatus,
                        CompValue = CompValue,
                        CorpProp = corpProp,
                        OutletName = OutletName,
                        OutletType = OutletType,
                        RunID = RunID,
                        UniversalPlayerID = UniversalPlayerID,
                        Comments = null,
                        ProcessStatus = "O",
                        ProcessStatusDate = DateTime.Now,
                        CreatedBy = App.CurrentUserID,
                        CreatedDate = DateTime.Now,
                        UpdatedDate = DateTime.Now,
                        UpdatedBy = App.CurrentUserID,
                        UserPropertyID = App.UserDefaultPropId
                    });

                    UploadIdList.Add(index);
                    index++;

                    if (index % 50 == 0)
                    {
                        //Update Progress
                        UpdateProgress(index);
                    }
                }

                long insertionId = BulkUpdateDAL.InsertPlayerComps(lstPlayerComps);

                if (insertionId <= 0)
                {
                    ErrorString = "Error Inserting/Updating Comp Cost - Line " + (index + 1);
                    UpdateProgress(index);
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError(MethodBase.GetCurrentMethod().Name, "PlayerCompUploader", $"{ex.ToString()}");
                ErrorString = Resource.GENERICERROR;
                UpdateProgress(index);
                RaiseUploadError(this, new EventArgs());
                return;
            }
            UpdateProgress(index);
            RaiseUploadComplete(this, new EventArgs());
        }

        public override void ShowOldUpdate(long runId, string fileName)
        {
            base.ShowOldUpdate(runId, fileName, UpdateTypes.PlayerComps);
        }
    }
}
