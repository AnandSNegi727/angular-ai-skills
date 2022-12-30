using System;

namespace BulkCardPrintCardPrint.Entities
{
    public class PlayerInfo
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the TITLE
        /// </summary>

        public string TITLE
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the FIRSTNAME
        /// </summary>

        public string FIRSTNAME
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the MIDDLENAME
        /// </summary>

        public string MIDDLENAME
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the LASTNAME
        /// </summary>

        public string LASTNAME
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the IDENTIFICATIONTYPE
        /// </summary>

        public string IDENTIFICATIONTYPE
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the DLNUMBER
        /// </summary>

        public string DLNUMBER
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the STATE
        /// </summary>

        public string STATE
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the COUNTRY
        /// </summary>

        public string COUNTRY
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the EXPIRATIONDATE
        /// </summary>

        public DateTime EXPIRATIONDATE
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the VERIFIEDDATE
        /// </summary>

        public DateTime VERIFIEDDATE
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the SSN
        /// </summary>

        public string SSN
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the DATEOFBIRTH
        /// </summary>

        public DateTime DATEOFBIRTH
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the ADDRESSTYPE
        /// </summary>
        /// 
        #region NOT NEEDED
        // ----------- NOT NEEDED
        public string ADDRESSTYPE
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the ADDRESSLINE
        /// </summary>

        public string ADDRESSLINE
        {
            get;
            set;
        }

        public string ADDRESS1
        {
            get;
            set;
        }

        public string ADDRESS2
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the CITY
        /// </summary>

        public string CITY
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the CONTACTSTATE
        /// </summary>

        public string CONTACTSTATE
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the ZIPCODE
        /// </summary>

        public string ZIPCODE
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the CONTACTCOUNTRY
        /// </summary>

        public string CONTACTCOUNTRY
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the PHONETYPE
        /// </summary>

        public long PHONETYPE
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the PHONENUMBER
        /// </summary>

        public string PHONENUMBER
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the EMAILTYPE
        /// </summary>

        public string EMAILTYPE
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the EMAILADDRESS
        /// </summary>

        public string EMAILADDRESS
        {
            get;
            set;
        }

        #endregion

        public string HomePhone
        {
            get;
            set;

        }

        public string BussinessPhone
        {
            get;
            set;

        }
        public string Fax
        {
            get;
            set;

        }
        public string Pager
        {
            get;
            set;

        }
        public bool EmailPreffered
        {
            get;
            set;

        }

        public string CrossReference
        {
            get;
            set;

        }

        public string Generation
        {
            get;
            set;

        }
        public string Suffix
        {
            get;
            set;

        }
        public string Gender
        {
            get;
            set;

        }

        public string Preffered
        {
            get;
            set;
        }

        public bool Excempt
        {
            get;
            set;
        }

        public string IdentificationValue
        {
            get;
            set;
        }

        public string Email
        {
            get;
            set;
        }
        public int CountryId
        {
            get;
            set;
        }

        public bool PrimaryEmail
        {
            get;
            set;
        }

        public long PlayerProfileId
        {
            get;
            set;
        }

        //public string Attraction
        //{
        //    get;
        //    set;
        //}

        public string Affiliation
        {
            get;
            set;
        }

        public string Language
        {
            get;
            set;
        }

        public string Attraction
        {
            get;
            set;
        }

        public DateTime Anniversary
        {
            get;
            set;
        }

        public string Company
        {
            get;
            set;
        }

        public string Position
        {
            get;
            set;
        }

        public string frequentFlyer
        {
            get;
            set;
        }

        public string sourceId
        {
            get;
            set;
        }

        public string sourceName
        {
            get;
            set;
        }

        public string PrefPhoneLocation
        {
            get;
            set;
        }
        public string PrefEmailLocation
        {
            get;
            set;
        }
        public long TierId
        {
            get;
            set;
        }

        public string DisplayName
        {
            get;
            set;
        }

        public DateTime JoinDate
        {
            get;
            set;
        }
        public bool IsPlayerMerged
        {
            get;
            set;
        }

        public bool HasCredit
        {
            get;
            set;
        }
        public string SurvivorPlayerId
        {
            get;
            set;
        }
        public bool IsDiscreet { set; get; }
        public string TierName { get; set; }
        public DateTime ExpirationDate { get; set; }

        public long EnrollmentPropertyId { get; set; }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        public class PlayerAddress
        {
            /// <summary>
            /// Gets or sets the identifier.
            /// </summary>
            /// <value>
            /// The identifier.
            /// </value>
            public long ID { get; set; }
            /// <summary>
            /// Gets or sets the source.
            /// </summary>
            /// <value>
            /// The source.
            /// </value>
            public string Source { get; set; }
            /// <summary>
            /// Gets or sets the status.
            /// </summary>
            /// <value>
            /// The status.
            /// </value>
            public char Status { get; set; }
            /// <summary>
            /// Gets or sets the player identifier.
            /// </summary>
            /// <value>
            /// The player identifier.
            /// </value>
            public long PlayerId { get; set; }
            /// <summary>
            /// Gets or sets the address1.
            /// </summary>
            /// <value>
            /// The address1.
            /// </value>
            public string Address1 { get; set; }
            /// <summary>
            /// Gets or sets the address2.
            /// </summary>
            /// <value>
            /// The address2.
            /// </value>
            public string Address2 { get; set; }
            /// <summary>
            /// Gets or sets the address3.
            /// </summary>
            /// <value>
            /// The address3.
            /// </value>
            public string Address3 { get; set; }
            /// <summary>
            /// Gets or sets the type of the address.
            /// </summary>
            /// <value>
            /// The type of the address.
            /// </value>
            public string AddressType { get; set; }
            /// <summary>
            /// Gets or sets the city.
            /// </summary>
            /// <value>
            /// The city.
            /// </value>
            public string City { get; set; }
            /// <summary>
            /// Gets or sets the state code identifier.
            /// </summary>
            /// <value>
            /// The state code identifier.
            /// </value>
            public long? StateCodeID { get; set; }
            /// <summary>
            /// Gets or sets the state code.
            /// </summary>
            /// <value>
            /// The state code.
            /// </value>
            public string StateCode { get; set; }
            /// <summary>
            /// Gets or sets the zip code.
            /// </summary>
            /// <value>
            /// The zip code.
            /// </value>
            public string ZipCode { get; set; }
            /// <summary>
            /// Gets or sets the country code.
            /// </summary>
            /// <value>
            /// The country code.
            /// </value>
            public string CountryCode { get; set; }
            /// <summary>
            /// Gets or sets the zip plus four.
            /// </summary>
            /// <value>
            /// The zip plus four.
            /// </value>
            public string ZipPlusFour { get; set; }
            /// <summary>
            /// Gets or sets the address type identifier.
            /// </summary>
            /// <value>
            /// The address type identifier.
            /// </value>
            public long AddressTypeID { get; set; }
            /// <summary>
            /// Gets or sets the country code identifier.
            /// </summary>
            /// <value>
            /// The country code identifier.
            /// </value>
            public long CountryCodeID { get; set; }
            /// <summary>
            /// Gets or sets a value indicating whether this <see cref="PlayerAddress"/> is primary.
            /// </summary>
            /// <value>
            ///   <c>true</c> if primary; otherwise, <c>false</c>.
            /// </value>
            public bool Primary { get; set; }
            /// <summary>
            /// Gets or sets a value indicating whether this <see cref="PlayerAddress"/> is active.
            /// </summary>
            /// <value>
            ///   <c>true</c> if active; otherwise, <c>false</c>.
            /// </value>
            public bool Active { get; set; }
            /// <summary>
            /// Gets or sets the created by.
            /// </summary>
            /// <value>
            /// The created by.
            /// </value>
            public string CreatedBy { get; set; }
            /// <summary>
            /// Gets or sets the created date.
            /// </summary>
            /// <value>
            /// The created date.
            /// </value>
            public DateTime CreatedDate { get; set; }
            /// <summary>
            /// Gets or sets the updated by.
            /// </summary>
            /// <value>
            /// The updated by.
            /// </value>
            public string UpdatedBy { get; set; }
            /// <summary>
            /// Gets or sets the updated date.
            /// </summary>
            /// <value>
            /// The updated date.
            /// </value>
            public DateTime UpdatedDate { get; set; }
            /// <summary>
            /// Gets or sets the municipality identifier.
            /// </summary>
            /// <value>
            /// The municipality identifier.
            /// </value>
            public long? MunicipalityId { get; set; }
            /// <summary>
            /// Gets or sets the city identifier.
            /// </summary>
            /// <value>
            /// The city identifier.
            /// </value>
            public long? CityId { get; set; }
            /// <summary>
            /// Gets or sets the barnagay identifier.
            /// </summary>
            /// <value>
            /// The barnagay identifier.
            /// </value>
            public long? BarnagayId { get; set; }
            /// <summary>
            /// Gets or sets the global prefrence.
            /// </summary>
            /// <value>
            /// The global prefrence.
            /// </value>
            public bool? GlobalPrefrence { get; set; }
            /// <summary>
            /// Gets or sets a value indicating whether this <see cref="PlayerAddress"/> is bad.
            /// </summary>
            /// <value>
            ///   <c>true</c> if bad; otherwise, <c>false</c>.
            /// </value>
            public bool Bad { get; set; }
            /// <summary>
            /// Gets or sets a value indicating whether [opt in].
            /// </summary>
            /// <value>
            ///   <c>true</c> if [opt in]; otherwise, <c>false</c>.
            /// </value>
            public bool OptIn { get; set; }
            /// <summary>
            /// Gets or sets the preferred.
            /// </summary>
            /// <value>
            /// The preferred.
            /// </value>
            public bool? Preferred { get; set; }
            /// <summary>
            /// Gets or sets a value indicating whether this instance is temporary address.
            /// </summary>
            /// <value>
            ///   <c>true</c> if this instance is temporary address; otherwise, <c>false</c>.
            /// </value>
            public bool IsTempAddress { get; set; }
            /// <summary>
            /// Gets or sets the temporary address start date time.
            /// </summary>
            /// <value>
            /// The temporary address start date time.
            /// </value>
            public DateTime? TempAddressStartDateTime { get; set; }
            /// <summary>
            /// Gets or sets the temporary address end date time.
            /// </summary>
            /// <value>
            /// The temporary address end date time.
            /// </value>
            public DateTime? TempAddressEndDateTime { get; set; }
            /// <summary>
            /// Gets or sets the property identifier.
            /// </summary>
            /// <value>
            /// The property identifier.
            /// </value>
            public long PropertyId { get; set; }
            /// <summary>
            /// Gets or sets the source property identifier.
            /// </summary>
            /// <value>
            /// The source property identifier.
            /// </value>
            public long? sourcePropertyID { get; set; }
            /// <summary>
            /// Gets or sets the user identifier.
            /// </summary>
            /// <value>
            /// The user identifier.
            /// </value>
            public string userId { get; set; }
            /// <summary>
            /// Gets or sets the authorizer identifier.
            /// </summary>
            /// <value>
            /// The authorizer identifier.
            /// </value>
            public string authorizerID { get; set; }
        }
    }
}
