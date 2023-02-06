using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.Comp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{

    public class PlayerFunction
    {
        public string PlayerID { get; set; }
        public OverRideType PlayerFunctionType { get; set; }
        public string FunctionValue1 { get; set; }
        public string FunctionValue2 { get; set; }
        public string FunctionValue3 { get; set; }
        public string FunctionValue4 { get; set; }
        public string FunctionValue5 { get; set; }
        public string FunctionValue6 { get; set; }
        public string FunctionValue7 { get; set; }
        public bool Authorized { get; set; }

        public CompIssueInfo CompIssueInfo { get; set; }

        public bool PerTransactionLimitExhausted { get; set; }
        public bool PerUserLimitExhausted { get; set; }
        public bool PerGuestLimitExhausted { get; set; }
        public bool NegativeLimitExhausted { get; set; }

        public BucketInfo BucketInfo { get; set; }

        public bool IsDeleteRequest { get; set; }
        public bool IsChargelessComp { get; set; }

    }
}
