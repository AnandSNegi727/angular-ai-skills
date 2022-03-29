using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class RestrictionCodeDetailsInfo
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the RestrictionId
        /// </summary>

        public long RestrictionId
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the RestrictionCode
        /// </summary>

        public long RestrictionCode
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the Description
        /// </summary>

        public string Description
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the FunctionID
        /// </summary>

        public long FunctionID
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the FunctionName
        /// </summary>

        public string FunctionName
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the SiteId
        /// </summary>

        public int SiteId
        {
            get;
            set;
        }

        #endregion
    }
}
