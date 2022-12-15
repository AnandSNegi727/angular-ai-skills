using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ati.Buckets.Models.Enums;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class AdjustmentRequest
    {
        public long PlayerId { get; set; }
        public int BucketId { get; set; }
        public int BucketViewId { get; set; }
        public decimal? Balance { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public string Domain { get; set; }
        public TransactionInitiatorsEnum TransactionInitiatorId { get; set; }
        public TransactionTypesEnum TransactionTypeId { get; set; } 
        public InterfacesEnum InterfaceId { get; set; }
       

    }
}
