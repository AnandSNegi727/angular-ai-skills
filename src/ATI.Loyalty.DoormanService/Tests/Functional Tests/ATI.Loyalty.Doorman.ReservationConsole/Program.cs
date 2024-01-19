using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using ReservationConsole.Service;

namespace ReservationConsole
{
    class Program
    {
        private static ServiceHost _host;
        static void Main(string[] args)
        {
            Console.WriteLine("Reservation Service Console");
            Console.WriteLine();

            Properties.Settings settings = new Properties.Settings();
            _host = new ServiceHost(typeof(ReservationService), new Uri(settings.ServiceUrl ));


           // _host = new ServiceHost(typeof(ReservationService), new Uri("http://192.168.1.136:19093/hotelreservation/1.0/"));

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
