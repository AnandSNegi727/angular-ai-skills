using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using PlayerInfoServiceConsole.Service;
using System.Xml;

namespace PlayerInfoServiceConsole
{
    class Program
    {
        private static ServiceHost _host;
        static void Main(string[] args)
        {
            Properties.Settings settings = new Properties.Settings();
            _host = new ServiceHost(typeof(ConsolePlayerInfoService), new Uri(settings.PlayerInfoURL));
            //_host = new ServiceHost(typeof(ConsolePlayerInfoService), new Uri("http://localhost:19092/playerinfo/1.1/"));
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

                        case ConsoleKey.P:
                            var doc = new XmlDocument();
                            var service = new ConsolePlayerInfoService();
                            var addrs = new List<XmlAttribute>();
                            var attribute = doc.CreateAttribute("propertyId");
                            attribute.Value = "G1";
                            addrs.Add(attribute);

                            var req = new c_getPlayerInfo { playerId = "3365001", AnyAttr = addrs.ToArray() };
                            service.getPlayerInfo(req );
                            break;

                        case ConsoleKey.E:
                            break;

                        case ConsoleKey.N:
                            break;

                        case ConsoleKey.Z:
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
            if (_host.State != CommunicationState.Opened || _host.State != CommunicationState.Openeding)
            {
                _host.Open();
                Console.WriteLine("Host Openeded");
            }
            else
                Console.WriteLine("Host already Opened");
        }

        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Player Info Console Service Menu");
            Console.WriteLine();
            Console.WriteLine("S:       Start service");
            Console.WriteLine("T:       Stop service");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("X:       Exit");
            Console.WriteLine("M:       Show Menu");
            Console.WriteLine();
        }
    }
}
