using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class EnrollmentTypeCriteria
    {
        /// <summary>
        /// Gets or sets the enrollment type criteria identifier.
        /// </summary>
        /// <value>
        /// The enrollment type criteria identifier.
        /// </value>
        public long EnrollmentTypeCriteriaID { get; set; }

        /// <summary>
        /// Gets or sets the enrollment type data.
        /// </summary>
        /// <value>
        /// The enrollment type data.
        /// </value>
        public EnrollmentType EnrollmentTypeData { get; set; }

        /// <summary>
        /// Gets or sets the account type data.
        /// </summary>
        /// <value>
        /// The account type data.
        /// </value>
        public List<AccountType> AccountTypeData { get; set; } = new List<AccountType>();

        /// <summary>
        /// Gets or sets the enrollment type field list.
        /// </summary>
        /// <value>
        /// The enrollment type field list.
        /// </value>
        public List<EnrollmentTypeField> EnrollmentTypeFieldList { get; set; }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        public string User { get; set; }

    }
}
