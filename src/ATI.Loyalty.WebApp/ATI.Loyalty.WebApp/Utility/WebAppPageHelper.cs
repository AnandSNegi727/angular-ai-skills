using Api.ResponseModel;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.TripConfiguration;
using Ati.Buckets.Models.BO.TripConfiguration.TripViews;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.Enums.Bucket;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using G1 = System.Text.RegularExpressions;
using Data2 = ATI.Loyalty.Common.Data2.DAL.Abstractions;
using Data3 = ATI.Loyalty.Common.Data;

namespace ATI.Loyalty.WebApp.Utils
{
    /// <summary>
    /// Placeholder for page helper methods
    /// </summary>
    public static class WebAppPageHelper
    {
        private const string LoyaltyUiBaseUrlSystemSettingKey = "AutoConfig.Address";
        private const string LoginPageVirtualPath = "~/Login.aspx";
        private const string SessionOutPageVirtualPath = "~/SessionOut.aspx";
        private const string ContinueIdsLogoutQuery = "continueIdsLogout=1";
        private const string PostIdsLogoutCallbackQuery = "idslogout=1";

        /// <summary>
        /// Modifies GameParPercentage and CalcTheoPct values on basis of permission when data fields are returned column wise
        /// </summary>
        /// <param name="dsRatings"></param>
        /// <param name="groupPermission"></param>
        public static void ModifyRatingDataUsingGroupPermissionColumnWise(DataSet dsRatings, GroupPermissionInfo groupPermission)
        {
            if (groupPermission != null)
            {
                string gameParPercentage = "GameParPercentage";
                string calcTheoPct = "CalcTheoPct";
                string fixedValue = "0.00";

                bool modifyGameParPercent = !groupPermission.GAMEPARPERCENTAGE && dsRatings.Tables[0].Columns.Contains(gameParPercentage);
                bool modifycalcTheoPct = !groupPermission.CALCTHEOPCT && dsRatings.Tables[0].Columns.Contains(calcTheoPct);

                if (modifyGameParPercent || modifycalcTheoPct)
                {
                    for (int i = 0; i < dsRatings.Tables[0].Rows.Count; i++)
                    {
                        if (modifyGameParPercent)
                        {
                            dsRatings.Tables[0].Rows[i][gameParPercentage] = fixedValue;
                        }
                        if (modifycalcTheoPct)
                        {
                            dsRatings.Tables[0].Rows[i][calcTheoPct] = fixedValue;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// /// Modifies GameParPercentage and CalcTheoPct values on basis of permission when data fields are returned row wise
        /// </summary>
        /// <param name="dsRatings"></param>
        /// <param name="groupPermission"></param>
        public static void ModifyRatingDataUsingGroupPermissionRowWise(DataSet dsRatings, GroupPermissionInfo groupPermission)
        {
            if (groupPermission != null)
            {
                string gameParPercentage = "GameParPercentage";
                string calcTheoPct = "CalcTheoPct";
                string fixedValue = "0.00";
                string name = "Name";
                string value = "Value";

                bool modifyGameParPercent = !groupPermission.GAMEPARPERCENTAGE;
                bool modifycalcTheoPct = !groupPermission.CALCTHEOPCT;

                if (modifyGameParPercent || modifycalcTheoPct)
                {
                    for (int i = 0; i < dsRatings.Tables[0].Rows.Count; i++)
                    {
                        if (modifyGameParPercent && string.Equals(Convert.ToString(dsRatings.Tables[0].Rows[i][name]), gameParPercentage, StringComparison.InvariantCultureIgnoreCase))
                        {
                            dsRatings.Tables[0].Rows[i][value] = fixedValue;
                        }
                        else if (modifycalcTheoPct && string.Equals(Convert.ToString(dsRatings.Tables[0].Rows[i][name]), calcTheoPct, StringComparison.InvariantCultureIgnoreCase))
                        {
                            dsRatings.Tables[0].Rows[i][value] = fixedValue;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets Local Property Datetime
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        public static DateTime GetPropertyDateTime(long propertyId)
        {
            return TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);
        }

        /// <summary>
        /// Gets Local Property Datetime offset
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        public static DateTimeOffset GetPropertyDateTimeOffset(long propertyId)
        {
            TimeZoneInfo propertyTimeZone = TimeZoneInfo.FindSystemTimeZoneById(TimeZoneHelper.Instance.GetTimeZoneByPropertyId(propertyId));
            return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, propertyTimeZone);
        }

        public static string GetTimeSpan(double duration)
        {
            TimeSpan t = TimeSpan.FromSeconds(duration);
            string formatedTime = string.Format("{0:D2}:{1:D2}:{2:D2}", ((t.Days * 24) + t.Hours), t.Minutes, t.Seconds);
            return formatedTime;
        }

        public static bool IsDataPointInExist(this List<TripDataPointUserAttributeMapping> configTripDataPoints, List<TripDataPoints> allDataPoints, string dataPointName)
        {
            bool isDataPointExists = false;
            if (configTripDataPoints.IsNullOrEmpty() && allDataPoints.IsNullOrEmpty()) return false;
            foreach (var item in configTripDataPoints)
            {
                isDataPointExists = allDataPoints.Any(p => p.TripDataPointID.Equals(item.TripDataPointID) && p.TripDataPointName.Equals(dataPointName));
                if (isDataPointExists) break;
            }
            return isDataPointExists;
        }

        public static Dictionary<string, List<RatingType>> DataPointsAndRatingMapping()
        {
            Dictionary<string, List<RatingType>> dataPointsAndRatingMappings = new Dictionary<string, List<RatingType>>();

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.ACTUAL_WIN_LOSS, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Bingo),
                    RatingTypeName = RatingTypesEnum.Bingo.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.SPEND, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Hotel),
                    RatingTypeName = RatingTypesEnum.Hotel.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Retail),
                    RatingTypeName = RatingTypesEnum.Retail.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.ADS, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Hotel),
                    RatingTypeName = RatingTypesEnum.Hotel.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Retail),
                    RatingTypeName = RatingTypesEnum.Retail.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.THEO, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.AVERAGE_DAILY_THEO, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.AVERAGE_DAILY_WIN, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Bingo),
                    RatingTypeName = RatingTypesEnum.Bingo.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.COIN_IN, new List<RatingType>
            {
                 new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.BUY_IN, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Bingo),
                    RatingTypeName = RatingTypesEnum.Bingo.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.AVERAGE_BET, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.EARNED_TIER_POINTS, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Bingo),
                    RatingTypeName = RatingTypesEnum.Bingo.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Poker),
                    RatingTypeName = RatingTypesEnum.Poker.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Hotel),
                    RatingTypeName = RatingTypesEnum.Hotel.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Retail),
                    RatingTypeName = RatingTypesEnum.Retail.ToString()
                }
            });

            dataPointsAndRatingMappings.Add(TripDataPointsConstants.TIME_PLAYED, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Poker),
                    RatingTypeName = RatingTypesEnum.Poker.ToString()
                }
            });

            return dataPointsAndRatingMappings;

        }

        public static Dictionary<string, List<RatingType>> GamingStatisticsDataPointsAndRatingMapping()
        {
            Dictionary<string, List<RatingType>> dataPointsAndRatingMappings = new Dictionary<string, List<RatingType>>();
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.ACTUAL_WIN_LOSS, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
            });
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.EARNED_TIER_POINTS, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Bingo),
                    RatingTypeName = RatingTypesEnum.Bingo.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Poker),
                    RatingTypeName = RatingTypesEnum.Poker.ToString()
                }
            });
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.POINTS_EARNED, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
                ,
                    new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Bingo),
                    RatingTypeName = RatingTypesEnum.Bingo.ToString()
                },
                    new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                    new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Poker),
                    RatingTypeName = RatingTypesEnum.Poker.ToString()
                }
            });
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.THEO, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Race),
                    RatingTypeName = RatingTypesEnum.Race.ToString()
                }
            });
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.COIN_IN, new List<RatingType>
            {
                 new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                }
            });
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.BUY_IN, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Bingo),
                    RatingTypeName = RatingTypesEnum.Bingo.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                }
            });
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.TIME_PLAYED, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Keno),
                    RatingTypeName = RatingTypesEnum.Keno.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Poker),
                    RatingTypeName = RatingTypesEnum.Poker.ToString()
                }
            });
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.JACKPOT, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                },
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Slots),
                    RatingTypeName = RatingTypesEnum.Slots.ToString()
                }
            });
            dataPointsAndRatingMappings.Add(TripDataPointsConstants.AVERAGE_BET, new List<RatingType>
            {
                new RatingType
                {
                    RatingTypeID = Convert.ToInt64(RatingTypesEnum.Tables),
                    RatingTypeName = RatingTypesEnum.Tables.ToString()
                }
            });

            return dataPointsAndRatingMappings;
        }

        public static void SetDropdownTitle(this ListBox listBox, IEnumerable<PropertyGroups> propertyGroups)
        {
            foreach (ListItem item in listBox.Items)
            {
                if (item.Value != "-1")
                {
                    List<Ati.Buckets.Models.BO.TripConfiguration.Property> PropertyGroupsProperties = propertyGroups?.FirstOrDefault(p => p.ID.Equals(Convert.ToInt64(item.Value)))?.PropertyGroupsProperties;
                    if (PropertyGroupsProperties != null && PropertyGroupsProperties.Count > 0)
                    {
                        var str = String.Join(", ", PropertyGroupsProperties.Select(p => p.PropertyName));
                        item.Attributes.Add("title", str);
                    }
                }
            }
        }

        public static List<TripPeriodAttributes> ExcludeDateRange(this List<TripPeriodAttributes> tripPeriodAttributes, List<string> dateRangeFilters)
        {
            if (dateRangeFilters.IsNullOrEmpty()) return tripPeriodAttributes;
            dateRangeFilters.ForEach(d =>
            {
                tripPeriodAttributes.RemoveAll(x => x.TripPeriodAttributeDisplayName.Equals(d));
            });
            return tripPeriodAttributes;
        }


        /// <summary>
        /// Parses errors out of API call responses
        /// </summary>
        /// <param name="ExceptionMessage"></param>
        /// <param name="errorModel"></param>
        /// <returns></returns>
        public static bool TryParseHttpResponseExceptionMessage(string ExceptionMessage, out ErrorModel errorModel)
        {
            bool parseSucess = false;
            errorModel = null;

            if (!string.IsNullOrEmpty(ExceptionMessage))
            {
                string[] errors = ExceptionMessage.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                if (errors != null && errors.Length == 3)
                {
                    var apiResponseModelInstance = JsonConvert.DeserializeObject<ApiResponseModel<string>>(errors[2]);
                    if (apiResponseModelInstance != null && !apiResponseModelInstance.Success && apiResponseModelInstance.Errors.Count > 0)
                    {
                        errorModel = apiResponseModelInstance.Errors[0];
                        parseSucess = true;
                    }
                }
            }

            return parseSucess;
        }


        /// <summary>
        /// Helper methods for the lists.
        /// </summary>
        public static List<List<T>> GetBatch<T>(this List<T> source, int chunkSize)
        {
            return source
                .Select((x, i) => new { Index = i, Value = x })
                .GroupBy(x => x.Index / chunkSize)
                .Select(x => x.Select(v => v.Value).ToList())
                .ToList();
        }

        public static bool IsIDSLoginEnabled()
        {
            return ConfigurationManager.AppSettings["IsIDSLoginEnabled"] == "Y" ? true : false;
        }

        public static string GetLoyaltyUiBaseUrl()
        {
            try
            {
                string loyaltyDBConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                var systemSettingsDal = new SystemSettingsDal(loyaltyDBConnectionString);
                var loyaltyUiBaseUrl = systemSettingsDal
                    .GetSettingByName(LoyaltyUiBaseUrlSystemSettingKey);

                return NormalizeAbsoluteUrl(string.IsNullOrWhiteSpace(loyaltyUiBaseUrl) ? string.Empty : loyaltyUiBaseUrl);
            }
            catch (Exception ex)
            {
                LoggingManagerSerilog.Log.Error(ex, "Failed to resolve Loyalty UI base URL from system setting {SettingKey}", LoyaltyUiBaseUrlSystemSettingKey);
                return string.Empty;
            }
        }

        public static string GetLoyaltyUiAllowedOrigin()
        {
            try
            {
                string loyaltyUiBaseUrl = GetLoyaltyUiBaseUrl();
                if (string.IsNullOrWhiteSpace(loyaltyUiBaseUrl))
                {
                    return string.Empty;
                }

                Uri loyaltyUiUri;
                if (Uri.TryCreate(loyaltyUiBaseUrl, UriKind.Absolute, out loyaltyUiUri))
                {
                    return loyaltyUiUri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
                }
            }
            catch (Exception ex)
            {
                LoggingManagerSerilog.Log.Error(ex, "Failed to resolve Loyalty UI origin from base URL");
            }

            return string.Empty;
        }

        public static string BuildLoyaltyUiUrl(string relativePath)
        {
            try
            {
                string loyaltyUiBaseUrl = GetLoyaltyUiBaseUrl();
                if (string.IsNullOrWhiteSpace(loyaltyUiBaseUrl))
                {
                    return string.Empty;
                }

                return string.Format("{0}/{1}", loyaltyUiBaseUrl.TrimEnd('/'), (relativePath ?? string.Empty).TrimStart('/'));
            }
            catch (Exception ex)
            {
                LoggingManagerSerilog.Log.Error(ex, "Failed to build Loyalty UI URL for path {RelativePath}", relativePath);
                return string.Empty;
            }
        }

        public static string GetWebAppBaseUrl(HttpRequest request)
        {
            if (request == null)
            {
                return string.Empty;
            }

            return GetWebAppBaseUrl(request.Url, request.ApplicationPath);
        }

        public static string GetWebAppBaseUrl(Uri requestUrl, string applicationPath)
        {
            if (requestUrl == null)
            {
                return string.Empty;
            }

            string authority = requestUrl.GetLeftPart(UriPartial.Authority).TrimEnd('/');
            string normalizedApplicationPath = NormalizeApplicationPath(applicationPath);

            return authority + normalizedApplicationPath;
        }

        public static string BuildWebAppUrl(HttpRequest request, string appRelativePath)
        {
            if (request == null)
            {
                return string.Empty;
            }

            return BuildWebAppUrl(request.Url, request.ApplicationPath, appRelativePath);
        }

        public static string BuildWebAppUrl(Uri requestUrl, string applicationPath, string appRelativePath)
        {
            if (string.IsNullOrWhiteSpace(appRelativePath))
            {
                return GetWebAppBaseUrl(requestUrl, applicationPath);
            }

            Uri absoluteUri;
            if (Uri.TryCreate(appRelativePath, UriKind.Absolute, out absoluteUri))
            {
                return absoluteUri.ToString();
            }

            string webAppBaseUrl = GetWebAppBaseUrl(requestUrl, applicationPath);
            if (string.IsNullOrWhiteSpace(webAppBaseUrl))
            {
                return string.Empty;
            }

            return string.Format(
                "{0}/{1}",
                webAppBaseUrl.TrimEnd('/'),
                NormalizeAppRelativePath(appRelativePath));
        }

        public static string GetWebAppLoginUrl(HttpRequest request)
        {
            return BuildWebAppUrl(request, LoginPageVirtualPath);
        }

        public static string GetContinueIdsLogoutUrl(HttpRequest request)
        {
            return BuildWebAppUrl(request, SessionOutPageVirtualPath + "?" + ContinueIdsLogoutQuery);
        }

        public static string GetPostIdsLogoutCallbackUrl(HttpRequest request)
        {
            return BuildWebAppUrl(request, SessionOutPageVirtualPath + "?" + PostIdsLogoutCallbackQuery);
        }

        public static string GetPostIdsLogoutCallbackUrl(Uri requestUrl, string applicationPath)
        {
            return BuildWebAppUrl(requestUrl, applicationPath, SessionOutPageVirtualPath + "?" + PostIdsLogoutCallbackQuery);
        }

        public static string GetUnifiedLogoutUrl(HttpRequest request)
        {
            return BuildWebAppUrl(request, SessionOutPageVirtualPath);
        }

        public static void RedirectToUnifiedLogout(HttpContext context, string stage)
        {
            if (context == null)
            {
                return;
            }

            string logoutUrl = GetUnifiedLogoutUrl(context.Request);

            context.Response.Redirect(logoutUrl, false);
            context.ApplicationInstance.CompleteRequest();
        }

        private static string NormalizeAbsoluteUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            Uri absoluteUri;
            if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out absoluteUri))
            {
                return string.Empty;
            }

            return absoluteUri.ToString().TrimEnd('/');
        }

        private static string NormalizeApplicationPath(string applicationPath)
        {
            if (string.IsNullOrWhiteSpace(applicationPath) || string.Equals(applicationPath, "/", StringComparison.Ordinal))
            {
                return "/";
            }

            return "/" + applicationPath.Trim('/') + "/";
        }

        private static string NormalizeAppRelativePath(string appRelativePath)
        {
            if (string.IsNullOrWhiteSpace(appRelativePath))
            {
                return string.Empty;
            }

            return appRelativePath
                .Trim()
                .TrimStart('~')
                .TrimStart('/');
        }

        public static int GetFunctionIdByName(string functionName, string adGroupList)
        {
            string loyaltyDBConnectionString = ConfigurationManager.ConnectionStrings[Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            Data2.IUserLoginDAL userLoginDAL = new ATI.Loyalty.Common.Data2.DAL.Repositories.UserLoginDAL(loyaltyDBConnectionString, ATI.Loyalty.Common.Container.Unity.Resolve<Loyalty.Common.Data2.Helper.IRepositoryHelper>());
            var userFunc = userLoginDAL.GetUserFunctions(adGroupList)?.Where(x => x.FunctionName.Equals(functionName)).FirstOrDefault();

            return userFunc == null ? 0 : userFunc.FunctionID;
        }
        public static void GetAdGroupIdHavingMaxAdjustmentLimit(int defaultBucketViewId, int bucketViewId, ConfigADGroupManager adGroupManager, ref long adGroupIdHavingMaxLimit, Dictionary<int, List<long>> adGroupBucketViewMapper)
        {
            decimal maxLimit = 0, maxLimitOfCurrentAdGroup = 0;
            var adgroupsAndLimits = adGroupManager.GetADGroupAdjustmentLimits(defaultBucketViewId);
            if (adgroupsAndLimits.Count > 0)
            {
                foreach (var adGroupId in adGroupBucketViewMapper[bucketViewId])
                {
                    if (adgroupsAndLimits.Exists(x => x.ADGroupID == adGroupId))
                    {
                        maxLimitOfCurrentAdGroup = adgroupsAndLimits.Where(x => x.ADGroupID == adGroupId).FirstOrDefault().MaxAdjustment;
                        if (maxLimitOfCurrentAdGroup > maxLimit)
                        {
                            adGroupIdHavingMaxLimit = adGroupId;
                            maxLimit = maxLimitOfCurrentAdGroup;
                        }
                    }
                }
            }
            else
            {
                Loyalty.Common.Shared.LoggingManager.WriteWarning(string.Format("No adjustment limit found for defaultBucketViewId {0}", defaultBucketViewId));
            }
        }

        public static long GetAdGroupIdTobeUsedForAdjustment(int bucketViewId, int bucketId, ConfigADGroupManager adGroupManager)
        {
            Dictionary<int, List<long>> adGroupBucketViewMapper = (Dictionary<int, List<long>>)HttpContext.Current.Session["BUCKETVIEWTOADGROUPSMAP"];
            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
            extendedBucketViewList = extendedBucketViewList.Where(y => y.IsDefaultBucketView).ToList();
            var defaultbucketView = extendedBucketViewList.Where(z => z.BucketInfo.Where(a => a.Id == bucketId).FirstOrDefault() != null).FirstOrDefault();

            long adGroupIdHavingMaxLimit = adGroupBucketViewMapper[bucketViewId].FirstOrDefault(); //by default assign first ADGroupID. 

            GetAdGroupIdHavingMaxAdjustmentLimit(defaultbucketView.Id, bucketViewId, adGroupManager, ref adGroupIdHavingMaxLimit, adGroupBucketViewMapper);

            Loyalty.Common.Shared.LoggingManager.WriteDebug(string.Format("For adjustment, adgroupid {0}, bucketId {1}, bucketviewid {2}, defaultbucketViewId {3}", adGroupIdHavingMaxLimit, bucketId, bucketViewId, defaultbucketView.Id));
            return adGroupIdHavingMaxLimit;
        }
        public static string ClientBrowserTimeZoneMapperWithWindowsId(string clientBrowserTimeZone)
        {
            string result=string.Empty;         

            //Can add more timezone if required
            switch (clientBrowserTimeZone)
            {               
                case AppConstants.IANAARIZONATIMEZONE:
                    result = AppConstants.WINDOWSTIMEZONEID;
                    break;                    
                default:
                    break;
            }

            return result;
        }

        #region Temporary reward rule playereligibility update flow

        // TODO: This temporary reward rule update flow should be replaced once the finalized integration approach is confirmed.
        public static void UpdateRewardRuleOnDeleteCommand(long ruleId, int groupMasterId, string token, string userName, string domain, string ruleUpdateStatus)
        {
            if (ruleId <= 0)
            {
                return;
            }

            string marketingServiceBaseUrl = GetSystemSettingValue(AppConstants.MarketingInfoApiAddress);
            string rewardRuleApiUrl = string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                "{0}/api/v1/rewardrule/{1}",
                marketingServiceBaseUrl.TrimEnd('/'),
                ruleId);

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var getResponse = httpClient.GetAsync(rewardRuleApiUrl).GetAwaiter().GetResult();
                getResponse.EnsureSuccessStatusCode();
                string requestBody = getResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                requestBody = GetModifiedRewardRuleForUpdate(requestBody, groupMasterId, userName, domain, ruleUpdateStatus);

                using (var content = new StringContent(requestBody, Encoding.UTF8, "application/json"))
                {
                    var response = httpClient.PutAsync(rewardRuleApiUrl, content).GetAwaiter().GetResult();
                    response.EnsureSuccessStatusCode();
                }
            }
        }

        private static string GetModifiedRewardRuleForUpdate(string responseBody, int groupMasterId, string userName, string domain, string ruleUpdateStatus)
        {
            JObject rewardRule = JObject.Parse(responseBody);
            JToken singleRewardRule = rewardRule["result"]?["single"];
            if (singleRewardRule == null)
            {
                return responseBody;
            }

            JArray playerEligibilityCriterias = singleRewardRule["playerEligibility"]?["playerEligibilityCriterias"] as JArray;
            if (playerEligibilityCriterias != null)
            {
                foreach (var criteria in playerEligibilityCriterias)
                {
                    RemovePlayerGroupEligibilityCriteriaFromToken(criteria, groupMasterId);
                }
            }

            NormalizeRewardRuleProperties(singleRewardRule);
            UpdateRewardRuleExtensions(singleRewardRule, userName, domain, ruleUpdateStatus);
            return singleRewardRule.ToString(Formatting.None);
        }

        private static void NormalizeRewardRuleProperties(JToken singleRewardRule)
        {
            JArray properties = singleRewardRule["properties"] as JArray;
            if (properties == null)
            {
                return;
            }

            var normalizedProperties = properties
                .Where(property => property.Type == JTokenType.String)
                .SelectMany(property => Convert.ToString(property).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(property => property.Trim())
                .Where(property => !string.IsNullOrEmpty(property))
                .ToList();

            if (normalizedProperties.Count > 0)
            {
                singleRewardRule["properties"] = new JArray(normalizedProperties);
            }
        }

        private static void UpdateRewardRuleExtensions(JToken singleRewardRule, string userName, string domain, string ruleUpdateStatus)
        {
            singleRewardRule["extensions"] = new JArray
            {
                new JObject
                {
                    ["name"] = "UserName",
                    ["type"] = "stringType",
                    ["value"] = userName
                },
                new JObject
                {
                    ["name"] = "Domain",
                    ["type"] = "stringType",
                    ["value"] = domain
                },
                new JObject
                {
                    ["name"] = "RuleUpdateStatus",
                    ["type"] = "stringType",
                    ["value"] = ruleUpdateStatus
                },
                new JObject
                {
                    ["name"] = "isSourceWebApp",
                    ["type"] = "stringType",
                    ["value"] = "Y"
                }
            };
        }

        private static void RemovePlayerGroupEligibilityCriteriaFromToken(JToken criteria, int groupMasterId)
        {
            if (criteria.Type == JTokenType.String)
            {
                ((JValue)criteria).Value = RemovePlayerGroupEligibilityCriteriaFromExpression(Convert.ToString(criteria), groupMasterId);
                return;
            }

            foreach (JProperty property in criteria.Children<JProperty>())
            {
                if (property.Value.Type == JTokenType.String)
                {
                    property.Value = RemovePlayerGroupEligibilityCriteriaFromExpression(Convert.ToString(property.Value), groupMasterId);
                }
                else
                {
                    RemovePlayerGroupEligibilityCriteriaFromToken(property.Value, groupMasterId);
                }
            }
        }

        private static string RemovePlayerGroupEligibilityCriteriaFromExpression(string criteriaExpression, int groupMasterId)
        {
            if (string.IsNullOrEmpty(criteriaExpression))
            {
                return criteriaExpression;
            }

            string groupCriteriaPattern = string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                @"@fn_IsPlayerInGroup\s*=\s*\{{?\s*{0}\s*\}}?",
                G1.Regex.Escape(groupMasterId.ToString(System.Globalization.CultureInfo.InvariantCulture)));

            string updatedExpression = G1.Regex.Replace(
                criteriaExpression,
                groupCriteriaPattern + @"\s+\bOR\b\s+",
                string.Empty,
                G1.RegexOptions.IgnoreCase);

            updatedExpression = G1.Regex.Replace(
                updatedExpression,
                @"\s+\bOR\b\s+" + groupCriteriaPattern,
                string.Empty,
                G1.RegexOptions.IgnoreCase);

            updatedExpression = G1.Regex.Replace(
                updatedExpression,
                groupCriteriaPattern,
                string.Empty,
                G1.RegexOptions.IgnoreCase);

            updatedExpression = G1.Regex.Replace(updatedExpression, @"\(\s*\)", string.Empty);
            updatedExpression = G1.Regex.Replace(updatedExpression, @"\s+\bOR\b\s*(?=\))", string.Empty, G1.RegexOptions.IgnoreCase);
            updatedExpression = G1.Regex.Replace(updatedExpression, @"(?<=\()\s*\bOR\b\s+", string.Empty, G1.RegexOptions.IgnoreCase);
            updatedExpression = G1.Regex.Replace(updatedExpression, @"\s+\bOR\b\s*$", string.Empty, G1.RegexOptions.IgnoreCase);
            updatedExpression = G1.Regex.Replace(updatedExpression, @"^\s*\bOR\b\s+", string.Empty, G1.RegexOptions.IgnoreCase);
            updatedExpression = G1.Regex.Replace(updatedExpression, @"\(\s*(@fn_IsPlayerInGroup\s*=\s*\{?\s*\d+\s*\}?)\s*\)", "$1", G1.RegexOptions.IgnoreCase);
            updatedExpression = G1.Regex.Replace(updatedExpression, @"\s{2,}", " ");

            return updatedExpression.Trim();
        }

        #endregion

        public static string GetSystemSettingValue(string settingName)
        {
            string loyaltyDBConnectionString = ConfigurationManager.ConnectionStrings[ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING]?.ConnectionString;

            if (string.IsNullOrEmpty(loyaltyDBConnectionString))
                return string.Empty;

            Data3.SystemSettingsDal systemSettingDal = new Data3.SystemSettingsDal(loyaltyDBConnectionString);

            string settingValue = systemSettingDal.GetSettingByName(settingName);

            return settingValue ?? string.Empty;
        }
    }
}
