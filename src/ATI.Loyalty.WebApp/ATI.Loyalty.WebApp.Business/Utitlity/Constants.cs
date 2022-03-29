using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BUSINESS.Utitlity
{
    /// <summary>
    /// 
    /// </summary>
    public static class Constants
    {

        /// <summary>
        /// The transfer log tab
        /// </summary>
        private static bool _transferLogTab = true;
        /// <summary>
        /// Gets or sets a value indicating whether [transfer log tab].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [transfer log tab]; otherwise, <c>false</c>.
        /// </value>
        public static bool TransferLogTab
        {
            get { return _transferLogTab; }
            set { _transferLogTab = value; }
        }

        /// <summary>
        /// The spend earning log tab
        /// </summary>
        private static  bool _spendEarningLogTab = false;
        /// <summary>
        /// Gets or sets a value indicating whether [spend earning log tab].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [spend earning log tab]; otherwise, <c>false</c>.
        /// </value>
        public static bool SpendEarningLogTab
        {
            get { return _spendEarningLogTab; }
            set { _spendEarningLogTab = value; }
        }

        /// <summary>
        /// The exchange log tab
        /// </summary>
        private static bool _exchangeLogTab= false;
        /// <summary>
        /// Gets or sets a value indicating whether [exchange log tab].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [exchange log tab]; otherwise, <c>false</c>.
        /// </value>
        public static bool ExchangeLogTab
        {
            get { return _exchangeLogTab; }
            set{ _exchangeLogTab = value; }
         }
         
    }
}
