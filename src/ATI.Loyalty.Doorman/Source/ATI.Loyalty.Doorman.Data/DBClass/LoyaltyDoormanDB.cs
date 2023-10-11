using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Utilities;
using System.Data;
using System.Data.Common;
using System.Data.Sql;
using ATI.Loyalty.Doorman.Common.Enums;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.Doorman.Data
{
    public partial class LoyaltyDoormanDBDB
    {
        ILogger _logger = null;
        bool _connected = false;

        public void Connect()
        {
            if (!_connected)
            {
                _logger = Unity.Resolve<ILogger>();
                _connected = true;
            }
        }

        public string GetSoftMessage(DoormanMessageType messageType)
        {
            string message = null;

            try
            {
                Connect();

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.OasisLoyaltyDB);
                DbCommand cmd = db.GetStoredProcCommand("lng.usp_UC_X_LoungeMessageGet");

                db.AddInParameter(cmd, "loungeMessageTypeID", DbType.Int64, messageType);

                _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetSoftMessage Invoking lng.usp_UC_X_LoungeMessageGet MessageType={0}", (long)messageType));

                SafeData safe = new SafeData();

                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        message = safe.SafeString(reader["Message"]);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetSoftMessage Exception Invoking lng.usp_UC_X_LoungeMessageGet MessageType={0} Exception='{1}", messageType, ex.ToString()));
            }

            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetSoftMessage COMPLETE MessageType={0}", messageType));

            return message;
        }

        public DoormanListAccess GetDoormanListAccess(long doormanId, String universalPlayerID)
        {
            var access = new DoormanListAccess();

            try
            {
                Connect();

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.OasisLoyaltyDB);
                DbCommand cmd = db.GetStoredProcCommand("lng.USP_UC_PL_LoungeListAccessCheck");

                db.AddInParameter(cmd, "loungeId", DbType.Int64, doormanId);
                db.AddInParameter(cmd, "universalPlayerID", DbType.String, universalPlayerID);

                _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetDoormanListAccess invoking lng.USP_UC_PL_LoungeListAccessCheck; Doorman {0}; player {1}", doormanId, universalPlayerID));

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        access.ListBasedAccess = reader.GetBoolean(0);
                        access.FreeEntryWithListAccess = reader.GetBoolean(1);
                        access.Invited = reader.GetBoolean(2);
                        access.BlackListed = reader.GetBoolean(3);
                        if (!reader.IsDBNull(4))
                            access.GroupMasterID = reader.GetInt32(4);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetDoormanListAccess Exception Invoking lng.USP_UC_PL_LoungeListAccessCheck Exception='{0}", ex.ToString()));
            }

            _logger.LogMessage(ATI.Loyalty.Doorman.Common.Entity.LogLevel.Info, String.Format("GetDoormanListAccess complete DoormanId={0}; PlayerID {1}; ListBasedAccess {2}; FreeEntry {3}; invited {4}",
                    doormanId, universalPlayerID, access.ListBasedAccess, access.FreeEntryWithListAccess, access.Invited));

            return access;
        }
    }
}