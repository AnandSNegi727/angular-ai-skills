using System;

namespace Entity
{
    [Serializable]
    public class EventDefinitionInvitedEntity
    {
        public long ID { get; set; }
        public long EventDefinitionID { get; set; }
        public long PlayerID { get; set; }
        public bool Blacklist { get; set; }
        public string UniversalPlayerID { get; set; }
    }
}
