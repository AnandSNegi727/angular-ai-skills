using BUSINESS.DAL;
using Entity;
using System;
using System.Collections.Generic;

namespace BUSINESS.Manager
{
    public class UserTransactionLogManager
    {       
        public List<UserTransactionLogs> GetTransactionLog(string UserId, string CorpPropCode, DateTime? FromDate, DateTime? ToDate, long? TranID)
        {
            return UserTransactionLogDAL.GetTransactionLog(UserId, CorpPropCode, FromDate, ToDate, TranID);
        }

        public List<string> GetUsersId()
        {
            return UserTransactionLogDAL.GetUserIds();
        }
    }
}
