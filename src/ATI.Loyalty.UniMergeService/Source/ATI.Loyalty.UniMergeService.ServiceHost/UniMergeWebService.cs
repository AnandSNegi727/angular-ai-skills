using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Authentication;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.DataStore;
using ATI.Loyalty.Utility;
using Newtonsoft.Json;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using System.Linq;
using ATI.Loyalty.Models.BO.Flag;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using Microsoft.AspNetCore.Http;
using Ati.Buckets.Models.BO.Transactions;

namespace OasisLoyalty.UniMergeService.ServiceHost
{
    /// <summary>
    /// UniMergeWebService for Get and Post Operation from UniMerge Application.
    /// </summary>
    /// <seealso cref="OasisLoyalty.UniMergeService.Shared.Interfaces.IUniMergeWebService" />
    public partial class UniMergeWebService : IUniMergeWebService
    {
        #region Private constants
        private const string ACTION = "Action";
        private const string LONG_STATUS = "LongStatus";
        private const string MERGE_ACTION_ID = "MergeActionID";
        private const string MERGE_INQUIRY_SESSION_ID = "MergeEnquirySessionID";
        private const string OUTBOUND_TRANSACTION_ID = "OutboundTransactionID";
        private const string PROPERTY_ID = "PropertyID";
        private const string REASON_COMMENT = "ReasonComment";
        private const string SURVIVOR_PLAYER_ID = "SurvivorPlayerID";
        private const string VICTIM_PLAYER_ID = "VictimPlayerID";
        private const string TRANSACTION_DATE_TIME = "TransactionDateTime";
        private const string STATUS = "Status";
        private const string MANUAL_RETRY_COUNT = "ManualRetryCount";
        private const string PROPERTY_NAME = "PropertyName";
        private const string VICTIM_UNIVERSAL_PLAYER_ID = "VictimUniversalPlayerID";
        private const string SURVIVOR_UNIVERSAL_PLAYER_ID = "SurvivorUniversalPlayerID";
        private const string ACTION_DESCRIPTION = "ActionDescription";
        #endregion

        #region Private Variables
        private ILogger _logger = null;
        private IBalanceDAL _balanceDAL = null;
        private IUniMergeServiceDAL _uniMergeServiceDAL = null;
        private IExclusionManager _exclusionManager = null;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="UniMergeWebService" /> class.
        /// </summary>
        public UniMergeWebService()
        {
            _uniMergeServiceDAL = UnityContainer.Unity.Resolve<IUniMergeServiceDAL>();
            _logger = UnityContainer.Unity.Resolve<ILogger>();
            _balanceDAL = UnityContainer.Unity.Resolve<IBalanceDAL>();
            _exclusionManager = UnityContainer.Unity.Resolve<IExclusionManager>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UniMergeWebService" /> class.
        /// </summary>
        /// <param name="universeMergeServiceDAL">The universe merge service dal.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="balanceDAL">The balance dal.</param>
        public UniMergeWebService(IUniMergeServiceDAL universeMergeServiceDAL, ILogger logger, IBalanceDAL balanceDAL, IExclusionManager exclusionManager)
        {
            _uniMergeServiceDAL = universeMergeServiceDAL;
            _logger = logger;
            _balanceDAL = balanceDAL;
            _exclusionManager = exclusionManager;
        }
        #endregion

        #region IUniMergeWebService Methods
        /// <summary>
        /// Gets the display name of the bucket.
        /// </summary>
        /// <returns></returns>
        public DisplayNames GetBucketDisplayName()
        {
            LoggingManager.WriteInfo($"Start {nameof(GetBucketDisplayName)}");
            DisplayNames ds = null;
            try
            {
                ds = _uniMergeServiceDAL.GetBucketDisplayName();
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetBucketDisplayName Response: {0}", SerializeObjectToXmlString<DisplayNames>(ds)));
            _logger.Info("UniMergeWebService - GetBucketDisplayName - End");
            return ds;
        }

        /// <summary>
        /// Merges the stop code.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeStopCode(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - MergeStopCode - Start");
            _logger.Log(string.Format("MergeStopCode Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergeStopCode(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergeStopCode Response: {0}", result));
            _logger.Info("UniMergeWebService - MergeStopCode - End");

            return result;
        }

        /// <summary>
        /// Merges the tier points.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeTierPoints(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long universalPropertyId, long mergeDetailID, bool demoteFlag = false)
        {
            _logger.Info("UniMergeWebService - MergeTierPoints - Start");
            _logger.Log($"MergeTierPoints Request: MergeInquirySessionID= {mergeInquirySessionId}, SurvivorPlayerID = {survivorPlayerId}, UniversalPropertyID= {universalPropertyId}, MergeActionID = {mergeActionID}");

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergeTierPoints(mergeActionID, survivorPlayerId, universalPropertyId, mergeDetailID, demoteFlag);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log($"MergeTierPoints Response: {result}");
            _logger.Info("UniMergeWebService - MergeTierPoints - End");

            return result;
        }

        /// <summary>
        /// Merges the player information.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergePlayerInfo(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - MergePlayerInfo - Start");
            _logger.Log(string.Format("MergePlayerInfo Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergePlayerInfo(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergePlayerInfo Response: {0}", result));
            _logger.Info("UniMergeWebService - MergePlayerInfo - End");

            return result;
        }

        /// <summary>
        /// Merges the player buckets.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <returns></returns>
        public bool MergePlayerBuckets(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, string loggedInUser, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - MergePlayerBuckets - Start");
            _logger.Log(string.Format("MergePlayerBuckets Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}, LoggedInUser = {5}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, loggedInUser));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergePlayerEBBuckets(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, loggedInUser, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergePlayerBuckets Response: {0}", result));
            _logger.Info("UniMergeWebService - MergePlayerBuckets - End");

            return result;
        }

        public bool MergePlayerEBBuckets(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, string loggedInUser, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - MergePlayerBuckets - Start");
            _logger.Log(string.Format("MergePlayerBuckets Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}, LoggedInUser = {5}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, loggedInUser));
            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergePlayerEBBuckets(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, loggedInUser, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergePlayerBuckets Response: {0}", result));
            _logger.Info("UniMergeWebService - MergePlayerBuckets - End");

            return result;
        }

        /// <summary>
        /// Merges the play.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergePlay(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - MergePlay - Start");
            _logger.Log(string.Format("MergePlay Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergePlay(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergePlay Response: {0}", result));
            _logger.Info("UniMergeWebService - MergePlay - End");

            return result;
        }


        /// <summary>
        /// Merges the achievers.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeAchievers(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - MergeAchievers - Start");
            _logger.Log(string.Format("MergeAchievers Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergeAchievers(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergeAchievers Response: {0}", result));
            _logger.Info("UniMergeWebService - MergeAchievers - End");

            return result;
        }

        /// <summary>
        /// Merges the status.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeStatus(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - MergeStatus - Start");
            _logger.Log(string.Format("MergeStatus Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergeStatus(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergeStatus Response: {0}", result));
            _logger.Info("UniMergeWebService - MergeStatus - End");

            return result;
        }
        /// <summary>
        /// Rebuilds the trips.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <returns></returns>
        public bool RebuildTrips(long mergeActionID, long mergeDetailID, long playerId, string user)
        {
            _logger.Info("UniMergeWebService - RebuildTrips - Start");
            _logger.Log(string.Format("RebuildTrips Request: SurvivorPlayerID: {0}, User: {1}", playerId,  user));
            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.RebuildTrips(mergeActionID, mergeDetailID, playerId, user);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("RebuildTrips Response: {0}", result));
            _logger.Info("UniMergeWebService - RebuildTrips - End");

            return result;
        }

        /// <summary>
        /// Merges the player hosts.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergePlayerHosts(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - MergePlayerHosts - Start");
            _logger.Log(string.Format("MergePlayerHosts Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;

            try
            {
                result = _uniMergeServiceDAL.MergePlayerHosts(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, mergeDetailID);
                MergeStatus(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, 0, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergePlayerHosts Response: {0}", result));
            _logger.Info("UniMergeWebService - MergePlayerHosts - End");

            return result;
        }

        /// <summary>
        /// Gets the player host count.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public int GetPlayerHostCount(long playerId)
        {
            _logger.Info("UniMergeWebService - GetPlayerHostCount - Start");
            _logger.Log(string.Format("GetPlayerHostCount Request: PlayerID {0}", playerId));
            int result = -1;
            try
            {
                result = _uniMergeServiceDAL.GetPlayerHostCount(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPlayerHostCount Response: PlayerHostCount = {0}", result));
            _logger.Info("UniMergeWebService - GetPlayerHostCount - End");

            return result;
        }

        /// <summary>
        /// Gets the merge player information.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public long GetMergePlayerInfo(string playerId)
        {
            _logger.Info("UniMergeWebService - GetMergePlayerInfo - Start");
            _logger.Log(string.Format("GetMergePlayerInfo Request: PlayerID = {0}", playerId));

            long result = -1;
            try
            {
                result = _uniMergeServiceDAL.GetMergePlayerInfo(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetMergePlayerInfo Response: {0}", result));
            _logger.Info("UniMergeWebService - GetMergePlayerInfo - End");

            return result;
        }
        /// <summary>
        /// Gets the inquiry status.
        /// </summary>
        /// <param name="propertyList">The property list.</param>
        /// <param name="enquirySessionId">The enquiry session identifier.</param>
        /// <param name="action">The action.</param>
        /// <returns></returns>
        public DataSet GetInquiryStatus(string propertyList, long enquirySessionId, string action)
        {
            _logger.Info("UniMergeWebService - GetInquiryStatus - Start");
            _logger.Log(string.Format("GetInquiryStatus Request: PropertyList = {0}, EnquirySessionID = {1}, Action = {2}", propertyList, enquirySessionId, action));

            DataSet ds = null;
            try
            {
                ds = _uniMergeServiceDAL.GetInquiryStatus(propertyList, enquirySessionId, action);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetInquiryStatus Response: {0}", DataTableToString(ds)));
            _logger.Info("UniMergeWebService - GetInquiryStatus - End");

            return ds;
        }

        /// <summary>
        /// Gets the player details to merge.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerDetailsToMerge(long playerId)
        {
            _logger.Info("UniMergeWebService - GetPlayerDetailsToMerge - Start");
            _logger.Log(string.Format("GetPlayerDetailsToMerge Request: PlayerId = {0}", playerId));

            DataSet ds = null;
            try
            {
                ds = _uniMergeServiceDAL.GetPlayerDetailsToMerge(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Log(string.Format("GetPlayerDetailsToMerge Response: {0}", DataTableToString(ds)));
            _logger.Info("UniMergeWebService - GetPlayerDetailsToMerge - Start");

            return ds;
        }

        /// <summary>
        /// Checks the merge status.
        /// </summary>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="SurvivorId">The survivor identifier.</param>
        /// <returns></returns>
        public long CheckMergeStatus(long victimId, long SurvivorId)
        {
            _logger.Info("UniMergeWebService - CheckMergeStatus - Start");
            _logger.Log(string.Format("CheckMergeStatus Request: VictimID = {0}, SurvivorID = {1}", victimId, SurvivorId));

            long result = -1;
            try
            {
                result = _uniMergeServiceDAL.CheckMergeStatus(victimId, SurvivorId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("CheckMergeStatus Response: {0}", result));
            _logger.Info("UniMergeWebService - CheckMergeStatus - End");

            return result;
        }

        /// <summary>
        /// Gets the property to merge.
        /// </summary>
        /// <param name="l_VictimId">The l victim identifier.</param>
        /// <param name="l_SurvivorId">The l survivor identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyToMerge(long l_VictimId, long l_SurvivorId)
        {
            _logger.Info("UniMergeWebService - GetPropertyToMerge - Start");
            _logger.Log(string.Format("GetPropertyToMerge Request: VictimID = {0} , Survivor ID ={1}", l_VictimId, l_SurvivorId));

            DataSet ds = new DataSet();
            try
            {
                ds = _uniMergeServiceDAL.GetPropertyToMerge(l_VictimId, l_SurvivorId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPropertyToMerge Response: {0}", DataTableToString(ds)));
            _logger.Info("UniMergeWebService - GetPropertyToMerge - End");

            return ds;
        }

        /// <summary>
        /// Inserts the merge session values.
        /// </summary>
        /// <param name="mergeStatus"></param>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="survivorId">The survivor identifier.</param>
        /// <param name="strUserId">The string user identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="createdDateTimeOffset"></param>
        /// <returns></returns>
        public long InsertMergeSessionValues(string mergeStatus, long victimId, long survivorId, string strUserId, long propertyId, DateTimeOffset createdDateTimeOffset, long massMergeID, long applicationID, long? mergeEnquirySessionID)
        {
            _logger.Info("UniMergeWebService - InsertMergeSessionValues - Start");
            _logger.Log(string.Format("InsertMergeSessionValues Request: VictimId = {0}, SurvivorId = {1}, strUserId = {2}, propertyId = {3}", victimId, survivorId, strUserId, propertyId));

            long result = -1;
            bool? success = null;

            if (mergeStatus.Equals("Success", StringComparison.InvariantCultureIgnoreCase) || mergeStatus.Equals("Unmerge Success", StringComparison.InvariantCultureIgnoreCase))
                success = true;
            else if (mergeStatus.Equals("Failed", StringComparison.InvariantCultureIgnoreCase) || mergeStatus.Equals("Unmerge Failed", StringComparison.InvariantCultureIgnoreCase))
                success = false;

            try
            {
                result = _uniMergeServiceDAL.InsertMergeSessionValues(mergeStatus, victimId, survivorId, strUserId, propertyId, createdDateTimeOffset, massMergeID, applicationID, mergeEnquirySessionID);
                if (success.HasValue)
                {
                    _uniMergeServiceDAL.MergeErrorFlag_Mrg(victimId, success.Value, strUserId);
                    _uniMergeServiceDAL.MergeErrorFlag_Mrg(survivorId, success.Value, strUserId);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("InsertMergeSessionValues Response: {0}", result));
            _logger.Info("UniMergeWebService - InsertMergeSessionValues - End");

            return result;
        }

        /// <summary>
        /// Merges the outbound.
        /// </summary>
        /// <param name="mergeactionID"></param>
        /// <param name="mergeEnquirySessionId">The merge enquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="action">The action.</param>
        /// <param name="propertyId">The property identifier.</param>
        public void MergeOutbound(long mergeactionID, long mergeEnquirySessionId, long survivorPlayerId, long victimPlayerId, char action, long propertyId)
        {
            _logger.Info("UniMergeWebService - MergeOutbound - Start");
            _logger.Log(string.Format("MergeOutbound Request: MergeEnquirySessionId = {0}, SurvivorPlayerID = {1}, VictimPlayeriD = {2}, Action = {3}, PropertyID = {4}", mergeEnquirySessionId, survivorPlayerId, victimPlayerId, action, propertyId));

            try
            {
                _uniMergeServiceDAL.MergeOutbound(mergeactionID, mergeEnquirySessionId, survivorPlayerId, victimPlayerId, action, propertyId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergeOutbound Response"));
            _logger.Info("UniMergeWebService - MergeOutbound - End");
        }
        /// <summary>
        /// Inserts the merge inquiry action.
        /// </summary>
        /// <param name="mergeEnquirySessionId">The merge enquiry session identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="action">The action.</param>
        /// <param name="status">The status.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="victimStatus">The victim status.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="survivorStatus">The survivor status.</param>
        public void InsertMergeInquiryAction(long mergeEnquirySessionId, long propertyId, char action, char status, long victimPlayerId, char victimStatus, long survivorPlayerId, char survivorStatus)
        {
            _logger.Info("UniMergeWebService - InsertMergeInquiryAction - Start");
            _logger.Log(string.Format("InsertMergeInquiryAction Request: MergeEnquirySessionId = {0}, PropertyID = {1}, Action = {2},  Status = {3}, VictimPlayerID = {4}, VictimStatus = {5}, SurvivorPlayerID = {6}, SurvivorStatus = {7}", mergeEnquirySessionId, propertyId, action, status, victimPlayerId, victimStatus, survivorPlayerId, survivorStatus));

            try
            {
                _uniMergeServiceDAL.InsertMergeInquiryAction(mergeEnquirySessionId, propertyId, action, status, victimPlayerId, victimStatus, survivorPlayerId, survivorStatus);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("InsertMergeInquiryAction Response"));
            _logger.Info("UniMergeWebService - InsertMergeInquiryAction - End");
        }

        /// <summary>
        /// Gets the universal property identifier.
        /// </summary>
        /// <returns></returns>
        public long GetUniversalPropertyId()
        {
            _logger.Info("UniMergeWebService - GetUniversalPropertyId - Start");
            _logger.Log(string.Format("GetUniversalPropertyId Request"));

            long result = -1;
            try
            {
                result = _uniMergeServiceDAL.GetUniversalPropertyId();
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetUniversalPropertyId Response:{0}", result));
            _logger.Info("UniMergeWebService - GetUniversalPropertyId - End");

            return result;
        }

        /// <summary>
        /// Gets the out bound inquiry status.
        /// </summary>
        /// <param name="OutboundTransactionIDs">The outbound transaction i ds.</param>
        /// <returns></returns>
        public DataSet GetOutBoundInquiryStatus(string OutboundTransactionIDs)
        {
            _logger.Info("UniMergeWebService - GetOutBoundInquiryStatus - Start");
            _logger.Log(string.Format("GetOutBoundInquiryStatus Request:OutboundTransactionIDs = {0}", OutboundTransactionIDs));

            DataSet ds = null;
            try
            {
                ds = _uniMergeServiceDAL.GetOutBoundInquiryStatus(OutboundTransactionIDs);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetOutBoundInquiryStatus Response: {0}", DataTableToString(ds)));
            _logger.Info("UniMergeWebService - GetOutBoundInquiryStatus - End");

            return ds;
        }

        /// <summary>
        /// Players the deceased.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerDeceased(long playerID)
        {
            _logger.Info("UniMergeWebService - PlayerDeceased - Start");
            _logger.Log(string.Format("PlayerDeceased Request: PlayerID = {0}", playerID));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.PlayerDeceased(playerID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("PlayerDeceased Response: {0}", result));
            _logger.Info("UniMergeWebService - PlayerDeceased - End");

            return result;
        }

        /// <summary>
        /// Players the tier expired.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public bool PlayerTierExpired(long playerID)
        {
            _logger.Info("UniMergeWebService - PlayerTierExpired - Start");
            _logger.Log(string.Format("PlayerTierExpired Request: PlayerID = {0}", playerID));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.PlayerTierExpired(playerID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("PlayerTierExpired Response: {0}", result));
            _logger.Info("UniMergeWebService - PlayerTierExpired - End");

            return result;
        }

        /// <summary>
        /// Hosts the validations.
        /// </summary>
        /// <param name="survivorPlayerID">The survivor player identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <returns></returns>
        public bool HostValidations(long survivorPlayerID, long victimPlayerID)
        {
            _logger.Info("UniMergeWebService - HostValidations - Start");
            _logger.Log(string.Format("HostValidations Request: SurvivorPlayerID= {0}, VictimPlayerID = {1}", survivorPlayerID, victimPlayerID));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.HostValidations(survivorPlayerID, victimPlayerID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("HostValidations Response: {0}", result));
            _logger.Info("UniMergeWebService - HostValidations - End");

            return result;
        }

        /// <summary>
        /// Merges the validate.
        /// </summary>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        public string MergeValidate(long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId, string createdBy)
        {
            _logger.Info("UniMergeWebService - MergeValidate - Start");
            _logger.Log($"MergeValidate Request: SurvivorPlayerID = {survivorPlayerId}, VictimPlayerID = {victimPlayerId}, UniversalPropertyID = {universalPropertyId}, TransactionID = {transactionId}, CreatedBy = {createdBy}");

            string result = string.Empty;
            try
            {
                result = _uniMergeServiceDAL.MergeValidate(survivorPlayerId, victimPlayerId, universalPropertyId, transactionId, createdBy);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergeValidate Response: {0}", result));
            _logger.Info("UniMergeWebService - MergeValidate - End");

            return result;
        }
        /// <summary>
        /// Merges the offers.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeOffers(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId)
        {
            _logger.Info("UniMergeWebService - MergeOffers - Start");
            _logger.Log(string.Format("MergeOffers Request: MergeInquirySessionID = {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID = {3}, TransactionID = {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergeOffers(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergeOffers Response: {0}", result));
            _logger.Info("UniMergeWebService - MergeOffers - End");

            return result;
        }

        /// <summary>
        /// Merges the history.
        /// </summary>
        /// <returns></returns>
        public List<MergeHistory> MergeHistory()
        {
            _logger.Info("UniMergeWebService - MergeHistory - Start");
            _logger.Log(string.Format("MergeOffers Request"));

            List<MergeHistory> lstMergeHistory = new List<MergeHistory>();
            try
            {
                lstMergeHistory = _uniMergeServiceDAL.MergeHistory();
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Log(string.Format("MergeOffers Response: {0}", SerializeListObjectToXmlString<MergeHistory>(lstMergeHistory)));
            _logger.Info("UniMergeWebService - MergeHistory - End");
            return lstMergeHistory;
        }

        /// <summary>
        /// Inserts the merge failed.
        /// </summary>
        /// <param name="mergeactionID"></param>
        /// <param name="transactionDateTimeOffset"></param>
        /// <param name="reasonComment">The reason comment.</param>
        /// <param name="OutboundTransactionID"></param>
        public void InsertMergeFailed(long mergeactionID, DateTimeOffset transactionDateTimeOffset, string reasonComment, long? OutboundTransactionID = null)
        {
            _logger.Info("UniMergeWebService - InsertMergeFailed - Start");
            _logger.Log(string.Format("InsertMergeFailed Request: MergeActionID = {0}, TransactionDateTimeOffset = {1}, ReasonComment = {2}, OutboundTransactionID = {3}", mergeactionID, transactionDateTimeOffset, reasonComment, OutboundTransactionID));

            try
            {
                _uniMergeServiceDAL.InsertMergeFailed(mergeactionID, transactionDateTimeOffset, reasonComment, OutboundTransactionID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("InsertMergeFailed Response"));
            _logger.Info("UniMergeWebService - InsertMergeFailed - End");
        }

        /// <summary>
        /// Freezes the bucket balance.
        /// </summary>
        /// <param name="bucketBalanceID">The bucket balance identifier.</param>
        /// <param name="frozenTime">The frozen time.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="updatedUTCDateTime">The updated UTC date time.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void FreezeBucketBalance(long bucketBalanceID, DateTime frozenTime, long propertyID, DateTime updatedUTCDateTime, string updatedBy)
        {
            _logger.Info("UniMergeWebService - FreezeBucketBalance - Start");
            _logger.Log(string.Format("FreezeBucketBalance Request: BucketBalanceID = {0}, FrozenTime = {1}, PropertyID = {2}, UpdatedUTCDatetime = {3}, UpdateBy = {4}", bucketBalanceID, frozenTime, propertyID, updatedUTCDateTime, updatedBy));

            try
            {
                _uniMergeServiceDAL.FreezeBucketBalance(bucketBalanceID, frozenTime, propertyID, updatedUTCDateTime, updatedBy);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("FreezeBucketBalance Response"));
            _logger.Info("UniMergeWebService - FreezeBucketBalance - End");
        }

        /// <summary>
        /// Adjusts the bucket balance.
        /// </summary>
        /// <param name="promoDetail">The promo detail.</param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        public void AdjustBucketBalance(MergePromoDetail promoDetail, long mergeInquirySessionId, long mergeActionID)
        {
            _logger.Info("UniMergeWebService - AdjustBucketBalance - Start");
            _logger.Log(string.Format("AdjustBucketBalance Request: MergePromoDetail = {0}, mergeInquirySessionId = {1}", SerializeObjectToXmlString<MergePromoDetail>(promoDetail), mergeInquirySessionId));

            try
            {
                _uniMergeServiceDAL.AdjustBucketBalance(promoDetail, mergeInquirySessionId, mergeActionID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("AdjustBucketBalance Response"));
            _logger.Info("UniMergeWebService - AdjustBucketBalance - End");
        }

        /// <summary>
        /// Gets the enrollment type list.
        /// </summary>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="enrollmentTypeId">The enrollment type identifier.</param>
        /// <returns></returns>
        public DataSet GetEnrollmentTypeList(bool active, long? PropertyID, long? enrollmentTypeId)
        {
            _logger.Info("UniMergeWebService - GetEnrollmentTypeList - Start");
            _logger.Log(string.Format("GetEnrollmentTypeList Request: Active = {0}, PropertyID = {1}, EnrollmentTypeID = {2}", active, PropertyID, enrollmentTypeId));

            DataSet ds = null;
            try
            {
                ds = _uniMergeServiceDAL.GetEnrollmentTypeList(active, PropertyID, enrollmentTypeId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetEnrollmentTypeList Response {0}", DataTableToString(ds)));
            _logger.Info("UniMergeWebService - GetEnrollmentTypeList - End");

            return ds;
        }

        /// <summary>
        /// Gets the player external flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="flagType">Type of the flag.</param>
        /// <returns></returns>
        public DataSet GetPlayerExternalFlags(long playerId, string flagType)
        {
            _logger.Info("UniMergeWebService - GetPlayerExternalFlags - Start");
            _logger.Log(string.Format("GetPlayerExternalFlags Request PlayerID= {0}, FlagType = {1}", playerId, flagType));

            DataSet ds = null;
            try
            {
                ds = _uniMergeServiceDAL.GetPlayerExternalFlags(playerId, flagType);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPlayerExternalFlags Response {0}", DataTableToString(ds)));
            _logger.Info("UniMergeWebService - GetPlayerExternalFlags - End");

            return ds;
        }

        /// <summary>
        /// Usps the uc pl external flags add.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="externalFlagType">Type of the external flag.</param>
        /// <param name="externalFlag">The external flag.</param>
        /// <param name="externalFlagValue">The external flag value.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public long AddExternalFlags(long playerID, long propertyId, string externalFlagType, string externalFlag, string externalFlagValue, string userId, string authorizerID)
        {
            _logger.Info("UniMergeWebService - USP_UC_PL_ExternalFlags_Add - Start");
            _logger.Log(string.Format("USP_UC_PL_ExternalFlags_Add Request PlayerId = {0}, PropertyID = {1}, ExternalFlagType = {2}, ExternalFlag = {3},ExternalFlagValue = {4}, UserID = {5}, AuthorizerID = {6}", playerID, propertyId, externalFlagType, externalFlag, externalFlagValue, userId, authorizerID));

            long result = -1;
            try
            {
                result = _uniMergeServiceDAL.USP_UC_PL_ExternalFlags_Add(playerID, propertyId, externalFlagType, externalFlag, externalFlagValue, userId, authorizerID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("USP_UC_PL_ExternalFlags_Add Response {0}", result));
            _logger.Info("UniMergeWebService - USP_UC_PL_ExternalFlags_Add - End");

            return result;
        }

        /// <summary>
        /// Gets the property by property identifier.
        /// </summary>
        /// <param name="lnPropId">The ln property identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyByPropID(long lnPropId)
        {
            _logger.Info("UniMergeWebService - GetPropertyByPropID - Start");
            _logger.Log(string.Format("GetPropertyByPropID Request ProprtyID = {0}", lnPropId));

            DataSet ds = null;
            try
            {
                ds = _uniMergeServiceDAL.GetPropertyByPropID(lnPropId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPropertyByPropID Response {0}", DataTableToString(ds)));
            _logger.Info("UniMergeWebService - GetPropertyByPropID - End");

            return ds;
        }

        /// <summary>
        /// Usps the uc pl external flags get.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="destinationPropertyID">The destination property identifier.</param>
        /// <returns></returns>
        public List<ExternalPlayerFlag> GetExternalFlags(long playerID, long destinationPropertyID)
        {
            _logger.Info("UniMergeWebService - GetExternalFlags - Start");
            _logger.Log(string.Format("GetExternalFlags Request PlayerID = {0}, DestinationPropertyID = {1}", playerID, destinationPropertyID));

            List<ExternalPlayerFlag> lstExternalPlayerFlag = new List<ExternalPlayerFlag>();
            try
            {
                lstExternalPlayerFlag = _uniMergeServiceDAL.USP_UC_PL_ExternalFlags_Get(playerID, destinationPropertyID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetExternalFlags Response {0}", SerializeListObjectToXmlString<ExternalPlayerFlag>(lstExternalPlayerFlag)));
            _logger.Info("UniMergeWebService - GetExternalFlags - End");

            return lstExternalPlayerFlag;
        }

        /// <summary>
        /// Gets the player address.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<PlayerAddress> GetPlayerAddress(long playerId)
        {
            _logger.Info("UniMergeWebService - GetPlayerAddress - Start");
            _logger.Log(string.Format("GetPlayerAddress Request PlayerID = {0}", playerId));

            List<PlayerAddress> lstPlayerAddress = new List<PlayerAddress>();
            try
            {
                lstPlayerAddress = _uniMergeServiceDAL.GetPlayerAddress(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPlayerAddress Response {0}", SerializeListObjectToXmlString<PlayerAddress>(lstPlayerAddress)));
            _logger.Info("UniMergeWebService - GetPlayerAddress - End");

            return lstPlayerAddress;
        }

        /// <summary>
        /// Loads the domains.
        /// </summary>
        /// <returns></returns>
        public List<DomainInfo> LoadDomains()
        {
            _logger.Info("UniMergeWebService - LoadDomains - Start");
            _logger.Log(string.Format("LoadDomains Request"));

            List<DomainInfo> lstDomainInfo = new List<DomainInfo>();
            try
            {
                lstDomainInfo = _uniMergeServiceDAL.LoadDomains();
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("LoadDomains Response {0}", SerializeListObjectToXmlString<DomainInfo>(lstDomainInfo)));
            _logger.Info("UniMergeWebService - LoadDomains - End");

            return lstDomainInfo;
        }


        /// <summary>
        /// Authorizes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="groupList">The group list.</param>
        /// <param name="permissions"></param>
        /// <param name="defaultProperty"></param>
        /// <param name="isRestrictTransaction"></param>
        /// <returns></returns>
        public bool AuthorizeUser(string userId, string password, string domain, out string groupList, out List<string> permissions, out long defaultProperty, out bool isRestrictTransaction, [CoreWCF.Injected] HttpContext httpContext)
        {
            _logger.Info("UniMergeWebService - AuthorizeUser - Start");
            _logger.Log(string.Format("AuthorizeUser Request UserID = {0}, Password = {1}, Domain = {2}", userId, password, domain));
            permissions = new List<string>();
            defaultProperty = 0;
            isRestrictTransaction = false;
            bool result = false;
            groupList = null;
            try
            {
                result = _uniMergeServiceDAL.AuthorizeUser(userId, password, domain, out groupList, out permissions, out defaultProperty, out isRestrictTransaction, GetClientIp(httpContext));
                ApplicationVariables.UserDefaultProperty = defaultProperty;
                if (result)
                {
                    ConfigurationBLL configurationBLL = new ConfigurationBLL();
                    var userAdded = configurationBLL.MergeUser(domain, userId);
                    if (userAdded)
                    {
                        var user = configurationBLL.LoadUser(userId);
                        ApplicationVariables.UserId = (user == null) ? 0 : (int)user.UserID;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("AuthorizeUser Response result = {0}, GroupList = {1}", result, groupList));
            _logger.Info("UniMergeWebService - AuthorizeUser - End");

            return result;
        }

        /// <summary>
        /// Method to get client ip address from header, if client ip is not passed in headers then it takes httpcontext remote ip address property.
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        private string GetClientIp(HttpContext httpContext)
        {
            string clientIp = string.Empty;
            try
            {
                clientIp = httpContext.Request.Headers["X-Original-Forwarded-For"];
                _logger.Info("Client Remote Ip - " + clientIp);

                if (string.IsNullOrWhiteSpace(clientIp))
                {
                    clientIp = httpContext.Connection.RemoteIpAddress.ToString();
                    if (httpContext.Connection.RemoteIpAddress.IsIPv4MappedToIPv6)
                    {
                        clientIp = httpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
                    }
                    _logger.Info(" Client Ip Address (httpContext.Connection.RemoteIpAddress) -> " + clientIp);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            return clientIp;
        }

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public DataSet ADGroupUserPropertyAccess(string groupList)
        {
            _logger.Info("UniMergeWebService - ADGroupUserPropertyAccess - Start");
            _logger.Log(string.Format("ADGroupUserPropertyAccess Request GroupList = {0}", groupList));

            DataSet ds = null;
            try
            {
                ds = _uniMergeServiceDAL.ADGroupUserPropertyAccess(groupList);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("ADGroupUserPropertyAccess Response {0}", DataTableToString(ds)));
            _logger.Info("UniMergeWebService - ADGroupUserPropertyAccess - End");

            return ds;
        }

        /// <summary>
        /// Overrides the log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="isLogoff">if set to <c>true</c> [is logoff].</param>
        public void OverrideLogLoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
        {
            _logger.Info("UniMergeWebService - OverrideLogLoginResult - Start");
            _logger.Log(string.Format("OverrideLogLoginResult Request UserID = {0}, ApplicationName = {1}, Result = {2}, PropertyID = {3}, IPAddress = {4}", userId, applicationName, result, propertyId, ipAddress));

            try
            {
                _uniMergeServiceDAL.OverrideLogLoginResult(userId, applicationName, result, propertyId, ipAddress, isLogoff);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("OverrideLogLoginResult Response"));
            _logger.Info("UniMergeWebService - OverrideLogLoginResult - End");
        }

        /// <summary>
        /// Adds the update user login.
        /// </summary>
        /// <param name="domain">The domain.</param>
        /// <param name="userName">Name of the user.</param>
        public void AddUpdateUserLogin(string domain, string userName)
        {
            _logger.Info("UniMergeWebService - AddUpdateUserLogin - Start");
            _logger.Log(string.Format("AddUpdateUserLogin Request Domain = {0}, userName = {1}", domain, userName));

            try
            {
                _uniMergeServiceDAL.AddUpdateUserLogin(domain, userName);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("AddUpdateUserLogin Response"));
            _logger.Info("UniMergeWebService - AddUpdateUserLogin - End");
        }
        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public string GetPropPlay(long playerId)
        {
            _logger.Info("UniMergeWebService - GetPropPlay - Start");
            _logger.Log(string.Format("GetPropPlay Request PlayerID = {0}", playerId));

            string result = string.Empty;
            try
            {
                result = _uniMergeServiceDAL.GetPropPlay(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPropPlay Response {0}", result));
            _logger.Info("UniMergeWebService - GetPropPlay - End");
            return result;
        }

        /// <summary>
        /// Gets the player image.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="imageType">Type of the image.</param>
        /// <returns></returns>
        public byte[] GetPlayerImage(long playerId, string imageType)
        {
            _logger.Info("UniMergeWebService - GetPlayerImage - Start");
            _logger.Log(string.Format("GetPlayerImage Request playerID = {0}, imageType = {1}", playerId, imageType));

            byte[] result = new byte[0];
            try
            {
                result = _uniMergeServiceDAL.GetPlayerImage(playerId, imageType);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPlayerImage Response{0}", result));
            _logger.Info("UniMergeWebService - GetPlayerImage - End");
            return result;

        }

        /// <summary>
        /// Errors the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="sourceType">Type of the source.</param>
        /// <param name="logMessage">The log message.</param>
        public void ErrorLog(string logType, string sourceType, string logMessage)
        {
            _logger.Info("UniMergeWebService - ErrorLog - Start");
            _logger.Log(string.Format("ErrorLog Request LogType = {0}, sourceType = {1}, logMessage = {2}", logType, sourceType, logMessage));

            try
            {
                _uniMergeServiceDAL.ErrorLog(logType, sourceType, logMessage);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("ErrorLog Response"));
            _logger.Info("UniMergeWebService - ErrorLog - End");

        }

        /// <summary>
        /// Gets the configuration information.
        /// </summary>
        /// <param name="strConfigCode">The string configuration code.</param>
        /// <returns></returns>
        public ConfigInfo GetConfigInfo(string strConfigCode)
        {

            _logger.Info("UniMergeWebService - GetConfigInfo - Start");
            _logger.Log(string.Format("GetConfigInfo Request ConfigCode = {0}", strConfigCode));
            ConfigInfo configInfo = new ConfigInfo();
            try
            {
                configInfo = _uniMergeServiceDAL.Get(strConfigCode);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetConfigInfo Response {0}", SerializeObjectToXmlString<ConfigInfo>(configInfo)));
            _logger.Info("UniMergeWebService - GetConfigInfo - End");
            return configInfo;
        }

        /// <summary>
        /// Inserts the update merge action.
        /// </summary>
        /// <param name="transactionDetail">The transaction detail.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public long InsertUpdateMergeAction(MergeTransactionDetail transactionDetail, long propertyID)
        {

            _logger.Info("UniMergeWebService - InsertUpdateMergeAction - Start");
            _logger.Log(string.Format("InsertUpdateMergeAction Request transactionDetail = {0}, PropertyID = {1}", SerializeObjectToXmlString<MergeTransactionDetail>(transactionDetail), propertyID));
            long result = -1;
            try
            {
                result = _uniMergeServiceDAL.InsertUpdateMergeAction(transactionDetail, propertyID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("InsertUpdateMergeAction Response {0}", result));
            _logger.Info("UniMergeWebService - InsertUpdateMergeAction - End");
            return result;
        }

        /// <summary>
        /// Inserts the update merge detail.
        /// </summary>
        /// <param name="mergeDetailID">The merge detail identifier.</param>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <param name="transactionDateTimeOffset">The transaction date time offset.</param>
        /// <param name="referenceEntity">The reference entity.</param>
        /// <param name="referenceID">The reference identifier.</param>
        /// <param name="mergeStatus">The merge status.</param>
        /// <returns></returns>
        public long InsertUpdateMergeDetail(long mergeDetailID, long mergeActionID, DateTimeOffset transactionDateTimeOffset, string referenceEntity, string mergeStatus, long? referenceID = null)
        {
            _logger.Info("UniMergeWebService - InsertUpdateMergeDetail - Start");
            _logger.Log(string.Format("InsertUpdateMergeDetail Request mergeDetailID = {0}, mergeActionID = {1}, transactionDateTimeOffset = {2}, referenceEntity = {3}, referenceID = {4}, mergeStatus = {5}", mergeDetailID, mergeActionID, transactionDateTimeOffset, referenceEntity, referenceID, mergeStatus));
            long result = -1;
            try
            {
                result = _uniMergeServiceDAL.InsertUpdateMergeDetail(mergeDetailID, mergeActionID, transactionDateTimeOffset, referenceEntity, mergeStatus, referenceID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("InsertUpdateMergeDetail Response {0}", result));
            _logger.Info("UniMergeWebService - InsertUpdateMergeDetail - End");
            return result;
        }

        /// <summary>
        /// Gets the merge detail.
        /// </summary>
        /// <param name="mergeActionID">The merge action identifier.</param>
        /// <returns></returns>
        public List<MergeTransactionDetail> GetMergeDetail(long mergeEnquirySessionID, long? mergeActionID)
        {
            List<MergeTransactionDetail> lstMrgTransactionDetail = new List<MergeTransactionDetail>();

            _logger.Info("UniMergeWebService - GetMergeDetail - Start");
            _logger.Log(string.Format("GetMergeDetail Request mergeActionID = {0}", mergeActionID));

            try
            {
                lstMrgTransactionDetail = _uniMergeServiceDAL.GetMergeDetail(mergeEnquirySessionID, mergeActionID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetMergeDetail Response {0}", SerializeListObjectToXmlString<MergeTransactionDetail>(lstMrgTransactionDetail)));
            _logger.Info("UniMergeWebService - GetMergeDetail - End");

            return lstMrgTransactionDetail;
        }

        /// <summary>
        /// Inserts the merge failed for validation.
        /// </summary>
        /// <param name="victimId">The victim identifier.</param>
        /// <param name="survivorId">The survivor identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="reason">The reason.</param>
        public void InsertMergeFailedForValidation(long victimId, long survivorId, string userId, long propertyId, string reason, long massMergeID, long applicationID, string mergeAction = "", long? mergeSessionId = null)
        {
            _logger.Info("UniMergeWebService - InsertMergeFailedForValidation - Start");
            _logger.Log($"InsertMergeFailedForValidation Request VictimId = {victimId} SurvivorId = {survivorId} UserId = {userId} PropertyId = {propertyId} Reason = {reason}");

            try
            {
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimId, survivorId, userId, propertyId, reason, massMergeID, applicationID, mergeAction, mergeSessionId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Info("UniMergeWebService - InsertMergeFailedForValidation - End");
        }

        /// <summary>
        /// Gets the property list for foreign enrollment.
        /// </summary>
        /// <param name="mergeInquirySessionID">The merge inquiry session identifier.</param>
        /// <returns></returns>
        public List<PropertyInfo> GetPropertyListForForeignEnrollment(long mergeInquirySessionID)
        {
            List<PropertyInfo> _propInfo = null;

            try
            {
                _propInfo = _uniMergeServiceDAL.GetPropertyListForForeignEnrollment(mergeInquirySessionID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            return _propInfo;
        }

        /// <summary>
        /// Gets all active transactions.
        /// </summary>
        /// <param name="count">The count.</param>
        /// <param name="propertyID"></param>
        /// <param name="action"></param>
        /// <param name="mergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="status">The status.</param>
        /// <returns></returns>
        public List<MergeTransactionDetail> GetAllActiveTransactions(int count, long? propertyID, char? action, long? mergeEnquirySessionID, long? mergeActionID, string status = null)
        {
            List<MergeTransactionDetail> lstMergeTransactionDetail = new List<MergeTransactionDetail>();
            try
            {
                IDataReader dataReader = _uniMergeServiceDAL.GetAllActiveTransactions(count, propertyID, action, mergeEnquirySessionID, mergeActionID, status);
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        MergeTransactionDetail transaction = new MergeTransactionDetail();
                        transaction.Action = DataParser.GetSafeString(dataReader, ACTION, string.Empty);
                        transaction.LongStatus = DataParser.GetSafeString(dataReader, LONG_STATUS, string.Empty);
                        transaction.MergeActionId = DataParser.GetSafeLong(dataReader, MERGE_ACTION_ID, 0);
                        transaction.MergeEnquirySessionId = DataParser.GetSafeLong(dataReader, MERGE_INQUIRY_SESSION_ID, 0);
                        transaction.OutboundTransactionId = DataParser.GetSafeLong(dataReader, OUTBOUND_TRANSACTION_ID, 0);
                        transaction.PropertyId = Convert.ToInt32(DataParser.GetSafeLong(dataReader, PROPERTY_ID, 0));
                        transaction.ReasonComment = DataParser.GetSafeString(dataReader, REASON_COMMENT, string.Empty);
                        transaction.SurvivorPlayerId = DataParser.GetSafeLong(dataReader, SURVIVOR_PLAYER_ID, 0);
                        transaction.VictimPlayerId = DataParser.GetSafeLong(dataReader, VICTIM_PLAYER_ID, 0);
                        transaction.TransactionDateTime = GetSafeDateTimeOffset(dataReader, TRANSACTION_DATE_TIME, DateTimeOffset.Now);
                        transaction.Status = DataParser.GetSafeString(dataReader, STATUS, string.Empty);
                        transaction.ManualRetryCount = DataParser.GetSafeByte(dataReader, MANUAL_RETRY_COUNT, 0);
                        transaction.PropertyName = DataParser.GetSafeString(dataReader, PROPERTY_NAME, string.Empty);
                        transaction.VictimUniversalPlayerID = DataParser.GetSafeString(dataReader, VICTIM_UNIVERSAL_PLAYER_ID, string.Empty);
                        transaction.SurvivorUniversalPlayerID = DataParser.GetSafeString(dataReader, SURVIVOR_UNIVERSAL_PLAYER_ID, string.Empty);
                        transaction.ActionDescription = DataParser.GetSafeString(dataReader, ACTION_DESCRIPTION, string.Empty);
                        transaction.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        lstMergeTransactionDetail.Add(transaction);
                    }

                    dataReader.Close();
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            return lstMergeTransactionDetail;
        }

        /// <summary>
        /// Freezes the player promo account.
        /// </summary>
        /// <param name="players">The players.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bucketType">Type of the bucket.</param>
        /// <param name="isLinkedAllowed">if set to <c>true</c> [is linked allowed].</param>
        /// <returns></returns>
        public List<PlayerPromoAccount> FreezePlayerPromoAccount(List<PlayerPromoAccount> players, long propertyId, string userId, BucketType bucketType, bool isLinkedAllowed = true)
        {
            _logger.Info("UniMergeWebService - FreezePlayerPromoAccount - Start");
            _logger.Log(string.Format("FreezePlayerPromoAccount Request List<PlayerPromoAccount> = {0}", SerializeObjectToXmlString<List<PlayerPromoAccount>>(players)));

            List<PlayerPromoAccount> result = null;

            try
            {
                result = _balanceDAL.FreezePlayerPromoAccount(players, propertyId, userId, bucketType, isLinkedAllowed, ApplicationVariables.UserId, _uniMergeServiceDAL.CommandTimeout);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("FreezePlayerPromoAccount Response List<PlayerPromoAccount> = {0}", SerializeObjectToXmlString<List<PlayerPromoAccount>>(players)));
            _logger.Info("UniMergeWebService - FreezePlayerPromoAccount - End");

            return result;
        }

        /// <summary>
        /// Gets the permissions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="password">The password.</param>
        /// <param name="isRestrictTransaction">if set to <c>true</c> [is restrict transaction].</param>
        /// <returns></returns>
        public List<string> GetPermissions(string userId, string domain, string password, bool isRestrictTransaction)
        {
            _logger.Info("UniMergeWebService - GetPermissions - Start");
            _logger.Log(string.Format("GetPermissions Request userID = {0}, Password = {1}, Domain = {2}, isRestrictTransaction = {3} ", userId, password, domain, isRestrictTransaction));

            List<string> result = null;

            try
            {
                result = _uniMergeServiceDAL.GetPermissions(userId, domain, password, isRestrictTransaction);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPermissions Response List<string> = {0}", SerializeObjectToXmlString<List<string>>(result)));
            _logger.Info("UniMergeWebService - GetPermissions - End");

            return result;
        }

        /// <summary>
        /// Validates the player merge.
        /// </summary>
        /// <param name="survivorPlayerID">The survivor player identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <param name="userID">The user identifier.</param>
        /// <returns></returns>
        public string ValidatePlayerMerge(long survivorPlayerID, long victimPlayerID, long propertyID, string userID)
        {
            _logger.Info("UniMergeWebService - ValidatePlayerMerge - Start");
            _logger.Log(string.Format("ValidatePlayerMerge Request survivorPlayerID = {0}, victimPlayerID = {1}, propertyID = {2}, userID = {3} ", survivorPlayerID, victimPlayerID, propertyID, userID));

            string result = string.Empty;
            PlayerInfo survivorPlayerInfo = new PlayerInfo();
            PlayerInfo victimPlayerInfo = new PlayerInfo();

            string survivorUniversalPID = _uniMergeServiceDAL.GetUniversalPlayerID(survivorPlayerID);
            string victimUniversalPID = _uniMergeServiceDAL.GetUniversalPlayerID(victimPlayerID);


            #region Victim Player
            var dsSurvivors = _uniMergeServiceDAL.GetPlayerDetailsToMerge(survivorPlayerID);
            if (dsSurvivors.Tables.Count > 0 && dsSurvivors.Tables[0].Rows.Count > 0)
            {
                survivorPlayerInfo.IsPlayerVictim = Convert.ToInt32(dsSurvivors.Tables[0].Rows[0]["IsVictim"]) == 1 ? true : false;
            }

            var dsVictim = _uniMergeServiceDAL.GetPlayerDetailsToMerge(victimPlayerID);
            if (dsVictim.Tables.Count > 0 && dsVictim.Tables[0].Rows.Count > 0)
            {
                victimPlayerInfo.IsPlayerVictim = Convert.ToInt32(dsVictim.Tables[0].Rows[0]["IsVictim"]) == 1 ? true : false;
            }

            if (survivorPlayerInfo.IsPlayerVictim)
            {
                result = String.Format("{0} is already a victim", survivorUniversalPID);
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                return result;
            }
            if (victimPlayerInfo.IsPlayerVictim)
            {
                result = String.Format("{0} is already a victim", victimUniversalPID);
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                return result;
            }
            #endregion

            #region Frozen Player
            List<PlayerPromoAccount> players = new List<PlayerPromoAccount>();
            players.Add(new PlayerPromoAccount() { PlayerId = survivorPlayerID, UniversalPlayerId = survivorUniversalPID });
            players.Add(new PlayerPromoAccount() { PlayerId = victimPlayerID, UniversalPlayerId = victimUniversalPID });
            players = _balanceDAL.FreezePlayerPromoAccount(players, propertyID, userID, ATI.Loyalty.Common.Shared.CoreCommonEnums.BucketType.Promo, false, ApplicationVariables.UserId);

            foreach (PlayerPromoAccount player in players)
            {
                if (player.Frozen)
                {
                    result = String.Format("{0} is in Frozen Promo Account status.", player.UniversalPlayerId);
                    _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                    return result;
                }
            }
            #endregion

            #region Same Player
            if (survivorPlayerID == victimPlayerID)
            {
                result = "Victim account and Survivor account are identical.\nPlease choose two different accounts.";
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                return result;
            }
            #endregion

            #region Merged Player
            long survivorId = _uniMergeServiceDAL.CheckMergeStatus(victimPlayerID, survivorPlayerID);
            if (survivorId != 0)
            {
                result = String.Format("{0} has pending merge with another patron", survivorUniversalPID);
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                return result;
            }

            #endregion

            #region Credit Or Limited Player
            var dsEnrollmentType = _uniMergeServiceDAL.GetPlayerExternalFlags(victimPlayerID, "ACCOUNTTYPE");
            if (dsEnrollmentType != null && dsEnrollmentType.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsEnrollmentType.Tables[0].Rows)
                {
                    if (Convert.ToString(row["ExternalFlagValue"]).Equals("C", StringComparison.InvariantCultureIgnoreCase))
                    {
                        victimPlayerInfo.IsCredit = true;
                    }
                    if (Convert.ToString(row["ExternalFlagValue"]).Equals("L", StringComparison.InvariantCultureIgnoreCase))
                    {
                        victimPlayerInfo.IsLimited = true;
                    }
                }
            }

            dsEnrollmentType = _uniMergeServiceDAL.GetPlayerExternalFlags(survivorPlayerInfo.PlayerId, "ACCOUNTTYPE");
            if (dsEnrollmentType != null && dsEnrollmentType.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in dsEnrollmentType.Tables[0].Rows)
                {
                    if (Convert.ToString(row["ExternalFlagValue"]).Equals("C", StringComparison.InvariantCultureIgnoreCase))
                    {
                        survivorPlayerInfo.IsCredit = true;
                    }
                    if (Convert.ToString(row["ExternalFlagValue"]).Equals("L", StringComparison.InvariantCultureIgnoreCase))
                    {
                        survivorPlayerInfo.IsLimited = true;
                    }
                }
            }
            if (survivorPlayerInfo.IsCredit || survivorPlayerInfo.IsLimited || victimPlayerInfo.IsCredit || victimPlayerInfo.IsLimited)
            {
                result = "Merge cannot be performed for Credit/Limited Player";
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                return result;
            }

            #endregion

            #region Player Deceased
            if (_uniMergeServiceDAL.PlayerDeceased(victimPlayerID) || _uniMergeServiceDAL.PlayerDeceased(survivorPlayerID))
            {
                result = "Player is deceased.";
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                return result;
            }
            #endregion

            #region Player DAP
            //TODO: Rahul will work for this against PBI 381762 Exclusions: Loyalty Gateway & Patron Logix
            #endregion

            #region Tier Expired
            if (_uniMergeServiceDAL.PlayerTierExpired(victimPlayerID) || _uniMergeServiceDAL.PlayerTierExpired(survivorPlayerID))
            {
                result = "Survivor or Victim account has an expired Tier.";
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                return result;
            }
            #endregion

            #region Merge Validate
            result = _uniMergeServiceDAL.MergeValidate(survivorPlayerID, victimPlayerID, propertyID, 0, userID);
            if (!string.IsNullOrWhiteSpace(result))
            {
                _uniMergeServiceDAL.InsertMergeFailedForValidation(victimPlayerID, survivorPlayerID, userID, propertyID, result, -1, (Int64)CoreCommonEnums.ApplicationType.UniMerge);
                return result;
            }
            #endregion
            return result;
        }

        /// <summary>
        /// Gets the mass merge identifier.
        /// </summary>
        /// <returns></returns>
        public long GetMassMergeID(int massMergeID)
        {
            _logger.Info("UniMergeWebService - GetMassMergeID - Start");
            _logger.Log(string.Format("GetMassMergeID Request massMergeID = {0}", massMergeID));

            long result = -1;
            try
            {
                result = _uniMergeServiceDAL.GetMassMergeID(massMergeID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetMassMergeID Response {0}", result));
            _logger.Info("UniMergeWebService - GetMassMergeID - End");

            return result;
        }
        /// <summary>
        /// Gets the merge session history.
        /// </summary>
        /// <param name="mergeEnquirySessionID">The merge enquiry session identifier.</param>
        /// <param name="victimPlayerID">The victim player identifier.</param>
        /// <param name="survivorPlayerID">The survivor player identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="createdDateFrom">The created date from.</param>
        /// <param name="createdDateTo">The created date to.</param>
        /// <param name="mergeStatusID">The merge status identifier.</param>
        /// <param name="mergeType">Type of the merge.</param>
        /// <returns></returns>
        public List<MergeEnquiryHistory> GetMergeSessionHistory(long? mergeEnquirySessionID, long? victimPlayerID, long? survivorPlayerID, string createdBy, DateTimeOffset? createdDateFrom, DateTimeOffset? createdDateTo, DataTable mergeStatusID, int mergeType, out long totalRecordCount, long? top = 50, long? skip = 0)
        {
            totalRecordCount = 0;
            _logger.Info("UniMergeWebService - GetMergeSessionHistory - Start");
            _logger.Log(string.Format("GetMergeSessionHistory Request mergeEnquirySessionID = {0},victimPlayerID ={1},survivorPlayerID = {2} , createdDateFrom = {3},createdDateTo = {4},mergeStatusID ={5}, mergeType ={6}", mergeEnquirySessionID, victimPlayerID, survivorPlayerID, createdDateFrom, createdDateTo, mergeStatusID, mergeType));

            List<MergeEnquiryHistory> lstMergeEnquiryHistory = new List<MergeEnquiryHistory>();
            try
            {
                lstMergeEnquiryHistory = _uniMergeServiceDAL.GetMergeSessionHistory(mergeEnquirySessionID, victimPlayerID, survivorPlayerID, createdBy, createdDateFrom, createdDateTo, mergeStatusID, mergeType, out totalRecordCount, top, skip);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Log(string.Format("GetMergeSessionHistory Response List<MergeEnquiryHistory> = {0}", SerializeObjectToXmlString<List<MergeEnquiryHistory>>(lstMergeEnquiryHistory)));
            _logger.Info("UniMergeWebService - GetMergeSessionHistory - End");

            return lstMergeEnquiryHistory;
        }
        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <returns></returns>
        public List<string> GetUserList()
        {
            _logger.Info("UniMergeWebService - GetUserList - Start");
            _logger.Log(string.Format("GetUserList Request"));

            List<string> lstUsers = new List<string>();
            try
            {
                lstUsers = _uniMergeServiceDAL.GetUserList();
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Log(string.Format("GetUserList Response List<String> = {0}", SerializeObjectToXmlString<List<string>>(lstUsers)));
            _logger.Info("UniMergeWebService - GetUserList - End");

            return lstUsers;
        }

        /// <summary>
        /// Merges the event block.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeEventBlock(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId)
        {
            _logger.Info("UniMergeWebService - MergeEventBlock - Start");
            _logger.Log(string.Format("MergeEventBlock Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergeEventBlock(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergeEventBlock Response: {0}", result));
            _logger.Info("UniMergeWebService - MergeEventBlock - End");

            return result;
        }


        /// <summary>
        /// Merges the transportation management.
        /// </summary>
        /// <param name="mergeActionID"></param>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public bool MergeTransportationManagement(long mergeActionID, long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId)
        {
            _logger.Info("UniMergeWebService - MergeTransportationManagement - Start");
            _logger.Log(string.Format("MergeTransportationManagement Request: MergeInquirySessionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, UniversalPropertyID= {3}, Transaction ID= {4}", mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId));

            bool result = false;
            try
            {
                result = _uniMergeServiceDAL.MergeTransportationManagement(mergeActionID, mergeInquirySessionId, survivorPlayerId, victimPlayerId, universalPropertyId, transactionId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("MergeTransportationManagement Response: {0}", result));
            _logger.Info("UniMergeWebService - MergeTransportationManagement - End");

            return result;
        }

        public string ConvertFromNineDigitPlayerID(string universalPlayerId)
        {
            _logger.Info("UniMergeWebService - ConvertFromNineDigitPlayerID - Start");
            _logger.Log(string.Format("ConvertFromNineDigitPlayerID Request: UniversalPlayerID= {0}", universalPlayerId));

            string result = string.Empty;
            try
            {
                result = _uniMergeServiceDAL.ConvertFromNineDigitPlayerID(universalPlayerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("ConvertFromNineDigitPlayerID Response: {0}", result));
            _logger.Info("UniMergeWebService - ConvertFromNineDigitPlayerID - End");

            return result;
        }

        public void UnMergeAchievers(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - UnMergeAchievers - Start");
            _logger.Log(string.Format("UnMergeAchievers Request: mergeActionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, propertyID= {3}, Transaction ID= {4}", mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID));

            try
            {
                _uniMergeServiceDAL.UnMergeAchievers(universeMergeActionID, mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Info("UniMergeWebService - UnMergeAchievers - End");
        }

        public bool UnMergeBuckets(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            bool resultUnMergePlayerEBBuckets = false;
            _logger.Info("UniMergeWebService - UnMergeBuckets - Start");
            _logger.Log(string.Format("UnMergeBuckets Request: mergeActionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, propertyID= {3}, Transaction ID= {4}, MergeDetaiID = {5}", mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID));

            try
            {
                resultUnMergePlayerEBBuckets = _uniMergeServiceDAL.UnMergePlayerEBBuckets(universeMergeActionID, mergeActionID, survivorPlayerId, victimPlayerId, propertyID, 0, "Unimerge Service", mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
                resultUnMergePlayerEBBuckets = false;
            }
            _logger.Info("UniMergeWebService - UnMergeBuckets - End");
            return resultUnMergePlayerEBBuckets;
        }

        public void UnMergeCompPoints(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - UnMergeCompPoints - Start");
            _logger.Log(string.Format("UnMergeCompPoints Request: mergeActionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, propertyID= {3}, Transaction ID= {4}, MergeDetailID = {5}", mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID));

            try
            {
                _uniMergeServiceDAL.UnMergeCompPoints(universeMergeActionID, mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Info("UniMergeWebService - UnMergeCompPoints - End");
        }

        public bool UnMergePersonalInfo(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            bool result = false;
            _logger.Info("UniMergeWebService - UnMergePersonalInfo - Start");
            _logger.Log(string.Format("UnMergePersonalInfo Request: mergeActionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, propertyID= {3}, Transaction ID= {4}, MergeDetailID = {5}", mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID));

            try
            {
                result = _uniMergeServiceDAL.UnMergePersonalInfo(universeMergeActionID, mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
                result = false;
            }
            _logger.Info("UniMergeWebService - UnMergePersonalInfo - End");
            return result;
        }

        public void UnMergePromotions(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - UnMergePromotions - Start");
            _logger.Log(string.Format("UnMergePromotions Request: mergeActionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, propertyID= {3}, Transaction ID= {4}, MergeDetailID = {5}", mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID));

            try
            {
                _uniMergeServiceDAL.UnMergePromotions(universeMergeActionID, mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Info("UniMergeWebService - UnMergePromotions - End");
        }

        public void UnMergeTierPoints(long universeMergeActionID, long mergeActionID, long survivorPlayerId, long victimPlayerId, long propertyID, long transactionID, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - UnMergeTierPoints - Start");
            _logger.Log(string.Format("UnMergeTierPoints Request: mergeActionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, propertyID= {3}, Transaction ID= {4}, MergeDetailID = {5}", mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID));

            try
            {
                _uniMergeServiceDAL.UnMergeTierPoints(universeMergeActionID, mergeActionID, survivorPlayerId, victimPlayerId, propertyID, transactionID, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Info("UniMergeWebService - UnMergeTierPoints - End");
        }

        public void UnMergePromo(long universeMergeActionID, long survivorPlayerId, long victimPlayerId, long mergeActionID, long mergeDetailID)
        {
            _logger.Info("UniMergeWebService - UnMergePromo - Start");
            _logger.Log(string.Format("UnMergePromo Request: mergeActionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, MergeDetailID = {3}", mergeActionID, survivorPlayerId, victimPlayerId, mergeDetailID));

            try
            {
                _uniMergeServiceDAL.UnMergePromo(universeMergeActionID, survivorPlayerId, victimPlayerId, mergeActionID, mergeDetailID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Info("UniMergeWebService - UnMergePromo - End");
        }

        public void UnMergeRatingTrips(long universeMergeActionID, long survivorPlayerId, long victimPlayerId, long mergeActionID, long mergeDetailID, long propertyID, long transactionID)
        {
            _logger.Info("UniMergeWebService - UnMergeRatingTrips - Start");
            _logger.Log(string.Format("UnMergeRatingTrips Request: mergeActionID= {0}, SurvivorPlayerID = {1}, VictimPlayerID = {2}, MergeDetailID = {3}", mergeActionID, survivorPlayerId, victimPlayerId, mergeDetailID));

            try
            {
                _uniMergeServiceDAL.UnMergeRatingTrips(universeMergeActionID, survivorPlayerId, victimPlayerId, mergeActionID, mergeDetailID, propertyID, transactionID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Info("UniMergeWebService - UnMergeRatingTrips - End");
        }

        public DataSet GetAllActiveProperties()
        {
            _logger.Info("UniMergeWebService - GetAllActiveProperties - Start");
            _logger.Log(string.Format("GetAllActiveProperties Request"));

            DataSet lstPropertiers = new DataSet();
            try
            {
                lstPropertiers = _uniMergeServiceDAL.GetAllActiveProperties();
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Log(string.Format("GetAllActiveProperties Response DataSet = {0}", SerializeObjectToXmlString<DataSet>(lstPropertiers)));
            _logger.Info("UniMergeWebService - GetAllActiveProperties - End");

            return lstPropertiers;
        }

        public string GetVictimIDFromSurvivorID(long survivorPlayerID)
        {
            _logger.Info("UniMergeWebService - GetVictimIDFromSurvivorID - Start");
            _logger.Log(string.Format("GetVictimIDFromSurvivorID Request"));

            string victimPlayerID = string.Empty;
            try
            {
                victimPlayerID = _uniMergeServiceDAL.GetVictimIDFromSurvivorID(survivorPlayerID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Log(string.Format("GetVictimIDFromSurvivorID Response string = {0}", victimPlayerID));
            _logger.Info("UniMergeWebService - GetVictimIDFromSurvivorID - End");

            return victimPlayerID;
        }

        public string UnMergeValidate(long survivorPlayerID)
        {
            _logger.Info("UniMergeWebService - UnMergeValidate - Start");
            _logger.Log(string.Format("UnMergeValidate Request"));

            string errorMessage = string.Empty;
            try
            {
                errorMessage = _uniMergeServiceDAL.UnMergeValidate(survivorPlayerID);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Log(string.Format("UnMergeValidate Response string = {0}", errorMessage));
            _logger.Info("UniMergeWebService - UnMergeValidate - End");

            return errorMessage;
        }

        /// <summary>
        /// Validates the default property.
        /// </summary>
        /// <param name="userGroupDefaultProperty">The user group default property.</param>
        /// <param name="isRestrictTransaction">if set to <c>true</c> [is restrict transaction].</param>
        /// <returns></returns>
        public long ValidateDefaultProperty(long userGroupDefaultProperty, out bool isRestrictTransaction)
        {
            _logger.Info("UniMergeWebService - ValidateDefaultProperty - Start");
            _logger.Log(string.Format("ValidateDefaultProperty Request"));

            long finalPropertyId = 0;
            isRestrictTransaction = false;
            try
            {
                finalPropertyId = _uniMergeServiceDAL.ValidateDefaultProperty(userGroupDefaultProperty, out isRestrictTransaction, string.Empty); //TODO : check this
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Log(string.Format("ValidateDefaultProperty Response string = {0}", finalPropertyId));
            _logger.Info("UniMergeWebService - ValidateDefaultProperty - End");

            return finalPropertyId;
        }
        public bool PlayerWalletAccountExists(long playerId)
        {
            bool playerWalletAccountExists = false;
            _logger.Info("UniMergeWebService - PlayerWalletAccountExists - Start");
            try
            {
                playerWalletAccountExists = _uniMergeServiceDAL.PlayerWalletAccountExists(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Info("UniMergeWebService - PlayerWalletAccountExists - End");
            return playerWalletAccountExists;
        }

        /// <summary>
        /// Retrieves the list of player id's which are linked to the passed in player id
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive the linked players</param>
        /// <returns>list of player ids which are linked to the passed in player</returns>
        public List<long> GetLinkedPlayerAccounts(long playerId)
        {
            var linkedPlayerIDs = new List<long>();

            try
            {
                linkedPlayerIDs = _uniMergeServiceDAL.GetLinkedPlayerAccounts(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            _logger.Info("UniMergeWebService - GetLinkedPlayerAccounts - End");
            return linkedPlayerIDs;
        }

        /// <summary>
        /// Retrieves the list of player flag types corresponding to the passed in player id
        /// </summary>
        /// <param name="playerId">Passed in player ID of which we need to retrive the linked players</param>
        /// <returns>list of player ids which are linked to the passed in player</returns>
        public List<string> GetPlayerFlagTypes(long playerId)
        {
            _logger.Info("UniMergeWebService - GetPlayerFlagTypes - Start");
            _logger.Log(string.Format("GetPlayerFlagTypes Request PlayerID= {0}", playerId));
            var playerFlags = new List<string>();
            try
            {
                playerFlags = _uniMergeServiceDAL.GetPlayerFlagTypes(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetPlayerFlagTypes Response {0}", ListToString(playerFlags)));
            _logger.Info("UniMergeWebService - GetPlayerFlagTypes - End");
            return playerFlags;
        }

        public List<PlayerPropertyFlag> GetPlayerFlagAttributes(long playerId, string flagType)
        {
            _logger.Info(string.Format("{0} - {1} - Start", this.GetType().Name,  System.Reflection.MethodBase.GetCurrentMethod().Name));
            _logger.Log(string.Format("{0} Request PlayerID= {1}", System.Reflection.MethodBase.GetCurrentMethod().Name, playerId));
            var playerFlagAttributes = new List<PlayerPropertyFlag>();
            try
            {
                playerFlagAttributes = _uniMergeServiceDAL.GetPlayerFlagAttributes(playerId, flagType);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("{0} Response {1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ListToString(playerFlagAttributes)));
            _logger.Info(string.Format("{0} - {1} - End", this.GetType().Name, System.Reflection.MethodBase.GetCurrentMethod().Name));
            return playerFlagAttributes;
        }

        /// <summary>
        /// Is Player has Frozen Group
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public bool IsPlayerHasFrozenGroup(long playerId)
        {
            bool isFrozen = false;
            try
            {
                var groupFrozenBuckets = new List<GroupFrozenBucket>();
                List<int> groupIds =  _uniMergeServiceDAL.GetGroupsWherePlayerIsRedeemer(playerId);
                if (groupIds.Any())
                {
                    groupFrozenBuckets = _uniMergeServiceDAL.GetGroupFrozenBuckets(groupIds);
                    if (groupFrozenBuckets.Any())
                    {
                        isFrozen = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }
            return isFrozen;
        }
        #endregion

        #region Private Methods        
        /// <summary>
        /// Datas the table to string.
        /// </summary>
        /// <param name="ds">The ds.</param>
        /// <returns></returns>
        private string DataTableToString(DataSet ds)
        {
            string _data = string.Empty;
            if (ds != null && ds.Tables.Count > 0)
                _data = JsonConvert.SerializeObject(ds.Tables[0]);
            return _data;
        }


        /// <summary>
        /// Serializes a list to a string form
        /// </summary>
        /// <typeparam name="T">can be any primitive</typeparam>
        /// <param name="list">list to be serialized</param>
        /// <returns>a serialized string</returns>
        private string ListToString<T>(IList<T> list)
            where T : class
        {
            string _data = string.Empty;
            if (list != null && list.Any())
                _data = JsonConvert.SerializeObject(list);
            return _data;
        }

        /// <summary>
        /// Serializes the object to XML string.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        private string SerializeObjectToXmlString<T>(T obj)
        {
            XmlSerializer xmls = new XmlSerializer(typeof(T));
            using (MemoryStream ms = new MemoryStream())
            {
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Encoding = Encoding.UTF8;
                settings.ConformanceLevel = ConformanceLevel.Document;

                using (XmlWriter writer = XmlTextWriter.Create(ms, settings))
                {
                    xmls.Serialize(writer, obj);
                }

                ms.Seek(0, System.IO.SeekOrigin.Begin);
                string xml = new System.IO.StreamReader(ms).ReadToEnd();
                return xml;
            }
        }

        /// <summary>
        /// Serializes the list object to XML string.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        private string SerializeListObjectToXmlString<T>(List<T> obj)
        {
            XmlSerializer xmls = new XmlSerializer(typeof(List<T>));
            using (MemoryStream ms = new MemoryStream())
            {
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Encoding = Encoding.UTF8;
                settings.ConformanceLevel = ConformanceLevel.Document;

                using (XmlWriter writer = XmlTextWriter.Create(ms, settings))
                {
                    xmls.Serialize(writer, obj);
                }

                ms.Seek(0, System.IO.SeekOrigin.Begin);
                string xml = new System.IO.StreamReader(ms).ReadToEnd();
                return xml;
            }
        }

        /// <summary>
        /// Gets the safe date time offset.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="strField">The string field.</param>
        /// <param name="dtmDefaultValue">The DTM default value.</param>
        /// <returns></returns>
        private DateTimeOffset GetSafeDateTimeOffset(IDataReader reader, string strField, DateTimeOffset dtmDefaultValue)
        {
            if (((reader == null) || (strField == null)) || (strField.Length == 0))
            {
                return dtmDefaultValue;
            }
            try
            {
                DateTimeOffset.TryParse(Convert.ToString(reader[TRANSACTION_DATE_TIME]), out dtmDefaultValue);
            }
            catch (Exception ex)
            {
                _logger.Info($"UniMergeWebService - GetSafeDateTimeOffset Error - {ex.ToString()}");
                return dtmDefaultValue;
            }

            return dtmDefaultValue;
        }

        /// <summary>
        /// Adjusts the length of the universal player identifier.
        /// </summary>
        /// <param name="strUnivPlayerId">The string univ player identifier.</param>
        /// <returns></returns>
        private string AdjustUniversalPlayerIdLength(string strUnivPlayerId)
        {
            string retString = strUnivPlayerId;
            string LeftPart = string.Empty;
            string RightPart = string.Empty;

            ConfigInfo configInfo = GetConfigInfo(string.Empty);
            if (!string.IsNullOrEmpty(strUnivPlayerId))
            {
                if (strUnivPlayerId.Length > 2)
                {
                    if (!configInfo.AccountDigitConversion)
                    {
                        LeftPart = strUnivPlayerId.Trim().Substring(0, 2);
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
                        RightPart = strUnivPlayerId.Trim().Substring(0);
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
        /// Gets the player restriction.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="hasMergeDAPAccountPermission">if set to <c>true</c> [has merge dap account permission].</param>
        /// <returns></returns>
        public PlayerRestriction GetPlayerRestriction(long propertyId, string universalPlayerId, Restrictions restriction, bool hasMergeDAPAccountPermission)
        {
            PlayerRestriction restrictionDetail = _exclusionManager.GetPlayerRestriction(propertyId, universalPlayerId, restriction, hasDapOverridePermission: hasMergeDAPAccountPermission);
            return restrictionDetail;
        }

        public PlayerValid GetValidPlayer(long playerId)
        {

            _logger.Info("UniMergeWebService - GetValidPlayer - Start");

            PlayerValid result = new PlayerValid();
            try
            {
                result = _uniMergeServiceDAL.GetValidPlayer(playerId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.ToString());
            }

            _logger.Log(string.Format("GetValidPlayer Response: {0}", result));
            _logger.Info("UniMergeWebService - GetValidPlayer - End");

            return result;
        }
        #endregion
    }
}
