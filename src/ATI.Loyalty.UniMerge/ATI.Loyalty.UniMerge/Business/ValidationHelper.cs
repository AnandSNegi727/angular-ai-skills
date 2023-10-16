using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.DataStore;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.Enums.Flag;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Text;

namespace UniMerge.Business
{
    public class ValidationHelper
    {
        #region Constants
        private const string EXTERNAL_FLAG_VALUE = "ExternalFlagValue";
        private const string ACCOUNT_TYPE = "ACCOUNTTYPE";
        private const string CREDIT = "C";
        private const string LIMITED = "L";
        
        #endregion

        #region Private Variables
        private IUniMergeWebService _serviceClient = null;
        #endregion

        #region Public Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationHelper"/> class.
        /// </summary>
        public ValidationHelper()
        {
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationHelper"/> class.
        /// </summary>
        /// <param name="serviceClient">The service client.</param>
        /// <param name="balanceDal">The balance dal.</param>
        public ValidationHelper(IUniMergeWebService serviceClient)
        {
            _serviceClient = serviceClient;
        }

        /// <summary>
        /// Determines whether [is same player] [the specified merge detail].
        /// </summary>
        /// <param name="mergeDetail">The merge detail.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is same player] [the specified merge detail]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsSamePlayer(SingleMergeDetail mergeDetail, out string errorMessage)
        {
            errorMessage = null;

            if (mergeDetail.VictimPlayer.PlayerId == mergeDetail.SurvivorPlayer.PlayerId)
            {
                _serviceClient.InsertMergeFailedForValidation(mergeDetail.VictimPlayer.PlayerId, 
                                                            mergeDetail.SurvivorPlayer.PlayerId, 
                                                            App.CurrentUserId, 
                                                            App.UserDefaultPropId, 
                                                            Constants.VictimSurvivorIdentical,-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                errorMessage = Constants.VictimSurvivorIdentical;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether [is victim player] [the specified player information].
        /// </summary>
        /// <param name="victimPlayerInfo">The victim player information.</param>
        /// <param name="survivorPlayerInfo">The survivor player information.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is victim player] [the specified player information]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsVictimPlayer(PlayerInfo victimPlayerInfo, PlayerInfo survivorPlayerInfo, out string errorMessage)
        {
            errorMessage = null;

            if (victimPlayerInfo.IsPlayerVictim)
            {
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId, 
                                                            App.CurrentUserId, 
                                                            App.UserDefaultPropId, 
                                                            String.Format(ATI.Loyalty.UniMerge.Properties.Resources.PlayerVictimMessage, victimPlayerInfo.UniversalPlayerId),-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                errorMessage = String.Format(ATI.Loyalty.UniMerge.Properties.Resources.PlayerVictimMessage, victimPlayerInfo.UniversalPlayerId);
                return true;
            }

            if (survivorPlayerInfo.IsPlayerVictim)
            {
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            String.Format(ATI.Loyalty.UniMerge.Properties.Resources.PlayerVictimMessage, survivorPlayerInfo.UniversalPlayerId),-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                errorMessage = String.Format(ATI.Loyalty.UniMerge.Properties.Resources.PlayerVictimMessage, survivorPlayerInfo.UniversalPlayerId);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether [is player account frozen] [the specified merge detail].
        /// </summary>
        /// <param name="mergeDetail">The merge detail.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is player account frozen] [the specified merge detail]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerAccountFrozen(SingleMergeDetail mergeDetail, out string errorMessage)
        {
            List<PlayerPromoAccount> players = new List<PlayerPromoAccount>();
            players.Add(new PlayerPromoAccount() { PlayerId = mergeDetail.SurvivorPlayer.PlayerId, UniversalPlayerId = mergeDetail.SurvivorPlayer.UniversalPlayerId });
            players.Add(new PlayerPromoAccount() { PlayerId = mergeDetail.VictimPlayer.PlayerId, UniversalPlayerId = mergeDetail.VictimPlayer.UniversalPlayerId });
            players = _serviceClient.FreezePlayerPromoAccount(players, App.UserDefaultPropId, App.CurrentUserId, ATI.Loyalty.Common.Shared.CoreCommonEnums.BucketType.Promo, false);
            errorMessage = null;
            if (players != null)
            {
                foreach (PlayerPromoAccount player in players)
                {
                    if (player.Frozen)
                    {
                        _serviceClient.InsertMergeFailedForValidation(mergeDetail.VictimPlayer.PlayerId,
                                                                    mergeDetail.SurvivorPlayer.PlayerId,
                                                                    App.CurrentUserId,
                                                                    App.UserDefaultPropId,
                                                                    String.Format(ATI.Loyalty.UniMerge.Properties.Resources.AccountFrozenMessage, player.UniversalPlayerId), -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                        errorMessage = String.Format(ATI.Loyalty.UniMerge.Properties.Resources.AccountFrozenMessage, player.UniversalPlayerId);
                        return true;
                    }
                }
            }
            else
            {
                errorMessage = ATI.Loyalty.UniMerge.Resources.Resources.SOMETHINGWENTWRONG;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether [is player has frozen group] [the specified merge detail].
        /// </summary>
        /// <param name="mergeDetail">The merge detail.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is player has frozen group] [the specified merge detail]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerHasFrozenGroup(SingleMergeDetail mergeDetail, out string errorMessage)
        {
            bool IsSurvivorHasFrozenGroup = _serviceClient.IsPlayerHasFrozenGroup(mergeDetail.SurvivorPlayer.PlayerId);
            bool IsVicitimHasFrozenGroup = _serviceClient.IsPlayerHasFrozenGroup(mergeDetail.VictimPlayer.PlayerId);
            errorMessage = null;
            if (IsSurvivorHasFrozenGroup || IsVicitimHasFrozenGroup)
            {
                errorMessage = String.Format(ATI.Loyalty.UniMerge.Properties.Resources.GroupFrozenMessage,
                                             IsSurvivorHasFrozenGroup ? mergeDetail.SurvivorPlayer.UniversalPlayerId : mergeDetail.VictimPlayer.UniversalPlayerId);
                _serviceClient.InsertMergeFailedForValidation(mergeDetail.VictimPlayer.PlayerId,
                                                    mergeDetail.SurvivorPlayer.PlayerId,
                                                    App.CurrentUserId,
                                                    App.UserDefaultPropId,
                                                    errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, "I", (Int16)CoreCommonEnums.ApplicationType.UniMerge);
                return true;
            }
            return false;
        }


    /// <summary>
    /// Determines whether [is player merged] [the specified merge detail].
    /// </summary>
    /// <param name="mergeDetail">The merge detail.</param>
    /// <param name="errorMessage">The error message.</param>
    /// <returns>
    ///   <c>true</c> if [is player merged] [the specified merge detail]; otherwise, <c>false</c>.
    /// </returns>
    public bool IsPlayerMerged(SingleMergeDetail mergeDetail, out string errorMessage)
        {
            long survivorId = _serviceClient.CheckMergeStatus(mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId);
            errorMessage = null;
            if (survivorId != 0)
            {
                _serviceClient.InsertMergeFailedForValidation(mergeDetail.VictimPlayer.PlayerId,
                                                            mergeDetail.SurvivorPlayer.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId, 
                                                            String.Format(ATI.Loyalty.UniMerge.Properties.Resources.PendingMergeMessage, mergeDetail.SurvivorPlayer.UniversalPlayerId),-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                errorMessage = String.Format(ATI.Loyalty.UniMerge.Properties.Resources.PendingMergeMessage, mergeDetail.SurvivorPlayer.UniversalPlayerId);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether [is player credit or limited] [the specified player information].
        /// </summary>
        /// <param name="victimPlayerInfo">The player information.</param>
        /// <param name="survivorPlayerInfo">The survivor player information.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is player credit or limited] [the specified player information]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerCreditOrLimited(PlayerInfo victimPlayerInfo, PlayerInfo survivorPlayerInfo, out string errorMessage)
        {
            var victimPlayerFlagTypes = _serviceClient.GetPlayerFlagTypes(victimPlayerInfo.PlayerId);
            var survivorPlayerFlagTypes = _serviceClient.GetPlayerFlagTypes(survivorPlayerInfo.PlayerId);

            victimPlayerInfo.IsCredit = victimPlayerFlagTypes.Contains(PlayerFlagType.Credit.GetDescription());
            victimPlayerInfo.IsLimited = victimPlayerFlagTypes.Contains(PlayerFlagType.CreditLimited.GetDescription());

            survivorPlayerInfo.IsCredit = survivorPlayerFlagTypes.Contains(PlayerFlagType.Credit.GetDescription());
            survivorPlayerInfo.IsLimited = survivorPlayerFlagTypes.Contains(PlayerFlagType.CreditLimited.GetDescription());

            errorMessage = null;
            if (victimPlayerInfo.IsCredit || victimPlayerInfo.IsLimited)
            {
                errorMessage = !App.CanMergeCreditLimitedPlayer
                    ? ATI.Loyalty.UniMerge.Properties.Resources.CreditAndLimitedNoPermissionErrorMessage
                    : ATI.Loyalty.UniMerge.Properties.Resources.CreditAndLimitedErrorMessage;
                
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            string.Format(errorMessage, victimPlayerInfo.UniversalPlayerId),
                                                            -1,
                                                            (Int16)CoreCommonEnums.ApplicationType.UniMerge);
                return true;

            }

            if (survivorPlayerInfo.IsCredit || survivorPlayerInfo.IsLimited)
            {
                if (!App.CanMergeCreditLimitedPlayer)
                {
                    errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.CreditAndLimitedNoPermissionErrorMessage;
                    _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                                survivorPlayerInfo.PlayerId,
                                                                App.CurrentUserId,
                                                                App.UserDefaultPropId,
                                                                string.Format(errorMessage, victimPlayerInfo.UniversalPlayerId),
                                                                -1,
                                                                (Int16)CoreCommonEnums.ApplicationType.UniMerge);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether [is player deceased] [the specified player information].
        /// </summary>
        /// <param name="victimPlayerInfo">The player information.</param>
        /// <param name="survivorPlayerInfo">The survivor player information.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is player deceased] [the specified player information]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerDeceased(PlayerInfo victimPlayerInfo, PlayerInfo survivorPlayerInfo, out string errorMessage)
        {
            errorMessage = null;

            if (_serviceClient.PlayerDeceased(Convert.ToInt64(victimPlayerInfo.PlayerId)))
            {
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId, 
                                                            ATI.Loyalty.UniMerge.Properties.Resources.PlayerDeceasedMessage,-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.PlayerDeceasedMessage;
                return true;
            }

            if (_serviceClient.PlayerDeceased(Convert.ToInt64(survivorPlayerInfo.PlayerId)))
            {
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            ATI.Loyalty.UniMerge.Properties.Resources.PlayerDeceasedMessage,-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.PlayerDeceasedMessage;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether [is player tier expired] [the specified player information].
        /// </summary>
        /// <param name="victimPlayerInfo">The player information.</param>
        /// <param name="survivorPlayerInfo">The survivor player information.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is player tier expired] [the specified player information]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPlayerTierExpired(PlayerInfo victimPlayerInfo, PlayerInfo survivorPlayerInfo, out string errorMessage)
        {
            errorMessage = null;

            if (_serviceClient.PlayerTierExpired(Convert.ToInt64(victimPlayerInfo.PlayerId)))
            {
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId, 
                                                            ATI.Loyalty.UniMerge.Properties.Resources.ExpiredTierMessage,-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.ExpiredTierMessage;
                return true;
            }

            if (_serviceClient.PlayerTierExpired(Convert.ToInt64(survivorPlayerInfo.PlayerId)))
            {
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            ATI.Loyalty.UniMerge.Properties.Resources.ExpiredTierMessage,-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);

                errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.ExpiredTierMessage;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether [is merge validate] [the specified merge detail].
        /// </summary>
        /// <param name="mergeDetail">The merge detail.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is merge validate] [the specified merge detail]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsMergeValidate(SingleMergeDetail mergeDetail, out string errorMessage)
        {
            errorMessage = _serviceClient.MergeValidate(mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.VictimPlayer.PlayerId, App.UserDefaultPropId, 0, App.CurrentUserId);

            if (!String.IsNullOrWhiteSpace(errorMessage))
            {
                _serviceClient.InsertMergeFailedForValidation(mergeDetail.VictimPlayer.PlayerId,
                                                            mergeDetail.SurvivorPlayer.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage,-1, (Int16)CoreCommonEnums.ApplicationType.UniMerge);
                return false;
            }

            return true;
        }

        public bool IsUnMergeValidate(SingleMergeDetail mergeDetail, out string errorMessage, string mergeAction = "", long? mergeSessionId = null)
        {
            errorMessage = _serviceClient.UnMergeValidate(mergeDetail.SurvivorPlayer.PlayerId);

            if (!String.IsNullOrWhiteSpace(errorMessage))
            {
                _serviceClient.InsertMergeFailedForValidation(mergeDetail.VictimPlayer.PlayerId,
                                                            mergeDetail.SurvivorPlayer.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, mergeAction, mergeSessionId);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Determines whether [is restricted action] [the specified victim player information].
        /// </summary>
        /// <param name="victimPlayerInfo">The victim player information.</param>
        /// <param name="survivorPlayerInfo">The survivor player information.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <param name="verifyVictimToo">if set to <c>true</c> [verify victim too].</param>
        /// <returns>
        ///   <c>true</c> if [is restricted action] [the specified victim player information]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsRestrictedAction(PlayerInfo victimPlayerInfo, PlayerInfo survivorPlayerInfo, Restrictions restriction, out string errorMessage, bool verifyVictimToo = false, string mergeAction = "", long? mergeSessionId = null)
        {
            bool isRestricted = false;
            errorMessage = string.Empty;

            // Verify Victim if requested.
            isRestricted = verifyVictimToo && this.IsRestrictedForPlayer(victimPlayerInfo.PlayerId, survivorPlayerInfo.PlayerId, victimPlayerInfo.UniversalPlayerId, restriction, out errorMessage,mergeAction,mergeSessionId:mergeSessionId);

            // Verify Survivor Always
            if (!isRestricted)
            {
                isRestricted = this.IsRestrictedForPlayer(victimPlayerInfo.PlayerId, survivorPlayerInfo.PlayerId, survivorPlayerInfo.UniversalPlayerId, restriction, out errorMessage, mergeAction, mergeSessionId: mergeSessionId);
            }
            
            return isRestricted;
        }

        /// <summary>
        /// Determines whether [is restricted for player] [the specified victim player identifier].
        /// </summary>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is restricted for player] [the specified victim player identifier]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsRestrictedForPlayer(long victimPlayerId, long survivorPlayerId, string universalPlayerId, Restrictions restriction, out string errorMessage, string mergeAction = "", long? mergeSessionId = null)
        {
            bool isRestricted = false;
            errorMessage = string.Empty;
            PlayerRestriction playerRestrictionDetail = _serviceClient.GetPlayerRestriction(App.UserDefaultPropId, universalPlayerId, restriction, App.CanMergeDAPPlayer);
            if (playerRestrictionDetail != null && playerRestrictionDetail.IsRestricted)
            {
                errorMessage = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE_FOR_PATRON, universalPlayerId, playerRestrictionDetail.ExclusionPlan.ExclusionPlanName);
                _serviceClient.InsertMergeFailedForValidation(victimPlayerId,
                                                            survivorPlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, mergeAction, mergeSessionId);
                isRestricted = true;
            }

            return isRestricted;
        }

        public bool IsPlayerValid(long playerId, string universalPlayerId, out string errorMessage, long survivorPlayerId, long victimPlayerId, string mergeAction = "", long? mergeSessionId = null)
        {
            bool isPlayerValid = true;
            errorMessage = null;
            PlayerValid validPlayer = new PlayerValid();
            validPlayer = _serviceClient.GetValidPlayer(playerId);
            if(validPlayer != null)
            {
                if (validPlayer.Archived)
                {
                    // Player Archived
                    errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.PlayerArchivedMessage;
                }
                else if(validPlayer.Deceased)
                {
                    // Check Player Deceased
                    errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.PlayerDeceasedMessage;
                }
                else if(validPlayer.Merged)
                {
                    // Check Player Merged
                    errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.PlayerVictimMessage;
                }
            }

            if (!string.IsNullOrEmpty(errorMessage))
            {
                if (errorMessage.Contains("{0}"))
                    errorMessage = string.Format(errorMessage, universalPlayerId);
                else
                    errorMessage = $"{universalPlayerId} {errorMessage}";
                _serviceClient.InsertMergeFailedForValidation(victimPlayerId,
                                                            survivorPlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, mergeAction, mergeSessionId);
                isPlayerValid = false;
            }
            return isPlayerValid;
        }

        public bool PlayerWalletAccountExists(long victimPlayerId,long survivorPlayerId, out string errorMessage, string mergeAction = "", long? mergeSessionId = null)
        {
            bool playerWalletAccountExists = false;
            errorMessage = string.Empty;

            playerWalletAccountExists = _serviceClient.PlayerWalletAccountExists(victimPlayerId);
            if (playerWalletAccountExists)
            {
                errorMessage = !App.IsWalletMergeAllowed 
                    ? ATI.Loyalty.UniMerge.Properties.Resources.WalletNoPermissionErrorMessage 
                    : ATI.Loyalty.UniMerge.Properties.Resources.WalletErrorMessage;

                _serviceClient.InsertMergeFailedForValidation(victimPlayerId,
                                                            survivorPlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, mergeAction, mergeSessionId);
            }
            if (!playerWalletAccountExists)
            {
                playerWalletAccountExists = _serviceClient.PlayerWalletAccountExists(survivorPlayerId) && !App.IsWalletMergeAllowed;
                if (playerWalletAccountExists)
                {
                    errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.WalletNoPermissionErrorMessage;
                    _serviceClient.InsertMergeFailedForValidation(victimPlayerId,
                                                                survivorPlayerId,
                                                                App.CurrentUserId,
                                                                App.UserDefaultPropId,
                                                                errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, mergeAction, mergeSessionId);
                }
            }

            return playerWalletAccountExists;
        }

        public bool IsVictimPlayerLinkedToSurvivor(long victimPlayerId, long survivorPlayerId, out string errorMessage, string mergeAction = "", long? mergeSessionId = null)
        {
            bool isVictimPlayerLinkedToSurvivor = false;
            errorMessage = string.Empty;

            var linkedPlayers = _serviceClient.GetLinkedPlayerAccounts(victimPlayerId);
            isVictimPlayerLinkedToSurvivor = linkedPlayers.Contains(survivorPlayerId);
            if (isVictimPlayerLinkedToSurvivor)
            {
                errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.VictimSurvivorLinkedErrorMessage;
                _serviceClient.InsertMergeFailedForValidation(victimPlayerId,
                                                            survivorPlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage, -1, (Int16)CoreCommonEnums.ApplicationType.UniMerge, mergeAction, mergeSessionId);
            }
            return isVictimPlayerLinkedToSurvivor;
        }

        /// <summary>
        /// Determines whether [players have PBTCashAccount] [the specified player information].
        /// </summary>
        /// <param name="victimPlayerInfo">The player information.</param>
        /// <param name="survivorPlayerInfo">The survivor player information.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [players have PBTCashAccount ] [the specified player information]; otherwise, <c>false</c>.
        /// </returns>
        public bool HasFrozenOasisAccount(PlayerInfo victimPlayerInfo, PlayerInfo survivorPlayerInfo, out string errorMessage)
        {
            var survivorPlayerFlagTypes = _serviceClient.GetPlayerFlagTypes(survivorPlayerInfo.PlayerId);
            var universalPlayerID = string.Empty;
            bool playerFrozenOasisAccountExists = survivorPlayerFlagTypes.Any(p=>p.Equals(PlayerFlagType.Frozen.GetDescription(),
                                                                                        StringComparison.InvariantCultureIgnoreCase));
            if (playerFrozenOasisAccountExists)
            {
                universalPlayerID = survivorPlayerInfo.UniversalPlayerId;
            }
            else
            {
                var victimPlayerFlagTypes = _serviceClient.GetPlayerFlagTypes(victimPlayerInfo.PlayerId);
                playerFrozenOasisAccountExists = victimPlayerFlagTypes.Any(p => p.Equals(PlayerFlagType.Frozen.GetDescription(),
                                                                                        StringComparison.InvariantCultureIgnoreCase));
                universalPlayerID = playerFrozenOasisAccountExists ? victimPlayerInfo.UniversalPlayerId : universalPlayerID;
            }
            
            errorMessage = null;
            
            if (playerFrozenOasisAccountExists)
            {
                errorMessage = string.Format(ATI.Loyalty.UniMerge.Properties.Resources.FrozenOasisAccountMessage, universalPlayerID);
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage,
                                                            -1,
                                                            (Int16)CoreCommonEnums.ApplicationType.UniMerge);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether [players have PBTCashAccount] [the specified player information].
        /// </summary>
        /// <param name="victimPlayerInfo">The player information.</param>
        /// <param name="survivorPlayerInfo">The survivor player information.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [players have PBTCashAccount ] [the specified player information]; otherwise, <c>false</c>.
        /// </returns>
        public bool HasActivePbtCashAccount(PlayerInfo victimPlayerInfo, PlayerInfo survivorPlayerInfo, out string errorMessage)
        {
            //var victimPlayerFlagTypes = _serviceClient.GetPlayerFlagTypes(victimPlayerInfo.PlayerId);
            var victimPlayerFlagTypes = _serviceClient.GetPlayerFlagAttributes(victimPlayerInfo.PlayerId, PlayerFlagType.PBTCash.GetDescription());
            bool pbtCashActive = victimPlayerFlagTypes != null && victimPlayerFlagTypes.Exists(x => x.Active);
            bool pbtCashInactiveWithBalance = victimPlayerFlagTypes != null && victimPlayerFlagTypes.Exists(x => x.PlayerFlagAttribute.Equals(PbtCashStatus.InactiveWithBalance.Description(), StringComparison.InvariantCultureIgnoreCase));

            errorMessage = null;
            if (pbtCashActive)
            {
                errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.PBTCashAccountErrorMessage;
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage,
                                                            -1,
                                                            (Int16)CoreCommonEnums.ApplicationType.UniMerge);
                return true;
            }
            else if (pbtCashInactiveWithBalance)
            {
                errorMessage = ATI.Loyalty.UniMerge.Properties.Resources.InactivePBTCashAccountErrorMessage;
                _serviceClient.InsertMergeFailedForValidation(victimPlayerInfo.PlayerId,
                                                            survivorPlayerInfo.PlayerId,
                                                            App.CurrentUserId,
                                                            App.UserDefaultPropId,
                                                            errorMessage,
                                                            -1,
                                                            (Int16)CoreCommonEnums.ApplicationType.UniMerge);
                return true;
            }

            return false;
        }

        #endregion
    }
}
