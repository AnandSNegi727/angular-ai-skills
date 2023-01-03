using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// Operator
    /// </summary>
    public class Operator
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { get; set; }
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the vendor number.
        /// </summary>
        /// <value>
        /// The vendor number.
        /// </value>
        public string VendorNumber { get; set; }
        /// <summary>
        /// Gets or sets the operator type identifier.
        /// </summary>
        /// <value>
        /// The operator type identifier.
        /// </value>
        public long OperatorTypeID { get; set; }
        /// <summary>
        /// Gets or sets the main address identifier.
        /// </summary>
        /// <value>
        /// The main address identifier.
        /// </value>
        public long MainAddressID { get; set; }
        /// <summary>
        /// Gets or sets the invoice address identifier.
        /// </summary>
        /// <value>
        /// The invoice address identifier.
        /// </value>
        public long InvoiceAddressID { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [invoice address same as main].
        /// </summary>
        /// <value>
        /// <c>true</c> if [invoice address same as main]; otherwise, <c>false</c>.
        /// </value>
        public bool InvoiceAddressSameAsMain { get; set; }
        /// <summary>
        /// Gets or sets the contact name1.
        /// </summary>
        /// <value>
        /// The contact name1.
        /// </value>
        public string ContactName1 { get; set; }
        /// <summary>
        /// Gets or sets the contact name2.
        /// </summary>
        /// <value>
        /// The contact name2.
        /// </value>
        public string ContactName2 { get; set; }
        /// <summary>
        /// Gets or sets the invoice to.
        /// </summary>
        /// <value>
        /// The invoice to.
        /// </value>
        public string InvoiceTo { get; set; }
        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }
        /// <summary>
        /// Gets or sets the primary phone.
        /// </summary>
        /// <value>
        /// The primary phone.
        /// </value>
        public string PrimaryPhone { get; set; }
        /// <summary>
        /// Gets or sets the alt phone.
        /// </summary>
        /// <value>
        /// The alt phone.
        /// </value>
        public string AltPhone { get; set; }
        /// <summary>
        /// Gets or sets the emergency phone.
        /// </summary>
        /// <value>
        /// The emergency phone.
        /// </value>
        public string EmergencyPhone { get; set; }
        /// <summary>
        /// Gets or sets the fax.
        /// </summary>
        /// <value>
        /// The fax.
        /// </value>
        public string Fax { get; set; }
        /// <summary>
        /// Gets or sets the comments.
        /// </summary>
        /// <value>
        /// The comments.
        /// </value>
        public string Comments { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Operator"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { get; set; }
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
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the id of the property.
        /// </summary>
        /// <value>
        /// The id of the property.
        /// </value>
        public string PropertyID { get; set; }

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
        /// Gets or sets the MainAddress1.
        /// </summary>
        /// <value>
        /// The MainAddress1.
        /// </value>
        public string MainAddress1 { get; set; }

        /// <summary>
        /// Gets or sets the MainAddress2.
        /// </summary>
        /// <value>
        /// The MainAddress2.
        /// </value>
        public string MainAddress2 { get; set; }

        /// <summary>
        /// Gets or sets the MainAddress3.
        /// </summary>
        /// <value>
        /// The MainAddress3.
        /// </value>
        public string MainAddress3 { get; set; }


        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// <value>
        /// The city.
        /// </value>
        public string MainCity { get; set; }


        /// <summary>
        /// Gets or sets the state of the main.
        /// </summary>
        /// <value>
        /// The state of the main.
        /// </value>
        public string MainState { get; set; }


        /// <summary>
        /// Gets or sets the main country identifier.
        /// </summary>
        /// <value>
        /// The main country identifier.
        /// </value>
        public long MainCountryID { get; set; }

        /// <summary>
        /// Gets or sets the InvoiceAddress1.
        /// </summary>
        /// <value>
        /// The InvoiceAddress1.
        /// </value>
        public string InvoiceAddress1 { get; set; }

        /// <summary>
        /// Gets or sets the InvoiceAddress2.
        /// </summary>
        /// <value>
        /// The InvoiceAddress2.
        /// </value>
        public string InvoiceAddress2 { get; set; }

        /// <summary>
        /// Gets or sets the InvoiceAddress3.
        /// </summary>
        /// <value>
        /// The InvoiceAddress3.
        /// </value>
        public string InvoiceAddress3 { get; set; }


        /// <summary>
        /// Gets or sets the Invoice city.
        /// </summary>
        /// <value>
        /// The Invoice city.
        /// </value>
        public string InvoiceCity { get; set; }


        /// <summary>
        /// Gets or sets the state of the Invoice.
        /// </summary>
        /// <value>
        /// The state of the Invoice.
        /// </value>
        public string InvoiceState { get; set; }


        /// <summary>
        /// Gets or sets the Invoice country identifier.
        /// </summary>
        /// <value>
        /// The Invoice country identifier.
        /// </value>
        public long InvoiceCountryID { get; set; }

        /// <summary>
        /// Gets or sets the name of the operator.
        /// </summary>
        /// <value>
        /// The name of the operator.
        /// </value>
        public string OperatorName { get; set; }

        public string MainZip { get; set; }

        public string InvoiceZip { get; set; }


        /// <summary>
        /// Gets or sets the tax.
        /// </summary>
        /// <value>
        /// The tax.
        /// </value>
        public decimal Tax { get; set; }
    }
}
