using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Gateways.IPlayerInfoGateway.Entities.Enums;

namespace ATI.Gateways.IPlayerInfoGateway.Entities
{
    public interface IPlayerExcludedInfo : IGatewayResponse
    {
        bool IsExcluded { get; set; }
        ExclusionType ExclusionType { get; set; }
    }
}
