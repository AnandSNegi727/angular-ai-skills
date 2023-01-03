using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerIdentification
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { get; set; }
        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public char Status { get; set; }
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public long PlayerId { get; set; }
        /// <summary>
        /// Gets or sets the identifier number.
        /// </summary>
        /// <value>
        /// The identifier number.
        /// </value>
        public string IDNumber { get; set; }
        /// <summary>
        /// Gets or sets the expire date.
        /// </summary>
        /// <value>
        /// The expire date.
        /// </value>
        public DateTime ExpireDate { get; set; }
        /// <summary>
        /// Gets or sets the identification type identifier.
        /// </summary>
        /// <value>
        /// The identification type identifier.
        /// </value>
        public long IdentificationTypeId { get; set; }
        /// <summary>
        /// Gets or sets the country code identifier.
        /// </summary>
        /// <value>
        /// The country code identifier.
        /// </value>
        public long CountryCodeId { get; set; }
        /// <summary>
        /// Gets or sets the state code identifier.
        /// </summary>
        /// <value>
        /// The state code identifier.
        /// </value>
        public long StateCodeId { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [identifier verify].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [identifier verify]; otherwise, <c>false</c>.
        /// </value>
        public bool IDVerify { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PlayerIdentification"/> is primary.
        /// </summary>
        /// <value>
        ///   <c>true</c> if primary; otherwise, <c>false</c>.
        /// </value>
        public bool Primary { get; set; }
        /// <summary>
        /// Gets or sets the identifier verify date.
        /// </summary>
        /// <value>
        /// The identifier verify date.
        /// </value>
        public DateTime IDVerifyDate { get; set; }
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public string CreatedBy { get; set; }
        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public DateTime CreatedDate { get; set; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { get; set; }
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public DateTime UpdatedDate { get; set; }
        /// <summary>
        /// Gets or sets the gender.
        /// </summary>
        /// <value>
        /// The gender.
        /// </value>
        public string Gender { get; set; }
        /// <summary>
        /// Gets or sets the nationality identifier.
        /// </summary>
        /// <value>
        /// The nationality identifier.
        /// </value>
        public long NationalityId { get; set; }
        /// <summary>
        /// Gets or sets the identifier image.
        /// </summary>
        /// <value>
        /// The identifier image.
        /// </value>
        public byte[] IDImage { get; set; }
        /// <summary>
        /// Gets or sets the birth day.
        /// </summary>
        /// <value>
        /// The birth day.
        /// </value>
        public DateTime BirthDay { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PlayerIdentification"/> is bad.
        /// </summary>
        /// <value>
        ///   <c>true</c> if bad; otherwise, <c>false</c>.
        /// </value>
        public bool Bad { get; set; }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyId { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is SSN.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is SSN; otherwise, <c>false</c>.
        /// </value>
        public bool IsSSN { get; set; }
        /// <summary>
        /// Gets or sets the source property identifier.
        /// </summary>
        /// <value>
        /// The source property identifier.
        /// </value>
        public long? sourcePropertyID { get; set; }
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public string userId { get; set; }
        /// <summary>
        /// Gets or sets the authorizer identifier.
        /// </summary>
        /// <value>
        /// The authorizer identifier.
        /// </value>
        public string authorizerID { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [non us citizen].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [non us citizen]; otherwise, <c>false</c>.
        /// </value>
        public bool NonUSCitizen { get; set; }
    }
}
