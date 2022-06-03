using System;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class HostEntity
    {
        public long ID { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public long HostTypeID { get; set; }

        public string Description { get; set; }

        public byte[] Photo { get; set; }

        public string URL { get; set; }

        public string OfficeTelephone { get; set; }

        public string MobileTelephone { get; set; }

        public string Email { get; set; }

        public string ExternalID1 { get; set; }

        public string ExternalID2 { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        //For View
        public string HostTypeName { get; set; }
        public string HostFullName { get; set; } 
        
        public string Extension { get; set; }       
    }

    [Serializable]
    public class HostFlagAssociationEntity
    {
        public long ID { get; set; }

        public long HostID { get; set; }

        public long FlagID { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        //For View
        public long HostName { get; set; }
        public long FlagName { get; set; }
    }

    [Serializable]
    public class HostLocationAssociationEntity
    {
        public long ID { get; set; }

        public long HostID { get; set; }

        public long LocationID { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        //For View
        public long HostName { get; set; }
        public long LocationName { get; set; }
    }

    [Serializable]
    public class PlayerHostDetail
    {
        public long ID { get; set; }

        public long PlayerHostID { get; set; }

        public long HostID { get; set; }

        public bool Active { get; set; }

    }

    [Serializable]
    public class ListEntity
    {
        public long ID { get; set; }

        public string Name { get; set; }
    }
}
