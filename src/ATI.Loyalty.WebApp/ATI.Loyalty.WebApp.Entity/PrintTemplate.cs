using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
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
