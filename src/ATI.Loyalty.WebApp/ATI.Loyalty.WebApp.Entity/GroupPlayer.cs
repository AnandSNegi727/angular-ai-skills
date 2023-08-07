using System;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class GroupPlayer
    {
        public long Id { get; set; }
        public string UniversalPlayerID { get; set; }
        public string PlayerName { get; set; }
        public string Earner { get; set; }
        public string Redeemer { get; set; }
        public bool IsEarner { get; set; }
        public bool IsRedeemer { get; set; }
    }

    public class EventBlockGroupPlayer : GroupPlayer
    {
        public int GroupMasterId { get; set; }
        public bool IsRestricted { get; set; }
    }
}
