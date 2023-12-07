using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Enums;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class PlayerInfoResponse : BaseResponse
    {
        public long PlayerID { get; set; }

        public string PlayerFullName
        {
            get { return string.Format("{0} {1}", FirstName, LastName); }
        }

        public string UniversalPlayerID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime BirthDate { get; set; }

        public string PlayerTierName { get; set; }

        public long PlayerTierID { get; set; }

        public decimal TodaysPoints { get; set; }

        public bool FreeEntry { get; set; }

        public int EntriesPerDay { get; set; }

        public int EntriesRedeemed { get; set; }

        public long BucketBalance { get; set; }

        public long EntryPrice { get; set; }

        public bool IsExcluded { get; set; }

        public string ExclusionDescription { get; set; }

        public int ExclusionType { get; set; }

        public bool IsAllowOverride { get; set; }

        public int PointsEarnedInLastNTrips { get; set; }

        public int NTrips { get; set; }

        public string LastTripDate { get; set; }

        public int TotalTripsWithoutPlay { get; set; }

        public List<PlayerTrip> Trips { get; set; }

        public List<PlayerTrip> NonPlayTrips { get; set; }

        public string LossMessage { get; set; }

        public string EarnMessage { get; set; }

        public string WarningMessage { get; set; }

        public string DenialReason { get; set; }

        public DenialReasonCode DenialReasonCode { get; set; }

        public string VoidTripCountText { get; set; }

        public int BucketId { get; set; }
        public int BucketViewId { get; set; }
        public string BucketViewDisplayName { get; set; }

        public bool IsPlayerArchive { get; set; }
        public int? GroupMasterID { get; set; }
    }
}
