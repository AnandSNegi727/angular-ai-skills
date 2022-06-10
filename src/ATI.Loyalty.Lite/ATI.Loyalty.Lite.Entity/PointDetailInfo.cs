using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class PointDetailInfo
    {
        /// <summary>
        /// Gets or sets the point detail identifier.
        /// </summary>
        /// <value>
        /// The point detail identifier.
        /// </value>
        public long TransactionID
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        /// <value>
        /// The transaction date.
        /// </value>
        public DateTime TransactionDate
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the property desc.
        /// </summary>
        /// <value>
        /// The property desc.
        /// </value>
        public string Property
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyID
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the outlet desc.
        /// </summary>
        /// <value>
        /// The outlet desc.
        /// </value>
        public string Outlet
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the point amount.
        /// </summary>
        /// <value>
        /// The point amount.
        /// </value>
        public decimal Amount
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the dollar value.
        /// </summary>
        /// <value>
        /// The dollar value.
        /// </value>
        public string DollarValue
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        public string Type
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PointDetailInfo" /> is voidable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if voidable; otherwise, <c>false</c>.
        /// </value>
        public bool Voidable
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is dollar value applicable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is dollar value applicable; otherwise, <c>false</c>.
        /// </value>
        public bool IsDollarValueApplicable
        {
            get;
            set;
        }
    }
}
