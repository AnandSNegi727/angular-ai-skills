using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Entity;

namespace HA.HALo.WebApp.Entity
{
    public class PlayerDetailsInfo
    {
        public List<PlayerInfo> PlayerInfo
        {
            get;
            set;
        }
        public List<PlayerInfo> PlayerAddrInfo
        {
            get;
            set;
        }
        public List<PlayerInfo> PlayerPhoneInfo
        {
            get;
            set;
        }
        public List<PlayerInfo> PlayerTierInfo 
        {
            get;
            set;
        }
        public List<PlayerInfo> PlayerEmailInfo
        {
            get;
            set;
        }
    }
}
