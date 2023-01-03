using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Transactions;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages.Request.Transactions;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Data.BackendAPIHelper;

namespace BUSINESS.Manager
{
    public class TourManager : ITourManager
    {
        #region Constants
        private const string TRANS_STATION = "Oasis Loyalty";
        #endregion

        #region Private variables
        /// <summary>
        /// The access control dal
        /// </summary>
        private readonly IScheduledTourDAL _scheduleTourDal = null;
        private readonly IAgreementsDAL _agreementDal = null;
        private readonly IBalanceDAL _balanceDAL = null;
        private readonly IConfigBucketDetailDAL _configBucketDAL = null;
        private readonly ITimeZoneWrapper _timeZoneWrapper = null;
        private readonly IExclusionManager _exclusionManager = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessControlManager"/> class.
        /// </summary>
        public TourManager()
        {
            _scheduleTourDal = new ScheduledTourDAL();
            _agreementDal = new AgreementsDAL();
            _balanceDAL = new BalanceDAL(GlobalConstants.LOYALTYCONNSTRING);
            _configBucketDAL = new ConfigBucketDetailDAL();
            _timeZoneWrapper = new TimeZoneWrapper();
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessControlManager"/> class.
        /// </summary>
        /// <param name="_scheduleDal">The dbop.</param>
        public TourManager(IScheduledTourDAL scheduleDal, IAgreementsDAL agreementDal, IBalanceDAL balanceDal, IConfigBucketDetailDAL configBucketDal, ITimeZoneWrapper timeZoneWrapper, IExclusionManager exclusionManager)
        {
            _scheduleTourDal = scheduleDal;
            _agreementDal = agreementDal;
            _balanceDAL = balanceDal;
            _configBucketDAL = configBucketDal;
            _timeZoneWrapper = timeZoneWrapper;
            _exclusionManager = exclusionManager;
        }

        #endregion

        #region Tour Manager Methods

        /// <summary>
        /// Marks the tour as arrived.
        /// </summary>
        /// <param name="tourId">The tour identifier.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="restrictedPropertyId">The property identifier.</param>
        /// <param name="issuancePropertyId">The issuance property identifier.</param>
        /// <param name="transactionPropertyId">The transaction property identifier.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public bool MarkTourAsArrived(long tourId, string userName, long restrictedPropertyId, long issuancePropertyId, long transactionPropertyId, 
                                      int bucketViewId, List<BucketInfo> bucketInfos, long compItemId, long adUserGroupId, string userIP, long? playerID,
                                      long? sessionUserId, ref bool isAnyException, bool overrideRestrictions = false, List<long> adUserGroupIds = null, bool hasDapOverridePermission = false, bool hasPrivateOfferPermission = false,bool hasPrivateAwardPermission=false)
        {
            bool isMarkTourAsArrived = false;
            DateTime expirationDate = DateTime.Now.ToUniversalTime();
            try
            {
                AgreementOffers associatedOffer = _agreementDal.GetAgreementOffer(tourId);

                if (associatedOffer != null && associatedOffer.PromoExpiryHours != null && associatedOffer.PromoExpiryHours > 0)
                {
                    expirationDate = expirationDate.AddHours(Convert.ToDouble(associatedOffer.PromoExpiryHours));
                }
                else if (associatedOffer != null && associatedOffer.PromoExpiryDays != null && associatedOffer.PromoExpiryDays > 0)
                {
                    expirationDate = expirationDate.AddDays(Convert.ToDouble(associatedOffer.PromoExpiryDays));
                }

                List<TourPlayerDetails> associatedPlayers = new List<TourPlayerDetails>();
                if (playerID == null)
                {
                    associatedPlayers = _scheduleTourDal.GetPlayerDetailsByTourID(tourId, string.Empty);
                }
                else
                {
                    associatedPlayers.Add(new TourPlayerDetails() { PlayerID = playerID.Value });
                }

                var connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                BucketApiAccessLayer bucketApiAccessLayer = new BucketApiAccessLayer(connectionString, sessionUserId ?? 0);
                RestApiHelper restApiAccessLayer = new RestApiHelper(connectionString,LoggingManagerSerilog.Log, sessionUserId ?? 0);
                if (associatedOffer != null && associatedOffer.PromoAmount > 0 && bucketInfos.Any(x => x.IsFreeplay))
                {
                    int promoBbucketId = bucketInfos.FirstOrDefault(x => x.IsActive && x.IsFreeplay).ID;
                    int promoBucketViewId = bucketInfos.FirstOrDefault(x => x.IsActive && x.IsFreeplay).BucketViewInfos.FirstOrDefault(bkt => bkt.IsDefaultBucketView).BucketViewId;

                    #region // Positve adjust bucket balance for player for Promo Amount
                    if (promoBbucketId > 0)
                    {
                        foreach (TourPlayerDetails player in associatedPlayers)
                        {
                            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(transactionPropertyId, player.PlayerID, Restrictions.AdjustBucketBalance, DateTime.Now, overrideRestrictions);
                            if (playerRestricted.IsRestricted)
                                break;

                            PromoAdjustmentRequestMessage adjustmentRequestMessage = new PromoAdjustmentRequestMessage()
                            {
                                PlayerID = player.PlayerID,
                                BucketID = promoBbucketId,
                                BucketViewID = promoBucketViewId,
                                AdjustmentAmount = associatedOffer.PromoAmount,
                                UserId = (int)sessionUserId,
                                TransactionTypeId = TransactionTypesEnum.Adjustment,
                                AdGroupId = adUserGroupId,
                                PropertyID = transactionPropertyId,
                                InterfaceId = InterfacesEnum.OasisLoyaltyWeb,
                                IsDefaultExpiration = false,
                                Comments = null,
                                PropertyGroupList = null,
                                OverrideTypeId = Convert.ToInt64(OverRideType.AdjustBucketBalance),
                                PasswordUsed = null,
                                ReasonID = null,
                                UserIp = userIP,
                                IsVoid = false,
                                TransactionInitiatorId = TransactionInitiatorsEnum.Adjustment,
                                ExpirationDTO = new DateTimeOffset(expirationDate),
                                DefaultPropertyId = transactionPropertyId,
                                TourId = tourId
                            };

                            try
                            {
                                string result = bucketApiAccessLayer.PostPromoAdjustment(player.PlayerID, adjustmentRequestMessage);
                                if (!string.IsNullOrEmpty(result))
                                {
                                    throw new Exception(result);
                                }
                            }
                            catch (Exception ex)
                            {
                                CoreCommonErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                                isAnyException = true;
                            }
                        }
                    }
                    #endregion
                }

                if (associatedPlayers.Any() && bucketViewId > 0)
                {
                    #region  // Issue comp to player.

                    var compItem = restApiAccessLayer.GetCompItemByID(compItemId);

                    DateTime compIssueDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);

                    foreach (TourPlayerDetails player in associatedPlayers)
                    {
                        PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(transactionPropertyId, player.PlayerID, Restrictions.AdjustBucketBalance, DateTime.Now, overrideRestrictions);
                        if (playerRestricted.IsRestricted)
                            break;

                        string compNumber = string.Empty;
                        long transactionId = 0;
                        CompIssueInfo compIssueInfo = new CompIssueInfo()
                        {
                            CompItemId = compItemId,
                            CompCount = 1,
                            CompIssueDTO = new DateTimeOffset(compIssueDate),
                            CompValue = 0,
                            BucketViewId = bucketViewId,
                            UserId = sessionUserId.Value,
                            PlayerId = player.PlayerID,
                            UserPropertyId = issuancePropertyId,
                            PropertyId = restrictedPropertyId.ToString(),
                            InterfaceId = InterfacesEnum.OasisLoyaltyWeb,
                            ADGroupIDs = adUserGroupIds,
                            AutoSet = false,
                            UserIp = userIP,
                            TourId = tourId,
                            OverrideTypeId = (Int64)OverRideType.IssueComp,
                            HasDapOverridePermission = hasDapOverridePermission
                        };

                        try
                        {
                            (bool isSuccess, string message) = bucketApiAccessLayer.IssueCompToPlayer(compIssueInfo, ref compNumber, ref transactionId);
                            if (!isSuccess && !string.IsNullOrEmpty(message))
                            {
                                throw new Exception(message);
                            }
                        }
                        catch (Exception ex)
                        {
                            CoreCommonErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                            isAnyException = true;
                        }
                    }

                    #endregion
                }

                using (TransactionScope scope = new TransactionScope())
                {
                    isMarkTourAsArrived = _scheduleTourDal.MarkTourAsArrived(tourId, userName, restrictedPropertyId, issuancePropertyId, playerID, false, hasPrivateOfferPermission,hasPrivateAwardPermission);

                    scope.Complete();
                }
                return isMarkTourAsArrived;
            }
            catch (Exception ex)
            {
                CoreCommonErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Validates players and adds valid players to tour.
        /// </summary>
        /// <param name="universalIDList"></param>
        /// <param name="playerDetailsList"></param>
        /// <param name="failedPlayers"></param>
        /// <param name="successValidationCode"></param>
        /// <param name="dapOverridePermission"></param>
        /// <param name="loginName"></param>
        /// <param name="tourId"></param>
        public void ValidateAndAssociatePlayersToTour(List<string> universalIDList, List<TourPlayerDetails> playerDetailsList, Dictionary<string, List<string>> failedPlayers, string successValidationCode, bool dapOverridePermission, string loginName, long tourId, long propertyId)
        {
            foreach (string universalID in universalIDList)
            {
                TourPlayerDetails playerDetails = _scheduleTourDal.GetPlayerDetailsByUniversalID(universalID);
                if (playerDetails != null)
                {
                    string result = _scheduleTourDal.AddPlayerToTour(tourId, playerDetails.PlayerID, loginName, dapOverridePermission, propertyId);
                    if (successValidationCode.Equals(result))
                    {
                        playerDetailsList.Add(playerDetails);
                    }
                    else
                    {
                        if (failedPlayers.ContainsKey(result))
                        {
                            failedPlayers[result].Add(playerDetails.UniversalPlayerID);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the active offer master.
        /// </summary>
        /// <returns></returns>
        public List<MasterOffer> GetActiveOfferMaster()
        {
            List<MasterOffer> offers = null;
            offers = _scheduleTourDal.GetActiveOfferMaster();
            if (offers != null && offers.Count > 0)
            {
                offers = offers.Where(x => x.OfferTypeName != OfferTypes.Bonusing.ToString() && !x.IsKiosk).ToList();
            }
            return offers;
        }
        #endregion        
    }
}
