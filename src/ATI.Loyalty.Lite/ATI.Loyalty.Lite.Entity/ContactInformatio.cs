using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class ContactInformatio
    {
        public List<PlayerAddress> LstPlayerAddresses { get; set; }
        public List<PlayerEmail> LstPlayerEmail { get; set; }
        public List<PlayerPhone> LstPlayerPhone { get; set; }
        public List<ContactSocial> LstContactSocial { get; set; }
        public List<ContactSMS> LstContactSMS { get; set; }
        public PlayerContactFlagInfo playerContactFlagInfo { get; set; }
    }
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
        public string Country { get; set; }
        public string ZipPlusFour { get; set; }
        public long AddressTypeID { get; set; }
        public long CountryCodeID { get; set; }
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
        public bool OptIn { get; set; }
        public bool BadAddress { get; set; }
        public bool Preferred { get; set; }

        public bool IsTempAddress { get; set; }
        public DateTime? TempAddressStartDateTime { get; set; }
        public DateTime? TempAddressEndDateTime { get; set; }
        public long PropertyId { get; set; }
        public string UserID { get; set; }
        public string AuthorizerID { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string ControlName { get; set; }
        public byte ContactVerificationStatusID { get; set; }
    }
    public class PlayerEmail : IPlayerContact
    {
        public long ID { get; set; }
        public string Source { get; set; }
        public char Status { get; set; }
        public long PlayerId { get; set; }
        public string EmailAddress { get; set; }
        public string EmailTypeDesc { get; set; }
        public long EmailTypeID { get; set; }
        public bool Primary { get; set; }
        public bool Active { get; set; }
        public bool ExcludeEmail { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool? GlobalPrefrence { get; set; }
        public bool OptIn { get; set; }
        public bool BadEmail { get; set; }
        public bool Preferred { get; set; }
        public long ContactStatusTypeID { get; set; }
        public string ContactStatusDesc { get; set; }
        public long PropertyID { get; set; }
        public string UserID { get; set; }
        public string AuthorizerID { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string ControlName { get; set; }
        public byte ContactVerificationStatusID { get; set; }

    }
    public class PlayerPhone : IPlayerContact
    {
        public long ID { get; set; }
        public long PlayerId { get; set; }
        public string PhoneNumber { get; set; }
        public long PhoneTypeID { get; set; }
        public bool Primary { get; set; }
        public string FormattedPhoneNumber
        {
            get
            {
                if (PhoneNumber.Length == 7 && PhoneAreaCode.Length == 3)
                    return string.Format("({0}){1}-{2}", PhoneAreaCode, PhoneNumber.Substring(0, 3), PhoneNumber.Substring(3));
                else
                    return PhoneNumber;
            }
        }
        public string PhoneAreaCode { get; set; }
        public string PhoneCountry { get; set; }
        public bool CallToPhone { get; set; }
        public bool ExcludePhone { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string Source { get; set; }
        public char Status { get; set; }
        public bool? GlobalPrefrence { get; set; }
        public bool OptIn { get; set; }
        public string PhoneTypeDesc { get; set; }
        public bool BadPhone { get; set; }
        public bool Preferred { get; set; }
        public long ContactStatusTypeID { get; set; }
        public long PropertyId { get; set; }
        public string UserID { get; set; }
        public string AuthorizerId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string ContactStatusDesc { get; set; }
    }
    public class ContactSocial : IPlayerContact
    {
        public long SocialTypeID { get; set; }
        public long PlayerSocialID { get; set; }
        public long PlayerID { get; set; }
        public string Type { get; set; }
        public string AccountIdentifier { get; set; }
        public bool Status { get; set; }
        public bool Preferred { get; set; }
        public bool? GlobalPreferences { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool OptIn { get; set; }
        public bool BadSocial { get; set; }
        public bool Primary { get; set; }
        public long ContactStatusTypeID { get; set; }
        public string ContactStatusDesc { get; set; }
    }
    public class ContactSMS : IPlayerContact
    {
        public long PlayerSMSID { get; set; }
        public long PlayerID { get; set; }
        public long SmsTypeID { get; set; }
        public string Type { get; set; }
        public string Number { get; set; }
        public string FormattedPhoneNumber
        {
            get
            {
                if (Number.Length > 3)
                    return string.Format("({0}) {1}", Number.Substring(0, 3), Number.Substring(3, Number.Length - 3));
                else if (Number.Length > 0)
                    return string.Format("({0}) {1}", Number.Substring(0, Number.Length), string.Empty);
                else
                    return string.Format("{0} {1}", string.Empty, string.Empty);
            }
        }
        public bool Status { get; set; }
        public bool Preferred { get; set; }
        public bool? GlobalPreferences { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool OptIn { get; set; }
        public bool BadSMS { get; set; }
        public bool Primary { get; set; }
        public long ContactStatusTypeID { get; set; }
        public string ContactStatusDesc { get; set; }
    }

    public interface IPlayerContact
    {
        long ContactStatusTypeID { get; set; }
        string ContactStatusDesc { get; set; }
        bool Preferred { get; set; }
        bool OptIn { get; set; }
        string CreatedBy { get; set; }
        DateTime CreatedDate { get; set; }
        string UpdatedBy { get; set; }
        DateTime UpdatedDate { get; set; }
    }

    public class PlayerContactFlagInfo
    {
        public bool MailOK { get; set; }
        public bool EmailOK { get; set; }
        public bool CallOK { get; set; }
        public bool SMSOK { get; set; }
        public bool SocialOK { get; set; }
    }
    public class IncompleteProfileFlags
    {
        public bool BadTelephoneNumber { get; set; }
        public bool BadEmailAddress { get; set; }
        public bool BadPhysicalAddress { get; set; }
        public bool BadSocialNetwork { get; set; }
        public bool BadSMS { get; set; }
    }

    public class PropertyPlayerFlags
    {
        public string PropertyName { get; set; }

        public string PlayerFlagJson { private get; set; }
        public bool Active { get; set; }
        public string PropertyBuckets
        {
            get
            {
                var buckets = string.Empty;
                try
                {
                    if (!string.IsNullOrEmpty(this.PlayerFlagJson))
                    {
                        buckets = Convert.ToString(JArray.Parse(this.PlayerFlagJson)?.FirstOrDefault()?.SelectToken("Value"));
                    }
                }
                catch (Exception)
                {
                    buckets = string.Empty;
                }

                return buckets ?? string.Empty;
            }
        }
    }

    public class ContactVerification
    {
        public string ReferenceID { get; set; }
        public string Type { get; set; }
        public string CurrentAddress { get; set; }
        public string SuggestedAddress { get; set; }
        public string Remarks { get; set; }
        public bool IsSelected { get; set; }
        public string ResultCode { get; set; }
    }
}
