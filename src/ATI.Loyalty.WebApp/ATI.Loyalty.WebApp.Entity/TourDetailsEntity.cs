using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class TourDetailsEntity
    {
        public long ID { get; set; }
        /// <summary> 
        /// Gets or sets the agreement identifier. 
        /// </summary> 
        /// <value> 
        /// The agreement identifier. 
        /// </value> 

        public string StartDate { get; set; }
        /// <summary> 
        /// Gets or sets the end date. 
        /// </summary> 
        /// <value> 
        /// The end date. 
        /// </value> 
        public string EndDate { get; set; }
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
        public long Confirm { get; set; }
        public string Carrier { get; set; }
        /// <summary> 
        /// Gets or sets the notes. 
        /// </summary> 
        /// <value> 
        /// The notes. 
        /// </value> 
        public string Operator { get; set; }
        /// <summary> 
        /// Gets or sets the confirm. 
        /// </summary> 
        /// <value> 
        /// The confirm. 
        /// </value> 
       
        /// <summary> 
        /// Gets or sets the manifest. 
        /// </summary> 
        /// <value> 
        /// The manifest. 
        /// </value> 
        public string Manifest { get; set; }
        /// <summary> 
        /// Gets or sets the offer. 
        /// </summary> 
        /// <value> 
        /// The offer. 
        /// </value> 
        public string Status { get; set; }
        /// <summary> 
        /// Gets or sets the letter template identifier. 
        /// </summary> 
        /// <value> 
        /// The letter template identifier. 
        /// </value> 
       
    }
}
