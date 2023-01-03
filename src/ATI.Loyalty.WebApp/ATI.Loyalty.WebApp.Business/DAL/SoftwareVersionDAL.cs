using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class SoftwareVersionDAL : ISoftwareVersionDAL
    {
        #region GetSoftwareVersions
        /// <summary>
        /// Gets the software versions.
        /// </summary>
        /// <param name="appId">The application identifier.</param>
        /// <returns></returns>
        public DataSet GetSoftwareVersions()
        {
            DataSet dsSoftwareVersions = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_DBVersion_sel");

            try
            {
                dsSoftwareVersions = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dsSoftwareVersions;
        }

        #endregion
    }
}