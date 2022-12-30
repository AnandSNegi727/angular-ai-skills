using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BulkCardPrintCardPrint.Utility;

namespace BulkCardPrintCardPrint.Entities
{
    public class PrinterInfo : BindableBase
    {
        private string _printerName = null;
        public string PrinterName { get { return _printerName; } set { SetProperty(ref _printerName, value, "PrinterName"); } }

        private int _encoderTypeID = 0;
        public int EncoderTypeID { get { return _encoderTypeID; } set { SetProperty(ref _encoderTypeID, value, "EncoderTypeID"); } }

        private int _printInterval = 1;
        public int PrintInterval { get { return _printInterval; } set { SetProperty(ref _printInterval, value, "PrintInterval"); } }
    }
}
