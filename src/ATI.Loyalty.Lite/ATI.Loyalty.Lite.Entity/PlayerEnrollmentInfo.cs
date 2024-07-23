using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace ATI.Loyalty.Lite.Entity
{
    [ExcludeFromCodeCoverage]
    public class PlayerEnrollmentInfo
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

        public string ADDRESS3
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

        public long EMAILTYPE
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


        /// <summary>
        /// Gets or sets the BargnayType
        /// </summary>
        ///
        public string Bargnay
        {
            get;
            set;
        }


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

        public string Occupation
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

        public long SourcePropertyID { get; set; }

        #endregion

        #region Public properties for enrollment
        public long ID { get; set; }

        public long PlayerId { get; set; }

        public string UniversalPlayerId { get; set; }

        public bool IsPlayerDiscreet { get; set; }

        public string EnrollmentName { get; set; }

        public long EnrollmentTypeMasterId { get; set; }

        public bool IsPlayerVIP { get; set; }

        public bool IsHosted { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public long TitleId { get; set; }

        public string HexValue { get; set; }

        public string Source { get; set; }

        public char Status { get; set; }

        public byte[] HeadImage { get; set; }

        public byte[] SigImage { get; set; }

        public string FullName
        {
            get
            {
                return TITLE + " " + LASTNAME + ", " + FIRSTNAME;
            }
        }


        public List<PlayerAddress> Addresses { get; set; }

        public List<PlayerPhone> Phones { get; set; }

        public List<PlayerEmail> Emails { get; set; }

        public List<PlayerIdentification> Identities { get; set; }

        public EnrollPlayerPin Pin { get; set; }

        public List<PlayerOptin> OptIns { get; set; }

        //public PlayerTier Tier { get; set; }

        //public PlayerSignature Signature { get; set; }

        //public List<PlayerLanguage> Languages { get; set; }

        #endregion       

        public long EnrollmentPropertyId { get; set; }
        public long EnrollmentTypeId { get; set; }
        public string UserID { get; set; }
        public string AuthorizerID { get; set; }
        public DateTime? TransactionDate { get; set; }

        public long AccountTypeMasterID { get; set; }

        public bool IsCredit { get; set; }
        public bool IsLimited { get; set; }
        public string EncoreID { get; set; }
        public int LoggedInUserId { get; set; }
    }
    #region Public properties for Prefix
    public class Prefix
    {
        public long TitleID { get; set; }

        public string TitleDesc { get; set; }
    }
    #endregion

    #region Public properties for Suffix
    public class Suffix
    {
        public string SuffixID { get; set; }

        public string SuffixDesc { get; set; }
    }
    #endregion
    #region Public properties for EnrollmentType
    public class EnrollmentType
    {
        /// <summary>
        /// Gets or sets the enrollment type identifier.
        /// </summary>
        /// <value>
        /// The enrollment type identifier.
        /// </value>
        public long EnrollmentTypeID { get; set; }
        /// <summary>
        /// Gets or sets the name of the enrollment.
        /// </summary>
        /// <value>
        /// The name of the enrollment.
        /// </value>
        public string EnrollmentName { get; set; }
        /// <summary>
        /// Gets or sets the enrollment type master identifier.
        /// </summary>
        /// <value>
        /// The enrollment type master identifier.
        /// </value>
        public long EnrollmentTypeMasterId { get; set; }
        /// <summary>
        /// Gets or sets the account type master identifier.
        /// </summary>
        /// <value>
        /// The account type master identifier.
        /// </value>
        public long AccountTypeMasterID { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is credit.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is credit; otherwise, <c>false</c>.
        /// </value>
        public bool IsCredit { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is limited.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is limited; otherwise, <c>false</c>.
        /// </value>
        public bool IsLimited { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="EnrollmentType"/> is default.
        /// </summary>
        /// <value>
        ///   <c>true</c> if default; otherwise, <c>false</c>.
        /// </value>
        public bool Default { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="EnrollmentType"/> is credit.
        /// </summary>
        /// <value>
        ///   <c>true</c> if credit; otherwise, <c>false</c>.
        /// </value>
        public bool Credit { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="EnrollmentType"/> is limited.
        /// </summary>
        /// <value>
        ///   <c>true</c> if limited; otherwise, <c>false</c>.
        /// </value>
        public bool Limited { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="EnrollmentType"/> is temporary.
        /// </summary>
        /// <value>
        ///   <c>true</c> if temporary; otherwise, <c>false</c>.
        /// </value>
        public bool Temporary { get; set; }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyId { get; set; }
        /// <summary>
        /// Gets or Sets the property identifier.
        /// </summary>
        public bool IsEnrollmentDefault { get; set; }
    }
    #endregion

    #region Public properties for IdentificationType
    public class IdentificationType
    {
        public long IdentificationTypeID { get; set; }

        public string IdentificationTypeData { get; set; }

        public bool? IsSSN { get; set; }

        public long IdentificationTypeMasterId { get; set; }
    }
    #endregion

    #region Public properties for StateCodeList
    public class StateCodeList
    {
        public long StateCodeId { get; set; }

        public string StateCodeDesc { get; set; }
    }
    #endregion

    #region Public properties for Nationality
    public class Nationality
    {
        public long NationalityID { get; set; }

        public string Name { get; set; }
    }
    #endregion

    #region Public properties for TelephoneStatus
    public class TelephoneStatus
    {
        public long ID { get; set; }

        public string Description { get; set; }
    }
    #endregion
}
