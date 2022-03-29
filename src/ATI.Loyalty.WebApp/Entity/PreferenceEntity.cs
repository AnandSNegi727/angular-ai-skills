using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    [Serializable]
    public class PreferenceEntity
    {
        public long ID { get; set; }
        public long? PropertyID { get; set; }
        public long? PreferenceCategoryID { get; set; }
        public long PlayerID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool Active { get; set; }
    }

    [Serializable]
    public class CurrentPreferenceDetails
    {
        public long PreferenceID { get; set; }
        public long PreferenceEntryID { get; set; }
        public long? PropertyID { get; set; }
        public long PlayerID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool Active { get; set; }
        public DateTime PreferenceEntryDate { get; set; }
        public string User { get; set; }
        public bool Edited { get; set; }
        public string Preference { get; set; }
        public bool IsOriginalPreference { get; set; }
    }

    [Serializable]
    public class PreferenceEntryEntity
    {
        public long ID { get; set; }
        public long PreferenceID { get; set; }
        public DateTime PreferenceEntryDate { get; set; }
        public string User { get; set; }
        public bool Edited { get; set; }
        public string Preference { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsOriginalPreference { get; set; }
    }

    [Serializable]
    public class PreferenceAuditLogEntity
    {
        public long ID { get; set; }
        public long PreferenceID { get; set; }
        public DateTime AuditDate { get; set; }
        public string User { get; set; }
        public string Location { get; set; }
        public long ViewActionID { get; set; }
    }

    [Serializable]
    public class PreferenceProperty
    {
        public long PropertyID { get; set; }
        public string PropertyName { get; set; }
    }
}
