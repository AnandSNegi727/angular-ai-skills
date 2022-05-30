using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Gateways.IPlayerInfoGateway.Entities;

namespace HA.HALo.Lounge.PlayerInfoGatewayClient.Entities
{
    public class PlayerStopInfo : IPlayerStopInfo
    {
        public string StopType { get; set; }
        public string StopAction { get; set; }
    }
}
