using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class UserSessionInfo
    {
        #region "Constructor"
        /// <summary>
        /// Initializes a new instance of the <see cref="ML_U_UserSession"/> class.
        /// </summary>
        public UserSessionInfo()
        {

        }
        #endregion

        #region "Public Properties"


        /// <summary>
        /// Gets or sets the UserSessionId
        /// </summary>

        public long UserSessionId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Userid
        /// </summary>
        public string Userid
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the UpdatedBy .
        /// </summary>

        public string UpdatedBy
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>

        public DateTime UpdatedDate
        {
            get;
            set;

        }

        /// <summary>
        /// Gets or sets the LoginDateTime.
        /// </summary>
        public DateTime LoginDateTime
        {
            get;
            set;

        }

        /// <summary>
        /// Gets or sets the LogOutDatetime.
        /// </summary>

        public DateTime LogOutDatetime
        {
            get;
            set;

        }

        /// <summary>
        /// Gets or sets the LastActivitydatetime.
        /// </summary>

        public DateTime LastActivitydatetime
        {
            get;
            set;

        }

        public string IPAddress
        {
            get;
            set;
        }

        public string UserGroups
        {
            get;
            set;
        }
        public string ADGroupName
        {
            get;
            set;
        }
        

        #endregion
        // check
    }


}
