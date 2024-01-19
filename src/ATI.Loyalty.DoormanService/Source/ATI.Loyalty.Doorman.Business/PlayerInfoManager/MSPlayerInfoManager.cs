using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common;
using ATI.Loyalty.Doorman.PlayerInfoGatewayClient.Entities;
using ATI.Loyalty.Doorman.PlayerInfoGatewayClient;
using ATI.Loyalty.Doorman.Common.Enums;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Common.Container;
using ATI.Gateways.IPlayerInfoGateway.Entities;

namespace ATI.Loyalty.Doorman.Business.PlayerInfoManager
{
    public class MSPlayerInfoManager : PlayerInfoManager, IPlayerInfoManager
    {
        public MSPlayerInfoManager() : base()
        {
        }

        public override PlayerInfoResponse UpdateExclusionInfo(PlayerInfoResponse playerInfo, String universalPlayerID, string corpProp)
        {
            PlayerInfoGateway playerInfoGateway = new PlayerInfoGateway();
            IPlayerExcludedInfo playerExcludedInfo = new PlayerExcludedInfo();
            string propertyId = UniversalPlayerIDConverter.GetPropertyId(universalPlayerID);
    
            //Lookup player exclusion / stop info.
            playerExcludedInfo = playerInfoGateway.IsPlayerExcluded(propertyId, universalPlayerID, corpProp);
            if (playerExcludedInfo != null && playerExcludedInfo.ResponseStatus == Gateways.IPlayerInfoGateway.Entities.Enums.ResponseStatusType.Success)
            {
                playerInfo.IsExcluded = playerExcludedInfo.IsExcluded;

                //Lookup Exclusion Message
                if (playerInfo.IsExcluded)
                {
                    DoormanMessageType messageType = DoormanMessageType.DontAllowPatron;

                    switch (playerExcludedInfo.ExclusionType)
                    {
                        case Gateways.IPlayerInfoGateway.Entities.Enums.ExclusionType.AccountFrozen:
                            messageType = DoormanMessageType.AccountFrozen;
                            break;
                        case Gateways.IPlayerInfoGateway.Entities.Enums.ExclusionType.DontAllowPatron:
                            messageType = DoormanMessageType.DontAllowPatron;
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
