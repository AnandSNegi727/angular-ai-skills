using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BulkCardPrintCardPrint.Enum
{
    public enum BatchStage
    {
        Idle,           //Waiting for Start
        Initializing,   //Recording and loading needed data to start print.
        Printing,     //Print/Reprint in progress
        Paused,     //Paused Print
        Resume,     //Print Resumed
        Error,      //Error printing batch.
        Complete,       //Print completed.
    }
}
