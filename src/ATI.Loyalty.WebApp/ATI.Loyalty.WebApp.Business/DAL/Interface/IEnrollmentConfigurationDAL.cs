using ATI.Loyalty.Common.Shared.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.DAL.Interface
{
    public interface IEnrollmentConfigurationDAL
    {
        /// <summary>
        /// Method to GetTelephoneType all data from Master table.
        /// </summary>
        /// <returns></returns>
        DataSet GetTelephoneType();
        /// <summary>
        /// Method to GetEmailType all data from Master email table.
        /// </summary>
        /// <returns></returns>
        DataSet GetEmailType();
        /// <summary>
        /// Method to all GetEnrollmentDefault data. 
        /// </summary>
        /// <returns></returns>
        List<EnrollmentDefault> GetEnrollmentDefault();
        /// <summary>
        /// Method to Insert Or Update Enrollment Defaults table.
        /// </summary>
        /// <param name="enrollmentDefaultList"></param>
        /// <param name="userId"></param>
        /// <param name="MenuID"></param>
        /// <returns></returns>
        long InsertOrUpdateEnrollmentDefaults(List<EnrollmentDefault> enrollmentDefaultList, long userId, long MenuID);
    }
}
