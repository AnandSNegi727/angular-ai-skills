using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;
using System.Data;

namespace ATI.Loyalty.Doorman.DAL
{
    public class ExDAL
    {
        private IDbConnect _conn;
        public ExDAL(IDbConnectFactory conn)
        {
            _conn = conn.Create();
        }

        #region Exchange Property and Tiers

        public List<TierObject> GetTierList()
        {
            List<TierObject> list = new List<TierObject>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("USP_UC_X_Tier_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new TierObject();
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                    //data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    data.TierThreshold = reader.GetDecimal(reader.GetOrdinal("TierThreshold"));
                    data.TierName = reader.GetString(reader.GetOrdinal("TierName"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }

        #endregion

    }
}
