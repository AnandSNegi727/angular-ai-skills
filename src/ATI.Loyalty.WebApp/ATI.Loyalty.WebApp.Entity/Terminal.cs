using System;

namespace Entity
{
    [Serializable]
    public class Terminal
    {
        public long TerminalID { get; set; }

        public string LoyaltyID { get; set; }

        public string POSTerminalID { get; set; }

        public long PropertyID { get; set; }

        public bool Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public long TerminalGroupID { get; set; }

        public string PropertyName { get; set; }

    }

}
