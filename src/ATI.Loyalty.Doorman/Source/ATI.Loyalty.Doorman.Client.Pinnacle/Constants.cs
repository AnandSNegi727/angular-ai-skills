using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HA.HALo.Lounge.Client
{
    public class Constants
    {
        public const string ACCESS_GRANTED = "Doorman access Granted";
        public const string ACCESS_ERROR = "Unable To Complete Transaction.";
        public const string REQUIRED_USERID = "Please Provide User ID";
        public const string REQUIRED_PASSWORD = "Please Provide Password";
        public const string INVALID_PASSWORD = "Password is not Valid. Try Again.";
        public const string REQUIRED_DOMAIN = "Please Select Domain";
        public const string REQUIRED_LOCATION = "Please Select Location";
        public const string INVALID_USER = "INCORRECT PASSWORD, PLEASE TRY AGAIN";
        public const string SWIPE_ERROR = "The card swipe data was not recognized. The card may be damaged or invalid.";
        public const string CARD_INITIALIZATION_ERROR = "Unable to initialize card reader";

        public const string PLAYER_IS_ARCHIVED = "Entry not allowed as the player is Archived.";
        public const string PLAYER_NOT_FOUND = "PLAYER NOT FOUND";
        public const string PLAYER_ALREADY_ADDED = "PLAYER ALREADY ADDED";
        public const string Reason_Code = "Please Provide Reason";
        public const string Comment = "Please Provide Comment";

        public const string INVALID_DOMAIN = "INCORRECT DOMAIN, PLEASE TRY AGAIN";
        public const string INVALID_LOCATION = "INCORRECT DOORMAN LOCATION, PLEASE TRY AGAIN";
        public const string INVALID_USERIDPWD = "INCORRECT USER ID OR PASSWORD, PLEASE TRY AGAIN";
    }
}
