using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using Entity;
using System.Data.Common;
using HA.HALo.WebApp.Utitlity;
using System.Data;
using ATI.Loyalty.Common.Shared;
using System.Data.SqlClient;
using System.Transactions;

namespace BUSINESS.DAL
{
    public class ConfigTierExpirationRuleDAL
    {
        Database db;
        LogDAL logger = null;

        public ConfigTierExpirationRuleDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
        }

        public List<GiftedTierExpirationRuleEntity> GetGiftedTierExpirationRuleList(long tierExpirationRuleId)
        {
            List<GiftedTierExpirationRuleEntity> list = new List<GiftedTierExpirationRuleEntity>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_GiftedTierExpirationRules_sel");
            if (tierExpirationRuleId != -1)
            {
                db.AddInParameter(dbCommand, "@GiftedTierExpirationRuleID", DbType.Int64, tierExpirationRuleId);
            }

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new GiftedTierExpirationRuleEntity();
                        data.GiftedTierExpirationRuleID = reader.GetInt16(reader.GetOrdinal("GiftedTierExpirationRuleID"));
                        data.GiftedTierExpirationRuleName = DataParser.GetSafeString(reader, "GiftedTierExpirationRuleName", String.Empty);
                        data.IsActive = DataParser.GetSafeBool(reader, "IsActive", false);
                        data.TimePeriodID = DataParser.GetSafeLong(reader, "TimePeriodID", 1);
                        data.ScheduleTime = DataParser.GetSafeTimeSpan(reader, "ScheduleTime", TimeSpan.Zero);
                        data.Frequency = DataParser.GetSafeShort(reader, "Frequency", 1);
                        data.Value = DataParser.GetSafeString(reader, "Value", string.Empty);
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigTierExpirationRuleDAL", "GetTierExpirationRuleList", ex);
            }

            return list;
        }

        public int InsertUpdateGiftedTierExpirationRule(GiftedTierExpirationRuleEntity tierExpirationRuleIdentity)
        {
            int saved = -1;
            using (TransactionScope scope = new TransactionScope())
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_GiftedTierExpirationRules_mrg");
                if (tierExpirationRuleIdentity.GiftedTierExpirationRuleID == -1)
                {
                    db.AddInParameter(dbCommand, "@GiftedTierExpirationRuleID", DbType.Int64, DBNull.Value);
                }
                else
                {
                    db.AddInParameter(dbCommand, "@GiftedTierExpirationRuleID", DbType.Int64, tierExpirationRuleIdentity.GiftedTierExpirationRuleID);
                }
                db.AddInParameter(dbCommand, "@GiftedTierExpirationRuleName", DbType.String, tierExpirationRuleIdentity.GiftedTierExpirationRuleName);
                db.AddInParameter(dbCommand, "@TimePeriodID", DbType.Int64, tierExpirationRuleIdentity.TimePeriodID);
                db.AddInParameter(dbCommand, "@ScheduleTime", DbType.Time, (DateTime.Now.Date + tierExpirationRuleIdentity.ScheduleTime));
                db.AddInParameter(dbCommand, "@Frequency", DbType.Int16, tierExpirationRuleIdentity.Frequency);
                db.AddInParameter(dbCommand, "@Value", DbType.String, tierExpirationRuleIdentity.Value);
                db.AddInParameter(dbCommand, "@IsActive", DbType.Boolean, tierExpirationRuleIdentity.IsActive);
                db.AddInParameter(dbCommand, "@UserID", DbType.Int32, tierExpirationRuleIdentity.UpdatedBy);
                db.AddInParameter(dbCommand, "@MenuID", DbType.Int64, tierExpirationRuleIdentity.MenuID);

                try
                {
                    var obj = db.ExecuteScalar(dbCommand);

                    if (obj != null)
                    {
                        saved = (int)obj;
                    }
                    scope.Complete();
                }

                catch (SqlException sqlException)
                {
                    if (sqlException.Number.Equals(90051))
                    {
                        return -100;
                    }
                    return 0;
                }
                catch (Exception ex)
                {
                    logger.InsertLog("ConfigTierExpirationRuleDAL", "UpdateTierExpirationRule", ex);
                    saved = 0;
                }
            }

            return saved;
        }

    }
}
