using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class CampaignEmailTemplate
    {
        public int TemplateId { get; set; }
        public string MailTemplate { get; set; }
        public string TemplateType { get; set; }
        public List<CampaignEmailToken> Tokens { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
    }

    public enum EmailTemplateType
    {
        PreApproval=1,
        PostApproval=2
    }
}
