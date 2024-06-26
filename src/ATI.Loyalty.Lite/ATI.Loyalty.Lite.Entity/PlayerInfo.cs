using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PlayerInfo
    {

        [DataMember]
        public String UniversalPlayerId { get; set; }
        [DataMember]
        public String FirstName { get; set; }
        [DataMember]
        public String MiddleName { get; set; }
        [DataMember]
        public String LastName { get; set; }        
        [DataMember]
        public String City { get; set; }
        [DataMember]
        public String State { get; set; }
        [DataMember]
        public DateTime? DateOfBirth { get; set; }
        [DataMember]
        public long? PropertyId { get; set; }
        [DataMember]
        public int RecordCount { get; set; }
        [DataMember]
        public long? TierId { get; set; }
        [DataMember]
        public string TITLE { get; set; }
        [DataMember]
        public bool DisplayExpirationDate { get; set; }
        [DataMember]
        public bool PrintExpirationDate { get; set; }
        [DataMember]
        public bool IsCredit { get; set; }
        [DataMember]
        public bool IsLimited { get; set; }
        [DataMember]
        public string EmailAddress { get; set; }
        [DataMember]
        public string PhoneNumber {get;set;}
        
        [DataMember]
        public string InHouse { get; set; }
        [DataMember]
        public DateTimeOffset CurrentDate { get; set; }
        [DataMember]
        public bool IncludeArchived { get; set; }

        [DataMember]
        public string Gender { get; set; }
        [DataMember]
        public string BirthDate { get; set; }

        [DataMember]
        public string IdentificationType { get; set; }

        [DataMember]
        public string IdentificationId { get; set; }
    }

    [DataContract]
    public class PlayerSearch
    {
        [DataMember]
        public String PlayerId { get; set; }
        [DataMember]
        public String UniversalPlayerId { get; set; }
        [DataMember]
        public String FirstName { get; set; }
        [DataMember]
        public String MiddleName { get; set; }
        [DataMember]
        public String LastName { get; set; }
        [DataMember]
        public String City { get; set; }
        [DataMember]
        public String State { get; set; }
        [DataMember]
        public String StateCode { get; set; }
        [DataMember]
        public DateTime DateOfBirth { get; set; }
        [DataMember]
        public String PropertyName { get; set; }
        [DataMember]
        public String TierName { get; set; }
        [DataMember]
        public bool IsPlayerMerged { get; set; }
        [DataMember]
        public bool HasDAPPlan { get; set; }
        [DataMember]
        public bool DiscreetMember { get; set; }
        [DataMember]
        public bool HasCredit { get; set; }
        [DataMember]
        public DateTime MemberSince { get; set; }
        [DataMember]
        public bool HasPropertyDAPPlan { get; set; }
        [DataMember]
        public string IsInHouse { get; set; }
        [DataMember]
        public bool IncludeArchived { get; set; }
        [DataMember]
        public bool Archived { get; set; }

    }

    [DataContract]
    public class PointBalanceInfo
    {
        [DataMember]
        public int TierPoints { get; set; }
        [DataMember]
        public int CashbackPoints { get; set; }
        [DataMember]
        public int CompPoints { get; set; }
    }
}
