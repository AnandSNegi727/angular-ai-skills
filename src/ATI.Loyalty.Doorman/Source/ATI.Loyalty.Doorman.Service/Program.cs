using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceProcess;
using System.ServiceModel;
using System.ServiceModel.Description;

namespace ATI.Loyalty.Doorman.Service
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args != null && args.Length > 0 && args[0] == @"/C")
            {
                DoormanAppService mhService = new DoormanAppService();
                mhService.StartEngine();

                Console.WriteLine("Service is host at " + DateTime.Now.ToString());
                Console.WriteLine("Host is running... Press <Enter> key to stop");
                Console.ReadLine();
            }
            else
            {
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[] 
			        { 
				        new DoormanAppService() 
			        };
                ServiceBase.Run(ServicesToRun);
            }

        }
    }
}
