using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class ADGroup
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { set; get; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ADGroup"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { set; get; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ADGroup"/> is global.
        /// </summary>
        /// <value>
        ///   <c>true</c> if global; otherwise, <c>false</c>.
        /// </value>
        public bool Global { set; get; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public string CreatedBy { set; get; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { set; get; }

        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public DateTime CreatedDate { set; get; }
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public DateTime UpdatedDate { set; get; }

        /// <summary>
        /// Gets or sets the comp dollar limit.
        /// </summary>
        /// <value>
        /// The comp dollar limit.
        /// </value>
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
        public decimal CompDollarGuestLimit
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the comp dollar limit.
        /// </summary>
        /// <value>
        /// The comp dollar limit.
        /// </value>
        public bool CompDollarLimitOverride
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
        public bool CompDollarUserLimitOverride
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
        public bool CompDollarNegativeLimitOverride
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
        public bool CompDollarGuestLimitOverride
        {
            get;
            set;
        }

        public List<OutletInfo> CompOutlets
        {
            get;
            set;
        }

        public long AdGroupCompLimitXrefID
        {
            get;
            set;
        }

    }

    public class ADGroupProperty
    {
        public long ID { set; get; }
        public long ADGroupID { set; get; }
        public long PropertyID { set; get; }
        public string PropertyName { set; get; }
        public bool DefaultFlag { set; get; }
        public string UpdatedBy { set; get; }
    }
}
