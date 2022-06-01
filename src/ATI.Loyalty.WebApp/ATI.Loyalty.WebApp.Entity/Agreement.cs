using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class Agreement
    {
        #region Public Properties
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
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the operator identifier.
        /// </summary>
        /// <value>
        /// The operator identifier.
        /// </value>
        public long OperatorID { get; set; }

        /// <summary>
        /// Gets or sets the carrier identifier.
        /// </summary>
        /// <value>
        /// The carrier identifier.
        /// </value>
        public long CarrierID { get; set; }

        /// <summary>
        /// Gets or sets the invoice to.
        /// </summary>
        /// <value>
        /// The invoice to.
        /// </value>
        public char InvoiceTo { get; set; }

        /// <summary>
        /// Gets or sets the tour cost.
        /// </summary>
        /// <value>
        /// The tour cost.
        /// </value>
        public Decimal TourCost { get; set; }

        /// <summary>
        /// Gets or sets the city of origin.
        /// </summary>
        /// <value>
        /// The city of origin.
        /// </value>
        public string CityOfOrigin { get; set; }

        /// <summary>
        /// Gets or sets the benefits description.
        /// </summary>
        /// <value>
        /// The benefits description.
        /// </value>
        public string BenefitsDescription { get; set; }

        /// <summary>
        /// Gets or sets the maximum passengers.
        /// </summary>
        /// <value>
        /// The maximum passengers.
        /// </value>
        public int MaxPassengers { get; set; }

        /// <summary>
        /// Gets or sets the commision strategy.
        /// </summary>
        /// <value>
        /// The commision strategy.
        /// </value>
        public char CommisionStrategy { get; set; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        public Decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the tiered strategy identifier.
        /// </summary>
        /// <value>
        /// The tiered strategy identifier.
        /// </value>
        public long TieredStrategyID { get; set; }

        /// <summary>
        /// Gets or sets the letter template identifier.
        /// </summary>
        /// <value>
        /// The letter template identifier.
        /// </value>
        public long LetterTemplateID { get; set; }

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
        /// Gets or sets the number of charters.
        /// </summary>
        /// <value>
        /// The number of charters.
        /// </value>
        public int NumberOfCharters { get; set; }

        /// <summary>
        /// Gets or sets the destination.
        /// </summary>
        /// <value>
        /// The destination.
        /// </value>
        public long Destination { get; set; }

        /// <summary>
        /// Gets or sets the value for Meals
        /// </summary>
        /// <value>
        /// The value for Meals
        /// </value>
        public decimal Meals { get; set; }

        /// <summary>
        /// Gets or sets the value for Ad Co-op
        /// </summary>
        /// <value>
        /// The value for Ad Co-op
        /// </value>
        public decimal AdCoOp { get; set; }

        /// <summary>
        /// Gets or sets the value for Other Debt
        /// </summary>
        /// <value>
        /// The value for Other Debt
        /// </value>
        public decimal OtherDebt { get; set; }

        public bool Active { get; set; }
        #endregion
    }
}
