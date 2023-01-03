using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class Tour
    {
        [DataMember]
        public long ID { get; set; }
        [DataMember]
        public string AgreementName { get; set; }
        [DataMember]
        public string PropertyName { get; set; }
        [DataMember]
        public string OperatorName { get; set; }
        [DataMember]
        public string OperatorAddress { get; set; }
        [DataMember]
        public string OperatorContact { get; set; }
        [DataMember]
        public string CarrierName { get; set; }
        [DataMember]
        public string CarrierContact { get; set; }
        [DataMember]
        public string CarrierAddress { get; set; }
        [DataMember]
        public string CityOfOrigin { get; set; }
        [DataMember]
        public string OperatorType { get; set; }
        [DataMember]
        public string ScheduleType { get; set; }
        [DataMember]
        public long ConfirmationNumber { get; set; }
        [DataMember]
        public int PassengersEnrolled { get; set; }
        [DataMember]
        public int MaxPassengers { get; set; }
        [DataMember]
        public string ScheduleName { get; set; }
        [DataMember]
        public DateTime StartDate { get; set; }
        [DataMember]
        public TimeSpan TourArrival { get; set; }
        [DataMember]
        public DateTime EndDate { get; set; }
        [DataMember]
        public TimeSpan TourDepart { get; set; }
        [DataMember]
        public int NumberOfNights { get; set; }
        [DataMember]
        public string LetterName { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public List<string> OfferName { get; set; }
        [DataMember]
        public string FirstOfferName { get; set; }
        [DataMember]
        public string Notes { get; set; }
        [DataMember]
        public string CommissionStrategy { get; set; }
        [DataMember]
        public long TieredStrategyID { get; set; }
        [DataMember]
        public long LetterTemplateID { get; set; }
        [DataMember]
        public long TourID { get; set; }
        [DataMember]
        public decimal Amount { get; set; }
        [DataMember]
        public long AgreementID { get; set; }
        [DataMember]
        public long AgreementScheduleID { get; set; }
        [DataMember]
        public long PropertyID { get; set; }
        [DataMember]
        public long ManifestID { get; set; }
        [DataMember]
        public Decimal Meals { get; set; }
        [DataMember]
        public Decimal AdCoOp { get; set; }
        [DataMember]
        public Decimal OtherDebt { get; set; }
        [DataMember]
        public bool TourScheduleStatus { get; set; }


    }
}

