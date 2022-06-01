using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class ScheduledTour
    {
        /// <summary> 
        /// Gets or sets the identifier. 
        /// </summary> 
        /// <value> 
        /// The identifier. 
        /// </value> 
        public long ID { get; set; }
        /// <summary> 
        /// Gets or sets the agreement identifier. 
        /// </summary> 
        /// <value> 
        /// The agreement identifier. 
        /// </value> 
        public long AgreementId { get; set; }
        /// <summary> 
        /// Gets or sets the agreement schedule identifier. 
        /// </summary> 
        /// <value> 
        /// The agreement schedule identifier. 
        /// </value> 
        public long AgreementScheduleId { get; set; }
        /// <summary> 
        /// Gets or sets the start date. 
        /// </summary> 
        /// <value> 
        /// The start date. 
        /// </value> 
        public DateTime StartDate { get; set; }
        /// <summary> 
        /// Gets or sets the end date. 
        /// </summary> 
        /// <value> 
        /// The end date. 
        /// </value> 
        public DateTime EndDate { get; set; }
        /// <summary> 
        /// Gets or sets the arrival time. 
        /// </summary> 
        /// <value> 
        /// The arrival time. 
        /// </value> 
        public TimeSpan ArrivalTime { get; set; }
        /// <summary> 
        /// Gets or sets the depart time. 
        /// </summary> 
        /// <value> 
        /// The depart time. 
        /// </value> 
        public TimeSpan DepartTime { get; set; }
        /// <summary> 
        /// Gets or sets the carrier. 
        /// </summary> 
        /// <value> 
        /// The carrier. 
        /// </value> 
        public string Carrier { get; set; }
        /// <summary> 
        /// Gets or sets the notes. 
        /// </summary> 
        /// <value> 
        /// The notes. 
        /// </value> 
        public string Notes { get; set; }
        /// <summary> 
        /// Gets or sets the operator. 
        /// </summary> 
        /// <value> 
        /// The operator. 
        /// </value> 
        public string Operator { get; set; }
        /// <summary> 
        /// Gets or sets the confirm. 
        /// </summary> 
        /// <value> 
        /// The confirm. 
        /// </value> 
        public long Confirm { get; set; }
        /// <summary> 
        /// Gets or sets the manifest. 
        /// </summary> 
        /// <value> 
        /// The manifest. 
        /// </value> 
        public long Manifest { get; set; }
        /// <summary> 
        /// Gets or sets the offer. 
        /// </summary> 
        /// <value> 
        /// The offer. 
        /// </value> 
        public string Offer { get; set; }
        /// <summary> 
        /// Gets or sets the status. 
        /// </summary> 
        /// <value> 
        /// The status. 
        /// </value> 
        public char Status { get; set; }
        /// <summary> 
        /// Gets or sets the letter template identifier. 
        /// </summary> 
        /// <value> 
        /// The letter template identifier. 
        /// </value> 
        public long LetterTemplateID { get; set; }
        /// <summary> 
        /// Gets or sets the commission strategy. 
        /// </summary> 
        /// <value> 
        /// The commission strategy. 
        /// </value> 
        public char CommissionStrategy { get; set; }
        /// <summary> 
        /// Gets or sets the amount. 
        /// </summary> 
        /// <value> 
        /// The amount. 
        /// </value> 
        public decimal Amount { get; set; }
        /// <summary> 
        /// Gets or sets the tiered strategy identifier. 
        /// </summary> 
        /// <value> 
        /// The tiered strategy identifier. 
        /// </value> 
        public long TieredStrategyID { get; set; }
    }
}
