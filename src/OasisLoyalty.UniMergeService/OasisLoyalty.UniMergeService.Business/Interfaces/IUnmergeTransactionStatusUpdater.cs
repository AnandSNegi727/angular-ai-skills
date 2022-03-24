using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.Business.Interfaces
{
    public interface IUnmergeTransactionStatusUpdater
    {
        void SetUnmergeCompleted(long transactionId,string Status);
        void SetUnmergeError(long transactionId, string Status);
        void SetUnmergeInProcess(long transactionId, string Status);
    }
}
