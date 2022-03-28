using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ati.Buckets.Models.BO;
using BUSINESS.DAL;

namespace BUSINESS.Interfaces
{
    public interface IBalanceExpirationDAL
    {
        int ApplyExceptions(BalanceExpiration balanceExpiration);
        IDataReader GetExceptions(long PlayerId);
    }
}
