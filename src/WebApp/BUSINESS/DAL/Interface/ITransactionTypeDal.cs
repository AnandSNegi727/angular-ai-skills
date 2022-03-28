using BUSINESS.ExtendedBucketModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.DAL.Interface
{
    public interface ITransactionTypeDal
    {
        List<TransactionTypes> GetTransactionTypes(bool IsEarning = false);
        List<TransactionTypes> GetTransactionInitiators();
    }
}
