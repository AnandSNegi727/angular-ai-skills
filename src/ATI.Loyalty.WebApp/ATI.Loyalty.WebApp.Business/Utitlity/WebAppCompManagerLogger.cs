using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.Flex.DAL;
using BUSINESS.Interface;

namespace BUSINESS.Utitlity
{
    public class WebAppCompManagerLogger : ICompManagerLogger
    {
        LogDAL logDal = new LogDAL();
    
        public void  Log(string message)
        {
            logDal.InsertLog(LogType.Info, "WebAppCompLoggerManager", "Log", message);
        }
    }
}
