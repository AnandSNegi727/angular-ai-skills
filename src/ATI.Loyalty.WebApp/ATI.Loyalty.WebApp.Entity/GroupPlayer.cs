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
    }
}
