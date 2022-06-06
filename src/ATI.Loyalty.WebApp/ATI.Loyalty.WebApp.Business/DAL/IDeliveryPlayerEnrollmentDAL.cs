using Ati.Buckets.Models.TVParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.DAL
{
    public interface IDeliveryPlayerEnrollmentDAL
    {
        long GetUserTransactionLogTypeId(string userTransactionLogType);

        void AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<UserTransactionLogDetail> userTransactionLogDetail, string userId);
    }
}
