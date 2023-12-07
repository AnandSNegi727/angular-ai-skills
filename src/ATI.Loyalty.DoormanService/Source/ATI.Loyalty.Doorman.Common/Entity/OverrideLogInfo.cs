using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Common.Entity
{
    public class OverrideLogInfo : BaseResponse
    {
        public string IpAddress { get; set; }
        public string Comments { get; set; }
        public string SupervisorLogin { get; set; }
        public string LoginUserName { get; set; }
        public string NewValue { get; set; }
        public string OriginalValue { get; set; }
        public long PlayerId { get; set; }
        public long PropertyId { get; set; }
        public string CreatedBy { get; set; }
        public long TransactionId { get; set; }
        public long ReasonId { get; set; }
        public long PasswordUsed { get; set; }
        public long OverrideTypeId { get; set; }
    }
}
