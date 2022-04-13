using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Gateways.IPlayerInfoGateway.Entities;
using HA.Gateways.IPlayerInfoGateway.Entities.Enums;

namespace HA.HALo.Lounge.PlayerInfoGatewayClient.Entities
{
    public class GatewayResponse : IGatewayResponse
    {
        public GatewayResponse()
        {
            ResponseStatus = ResponseStatusType.Success;
            ResponseCode = "00";
            ResponseDescription = "";
        }

        public GatewayResponse(ResponseStatusType status, string code, string description)
        {
            ResponseStatus = status;
            ResponseCode = code;
            ResponseDescription = description;
        }

        public ResponseStatusType ResponseStatus { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseDescription { get; set; }
    }
}
