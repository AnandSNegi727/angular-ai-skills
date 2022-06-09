using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// Config detail object
    /// </summary>
    [DataContract]
    public class ConfigDetailValues
    {
        #region Public Properties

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
        /// Gets or sets the ConfigValue3
        /// </summary>
        [DataMember]
        public string ConfigValue3
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue4
        /// </summary>
        [DataMember]
        public string ConfigValue4
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue5
        /// </summary>
        [DataMember]
        public string ConfigValue5
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue6
        /// </summary>
        [DataMember]
        public string ConfigValue6
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ConfigValue7
        /// </summary>
        [DataMember]
        public string ConfigValue7
        {
            get;
            set;
        }

        #endregion
    }
}
