using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class ExchangeRateOfferDetails
    {
        public long ExchangeRateOfferID { get; set; }
        public string ExchangeName { get; set; }
        public string ExchangeCode { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }       
        public decimal ExchangeRate { get; set; }        
        public decimal FromAmount { get; set; }
        public decimal ToAmount { get; set; }
        public bool Active { get; set; }
        public long FromBucket { get; set; }
        public long ToBucket { get; set; }
        public int Priority { get; set; }
        public string PropCode { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }


        public List<Property> Properties { get; set; }
    }

    public class ExchangeRateOfferBlackOut
    {
        public string BlackOutName { get; set; }
        public string BlackOutType { get; set; }
        public bool Active { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? MondayStart { set; get; }
        public DateTime? MondayEnd { set; get; }
        public DateTime? TuesdayStart { set; get; }
        public DateTime? TuesdayEnd { set; get; }
        public DateTime? WednesdayStart { set; get; }
        public DateTime? WednesdayEnd { set; get; }
        public DateTime? ThursdayStart { set; get; }
        public DateTime? ThursdayEnd { set; get; }
        public DateTime? FridayStart { set; get; }
        public DateTime? FridayEnd { set; get; }
        public DateTime? SaturdayStart { set; get; }
        public DateTime? SaturdayEnd { set; get; }
        public DateTime? SundayStart { set; get; }
        public DateTime? SundayEnd { set; get; }
        public bool? MondayEnabled { set; get; }
        public bool? TuesdayEnabled { set; get; }
        public bool? WednesdayEnabled { set; get; }
        public bool? ThursdayEnabled { set; get; }
        public bool? FridayEnabled { set; get; }
        public bool? SaturdayEnabled { set; get; }
        public bool? SundayEnabled { set; get; }
        public bool? MondayAllday { set; get; }
        public bool? TuesdayAllDay { set; get; }
        public bool? WednesdayAllDay { set; get; }
        public bool? ThursdayAllDay { set; get; }
        public bool? FridayAllDay { set; get; }
        public bool? SaturdayAllDay { set; get; }
        public bool? SundayAllDay { set; get; }
        public long ExchangeRateOfferID { get; set; }
        public string UserID { get; set; }
        public long  BlackOutID { get; set; }
        public string FilterActive { get; set; }
    }
}
