using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.ServiceModel;
using System.Windows.Media.Imaging;

namespace UniMerge.DAL
{
    public class SingleMergeDAL
    {
        #region Private Constants
        private const string IS_VICTIM = "IsVictim";
        private const string FIRST_NAME = "FirstName";
        private const string MIDDLE_NAME = "MiddleName";
        private const string LAST_NAME = "LastName";
        private const int FIRST_ELEMENT = 0;
        private const string TIER_DESCRIPTION = "TierDescription";
        private const string BIRTH_DATE = "BirthDate";
        private const string SMALL_IMAGE = "SmallImage";
        private const string ADDRESS_1 = "Address1";
        private const string ADDRESS_2 = "Address2";
        private const string CITY = "City";
        private const string STATE_CODE = "StateCode";
        private const string ZIP_CODE = "ZipCode";
        private const string COUNTRY_CODE_ID = "CountryCodeID";
        private const string NEXT_LINE = "\n";
        private const string SPACE = " ";
        private const string ACCOUNT_TYPE_MASTER_ID = "AccountTypeMasterID";
        private const string ACCOUNT_TYPE_ID = "AccountTypeID";
        private const string IS_FROZEN = "IsFrozen";
        private const string PROPERTY_ID = "PropertyID";
        private const string STATUS = "Status";
        private const string LONG_STATUS = "LongStatus";
        #endregion

        #region Private Variables
        private IUniMergeWebService _serviceClient = null;
        private ImageUtility _imageUtility = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="SingleMergeDAL" /> class.
        /// </summary>
        public SingleMergeDAL()
        {
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            _imageUtility = new ImageUtility(_serviceClient);
        }

        public SingleMergeDAL(IUniMergeWebService serviceClient)
        {
            _serviceClient = serviceClient;
            _imageUtility = new ImageUtility(_serviceClient);
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Finds the player.
        /// </summary>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <returns></returns>
        public UniMerge.Entities.PlayerInfo FindPlayer(string UniversalPlayerID)
        {
            UniMerge.Entities.PlayerInfo info = new UniMerge.Entities.PlayerInfo();
            info.UniversalPlayerId = UniversalPlayerID;
            try
            {
                long playerId = _serviceClient.GetMergePlayerInfo(info.UniversalPlayerId);

                if (playerId != FIRST_ELEMENT)
                {
                    var dsSurvivors = _serviceClient.GetPlayerDetailsToMerge(playerId);
                    if (dsSurvivors.Tables.Count > FIRST_ELEMENT && dsSurvivors.Tables[FIRST_ELEMENT].Rows.Count > FIRST_ELEMENT)
                    {
                        info.IsPlayerVictim = Convert.ToInt32(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][IS_VICTIM]) == 1 ? true : false;
                        info.PlayerId = playerId;
                        info.PlayerName = string.Format("{0} {1} {2}",
                            (dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][FIRST_NAME] != DBNull.Value
                                ? Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][FIRST_NAME]).Trim()
                                : String.Empty),
                            (dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][MIDDLE_NAME] != DBNull.Value
                                ? Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][MIDDLE_NAME]).Trim()
                                : String.Empty),
                            (dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][LAST_NAME] != DBNull.Value
                                ? Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][LAST_NAME]).Trim()
                                : String.Empty));

                        info.CurrentTier = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][TIER_DESCRIPTION] != DBNull.Value
                            ? Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][TIER_DESCRIPTION]).Trim()
                            : String.Empty;

                        info.PlayerBirthDate = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][BIRTH_DATE] != DBNull.Value
                            ? Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][BIRTH_DATE]).Trim()
                            : String.Empty;

                        info.TierImage = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][SMALL_IMAGE] != DBNull.Value
                            ? this._imageUtility.GetBitmapImage((byte[])dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][SMALL_IMAGE])
                            : new BitmapImage(new Uri("pack://application:,,,/Images/player-clubcard-default.png"));

                        bool address1Exists = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ADDRESS_1] != DBNull.Value
                                              &&
                                              Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ADDRESS_1]).Trim() !=
                                              string.Empty;
                        bool address2Exists = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ADDRESS_2] != DBNull.Value
                                              &&
                                              Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ADDRESS_2]).Trim() !=
                                              string.Empty;
                        bool cityExists = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][CITY] != DBNull.Value
                                          &&
                                          Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][CITY]).Trim() != string.Empty;
                        bool stateExists = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][STATE_CODE] != DBNull.Value
                                           &&
                                           Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][STATE_CODE]).Trim() !=
                                           string.Empty;
                        bool zipCodeExists = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ZIP_CODE] != DBNull.Value
                                            &&
                                            Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ZIP_CODE]).Trim() !=
                                            string.Empty;
                        bool countryExists = dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][COUNTRY_CODE_ID] != DBNull.Value
                                             &&
                                             Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][COUNTRY_CODE_ID]).Trim() !=
                                             string.Empty;

                        info.PrimaryAddress = string.Format("{0}{1}{2}{3}{4}{5}",
                            (address1Exists
                                ? Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ADDRESS_1]).Trim()
                                : String.Empty),
                            (address2Exists
                                ? address1Exists
                                    ? NEXT_LINE + Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ADDRESS_2]).Trim()
                                    : Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ADDRESS_2]).Trim()
                                : String.Empty),
                            (cityExists
                                ? address1Exists || address2Exists
                                    ? NEXT_LINE + Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][CITY]).Trim() + SPACE
                                    : Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][CITY]).Trim() + SPACE
                                : String.Empty),
                            (stateExists
                                ? cityExists
                                    ? Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][STATE_CODE]).Trim() + SPACE
                                    : address1Exists || address2Exists
                                        ? NEXT_LINE + Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][STATE_CODE]).Trim() +
                                          SPACE
                                        : Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][STATE_CODE]).Trim() + SPACE
                                : String.Empty),
                            (zipCodeExists
                                ? cityExists || stateExists
                                    ? Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ZIP_CODE]).Trim()
                                    : address1Exists || address2Exists
                                        ? NEXT_LINE + Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ZIP_CODE]).Trim()
                                        : Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ZIP_CODE]).Trim()
                                : String.Empty),
                            (countryExists
                                ? address1Exists || address2Exists || cityExists || stateExists || zipCodeExists
                                    ? NEXT_LINE + Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][COUNTRY_CODE_ID]).Trim()
                                    : Convert.ToString(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][COUNTRY_CODE_ID]).Trim()
                                : String.Empty));
                        info.EnrollmentTypeMasterID = Convert.ToInt64(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ACCOUNT_TYPE_MASTER_ID]);
                        info.EnrollmentTypeID = Convert.ToInt64(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][ACCOUNT_TYPE_ID]);
                        info.PlayAt = _serviceClient.GetPropPlay(playerId);
                        info.IsPlayerLoaded = true;
                        info.IsPromoAccountLocked = Convert.ToBoolean(dsSurvivors.Tables[FIRST_ELEMENT].Rows[FIRST_ELEMENT][IS_FROZEN]);
                    }

                    byte[] image = _serviceClient.GetPlayerImage(playerId, "P");

                    if (image != null)
                    {
                        BitmapImage img = new BitmapImage();
                        img.BeginInit();
                        img.StreamSource = new MemoryStream(image);
                        img.CacheOption = BitmapCacheOption.OnLoad;
                        img.EndInit();
                        info.PlayerImage = img;
                    }
                    info.IsSearchFailed = false;
                }
                else
                {
                    info.IsSearchFailed = true;
                }
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("FindPlayer", "UniMerge.SingleMergeDAL", ex.ToString());
            }
            return info;
        }

        /// <summary>
        /// Adjusts the length of the universal player identifier.
        /// </summary>
        /// <param name="strUnivPlayerId">The string univ player identifier.</param>
        /// <returns></returns>
        public string AdjustUniversalPlayerIdLength(string strUnivPlayerId)
        {
            string retString = strUnivPlayerId;
            string LeftPart = string.Empty;
            string RightPart = string.Empty;

            if (!string.IsNullOrEmpty(strUnivPlayerId))
            {
                if (strUnivPlayerId.Length > 2)
                {
                    if (!App.ConfigValues.AccountDigitConversion)
                    {
                        LeftPart = strUnivPlayerId.Trim().Substring(FIRST_ELEMENT, 2);
                        RightPart = strUnivPlayerId.Trim().Substring(2);
                        if (RightPart.Length < 9)
                        {
                            RightPart = RightPart.PadLeft(9, '0');
                        }
                        else if (RightPart.Length > 9)
                        {
                            RightPart = RightPart.Substring(RightPart.Length - 9);
                        }
                    }
                    else
                    {
                        RightPart = strUnivPlayerId.Trim().Substring(FIRST_ELEMENT);
                        if (RightPart.Length < 9)
                        {
                            RightPart = RightPart.PadLeft(9, '0');
                        }
                        else if (RightPart.Length > 9)
                        {
                            RightPart = RightPart.Substring(RightPart.Length - 9);
                        }
                    }
                    retString = LeftPart + RightPart;
                }

            }
            return retString.ToUpper();
        }

        /// <summary>
        /// Gets the inquiry status.
        /// </summary>
        /// <param name="propertyList">The property list.</param>
        /// <param name="enquirySessionId">The enquiry session identifier.</param>
        /// <param name="action">The action.</param>
        /// <returns></returns>
        public List<InquiryStatus> GetInquiryStatus(string propertyList, long enquirySessionId, string action)
        {
            List<InquiryStatus> statusList = new List<InquiryStatus>();

            try
            {
                if (_serviceClient != null)
                {
                    DataSet dsStatus = _serviceClient.GetInquiryStatus(propertyList, enquirySessionId, action);

                    if (dsStatus != null && dsStatus.Tables.Count > FIRST_ELEMENT)
                    {
                        foreach (DataRow item in dsStatus.Tables[FIRST_ELEMENT].Rows)
                        {
                            InquiryStatus status = new InquiryStatus();
                            status.PropertyID = Convert.ToInt64(item[PROPERTY_ID]);
                            status.Status = Convert.ToString(item[STATUS]);
                            status.LongStatus = Convert.ToString(item[LONG_STATUS]);
                            statusList.Add(status);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _serviceClient?.ErrorLog("GetInquiryStatus", "UniMerge.SingleMergeDAL", ex.ToString());
            }
            return statusList;
        }

        public  string GetUniversalPlayerID(string strUnivPlayerId, out string externalPlayerID)
        {
            externalPlayerID = string.Empty;
            if (strUnivPlayerId.Length < 9)
            {
                strUnivPlayerId = strUnivPlayerId.PadLeft(9, '0');
            }
            else if (strUnivPlayerId.Length == 10)
            {
                strUnivPlayerId = strUnivPlayerId.PadLeft(11, '0');
            }

            // Convert 11 Digit from 9
            if (App.ConfigValues.AccountDigitConversion && strUnivPlayerId.Length == 9)
            {
                externalPlayerID = strUnivPlayerId;
                strUnivPlayerId = _serviceClient.ConvertFromNineDigitPlayerID(strUnivPlayerId);
            }

            return strUnivPlayerId.ToUpper();
        }        
        #endregion
    }
}
