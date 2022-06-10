using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class CurrentPreferenceDetails
    {

        [DataMember]
        public long PreferenceID { get; set; }
        [DataMember]
        public long PreferenceEntryID { get; set; }
        [DataMember]
        public long? PropertyID { get; set; }
        [DataMember]
        public long PlayerID { get; set; }
        [DataMember]
        public string CreatedBy { get; set; }
        [DataMember]
        public DateTime CreatedDate { get; set; }
        [DataMember]
        public string UpdatedBy { get; set; }
        [DataMember]
        public DateTime UpdatedDate { get; set; }
        [DataMember]
        public bool Active { get; set; }
        [DataMember]
        public DateTime PreferenceEntryDate { get; set; }
        [DataMember]
        public string User { get; set; }
        [DataMember]
        public bool Edited { get; set; }
        [DataMember]
        public string Preference { get; set; }
        [DataMember]
        public bool IsOriginalPreference { get; set; }

        public string CommentPreview
        {
            get
            {
                if (Preference.Length > 20)
                {
                    return Preference.Substring(0, 20) + "..";
                }
                else
                {
                    return Preference;
                }
            }
        }

        public string HeaderComment
        {
            get
            {
                if (Edited)
                {
                    return string.Format("Edited by {0} on {1}", UpdatedBy, UpdatedDate);
                }
                else if (IsOriginalPreference)
                {
                    return string.Format("Added by {0} on {1}", CreatedBy, CreatedDate);
                }
                else
                {
                    return string.Format("Reply by {0} on {1}", CreatedBy, CreatedDate);
                }
            }
        }

        public string HeaderCommentEdit
        {
            get
            {
                StringBuilder sb = new StringBuilder();

                if (IsOriginalPreference)
                {
                    sb.AppendFormat("Added by {0} on {1}{2}", CreatedBy, CreatedDate, Environment.NewLine);
                }
                else
                {
                    sb.AppendFormat("Reply by {0} on {1}{2}", CreatedBy, CreatedDate, Environment.NewLine);
                }

                if (Edited)
                {
                    sb.AppendFormat("Edited by {0} on {1}", UpdatedBy, UpdatedDate);
                }

                return sb.ToString();
            }
        }
    }
}
