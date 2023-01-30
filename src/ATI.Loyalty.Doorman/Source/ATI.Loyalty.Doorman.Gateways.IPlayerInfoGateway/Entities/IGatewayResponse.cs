using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Gateways.IPlayerInfoGateway.Entities.Enums;

namespace ATI.Gateways.IPlayerInfoGateway.Entities
{
    public interface IGatewayResponse
    {
        ResponseStatusType ResponseStatus { get; set; }
        string ResponseCode { get; set; }
        string ResponseDescription { get; set; }
    }
}
