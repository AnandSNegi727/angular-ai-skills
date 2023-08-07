using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class PlayerAddress
    {
        public long ID { get; set; }
        public string Source { get; set; }
        public char Status { get; set; }
        public long PlayerId { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string AddressType { get; set; }
        public string City { get; set; }
        public long? StateCodeID { get; set; }
        public string StateCode { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string CountryCode { get; set; }
        public string ZipPlusFour { get; set; }
        public long AddressTypeID { get; set; }
        public long CountryCodeID { get; set; }
        public string Country { get; set; }
        public bool Primary { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public long? MunicipalityId { get; set; }
        public long? CityId { get; set; }
        public long? BarnagayId { get; set; }
        public bool? GlobalPrefrence { get; set; }
        public bool Bad { get; set; }
        public bool OptIn { get; set; }

        public bool? Preferred { get; set; }
        public bool IsTempAddress { get; set; }
        public DateTime? TempAddressStartDateTime { get; set; }
        public DateTime? TempAddressEndDateTime { get; set; }
        public long PropertyId { get; set; }
        public long? sourcePropertyID { get; set; }
        public string userId { get; set; }
        public string authorizerID { get; set; }       
        public string ReferenceNumber { get; set; }
        public byte ContactVerificationStatusId { get; set; }
    }
}
