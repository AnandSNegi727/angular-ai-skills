using System.Collections.Generic;
using System.Data;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Common.Shared.Entity;

namespace BUSINESS.Manager
{
    public class PeriodicAwardsManager
    {
        public DataSet GetPeriodicAwardTimeframe()
        {
            return PeriodicAwardDAL.GetPeriodicAwardTimeframe();
        }

        public DataSet GetPeriodicAwardType()
        {
            return PeriodicAwardDAL.GetPeriodicAwardType();
        }
        public long InsertPeriodicAward(PeriodicAward objEntity)
        {
            return PeriodicAwardDAL.InsertPeriodicAward(objEntity);
        }

        public long UpdatePeriodicAward(PeriodicAward objEntity)
        {
            return PeriodicAwardDAL.UpdatePeriodicAward(objEntity);
        }                                                 

        public List<PeriodicAward> GetPeriodicGroups(long id = -1)
        {
            return PeriodicAwardDAL.GetPeriodicAward(id);
        }
        #region Periodic Award Blackout
        public long InsertUpdatePeriodicAwardblackout(PeriodicAwardBlackout objEntity)
        {
            return PeriodicAwardDAL.InsertUpdatePeriodicAwardblackout(objEntity);
        }
        public DataSet GetPeriodicAwardBlackout(PeriodicAwardBlackout objEntity)
        {
            return PeriodicAwardDAL.GetPeriodicAwardBlackout(objEntity);
        }
        #endregion

    }
}
