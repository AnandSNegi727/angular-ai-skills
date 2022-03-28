using System;

namespace Entity
{
    /// <summary>
    /// Entity for Age Filter Type
    /// </summary>
    public class AgeFilterType
    {
        /// <summary>
        /// Gets or sets the age filter type identifier.
        /// </summary>
        /// <value>
        /// The age filter type identifier.
        /// </value>
        public byte AgeFilterTypeID { get; set; }

        /// <summary>
        /// Gets or sets the operator.
        /// </summary>
        /// <value>
        /// The operator.
        /// </value>
        public string Operator { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }
    }
}
