using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class EnrollPlayerPin
    {
        public long ID { get; set; }
        public string Source { get; set; }
        public char Status { get; set; }
        public long PlayerId { get; set; }
        public long PropertyID { get; set; }
        public string PlayerPIN { get; set; }
        public bool PINActive { get; set; }
        public DateTime TransDateTime { get; set; }
        public string TransStation { get; set; }
        public string TransEmployee { get; set; }
        public string GamingDateTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
