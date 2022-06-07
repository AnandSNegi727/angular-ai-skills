using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// Printer settings 
    /// </summary>
    public class PrintSettings
    {
        /// <summary>
        /// Orientation type
        /// </summary>
        public enum OrientationType
        {
            /// <summary>
            /// Land scape
            /// </summary>
            LandScape = 1,

            /// <summary>
            /// portrait
            /// </summary>
            Portrait = 2

        }

        /// <summary>
        /// Gets or sets the orientation.
        /// </summary>
        /// <value>The orientation.</value>
        public OrientationType Orientation
        {
            get;
            set;
        }

        //Code modified on Mar 28 2012- Code base MGM Kiosk 3.0
        public int FormSize
        {
            get;
            set;
        }

    }
}
