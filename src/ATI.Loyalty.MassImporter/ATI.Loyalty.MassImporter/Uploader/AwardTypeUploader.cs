using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ATI.BulkUpdateUtility.Logger;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.BulkUpdateUtility.API_Helper;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Entities;
using ATI.Loyalty.MassImporter.Resources;
using TimeZoneHelper = ATI.Loyalty.BulkUpdateUtility.Helper.TimeZoneHelper;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public class AwardTypeUploader : BaseUploader
    {
        static int index;
        static object lockObject = new object();
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.AwardType, UploadAwardType);
        }
        private void UploadAwardType()
        {

            index = 0;
            try
            {
                ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
                var bucketViewList = objApiHelper.ValidateBucketViews();
                var lstBucketAwardType = new ConcurrentBag<BucketAwardType>();
                var lstBuckets = objApiHelper.GetBuckets();
                List<Tuple<int, string>> allRows = new List<Tuple<int, string>>();
                int i = 0;
                foreach (var item in FileLines)
                {
                    allRows.Add(new Tuple<int, string>(++i, item));
                }
                
                Parallel.ForEach(allRows, line =>
                {
                    var columns = line.Item2.Split(',');

                    //If number of columns is incorrect report error.
                    if (columns.Length != 7 && columns.Length != 8)
                    {
                        ErrorString = $"{Resource.INVALID} {FileType} {Resource.DASHLINE} {line.Item1}";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }

                    var safeData = new SafeData();

                    string name = safeData.SafeString(columns[0].Trim());
                    string bucketView = safeData.SafeString(columns[1].Trim());
                    string corpProp = safeData.SafeString(columns[2].Trim());
                    decimal amount = safeData.SafeDecimal(columns[5].Trim(), 0);                  
                    bool isPrivate = false;
                    bool isKiosk = false;
                    string status = "O";
                    string comments = string.Empty;                   

                    if (columns.Length == 8 && safeData.SafeString(columns[6].Trim()).ToUpper().Equals(GlobalConstants.Yes))
                    {
                        isKiosk = true;
                    }

                    if (columns.Length == 8 && safeData.SafeString(columns[7].Trim()).ToUpper().Equals(GlobalConstants.Yes))
                    {
                        isPrivate = true;
                    }

                    if(isPrivate && !App.IsPrivateAwardUpload)
					{						
						ErrorString = $"{Resource.NOPERMISSIONPRIVATEAWARD} {line.Item1}";
						this.HandleSkips(ref index, ErrorString);
						return;
					}

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        ErrorString = $"{Resource.NAMEISREQUIRED} {line.Item1}";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(bucketView))
                    {
                        ErrorString = $"{Resource.BUCKETVIEWISREQUIRED} {line.Item1}";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(corpProp))
                    {
                        ErrorString = $"{Resource.CORPPROPISREQUIRED} {line.Item1}";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }

                    string strStartDate = safeData.SafeString(columns[3].Trim());
                    if (string.IsNullOrWhiteSpace(strStartDate))
                    {
                        ErrorString = $"{Resource.STARTDATETIMEISREQUIRED} {line.Item1} ";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }
                    DateTime startDateTime = new DateTime();
                    try
                    {                        
                        startDateTime = Convert.ToDateTime(strStartDate);
                    }
                    catch
                    {
                        ErrorString = $"{Resource.INVALIDSTARTDATE} {line.Item1}";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }

                    string strEndtDate = safeData.SafeString(columns[4].Trim());
                    if (string.IsNullOrWhiteSpace(strEndtDate))
                    {
                        ErrorString = $"{Resource.ENDDATETIMEISREQUIRED} {line.Item1}";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }
                    DateTime endDateTime = new DateTime();
					try
					{                      
						endDateTime = Convert.ToDateTime(strEndtDate);
					}
					catch
                    {
                        ErrorString = $"{Resource.INVALIDENDDATE} {line.Item1}";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }

                    if (amount == 0)
                    {
                        ErrorString = $"{Resource.AMOUNTISREQUIRED} {line.Item1}";
                        this.HandleSkips(ref index, ErrorString);
                        return;
                    }

                    if (!bucketViewList.Any(s => s.DisplayName.Equals(bucketView, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        status = "E";
                        comments = "Invalid BucketView";
                    }
                    else if (lstBuckets?.FirstOrDefault(x => x.BucketViewInfos.Any(y => y.BucketViewId == bucketViewList.Where(s => s.DisplayName.Equals(bucketView, StringComparison.InvariantCultureIgnoreCase))?.FirstOrDefault().Id))?.IsPointInTime == true)
                    {
                        status = "E";
                        comments = "Awards Not Allowed For Dcomp Bucket";
                    }
                    var currentUniverseTime = TimeZoneHelper.GetUniverseDateTime(DateTime.Now);
                    lstBucketAwardType.Add(new BucketAwardType
                    {
                        Amount = amount,
                        Name = name,
                        BucketView = bucketView,
                        CorpProp = corpProp,
                        StartDate = startDateTime,
                        EndDate = endDateTime,
                        IsKiosk = isKiosk,
                        Comments = comments,
                        ProcessStatus = status,
                        ProcessStatusDate = currentUniverseTime,
                        RunId = RunID,
                        CreatedBy = App.CurrentUserID,
                        CreatedDate = currentUniverseTime,
                        IsPrivate = isPrivate
                    });

                    UploadIdList.Add(1);
                    Interlocked.Increment(ref index);
                    if (index % 50 == 0)
                    {
                        int uploadCount = 0;
                        lock (lockObject)
                        {
                            uploadCount = index - SkippedCounts + 1;
                        }
                        //Update Progress
                        UpdateProgress(uploadCount);
                    }
                });
                this.PerformSerializedValidation(lstBucketAwardType.ToList());
                BulkUpdateDAL.InsertAwardType(lstBucketAwardType.ToList());
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError("UploadAwardType", "AwardTypeUploader", $"{ex.ToString()}");
                ErrorString = Resource.GENERICERROR;
                UpdateProgress(index);
                RaiseUploadError(this, new EventArgs());
                return;
            }
            UpdateProgress(index - SkippedCounts);
            RaiseUploadComplete(this, new EventArgs());

        }

        private void PerformSerializedValidation(List<BucketAwardType> lstBucketAwardType)
        {
            var possibleDuplicateRecords = lstBucketAwardType.GroupBy(bat => bat.Name).Where(x => x.Count() > 1).Select(p => p.First());
            Parallel.ForEach(possibleDuplicateRecords, duplicateAwardTypeItem =>
            {
                var correctAwards = lstBucketAwardType.Where(x => x.Name.Equals(duplicateAwardTypeItem.Name, StringComparison.InvariantCultureIgnoreCase)
                && !x.CorpProp.Equals(duplicateAwardTypeItem.CorpProp, StringComparison.InvariantCultureIgnoreCase)
                && x.Amount.Equals(duplicateAwardTypeItem.Amount)
                && x.BucketView.Equals(duplicateAwardTypeItem.BucketView, StringComparison.InvariantCultureIgnoreCase)
                && x.StartDate.Equals(duplicateAwardTypeItem.StartDate)
                && x.EndDate.Equals(duplicateAwardTypeItem.EndDate)
                && x.IsKiosk.Equals(duplicateAwardTypeItem.IsKiosk)).GroupBy(bat => bat.CorpProp).Select(p => p.First());
                
                lstBucketAwardType.Where(x => x.Name.Equals(duplicateAwardTypeItem.Name, StringComparison.InvariantCultureIgnoreCase)).Skip(1).Except(correctAwards).ToList().ForEach(x =>
                {
                    x.ProcessStatus = "E";
                    x.Comments = "Duplicate Record Uploaded";
                });
            });
        }

        public override void ShowOldUpdate(long runId, string fileName)
        {
            base.ShowOldUpdate(runId, fileName, UpdateTypes.AwardType);
        }
    }
}
