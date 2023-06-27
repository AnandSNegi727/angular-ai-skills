using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// Tour
    /// </summary>
    public class Tour
    {

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { get; set; }

        /// <summary>
        /// Gets or sets the name of the agreement.
        /// </summary>
        /// <value>
        /// The name of the agreement.
        /// </value>
        public string AgreementName { get; set; }

        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName { get; set; }

        /// <summary>
        /// Gets or sets the name of the operator.
        /// </summary>
        /// <value>
        /// The name of the operator.
        /// </value>
        public string OperatorName { get; set; }

        /// <summary>
        /// Gets or sets the operator address.
        /// </summary>
        /// <value>
        /// The operator address.
        /// </value>
        public string OperatorAddress { get; set; }

        /// <summary>
        /// Gets or sets the operator contact.
        /// </summary>
        /// <value>
        /// The operator contact.
        /// </value>
        public string OperatorContact { get; set; }

        /// <summary>
        /// Gets or sets the name of the carrier.
        /// </summary>
        /// <value>
        /// The name of the carrier.
        /// </value>
        public string CarrierName { get; set; }

        /// <summary>
        /// Gets or sets the carrier contact.
        /// </summary>
        /// <value>
        /// The carrier contact.
        /// </value>
        public string CarrierContact { get; set; }

        /// <summary>
        /// Gets or sets the carrier address.
        /// </summary>
        /// <value>
        /// The carrier address.
        /// </value>
        public string CarrierAddress { get; set; }

        /// <summary>
        /// Gets or sets the city of origin.
        /// </summary>
        /// <value>
        /// The city of origin.
        /// </value>
        public string CityOfOrigin { get; set; }

        /// <summary>
        /// Gets or sets the type of the operator.
        /// </summary>
        /// <value>
        /// The type of the operator.
        /// </value>
        public string OperatorType { get; set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        public string ScheduleType { get; set; }

        /// <summary>
        /// Gets or sets the confirmation number.
        /// </summary>
        /// <value>
        /// The confirmation number.
        /// </value>
        public long ConfirmationNumber { get; set; }

        /// <summary>
        /// Gets or sets the passengers enrolled.
        /// </summary>
        /// <value>
        /// The passengers enrolled.
        /// </value>
        public int PassengersEnrolled { get; set; }

        /// <summary>
        /// Gets or sets the maximum passengers.
        /// </summary>
        /// <value>
        /// The maximum passengers.
        /// </value>
        public int MaxPassengers { get; set; }

        /// <summary>
        /// Gets or sets the name of the schedule.
        /// </summary>
        /// <value>
        /// The name of the schedule.
        /// </value>
        public string ScheduleName { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the tour arrival.
        /// </summary>
        /// <value>
        /// The tour arrival.
        /// </value>
        public TimeSpan TourArrival { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the tour depart.
        /// </summary>
        /// <value>
        /// The tour depart.
        /// </value>
        public TimeSpan TourDepart { get; set; }

        /// <summary>
        /// Gets or sets the number of nights.
        /// </summary>
        /// <value>
        /// The number of nights.
        /// </value>
        public int NumberOfNights { get; set; }

        /// <summary>
        /// Gets or sets the name of the letter.
        /// </summary>
        /// <value>
        /// The name of the letter.
        /// </value>
        public string LetterName { get; set; }

        /// <summary>
        /// Gets or sets the staus.
        /// </summary>
        /// <value>
        /// The staus.
        /// </value>
        public string Status { get; set; }

        public List<Benefit> Benefits { get; set; }

        /// <summary>
        /// Gets the first Offer name.
        /// </summary>
        /// <value>
        /// The first Offer name.
        /// </value>
        public string FirstOfferName { get; set; }

        /// <summary>
        /// Gets or sets the notes.
        /// </summary>
        /// <value>
        /// The notes.
        /// </value>
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets the commission strategy.
        /// </summary>
        /// <value>
        /// The commission strategy.
        /// </value>
        public string CommissionStrategy { get; set; }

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
        /// Gets or sets the tour identifier.
        /// </summary>
        /// <value>
        /// The tour identifier.
        /// </value>
        public long TourID { get; set; }

        /// <summary>
        /// Gets or sets the tour player details list.
        /// </summary>
        /// <value>
        /// The tour player details list.
        /// </value>
        public List<TourPlayerDetails> TourPlayerDetailsList { get; set; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        /// <value>
        /// The amount.
        /// </value>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the agreement identifier.
        /// </summary>
        /// <value>
        /// The agreement identifier.
        /// </value>
        public long AgreementID { get; set; }

        /// <summary>
        /// Gets or sets the agreement schedule identifier.
        /// </summary>
        /// <value>
        /// The agreement schedule identifier.
        /// </value>
        public long AgreementScheduleID { get; set; }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyID { get; set; }

        /// <summary>
        /// Gets or sets the manifest identifier.
        /// </summary>
        /// <value>
        /// The manifest identifier.
        /// </value>
        public long ManifestID { get; set; }

        public Decimal Meals { get; set; }

        public Decimal AdCoOp { get; set; }

        public Decimal OtherDebt { get; set; }

        public bool TourScheduleStatus { get; set; }     
    }

    public class Benefit
    {
        public long BenefitId { get; set; }
        public char BenefitType { get; set; }
        public string BenefitName { get; set; }
        public int BucketViewID { get; set; }
    }
}
