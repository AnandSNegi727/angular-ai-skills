using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Gateways.IPlayerInfoGateway.Entities;

namespace ATI.Loyalty.Doorman.PlayerInfoGatewayClient.Entities
{
    public class PlayerStopList : GatewayResponse, IPlayerStopList
    {
        public PlayerStopInfo[] StopList { get; set; }

        IPlayerStopInfo[] IPlayerStopList.StopList { get { return StopList; } }
    }
}
