using System;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class PurgeException
    {
        public string UniversalPlayerId { get; set; }
        public bool Active { get; set; }       
    }
}
