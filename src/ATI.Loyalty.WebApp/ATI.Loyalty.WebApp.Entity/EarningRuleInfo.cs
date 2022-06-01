using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp.Entity
{
    public class EarningRuleInfo
    {
        public long EarningRuleID
        {
            get;
            set;
        }
        public string EarningRuleName
        {
            get;
            set;
        }
        public bool Active
        {
            get;
            set;
        }
        public long BucketID
        {
            get;
            set;
        }
        public DateTime CreatedDate
        {
            get;
            set;
        }
        public string CreatedBy
        {
            get;
            set;
        }
        public DateTime UpdatedDate
        {
            get;
            set;
        }
        public string UpdatedBy
        {
            get;
            set;
        }
        public string EarningRuleDesc
        {
            get;
            set;
        }
        public DateTime EarningRuleStartDate
        {
            get;
            set;
        }
        public string EarningRuleStartTime
        {
            get;
            set;
        }
        public DateTime EarningRuleEndDate
        {
            get;
            set;
        }
        public string EarningRuleEndTime
        {
            get;
            set;
        }
        public long EarningBasisID
        {
            get;
            set;
        }
        public decimal EarningBasisValue
        {
            get;
            set;
        }
        public string EarningBasisName
        {
            get;
            set;
        }
        public decimal EarningRate
        {
            get;
            set;
        }
        public int SortOrder
        {
            get;
            set;

        }
        public bool Combinable
        {
            get;
            set;
        }
        public List<EarningRulePropertyInfo> EarningRulePropertyInfo
        {
            get;
            set;
        }
        public List<PopupManagerInfo> EarningRuleRateTypeInfo
        {
            get;
            set;
        }
        public List<PopupManagerInfo> EarningRuleGameTypeInfo
        {
            get;
            set;
        }
    }
}
