using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.Lounge.Common.Interfaces;
using HA.HALo.Lounge.Common.Entity;
using HA.HALo.Lounge.Common;
using HA.HALo.Lounge.PlayerInfoGatewayClient.Entities;
using HA.HALo.Lounge.PlayerInfoGatewayClient;
using HA.HALo.Lounge.Common.Enums;
using HA.HALo.Lounge.Data;
using ATI.Loyalty.Common.Container;
using HA.Gateways.IPlayerInfoGateway.Entities;

namespace HA.HALo.Lounge.Business.PlayerInfoManager
{
    public class MSPlayerInfoManager : PlayerInfoManager, IPlayerInfoManager
    {
        public MSPlayerInfoManager() : base()
        {
        }

        public override PlayerInfoResponse UpdateExclusionInfo(PlayerInfoResponse playerInfo, String universalPlayerID)
        {
            PlayerInfoGateway playerInfoGateway = new PlayerInfoGateway();
            IPlayerExcludedInfo playerExcludedInfo = new PlayerExcludedInfo();
            string propertyId = UniversalPlayerIDConverter.GetPropertyId(universalPlayerID);
    
            //Lookup player exclusion / stop info.
            playerExcludedInfo = playerInfoGateway.IsPlayerExcluded(propertyId, universalPlayerID);
            if (playerExcludedInfo != null && playerExcludedInfo.ResponseStatus == Gateways.IPlayerInfoGateway.Entities.Enums.ResponseStatusType.Success)
            {
                playerInfo.IsExcluded = playerExcludedInfo.IsExcluded;

                //Lookup Exclusion Message
                if (playerInfo.IsExcluded)
                {
                    LoungeMessageType messageType = LoungeMessageType.DontAllowPatron;

                    switch (playerExcludedInfo.ExclusionType)
                    {
                        case Gateways.IPlayerInfoGateway.Entities.Enums.ExclusionType.AccountFrozen:
                            messageType = LoungeMessageType.AccountFrozen;
                            break;
                        case Gateways.IPlayerInfoGateway.Entities.Enums.ExclusionType.DontAllowPatron:
                            messageType = LoungeMessageType.DontAllowPatron;
                            break;
                    }

                    playerInfo.ExclusionDescription = db.GetSoftMessage(messageType);
                }
            }
            else
            {
                _logger.LogMessage(LogLevel.Error, String.Format("Failed to retrieve exclusion information for PlayerID: [{0}]", universalPlayerID));
            }

            return playerInfo;
        }
    }
}
