using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class PreferenceEntity
    {
        [DataMember]
        public long ID { get; set; }
         [DataMember]
        public long? PropertyID { get; set; }
         [DataMember]
        public long? PreferenceCategoryID { get; set; }
         [DataMember]
        public long PlayerID { get; set; }
         [DataMember]
        public string CreatedBy { get; set; }
         [DataMember]
        public DateTime CreatedDate { get; set; }
         [DataMember]
        public string UpdatedBy { get; set; }
         [DataMember]
        public DateTime? UpdatedDate { get; set; }
         [DataMember]
        public bool Active { get; set; }
         [DataMember]
         public string Preview { get; set; }
         [DataMember]
         public List<CurrentPreferenceDetails> CurrentPreferenceDetails { get; set; }
    }
     

     [DataContract]
    public class PreferenceEntryEntity
    {
         [DataMember]
        public long ID { get; set; }
          [DataMember]
        public long PreferenceID { get; set; }
          [DataMember]
        public DateTime PreferenceEntryDate { get; set; }
          [DataMember]
        public string User { get; set; }
          [DataMember]
        public bool Edited { get; set; }
          [DataMember]
        public string Preference { get; set; }
          [DataMember]
        public bool Active { get; set; }
          [DataMember]
        public string CreatedBy { get; set; }
          [DataMember]
        public DateTime CreatedDate { get; set; }
          [DataMember]
        public string UpdatedBy { get; set; }
          [DataMember]
        public DateTime UpdatedDate { get; set; }
          [DataMember]
        public bool IsOriginalPreference { get; set; }
    }

     [DataContract]
    public class PreferenceAuditLogEntity
    {
          [DataMember]
        public long ID { get; set; }
          [DataMember]
        public long PreferenceID { get; set; }
          [DataMember]
        public DateTime AuditDate { get; set; }
          [DataMember]
        public string User { get; set; }
          [DataMember]
        public string Location { get; set; }
          [DataMember]
        public long ViewActionID { get; set; }
    }

     [DataContract]
    public class PreferenceProperty
    {
        [DataMember]
        public long PropertyID { get; set; }
          [DataMember]
        public string PropertyName { get; set; }
          [DataMember]
          public string CorpProp { get; set; }
    }

     [DataContract]
     public class PreferenceCategory
     {
         [DataMember]
         public long CategoryID { get; set; }
         [DataMember]
         public string CategoryName { get; set; }

     }
}
