using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Business
{
   public class DashboardPlayPlusManager
    {
       #region GetPromotionsByPlayerID
       public DataSet GetPlayPlusTransaction(long PlayerID)
       {
           return DashboardPlayPlusDAL.GetPlayPlusTransaction(PlayerID);
       }

       public DataSet GetPlayPlusDetail(long PlayerID)
       {
           return DashboardPlayPlusDAL.GetPlayPlusDetail(PlayerID);
       }

       public int CheckPlayPlusFlag(long PlayerID)
       {
           return DashboardPlayPlusDAL.CheckPlayPlusFlag(PlayerID);
       }

       #endregion
    }
}
