using System;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.BulkUpdateUtility.Uploader;
using ATI.Loyalty.BulkUpdateUtility;
using Ati.BulkUpdateUtility.Entities;
using System.Collections.Generic;
using ATI.Loyalty.BulkUpdateUtility.API_Helper;
using System.Linq;
using ATI.BulkUpdateUtility.Logger;
using Ati.Buckets.Models.BO.BucketView;
using ATI.Loyalty.MassImporter.Resources;

namespace Ati.BulkUpdateUtility.Uploader
{
	public class BucketAdjustmentUploader : BaseUploader
	{
		public override void BeginUpload(string fileName)
		{
			base.BeginUpload(fileName, UpdateTypes.BucketAdjustment, UploadBucketAdjustment);
		}
		/// <summary>
		/// Uploads the point.
		/// </summary>
		protected void UploadBucketAdjustment()
		{
			int index = 0;
			try
			{
				ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
				(List<BucketViewInfo> bucketViewList, Dictionary<long, bool> dictFreePlay) = objApiHelper.BucketAdjustmentBucketViews();

				List<BucketAdjustment> lstAdjustment = new List<BucketAdjustment>();
				foreach (var line in FileLines)
				{
					string status = "O";
					string comments = string.Empty;
					var columns = line.Split(',');

					//If number of columns is incorrect report error.
					if (columns.Length != 8)
					{
						ErrorString = $"{Resource.INVALID} {FileType} {Resource.DASHLINE} {(index + 1)}";
						RaiseUploadError(this, new EventArgs());
						return;
					}

					SafeData safeData = new SafeData();
					//Push Data to DB

					string universalId = columns[0].Trim();
					double adjustmentBalance = safeData.SafeDouble(columns[1], 0);
					DateTime adjustmentDate = safeData.SafeDateTime(columns[2]);
					string corpProp = safeData.SafeString(columns[3]);
					string bucketViewName = columns[4].Trim();
					string bucketName = columns[5].Trim();
					DateTime? expirationDate = string.IsNullOrWhiteSpace(columns[6]) ? (DateTime?)null : safeData.SafeDateTime(columns[6]);
					string isUniversalField = safeData.SafeString(columns[7]);
					bool isFreePlay = false;
					bool? isUniversalAdjustment = null;


					if (string.IsNullOrWhiteSpace(universalId))
					{
						ErrorString = $"{Resource.UNIVERSALIDREQUIRED} {Resource.DASHLINE} " + (index + 1);
						UpdateProgress(index);
						RaiseUploadError(this, new EventArgs());
						return;
					}

					if (string.IsNullOrWhiteSpace(bucketViewName))
					{
						ErrorString = $"{Resource.BUCKETVIEWISREQUIRED} {Resource.DASHLINE} " + (index + 1);
						UpdateProgress(index);
						RaiseUploadError(this, new EventArgs());
						return;
					}

					if (string.IsNullOrWhiteSpace(bucketName))
					{
						ErrorString = $"{Resource.BUCKETREQUIRED} {Resource.DASHLINE} " + (index + 1);
						UpdateProgress(index);
						RaiseUploadError(this, new EventArgs());
						return;
					}

					if (adjustmentBalance == 0)
					{
						ErrorString = $"{Resource.INVALIDADJUSTMENTAMOUNT} {Resource.DASHLINE} " + (index + 1);
						UpdateProgress(index);
						RaiseUploadError(this, new EventArgs());
						return;
					}

					if (string.IsNullOrWhiteSpace(corpProp))
					{
						ErrorString = $"{Resource.CORPPROPISREQUIRED} {Resource.DASHLINE} " + (index + 1);
						UpdateProgress(index);
						RaiseUploadError(this, new EventArgs());
						return;
					}

					if (adjustmentDate == DateTime.MinValue || adjustmentDate > DateTime.Today.AddDays(1).AddMilliseconds(-1))
					{
						ErrorString = $"{Resource.INVALIDADJUSTMENTDATE} {Resource.DASHLINE} " + (index + 1);
						UpdateProgress(index);
						RaiseUploadError(this, new EventArgs());
						return;
					}

					BucketViewInfo bucketView = bucketViewList.
						Where(s => s.DisplayName.Equals(bucketViewName, StringComparison.InvariantCultureIgnoreCase))
						.FirstOrDefault();

					if (bucketView == null || bucketView.Id == 0)
					{
						status = "E";
						comments = "Invalid Bucket";
					}


					if (string.IsNullOrWhiteSpace(comments))
					{
						BucketViewInfo bucket = bucketViewList.
					   Where(s => s.DisplayName.Equals(bucketName, StringComparison.InvariantCultureIgnoreCase))
					   .FirstOrDefault();
						

						if (string.IsNullOrWhiteSpace(comments) && (bucket == null || bucket.Id == 0))
						{
							status = "E";
							comments = "Invalid Bucket";
						}
						else
						{
							dictFreePlay.TryGetValue(bucket.Id, out isFreePlay);
						}

						if (string.IsNullOrWhiteSpace(comments) && isFreePlay && adjustmentBalance > 0 && expirationDate != null && (expirationDate == DateTime.MinValue || expirationDate < DateTime.Today))
						{
							ErrorString = $"{Resource.INVALIDEXPIRATIONDATE} {Resource.DASHLINE} " + (index + 1);
							UpdateProgress(index);
							RaiseUploadError(this, new EventArgs());
							return;
						}

						if (string.IsNullOrWhiteSpace(comments) && isFreePlay && isUniversalField == "Y")
							isUniversalAdjustment = true;
					}
					lstAdjustment.Add(new BucketAdjustment
					{
						Bucket = bucketName,
						BucketView = bucketViewName,
						IsFreePlay = isFreePlay,
						Comments = comments,
						AdjustedAmount = adjustmentBalance,
						ExpirationDate = (isFreePlay) ? expirationDate : null,
						IsUniversal = (isFreePlay) ? isUniversalAdjustment : null,
						ProcessStatus = status,
						ProcessStatusDate = DateTime.Now,
						CorpProp = corpProp,
						TransactionDate = adjustmentDate,
						UniversalPlayerId = universalId,
						RunId = RunID,
						CreatedBy = App.UserIdForApi,
						CreatedDate = DateTime.Now
					});
					index++;

					if (index % 50 == 0)
					{
						//Update Progress
						UpdateProgress(index);
					}
				}
				BulkUpdateDAL.InsertBucketAdjustment(lstAdjustment);
			}
			catch (Exception ex)
			{
				LoggingManagerBulkUpload.LogError("UploadBucketAdjustment", "BucketAdjustmentUploader", $"{ex}");
				ErrorString = Resource.BUCKETADJUSTMENTUPLOADFAILED;
				UpdateProgress(index);
				RaiseUploadError(this, new EventArgs());
				return;
			}
			UpdateProgress(index);
			RaiseUploadComplete(this, new EventArgs());
		}

		public override void ShowOldUpdate(long runId, string fileName)
		{
			base.ShowOldUpdate(runId, fileName, UpdateTypes.BucketAdjustment);
		}
	}
}
