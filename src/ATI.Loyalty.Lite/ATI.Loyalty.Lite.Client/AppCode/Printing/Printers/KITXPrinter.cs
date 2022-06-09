using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using namespace_PADLL_DOT_NET;  // Remeber we need PADLL.DLL as well

namespace ATI.Loyalty.Lite.Printing
{
    /// <summary>
    /// kiTX series Printer Wrapper class
    /// </summary>
    public class KITXPrinter : IDisposable
    {
        private PrintDocument _PrintDoc = null;
        private string _PrinterName = string.Empty;
        PrintTemplate _PrnTemplate = new PrintTemplate();

        /// <summary>
        /// Gets or sets the print data list.
        /// </summary>
        /// <value>The print data list.</value>
        public PrintTemplate Template
        {
            get { return _PrnTemplate; }
            set { _PrnTemplate = value; }
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="KITXPrinter"/> class.
        /// </summary>
        /// <param name="printerName">Name of the printer.</param>
        public KITXPrinter(string printerName)
        {
            this._PrinterName = printerName;
        }

        /// <summary>
        /// Prints this instance.
        /// </summary>
        public void Print()
        {
            _PrintDoc = new PrintDocument();

            // Set printer settings
            _PrintDoc.PrinterSettings.PrinterName = _PrinterName;
            _PrintDoc.PrintController = new StandardPrintController();
            _PrintDoc.DefaultPageSettings.Landscape = (_PrnTemplate.Settings.Orientation == PrintSettings.OrientationType.LandScape);
            //this._PrintDoc.PrinterSettings.Duplex = Duplex.Horizontal;
            _PrintDoc.PrinterSettings.Duplex = Duplex.Simplex;
            _PrintDoc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            _PrintDoc.PrintPage += new PrintPageEventHandler(this.pd_PrintPage);
            _PrintDoc.BeginPrint += new PrintEventHandler(this.pd_BeginPrint);
            _PrintDoc.EndPrint += new PrintEventHandler(this.pd_EndPrint);
            //  _PrintDoc.QueryPageSettings += new QueryPageSettingsEventHandler(this.pd_QueryPageSettings);

            //WebService.logEvent(Convert.ToInt32(LogLevel.INFO), " :: KITEX Printing Started");
            this._PrintDoc.Print();
            //WebService.logEvent(Convert.ToInt32(LogLevel.INFO), " :: KITEX Printing Completed");
        }

        /// <summary>
        /// Handles the PrintPage event of the pd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Drawing.Printing.PrintPageEventArgs"/> instance containing the event data.</param>
        private void pd_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Console.WriteLine("pd_PrintPage");
            //WebService.logEvent(Convert.ToInt32(LogLevel.INFO), " :: KITEX Printing Print Page");
            PrintData(e);
            e.HasMorePages = false;
        }

        /// <summary>
        /// Prints the data.
        /// </summary>
        /// <param name="e">The <see cref="System.Drawing.Printing.PrintPageEventArgs"/> instance containing the event data.</param>
        private void PrintData(System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            foreach (PrintData data in _PrnTemplate.PrintData)
            {
                FontStyle fntStyle = FontStyle.Regular;

                if (data.Bold)
                {
                    fntStyle |= FontStyle.Bold;
                }

                if (data.Italics)
                {
                    fntStyle |= FontStyle.Italic;
                }

                Font myFont = new Font(data.Font, data.Size, fntStyle, System.Drawing.GraphicsUnit.Point);
                SolidBrush brush = null;

                try
                {
                    brush = new SolidBrush(Color.FromName(data.ColorName));
                }
                catch
                {
                    brush = new SolidBrush(Color.Black);
                }

                g.DrawString(data.Text, myFont, brush, data.X, data.Y); //Brushes.Black
            }
        }

        /// <summary>
        /// Handles the BeginPrint event of the pd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Drawing.Printing.PrintEventArgs"/> instance containing the event data.</param>
        private void pd_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            // Do all the print preparation here    
            Console.WriteLine("pd_BeginPrint");
            //WebService.logEvent(Convert.ToInt32(LogLevel.INFO), " :: KITEX Printing Begin Print");
        }

        /// <summary>
        /// Handles the EndPrint event of the pd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Drawing.Printing.PrintEventArgs"/> instance containing the event data.</param>
        private void pd_EndPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            Console.WriteLine("pd_EndPrint");
            //WebService.logEvent(Convert.ToInt32(LogLevel.INFO), " :: KITEX Printing End Print");
        }

        /// <summary>
        /// Handles the QueryPageSettings event of the pd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Drawing.Printing.QueryPageSettingsEventArgs"/> instance containing the event data.</param>
        private void pd_QueryPageSettings(object sender, System.Drawing.Printing.QueryPageSettingsEventArgs e)
        {
            e.PageSettings.Margins.Left = 0;
            e.PageSettings.Margins.Top = 0;
            e.PageSettings.Margins.Bottom = 0;
            e.PageSettings.Margins.Right = 0;

            Console.WriteLine("pd_QueryPageSettings");
        }


        /// <summary>
        /// Heads the lever open status.
        /// </summary>
        /// <returns></returns>
        public bool HeadLeverOpenStatus()
        {
            //paUtils.paSetNewPrinter(_PrinterName);

            Int32 lResult = 0;
            SimpleStatusBool SimpleStatus = new SimpleStatusBool();

            lResult = paUtils.paLMGetHeadLeverOpenStatus(SimpleStatus);
            if (lResult == PAConstants.PA_ERR_OK)
            {
                return SimpleStatus.MarshalledSimpleStatus;
            }
            else
            {
                throw new PrinterException(string.Format("Error Code : {0} , Description : {1}",
                                                                lResult, GetReturnCodeString(lResult)));
            }
        }

        /// <summary>
        /// Determines whether [is out of paper].
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if [is out of paper]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsOutOfPaper()
        {
            //paUtils.paSetNewPrinter(_PrinterName);

            Int32 lResult = 0;
            SimpleStatusBool SimpleStatus = new SimpleStatusBool();

            lResult = paUtils.paLMGetOutOfPaperStatus(SimpleStatus);
            if (lResult == PAConstants.PA_ERR_OK)
            {
                return SimpleStatus.MarshalledSimpleStatus;
            }
            else
            {
                throw new PrinterException(string.Format("Error Code : {0} , Description : {1}",
                                                                   lResult, GetReturnCodeString(lResult)));
            }
        }

        /// <summary>
        /// Determines whether [is paper low].
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if [is paper low]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPaperLow()
        {
            //paUtils.paSetNewPrinter(_PrinterName);

            Int32 lResult = 0;
            SimpleStatusBool SimpleStatus = new SimpleStatusBool();

            lResult = paUtils.paLMGetLowPaperStatus(SimpleStatus);
            if (lResult == PAConstants.PA_ERR_OK)
            {
                return SimpleStatus.MarshalledSimpleStatus;
            }
            else
            {
                throw new PrinterException(string.Format("Error Code : {0} , Description : {1}",
                                                                lResult, GetReturnCodeString(lResult)));
            }
        }

        /// <summary>
        /// Determines whether [is de selected].
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if [is de selected]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsDeSelected()
        {
            Int32 lResult = 0;
            SimpleStatusBool SimpleStatus = new SimpleStatusBool();

            lResult = paUtils.paLMGetManDeselectStatus(SimpleStatus);
            if (lResult == PAConstants.PA_ERR_OK)
            {
                return SimpleStatus.MarshalledSimpleStatus;
            }
            else
            {
                throw new PrinterException(string.Format("Error Code : {0} , Description : {1}",
                                                                lResult, GetReturnCodeString(lResult)));
            }
        }

        /// <summary>
        /// Determines whether [is printer jam].
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if [is printer jam]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPrinterJam()
        {
            Int32 lResult = 0;
            SimpleStatusBool SimpleStatus = new SimpleStatusBool();

            lResult = paUtils.paLMGetJamStatus(SimpleStatus);
            if (lResult == PAConstants.PA_ERR_OK)
            {
                return SimpleStatus.MarshalledSimpleStatus;
            }
            else
            {
                throw new PrinterException(string.Format("Error Code : {0} , Description : {1}",
                                                                lResult, GetReturnCodeString(lResult)));
            }
        }

        /// <summary>
        /// Determines whether [is document in transporter].
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if [is document in transporter]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsDocumentInTransporter()
        {
            Int32 lResult = 0;
            SimpleStatusBool SimpleStatus = new SimpleStatusBool();


            lResult = paUtils.paLMGetTicketNotTakenStatus(SimpleStatus);
            if (lResult == PAConstants.PA_ERR_OK)
            {
                return SimpleStatus.MarshalledSimpleStatus;
            }
            else
            {
                throw new PrinterException(string.Format("Error Code : {0} , Description : {1}",
                                                                lResult, GetReturnCodeString(lResult)));
            }
        }

        /// <summary>
        /// Determines whether [is printer OK].
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if [is printer OK]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPrinterOK()
        {
            Int32 lResult = 0;
            SimpleStatusBool SimpleStatus = new SimpleStatusBool();


            lResult = paUtils.paLMGetPrinterOKStatus(SimpleStatus);
            if (lResult == PAConstants.PA_ERR_OK)
            {
                return SimpleStatus.MarshalledSimpleStatus;
            }
            else
            {
                throw new PrinterException(string.Format("Error Code : {0} , Description : {1}",
                                                                lResult, GetReturnCodeString(lResult)));
            }
        }


        /// <summary>
        /// Determines whether [is printing progress].
        /// </summary>
        /// <returns>
        /// 	<c>true</c> if [is printing progress]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPrintingProgress()
        {
            Int32 lResult = 0;
            SimpleStatusBool SimpleStatus = new SimpleStatusBool();

            lResult = paUtils.paLMGetPrintInProgress(SimpleStatus);
            if (lResult == PAConstants.PA_ERR_OK)
            {
                return SimpleStatus.MarshalledSimpleStatus;
            }
            else
            {
                throw new PrinterException(string.Format("Error Code : {0} , Description : {1}",
                                                              lResult, GetReturnCodeString(lResult)));
            }

            // return (DateTime.Now.Second < 55);
        }

        /// <summary>
        /// Sets the new printer.
        /// </summary>
        /// <returns></returns>
        public bool SetNewPrinter()
        {
            return paUtils.paSetNewPrinter(_PrinterName);
        }

        /// <summary>
        /// Gets the name of the port.
        /// </summary>
        /// <returns></returns>
        public string GetPortName()
        {
            StringBuilder PortName = new StringBuilder(PAConstants.PA_MAX_BUFFER_SIZE);
            paUtils.paNewGetPrinterPort(_PrinterName, PortName);

            return PortName.ToString();
        }


        #region IDisposable Members

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            if (_PrintDoc != null)
            {
                _PrintDoc.Dispose();
            }
        }

        #endregion


        /// <summary>
        /// Gets the return code string.
        /// </summary>
        /// <param name="ErrorCode">The error code.</param>
        /// <returns></returns>
        public static string GetReturnCodeString(int ErrorCode)
        {
            switch (ErrorCode)
            {
                case PAConstants.PA_ERR_STATUS_TIMEOUT:
                    return ("Status timeout - Considering increasing timeout parameter");
                case PAConstants.PA_ERR_PRINTER_NOT_RESPONDING:
                    return ("Printer not responding");
                case PAConstants.PA_ERR_PIPE_TIMEOUT:
                    return ("Pipe connect timeout");
                case PAConstants.PA_ERR_PIPE_OPEN_BUSY:
                    return ("Pipe open busy");
                case PAConstants.PA_ERR_PIPE_OPEN_FAILED:
                    return ("Pipe Open Failed");
                default:
                    return ("Bad status from LM status read");
            }
        }
    }
}
