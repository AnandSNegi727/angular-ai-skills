using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class PlayerIdentification
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// Source
        /// </summary>
        public string Source { get; set; }
        /// <summary>
        /// Status
        /// </summary>
        public char Status { get; set; }
        /// <summary>
        /// PlayerId
        /// </summary>
        public long PlayerId { get; set; }
        /// <summary>
        /// IDNumber
        /// </summary>
        public string IDNumber { get; set; }
        /// <summary>
        /// ExpireDate
        /// </summary>
        public DateTime ExpireDate { get; set; }
        /// <summary>
        /// IdentificationTypeId
        /// </summary>
        public long IdentificationTypeId { get; set; }
        /// <summary>
        /// CountryCodeId
        /// </summary>
        public long CountryCodeId { get; set; }
        /// <summary>
        /// StateCodeId
        /// </summary>
        public long StateCodeId { get; set; }
        /// <summary>
        /// IDVerify
        /// </summary>
        public bool IDVerify { get; set; }
        /// <summary>
        /// Primary
        /// </summary>
        public bool Primary { get; set; }
        /// <summary>
        /// IDVerifyDate
        /// </summary>
        public DateTime IDVerifyDate { get; set; }
        /// <summary>
        /// CreatedBy
        /// </summary>
        public string CreatedBy { get; set; }
        /// <summary>
        /// CreatedDate
        /// </summary>
        public DateTime CreatedDate { get; set; }
        /// <summary>
        /// UpdatedBy
        /// </summary>
        public string UpdatedBy { get; set; }
        /// <summary>
        /// UpdatedDate
        /// </summary>
        public DateTime UpdatedDate { get; set; }
        /// <summary>
        /// Gender
        /// </summary>
        public string Gender { get; set; }
        /// <summary>
        /// NationalityId
        /// </summary>
        public long NationalityId { get; set; }
        /// <summary>
        /// IDImage
        /// </summary>
        public byte[] IDImage { get; set; }
        /// <summary>
        /// BirthDay
        /// </summary>
        public DateTime BirthDay { get; set; }
        /// <summary>
        /// Bad
        /// </summary>
        public bool Bad { get; set; }
        /// <summary>
        /// PropertyId
        /// </summary>
        public long PropertyId { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public string UserID { get; set; }
        /// <summary>
        /// AuthorizerID
        /// </summary>
        public string AuthorizerID { get; set; }
        /// <summary>
        /// TransactionDate
        /// </summary>
        public DateTime? TransactionDate { get; set; }
        /// <summary>
        /// NonUSCitizen
        /// </summary>
        public bool NonUSCitizen { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is SSN.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is SSN; otherwise, <c>false</c>.
        /// </value>
        public bool IsSSN { get; set; }
    }
}
