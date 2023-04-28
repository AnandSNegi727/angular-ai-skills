using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Data
{
    public class LocationObject
    {
        public long PropertyID { set; get; }
        public string PropertyName { set; get; }
        public bool DefaultFlag { set; get; }
    }

    public class DoormanObject
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public decimal NonGamingCompPrice { set; get; }
        public string RevenueCenter { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public long PropertyID { set; get; }
        public bool Active { set; get; }
        public long OutletID { set; get; }
        public string AccessType { get; set; }
    }

    public class DoormanHistObject
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        //public double NonGamingCompPrice { set; get; }
        //public string ReveneCenter { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }

    public class DoormanPatronsRun
    {
        public long ID { set; get; }
        public long DoormanID { set; get; }
        public string ListFile { set; get; }
        public DateTime RunDate { set; get; }
        public string User { set; get; }
    }

    public class DoormanPatrons
    {
        public long ID { set; get; }
        public long DoormanID { set; get; }
        public string UniversalPlayerID { set; get; }
        public long RunID { set; get; }
        public DateTime InvitedDate { set; get; }
        public bool BlackListed { set; get; }
    }

    public class PlayerDoormanPatrons
    {
        public string UniversalPlayerID { get; set; }
        public long RunID { get; set; }
        public bool BlackListed { get; set; }
    }

    public class DoormanAccess
    {
        public long ID { set; get; }
        public bool ListBasedAccess { set; get; }
        public bool FreeEntryWithListAccess { set; get; }
        public string UpdatedBy { set; get; }
        public List<GroupModel> GroupModels { get; set; }
    }
    public class Outlet
    {
        public long OutletID { set; get; }
        public string OutletName { set; get; }
        public bool Active { set; get; }
    }

    public class UC_X_DoormanTierRule
    {
        public long ID { set; get; }
        public long DoormanID { set; get; }
        public long TierID { set; get; }
        public decimal EarnedPoints { set; get; }
        public int EarnedTripsCount { set; get; }
        public decimal LostAmount { set; get; }
        public int LostInDays { set; get; }
        public int DisplayPointsForTrips { set; get; }
        public string UpdatedBy { set; get; }
        public bool Active { set; get; }
    }
    public class UC_X_DoormanOverrideTierRule
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public long DoormanID { set; get; }
        public long TierID { set; get; }
        public DateTime StartTime { set; get; }
        public DateTime EndTime { set; get; }
        public decimal EarnedPoints { set; get; }
        public int EarnedTripsCount { set; get; }
        public decimal LostAmount { set; get; }
        public int LostInDays { set; get; }
        public int DisplayPointsForTrips { set; get; }
        public string UpdatedBy { set; get; }
        public bool Active { set; get; }
        public int CompanionsPerDay { get; set; }
    }

}
