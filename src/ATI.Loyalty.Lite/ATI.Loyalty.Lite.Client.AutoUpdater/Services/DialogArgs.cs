using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Client.AutoUpdater.Services
{
    public class DialogArgs
    {
        #region Public Properties
        /// <summary>
        /// Gets or sets the new version.
        /// </summary>
        /// <value>
        /// The new version.
        /// </value>
        public string NewVersion { get; set; }

        /// <summary>
        /// Gets or sets the old version.
        /// </summary>
        /// <value>
        /// The old version.
        /// </value>
        public string OldVersion { get; set; }

        /// <summary>
        /// Gets or sets the error text.
        /// </summary>
        /// <value>
        /// The error text.
        /// </value>
        public string ErrorText { get; set; }
        #endregion
    }
}
