using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Gateways.IPlayerInfoGateway.Entities;
using ATI.Gateways.IPlayerInfoGateway.Entities.Enums;

namespace ATI.Loyalty.Doorman.PlayerInfoGatewayClient.Entities
{
    public class PlayerExcludedInfo : GatewayResponse, IPlayerExcludedInfo
    {
        public bool IsExcluded { get; set; }
        public ExclusionType ExclusionType { get; set; }
    }
}
