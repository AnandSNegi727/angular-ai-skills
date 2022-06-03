using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data
{
    public class TheoWinRange
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public decimal FromValue { set; get; }
        public decimal ToValue { set; get; }
        public bool AndGreater { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
    public class BaseReinvestment
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public DateTime FromDate { set; get; }
        public DateTime ToDate { set; get; }
        public long PropertyID { set; get; }
        public long RatingTypeID { set; get; }
        public long AccrualBucketID { set; get; } 
        public long AccrualBasisTypeID { set; get; }
        public int Trips { set; get; }
        public int Months { set; get; }
        public bool Active { set; get; }
        public List<BaseReinvestmentGameCode> BaseReinvestmentPropertyList { set; get; }
    }
    public class BaseReinvestmentGameCode
    {
        public long ID { set; get; }
        public string GameCode { set; get; }
    }
    public class BaseReinvestmentMatrix
    {
        public long ID { set; get; }
        public long BaseReinvestmentID { set; get; }
        public long TheoWinRangeID { set; get; }
        public long TierID { set; get; }
        public decimal ReinvestmentValue { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public string RowName { set; get; }
        public string ColName { set; get; }
    }
    public enum AccrualBasisType
    {
        TheoWinRange = 1
    }
}
