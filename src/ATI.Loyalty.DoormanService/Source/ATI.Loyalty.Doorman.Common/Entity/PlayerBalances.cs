using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Mohegan.Common.Entity
{
    public class PlayerInfo : BaseResponse
    {
        public long PlayerID { get; set; }

        public string PlayerFullName
        {
            get { return string.Format("{0} {1}", FirstName, LastName); }
        }

        public string UniversalPlayerID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PlayerTierName { get; set; }

        public long PlayerTierID { get; set; }

        public bool FreeEntry { get; set; }

        public int EntriesPerDay { get; set; }

        public int EntriesRedeemed { get; set; }

        public int ChoiceCreditBalance { get; set; }

        public int EntryPrice { get; set; }
    }
}
