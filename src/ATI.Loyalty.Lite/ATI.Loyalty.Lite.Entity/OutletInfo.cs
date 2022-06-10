using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class OutletInfo
    {
        /// <summary>
        /// Gets or sets the outlet identifier.
        /// </summary>
        /// <value>
        /// The outlet identifier.
        /// </value>
        public long OutletID
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the name of the outlet.
        /// </summary>
        /// <value>
        /// The name of the outlet.
        /// </value>
        public string OutletName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the outlet desc.
        /// </summary>
        /// <value>
        /// The outlet desc.
        /// </value>
        public string OutletDesc { set; get; }

        /// <summary>
        /// Gets or sets the ad group identifier.
        /// </summary>
        /// <value>
        /// The ad group identifier.
        /// </value>
        public long ADGroupID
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
        public decimal CompDollarLimit
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyID { set; get; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="OutletInfo"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { set; get; }
    }
}
