using System;
using System.Linq;
using System.ServiceProcess;

namespace OasisLoyalty.UniMergeService.ServiceHost
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            string serviceName = null;

            //Code to get the service name from the installed service. Will give the host name as args[0]. Need to change it during the Installation.
            if (args != null && args.Length > 0)
            {
                //Code copied from PatronLogix. Need to confirm what "/C" means.
                if (args[0].Equals("/C", StringComparison.InvariantCultureIgnoreCase))
                {
                    serviceName = args.Count() > 1 ? args[1] : null;
                }
                else
                {
                    serviceName = args[0];
                }
            }

            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new UniMergeWinService(serviceName)
            };
            ServiceBase.Run(ServicesToRun);
        }
    }
}
