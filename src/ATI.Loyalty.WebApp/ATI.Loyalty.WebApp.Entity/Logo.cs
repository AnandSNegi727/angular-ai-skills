using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class Logo
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// The id.
        /// </value>
        public long ID { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// The name.
        /// </value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// The name.
        /// </value>
        public string Description { get; set; }
        /// <summary>
        /// Gets or sets the logo.
        /// </summary>
        /// The logo.
        /// </value>
        public byte[] LogoImg { get; set; }
        /// <summary>
        /// Gets or sets the active.
        /// </summary>
        /// The active.
        /// </value>
        public bool? Active { get; set; }
        /// <summary>
        /// Gets or sets the createdby.
        /// </summary>
        /// The createdby.
        /// </value>
        public string CreatedBy { get; set; }
        /// <summary>
        /// Gets or sets the createddate.
        /// </summary>
        /// The createddate.
        /// </value>
        public DateTime CreatedDate { get; set; }
        /// <summary>
        /// Gets or sets the updatedby.
        /// </summary>
        /// The updatedby.
        /// </value>
        public string UpdatedBy { get; set; }
        /// <summary>
        /// Gets or sets the updateddate.
        /// </summary>
        /// The updateddate.
        /// </value>
        public DateTime UpdatedDate { get; set; }
    }
}
