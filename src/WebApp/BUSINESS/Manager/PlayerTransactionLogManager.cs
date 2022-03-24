using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using BUSINESS.DAL;
using Entity;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;

namespace HA.HALo.WebApp.Business
{
    public class PlayerTransactionLogManager
    {
        public List<PlayerTransactionLogs> GetTransactionLog(long playerid, long? TranID)
        {
            List<PlayerTransactionLogs> objList = new List<PlayerTransactionLogs>();
            objList = PlayerTransactionLogDAL.GetTransactionLog(playerid, TranID);
            return objList;

        }
    }
}
