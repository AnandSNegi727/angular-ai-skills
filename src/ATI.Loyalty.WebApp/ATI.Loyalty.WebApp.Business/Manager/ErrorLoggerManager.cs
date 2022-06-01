using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.WebApp.Business;

namespace ATI.Loyalty.WebApp.Business
{
    public class ErrorLoggerManager
    {
        public void ErrorLog(string LogType, string SourceType, string LogMessage)
        {
            ErrorLoggerDAL.ErrorLog(LogType,  SourceType,  LogMessage);
        }
    }
   
}
