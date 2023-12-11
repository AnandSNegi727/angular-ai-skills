using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using PlayerCompServiceConsole.Service;

namespace PlayerCompServiceConsole
{
    class Program
    {
        private static ServiceHost _host;
        static void Main(string[] args)
        {
            _host = new ServiceHost(typeof(ConsolePlayerCompService), new Uri("http://localhost:53655/playerCompService/v1.1.0/"));

            ShowMenu();

            bool done = false;
            while (!done)
            {
                var key = Console.ReadKey();

                try
                {
                    switch (key.Key)
                    {
                        case ConsoleKey.S:
                            StartService();
                            break;
                        case ConsoleKey.T:
                            StopService();
                            break;

                        case ConsoleKey.E:
                            ConfigInfo.ThrowSoapExceptionAtIssueComp = !ConfigInfo.ThrowSoapExceptionAtIssueComp;
                            Console.WriteLine();
                            Console.WriteLine("ThrowSoapExceptionAtIssueComp is now " + ConfigInfo.ThrowSoapExceptionAtIssueComp.ToString());
                            break;

                        case ConsoleKey.N:
                            ConfigInfo.ReturnNullCompID = !ConfigInfo.ReturnNullCompID;
                            Console.WriteLine();
                            Console.WriteLine("ReturnNullCompID is now " + ConfigInfo.ReturnNullCompID.ToString());
                            break;

                        case ConsoleKey.Z:
                            ConfigInfo.ReturnZeroCompID = !ConfigInfo.ReturnZeroCompID;
                            Console.WriteLine();
                            Console.WriteLine("ReturnZeroCompID is now " + ConfigInfo.ReturnZeroCompID.ToString());
                            break;

                        case ConsoleKey.M:
                            ShowMenu();
                            break;
                        case ConsoleKey.X:
                            done = true;
                            break;
                        default:
                            break;

                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private static void StopService()
        {
            if (_host.State != CommunicationState.Closed || _host.State != CommunicationState.Closing)
            {
                _host.Close();
                Console.WriteLine("Host closed");
            }
            else
                Console.WriteLine("Host already closed");
        }

        private static void StartService()
        {
            if (_host.State != CommunicationState.Opened || _host.State != CommunicationState.Opening)
            {
                _host.Open();
                Console.WriteLine("Host Opened");
            }
            else
                Console.WriteLine("Host already open");
        }

        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Player Comp Console Service Menu");
            Console.WriteLine();
            Console.WriteLine("S:       Start service");
            Console.WriteLine("T:       Stop service");
            Console.WriteLine();
            Console.WriteLine("E:       Toggle throw exception for issueComp:  Current: " + ConfigInfo.ThrowSoapExceptionAtIssueComp.ToString());
            Console.WriteLine("N:       Toggle null compID return:  Current: " + ConfigInfo.ReturnNullCompID.ToString());
            Console.WriteLine("Z:       Toggle zero compId return:  Current: " + ConfigInfo.ReturnZeroCompID.ToString());
            Console.WriteLine();
            Console.WriteLine("X:       Exit");
            Console.WriteLine("M:       Show Menu");
            Console.WriteLine();
        }
    }
}
