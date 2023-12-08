using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Gateways.IPlayerInfoGateway.Entities;

namespace ATI.Gateways.IPlayerInfoGateway
{
    public interface IPlayerInfoGateway
    {
        IPlayerExcludedInfo IsPlayerExcluded(string propertyId, string playerId, string corpProp);
        IPlayerExcludedInfo IsPlayerExcluded(IPlayerStopInfo[] stopInfo);
        IPlayerStopList GetPlayerStops(string propertyId, string playerId, string corpProp);
    }
}
