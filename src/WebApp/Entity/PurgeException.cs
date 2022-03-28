using System;

namespace HA.HALo.WebApp.Entity
{
    [Serializable]
    public class PurgeException
    {
        public string UniversalPlayerId { get; set; }
        public bool Active { get; set; }       
    }
}
