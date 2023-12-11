using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using ATI.Loyalty.Doorman.Service;

namespace DoormanServiceConsoleTester
{
    public class Program
    {
        static void Main(string[] args)
        {
            //DoormanAppService mhService = new DoormanAppService();
            //mhService.StartEngine();

            Console.WriteLine("Service is host at " + DateTime.Now.ToString());
            Console.WriteLine("Host is running... Press <Enter> key to stop");
            Console.ReadLine();
        }
    }
}
