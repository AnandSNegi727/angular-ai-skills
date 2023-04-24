using System;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class GroupPlayer
    {
        public long Id { get; set; }
        public string UniversalPlayerID { get; set; }
        public string PlayerName { get; set; }
        public bool Earner { get; set; }
        public bool Redeemer { get; set; }
    }
}
