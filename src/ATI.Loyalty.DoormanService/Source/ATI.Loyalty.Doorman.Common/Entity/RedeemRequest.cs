using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public enum RedemptionType
    {
        Charged = 1,
        FreeEntry = 2,
        GamingComp = 3,
        NonGamingComp = 4
    }

    public enum RedemptionEntryType
    {
        RegularEntryCompItem,
        FreeEntryCompItem,
        FreeEntryGuestCompItem,
        OverrideEntryCompItem
    }

    public class RedeemRequest
    {
        public string UserId { get; set; }
        public long DoormanId { get; set; }
        public string DoormanName { get; set; }
        public decimal EntryAmount { get; set; }

        public long PlayerId { get; set; }
        public string UniversalPlayerId { get; set; }
        public int ChargedGuest { get; set; }
        public int CompedGuest { get; set; }

        public int GamingComped { get; set; }
        public int NonGamingComped { get; set; }

        public bool IsUnCardedPlayer { get; set; }
        public bool IsNonGamingComped { get; set; }
        public bool IsFreeEntry { get; set; }
        public bool IsOverride { get; set; }

        public long? ReasonCodeId { get; set; }
        public string ReasonCode { get; set; }
        public string CompororId { get; set; }
        public string PrimaryGuestName { get; set; }
        public string AccountNumber { get; set; }

        public string ACSCID { get; set; }

        public string ClientHostName { get; set; }
        public string GuestUniversalPlayerIdCSV { get; set; }
        public int NumberofPeople
        {
            get
            {
                return (ChargedGuest + CompedGuest);
            }
        }
    }
}
