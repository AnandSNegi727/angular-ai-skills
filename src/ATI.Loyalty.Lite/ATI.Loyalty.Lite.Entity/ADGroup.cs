using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class ADGroup
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [DataMember]
        public long ID { set; get; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [DataMember]
        public string Name { set; get; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ADGroup"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool Active { set; get; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ADGroup"/> is global.
        /// </summary>
        /// <value>
        ///   <c>true</c> if global; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool Global { set; get; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        [DataMember]
        public string CreatedBy { set; get; }

        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        [DataMember]
        public string UpdatedBy { set; get; }

        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        [DataMember]
        public DateTime CreatedDate { set; get; }

        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        [DataMember]
        public DateTime UpdatedDate { set; get; }
        /// <summary>
        /// Gets or sets the comp dollar limit.
        /// </summary>
        /// <value>
        /// The comp dollar limit.
        /// </value>
        [DataMember]
        public decimal CompDollarLimit
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the comp dollar user limit.
        /// </summary>
        /// <value>
        /// The comp dollar user limit.
        /// </value>
        [DataMember]
        public decimal CompDollarUserLimit
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the comp dollar negative limit.
        /// </summary>
        /// <value>
        /// The comp dollar negative limit.
        /// </value>
        [DataMember]
        public decimal CompDollarNegativeLimit
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the comp dollar guest limit.
        /// </summary>
        /// <value>
        /// The comp dollar guest limit.
        /// </value>
        [DataMember]
        public decimal CompDollarGuestLimit
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets a value indicating whether [comp dollar limit override].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [comp dollar limit override]; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool CompDollarLimitOverride
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets a value indicating whether [comp dollar user limit override].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [comp dollar user limit override]; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool CompDollarUserLimitOverride
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets a value indicating whether [comp dollar negative limit override].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [comp dollar negative limit override]; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool CompDollarNegativeLimitOverride
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets a value indicating whether [comp dollar guest limit override].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [comp dollar guest limit override]; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool CompDollarGuestLimitOverride
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the comp outlets.
        /// </summary>
        /// <value>
        /// The comp outlets.
        /// </value>
        [DataMember]
        public List<OutletInfo> CompOutlets
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the ad group comp limit xref identifier.
        /// </summary>
        /// <value>
        /// The ad group comp limit xref identifier.
        /// </value>
        [DataMember]
        public long AdGroupCompLimitXrefID
        {
            get;
            set;
        }
    }
}
