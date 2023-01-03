using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerPinInfo
    {
        public long PlayerPINID
        {
            get;
            set;
        }

        public long PlayerID
        {
            get;
            set;
        }

        public long PropertyID
        {
            get;
            set;
        }

        public string PlayerPIN
        {
            get;
            set;
        }

        public bool PINActive
        {
            get;
            set;
        }

    }
}
