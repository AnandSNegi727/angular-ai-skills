using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Data
{
    public class ReasonObject
    {
        public long ReasonCodeID { set; get; }
        public string Code { set; get; }
        public string Description { set; get; }
        public long AccountID { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }
    public class ReasonHistObject
    {
        public long ReasonCodeID { set; get; }
        public string Code { set; get; }
        public string Description { set; get; }
        public long AccountID { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }
    public class ReasonAccountObject
    {
        public long ReasonAccountID { set; get; }
        public string AccountName { set; get; }
        public string AccountNumber { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }
    public class ReasonAccountHistObject
    {
        public long ReasonAccountHistID { set; get; }
        public string AccountName { set; get; }
        public string AccountNumber { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }
}
