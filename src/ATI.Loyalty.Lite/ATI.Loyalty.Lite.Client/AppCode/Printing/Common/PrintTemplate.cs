
/*
 * Created By                         : Lakshmy
 * Created On                         : 03/12/2012
 * Last updated On                    : 
 * ModifiedBy                         : 
 * Purpose                            : Card Printing
 * Remark                             : 
 * Copyright                          : Copyright © House Advantage 2012
             
 */
using System.Collections.Generic;


namespace ATI.Loyalty.Lite.Printing
{
    /// <summary>
    /// Print Template
    /// </summary>
    public class PrintTemplate
    {
        #region "Private Variables"
        PrintSettings _Settings = new PrintSettings();
        List<PrintData> _PrintData = new List<PrintData>();
        #endregion

        /// <summary>
        /// Gets or sets the settings.
        /// </summary>
        /// <value>The settings.</value>
        public PrintSettings Settings
        {
            get
            {
                return _Settings;
            }

            set
            {
                _Settings = value;
            }
        }

        /// <summary>
        /// Gets or sets the print data.
        /// </summary>
        /// <value>The print data.</value>
        public List<PrintData> PrintData
        {
            get
            {
                return _PrintData;
            }

            set
            {
                _PrintData = value;
            }
        }

    }
}
