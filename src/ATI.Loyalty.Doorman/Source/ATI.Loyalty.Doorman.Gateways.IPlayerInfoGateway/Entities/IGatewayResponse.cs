using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Gateways.IPlayerInfoGateway.Entities.Enums;

namespace HA.Gateways.IPlayerInfoGateway.Entities
{
    public interface IGatewayResponse
    {
        ResponseStatusType ResponseStatus { get; set; }
        string ResponseCode { get; set; }
        string ResponseDescription { get; set; }
    }
}
