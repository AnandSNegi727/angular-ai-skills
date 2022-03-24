using Ati.Buckets.Models.TVParameters;
using BUSINESS.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.Manager
{
    public class PushPlayerEnrollmentManager
    {
        IPushPlayerEnrollmentDAL _pushPlayerEnrollmentDAL;

        public PushPlayerEnrollmentManager()
        {
            _pushPlayerEnrollmentDAL = new PushPlayerEnrollmentDAL();
        }

        public long GetUserTransactionLogTypeId(string userLogTransactionType)
        {
            return _pushPlayerEnrollmentDAL.GetUserTransactionLogTypeId(userLogTransactionType);
        }

        public void  AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<UserTransactionLogDetail> userTransactionLogDetail, string userId)
        {
             _pushPlayerEnrollmentDAL.AddUserPlayerTransactionLog(userTransactionTypeId, propertyId, weekNo, userTransactionLogDetail, userId);
        }
    }
}
