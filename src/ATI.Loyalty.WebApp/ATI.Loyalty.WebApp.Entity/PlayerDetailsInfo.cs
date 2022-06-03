using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp.Entity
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
