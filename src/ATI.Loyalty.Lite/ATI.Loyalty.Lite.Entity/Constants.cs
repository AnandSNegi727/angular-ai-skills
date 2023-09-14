
namespace ATI.Loyalty.Lite.Entity
{
    public class Constants
    {
        public const string SIDECAR_DATABASE_CONNECTION_KEY = "HALo.SideCar.Business.Properties.Settings.HALOCOREDEVConnectionString";
        public const string PENNDB_CONNECTION_KEY = "PennDB";
        public const string MatchPhonePattern = @"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$";


        public const string SeededBucket_TierPoints = "Tier Points";
        public const string SeededBucket_UniversalPoints = "Universal Promo";

        public const string AdjustBucketValue = "Adjust Bucket Value";
        public const string AdjustmentValue = "Adjustment Value";

        public static class ContactVerificationConstant
        {
            public const string TITLE = "CONTACT VERIFICATION";
            public const string ENROLL = "ENROLL";
            public const string EDITPATRON = "EDITPATRON";
            public const string ADDRESS = "ADDRESS";
            public const string EMAIL = "EMAIL";
            public const string ENABLECONTACTVERIFICATION = "ENABLECONTACTVERIFICATION";
            public const string API_ERROR_GENERIC_MSSAGE = "Service Unavailable";
            public const string API_ERROR_GENERIC_CODE = "G";
            public const string VerifedToolTip = "Verified by external provider";
            public const string UnVerifiedToolTip = "Not verified by external provider";
        }

        public static class AppConstant
        {
            public const string ATI = "ATI";
            public const string BALLY = "BALLY";
        }
    }
}
