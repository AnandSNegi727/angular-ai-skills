using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    [Serializable]
    public class UC_PL_RatingSlotGameException
    {
        public bool isKey { get; set; }
        public long OldRatingID { get; set; }
        public long RatingID { get; set; }
        public string MachineID { get; set; }       
        public decimal DenomID { get; set; }
        public string GameType { get; set; }    
        public DateTimeOffset StartDateTime { get; set; }
        public DateTimeOffset EndDateTime { get; set; }      
        public int TimePlayed { get; set; }     
        public decimal CreditsWagered { get; set; }
        public decimal CreditsWon { get; set; }
        public string Status { get; set; }
        public string UniversalPlayerID { get; set; }
        public string PropertyName { get; set; }

    }
}
