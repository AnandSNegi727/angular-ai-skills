using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    /// <summary>
    /// Card printer communication status
    /// </summary>
    public enum CardPrinterCommStatus
    {
        /// <summary>
        /// Printer responding
        /// </summary>
        RESPONDING = 0,

        /// <summary>
        /// Printer not responding
        /// </summary>
        NOT_RESPONDING = 1,

        /// <summary>
        /// Printer suspended
        /// </summary>
        SUSPENDED = 2
    }

    public delegate void CardBeginPrintEventHandler();
    public delegate void CardEndPrinEventHandlert();

    public class CardPrinter 
    {
        private string _PrinterName = string.Empty;
        PrintTemplate _PrnTemplate = new PrintTemplate();
        
        private string _Track1;
        private string _Track2;
        private string _Track3;

       

        /// <summary>
        /// Gets or sets the print data list.
        /// </summary>
        /// <value>The print data list.</value>
        public PrintTemplate Template
        {
            get { return _PrnTemplate; }
            set { _PrnTemplate = value; }
        }

        public string Track1
        {
            get { return _Track1; }
            set { _Track1 = value; }
        }

        public string Track2
        {
            get { return _Track2; }
            set { _Track2 = value; }
        }

        public string Track3
        {
            get { return _Track3; }
            set { _Track3 = value; }
        }

       
    }
}
