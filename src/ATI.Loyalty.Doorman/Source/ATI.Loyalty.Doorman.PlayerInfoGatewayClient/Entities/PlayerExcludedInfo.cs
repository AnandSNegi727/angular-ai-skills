using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Gateways.IPlayerInfoGateway.Entities;
using HA.Gateways.IPlayerInfoGateway.Entities.Enums;

namespace HA.HALo.Lounge.PlayerInfoGatewayClient.Entities
{
    public class PlayerExcludedInfo : GatewayResponse, IPlayerExcludedInfo
    {
        public bool IsExcluded { get; set; }
        public ExclusionType ExclusionType { get; set; }
    }
}
