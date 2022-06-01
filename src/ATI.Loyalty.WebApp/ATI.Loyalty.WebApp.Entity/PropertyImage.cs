using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PropertyImage
    {
        public long PropertyImageId { get; set; }

        public long PropertyId { get; set; }

        public byte[] PropImage { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public string UpdatedBy { get; set; }
    }

    public class BlankShoppingDetails
    {
        public long EventID { get; set; }

        public string EventName { get; set; }

        public string GuestFullName { get; set; }

        public string PropertyId { get; set; }

        public string UniversalPlayerId { get; set; }

        public string Points { get; set; }

        public string barCode { get; set; }
    }
}
