using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class EventTypeDetail
    {
        public long EventTypeID { get; set; }

        public string EventTypeName { get; set; }

        public bool? Active { get; set; }

        public string EventTypeDescription { get; set; }

        public bool IsReservationStartDateTime { get; set; }

        public bool IsReservationEndDateTime { get; set; }

        public bool IsHotelRoomType { get; set; }

        public bool IsTier { get; set; }

        public bool IsInterval { get; set; }

        public string CreatedBy { get; set; }

        public string UpdatedBy { get; set; }
    }
}
