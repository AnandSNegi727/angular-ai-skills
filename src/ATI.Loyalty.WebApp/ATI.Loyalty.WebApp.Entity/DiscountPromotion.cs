using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class DiscountPromotion
    {
        public long DiscountID { get; set; }
        public long DiscountTypeID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public decimal Percentage { get; set; }
        public decimal DailyMaximum { get; set; }
        public long DailyUsage { get; set; }
        public long WeeklyUsage { get; set; }
        public long MaximumUsage { get; set; }
        public bool IsActiveMonday { get; set; }
        public bool IsActiveTuesday { get; set; }
        public bool IsActiveWednesday { get; set; }
        public bool IsActiveThursday { get; set; }
        public bool IsActiveFriday { get; set; }
        public bool IsActiveSaturday { get; set; }
        public bool IsActiveSunday { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public List<Property> AssociatedProperties { get; set; }
        public string Properties { get; set; }
        public string RevenueCentre { get; set; }
        public List<string> DiscountCriteria { get; set; }
        public List<DiscountCriteriaInfo> DiscountCriteriaValues { get; set; }
    }
    public class DiscountCriteriaInfo
    {
        public long CriteriaID { get; set; }
        public string CriteriaValue { get; set; }
        public string CriteriaType { get; set; }
        public int? GroupBenifitTypeID { get; set; }
    }
}

