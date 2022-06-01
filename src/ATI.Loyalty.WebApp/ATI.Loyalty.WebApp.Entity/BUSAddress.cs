using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class Address
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// The id.
        /// </value>
        public long ID { get; set; }
        /// <summary>
        /// Gets or sets the address1.
        /// </summary>
        /// The address1.
        /// </value>
        public string Address1 { get; set; }
        /// <summary>
        /// Gets or sets the address2.
        /// </summary>
        /// The address2.
        /// </value>
        public string Address2 { get; set; }
        /// <summary>
        /// Gets or sets the address3.
        /// </summary>
        /// The address3.
        /// </value>
        public string Address3 { get; set; }
        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// The city.
        /// </value>
        public string City { get; set; }
        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// The state.
        /// </value>
        public string State { get; set; }
        /// <summary>
        /// Gets or sets the countryid.
        /// </summary>
        /// The countryid.
        /// </value>
        public long CountryID { get; set; }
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
        /// <summary>
        /// Gets or sets the zipcode.
        /// </summary>
        /// The zipcode.
        /// </value>
        public string ZipCode { get; set; }
    }
}
