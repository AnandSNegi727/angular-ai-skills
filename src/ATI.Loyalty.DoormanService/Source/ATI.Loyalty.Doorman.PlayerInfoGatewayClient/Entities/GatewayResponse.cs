using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Gateways.IPlayerInfoGateway.Entities;
using ATI.Gateways.IPlayerInfoGateway.Entities.Enums;

namespace ATI.Loyalty.Doorman.PlayerInfoGatewayClient.Entities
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
