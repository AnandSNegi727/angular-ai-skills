using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class CorporateRewardInfo
    {
        public long CorporateRewardID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Contact { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
        public bool Active { get; set; }
        public string UserName { get; set; }
        public string WorkStation { get; set; }
        public decimal Amount { get; set; }
        public long AdjustmentPropertyID { get; set; }
        public List<Property> AssociatedProperties { get; set; }
        public List<PlayerInfo> AssociatedPlayers { get; set; }
    }
}
