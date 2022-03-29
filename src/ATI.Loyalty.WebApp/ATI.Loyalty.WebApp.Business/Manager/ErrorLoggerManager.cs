using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Business;

namespace HA.HALo.WebApp.Business
{
    public class ErrorLoggerManager
    {
        public void ErrorLog(string LogType, string SourceType, string LogMessage)
        {
            ErrorLoggerDAL.ErrorLog(LogType,  SourceType,  LogMessage);
        }
    }
   
}
