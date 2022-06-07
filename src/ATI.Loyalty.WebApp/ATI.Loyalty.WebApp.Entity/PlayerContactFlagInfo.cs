using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerContactFlagInfo
    {
        public bool MailOK { get; set; }
        public bool EmailOK { get; set; }
        public bool CallOK { get; set; }
        public bool SMSOK { get; set; }
        public bool SocialOK { get; set;}
    }
}
