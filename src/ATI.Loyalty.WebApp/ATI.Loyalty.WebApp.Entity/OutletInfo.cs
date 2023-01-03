using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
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
    }



}
