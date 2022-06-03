using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
   public class TripInfo
    {
        public long PlayerId
        {
            get;
            set;
        }
        public DateTime FromDate
        {
            get;
            set;
        }
        public DateTime ToDate
        {
            get;
            set;
        }
        public string PresetParameter
        {
            get;
            set;
        }
        public decimal PresetValue
        {
            get;
            set;
        }
    }
}
