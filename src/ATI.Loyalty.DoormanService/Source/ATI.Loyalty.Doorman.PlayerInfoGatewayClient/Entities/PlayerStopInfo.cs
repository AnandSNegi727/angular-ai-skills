using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Gateways.IPlayerInfoGateway.Entities;

namespace ATI.Loyalty.Doorman.PlayerInfoGatewayClient.Entities
{
    public class PlayerStopInfo : IPlayerStopInfo
    {
        public string StopType { get; set; }
        public string StopAction { get; set; }
    }
}
