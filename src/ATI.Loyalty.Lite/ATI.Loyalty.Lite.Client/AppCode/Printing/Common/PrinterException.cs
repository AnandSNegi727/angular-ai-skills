
/*
 * Created By                         : Lakshmy
 * Created On                         : 03/12/2012
 * Last updated On                    : 
 * ModifiedBy                         : 
 * Purpose                            : Card Printing
 * Remark                             : 
 * Copyright                          : Copyright © House Advantage 2012
             
 */

using System;

namespace ATI.Loyalty.Lite.Printing
{
    /// <summary>
    /// Exception class for Printer exceptions.
    /// </summary>
    public class PrinterException : ApplicationException
    {
        /// <summary>
        /// Initializes a new instance of the CSVReaderException class
        /// </summary>
        /// <param name="message">The exception message.</param>
        public PrinterException(string message)
            : base(message)
        {
        }
    }
}
