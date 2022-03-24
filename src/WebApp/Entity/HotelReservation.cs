using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class HotelStatusHist
    {
        public long PropertyId { get; set; }
        public long HotelStatusId { get; set; }
        public string CheckInCheckOutDate { get; set; }

        public string ReservationId { get; set; }
    }

    public class HotelStatusTransaction
    {
        public long Id { get; set; }

        public long PlayerId { get; set; }

        public DateTime Date { get; set; }

        public bool CheckIn { get; set; }

        public string RoomNumber { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public string ReservationId { get; set; }

    }

    public class HotelStatus
    {
        public long Id { get; set; }

        public long PlayerId { get; set; }

        public string RoomNumber { get; set; }

        public bool CheckInStatus { get; set; }

        public string ReservationId { get; set; }

        public string Company { get; set; }

        public string GroupDesc { get; set; }

        public string RoomType { get; set; }

        public string RateCode { get; set; }

        public decimal Rate { get; set; }

        public long PropertyID { get; set; }

        public string PropertyName { get; set; }

        public DateTime Arrival { get; set; }

        public DateTime? Departure { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int RoomCount { get; set; }

        public int NTS { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

    }

    public class HotelFolio
    {
        public long Id { get; set; }

        public long PlayerId { get; set; }

        public string ReservationId { get; set; }

        public DateTime ChargeDate { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

    }

    public class HotelMessageLog
    {
        public long Id { get; set; }

        public DateTime Date { get; set; }

        public string Fromurl { get; set; }

        public string Message { get; set; }

        public bool Inbound { get; set; }

        public bool Request { get; set; }

        public int WeekNo { get; set; }

    }

    public class HotelFolioWindowType
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

    }

    public class HotelStay
    {
        public long Id { get; set; }

        public long PlayerId { get; set; }

        public string RoomNumber { get; set; }

        public string ReservationId { get; set; }

        public string Company { get; set; }

        public string GroupDesc { get; set; }

        public string RoomType { get; set; }

        public string RateCode { get; set; }

        public decimal Rate { get; set; }

        public long PropertyId { get; set; }

        public string PropertyName { get; set; }

        public DateTime Arrival { get; set; }

        public DateTime? Departure { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int RoomCount { get; set; }

        public int NTS { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

    }

    public class HotelStayTransaction : HotelStay
    {
        public long HotelStayId { get; set; }

        public DateTime CheckInCheckOutTime { get; set; }

        public string CheckIn { get; set; }

        public string LastName { get; set; }

        public string FMName { get; set; }
    }
}
