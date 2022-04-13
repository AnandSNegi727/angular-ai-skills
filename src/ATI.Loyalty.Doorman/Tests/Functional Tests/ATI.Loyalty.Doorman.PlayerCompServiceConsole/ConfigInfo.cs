using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlayerCompServiceConsole
{
    public class ConfigInfo
    {
        #region Private Variables

        /// <summary>
        /// The instance data
        /// </summary>
        private static bool _instanceData = false;
        /// <summary>
        /// The throw SOAP exception at issue comp
        /// </summary>
        private static bool _throwSoapExceptionAtIssueComp = false;
        /// <summary>
        /// The return null comp identifier
        /// </summary>
        private static bool _returnNullCompID = false;

        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets a value indicating whether [return zero comp identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [return zero comp identifier]; otherwise, <c>false</c>.
        /// </value>
        public static bool ReturnZeroCompID
        {
            get { return _instanceData; }
            set { _instanceData = value; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [throw SOAP exception at issue comp].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [throw SOAP exception at issue comp]; otherwise, <c>false</c>.
        /// </value>
        public static bool ThrowSoapExceptionAtIssueComp
        {
            get { return _throwSoapExceptionAtIssueComp; }
            set { _throwSoapExceptionAtIssueComp = value; }
        }
        /// <summary>
        /// Gets or sets a value indicating whether [return null comp identifier].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [return null comp identifier]; otherwise, <c>false</c>.
        /// </value>
        public static bool ReturnNullCompID
        {
            get { return _returnNullCompID; }
            set { _returnNullCompID = value; }
        }
        #endregion
    }
}
