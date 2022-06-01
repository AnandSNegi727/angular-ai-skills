using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// Carrier
    /// </summary>
    public class Carrier
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID {get; set;}
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name {get; set;}

        /// <summary>
        /// Gets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName
        {
            get
            {
                return string.Format("{0} {1}", ContactName1, ContactName2);
            }
        }

        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the main address identifier.
        /// </summary>
        /// <value>
        /// The main address identifier.
        /// </value>
        public long MainAddressID {get; set;}
        /// <summary>
        /// Gets or sets the main address1.
        /// </summary>
        /// <value>
        /// The main address1.
        /// </value>
        public string  MainAddress1 {get; set;}
        /// <summary>
        /// Gets or sets the main address2.
        /// </summary>
        /// <value>
        /// The main address2.
        /// </value>
        public string MainAddress2 {get; set;}
        /// <summary>
        /// Gets or sets the main address3.
        /// </summary>
        /// <value>
        /// The main address3.
        /// </value>
        public string MainAddress3 {get; set;}
        /// <summary>
        /// Gets or sets the main city.
        /// </summary>
        /// <value>
        /// The main city.
        /// </value>
        public string MainCity {get; set;}
        /// <summary>
        /// Gets or sets the main country identifier.
        /// </summary>
        /// <value>
        /// The main country identifier.
        /// </value>
        public long MainCountryID {get; set;}
        /// <summary>
        /// Gets or sets the state of the main.
        /// </summary>
        /// <value>
        /// The state of the main.
        /// </value>
        public string MainState {get; set;}
        /// <summary>
        /// Gets or sets the invoice address identifier.
        /// </summary>
        /// <value>
        /// The invoice address identifier.
        /// </value>
        public long InvoiceAddressID {get; set;}
        /// <summary>
        /// Gets or sets the invoice address1.
        /// </summary>
        /// <value>
        /// The invoice address1.
        /// </value>
        public string  InvoiceAddress1 {get; set;}
        /// <summary>
        /// Gets or sets the invoice address2.
        /// </summary>
        /// <value>
        /// The invoice address2.
        /// </value>
        public string InvoiceAddress2 {get; set;}
        /// <summary>
        /// Gets or sets the invoice address3.
        /// </summary>
        /// <value>
        /// The invoice address3.
        /// </value>
        public string InvoiceAddress3 {get; set;}
        /// <summary>
        /// Gets or sets the invoice city.
        /// </summary>
        /// <value>
        /// The invoice city.
        /// </value>
        public string InvoiceCity {get; set;}
        /// <summary>
        /// Gets or sets the invoice country identifier.
        /// </summary>
        /// <value>
        /// The invoice country identifier.
        /// </value>
        public long InvoiceCountryID {get; set;}
        /// <summary>
        /// Gets or sets the state of the invoice.
        /// </summary>
        /// <value>
        /// The state of the invoice.
        /// </value>
        public string InvoiceState {get; set;}
        /// <summary>
        /// Gets or sets a value indicating whether [invoice address same as main].
        /// </summary>
        /// <value>
        /// <c>true</c> if [invoice address same as main]; otherwise, <c>false</c>.
        /// </value>
        public bool InvoiceAddressSameAsMain {get; set;}
        /// <summary>
        /// Gets or sets the contact name1.
        /// </summary>
        /// <value>
        /// The contact name1.
        /// </value>
        public string ContactName1 {get; set;}
        /// <summary>
        /// Gets or sets the contact name2.
        /// </summary>
        /// <value>
        /// The contact name2.
        /// </value>
        public string ContactName2 {get; set;}
        /// <summary>
        /// Gets or sets the invoice to.
        /// </summary>
        /// <value>
        /// The invoice to.
        /// </value>
        public string InvoiceTo {get; set;}
        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress {get; set;}
        /// <summary>
        /// Gets or sets the primary phone.
        /// </summary>
        /// <value>
        /// The primary phone.
        /// </value>
        public string PrimaryPhone {get; set;}
        /// <summary>
        /// Gets or sets the alt phone.
        /// </summary>
        /// <value>
        /// The alt phone.
        /// </value>
        public string AltPhone {get; set;}
        /// <summary>
        /// Gets or sets the emergency phone.
        /// </summary>
        /// <value>
        /// The emergency phone.
        /// </value>
        public string EmergencyPhone {get; set;}
        /// <summary>
        /// Gets or sets the fax.
        /// </summary>
        /// <value>
        /// The fax.
        /// </value>
        public string Fax {get; set;}
        /// <summary>
        /// Gets or sets the comments.
        /// </summary>
        /// <value>
        /// The comments.
        /// </value>
        public string Comments {get; set;}
        /// <summary>
        /// Gets or sets the license number.
        /// </summary>
        /// <value>
        /// The license number.
        /// </value>
        public string LicenseNumber {get; set;}
        /// <summary>
        /// Gets or sets the insurance number.
        /// </summary>
        /// <value>
        /// The insurance number.
        /// </value>
        public string InsuranceNumber {get; set;}
        /// <summary>
        /// Gets or sets the insurance expiration.
        /// </summary>
        /// <value>
        /// The insurance expiration.
        /// </value>
        public Nullable<DateTime> InsuranceExpiration {get; set;}
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Carrier"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active {get; set;}
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public string CreatedBy {get; set;}
        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>
        /// The created date.
        /// </value>
        public DateTime CreatedDate {get; set;}
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy {get; set;}
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>
        /// The updated date.
        /// </value>
        public DateTime UpdatedDate {get; set;}

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public string PropertyID { get; set; }

        public string ZipCode { get; set; }

        public string InvoiceZip { get; set; }
    }
}
