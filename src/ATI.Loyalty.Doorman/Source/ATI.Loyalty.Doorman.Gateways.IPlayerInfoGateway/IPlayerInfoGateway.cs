using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Gateways.IPlayerInfoGateway.Entities;

namespace HA.Gateways.IPlayerInfoGateway
{
    public interface IPlayerInfoGateway
    {
        IPlayerExcludedInfo IsPlayerExcluded(string propertyId, string playerId);
        IPlayerExcludedInfo IsPlayerExcluded(IPlayerStopInfo[] stopInfo);
        IPlayerStopList GetPlayerStops(string propertyId, string playerId);
    }
}
