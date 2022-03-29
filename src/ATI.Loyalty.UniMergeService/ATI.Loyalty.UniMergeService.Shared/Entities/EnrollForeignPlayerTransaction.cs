using HA.HALo.Common.Shared.BusinessObjects.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Shared.Entities
{
    /// <summary>
    /// 
    /// </summary>
    public class EnrollForeignPlayerTransaction
    {
        /// <summary>
        /// Gets or sets the univ player identifier.
        /// </summary>
        /// <value>
        /// The univ player identifier.
        /// </value>
        public virtual string UnivPlayerID { get; set; }
        /// <summary>
        /// Gets or sets the property identifier code.
        /// </summary>
        /// <value>
        /// The property identifier code.
        /// </value>
        public virtual string PropertyIDCode { get; set; }
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public virtual long PlayerID { get; set; }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public virtual long PropertyID { get; set; }
        /// <summary>
        /// Gets or sets the type of the transaction.
        /// </summary>
        /// <value>
        /// The type of the transaction.
        /// </value>
        public virtual TransactionType TransactionType { get; set; }
        /// <summary>
        /// Gets or sets the gaming date time.
        /// </summary>
        /// <value>
        /// The gaming date time.
        /// </value>
        public virtual DateTime GamingDateTime { get; set; }
        /// <summary>
        /// Gets or sets the trans date time.
        /// </summary>
        /// <value>
        /// The trans date time.
        /// </value>
        public virtual DateTime TransDateTime { get; set; }
        /// <summary>
        /// Gets or sets the trans station.
        /// </summary>
        /// <value>
        /// The trans station.
        /// </value>
        public virtual string TransStation { get; set; }
        /// <summary>
        /// Gets or sets the enroll source.
        /// </summary>
        /// <value>
        /// The enroll source.
        /// </value>
        public virtual string EnrollSource { get; set; }
        /// <summary>
        /// Gets or sets the reference message identifier.
        /// </summary>
        /// <value>
        /// The reference message identifier.
        /// </value>
        public virtual string ReferenceMessageId { get; set; }
        /// <summary>
        /// Gets or sets the enroll source date.
        /// </summary>
        /// <value>
        /// The enroll source date.
        /// </value>
        public virtual DateTime EnrollSourceDate { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include profile].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include profile]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludeProfile { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include addresses].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include addresses]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludeAddresses { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include phones].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include phones]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludePhones { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include emails].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include emails]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludeEmails { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include idents].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include idents]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludeIdents { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include stops].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include stops]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludeStops { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include relations].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include relations]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludeRelations { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include clubs].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include clubs]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludeClubs { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [include pin].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include pin]; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IncludePin { get; set; }
    }
}
