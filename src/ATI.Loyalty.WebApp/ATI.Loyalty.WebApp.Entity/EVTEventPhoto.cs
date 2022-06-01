using System;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    public class EVTEventPhoto
    {
        /// <summary>
        /// Gets or sets the event photo identifier.
        /// </summary>
        /// <value>
        /// The event photo identifier.
        /// </value>
        public long? EventPhotoId { get; set; }
        /// <summary>
        /// Gets or sets the name of the photo.
        /// </summary>
        /// <value>
        /// The name of the photo.
        /// </value>
        public string PhotoName { get; set; }
        /// <summary>
        /// Gets or sets the photo description.
        /// </summary>
        /// <value>
        /// The photo description.
        /// </value>
        public string PhotoDescription { get; set; }
        /// <summary>
        /// Gets or sets the event master identifier.
        /// </summary>
        /// <value>
        /// The event master identifier.
        /// </value>
        public long MasterEventId { get; set; }
        /// <summary>
        /// Gets or sets the photo image.
        /// </summary>
        /// <value>
        /// The photo image.
        /// </value>
        public byte[] PhotoImage { get; set; }
        /// <summary>
        /// Gets or sets the size of the file.
        /// </summary>
        /// <value>
        /// The size of the file.
        /// </value>
        public long FileSize { get; set; }
        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }
        /// <summary>
        /// Gets or sets the type of the MIME.
        /// </summary>
        /// <value>
        /// The type of the MIME.
        /// </value>
        public string MimeType { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="EVTEventPhoto"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { get; set; }
        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public DateTime CreatedDate { get; set; }
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public string CreatedBy { get; set; }
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public DateTime UpdatedDate { get; set; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { get; set; }
    }
}
