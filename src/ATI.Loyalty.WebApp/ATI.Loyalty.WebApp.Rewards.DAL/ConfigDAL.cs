using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Rewards.Data.Config;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;

namespace ATI.Loyalty.Rewards.DAL
{
    class ConfigDAL
    {
        Database db;

        public ConfigDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
        }

        public ActivityServiceConfig GetActivityServiceConfig()
        {
            ActivityServiceConfig auth = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.USP_UC_X_Config_Get);

                using (var reader = db.ExecuteReader(cmd))
                {
                    auth = new ActivityServiceConfig();
                    auth.UseAuth = false;

                    while (reader.Read())
                    {
                        string configCode = SafeDataUtil.SafeString(reader["ConfigCode"]);
                        switch (configCode.ToUpper())
                        {
                            case "PLAYERACTIVITYSERVICEURL":
                                auth.ActivityServiceURL = SafeDataUtil.SafeString(reader["ConfigValue1"]);
                                break;
                            case "USERSECURITYENABLED":
                                auth.UseAuth = SafeDataUtil.SafeBool(reader["ConfigValue1"]);
                                break;
                            case "AUTHUSERNAME":
                                auth.UserName = SafeDataUtil.SafeString(reader["ConfigValue1"]);
                                break;
                            case "AUTHPASSWORD":
                                auth.Password = SafeDataUtil.SafeString(reader["ConfigValue1"]);
                                break;
                        }
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Report exception

                return null;
            }

            return auth;
        }
    }
}