using System;
using System.Collections.Generic;
using System.Linq;
using ATI.Loyalty.Doorman.PlayerInfoGatewayClient.Entities;
using System.Xml;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Gateways.IPlayerInfoGateway;
using ATI.Gateways.IPlayerInfoGateway.Entities;
using ATI.Gateways.IPlayerInfoGateway.Entities.Enums;
using ATI.Loyalty.Doorman.Common.Data;
using ATI.Loyalty.Doorman.Common;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.Doorman.PlayerInfoGatewayClient
{
    public class PlayerInfoGateway : IPlayerInfoGateway
    {
        ILogger _logger = null;
        IConfig _config = null;

        public PlayerInfoGateway()
        {
            _config = ContainerUnity.Resolve<IConfig>();
            _logger = ContainerUnity.Resolve<ILogger>();
        }

        public IPlayerExcludedInfo IsPlayerExcluded(string propertyId, string playerId, string corpProp)
        {
            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("IsPlayerExcluded Called for PlayerID = [{0}], PropertyID = [{1}]", playerId, propertyId));

            PlayerStopList stopInfo = null;
            PlayerExcludedInfo result = new PlayerExcludedInfo();

            result.IsExcluded = false;

            try
            {
                //Retreive Stop Info
                stopInfo = (PlayerStopList)GetPlayerStops(propertyId, playerId, corpProp);
            }
            catch (Exception ex)
            {
                _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("IsPlayerExcluded Exception Retrieving Stop List Exception = '{0}'", ex.ToString()));
                result.ResponseStatus = ResponseStatusType.Error;
            }

            if (stopInfo != null && stopInfo.StopList != null)
            {
                result = (PlayerExcludedInfo)IsPlayerExcluded(stopInfo.StopList);
            }

            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("IsPlayerExcluded Complete :: Patron Status = {0} Excluded = {1} (PlayerID = {2}, PropertyID = {3})", result.ResponseStatus, result.IsExcluded, playerId, propertyId));

            return result;
        }

        public IPlayerExcludedInfo IsPlayerExcluded(IPlayerStopInfo [] stopInfo)
        {
            PlayerExcludedInfo result = new PlayerExcludedInfo();
            result.IsExcluded = false;

            bool excludeOnExcluded = false;
            bool excludeOnSuspended = false;

            try
            {
                var cfg = _config.GetConfigDetailValue(Constants.DontAllowExcluded);
                if (String.IsNullOrWhiteSpace(cfg) && cfg?.ToUpper() != "Y" && cfg?.ToUpper() != "N")
                {
                    _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("IsPlayerExcluded Exception Retrieving Exclusion Type Configuration {0} is Missing or Invalid", Constants.DontAllowExcluded));
                    result.IsExcluded = true; //Exclude all as a safety gap.
                    result.ResponseStatus = ResponseStatusType.Error;
                    return result; 
                }

                if (cfg.ToUpper() == "Y")
                {
                    excludeOnExcluded = true;
                }

                cfg = _config.GetConfigDetailValue(Constants.DontAllowSuspended);
                if (String.IsNullOrWhiteSpace(cfg) && cfg?.ToUpper() != "Y" && cfg?.ToUpper() != "N")
                {
                    _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("IsPlayerExcluded Exception Retrieving Exclusion Type Configuration {0} is Missing or Invalid", Constants.DontAllowSuspended));
                    result.IsExcluded = true; //Exclude all as a safety gap.
                    result.ResponseStatus = ResponseStatusType.Error;
                    return result; 
                }

                if (cfg.ToUpper() == "Y")
                {
                    excludeOnSuspended = true;
                }

            }
            catch (Exception ex)
            {
                _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("IsPlayerExcluded Exception Retrieving Exclusion Type Configuration Exception = '{0}'", ex.ToString()));
            }

            bool excluded = false;

            //Mohegan specific determination of exclusion.
            bool exclusionTypeFound = false;
            bool creditSuspensionTypeFound = false;

            foreach (var stopItem in stopInfo)
            {
                switch (stopItem.StopType)
                {
                    case "S2S_suspendedCredit":
                        creditSuspensionTypeFound = true;
                        break;
                    case "S2S_excluded":
                        exclusionTypeFound = true;
                        break;
                }
            }

            //Current Business Rules
            //
            // If both suspendCredit AND excluded are returned then the patron is excluded.
            //
            // If only suspendCredit is returned then only creditSuspension active. However, currently
            // we will treat either as an exclusion for Doorman.

            if (excludeOnExcluded && !excluded) //DAP takes highest priority
            {
                if (creditSuspensionTypeFound && exclusionTypeFound)
                {
                    result.IsExcluded = true;
                    excluded = true;

                    result.ExclusionType = ExclusionType.DontAllowPatron;
                }
            }

            if (excludeOnSuspended && !excluded)
            {
                if (creditSuspensionTypeFound)
                {
                    result.IsExcluded = true;
                    excluded = true;

                    result.ExclusionType = ExclusionType.AccountFrozen;
                }
            }

            return result;
        }

        public IPlayerStopList GetPlayerStops(string propertyId, string playerId, string corpProp)
        {
            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetPlayerStops Called for PlayerID = [{0}], PropertyID = [{1}]", playerId, propertyId));

            PlayerStopList result = new PlayerStopList();
            string fullPropertyId = propertyId;

            string playerInfoUrl = null;
            bool authEnabled = false;
            string authUser = "";
            string authPassword = "";

            try
            {
                playerInfoUrl = _config.GetConfigValue(Constants.PlayerInfoServiceURLConfigName);
                authEnabled = _config.UserSecurityEnabled(corpProp);

                if (authEnabled)
                {
                    authUser = _config.AuthUserName(corpProp);
                    authPassword = _config.AuthPassword(corpProp);
                }
            }
            catch (Exception ex)
            {
                _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("GetPlayerStops Exception Retrieving Configuration Exception = '{0}'", ex.ToString()));
            }

            if (String.IsNullOrWhiteSpace(playerInfoUrl))
            {
                _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("GetPlayerStops Configuration for '{0}' Missing", Constants.PlayerInfoServiceURLConfigName));
            }

            using (PlayerInfoService.PlayerInfoClient client = new PlayerInfoService.PlayerInfoClient("BasicHttpBinding_PlayerInfo", playerInfoUrl))
            {
                try
                {
                    if (authEnabled)
                    {
                        client.ClientCredentials.UserName.UserName = authUser;
                        client.ClientCredentials.UserName.Password = authPassword;
                    }

                    var acct = UniversalPlayerIDConverter.ConvertFromUniversalId(playerId);
                    _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("looking up stop code for account '{0}' (univ player id {1})", acct, playerId));

                    PlayerInfoService.c_getPlayerInfo infoReq = new PlayerInfoService.c_getPlayerInfo();

                    infoReq.playerId = acct;
                    infoReq.includeActive = true;
                    infoReq.includeAddresses = false;
                    infoReq.includeAttributes = true;
                    infoReq.includeClubs = false;
                    infoReq.includeComments = false;
                    infoReq.includeEmails = false;
                    infoReq.includeGroups = false;
                    infoReq.includeIdents = false;
                    infoReq.includeImages = false;
                    infoReq.includeJunkets = false;
                    infoReq.includeLinks = false;
                    infoReq.includePhones = false;
                    infoReq.includeProfile = false;
                    infoReq.includePrograms = false;
                    infoReq.includeRelations = false;
                    infoReq.includeStops = true;
                    infoReq.includeTags = false;

                    XmlDocument doc = new XmlDocument();
                    List<XmlAttribute> AnyAttributes = new List<XmlAttribute>();

                    XmlAttribute PropertyAtribute = doc.CreateAttribute("propertyId", "http://www.gamingstandards.com/s2s/schemas/v1.2.6/");
                    PropertyAtribute.Value = fullPropertyId;
                    AnyAttributes.Add(PropertyAtribute);

                    XmlAttribute PlayerIdAtribute = doc.CreateAttribute("includeBalances", "http://services.business.mohegansun.com");
                    PlayerIdAtribute.Value = "false";
                    AnyAttributes.Add(PlayerIdAtribute);

                    infoReq.AnyAttr = AnyAttributes.ToArray<XmlAttribute>();

                    _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetPlayerStops Calling LoyaltyDoormanGateway.getPlayerInfo"));
                    var response = client.getPlayerInfo(infoReq);
                    _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetPlayerStops Completed LoyaltyDoormanGateway.getPlayerInfo"));

                    if (response != null && response.playerStop != null)
                    {
                        List<PlayerStopInfo> stopInfoList = new List<PlayerStopInfo>();

                        foreach (var stopItem in response.playerStop)
                        {
                            PlayerStopInfo stopInfo = new PlayerStopInfo();
                            stopInfo.StopType = stopItem.stopType;
                            stopInfo.StopAction = stopItem.stopAction;

                            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetPlayerStops Stop Found Type = [{0}]", stopItem.stopType));

                            stopInfoList.Add(stopInfo);
                        }

                        result.StopList = stopInfoList.ToArray();
                    }
                    else
                    {
                        if (response == null)
                        {
                            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("GetPlayerStops getPlayerInfo returned null entry, not found."));
                            result.ResponseStatus = ResponseStatusType.Error;
                        }
                        else
                        {
                            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetPlayerStops getPlayerInfo no stops returned"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Error, String.Format("GetPlayerStops Exception Retreiving Stops Ex = '{0}'", ex.ToString()));
                    result.ResponseStatus = ResponseStatusType.Error;
                    return result;
                }
            }

            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetPlayerStops Complete for PlayerID = [{0}], PropertyID = [{1}]", playerId, propertyId));
            return result;
        }

    }
}
