using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Gateways.IPlayerInfoGateway.Entities
{
    public interface IPlayerStopList
    {
        IPlayerStopInfo[] StopList { get; }
    }
}
