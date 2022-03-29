using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.Lounge.Service;

namespace LoungeServiceConsoleTester
{
    public class Program
    {
        static void Main(string[] args)
        {
            LoungeAppService mhService = new LoungeAppService();
            mhService.StartEngine();

            Console.WriteLine("Service is host at " + DateTime.Now.ToString());
            Console.WriteLine("Host is running... Press <Enter> key to stop");
            Console.ReadLine();
        }
    }
}
