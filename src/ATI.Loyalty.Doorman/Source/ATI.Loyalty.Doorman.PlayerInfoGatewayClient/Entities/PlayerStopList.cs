using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Gateways.IPlayerInfoGateway.Entities;

namespace HA.HALo.Lounge.PlayerInfoGatewayClient.Entities
{
    public class PlayerStopList : GatewayResponse, IPlayerStopList
    {
        public PlayerStopInfo[] StopList { get; set; }

        IPlayerStopInfo[] IPlayerStopList.StopList { get { return StopList; } }
    }
}
