using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class CampaignEmailsNotification
    {        
        public long? ID { get; set; }
        public long? CampaignID { get; set; }
        public long? CampaignNotificationEmailID { get; set; }
        public bool IssendNotification { get; set; }
        public string PreApprovalMessage { get; set; }
        public string PostApprovalMessage { get; set; }
        public bool? Active { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }

}
