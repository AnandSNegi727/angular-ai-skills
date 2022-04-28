using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using System.Data;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
    public class SystemMessageDAL: ISystemMessageDAL
    {
        #region GetSystemMessageDetails

        /// <summary>
        /// Gets the system message details.
        /// </summary>
        /// <returns></returns>
        public DataSet GetSystemMessageDetails()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_SystemMessage_Get_Details");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSystemMessageDetails", "SystemMessageDAL", ex.Message);

            }
            return ds;
        }
        #endregion

        #region UPDATE MESSAGE

        /// <summary>
        /// Updates the system message details.
        /// </summary>
        /// <param name="_SystemMessageID">The system message identifier.</param>
        /// <param name="_MessageConfigID">The message configuration identifier.</param>
        /// <param name="_SystemMessage">The system message.</param>
        /// <param name="_MessageDuration">Duration of the message.</param>
        /// <param name="_MessageTypeID">The message type identifier.</param>
        /// <param name="_MessageDescription">The message description.</param>
        /// <param name="_user">The user.</param>
        /// <param name="_active">if set to <c>true</c> [active].</param>
        /// <returns></returns>
        public int UpdateSystemMessageDetails(long _SystemMessageID, long _MessageConfigID, string _SystemMessage, int _MessageDuration, long _MessageTypeID, string _MessageDescription, string _user, bool _active)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_SystemMessage_InsertUpdate");
            if (_SystemMessageID.ToString() != "")
            {
                db.AddInParameter(dbCommand, "@SystemMessageID", DbType.Int64, _SystemMessageID);
            }
            db.AddInParameter(dbCommand, "@MessageConfigID", DbType.Int64, _MessageConfigID);
            db.AddInParameter(dbCommand, "@SystemMessage", DbType.String, _SystemMessage);
            db.AddInParameter(dbCommand, "@MessageDuration", DbType.Int32, _MessageDuration);
            //db.AddInParameter(dbCommand, "@MessageExpireDate", DbType.DateTime, _MessageExpireDate);
            //db.AddInParameter(dbCommand, "@MessageCompletedDate", DbType.DateTime, _MessageCompletedDate);
            db.AddInParameter(dbCommand, "@MessageTypeID", DbType.Int64, _MessageTypeID);
            db.AddInParameter(dbCommand, "@MessageDescription", DbType.String, _MessageDescription);

            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, _active);
            if (string.IsNullOrEmpty(_user) == false)
            {
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, _user);
            }
            if (string.IsNullOrEmpty(_user) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, _user);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {

                ErrorLoggerDAL.ErrorLog("UpdateSystemMessage", "SystemMessageDAL", ex.Message);

            }
            return ret;

        }
        #endregion

        #region INSERT SYSTEM MESSAGE
        /// <summary>
        /// Inserts the system message details.
        /// </summary>
        /// <param name="_SystemMessageID">The system message identifier.</param>
        /// <param name="_MessageConfigID">The message configuration identifier.</param>
        /// <param name="_SystemMessage">The system message.</param>
        /// <param name="_MessageDuration">Duration of the message.</param>
        /// <param name="_MessageTypeID">The message type identifier.</param>
        /// <param name="_MessageDescription">The message description.</param>
        /// <param name="_user">The user.</param>
        /// <param name="_active">if set to <c>true</c> [active].</param>
        public void InsertSystemMessageDetails(long _SystemMessageID, long _MessageConfigID, string _SystemMessage, int _MessageDuration, long _MessageTypeID, string _MessageDescription, string _user, bool _active)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_SystemMessage_InsertUpdate");
            if (_SystemMessageID.ToString() != "")
            {
                db.AddInParameter(dbCommand, "@SystemMessageID", DbType.Int64, _SystemMessageID);
            }
            db.AddInParameter(dbCommand, "@MessageConfigID", DbType.Int64, _MessageConfigID);
            db.AddInParameter(dbCommand, "@SystemMessage", DbType.String, _SystemMessage);
            db.AddInParameter(dbCommand, "@MessageDuration", DbType.Int32, _MessageDuration);
            //db.AddInParameter(dbCommand, "@MessageExpireDate", DbType.DateTime, _MessageExpireDate);
            //db.AddInParameter(dbCommand, "@MessageCompletedDate", DbType.DateTime, _MessageCompletedDate);
            db.AddInParameter(dbCommand, "@MessageTypeID", DbType.Int64, _MessageTypeID);
            db.AddInParameter(dbCommand, "@MessageDescription", DbType.String, _MessageDescription);

            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, _active);
            if (string.IsNullOrEmpty(_user) == false)
            {
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, _user);
            }
            if (string.IsNullOrEmpty(_user) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, _user);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertSystemMessageDetails", "SystemMessageDAL", ex.Message);
            }
        }

        #endregion

        #region getMessageTypeInformation
        /// <summary>
        /// Gets the message type information.
        /// </summary>
        /// <returns></returns>
        public DataSet GetMessageTypeInfo()
        {
            DataSet dsAllMessageTypeInfo = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_MessageType_Get_Details");
            try
            {
                dsAllMessageTypeInfo = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetMessageTypeInfo", "SystemMessageDAL", ex.Message);

            }
            return dsAllMessageTypeInfo;
        }
        #endregion
    }
}
