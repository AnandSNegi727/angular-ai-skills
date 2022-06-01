using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class SystemMessageManager
    {
        #region private variables
        /// <summary>
        /// The system message dal
        /// </summary>
        private readonly ISystemMessageDAL _systemMessageDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="SystemMessageManager" /> class.
        /// </summary>
        public SystemMessageManager()
        {
            _systemMessageDAL = new SystemMessageDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemMessageManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public SystemMessageManager(ISystemMessageDAL _dbop)
        {
            _systemMessageDAL = _dbop;
        }
        #endregion

        #region GetSystemMessageDetails

        /// <summary>
        /// Gets the system message details.
        /// </summary>
        /// <returns></returns>
        public DataSet GetSystemMessageDetails()
        {
            return _systemMessageDAL.GetSystemMessageDetails();
        }

        #endregion

        #region GetMessageTypeinformation

        /// <summary>
        /// Gets the message type information.
        /// </summary>
        /// <returns></returns>
        public DataSet GetMessageTypeInfo()
        {
            return _systemMessageDAL.GetMessageTypeInfo();
        }

        #endregion

        #region Update System Message

        /// <summary>
        /// Updates the system message.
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
        public int UpdateSystemMessage(long _SystemMessageID, long _MessageConfigID, string _SystemMessage, int _MessageDuration, long _MessageTypeID, string _MessageDescription, string _user, bool _active)
        {
            return _systemMessageDAL.UpdateSystemMessageDetails(_SystemMessageID, _MessageConfigID, _SystemMessage, _MessageDuration, _MessageTypeID, _MessageDescription, _user, _active);
        }

        #endregion

        #region Insert System Message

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
            _systemMessageDAL.InsertSystemMessageDetails(_SystemMessageID, _MessageConfigID, _SystemMessage, _MessageDuration, _MessageTypeID, _MessageDescription, _user, _active);
        }

        #endregion

    }
}
