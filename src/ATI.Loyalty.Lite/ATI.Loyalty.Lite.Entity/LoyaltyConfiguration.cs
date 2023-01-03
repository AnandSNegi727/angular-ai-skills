using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// configuration infomation
    /// </summary>
    [DataContract]
    public class LoyaltyConfiguration
    {
        /// <summary>
        /// Gets or sets the ID
        /// </summary>
        [DataMember]
        public Int64 ID
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigCode
        /// </summary>
        [DataMember]
        public string Code
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigDescription
        /// </summary>
        [DataMember]
        public string Description
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue1
        /// </summary>
        [DataMember]
        public string ConfigValue1
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue2
        /// </summary>
        [DataMember]
        public string ConfigValue2
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the GroupFalg  
        /// </summary>
        [DataMember]
        public bool GroupFalg
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the GroupDictionary
        /// </summary>
        [DataMember]
        public string GroupDictionary
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the UpdateDate
        /// </summary>
        [DataMember]
        public DateTime UpdateDate
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the UpdateBy  
        /// </summary>
        [DataMember]
        public string UpdateBy
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Visible
        /// </summary>
        [DataMember]
        public bool Visible
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Editable
        /// </summary>
        [DataMember]
        public bool Editable
        {
            get;
            set;
        }
    }
}
