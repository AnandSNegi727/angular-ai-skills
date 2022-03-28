using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISystemMessageDAL
    {
        /// <summary>
        /// Gets the system message details.
        /// </summary>
        /// <returns></returns>
        DataSet GetSystemMessageDetails();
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
        int UpdateSystemMessageDetails(long _SystemMessageID, long _MessageConfigID, string _SystemMessage, int _MessageDuration, long _MessageTypeID, string _MessageDescription, string _user, bool _active);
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
        void InsertSystemMessageDetails(long _SystemMessageID, long _MessageConfigID, string _SystemMessage, int _MessageDuration, long _MessageTypeID, string _MessageDescription, string _user, bool _active);
        /// <summary>
        /// Gets the message type information.
        /// </summary>
        /// <returns></returns>
        DataSet GetMessageTypeInfo();
    }
}
