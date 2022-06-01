using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class SoftwareVersionManager
    {
        #region private variables
        /// <summary>
        /// The software version dal
        /// </summary>
        private readonly ISoftwareVersionDAL _softwareVersionDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="SoftwareVersionManager" /> class.
        /// </summary>
        public SoftwareVersionManager()
        {
            _softwareVersionDAL = new SoftwareVersionDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SoftwareVersionManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public SoftwareVersionManager(ISoftwareVersionDAL _dbop)
        {
            _softwareVersionDAL = _dbop;
        }
        #endregion
        /// <summary>
        /// Gets the software versions.
        /// </summary>
        /// <param name="appId">The application identifier.</param>
        /// <returns></returns>
        public DataSet GetSoftwareVersions()
        {
            DataSet dsSoftwareVersions = _softwareVersionDAL.GetSoftwareVersions();
            return dsSoftwareVersions;
        }
    }
}
