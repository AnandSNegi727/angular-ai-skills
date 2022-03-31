using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class SoftwareVersion
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public string version { get; set; }
        /// <summary>
        /// Gets or sets the installation date.
        /// </summary>
        /// <value>
        /// The installation date.
        /// </value>
        public DateTime InstallationDate { get; set; }
    }
}
