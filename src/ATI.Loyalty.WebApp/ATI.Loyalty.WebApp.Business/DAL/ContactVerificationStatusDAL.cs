using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business.Interfaces;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Business.DAL
{
    public class ContactVerificationStatusDAL : IContactVerificationStatusDAL
    {
        #region Private Fields
        private readonly string _connectionString = string.Empty;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="ProfitabilityDAL"/> class.
        /// </summary>
        public ContactVerificationStatusDAL()
        {
            _connectionString = GlobalConstants.LOYALTYCONNSTRING;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfitabilityDAL"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public ContactVerificationStatusDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        #endregion

        public List<ContactVerificationStatus> GetAllContactVerificationStatus()
        {
            List<ContactVerificationStatus> contactVerificationStatuses = new List<ContactVerificationStatus>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_ContactVerificationStatus_sel");
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            ContactVerificationStatus contactVerificationStatus = new ContactVerificationStatus();
                            contactVerificationStatus.Id = DataParser.GetSafeByte(dataReader, "ContactVerificationStatusID", 0);
                            contactVerificationStatus.StatusName = DataParser.GetSafeString(dataReader, "ContactVerificationStatusName", string.Empty);
                            contactVerificationStatus.StatusDesc = DataParser.GetSafeString(dataReader, "ContactVerificationStatusDescription", string.Empty);
                            contactVerificationStatuses.Add(contactVerificationStatus);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllContactVerificationStatus", "ContactVerificationStatusDAL", ex.Message);
            }
            return contactVerificationStatuses;
        }
    }
}
