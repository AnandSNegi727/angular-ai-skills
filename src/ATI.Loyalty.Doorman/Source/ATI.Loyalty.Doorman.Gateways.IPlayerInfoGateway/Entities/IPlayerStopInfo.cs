using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Gateways.IPlayerInfoGateway.Entities
{
    public interface IPlayerStopInfo
    {
        string StopType { get; set; }
        string StopAction { get; set; }
    }
}
