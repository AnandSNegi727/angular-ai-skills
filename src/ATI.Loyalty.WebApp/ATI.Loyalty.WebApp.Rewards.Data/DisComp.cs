using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data
{
    public class ADTLevel
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Desc { set; get; }
        public decimal MinValue { set; get; }
        public decimal MaxValue { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class CompBasis
    {
        public long ID { set; get; }
        public string Code { set; get; }
        public string Desc { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class CompMethod
    {
        public long ID { set; get; }
        public string Code { set; get; }
        public string Desc { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class CompParameter
    {
        public long ID { set; get; }
        public long PropertyID { set; get; }
        public long CompBasisID { set; get; }
        public long CompMethodID { set; get; }
        public long TimePeriodID { set; get; }
        public int ConsiderQty { set; get; }
        public int BasisQty { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class CompMatrix
    {
        public long CompMatrixID { set; get; }
        public long RegionID { set; get; }
        public long PropertyID { set; get; }
        public long TierID { set; get; }
        public long ADTLevelID { set; get; }
        public long CompParameterID { set; get; }
        public decimal SlotTheoPCT { set; get; }
        public decimal SlotActPCT { set; get; }
        public decimal TableTheoPCT { set; get; }
        public decimal TableActPCT { set; get; }
        public decimal OtherTheoPCT { set; get; }
        public decimal OtherActPCT { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

}
