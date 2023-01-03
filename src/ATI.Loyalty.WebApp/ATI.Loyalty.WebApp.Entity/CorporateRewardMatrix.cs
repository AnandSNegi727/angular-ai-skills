using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{   
    public class CorpRewardMatrix
    {
        public long ID { get; set; }
        public long CorporateRewardID { get; set; }
        public long RatingTypeID { get; set; }
        public string RewardMatrixName { get; set; }
        public string RatingTypeName { get; set; }
        public long RatingEarningSourceId { get; set; }
        public long Factor { get; set; }
        public long Basis { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
   
    public class CorpRewardEarningSource
    {
        public long ID { get; set; }        
        public long RatingTypeID { get; set; }
        public string RatingSource { get; set; }       
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
