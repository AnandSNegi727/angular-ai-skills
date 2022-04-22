using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using HALo.BulkUpdateUtility.Entities;
using ATI.Loyalty.Common.Utilities;
using HALo.BulkUpdateUtility.DAL;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Configuration;
using ATI.BulkUpdateUtility.Logger;
using ATI.Loyalty.MassImporter.Resources;

namespace HALo.BulkUpdateUtility.Uploader
{
    public class BucketAwardExclusionUploader : BaseUploader
    {
        public override void BeginUpload(string fileName)
        {
            base.BeginUpload(fileName, UpdateTypes.BucketAwardExcludedTimePeriod, UploadBucketAwardBlackOutDate);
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
        private void UploadBucketAwardBlackOutDate()
        {
            int index = 0;
            List<BucketAwardBlackoutDetail> lstBlackoutDetail = new List<BucketAwardBlackoutDetail>();
            try
            {
                foreach (var line in FileLines)
                {
                    var columns = line.Split(',');
                    ErrorString = string.Empty;
                    //If number of columns is incorrect report error.
                    if (columns.Length != 26)
                    {
                        ErrorString = $"{Resource.INVALID} {FileType} {Resource.DASHLINE} {(index + 1)}";
                        RaiseUploadError(this, new EventArgs());
                        return;
                    }

                    var safeData = new SafeData();
                    BucketAwardBlackoutDetail blackoutDetail = new BucketAwardBlackoutDetail();

                    blackoutDetail.BlackOutName = safeData.SafeString(columns[0].Trim());
                    blackoutDetail.BucketAwardTypeName = safeData.SafeString(columns[1].Trim());

                    if (ErrorString == string.Empty && blackoutDetail.BlackOutName == string.Empty)
                    {
                        ErrorString = "Excluded Time Period Name required - Line " + (index + 1);
                    }

                    if (ErrorString == string.Empty && blackoutDetail.BucketAwardTypeName == string.Empty)
                    {
                        ErrorString = "Bucket Award Type Name is required - Line " + (index + 1);
                    }

                    blackoutDetail.ScheduleType = safeData.SafeInt(columns[2].Trim(), 1);

                    if (ErrorString == string.Empty && blackoutDetail.ScheduleType == 0)
                    {
                        ErrorString = "Schedule Type is required - Line " + (index + 1);
                    }

                    if (blackoutDetail.ScheduleType == 1)
                    {
                        string strStartDateTime = safeData.SafeString(columns[3].Trim());
                        if (ErrorString == string.Empty && strStartDateTime == "")
                        {
                            ErrorString = "Excluded Time Period Start Date & Time is required - Line " + (index + 1);
                        }

                        try
                        {
                            blackoutDetail.StartDate = Convert.ToDateTime(strStartDateTime);
                        }
                        catch
                        {
                            ErrorString = "Invalid Excluded Time Period Start Date & Time  - Line " + (index + 1);
                        }

                        string strEndDateTime = safeData.SafeString(columns[4].Trim());
                        if (ErrorString == string.Empty && strEndDateTime == "")
                        {
                            ErrorString = "Excluded Time Period End Date & Time is required - Line " + (index + 1);
                        }

                        try
                        {
                            blackoutDetail.EndDate = Convert.ToDateTime(strEndDateTime);
                        }
                        catch
                        {
                            ErrorString = "Invalid Excluded Time Period End Date & Time  - Line " + (index + 1);
                        }

                        if(string.IsNullOrWhiteSpace(ErrorString) && blackoutDetail.StartDate > blackoutDetail.EndDate)
                        {
                            ErrorString = "End Date should be later than Start Date - Line " + (index + 1);
                        }
                    }

                    if (blackoutDetail.ScheduleType == 2)
                    {
                        bool timeFound = false;

                        TimeSpan time = new TimeSpan();

                        blackoutDetail.MondayAllDay = safeData.SafeBool(columns[5].Trim(), false);
                        if (blackoutDetail.MondayAllDay)
                        {
                            timeFound = true;
                            blackoutDetail.MondayEnabled = true;
                            blackoutDetail.MondayStart = TimeSpan.Parse("00:00:00");
                            blackoutDetail.MondayEnd = TimeSpan.Parse("23:59:59");
                        }
                        else
                        {
                            if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[12].Trim()), out time))
                            {
                                blackoutDetail.MondayStart = time;

                                if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[13].Trim()), out time))
                                {
                                    blackoutDetail.MondayEnd = time;
                                }
                                else
                                {
                                    ErrorString = "Monday End Time is required - Line " + (index + 1);
                                }

                                timeFound = true;
                                blackoutDetail.MondayEnabled = true;
                            }
                        }

                        blackoutDetail.TuesdayAllDay = safeData.SafeBool(columns[6].Trim(), false);
                        if (blackoutDetail.TuesdayAllDay)
                        {
                            timeFound = true;
                            blackoutDetail.TuesdayEnabled = true;
                            blackoutDetail.TuesdayStart = TimeSpan.Parse("00:00:00");
                            blackoutDetail.TuesdayEnd = TimeSpan.Parse("23:59:59");
                        }
                        else
                        {
                            if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[14].Trim()), out time))
                            {
                                blackoutDetail.TuesdayStart = time;

                                if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[15].Trim()), out time))
                                {
                                    blackoutDetail.TuesdayEnd = time;
                                }
                                else
                                {
                                    ErrorString = "Tuesday End Time is required - Line " + (index + 1);
                                }

                                timeFound = true;
                                blackoutDetail.TuesdayEnabled = true;
                            }
                        }


                        blackoutDetail.WednesdayAllDay = safeData.SafeBool(columns[7].Trim(), false);
                        if (blackoutDetail.WednesdayAllDay)
                        {
                            timeFound = true;
                            blackoutDetail.WednesdayEnabled = true;
                            blackoutDetail.WednesdayStart = TimeSpan.Parse("00:00:00");
                            blackoutDetail.WednesdayEnd = TimeSpan.Parse("23:59:59");
                        }
                        else
                        {
                            if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[16].Trim()), out time))
                            {
                                blackoutDetail.WednesdayStart = time;

                                if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[17].Trim()), out time))
                                {
                                    blackoutDetail.WednesdayEnd = time;
                                }
                                else
                                {
                                    ErrorString = "Wednesday End Time is required - Line " + (index + 1);
                                }

                                timeFound = true;
                                blackoutDetail.WednesdayEnabled = true;
                            }
                        }


                        blackoutDetail.ThursdayAllDay = safeData.SafeBool(columns[8].Trim(), false);
                        if (blackoutDetail.ThursdayAllDay)
                        {
                            timeFound = true;
                            blackoutDetail.ThursdayEnabled = true;
                            blackoutDetail.ThursdayStart = TimeSpan.Parse("00:00:00");
                            blackoutDetail.ThursdayEnd = TimeSpan.Parse("23:59:59");
                        }
                        else
                        {
                            if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[18].Trim()), out time))
                            {
                                blackoutDetail.ThursdayStart = time;

                                if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[19].Trim()), out time))
                                {
                                    blackoutDetail.ThursdayEnd = time;
                                }
                                else
                                {
                                    ErrorString = "Thursday End Time is required - Line " + (index + 1);
                                }

                                timeFound = true;
                                blackoutDetail.ThursdayEnabled = true;
                            }
                        }

                        blackoutDetail.FridayAllDay = safeData.SafeBool(columns[9].Trim(), false);
                        if (blackoutDetail.FridayAllDay)
                        {
                            timeFound = true;
                            blackoutDetail.FridayEnabled = true;
                            blackoutDetail.FridayStart = TimeSpan.Parse("00:00:00");
                            blackoutDetail.FridayEnd = TimeSpan.Parse("23:59:59");
                        }
                        else
                        {
                            if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[20].Trim()), out time))
                            {
                                blackoutDetail.FridayStart = time;

                                if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[21].Trim()), out time))
                                {
                                    blackoutDetail.FridayEnd = time;
                                }
                                else
                                {
                                    ErrorString = "Friday End Time is required - Line " + (index + 1);
                                }

                                timeFound = true;
                                blackoutDetail.FridayEnabled = true;
                            }
                        }

                        blackoutDetail.SaturdayAllDay = safeData.SafeBool(columns[10].Trim(), false);
                        if (blackoutDetail.SaturdayAllDay)
                        {
                            timeFound = true;
                            blackoutDetail.SaturdayEnabled = true;
                            blackoutDetail.SaturdayStart = TimeSpan.Parse("00:00:00");
                            blackoutDetail.SaturdayEnd = TimeSpan.Parse("23:59:59");
                        }
                        else
                        {
                            if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[22].Trim()), out time))
                            {
                                blackoutDetail.SaturdayStart = time;

                                if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[23].Trim()), out time))
                                {
                                    blackoutDetail.SaturdayEnd = time;
                                }
                                else
                                {
                                    ErrorString = "Saturday End Time is required - Line " + (index + 1);
                                }

                                timeFound = true;
                                blackoutDetail.SaturdayEnabled = true;
                            }
                        }

                        blackoutDetail.SundayAllDay = safeData.SafeBool(columns[11].Trim(), false);
                        if (blackoutDetail.SundayAllDay)
                        {
                            timeFound = true;
                            blackoutDetail.SundayEnabled = true;
                            blackoutDetail.SundayStart = TimeSpan.Parse("00:00:00");
                            blackoutDetail.SundayEnd = TimeSpan.Parse("23:59:59");
                        }
                        else
                        {
                            if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[24].Trim()), out time))
                            {
                                blackoutDetail.SundayStart = time;

                                if (ErrorString == string.Empty && TimeSpan.TryParse(safeData.SafeString(columns[25].Trim()), out time))
                                {
                                    blackoutDetail.SundayEnd = time;
                                }
                                else
                                {
                                    ErrorString = "Sunday End Time is required - Line " + (index + 1);
                                }

                                timeFound = true;
                                blackoutDetail.SundayEnabled = true;
                            }
                        }

                        if (ErrorString == string.Empty && !timeFound)
                        {
                            ErrorString = "If schedule type is repeating at least one day must have a time  - Line " + (index + 1);
                        }
                    }
                    if (ErrorString != string.Empty)
                    {
                        blackoutDetail.ProcessStatus = 'E';
                        blackoutDetail.Comments = ErrorString;
                    }
                    else
                        blackoutDetail.ProcessStatus = 'O';

                    lstBlackoutDetail.Add(blackoutDetail);
                    index++;
                }

                BulkUpdateDAL.InsertBucketAwardExclusion(base.RunID, lstBlackoutDetail);
                RaiseUploadComplete(this, new EventArgs());
            }
            catch (Exception ex)
            {
                LoggingManagerBulkUpload.LogError("UploadBucketAwardBlackOutDate", "BucketAwardExclusionUploader", $"{ex.ToString()}");
                ErrorString = ex.Message;
                UpdateProgress(index);
                RaiseUploadError(this, new EventArgs());
                return;
            }
        }

        public override void ShowOldUpdate(long runId, string fileName)
        {
            base.ShowOldUpdate(runId, fileName, UpdateTypes.OfferBlackOutDate);
        }
    }
}
