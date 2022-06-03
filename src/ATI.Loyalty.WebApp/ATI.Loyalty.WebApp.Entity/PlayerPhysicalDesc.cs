using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerPhysicalDesc
    {
        public long ID { get; set; }

        public string Source { get; set; }

        public char Status { get; set; }

        public long PlayerID { get; set; }

        public char GenderType { get; set; }

        public string PlayerHeight { get; set; }

        public string PlayerWeight { get; set; }

        public string PlayerHairColor { get; set; }

        public string PlayerEyeColor { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }
    }
}
