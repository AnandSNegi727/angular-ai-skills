using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class PlayerSearchDetails
    {

        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>
        /// The universal player identifier.
        /// </value>
        public string UniversalPlayerID { get; set; }
        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>
        /// The first name.
        /// </value>
        public string FirstName { get; set; }
        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        public string LastName { get; set; }
        /// <summary>
        /// Gets or sets the dob.
        /// </summary>
        /// <value>
        /// The dob.
        /// </value>
        public DateTime? BirthDate { get; set; }
        /// <summary>
        /// Gets or sets the Address1.
        /// </summary>
        /// <value>
        /// The Address1.
        /// </value>
        public string Address1 { get; set; }
        /// <summary>
        /// Gets or sets the Address2.
        /// </summary>
        /// <value>
        /// The Address2.
        /// </value>
        public string Address2 { get; set; }
        /// <summary>
        /// Gets or sets the City.
        /// </summary>
        /// <value>
        /// The city.
        /// </value>
        public string City { get; set; }
        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the name of the tier.
        /// </summary>
        /// <value>
        /// The name of the tier.
        /// </value>
        public string TierName { get; set; }

        public string MiddleInitial { get; set; }

        public string StateCode { get; set; }

        public string Property { get; set; }

        public string Address
        {
            get
            {
                return string.Format("{0} {1}", Address1, Address2);
            }
        }
    }
}
