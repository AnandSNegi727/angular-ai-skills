using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using ActivityServiceConsole.Service;

namespace ActivityServiceConsole
{
    class Program
    {
        private static ServiceHost _host;
        static void Main(string[] args)
        {
            Console.WriteLine("Activity Service Console");
            Console.WriteLine();

            _host = new ServiceHost(typeof(ActivityService), new Uri("http://localhost:8381/activities/2.0.0/"));

            ShowMenu();

            Console.WriteLine();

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
            Console.WriteLine("S:       Start service");
            Console.WriteLine("T:       Stop service");
            Console.WriteLine();
            Console.WriteLine("X:       Exit");
            Console.WriteLine("M:       Show Menu");
        }
    }
}
