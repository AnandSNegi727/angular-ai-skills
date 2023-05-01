using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PlayerGroupParticipationFlags
    {
        [DataMember]
        public int GroupMasterID
        {
            get;
            set;
        }
        [DataMember]
        public string GroupName
        {
            get;
            set;
        }
        [DataMember]
        public long? PlayerID
        {
            get;
            set;
        }
        [DataMember]
        public bool? IsEarner
        {
            get;
            set;
        }
        [DataMember]
        public bool? IsRedeemer
        {
            get;
            set;
        }
    }
}
