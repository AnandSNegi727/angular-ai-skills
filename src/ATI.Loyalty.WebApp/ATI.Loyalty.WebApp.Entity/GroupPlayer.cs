using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    public class GroupPlayer
    {
        public long Id { get; set; }
        public string UniversalPlayerId { get; set; }        
        public string PlayerName { get; set; }        
        public string Earner { get; set; }
        public string Redeemer { get; set; }
    }
}
