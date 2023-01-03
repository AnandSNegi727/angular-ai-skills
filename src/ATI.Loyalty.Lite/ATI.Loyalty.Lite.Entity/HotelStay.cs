using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.Lite.Entity
{
    [DataContract]
    public class HotelStay
    {
        /// <summary>
        /// Gets or sets the room number.
        /// </summary>
        /// <value>
        /// The room number.
        /// </value>
        [DataMember]
        public string RoomNumber { get; set; }
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        [DataMember]
        public string PropertyName { get; set; }
        /// <summary>
        /// Gets or sets the type of the room.
        /// </summary>
        /// <value>
        /// The type of the room.
        /// </value>
        [DataMember]
        public string RoomType { get; set; }
        /// <summary>
        /// Gets or sets the adults.
        /// </summary>
        /// <value>
        /// The adults.
        /// </value>
        [DataMember]
        public int Adults { get; set; }
        /// <summary>
        /// Gets or sets the children.
        /// </summary>
        /// <value>
        /// The children.
        /// </value>
        [DataMember]
        public int Children { get; set; }
        /// <summary>
        /// Gets or sets the arrival.
        /// </summary>
        /// <value>
        /// The arrival.
        /// </value>
        [DataMember]
        public DateTime Arrival { get; set; }
        /// <summary>
        /// Gets or sets the departure.
        /// </summary>
        /// <value>
        /// The departure.
        /// </value>
        [DataMember]
        public DateTime Departure { get; set;}
    }
}
