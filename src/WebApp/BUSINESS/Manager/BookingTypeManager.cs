using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BUSINESS.DAL;
using Entity;

namespace BUSINESS.Manager
{
    public class BookingTypeManager
    {
        public long InsertBookingType(BcoBookingTypeInfo objEntity)
        {
           return BookingTypeDAL.InsertBcoBookingType( objEntity);
        }

        public long UpdateBookingType(BcoBookingTypeInfo objEntity)
        {
            return BookingTypeDAL.UpdateBcoBookingType(objEntity);
        }

        public List<BcoBookingTypeInfo> GetBookingType(BcoBookingTypeInfo objEntity)
        {
            return BookingTypeDAL.GetBcoBookingType(objEntity);
        }

      
    }
}
