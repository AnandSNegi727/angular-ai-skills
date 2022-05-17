using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Business.Enums
{
    public class OfferStatus
    {
        public enum enmPlayerOfferStatus
        {
            Active = 1,
            Redeemed = 2,
            Void = 3,
            Removed = 4,
        }
    }
}
