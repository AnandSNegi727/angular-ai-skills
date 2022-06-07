using Ati.Buckets.Models.TVParameters;
using BUSINESS.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.Manager
{
    public class DeliveryPlayerEnrollmentManager
    {
        IDeliveryPlayerEnrollmentDAL _deliveryPlayerEnrollmentDAL;

        public DeliveryPlayerEnrollmentManager()
        {
            _deliveryPlayerEnrollmentDAL = new DeliveryPlayerEnrollmentDAL();
        }

        public long GetUserTransactionLogTypeId(string userLogTransactionType)
        {
            return _deliveryPlayerEnrollmentDAL.GetUserTransactionLogTypeId(userLogTransactionType);
        }

        public void  AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<UserTransactionLogDetail> userTransactionLogDetail, string userId)
        {
             _deliveryPlayerEnrollmentDAL.AddUserPlayerTransactionLog(userTransactionTypeId, propertyId, weekNo, userTransactionLogDetail, userId);
        }
    }
}
