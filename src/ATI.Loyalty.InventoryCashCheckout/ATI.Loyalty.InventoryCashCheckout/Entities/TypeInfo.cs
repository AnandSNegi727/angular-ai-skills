using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiftPointsRedemptionClient.Entities
{
    public class TypeInfo
    {
        public long TypeID
        {
            get;
            set;
        }
        public string TypeName
        {
            get;
            set;
        }
        public string TypeDesc
        {
            get;
            set;
        }

        public int Value
        {
            get;
            set;
        }

        public long ln_Value
        {
            get;
            set;
        }

        public bool Active { get; set; }
        public bool External { get; set; }
        public bool Freeplay { get; set; }
    }
}
